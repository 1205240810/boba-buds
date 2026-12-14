using Boba;
using System;
class Coop
{
    static void Verify(bool ok, string what)
    {
        if (!ok)
            throw new Exception("Coop: " + what);
    }
    public static void Test()
    {
        var s = new Shift(new Shop());
        var input = new Keys[4];
        for (int j = 1; j < 4; j++)
            s.Spawn(j, true);
        s.Start(33);
        void Frames(int n)
        {
            for (int j = 0; j < n; j++)
                s.Tick(1f / 60, input);
        }
        void Move(int id, int k)
        {
            input[id] = new Keys { Walk = true, Station = k };
        }
        void Go(int id, int k)
        {
            Move(id, k);
            int n = 480;
            do
            {
                Frames(1);
            } while (s.Team[id].Walking && --n > 0);
            Verify(n > 0, "walk " + id + " at " + k);
        }
        s.Shop.Stock[0] = 1;
        for (int j = 0; j < 4; j++)
            Move(j, 0);
        Frames(320);
        int held = 0, stuck = 0;
        foreach (var p in s.Team)
        {
            if (p.Cup.Full)
                held++;
            if (p.Walking)
                stuck++;
        }
        Verify(held == 1 && s.Shop.Stock[0] == 0, "competing for last tea");
        Verify(stuck == 0, "stuck at counter " + stuck);
        s = new Shift(new Shop());
        for (int j = 1; j < 4; j++)
            s.Spawn(j, true);
        s.Start(96);
        Go(0, 6);
        Go(1, 0);
        Go(1, 1);
        Go(1, 7);
        Go(2, 7);
        Go(2, 11);
        Go(2, 7);
        Go(3, 7);
        Go(3, 8);
        Verify(s.Served == 1 && s.Coop == 6 && s.Together == 1 && s.Gross == 12 && s.Shop.Stock[2] == 5, "four person production " + s.Served + " coop " + s.Coop);
        Console.WriteLine("Shared cup: cashier > prep > shaker > delivery OK, collaboration tips " + s.Coop);
        s = new Shift(new Shop());
        s.Spawn(1, true);
        s.Start();
        var a = s.Team[0];
        var b = s.Team[1];
        a.X = -3;
        a.Y = -1.5f;
        b.X = -2;
        b.Y = -1.6f;
        a.Cup = new Cup { Mask = 7, Hands = 1, Progress = .53f };
        input[0] = new Keys { Toss = true };
        Frames(1);
        Verify(!a.Cup.Full && !b.Cup.Full && s.Throws[0].Remaining > .4f, "in flight");
        s.Depart(1);
        Frames(35);
        Verify(s.Tray.Mask == 7 && s.Tray.Progress == .53f, "left during toss");
        s.Spawn(1, true);
        b = s.Team[1];
        b.X = -2;
        b.Y = -1.6f;
        a.Cup = new Cup { Mask = 3, Progress = 1 };
        input[0] = new Keys { Toss = true };
        Frames(1);
        b.Cup = new Cup { Mask = 1 };
        Frames(40);
        Verify(a.Cup.Mask == 3 && b.Cup.Mask == 1 && s.Tray.Mask == 7, "boomerang");
        s.SpillX = a.X;
        s.SpillY = a.Y;
        s.Spill = 5;
        Frames(1);
        Verify(a.Slip > 0 && s.Spill <= 0, "slip");
        Console.WriteLine("Collision, simultaneous purchase, interrupted toss, boomerang, slip OK");

        s = new Shift(new Shop { Day = 19 });
        for (int i = 1; i < 4; i++) s.Spawn(i, true);
        s.Start(102);
        for (int i = 0; i < 4; i++)
        {
            s.Team[i].X = new float[] { -5.2f, -2.1f, 5.6f, 3.3f }[i];
            s.Team[i].Y = 2.03f;
        }
        s.Team[0].Cup = new Cup { Mask = 3, Hands = 1, Progress = .61f };
        s.Team[2].Cup = new Cup { Mask = 7, Hands = 4, Progress = 1, Pressed = true, Iced = true };
        input[0] = input[2] = new Keys { Toss = true };
        Frames(2);
        Verify(s.Throws[0].Active && s.Throws[2].Active && s.Throws[0].Receiver == 1 && s.Throws[2].Receiver == 3, "parallel flights");
        var stream = new System.IO.MemoryStream();
        s.Write(new System.IO.BinaryWriter(stream));
        stream.Position = 0;
        var remote = new Shift(new Shop());
        remote.Read(new System.IO.BinaryReader(stream));
        Verify(remote.Throws[2].Drink.Iced && remote.Throws[2].Drink.Hands == 4 &&
               remote.Throws[0].Drink.Progress == .61f && remote.Throws[0].Remaining == s.Throws[0].Remaining, "parallel flight wire");
        input[3] = new Keys { Walk = true, Station = 5 };
        Frames(14);
        Verify(s.Throws[2].EndX > 4, "moving catch");
        // Cancel walking before taking the next ingredient. Both hands should be free.
        input[3] = new Keys { X = -1 };
        Frames(1);
        input[3] = default;
        Frames(34);
        Verify(s.Team[1].Cup.Mask == 3 && s.Team[1].Cup.Progress == .61f && s.Team[3].Cup.Iced &&
               s.Team[3].Cup.Mask == 7 && !s.Tray.Full && !s.Throws[0].Active && !s.Throws[2].Active, "simultaneous catch");
        Console.WriteLine("Independent throws, moving receiver, ice, progress and mid-flight snapshot OK");
    }
}
