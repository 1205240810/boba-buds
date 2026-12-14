using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Threading;
using System.Security.Cryptography;
using System.Text;

namespace Boba
{
    // One host runs the simulation. Only control inputs travel upstream. TCP is framed,
    // versioned, length-bounded and polled on the game thread, with a bounded write queue.
    public sealed partial class Room : IDisposable
    {
        public const int Port = 27527, RelayPort = 27529;
        // Keep the relay envelope stable. Negotiate gameplay format before assigning seats.
        const int Magic = 0x4255420C;
        const byte Rules = 31;
        class Link
        {
            public byte[] Nonce;
            public Socket Sock; public int Id = -1;
            public float Last; public bool Closed;
            readonly byte[] incoming = new byte[8192]; int stored;
            readonly Queue<byte[]> outgoing = new Queue<byte[]>(); int sent;
            readonly CloudWire relay;
            public readonly byte Channel;
            public Link(CloudWire bridge, byte tunnel) { relay = bridge; Channel = tunnel; }
            public Link(Socket s)
            {
                Sock = s;
                s.NoDelay = true;
                s.Blocking = false;
            }
            public void Close()
            {
                if (Closed) return;
                Closed = true;
                if (relay != null) { relay.Detach(Channel); return; }
                try
                {
                    Sock.Dispose();
                }
                catch { }
            }
            public void Write(byte[] p)
            {
                if (Closed)
                    return;
                if (p.Length > 4094 || outgoing.Count > 45)
                {
                    Close();
                    return;
                }
                if (relay != null) { relay.Write(Channel, p); return; }
                byte[] b = new byte[p.Length + 2];
                b[0] = (byte)p.Length;
                b[1] = (byte)(p.Length >> 8);
                Buffer.BlockCopy(p, 0, b, 2, p.Length);
                outgoing.Enqueue(b);
                Drain();
            }
            public void Drain()
            {
                while (!Closed && outgoing.Count > 0)
                {
                    byte[] b = outgoing.Peek();
                    try
                    {
                        int n = Sock.Send(b, sent, b.Length - sent, SocketFlags.None);
                        if (n <= 0)
                        {
                            Close();
                            return;
                        }
                        sent += n;
                        if (sent == b.Length)
                        {
                            outgoing.Dequeue();
                            sent = 0;
                        }
                        else
                            break;
                    }
                    catch (SocketException e) { if (e.SocketErrorCode != SocketError.WouldBlock) Close(); break; }
                    catch (ObjectDisposedException) { Close(); }
                }
            }
            public void Poll(float now, Action<Link, BinaryReader> onPacket)
            {
                if (Closed || relay != null)
                    return;
                Drain();
                try
                {
                    for (int pass = 0; pass < 5 && !Closed && Sock.Poll(0, SelectMode.SelectRead); pass++)
                    {
                        int n = Sock.Receive(incoming, stored, incoming.Length - stored, SocketFlags.None);
                        if (n == 0)
                        {
                            Close();
                            return;
                        }
                        stored += n;
                        int offset = 0;
                        while (stored - offset >= 2)
                        {
                            int len = incoming[offset] + 256 * incoming[offset + 1];
                            if (len <= 0 || len > 4094)
                            {
                                Close();
                                return;
                            }
                            if (stored - offset < len + 2)
                                break;
                            using (var r = new BinaryReader(new MemoryStream(incoming, offset + 2, len, false)))
                            {
                                onPacket(this, r);
                                Last = now;
                            }
                            if (Closed)
                                return;
                            offset += len + 2;
                        }
                        if (offset > 0)
                        {
                            stored -= offset;
                            Buffer.BlockCopy(incoming, offset, incoming, 0, stored);
                        }
                    }
                }
                catch (SocketException e) { if (e.SocketErrorCode != SocketError.WouldBlock) Close(); }
                catch (Exception) { Close(); }
            }
        }
        public bool Cloud, Host, Client, Connected, Connecting, Relayed, Disposed;
        public string Address = "", Pin = "", Error = "", Status = "";
        public int Me;
        public int Ready = 1;
        public readonly Keys[] Inputs = new Keys[4];
        public int Connections => links.Count(l => l.Id > 0 && !l.Closed);
        public Action<Sound> Audio;
        readonly List<Link> links = new List<Link>();
        readonly Queue<Socket> incoming = new Queue<Socket>();
        readonly List<byte> sounds = new List<byte>();
        readonly object gate = new object();
        TcpListener listener;
        float clock, next, connectStart, relayRetry, dirty;
        int awaiting;
        string relayHost, relayPin;
        int relayPort;
        Shift state;
        Keys pending;
        int serial;
        float issued;
        public bool InTransit => Client && Connected && serial > 0 && clock - issued < 3.3f && state.Team[Me].Receipt != serial;
        public int LastStop { get; private set; } = -1;
        readonly BadgeKey key;
        public readonly int Alias;
        public Room(Shift shift, BadgeKey card = null, int alias = 0)
        {
            state = shift;
            key = card ?? new BadgeKey();
            Alias = alias;
        }
        internal void RestoreHost(Shift saved)
        {
            if (Host || Client || !saved.Suspended || saved.Team[0].Id != key.Id)
                throw new InvalidOperationException();
            state = saved;
            MyDuty = state.Team[0].Duty;
        }
        static string Code(int length)
        {
            const string alphabet = "23456789ABCDEFGHJKMNPQRSTUVWXYZ";
            byte[] b = new byte[length];
            using (var gen = RandomNumberGenerator.Create())
                gen.GetBytes(b);
            return new string(b.Select(c => alphabet[c % alphabet.Length]).ToArray());
        }
        public static string LanAddress()
        {
            try
            {
                var ips = NetworkInterface.GetAllNetworkInterfaces().Where(net => net.OperationalStatus == OperationalStatus.Up && net.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .OrderByDescending(net => net.GetIPProperties().GatewayAddresses.Count).SelectMany(net => net.GetIPProperties().UnicastAddresses)
                .Where(item => item.Address.AddressFamily == AddressFamily.InterNetwork)
                .Select(item => item.Address.ToString()).ToArray();
                return ips.FirstOrDefault(a => a.StartsWith("192.168.") || a.StartsWith("10.") || a.StartsWith("172.")) ?? ips.FirstOrDefault() ?? "127.0.0.1";
            }
            catch { return "127.0.0.1"; }
        }
        public static bool Endpoint(string input, int defaultPort, out string host, out int port)
        {
            host = "";
            port = defaultPort;
            if (string.IsNullOrWhiteSpace(input) || input.Length > 132)
                return false;
            var fields = input.Trim().Split(':');
            if (fields.Length > 2)
                return false;
            if (fields.Length == 2 && (!int.TryParse(fields[1], out port) || port < 1 || port > 65535))
                return false;
            host = fields[0];
            return Uri.CheckHostName(host) == UriHostNameType.Dns || Uri.CheckHostName(host) == UriHostNameType.IPv4;
        }
        public string Invite => Cloud ? "BOBA3 CLOUD " + Pin : "BOBA3 " + (Relayed ? "RELAY" : "LAN") + " " + Address + " " + Pin;
        public static bool ParseInvite(string text, out string address, out string pin, out bool relay)
        {
            address = pin = "";
            relay = false;
            if (string.IsNullOrEmpty(text) || text.Length > 160)
                return false;
            var parts = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 4 || parts[0] != "BOBA3" || (parts[1] != "LAN" && parts[1] != "RELAY"))
                return false;
            bool via = parts[1] == "RELAY";
            if (parts[2].Length > 64 || !Endpoint(parts[2], via ? RelayPort : Port, out _, out _))
                return false;
            string code = parts[3].ToUpperInvariant();
            if (code.Length != (via ? 8 : 5) || code.Any(c => !"23456789ABCDEFGHJKMNPQRSTUVWXYZ".Contains(c)))
                return false;
            address = parts[2];
            pin = code;
            relay = via;
            return true;
        }
        public bool Listen(int port = Port, string code = null)
        {
            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start(6);
                int bound = ((IPEndPoint)listener.LocalEndpoint).Port;
                Host = Connected = true;
                Address = LanAddress() + (bound != Port ? ":" + bound : "");
                Pin = code ?? Code(5);
                return true;
            }
            catch { Error = "开房失败，端口正在使用"; return false; }
        }
        public bool Relay(string host)
        {
            if (!Endpoint(host, RelayPort, out relayHost, out relayPort))
            {
                Error = "请填写中继地址";
                return false;
            }
            Address = host;
            relayPin = Pin = Code(8);
            Host = Connected = Relayed = true;
            Replenish();
            return true;
        }
        public bool Join(string address, string pin, bool relay = false)
        {
            if (!Endpoint(address, relay ? RelayPort : Port, out string host, out int port) || pin == null || pin.Length < 4 || pin.Length > 12)
            {
                Error = "请检查地址和房间码";
                return false;
            }
            Client = Connecting = true;
            Me = 0;
            Relayed = relay;
            Address = address;
            Pin = pin.Trim().ToUpperInvariant();
            connectStart = clock;
            Dial(host, port, relay ? "JOIN " + Pin : null);
            return true;
        }
        void Dial(string host, int port, string preface)
        {
            lock (gate)
                awaiting++;
            var th = new Thread(() =>
            {
                Socket socket = null;
                try
                {
                    socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    var a = socket.BeginConnect(host, port, null, null);
                    using (var signal = a.AsyncWaitHandle)
                    if (!signal.WaitOne(5200))
                        throw new TimeoutException();
                    socket.EndConnect(a);
                    socket.SendTimeout = 2500;
                    if (preface != null)
                        socket.Send(Encoding.ASCII.GetBytes(preface + "\n"));
                    lock (gate)
                    {
                        if (!Disposed)
                        {
                            incoming.Enqueue(socket);
                            socket = null;
                        }
                    }
                }
                catch { }
                finally { socket?.Dispose(); lock (gate) awaiting--; }
            })
            {
                IsBackground = true
            };
            th.Start();
        }
        void Replenish()
        {
            lock (gate)
            {
                if (!Host || !Relayed || Disposed || relayRetry > clock)
                    return;
                int missing = 3 - links.Count - incoming.Count - awaiting;
                if (missing > 0)
                {
                    relayRetry = clock + 3;
                    for (int k = 0; k < missing; k++)
                        Dial(relayHost, relayPort, "HOST " + relayPin);
                }
            }
        }
        static byte[] Frame(Action<BinaryWriter> fill)
        {
            using (var m = new MemoryStream())
            {
                using (var w = new BinaryWriter(m, Encoding.UTF8, true))
                {
                    w.Write(Magic);
                    fill(w);
                }
                return m.ToArray();
            }
        }
        void Accept()
        {
            if (listener != null)
            {
                for (int i = 0; i < 5 && listener.Pending(); i++)
                {
                    var s = listener.AcceptSocket();
                    if (links.Count >= 8)
                    {
                        s.Dispose();
                        continue;
                    }
                    links.Add(new Link(s) { Last = clock });
                }
            }
            lock (gate)
            {
                while (incoming.Count > 0)
                {
                    var l = new Link(incoming.Dequeue()) { Last = clock };
                    links.Add(l);
                    if (Client)
                        l.Write(Frame(w => { w.Write((byte)1); w.Write(Pin); w.Write(Rules); }));
                }
            }
        }
        void Packet(Link l, BinaryReader r)
        {
            if (r.ReadInt32() != Magic)
            {
                l.Close();
                return;
            }
            int kind = r.ReadByte();
            if (Host)
            {
                if (l.Id < 0 && kind == 1)
                {
                    string pin = r.ReadString();
                    if (pin != Pin || l.Nonce != null)
                    {
                        l.Write(Frame(w => { w.Write((byte)4); w.Write((byte)1); }));
                        l.Close();
                        return;
                    }
                    if (r.BaseStream.Position >= r.BaseStream.Length || r.ReadByte() != Rules)
                    {
                        l.Write(Frame(w => { w.Write((byte)4); w.Write((byte)6); }));
                        l.Close();
                        return;
                    }
                    l.Nonce = RandomNumberGenerator.GetBytes(32);
                    l.Write(Frame(w => { w.Write((byte)6); w.Write(l.Nonce); w.Write(Rules); }));
                }
                else if (l.Id < 0 && kind == 7 && l.Nonce != null)
                {
                    int name = r.ReadByte();
                    var id = BadgeKey.Verify(l.Nonce, r.ReadBytes(91), r.ReadBytes(64));
                    l.Nonce = null;
                    if (id == Guid.Empty) { l.Close(); return; }
                    int former = Array.FindIndex(state.Team, p => p.Id == id);
                    int slot = former >= 1 ? former : Array.FindIndex(state.Team, 1, p => !p.Online);
                    int reason = former >= 0 && state.Team[former].Online ? 4 : slot < 1 ? 2 :
                        state.Stage == Stage.Open && (former < 1 || !state.Team[former].Participated) ? 3 :
                        state.Shop.Roster.Count >= Shop.MaxPartners - 4 && !state.Shop.Roster.ContainsKey(id) ? 5 : 0;
                    if (reason != 0)
                    {
                        l.Write(Frame(w => { w.Write((byte)4); w.Write((byte)reason); }));
                        l.Close();
                        return;
                    }
                    l.Id = slot;
                    Inputs[slot] = default;
                    state.Attach(slot, id, name);
                    if (state.Stage == Stage.Plan) state.Save();
                    Ready &= ~(1 << slot);
                    next = 0;
                    l.Write(Frame(w => { w.Write((byte)2); w.Write((byte)slot); w.Write((byte)state.Team[slot].Duty); }));
                    Audio?.Invoke(Sound.Ready);
                }
                else if (l.Id > 0 && kind == 3)
                {
                    Keys cmd = Keys.Read(r);
                    Inputs[l.Id].Merge(cmd);
                    int badge = r.ReadByte();
                    int duty = M.Limit(badge & 7, 0, 4);
                    if ((badge >> 3) != 0)
                        state.WearGift(l.Id, (badge >> 3) - 1);
                    if (state.Team[l.Id].Duty != duty)
                    {
                        state.Team[l.Id].Duty = state.Team[l.Id].Record.Duty = duty;
                        if (state.Stage == Stage.Plan) dirty = clock + 1;
                    }
                    if (r.ReadBoolean())
                        Ready |= (1 << l.Id);
                    else
                        Ready &= ~(1 << l.Id);
                }
                else
                    l.Close();
            }
            else if (Client)
            {
                if (kind == 6 && l.Id < 0 && l.Nonce == null)
                {
                    l.Nonce = r.ReadBytes(32);
                    if (l.Nonce.Length != 32) { l.Close(); return; }
                    if (r.BaseStream.Position >= r.BaseStream.Length || r.ReadByte() != Rules)
                    {
                        Error = "店长版本不同，请大家更新到 3.1 再联机";
                        l.Close();
                        return;
                    }
                    var signature = key.Sign(l.Nonce);
                    l.Write(Frame(w => { w.Write((byte)7); w.Write((byte)Alias); w.Write(key.Public); w.Write(signature); }));
                }
                else if (kind == 2 && l.Id < 0)
                {
                    Me = r.ReadByte();
                    if (Me < 1 || Me > 3)
                    {
                        l.Close();
                        return;
                    }
                    l.Id = Me;
                    MyDuty = M.Limit(r.ReadByte(), 0, 4);
                }
                else if (kind == 4)
                {
                    int reason = r.ReadByte();
                    Error = reason == 6 ? "游戏版本不同，请大家更新到 3.1 再联机" : reason == 1 ? "房间码不对" : reason == 2 ? "已经满员啦" : reason == 4 ? "工牌正在使用，请更换工牌" : reason == 5 ? "店长的工牌册已满" : "正在营业，仅限原班伙伴重连";
                    l.Close();
                }
                else if (kind == 5 && l.Id > 0)
                {
                    int flags = r.ReadByte();
                    Ready = flags & 15;
                    if ((flags & 128) != 0 && Cloud) Unpack(r, Restore);
                    else Restore(r);
                    Connected = true;
                    Connecting = false;
                }
                else
                    l.Close();
            }
        }
        void Restore(BinaryReader r)
        {
            state.Read(r);
            walker.Accept(state,Me,clock);
            int count = r.ReadByte();
            if (count > 16) throw new InvalidDataException();
            while (count-- > 0)
            {
                byte v = r.ReadByte();
                if (v <= (byte)Sound.Whoosh)
                    Audio?.Invoke((Sound)v);
            }
        }
        public bool ClientReady;
        public int MyDuty;
        int giftRequest;
        public bool ChooseGift(int code)
        {
            if (state.Stage != Stage.Plan || !state.Shop.HasGift(code)) return false;
            if (Client) { giftRequest = code + 1; return true; }
            return state.WearGift(0, code);
        }
        public void Pump(float dt)
        {
            if (Disposed || (!Host && !Client))
                return;
            clock += dt;
            if (dirty > 0 && clock >= dirty && state.Stage == Stage.Plan) { dirty = 0; state.Save(); }
            try
            {
                if (Cloud) ReceiveCloud(); else Accept();
            }
            catch (Exception) { Error = "连接出现问题"; }
            for (int k = links.Count - 1; k >= 0; k--)
            {
                var l = links[k];
                l.Poll(clock, Packet);
                if (clock - l.Last > (l.Id < 0 ? (Host && Relayed ? 155 : 8) : 12))
                    l.Close();
                if (!l.Closed)
                    continue;
                links.RemoveAt(k);
                if (Host && l.Id > 0)
                {
                    Ready &= ~(1 << l.Id);
                    state.Depart(l.Id);
                    Inputs[l.Id] = default;
                    Audio?.Invoke(Sound.Lose);
                }
                if (Client)
                {
                    if (Error == "")
                        Error = "已与店长断开连接";
                    Connected = Connecting = false;
                }
            }
            if (Connecting && clock - connectStart > (Cloud ? 13 : 8))
            {
                if (Cloud) { CloudLost("腾讯云连接超时，请重试"); return; }
                Connecting = false;
                Error = "连接超时，请检查地址和房间码";
            }
            Replenish();
            if (Host && Relayed)
                Status = links.Count > 0 ? "中继在线" : "等待中继连接";
        }
        public void Event(Sound s)
        {
            if (Host && sounds.Count < 16)
                sounds.Add((byte)s);
        }
        public void Send(Keys local)
        {
            if (Disposed)
                return;
            if (!Client)
                Inputs[0].Merge(local);
            else
            {
                if (local.Walk || local.Cargo != 0 || local.Toss || local.Use || local.Dump)
                {
                    local.Sequence = ++serial;
                    issued = clock;
                    LastStop = local.Walk ? local.Station : -1;
                }
                pending.Merge(local);
            }
            if (!Host && !Client)
                return;
            if (clock < next)
                return;
            next = clock + (Host ? .05f : .0333f);
            if (Host)
            {
                if (Connections > 0)
                {
                    var b = Frame(w => { w.Write((byte)5); w.Write((byte)Ready); state.Write(w); w.Write((byte)sounds.Count); foreach (byte v in sounds) w.Write(v); });
                    if (Cloud) b = Compact(b);
                    foreach (var l in links)
                    if (l.Id > 0)
                        l.Write(b);
                }
                sounds.Clear();
            }
            else if (Connected && links.Count > 0)
            {
                walker.Sent(state, clock, ref pending);
                links[0].Write(Frame(w => { w.Write((byte)3); pending.Write(w); w.Write((byte)(MyDuty | (giftRequest << 3))); w.Write(ClientReady); }));
                giftRequest = 0;
                pending.ClearClicks();
            }
        }
        public void Dispose()
        {
            lock (gate)
            {
                Disposed = true;
                while (incoming.Count > 0)
                    incoming.Dequeue().Dispose();
            }
            wire?.Dispose();
            listener?.Stop();
            key.Dispose();
            foreach (var l in links)
                l.Close();
            links.Clear();
        }
    }
}
