#if PLAYTHROUGH
using System;
using System.IO;
using System.Linq;
using Boba;
// QA: four independent native game processes. Navigate by screen coordinates and
// human controls only. No editing timers, inventory, peers, worker state or results.
static class Playthrough
{
    static string file, pinFile, relay = "";
    static int seat, step, lastServed = -1, cycle, chosen, taps;
    static float stageOut;
    static bool tookStage, triedCatch, tookPrint;
    static int lastShake, played, lastSupport;
    static bool cloud, ended, photographed, groupPhoto;
    public static string Photo;
    static float t, last, quiet;
    public static bool Running;
    public static void Init(string[] args)
    {
        int idx = Array.IndexOf(args, "--bot");
        if (idx < 0 || idx + 2 >= args.Length || !int.TryParse(args[idx + 1], out seat) || seat < 0 || seat > 3) return;
        string dir = args[idx + 2];
        Directory.CreateDirectory(dir);
        // Keep the real F8 photo path isolated from the player’s profile.
        Storage.Folder = Path.Combine(dir, "profiles", seat.ToString());
        int via = Array.IndexOf(args,"--via");
        if (via >= 0 && via + 1 < args.Length) relay = args[via + 1];
        cloud = Array.IndexOf(args,"--cloud") >= 0;
        pinFile = Path.Combine(dir, "pin.txt");
        file = Path.Combine(dir, seat + ".log");
        Running = true;
        File.WriteAllText(file, "process " + Environment.ProcessId + " started\n");
    }
    static void Log(string text) => File.AppendAllText(file, t.ToString("0.00") + " " + text + "\n");
    static Frame Click(int x, int y, string type = "")
    {
        quiet = t + .145f;
        return new Frame { Click = true, MouseX = x, MouseY = y, Type = type };
    }
    static Frame Hit(Point pt) => Click((int)pt.X, (int)pt.Y);
    public static Frame Next(WorldApp app, float dt)
    {
        t += dt;
        var s = app.Game; var net = app.Net; var p = s.Team[net.Me]; var idle = new Frame();
        if (t > 323) { Log("FAIL timeout"); app.Quit = true; return idle; }
        if (t - last >= 2)
        {
            last = t;
            Log($"id={net.Me} page={app.Screen}/{app.PlanPage} stage={s.Stage} active={s.Count} ready={net.Ready} delay={net.RoundTripMs} meet={s.SceneState} orders={s.Tickets.Count} gross={s.Gross}/{s.Goal} held={p.Cup.Mask} seal={p.Cup.Sealed} tray={s.Tray.Mask} walk={p.Auto}/{p.Walking} pos={p.X:0.0},{p.Y:0.0} box={p.Crate} pick={app.Picking} error={net.Error}");
        }
        if (t < quiet || t < .3f) return idle;
        if (s.Stage == Stage.Report)
        {
            if (!ended)
            {
                Log($"RESULT players={s.Count} gross={s.Gross} goal={s.Goal} served={s.Served} coop={s.Together} stars={s.DayStars} tips={s.Coop} belt={s.BeltCount} stamps={s.EventProgress} fixes={s.FastRepair} refills={s.Deliveries} boss={s.BossStep} visit={s.Choice} double={s.PerfectServed} flips={s.FlipServed} harmony={s.DuetServed} extra={s.ShowTips}");
                ended = true; quiet = t + (seat == 0 ? .39f : .95f);
                if (seat==0) return new Frame{Portrait=true};
            }
            else if (seat==0 && !tookPrint)
            {
                tookPrint=true;
                quiet=t+2.58f;
                if(!app.InPortrait) {Log("FAIL missing portrait"); return idle;}
                return new Frame{Shutter=true};
            }
            else app.Quit = true;
            return idle;
        }
        if (app.Screen == 0)
        {
            if (seat == 0) return cloud ? Click(266,471) : Click(369,631);
            if (File.Exists(pinFile)) { step = 0; return Click(265,556); }
            return idle;
        }
        if (app.Screen == 3)
        {
            if (relay == "") return Click(719,269);
            if (step++ == 0) return Click(782,418,relay);
            return Click(720,612);
        }
        if (app.Screen == 1)
        {
            if (net.Connecting) return idle;
            if (step == 0)
            {
                string invite = File.ReadAllText(Path.Combine(Path.GetDirectoryName(pinFile),"invite.txt"));
                step = 1; Log("pasted invitation"); return Click(780,411,invite);
            }
            if (step++ == 1) return Click(724,605);
            if (step > 15) { Log("FAIL admission " + net.Error); app.Quit = true; }
            return idle;
        }
        if (seat == 0 && net.Pin.Length > 0 && !File.Exists(pinFile))
        {
            File.WriteAllText(Path.Combine(Path.GetDirectoryName(pinFile),"invite.txt"),cloud || relay != "" ? net.Invite : net.Invite.Replace(net.Address,"127.0.0.1"));
            File.WriteAllText(pinFile,net.Pin); Log("listening");
        }
        if (s.Talking)
        {
            if (s.Votes[net.Me] == 0) return Click(972, net.Me switch{1 => 316, 3 => 527, _ => 416});
            if (seat == 0 && s.Votes.All(b => b>0))
            {
                if (!groupPhoto)
                {
                    Photo=Path.Combine(Path.GetDirectoryName(file),"vote.png");
                    groupPhoto=true;
                    quiet=t+.4f;
                    Log("All partners have voted");
                    return idle;
                }
                return Click(1147,689);
            }
            return idle;
        }
        int id = net.Me;
        if (s.Stage == Stage.Plan && app.AtStreet)
        {
            var b=s.Street;
            if (b.Result)
            {
                if (stageOut==0)
                {
                    Log($"BAND total={b.Total} pairs={b.Pairs} gift={b.Gift} mine={b.ProgressAt(id)} best={s.Shop.ConcertBest(s.Chapter)} players={s.Count}");
                    stageOut=t+.84f;
                }
                if (t>=stageOut) return Click(1126,61);
                return idle;
            }
            if (s.Count!=4 || b.Members!=15) return idle;
            if (!b.Live) return id==0 ? Click(982,710) : idle;
            if (!b.Playing) return idle;
            int bar=b.Bar;
            float f=b.Progress-bar;
            for (int q=0; q<2; q++)
            {
                int bit=1<<(bar*2+q);
                float at=id==1 && bit==1 ? .036f : Tempo.At(b.Pattern(bar),q)-.045f;
                if ((taps&bit)!=0 || f<at) continue;
                taps|=bit;
                return id%2==0 ? new Frame{Beat=true} : Click(994,706);
            }
            if (!tookStage && bar==1 && f>.39f) { Log("on stage together"); tookStage=true; }
            return idle;
        }
        if (s.Stage==Stage.Open && !app.Picking && !net.Connecting)
        {
            int catchId=s.ToCatch(id);
            if (catchId>=0)
            {
                ref var a=ref s.Throws[catchId];
                if (a.Remaining/a.Duration < .65f && !triedCatch)
                {
                    triedCatch=true;
                    Log("tap catch");
                    return new Frame{Beat=true};
                }
                return idle;
            }
            triedCatch=false;
            int assist=s.ToHelp(id);
            if (assist>=0)
            {
                var other=s.Team[assist];
                if (other.MixId!=lastSupport && Tempo.Good(other.Cup.Pattern,other.Cup.Progress))
                {
                    lastSupport=other.MixId;
                    return new Frame{Beat=true};
                }
            }
            if(p.Shaking && !p.Cup.Sealed)
            {
                if (lastShake!=p.MixId) { played=0; lastShake=p.MixId; }
                int side=Tempo.Nearest(p.Cup.Pattern,p.Cup.Progress);
                if ((played & (1<<side))==0 && p.Cup.Progress>=Tempo.At(p.Cup.Pattern,side)-.053f)
                {
                    played |= 1<<side;
                    return side==0 ? new Frame{Beat=true} : Click(1051,693);
                }
                return idle;
            }
        }
        if (net.InTransit || net.Connecting || p.Walking) return idle;
        if (s.Stage == Stage.Plan)
        {
            if (cycle < id + 1) { cycle++; return Click(91 + 122 * id, 715); }
            if (net.MyDuty != id + 1 || p.Duty != id + 1) return idle;
            if (id == 1 && p.Record.Boxes == 0)
            {
                if (app.Picking) return Click(395,367);
                if (p.Loaded) return Hit(app.MarketPoint(Plaza.Dock));
                return Hit(app.MarketPoint(Plaza.Vendor));
            }
            if (app.PlanPage < 0) return Hit(app.MarketPoint(Plaza.Gate));
            if (seat == 0)
            {
                if (s.Count == 4 && net.Ready == 15 && !s.CargoInTransit && s.Team[1].Record.Boxes > 0 &&
                    s.Team.Select((a,i)=>a.Duty == i+1).All(v=>v))
                    return Click(1174,713);
            }
            else if (!net.ClientReady) return Click(1174,713);
            return idle;
        }
        if (seat == 0 && s.Elapsed >= 19 && !app.Picking && !photographed && (p.Loaded || s.Elapsed >= 40)) { photographed=true; Photo=Path.ChangeExtension(file,".png"); }
        if (seat == 0 && s.Win)
        {
            if (app.Picking) return new Frame { Cancel=true };
            // Walking into a shelf on the exact frame that meets the goal can
            // open the stock dialog first. Read the real menu before confirming.
            if (!app.ClosingShift) return Click(87,687);
            return Click(845,481);
        }
        for (int i=0; i<4; i++) if(s.Team[i].Duty!=i+1) { Log("FAIL role "+i); app.Quit=true;return idle; }
        if (lastServed != s.Served) { lastServed=s.Served; Log($"served={s.Served}, gross={s.Gross}"); }
        Frame At(int i) => Hit(app.StationPoint(i,true));
        if (app.Picking)
        {
            int supply = chosen > 0 ? chosen - 1 : s.NeedItem(p);
            chosen = 0;
            if (s.Shop.Stock[supply] >= s.Shop.Tank) return new Frame { Cancel=true };
            return new Frame { Ping=supply };
        }
        if (p.Loaded) return At(p.Cargo);
        if (id == 0)
        {
            if (s.Broken) return At(16);
            if (s.Praise) return new Frame { Rally=true };
            if (s.Queue > 0 && s.Tickets.Count < 2) return At(6);
            for (int i=0;i<s.Shop.Inputs;i++)
                if (s.Shop.Stock[i] <= 2 && !s.Carried(i)) { chosen=i+1; return At(9); }
            return idle;
        }
        if (s.Tickets.Count == 0) return idle;
        if (id == 1)
        {
            int busy = (s.Tray.Full?1:0) + (s.Team[2].Cup.Full?1:0) + (s.Team[3].Cup.Full?1:0) + (s.Belt.Full?1:0);
            if (busy >= s.Tickets.Count) return idle;
            int mask = Menu.Drinks[s.Tickets[busy].Recipe].Mask;
            if (p.Cup.Mask == mask)
                return !s.Tray.Full && !s.Team[2].Cup.Full ? At(7) : idle;
            if ((p.Cup.Mask & mask) != p.Cup.Mask) return new Frame { Dump=true };
            for (int i=0;i<6;i++)
                if ((mask & (1<<i)) != 0 && (p.Cup.Mask & (1<<i)) == 0)
                    return s.Shop.Stock[i] > 0 ? At(i) : idle;
        }
        if (id == 2)
        {
            if (p.Cup.Full && !p.Cup.Sealed) return At(p.X < 0 ? 10 : 11);
            if (p.Cup.Sealed && s.Chapter == 2 && !s.Belt.Full && !s.Team[3].Cup.Full) return At(17);
            if (p.Cup.Sealed && s.Chapter != 2 && s.CanPass(id,3)) return Click(116,379);
            if (p.Cup.Sealed && !s.Tray.Full && s.Chapter != 2 || !p.Cup.Full && s.Tray.Full && !s.Tray.Sealed) return At(7);
        }
        if (id == 3)
        {
            if (p.Cup.Sealed)
            {
                var order = s.Match(p.Cup,-1,id);
                return order == null ? new Frame{Dump=true} : At(s.OrderStation(order,p.Cup));
            }
            if (!p.Cup.Full && s.Belt.Full && s.BeltTime <= 0) return At(18);
            if (s.Tray.Sealed && !p.Cup.Full) return At(7);
            if (s.Chapter!=2 && !p.Cup.Full && !s.Tray.Full && s.Team[2].Cup.Full && !s.CanPass(2,id))
                return At(7);
        }
        return idle;
    }
}
#endif
