using System;
using System.Linq;
using Boba;

// A full campaign using only the shared input pipeline during service, for
// several independent all-rounders. Each worker waits after walking, chooses
// an actual order and uses the same stations, claims, prices and cash as players.
static class TeamTour
{
    static void Check(bool x, string why) { if (!x) throw new Exception(why); }
    static Keys Walk(int station) => new Keys{ Walk=true, Station=station };
    static Keys Decide(Shift s, int id, bool[] claimed, int[] taken)
    {
        var p=s.Team[id];
        var b=s.Shop;
        if (p.Loaded) return Walk(p.Cargo);
        if (s.Broken && id==0) return Walk(Shift.ServiceBox);
        var cup=p.Cup;
        var ticket=s.Tickets.Find(o=>o.Assigned==id);
        if (ticket==null && cup.Full)
        {
            var fit=s.Tickets.Find(o=>o.Assigned<0 && (Menu.Drinks[o.Recipe].Mask & cup.Mask)==cup.Mask &&
                (!cup.Sealed || Menu.Drinks[o.Recipe].Mask==cup.Mask) && !claimed[o.Id]);
            if(fit==null)return new Keys{Dump=true};
            claimed[fit.Id]=true;
            return new Keys{Claim=fit.Id};
        }
        if (ticket==null)
        {
            var free=s.Tickets.Find(o=>o.Assigned<0 && !claimed[o.Id]);
            if (free==null) return s.Queue>0 && s.Tickets.Count<s.Capacity ? Walk(6) : default;
            claimed[free.Id]=true;
            return new Keys{Claim=free.Id};
        }
        int want=Menu.Drinks[ticket.Recipe].Mask;
        if(!cup.Full) {
            if(s.Tray.Mask==want) return Walk(7);
            if(s.Belt.Mask==want) return Walk(Shift.TakeBelt);
        }
        if (cup.Sealed) {
            int next=s.OrderStation(ticket,cup);
            if(next==7 && s.Tray.Full) return default;
            if(next==Shift.LoadBelt && s.Belt.Full) return default;
            return Walk(next==8 && b.Has(5) && p.X>6 ? 13 : next);
        }
        if ((cup.Mask & want)!=cup.Mask) return new Keys{Dump=true};
        if (cup.Mask==want) return Walk(p.X<0 ? 10 : 11);
        for(int i=0;i<6;i++) {
            if(((cup.Mask^want)&(1<<i))==0) continue;
            if(b.Stock[i]>0) return Walk(i);
            if (s.Carried(i) || taken[i]>0) continue;
            taken[i]=id+1;
            return s.Nearest(p)==9 ? new Keys{Cargo=i+1} : Walk(9);
        }
        return default;
    }
    static void Tour(int n, int seed)
    {
        var b=new Shop();
        var s=new Shift(b);
        var rng=new Random(seed);
        var keys=new Keys[4];
        for(int j=0;j<n;j++) s.Attach(j, Guid.NewGuid(),j);
        float slowest=0;
        int hard=1, boxes=0, total=0, boss=0, misses=0;
        for(int day=1;day<=Voyage.Total;day++)
        {
            Check(b.Day==day,"Progress lost");
            var plan=b.Recommend(s.Predict());
            for(int k=0;k<b.Inputs;k++)
            for(int pack=0;pack<plan.Packs[k] && b.Cash>=b.PackCost(k);pack++) {
                int courier=(k+pack)%n;
                TestSupply.WalkTo(s,keys,Plaza.Vendor,courier);
                keys[courier]=new Keys{Cargo=k+1};
                s.Tick(1f/60,keys);
                Check(s.Team[courier].Loaded,"no paid crate");
                TestSupply.WalkTo(s,keys,Plaza.Dock,courier);
                Check(b.Pending[k]==0,"no delivery");
            }
            for(int j=0;j<6;j++) if(!b.Bought(j) && b.Cash>Menu.DecorCost[j]+110)b.Decorate(j);
            for(int j=0;j<4;j++) if(b.Cash>b.ToolCost(j)+110)b.Research(j);
            s.Start(seed*11+day*71);
            var cooldown=new int[n];
            bool[] claimed=new bool[1024];
            int[] taken=new int[6];
            for(int f=0; f<s.Duration*61 && s.Stage==Stage.Open && !s.Win; f++) {
                if(s.Talking) keys[0].Response=6;
                else {
                    Array.Clear(claimed);Array.Clear(taken);
                    for(int j=0;j<n;j++){
                        var p=s.Team[j];
                        if(p.Walking||p.Slip>0 || --cooldown[j]>0)continue;
                        keys[j]=Decide(s,j,claimed,taken);
                        cooldown[j]=rng.Next(11,25);
                    }
                    if(s.Praise)keys[0].Rally=true;
                }
                s.Tick(1f/60,keys);
            }
            Console.WriteLine($"Team {n} x {day:00} seed {seed}   {s.Elapsed:0.0}/{s.Duration}    {s.Gross}/{s.Goal}    cups {s.Served} refills {s.Deliveries} lost {s.Missed} trials {s.BossStep} wallet {b.Cash}");
            if (!s.Win) {
                foreach (var p in s.Team.Take(n))
                    Console.WriteLine($"debug at {p.X:0.0},{p.Y:0.0} walking={p.Walking} auto={p.Auto} hand={p.Cup.Mask} pressed={p.Cup.Pressed} crate={p.Crate} {p.Message}");
                foreach (var o in s.Tickets)Console.WriteLine($"#{o.Id} actor {o.Assigned}, wants {Menu.Drinks[o.Recipe].Mask}, phase {o.Act}");
                Console.WriteLine($"Belt={s.Belt.Mask} tray={s.Tray.Mask}");
            }
            Check(s.Win,$"Could not clear {day} with {n}");
            if (s.Elapsed/s.Duration>slowest) { hard=day;slowest=s.Elapsed/s.Duration; }
            total+=s.Served; boxes+=s.Deliveries; misses+=s.Missed;
            if (s.Boss) { Check(s.BossStep==3,"boss bypassed");boss++; }
            s.Finish();
            s.ReturnToTown();
        }
        Check(b.Day==Voyage.Total+1 && boss==4 && boxes>0 && b.Roster.Values.All(x=>x.Shifts==48), "Incomplete team");
        Console.WriteLine($"TEAM_OK players={n}, seed={seed}, cups={total}, restocks={boxes}, misses={misses}, tightest={hard} {slowest:P0}, stars={b.MedalsTotal}");
    }
    public static void Run(int seed=391) { for (int n=2;n<=4;n++) Tour(n,seed); }
}
