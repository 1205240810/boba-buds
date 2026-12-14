using System;
using Godot;

namespace Boba;

public partial class Island
{
    void TestPhysics()
    {
        int checks = 0;
        try
        {
            var s = app.Game;
            var input = new Keys[4];
            s.ReturnToTown();
            BindWorld();
            for (int src = 0; src < Plaza.Count; src++)
            for (int dst = 0; dst < Plaza.Count; dst++)
            {
                s.Shop.Peak = Voyage.Total;
                var x = s.Team[0];
                x.X = Layout.Town.X[src];
                x.Y = Math.Sign(Layout.Town.Y[src]) * 2.52f;
                input[0] = new Keys { Walk = true, Station = dst };
                int frames = 340, before = x.VisitSerial;
                do { s.Tick(1f / 60, input); } while (x.Walking && --frames > 0);
                if (x.VisitSerial == before || x.Visit != dst) throw new Exception($"plaza error {src} -> {dst}");
                checks++;
            }
            GD.Print("JOLT_MARKET ", checks);
            foreach (int mask in new[] { 0, 31, 63 })
                for (int day = 1; day <= Voyage.Total; day++)
                {
                    s.Stage = Stage.Plan;
                    s.Shop.Day = day;
                    s.Shop.Owned = s.Shop.Active = mask;
                    s.Start(713);
                    BindWorld();
                    var p = s.Team[0];
                    void Go(int k)
                    {
                        input[0] = new Keys { Walk = true, Station = k };
                        int left = 470;
                        do
                        {
                            s.Time = s.Duration - 1;
                            s.SpillNext = 999;
                            s.Fault = 48;
                            s.Tick(1f / 60, input);
                        } while (p.Walking && --left > 0);
                        if (left == 0 || s.Nearest(p) != k)
                            throw new InvalidOperationException($"day {day} test {checks} station={k} nearest={s.Nearest(p)} xy=({p.X},{p.Y}) target=({p.Tx},{p.Ty})");
                        checks++;
                    }
                    for (int i = 0; i < Menu.StationCount; i++)
                    if (s.Unlocked(i))
                        for (int j = 0; j < Menu.StationCount; j++)
                        if (s.Unlocked(j))
                        {
                            Go(i);
                            Go(j);
                        }
                    GD.Print("JOLT_MAP ", day, " wings ", s.Shop.Expansion, " visits ", checks);
                }
            GD.Print("JOLT_", TrafficCheck.Run(BindShift));
            GD.Print("PHYSICS_OK ", checks, " paths ", impacts, " contacts");
            GetTree().Quit();
        }
        catch (Exception e) { GD.Print("PHYSICS_FAIL ", e); GetTree().Quit(1); }
    }
}
