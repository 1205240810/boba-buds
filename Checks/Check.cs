using System;
using System.IO;
using System.Linq;
using Boba;
class Check
{
    static Keys[] keys = new Keys[4]; static int asserts = 0;
    static void Assert(bool cond, string title)
    {
        asserts++;
        if (!cond)
            throw new Exception(title);
    }
    static void Steps(Shift s, int n)
    {
        while (n-- > 0)
        {
            if (s.Talking) keys[0].Response = 6;
            s.Tick(1f / 60, keys);
        }
    }
    static void Go(Shift s, int k, int id = 0)
    {
        var p = s.Team[id];
        keys[id] = new Keys { Walk = true, Station = k };
        int timeout = 420;
        do
        {
            Steps(s, 1);
        } while (p.Walking && --timeout > 0 && s.Stage == Stage.Open);
        Assert(timeout > 0, "walk stuck station " + k + " at " + p.X + " " + p.Y + " dest " + p.Tx + " " + p.Ty);
    }
    static Shift Clone(Shift s)
    {
        var m = new MemoryStream();
        s.Write(new BinaryWriter(m));
        m.Position = 0;
        var result = new Shift(new Shop());
        result.Read(new BinaryReader(m));
        Assert(m.Position == m.Length, "wire length");
        return result;
    }
    static void Main(string[] args)
    {
        var shop = new Shop();
        Storage.Folder = Path.Combine(Path.GetTempPath(), "BobaChecks" + Guid.NewGuid().ToString("N"));
        if (args.Length == 2 && args[0] == "migrate-v2")
        {
            Directory.CreateDirectory(Storage.Folder);
            File.Copy(args[1],Storage.IslandName);
            var original=File.ReadAllBytes(Storage.IslandName);
            var old=Storage.Load();
            int day=BitConverter.ToInt32(original,4);
            Assert(old.Day==Voyage.Migrate(day) && Storage.Warning.Contains("继承") && !File.Exists(Storage.FileName),"v2 to four districts");
            Assert(old.Cash==BitConverter.ToInt32(original,8) && Storage.Save(old),"opening cash and independent new store");
            var readback=Storage.Load();
            Assert(readback.Day==old.Day && readback.Cash==old.Cash && readback.Owned==old.Owned && readback.Stamps==old.Stamps &&
                readback.XP.SequenceEqual(old.XP) && readback.Prices.SequenceEqual(old.Prices) && readback.Stock.SequenceEqual(old.Stock) &&
                readback.Reserve.SequenceEqual(old.Reserve) && readback.Medals.SequenceEqual(old.Medals), "roundtrip");
            for(int k=2;k<=3;k++) { Storage.Pick(k,1); Assert(!Storage.Exists && Storage.Load().Day==1, "clean slot"); }
            Assert(original.SequenceEqual(File.ReadAllBytes(Storage.IslandName)),"old file preserved");
            Storage.Slot=1;
            File.Delete(Storage.IslandName);
            File.Delete(Storage.FileName);
            File.Delete(Storage.Settings);
            Directory.Delete(Storage.Folder, false);
            Console.WriteLine("MIGRATION_OK isolated v2 copy, mapped chapter, cash, ownership, XP, prices, stamp and stocks, fresh 2nd and 3rd slots");
            return;
        }
        if (args.Length > 0 && args[0] == "cloud") { CloudParty.Run(new Uri(args.Length > 1 ? args[1] : Room.CloudEntry)); return; }
        if (args.Length > 0 && args[0] == "traffic") { TrafficCheck.Run(); return; }
        if (args.Length > 0 && args[0] == "tour") { TeamTour.Run(args.Length > 1 ? int.Parse(args[1]) : 391); return; }
        if (args.Length > 0 && args[0] == "camp") { VoyageCheck.Test(); return; }
        if(args.Length==0 || args[0]=="rhythm") RhythmCheck.Run();
        if(args.Length>0 && args[0]=="rhythm") return;
        PredictionCheck.Run();
        if (args.Length > 0 && args[0] == "latency") return;
        VisitCheck.Run();
        if (args.Length > 0 && args[0] == "visits") return;
        SessionCheck.Run();
        if (args.Length > 0 && args[0] == "resume") return;
        TrafficCheck.Run();
        PartnerCheck.Test();
        if (args.Length > 0 && args[0] == "partners") return;
        Assert(shop.Buy(0) && shop.Pending[0] == 6 && shop.Stock[0] == 8, "buy");
        Assert(Storage.Save(shop) && Storage.Load().Total(0) == 14, "save");
        shop.Day = 19;
        shop.Cash = 10000;
        shop.Price(1, 1);
        Assert(shop.Demand(1) < 100, "demand");
        Assert(shop.Decorate(4) && shop.Decorate(5) && shop.Expansion == 2, "upgrade");
        Assert(Storage.Save(shop) && Storage.Load().Expansion == 2, "save expansion");
        File.WriteAllText(Storage.FileName, "broken");
        Assert(Storage.Load().Total(0) == 14 && Storage.Warning.Length > 0, "recover");
        var s = new Shift(shop);
        s.Start(1);
        for (int a = 0; a < 14; a++)
        for (int b = 0; b < 14; b++)
        {
            s.SpillNext = 100;
            s.Time = 160;
            Go(s, a);
            Go(s, b);
            Assert(s.Nearest(s.Team[0]) == b, "arrival " + a + " to " + b + " at " + s.Team[0].X + "," + s.Team[0].Y);
        }
        s = new Shift(new Shop());
        s.Start(1);
        Go(s, 6);
        Go(s, 0);
        Go(s, 1);
        Go(s, 10);
        Go(s, 8);
        Assert(s.Served == 1 && s.Gross == 12 && s.Tips == 2, "first drink");
        Console.WriteLine("First drink " + s.Elapsed + "s");
        var copy = Clone(s);
        Assert(copy.Gross == 12 && copy.Shop.Stock[1] == 7 && copy.Team[0].Served == 1, "snapshot");
        var career = new Shop();
        for (int day = 1; day <= Voyage.Total; day++)
        {
            s = new Shift(career);
            TestSupply.PurchaseAll(career,career.Recommend(s.Predict()));
            s.Start(day);
            int loops = 0;
            while (s.Stage == Stage.Open && loops++ < 1200)
            {
                if (s.Tickets.Count == 0 && s.Queue > 0)
                    Go(s, 6);
                if (s.Tickets.Count == 0)
                {
                    Steps(s, 30);
                    continue;
                }
                if (s.Praise)
                    s.Rally();
                int dest = s.Suggest(s.Team[0]);
                if (dest >= 0)
                    Go(s, dest);
                else
                    Steps(s, 35);
                if (dest == 9)
                {
                    keys[0] = new Keys { Cargo = s.NeedItem(s.Team[0]) + 1 };
                    Steps(s, 1);
                }
                if (dest == 18 && s.BeltTime > 0)
                    Steps(s, 20);
            }
            Console.WriteLine($"Day {day} | {s.Gross}/{s.Goal} {s.Served} drinks, wallet {career.Cash} stars {s.DayStars}");
            Assert(s.Win && career.Day == day + 1, "level clear");
        }
        s = new Shift(new Shop());
        s.Start();
        s.Finish();
        Assert(s.Shop.Day == 1 && s.IsLost, "loss");
        s = new Shift(new Shop());
        s.Team[1].Online = true;
        s.Start();
        int goal = s.Goal;
        s.Team[1].Cup = new Cup { Mask = 3 };
        s.Depart(1);
        Assert(s.Goal < goal && s.Tray.Mask == 3, "depart");
        Coop.Test();
        Flow.Test();
        Journey.Test();
        Journey.Marks();
        VoyageCheck.Test();
        Net();
        Flow.Relay();
        Console.WriteLine("OK " + asserts);
    }
    static void Net()
    {
        Assert(Room.ParseInvite("BOBA3 LAN 127.0.0.1:27829 TEA44", out var addr, out var code, out var via) && addr == "127.0.0.1:27829" && code == "TEA44" && !via, "direct invite");
        Assert(Room.ParseInvite("BOBA3 RELAY example.org BUBBKE88", out _, out _, out via) && via, "relay invite");
        Assert(!Room.ParseInvite("BOBA3 LAN invalid:500000 zzz", out _, out _, out _), "bad invite");
        var host = new Shift(new Shop());
        var server = new Room(host);
        Assert(server.Listen(0, "TEA44"), "host");
        var cs = new Shift[3];
        var room = new Room[3];
        string address = "127.0.0.1:" + server.Address.Split(':')[1];
        void Frame(int n)
        {
            while (n-- > 0)
            {
                server.Pump(.01666f);
                server.Send(default);
                host.Tick(1f / 60, server.Inputs);
                for (int j = 0; j < 3; j++)
                {
                    if (room[j] == null || room[j].Disposed)
                        continue;
                    room[j].Pump(.01666f);
                    room[j].Send(default);
                }
                System.Threading.Thread.Sleep(1);
            }
        }
        for (int j = 0; j < 3; j++)
        {
            cs[j] = new Shift(new Shop());
            room[j] = new Room(cs[j]);
            room[j].Join(address, "TEA44");
            Frame(60);
            Assert(room[j].Connected && room[j].Me == j + 1, "join " + room[j].Error);
        }
        using (var overflow = new Room(new Shift(new Shop())))
        {
            overflow.Join(address, "TEA44");
            for (int i = 0; i < 70; i++)
            {
                Frame(1);
                overflow.Pump(.01666f);
                overflow.Send(default);
            }
            Assert(overflow.Error.Contains("满员"), "full " + overflow.Error);
        }
        host.Start(1234);
        Frame(10);
        Assert(cs[2].Count == 4 && server.Connections == 3, "4 clients");
        room[0].Send(new Keys { Walk = true, Station = 0 });
        Frame(160);
        Assert(host.Team[1].Cup.Mask == 1 && cs[1].Team[1].Cup.Mask == 1, "host & client replica");
        // Both remote throwers start on different sides of the counter.
        for (int i = 0; i < 4; i++)
        {
            var p = host.Team[i];
            p.X = new[] { -5.1f, -3.2f, 5.1f, 3.2f }[i];
            p.Y = 1.88f;
            p.Vx = p.Vy = 0;
            p.Walking = false;
        }
        host.Team[1].Cup = new Cup { Mask = 3, Hands = 2, Progress = .352f };
        host.Team[3].Cup = new Cup { Mask = 7, Hands = 8, Progress = 1, Pressed = true, Iced = true };
        Frame(9);
        room[0].Send(new Keys { Toss = true });
        room[2].Send(new Keys { Toss = true });
        Frame(17);
        foreach (var replica in cs)
            Assert(replica.Throws[1].Active && replica.Throws[3].Active && replica.Throws[1].Receiver == 0 &&
                   replica.Throws[3].Receiver == 2 && replica.Throws[3].Drink.Iced, "two remote throws replicated");
        Frame(46);
        foreach (var replica in cs)
            Assert(replica.Team[0].Cup.Progress == .352f && replica.Team[2].Cup.Iced &&
                   !replica.Team[1].Cup.Full && !replica.Team[3].Cup.Full, "two remote catches replicated");
        Console.WriteLine("Two simultaneous remote throws: trajectory, ingredients, ice and catches agree across all replicas");
        host.Interact(0, 6, .017f, true);
        Frame(12);
        room[2].Send(new Keys { Claim = host.Tickets[0].Id });
        Frame(25);
        Assert(host.Tickets[0].Assigned == 3 && cs[0].Tickets[0].Assigned == 3, "replicate mark");
        room[2].Dispose();
        Frame(25);
        Assert(host.Tickets[0].Assigned == -1 && cs[0].Tickets[0].Assigned == -1, "disconnect releases marker");
        Assert(host.Count == 3 && cs[1].Count == 3, "leave");
        using (var late = new Room(new Shift(new Shop())))
        {
            late.Join(address, "TEA44");
            for (int i = 0; i < 60; i++)
            {
                Frame(1);
                late.Pump(.01666f);
                late.Send(default);
            }
            Assert(late.Error.Contains("正在营业"), "mid-shift admission");
        }
        host.Finish();
        Frame(20);
        using (var again = new Room(new Shift(new Shop())))
        {
            again.Join(address, "TEA44");
            for (int i = 0; i < 60; i++)
            {
                Frame(1);
                again.Pump(.01666f);
                again.Send(default);
            }
            Assert(again.Connected && again.Me == 3, "rejoin after closing");
        }
        Assert(cs[0].Stage == Stage.Report, "result");
        foreach (var cl in room)
            cl.Dispose();
        server.Dispose();
        Console.WriteLine("TCP loopback: 4 sockets, full lobby, remote input, disconnect, results OK");
    }
}
