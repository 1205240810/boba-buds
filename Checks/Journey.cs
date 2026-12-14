using Boba;
using System;
using System.IO;

static class Journey
{
    static void Verify(bool ok, string detail)
    {
        if (!ok)
            throw new Exception("Journey: " + detail);
    }
    public static void Test()
    {
        var dir = Storage.Folder;
        Storage.Folder = Path.Combine(dir, "FreshProfile");
        try
        {
            Canvas ui = new();
            ui.Load("Game/Art");
            using (var client = new WorldApp(ui, Array.Empty<string>()))
            {
                void Step(Frame f = null) => client.Update(f ?? new Frame(), 1f / 60);
                void Tap(int x, int y)
                {
                    Step(new Frame { MouseX = x, MouseY = y, Click = true });
                    Step();
                }
                Step();
                Tap(230, 380);
                var state = client.Game;
                var shop = state.Shop;
                Verify(client.JournalPage == 5 && shop.Day == 1 && !Storage.Exists, "new shop intro");
                Tap(341, 631);
                Verify(client.JournalPage == 0 && shop.Letters == 1 && Storage.Exists, "accept store and save");
                void Visit(int i)
                {
                    var pos = client.MarketPoint(i);
                    Tap((int)pos.X, (int)pos.Y);
                    int ticks = 400;
                    while (state.Team[0].Walking && --ticks > 0) Step();
                    Step();
                    Verify(ticks>0 && state.MarketNear(state.Team[0])==i,"arrive " + i);
                }
                for (int day = 1; day <= Voyage.Total; day++)
                {
                    Verify(state.Stage == Stage.Plan && shop.Day == day, "next day " + day);
                    Visit(Plaza.Gate);
                    Tap(1152, 707);
                    if (state.Stage != Stage.Open)
                        Tap(1152, 707);
                    Verify(state.Stage == Stage.Open, "start day " + day);
                    // Full shifts are covered by the 48-day simulation. Here isolate the
                    // player-facing closing, branch choices, interludes and saved transitions.
                    state.Gross = 2 * state.Goal;
                    if (state.Boss) state.BossStep = 3;
                    state.Time = .01f;
                    Step();
                    Step();
                    Verify(state.Stage == Stage.Report && shop.Day == day + 1, "report " + day);
                    Tap(906, 683);
                    Verify(client.JournalPage == (day % Voyage.Length == 0 ? 5 : 0), "letter timing " + day);
                    if (day % Voyage.Length != 0)
                        continue;
                    if (day < Voyage.Total)
                    {
                        Tap(456, 536);
                        Verify(shop.Modes[day / Voyage.Length - 1] == 1, "delegate supply " + day);
                    }
                    Tap(327, 636);
                    Verify(client.JournalPage == 0 && !shop.OpenLetter, "close letter " + day);
                    var disk = Storage.Load();
                    Verify(disk.Day == shop.Day && disk.Letters == shop.Letters && disk.BranchCount == Math.Min(3, day / Voyage.Length), "saved progress day " + day);
                }
                Visit(Plaza.Branch);
                Tap(1230, 226);
                Verify(shop.Stores[0] == 2 && Storage.Load().Stores[0] == 2, "upgrade branch");
                Tap(120, 66);
                Visit(Plaza.Map);
                Tap(222, 260);
                Tap(1302, 247);
                Verify(shop.Day == 1 && shop.Progress == 49, "replay an old day");
                Visit(Plaza.Map);
                Tap(656, 734);
                Verify(shop.Day == 49 && shop.BranchCount == 3, "continue endless");
                Tap(1388, 61);
                Verify(client.Screen == 0, "back to title");
            }
            using (var resume = new WorldApp(ui, Array.Empty<string>()))
            {
                resume.Update(new Frame { Enter = true }, 1f / 60);
                Verify(resume.Screen == 2 && resume.JournalPage == 0 && resume.Game.Shop.Day == 49 && resume.Game.Shop.Letters == 31, "resume after epilogue");
                Verify(resume.Game.Shop.Diary.Count == 7, "rolling cash book");
            }
            Console.WriteLine("Fresh production profile: intro, 48 closing screens, milestones, delegation, map replay + resume OK");
        }
        finally { Storage.Folder = dir; }
    }
    public static void Marks()
    {
        var ui = new Canvas();
        ui.Load("Game/Art");
        using var app = new WorldApp(ui, new[] { "--bot", "--day", "1", "--play", "--four" });
        var s = app.Game;
        foreach (var o in s.Tickets)
            o.Assigned = -1;
        s.Tickets[0].Recipe = 0;
        s.Tickets[1].Recipe = 1;
        var p = s.Team[0];
        p.Cup = new Cup { Mask = 3 };
        void Tap(int x)
        {
            app.Update(new Frame { MouseX = x, MouseY = 47, Click = true }, 1f / 60);
            app.Update(new Frame(), 1f / 60);
        }
        Tap(611);
        Verify(s.Tickets[1].Assigned == 0 && s.Suggest(p) == 2, "prefer marked pearl tea over completed plain tea");
        app.Net.Inputs[1] = new Keys { Claim = s.Tickets[1].Id };
        app.Update(new Frame(), 1f / 60);
        Verify(s.Tickets[1].Assigned == 0, "simultaneous markers");
        Tap(391);
        Verify(s.Tickets[1].Assigned == -1 && s.Tickets[0].Assigned == 0, "transfer claim");
        Tap(391);
        Verify(s.Tickets[0].Assigned == -1, "toggle off");
        app.Net.Inputs[1] = new Keys { Claim = s.Tickets[0].Id };
        app.Update(new Frame(), 1f / 60);
        p.Cup = new Cup { Mask = 3, Progress = 1 };
        s.Interact(0, 8, .017f, true);
        Verify(s.Served == 8 && s.Tickets.Count == 3, "teammate may fulfill any marked order");
        Console.WriteLine("Cooperative markers: claiming, priority, release, conflict and unrestricted handoff OK");
    }
}
