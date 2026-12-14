using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Boba;

// One binary WebSocket per machine. The first two bytes select an operation and
// an opaque tunnel. All simulation, identity and storage stay in the host game.
sealed class CloudWire : IDisposable
{
    readonly ClientWebSocket socket = new();
    readonly CancellationTokenSource quit = new();
    readonly Channel<byte[]> inbound = Channel.CreateBounded<byte[]>(160);
    readonly Channel<byte[]> outbound = Channel.CreateBounded<byte[]>(120);
    public volatile bool Ended;
    public string Detail { get; private set; } = "";
    public CloudWire(Uri endpoint, string code)
    {
        if (endpoint.Scheme != "wss" && !(endpoint.IsLoopback && endpoint.Scheme == "ws"))
            throw new ArgumentException("HTTPS required");
        socket.Options.AddSubProtocol("boba-islands-v3");
        socket.Options.KeepAliveInterval = TimeSpan.FromSeconds(9);
        socket.Options.KeepAliveTimeout = TimeSpan.FromSeconds(10);
        Task.Run(() => Run(endpoint, code));
    }
    async Task SendLoop()
    {
        await foreach (var packet in outbound.Reader.ReadAllAsync(quit.Token))
            await socket.SendAsync(packet.AsMemory(), WebSocketMessageType.Binary, true, quit.Token);
    }
    async Task ReceiveLoop()
    {
        var bytes = new byte[4096];
        int at = 0;
        while (!quit.Token.IsCancellationRequested)
        {
            var evt = await socket.ReceiveAsync(bytes.AsMemory(at), quit.Token);
            if (evt.MessageType != WebSocketMessageType.Binary) break;
            at += evt.Count;
            if (evt.EndOfMessage)
            {
                if (at == 0 || !inbound.Writer.TryWrite(bytes.AsSpan(0, at).ToArray())) break;
                at = 0;
            }
            else if (at >= bytes.Length) break;
        }
    }
    async Task Run(Uri endpoint, string code)
    {
        try
        {
            using var wait = CancellationTokenSource.CreateLinkedTokenSource(quit.Token);
            wait.CancelAfter(9000);
            await socket.ConnectAsync(endpoint, wait.Token);
            if (socket.SubProtocol != "boba-islands-v3") throw new InvalidDataException();
            byte[] hello = code == null ? new byte[] { 1 } : Encoding.ASCII.GetBytes((char)2 + code);
            await socket.SendAsync(hello.AsMemory(), WebSocketMessageType.Binary, true, quit.Token);
            var reader = ReceiveLoop();
            var sender = SendLoop();
            await Task.WhenAny(reader, sender);
            quit.Cancel();
            await Task.WhenAll(reader, sender);
        }
        catch (Exception e) { if (!quit.IsCancellationRequested) Detail = e.GetType().Name; }
        finally
        {
            socket.Dispose();
            inbound.Writer.TryComplete();
            outbound.Writer.TryComplete();
            Ended = true;
        }
    }
    public bool Read(out byte[] data) => inbound.Reader.TryRead(out data);
    public void Write(byte id, byte[] data)
    {
        byte[] b = new byte[data.Length + 2];
        b[0] = 16;
        b[1] = id;
        Buffer.BlockCopy(data, 0, b, 2, data.Length);
        if (!outbound.Writer.TryWrite(b)) Dispose();
    }
    public void Detach(byte id)
    {
        if (id != 0) outbound.Writer.TryWrite(new byte[] { 32, id });
    }
    public void Dispose()
    {
        quit.Cancel();
        outbound.Writer.TryComplete();
    }
}

