using Boba;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;

static class VoyageCheck
{
    static int checks;
    static void Require(bool ok, string msg)
    {
        checks++;
        if (!ok)
            throw new Exception("Voyage: " + msg);
    }
    static void TestImport()
    {
        var prior = Storage.Folder;
        Storage.Folder = Path.Combine(prior, "Save-v1");
        Directory.CreateDirectory(Storage.Folder);
        byte[] file;
        using (var data = new MemoryStream())
        {
            using var writer = new BinaryWriter(data, Encoding.UTF8, true);
            writer.Write(0x54454103);
            foreach (int n in new[] { 9, 467, 12, 123, 24, 14, 29, 25 })
                writer.Write(n);
            foreach (int n in new[] { 4, 9, 13, 21, 27, 17 })
                writer.Write(n);
            for (int j = 0; j < 12; j++)
                writer.Write(Menu.Drinks[j].Price + (j % 2 == 1 ? 2 : -1));
            foreach (int n in new[] { 17, 52, 36, 9 })
                writer.Write(n);
            uint hash = 2166136261;
            foreach (byte b in data.ToArray())
                hash = unchecked((hash ^ b) * 16777619);
            writer.Write(hash);
            file = data.ToArray();
        }
        Require(file.Length == 128, "v1 length");
        File.WriteAllBytes(Storage.OldName, file);
        var shop = Storage.Load();
        Require(shop.Day == 25 && shop.Progress == 25 && shop.Cash == 467 && shop.Owned == 29 && shop.Active == 25, "v1 campaign");
        Require(shop.Records.Sum() == 0 && shop.MedalsTotal == 8 && shop.BranchCount == 2 && shop.Total(5) == 17, "v1 route");
        Require(shop.Prices[3] == 16 && shop.XP[1] == 52 && shop.Stars == 24 && shop.TotalServed == 123, "v1 skills");
        Require(shop.Select(5) && shop.Progress == 25 && shop.Manage(0, true) && shop.Manage(1, false) && shop.Research(0), "new upgrades");
        shop.Interior = 1;
        shop.Outfit = 2;
        shop.Stamps = 127;
        shop.Letters = 3;
        Require(Storage.Save(shop), "save after migration");
        shop = Storage.Load();
        Require(shop.Progress == 25 && shop.Day == 5 && shop.Tools[0] == 1 && shop.Stores[0] == 2 && shop.Modes[1] == 0, "upgrade persistence");
        Require(shop.Interior == 1 && shop.Outfit == 2 && shop.BadgeCount == 7 && shop.Letters == 3, "customization persistence");
        shop.Cash += 20;
        Require(Storage.Save(shop), "second save");
        var changed = File.ReadAllBytes(Storage.FileName);
        changed[^26] ^= 3;
        File.WriteAllBytes(Storage.FileName, changed);
        var recovered = Storage.Load();
        Require(recovered.Cash == shop.Cash - 20 && recovered.Day == 5 && Storage.Warning.Length > 0, "v2 backup");
        var previous = File.ReadAllBytes(Storage.FileName + ".bak");
        recovered.Cash += 39;
        Require(Storage.Save(recovered) && Storage.Load().Cash == recovered.Cash, "write after recovery");
        Require(File.ReadAllBytes(Storage.FileName + ".bak").SequenceEqual(previous), "original backup preserved after corrupt save");
        Require(File.ReadAllBytes(Storage.OldName).SequenceEqual(file), "old save unchanged");
        Storage.Folder = prior;
        Console.WriteLine("v1 import, new profile + independent backup recovery OK");
    }
    static byte[] Encode(Shift s)
    {
        using var stream = new MemoryStream();
        s.Write(new BinaryWriter(stream));
        return stream.ToArray();
    }
    static void Wire(Shift s)
    {
        byte[] b = Encode(s);
        var target = new Shift(new Shop());
        target.Read(new BinaryReader(new MemoryStream(b)));
        Require(b.Length < 3800 && Encode(target).SequenceEqual(b), "snapshot day " + s.CurrentDay);
    }
    static void Rules()
    {
        var presses = new Keys[4];
        void Wait(Shift s, float seconds)
        {
            for (int j = 0; j < (int)(60 * seconds); j++)
            {
                if (s.Talking) presses[0].Response = 8;
                s.Tick(1f / 60, presses);
            }
        }
        Shift Begin(int day)
        {
            var shop = new Shop { Day = day, Peak = day, Cash = 1500 };
            Array.Fill(shop.Stock, 8);
            var s = new Shift(shop);
            s.Start(917);
            return s;
        }
        Order Take(Shift s)
        {
            s.Queue = Math.Max(1, s.Queue);
            s.Interact(0, 6, .016f, true);
            return s.Tickets[^1];
        }
        void Prepare(Shift s, Order o)
        {
            s.Team[0].Cup = new Cup { Mask = Menu.Drinks[o.Recipe].Mask, Progress = 1, Hands = 1 };
        }
        void At(Shift s, int i) => s.Interact(0, i, 1f / 60, true);
        for (int day = 1; day <= 2 * Voyage.Total; day++)
        {
            var s = Begin(day);
            var p = s.Team[0];
            Require(s.StationOpen(17) == (s.Chapter == 2), "railway");
            for (int j = 0; j < (s.Boss ? 7 : 5); j++)
            {
                var o = Take(s);
                Prepare(s, o);
                if (s.NeedsTray(o,p.Cup))
                {
                    At(s, 8); Require(p.Cup.Full, "handoff gate");
                    At(s, 7); At(s, 7);
                }
                if (s.NeedsBelt(o,p.Cup))
                {
                    At(s, 8); Require(p.Cup.Full, "belt gate");
                    At(s, 17); Wait(s, 2); At(s, 18);
                }
                if (o.Has(Label.Finish))
                {
                    At(s, 8);
                    Require(p.Cup.Full, "wrong station cannot serve");
                    At(s, 14);
                    Require(p.Cup.Pressed && p.Cup.Iced == o.Has(Label.Ice), "drink modifier");
                }
                if (o.Has(Label.Express))
                {
                    At(s, 8);
                    Require(p.Cup.Full, "refuse regular delivery");
                }
                Wire(s);
                At(s, o.Has(Label.Express) ? 15 : 8);
                Require(!p.Cup.Full && s.Served == j + 1, "correct delivery " + day);
            }
            if (s.Boss) Require(s.BossClear && s.BossStep == 3,"all boss stages");
            if (s.Script is 2 or 10)
                Require(s.Pairs == 2, "paired orders");
            if (s.Script == 4 && !s.Boss)
                Require(s.Trophies == 2, "special guests");
            if (s.Script == 5)
                Require(s.FinishedCount == 4, "cold tea");
            if (s.Script == 6)
                Require(s.ExpressOnTime == 4, "scheduled trips");
            var ticket = Take(s);
            float life = ticket.Life;
            s.Rally();
            Wait(s, 1);
            Require(s.Cheer > 0 && ticket.Life == life, "rally pauses customer patience");
            s.Finish();
            Wire(s);
        }
        var power = Begin(17);
        Wait(power, 28.2f);
        Require(power.Broken, "blackout");
        power.Team[0].Cup = new Cup { Mask = 3, Progress = .47f };
        At(power, 10);
        Require(power.Team[0].Cup.Progress == .47f, "motor halted");
        At(power, 16);
        At(power, 10);
        Require(!power.Broken && power.FastRepair == 1 && power.Team[0].Cup.Progress > .47f, "repair resumes");
        var storm = Begin(41);
        storm.Time = 18;
        storm.Fault = 4;
        storm.Trip = 7;
        Require(storm.WarnOutage, "imminent outage before next float");
        storm.Trip = 2;
        Require(!storm.WarnOutage && storm.OutagePending, "earlier float keeps its timer");
        storm.Time = 13;
        Require(!storm.OutagePending && !storm.WarnOutage, "no last-minute false alarm");
        Wait(storm, 4.2f);
        Require(!storm.Broken && storm.Fault == 0 && !storm.OutagePending, "no negative final countdown or lingering flash");
        var belt = Begin(25);
        Prepare(belt, Take(belt));
        At(belt, 17);
        At(belt, 18);
        Require(belt.Belt.Full && !belt.Team[0].Cup.Full, "travelling");
        Wire(belt);
        Wait(belt, 2);
        At(belt, 18);
        At(belt, 8);
        Require(belt.BeltCount == 1 && belt.Served == 1 && belt.ExtraGross == 6, "belt delivery");
        var truck = Begin(29);
        Wait(truck, 15);
        At(truck, 16);
        At(truck, 16);
        Require(truck.Shipments == 1 && truck.Shop.Stock.All(q => q == 8) && truck.Shop.Reserve.All(q => q == 2), "one delivery per truck");
        var sweep = Begin(5);
        var a = sweep.Team[0];
        sweep.Spill = 3;
        sweep.SpillX = a.X;
        sweep.SpillY = a.Y;
        presses[0] = new Keys { Dash = true };
        Wait(sweep, .034f);
        Require(sweep.Swept == 1 && a.Slip <= 0, "dash cleanup");
        var late = Begin(15);
        var ferry = Take(late);
        Prepare(late, ferry);
        late.Trip = .01f;
        Wait(late, .1f);
        At(late, 15);
        Require(late.ExpressOnTime == 0 && late.Served == 1, "next boat accepts tea without bonus");
        var fire = Begin(39);
        for (int j = 0; j < 3; j++)
        {
            var o = Take(fire);
            Prepare(fire, o);
            if (o.Has(Label.Finish))
                At(fire, 14);
            At(fire, 8);
        }
        Require(fire.FireCount == 1 && fire.Fire > 11, "fireworks");
        var finale = Begin(46);
        for (int j = 1; j <= 3; j++)
        {
            finale.Time = finale.Duration * (1 - (j - .5f) / 3);
            var o = Take(finale);
            Prepare(finale, o);
            if (o.Has(Label.Finish))
            {
                Require(o.Has(Label.Ice) == (j == 1), "changing kiosk");
                At(finale, 14);
            }
            At(finale, j == 3 ? 15 : 8);
        }
        Require(finale.Award, "finale acts");
        Wire(finale);
        var bulk = Begin(29);
        var supplies = bulk.Shop;
        supplies.XP[3] = 4;
        Array.Clear(supplies.Stock);
        int cash0 = supplies.Cash;
        var plan = supplies.Recommend(bulk.Goal);
        Require(plan.Count > 3 && supplies.Cash == cash0 && supplies.Purchases == 0, "forecast alone never buys anything");
        TestSupply.PurchaseAll(supplies, plan);
        Require(supplies.Cash == cash0 - plan.Cost && supplies.Purchases == plan.Cost, "manual packing at quoted price");
        Require(supplies.Recommend(bulk.Goal).Count == 0, "restock enough");
        var replay = Begin(25);
        replay.Finish();
        var shop2 = replay.Shop;
        Require(shop2.Select(1) && !shop2.Select(26), "replay gate");
        replay.Stage = Stage.Plan;
        replay.Start(55);
        replay.Gross = 105;
        replay.FirstDrink = 18;
        replay.Finish();
        Require(shop2.Progress == 25 && shop2.Day == 25 && replay.StampEarned && shop2.Badged(0) && replay.StockBonus == 6 && replay.Dividends == 21, "replay rewards");
        int rec = shop2.Records[0];
        shop2.Select(1);
        replay.Stage = Stage.Plan;
        replay.Start(55);
        replay.Gross = 70;
        replay.FirstDrink = 22;
        replay.Finish();
        Require(shop2.Day == 25 && shop2.Records[0] == rec && shop2.Medals[0] == 3 && !replay.StampEarned, "no duplicate stamp or lost record");
        Console.WriteLine("48 campaign and 48 endless days, replay rewards, equipment, endless and wire parity OK");
    }
    static void ClickCampaign()
    {
        var board = new Canvas();
        board.Load("Game/Art");
        using var app = new WorldApp(board, new[] { "--bot" });
        void Frame(Frame f = null, float dt = 1f / 15)
        {
            app.Update(f ?? new Frame(), dt);
            if (!app.Game.Talking) return;
            for (int i = 0; i < 9; i++) app.Update(new Frame(), 1f/15);
            app.Update(new Frame { MouseX=949,MouseY=414,Click=true },1f/15);
            app.Update(new Frame { MouseX=1133,MouseY=696,Click=true },1f/15);
            Require(app.Game.SceneState==Meeting.Helping,"pick a guest quest");
            app.Update(new Frame(),1f/15);
        }
        void Tap(float x, float y)
        {
            Frame(new Frame { MouseX = x, MouseY = y, Click = true });
            Frame();
        }
        Frame();
        Tap(256, 384);
        var s = app.Game;
        var shop = s.Shop;
        var ages = new List<int>();
        var random = new Random(42);
        void Market(int stop)
        {
            var q = app.MarketPoint(stop);
            Tap(q.X,q.Y);
            int left = 175;
            while (s.Team[0].Walking && --left > 0) Frame();
            Frame();
            Require(left > 0 && s.MarketNear(s.Team[0]) == stop, "walk lobby to " + stop + " tab=" + app.PlanPage);
        }
        for (int day = 1; day <= Voyage.Total; day++)
        {
            Require(shop.Day == day, "click progression " + day);
            var pack = shop.Recommend(s.Predict());
            for (int i = 0; i < shop.Inputs; i++)
            for (int j = 0; j < pack.Packs[i] && shop.Cash >= shop.PackCost(i); j++)
            {
                int before = shop.Total(i);
                Market(Plaza.Vendor);
                Require(app.Picking, "market opens");
                Tap(390 + i % 3 * 320, 369 + (i / 3) * 155);
                Require(s.Team[0].Cargo == i && shop.Pending[i]==6 && shop.Total(i)==before+6, "paid box");
                Market(Plaza.Dock);
                Require(!s.Team[0].Loaded && shop.Pending[i]==0 && shop.Total(i)==before+6,"manually delivered");
            }
            Market(Plaza.Gate);
            Require(app.PlanPage == 0, "gate reached");
            Tap(1132, 708);
            if (s.Stage == Stage.Plan)
                Tap(1134, 714);
            Require(s.Stage == Stage.Open, "open shift");
            Frame();
            int loops = 0;
            while (loops++ < 3700 && s.Stage == Stage.Open)
            {
                if (s.Praise)
                    Frame(new Frame { Rally = true });
                if (s.Win)
                    break;
                if (app.Picking)
                {
                    int need = s.NeedItem(s.Team[0]);
                    Frame(new Frame { Ping = need });
                    Frame();
                    Require(s.Team[0].Loaded || s.Stage == Stage.Report,"take ingredient crate");
                    continue;
                }
                int k = s.Suggest(s.Team[0]);
                if (k < 0 || k == 6 && s.Queue == 0 || k == 18 && s.BeltTime > 0)
                {
                    Frame();
                    continue;
                }
                var spot = app.StationPoint(k, true);
                Tap(spot.X, spot.Y);
                int timeout = 136;
                while (s.Team[0].Walking && s.Stage == Stage.Open && --timeout > 0)
                    Frame();
                Require(timeout > 0, $"click walk day {day} k={k}");
                int idle = 4 + random.Next(8);
                for (int n = 0; n < idle && s.Stage == Stage.Open; n++)
                    Frame();
            }
            Console.WriteLine($"UI {day} elapsed {s.Elapsed:0.0}/{s.Duration} {s.Gross}/{s.Goal} served {s.Served} refills {s.Deliveries} stage {s.Stage} boss {s.BossStep}");
            Require(s.Win, $"UI route day {day} earned {s.Gross}/{s.Goal} orders={s.Tickets.Count} next={s.Suggest(s.Team[0])} cup {s.Team[0].Cup.Mask} left {s.Time}");
            ages.Add((int)s.Elapsed);
            if (s.Stage == Stage.Open)
            {
                Tap(88, 687);
                Tap(821, 474);
            }
            Require(s.Stage == Stage.Report, "early finish");
            Tap(902, 680);
            Frame();
            Require(s.Stage == Stage.Plan, "click tomorrow");
        }
        Require(shop.Progress == 49 && shop.Recipes == 20 && shop.BranchCount == 3, "endless progression");
        Require(shop.Diary.Count == 7 && shop.Diary[0].Day == 42 && shop.Diary[6].Day == 48, "last week");
        Require(Storage.Save(shop) && Storage.Load().Diary[6].Net == shop.Diary[6].Net, "ledger saved");
        Wire(s);
        Tap(613, 66);
        Require(app.JournalPage == 6, "ledger");
        Tap(1192, 99);
        Market(Plaza.Map);
        Require(app.JournalPage == 1, "map");
        Tap(187, 234);
        Tap(1301, 237);
        Require(shop.Day == 1 && shop.Progress == 49, "replay button");
        Market(Plaza.Map);
        Tap(696, 738);
        Require(shop.Day == 49 && app.JournalPage == 0, "return");
        Market(Plaza.Branch);
        Require(app.JournalPage == 2, "branches");
        Tap(1253, 227);
        Require(shop.Stores[0] == 2, "train branch");
        Tap(1070, 294);
        Require(shop.Modes[0] == 1, "stock choice");
        Tap(401, 65);
        Tap(1268, 244);
        Require(shop.Tools[0] == 1, "upgrade");
        Tap(549, 65);
        Tap(1250, 294);
        Tap(997, 694);
        Require(shop.Outfit == 1, "outfit");
        Console.WriteLine("48-day click-through with reaction delays passed. Quota times (s): " + string.Join(", ", ages));
    }
    static void Glyphs()
    {
        var c = new Canvas();
        c.Load("Game/Art");
        var missing = new HashSet<char>();
        foreach (var name in Directory.EnumerateFiles("Game/Core", "*.cs"))
        foreach (char a in File.ReadAllText(name))
            if (a >= 32 && !c.Atlas.ContainsKey(a))
                missing.Add(a);
        Require(missing.Count == 0, "glyphs " + string.Join("", missing));
    }
    public static void Test()
    {
        TestImport();
        Rules();
        ClickCampaign();
        Glyphs();
        Console.WriteLine("Voyage checks " + checks);
    }
}
