using Boba;
using System;

static class TrafficCheck
{
    public static string Run(Action<Shift> attach=null)
    {
        int count=0, bad=0, worst=0;
        var keys=new Keys[4];
        foreach (int day in new[]{1,24,36,48})
        foreach (int width in new[]{0,31,63})
        {
            var b=new Shop{Day=day,Active=width,Owned=width};
            var s=new Shift(b);
            s.Spawn(1,true);
            for(int i=0;i<Menu.StationCount;i++)
            for(int j=i+1;j<Menu.StationCount;j++)
            {
                s.Stage=Stage.Plan; s.Start(day*50+i);
                attach?.Invoke(s);
                if(!s.Unlocked(i)||!s.Unlocked(j)) continue;
                void Route(int seat,int source,int target)
                {
                    var p=s.Team[seat];
                    s.Map.Approach(p, source);
                    p.X=p.Tx;p.Y=p.Ty;
                    keys[seat]=new Keys{Walk=true,Station=target};
                }
                Route(0,i,j); Route(1,j,i);
                int tick=0;
                do { s.Tick(1f/60,keys); tick++; } while ((s.Team[0].Walking||s.Team[1].Walking) && tick<455);
                var a=s.Team[0]; var c=s.Team[1];
                count++;worst=Math.Max(worst,tick);
                if (tick==455 || Math.Abs(a.X)>s.Half || Math.Abs(c.X)>s.Half)
                {
                    if(++bad<=7)Console.WriteLine($"traffic {day} wings={b.Expansion} {i}<->{j}, at {a.X:0.00} {a.Y:0.00} to {a.Tx:0.00} {a.Ty:0.00} and {c.X:0.00} {c.Y:0.00} to {c.Tx:0.00} {c.Ty:0.00}");
                }
            }
        }
        if (bad>0) throw new Exception($"TRAFFIC {bad}/{count} opposing workers did not get through");
        int four=0, blocked=0, longest=0;
        var rnd=new Random(274);
        foreach(int day in new[]{5,24,36,48})
        foreach(int width in new[]{0,31,63})
        {
            var b=new Shop{Day=day,Active=width,Owned=width};
            var s=new Shift(b);
            for(int j=1;j<4;j++)s.Spawn(j,true);
            for(int trial=0;trial<125;trial++) {
                s.Stage=Stage.Plan; s.Start(771);
                attach?.Invoke(s);
                for(int id=0;id<4;id++) {
                    int Pick() { int k; do k=rnd.Next(Menu.StationCount);while(!s.Unlocked(k)); return k; }
                    var p=s.Team[id];
                    int src=Pick();
                    s.Map.Approach(p,src);
                    p.X=p.Tx;p.Y=p.Ty;
                    keys[id]=new Keys{Walk=true,Station=Pick()};
                }
                int tick=0;
                do {s.Tick(1f/60,keys);tick++;} while (Array.Exists(s.Team,p=>p.Walking) && tick<490);
                four++;longest=Math.Max(longest,tick);
                if (tick==490) {
                    if (++blocked<=4) {
                        Console.WriteLine($"four blocked {day} {width} case {trial}");
                        foreach (var p in s.Team)
                            Console.WriteLine($"pos {p.X:0.00},{p.Y:0.00} target {p.Auto} {p.Tx:0.00},{p.Ty:0.00} walking {p.Walking}");
                    }
                }
            }
        }
        if(blocked>0)throw new Exception($"TRAFFIC {blocked}/{four} group routes blocked");
        var result=$"TRAFFIC_OK pairs={count} four={four} worst={Math.Max(longest,worst)} frames";
        Console.WriteLine(result);
        return result;
    }
}