public sealed partial class Room
{
    // Keep the relay header, type and ready flags visible. Bound the decompressed
    // state just like the LAN protocol. One compressed frame serves all partners.
    internal static byte[] Compact(byte[] original)
    {
        if (original.Length < 180 || original[4] != 5 || original.Length > 4094) return original;
        Span<byte> frame = stackalloc byte[4094];
        if (!BrotliEncoder.TryCompress(original.AsSpan(6), frame[6..], out int n, 1, 13) || n + 12 >= original.Length) return original;
        original.AsSpan(0, 6).CopyTo(frame);
        frame[5] |= 128;
        return frame[..(6 + n)].ToArray();
    }
    static void Unpack(BinaryReader packet, Action<BinaryReader> restore)
    {
        var body = packet.ReadBytes(4094);
        var plain = new byte[4094 - 6];
        if (!BrotliDecoder.TryDecompress(body, plain, out int n) || n == 0) throw new InvalidDataException();
        using var r = new BinaryReader(new MemoryStream(plain, 0, n, false));
        restore(r);
        if (r.BaseStream.Position != n) throw new InvalidDataException();
    }
    public const string CloudEntry = "wss://tscjj.com/sunny/live";
    CloudWire wire;
    public bool CloudFailed => Cloud && !Connecting && !Connected;
    public static bool TeaCode(string code) => code?.Length == 8 && code.All(c => "23456789ABCDEFGHJKMNPQRSTUVWXYZ".Contains(c));
    public static bool CloudInvite(string invite, out string pin)
    {
        pin = (invite ?? "").Trim().ToUpperInvariant();
        if (pin.StartsWith("BOBA3 CLOUD ", StringComparison.Ordinal)) pin = pin[12..].Trim();
        return TeaCode(pin);
    }
    public bool CloudHost() => BeginCloud(null, new Uri(CloudEntry));
    public bool CloudJoin(string pin) => BeginCloud((pin ?? "").Trim().ToUpperInvariant(), new Uri(CloudEntry));
    internal bool BeginCloud(string code, Uri endpoint)
    {
        if (Disposed || Connecting || Connected || code != null && !TeaCode(code))
        {
            Error = "请输入邀请中的八位房间码";
            return false;
        }
        wire?.Dispose();
        Error = Pin = "";
        Host = code == null;
        Client = !Host;
        if (Client) Pin = code;
        Address = "腾讯云";
        Status = "连接中";
        Cloud = Connecting = true;
        connectStart = clock;
        wire = new CloudWire(endpoint, code);
        return true;
    }
    void CloudLost(string why)
    {
        wire?.Dispose();
        wire = null;
        foreach (var l in links) l.Close();
        if (Error.Length == 0) Error = why;
        Connecting = Connected = false;
        Status = "连接中断";
        if (Host) Pin = "";
    }
    void ReceiveCloud()
    {
        if (wire == null) return;
        while (wire.Read(out var b))
        {
            if (b.Length < 2) { CloudLost("联机版本不一致"); return; }
            var channel = b[1];
            if (b[0] == 1 && Host && Connecting)
            {
                Pin = Encoding.ASCII.GetString(b, 1, b.Length - 1);
                if (!TeaCode(Pin)) { CloudLost("未收到房间码"); return; }
                Connecting = false;
                Connected = true;
                Status = "腾讯云在线";
            }
            else if (b[0] == 2 && Client && Connecting && links.Count == 0)
            {
                var link = new Link(wire, 0) { Last = clock };
                links.Add(link);
                link.Write(Frame(w => { w.Write((byte)1); w.Write(Pin); w.Write(Rules); }));
            }
            else if (b[0] == 3 && Host && Connected)
            {
                if (channel == 0 || links.Count > 8) { wire.Detach(channel); continue; }
                links.Add(new Link(wire, channel) { Last = clock });
            }
            else if (b[0] == 4 && Host)
            {
                var link = links.Find(l => l.Channel == channel);
                if (link != null) link.Closed = true;
            }
            else if (b[0] == 5)
            {
                CloudLost(channel switch
                {
                    1 => "房间不存在或已经关闭", 2 => "房间已满", 3 => "店长已经离开",
                    4 => "当前云房间已满，请稍后再试", _ => "请检查游戏版本"
                });
                return;
            }
            else if (b[0] == 16 && b.Length >= 7)
            {
                var link = links.Find(l => !l.Closed && (Client || l.Channel == channel));
                if (link == null) continue;
                try
                {
                    using var r = new BinaryReader(new MemoryStream(b, 2, b.Length - 2, false));
                    Packet(link, r);
                    link.Last = clock;
                }
                catch { link.Close(); }
            }
        }
        if (wire.Ended) CloudLost("腾讯云连接中断，请重新连接");
    }
}
