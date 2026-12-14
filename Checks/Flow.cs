using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using Boba;

static class Flow
{
    static void Verify(bool value, string name)
    {
        if (!value)
            throw new Exception("Flow: " + name);
    }
    public static void Test()
    {
        var board = new Canvas();
        board.Load("Game/Art");
        using (var app = new WorldApp(board, new[] { "--bot" }))
        {
            void Step(Frame frame = null, int count = 1)
            {
                while (count-- > 0)
                    app.Update(frame ?? new Frame(), 1f / 60);
            }
            void Click(int x, int y)
            {
                Step(new Frame { MouseX = x, MouseY = y, Click = true });
                Step();
            }
            ShakeAndServe(app, Step, Click);
        }
        Console.WriteLine("Mouse UI: shop, manual price, order, mix, serve, pause, report, next day OK");
    }
    static void ShakeAndServe(WorldApp app, Action<Frame, int> step, Action<int, int> tap)
    {
        var s = app.Game;
        step(null, 1);
        tap(230, 385);
        Verify(app.Screen == 2, "open store");
        void Walk(int station, bool market = false)
        {
            var pos = market ? app.MarketPoint(station) : app.StationPoint(station, true);
            Move((int)pos.X, (int)pos.Y);
            step(null, 1);
        }
        Walk(Plaza.Vendor, true);
        tap(407, 366);
        Verify(s.Team[0].Loaded && s.Shop.Pending[0] == 6 && s.Shop.Stock[0] == 8, "box is not teleported");
        Walk(Plaza.Dock, true);
        Verify(s.Shop.Reserve[0] == 6 && !s.Team[0].Loaded, "unload pack");
        Walk(Plaza.Price, true);
        Verify(app.PlanPage == -1, "pricing locked day one");
        Walk(Plaza.Gate, true);
        tap(1105, 705);
        Verify(s.Stage == Stage.Open, "open doors");
        void Move(int x, int y)
        {
            tap(x, y);
            int n = 330;
            while (s.Team[0].Walking && n-- > 0)
                step(null, 1);
            Verify(n > 0, "autowalk");
        }
        int clicks = 0;
        while (s.Gross < s.Goal && clicks++ < 140)
        {
            if (s.Queue == 0)
            {
                step(null, 15);
                continue;
            }
            Walk(6);
            Verify(s.Tickets.Count == 1, "ticket");
            int r = s.Tickets[0].Recipe;
            Walk(0);
            Walk(1);
            if (r == 1)
                Walk(2);
            Walk(10);
            Verify(s.Team[0].Cup.Sealed, "cup sealed");
            Walk(8);
            Verify(s.Tickets.Count == 0, "served");
        }
        Verify(s.Gross >= s.Goal, "quota");
        step(new Frame { Cancel = true }, 1);
        float pause = s.Time;
        step(null, 41);
        Verify(Math.Abs(pause - s.Time) < .001, "paused");
        step(new Frame { Cancel = true }, 1);
        step(null, 9400);
        Verify(s.Stage == Stage.Report && s.Shop.Day == 2, "report");
        tap(920, 679);
        Verify(s.Stage == Stage.Plan && s.Shop.Inputs == 3, "day two");
        step(null, 1);
        Walk(Plaza.Price, true);
        tap(1321, 266);
        Verify(s.Shop.Prices[0] == 13, "raise price");
    }
    public static void Relay()
    {
        var launch = new ProcessStartInfo("node", "Relay/BobaRelay.cjs 29347 127.0.0.1")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using (var proc = Process.Start(launch))
            try
            {
                string first = proc.StandardOutput.ReadLine();
                Verify(first != null && first.Contains("listening"), "server: " + first);
                var game = new Shift(new Shop());
                var copy = new Shift(new Shop());
                using (var host = new Room(game))
                using (var peer = new Room(copy))
                {
                    float dt = 1f / 60;
                    void Frames(int n)
                    {
                        for (int i = 0; i < n; i++)
                        {
                            host.Pump(dt);
                            host.Send(default);
                            game.Tick(dt, host.Inputs);
                            peer.Pump(dt);
                            peer.Send(default);
                            Thread.Sleep(1);
                        }
                    }
                    host.Relay("127.0.0.1:29347");
                    Frames(25);
                    Verify(peer.Join("127.0.0.1:29347", host.Pin, true), "join via relay");
                    Frames(90);
                    Verify(peer.Connected && host.Connections == 1, "relay paired " + peer.Error);
                    game.Start(9);
                    Frames(11);
                    peer.Send(new Keys { Station = 1, Walk = true });
                    Frames(120);
                    Verify(copy.Team[peer.Me].Cup.Mask == 2 && game.Team[peer.Me].Cup.Mask == 2, "remote pickup");
                    Console.WriteLine("Private Node relay: handshake, remote movement and fresh milk pickup OK");
                }
            }
            finally { if (!proc.HasExited) proc.Kill(); proc.WaitForExit(); }
    }
}
