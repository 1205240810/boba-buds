using System;
using System.IO;
using System.Linq;
using Boba;

static class RhythmCheck
{
    const float Dt=1f/60;
    static int asserts;
    static void OK(bool pass,string name)
    {
        asserts++;
        if(!pass) throw new InvalidOperationException("Rhythm: "+name);
    }
    static Shift RoundTrip(Shift source)
    {
        using var data=new MemoryStream();
        source.Write(new BinaryWriter(data));
        data.Position=0;
        var copy=new Shift(new Shop());
        copy.Read(new BinaryReader(data));
        OK(data.Position==data.Length,"snapshot length");
        return copy;
    }
    static Keys Tap(TapKind kind,int serial,float at,int partner=0)
    {
        var cmd=new Keys{OnStage=kind is TapKind.Rehearse or TapKind.CountIn};
        cmd.Play(kind,serial,at,partner);
        return cmd;
    }
    static void Concert(int town,int crew)
    {
        var shop=new Shop{Day=town*12+1,Peak=town*12+1};
        shop.Tales=0x19291;
        var s=new Shift(shop);
        int saved=0;
        s.Persist=()=>saved++;
        var keys=new Keys[4];
        for(int i=0;i<crew;i++)
        {
            s.Attach(i,Guid.NewGuid(),i);
            keys[i]=Tap(TapKind.CountIn,0,0);
        }
        var stock=(int[])shop.Stock.Clone();
        var cash=shop.Cash;
        s.Tick(Dt,keys);
        var b=s.Street;
        OK(b.Live && b.Serial==1 && b.Area==town && b.Members==(1<<crew)-1,"simultaneous count-in");
        int counter=0;
        int misses=0;
        while(b.Live && ++counter<600)
        {
            if(b.Playing)
            {
                float f=b.Progress-b.Bar;
                int pattern=b.Pattern(b.Bar);
                int side=Tempo.Nearest(pattern,f),bit=1<<(2*b.Bar+side);
                for(int i=0;i<crew;i++)
                {
                    if((b.Spent[i]&bit)!=0) continue;
                    bool miss=i==1 && bit==1;
                    if(!miss && f<Tempo.At(pattern,side)) continue;
                    if(miss) misses++;
                    keys[i]=Tap(TapKind.Rehearse,b.Serial,b.Time);
                }
            }
            s.Tick(Dt,keys);
            if(counter==200)
            {
                var wire=RoundTrip(s).Street;
                OK(wire.Time==b.Time && wire.Live && wire.Spent.SequenceEqual(b.Spent) && wire.Scores.SequenceEqual(b.Scores),"live street");
            }
        }
        OK(counter<600 && b.Result && b.Total==8 && b.Gift && b.Record && saved==1,"finish and unlock one gift");
        int pairs=crew==1 ? 0 : crew==2 ? 7 : 8;
        OK(b.Pairs==pairs && shop.ConcertBest(town,true)==pairs && shop.Postmarks==1,"union and shared beats");
        OK(crew==1 || b.ProgressAt(1)==7 && misses==1,"misses are individual");
        OK(shop.Cash==cash && stock.SequenceEqual(shop.Stock) && (shop.Tales & uint.MaxValue)==0x19291,"no cost or rewritten visitor outcomes");
        var net=RoundTrip(s);
        OK(net.Shop.ConcertBest(town)==8 && net.Street.Gift && net.Street.Record,"postmark on clients");
        int first=b.Serial;
        keys[0]=Tap(TapKind.CountIn,first,0);
        s.Tick(Dt,keys);
        OK(b.Serial!=first && b.Gift && b.Total==0,"replay without farming");
        for(int n=0;n<121;n++)s.Tick(Dt,keys);
        keys[0]=Tap(TapKind.Rehearse,first,b.Time);
        s.Tick(Dt,keys);
        OK(b.Spent[0]==0,"previous session tap");
        for(int n=0;n<430;n++)s.Tick(Dt,keys);
        OK(b.Result && b.Total==0 && !b.Record && saved==1,"quiet rehearsal");
        s.Start(123);
        OK(!b.Live && !b.Gift && s.Charge==1 && s.Stage==Stage.Open,"one charge at opening");
        s.ReturnToTown();
        s.Start(124);
        OK(s.Charge==0 && shop.ConcertBest(town)==8,"gift consumed, record retained");
    }
    static Shift Make(int players=1, int day=1)
    {
        var s=new Shift(new Shop{Day=day,Peak=day});
        for(int i=0;i<players;i++)s.Attach(i, Guid.NewGuid(),i);
        s.Start(1248);
        s.SpillNext=100;
        return s;
    }
    static Worker Position(Shift s,int seat,int mask,int where=10)
    {
        var p=s.Team[seat];
        p.Cup=new Cup{Mask=mask,Hands=1<<seat};
        p.X=s.Map.X[where]; p.Y=s.Map.Y[where]+1.26f;
        s.Target(p,new Keys{Walk=true,Station=where});
        p.X=p.Tx;p.Y=p.Ty;
        return p;
    }
    static void AllRecipes()
    {
        int patterns=0;
        foreach(var r in Menu.Drinks)
        {
            var s=Make(1,48);
            var p=Position(s,0,r.Mask);
            var commands=new Keys[4];
            int elapsed=0;
            int prior=0;
            while(!p.Cup.Sealed && ++elapsed<180)
            {
                int pattern=p.Cup.Pattern;
                patterns|=1<<pattern;
                if(p.Shaking && p.Cup.Progress>=Tempo.At(pattern,prior))
                {
                    commands[0]=Tap(TapKind.Mix,p.MixId,p.Cup.Progress);
                    prior++;
                }
                s.Tick(Dt,commands);
            }
            OK(p.Cup.Perfect && p.Cup.Sealed && p.Made==1 && p.Hits==2 && p.Cup.ExtraTips==2,"early seal "+r.Name);
            OK(elapsed*Dt*s.MixRate(p)<.89f,"time saved by dual tap");
            var net=RoundTrip(s);
            OK(net.Team[0].Cup.Perfect && net.Team[0].Cup.Tried==3 && net.Team[0].Hits==2 && net.Team[0].MixId==p.MixId,"sealed state");
        }
        OK(patterns==15,"all four patterns in the menu");
    }
    static void Serving()
    {
        var s=Make(4);
        var p=Position(s,0,3);
        var q=s.Team[1]; q.X=p.X-1.74f; q.Y=p.Y;
        var r=s.Team[2]; r.X=p.X+2.65f; r.Y=p.Y;
        var keys=new Keys[4];
        void Tick(int n=1) { while(n-->0)s.Tick(Dt,keys); }
        s.Interact(0,6,Dt,true);
        s.Tickets[0].Recipe=0;
        Tick(42);
        OK(p.Shaking && s.ToHelp(1)==0 && s.ToHelp(2)==0,"two potential assistants");
        keys[0]=Tap(TapKind.Mix,p.MixId+1,.28f);
        Tick();
        OK(p.Hits==0 && p.Cup.Tried==0,"unrelated cup");
        keys[0]=Tap(TapKind.Mix,p.MixId,.72f);
        Tick();
        OK(p.Hits==0 && p.Cup.Tried==0,"future hit");
        keys[0]=Tap(TapKind.Mix,p.MixId,.28f);
        keys[1]=Tap(TapKind.Support,p.MixId,.28f,0);
        keys[2]=keys[1];
        Tick();
        OK(p.Hits==1 && p.Doubles==1 && q.Doubles==1 && r.Doubles==0 && p.Cup.Hands==3,"delayed hit plus single helper");
        keys[0]=Tap(TapKind.Mix,p.MixId,.28f);
        Tick(29);
        OK(p.Hits==1,"no duplicate first beat");
        keys[0]=Tap(TapKind.Mix,p.MixId,.28f);
        Tick();
        OK(p.Hits==1 && p.Foams==0,"stale input");
        keys[0]=Tap(TapKind.Mix,p.MixId,p.Cup.Progress);
        Tick();
        OK(p.Cup.Sealed && p.Made==1 && p.Cup.Perfect && p.Cup.ExtraTips==3,"perfect duet");
        OK(s.Suggest(q)!=0,"no duplicate ingredient for a finished cup");
        s.Tickets.Add(new Order(2,0,70));
        OK(s.Suggest(q)==0,"second order needs a second cup");
        s.Tickets.RemoveAt(1);
        OK(s.CanPass(0,2),"targeting a more distant worker");
        keys[0]=new Keys{Toss=true,To=3};
        Tick();
        OK(s.Throws[0].Receiver==2 && s.ToCatch(2)==0 && s.Suggest(r)==-3 && s.Suggest(q)!=0,"aimed throw and wait for catch");
        Tick(19);
        ref var flight=ref s.Throws[0];
        keys[2]=Tap(TapKind.Catch,flight.Serial,1-flight.Remaining/flight.Duration);
        Tick();
        var flown=RoundTrip(s).Throws[0];
        OK(flown.Active && flown.Success && flown.Attempted && flown.Drink.Notes==7,"pending trick over wire");
        Tick(41);
        OK(r.Cup.Hands==7 && r.Cup.Notes==15 && r.Flips==1 && r.Cup.ExtraTips==5,"handoff keeps tips, helper and receiver");
        keys[2]=new Keys{Toss=true,To=1}; Tick();
        OK(s.ToCatch(0)<0,"cannot farm spins by returning the cup");
        Tick(49);
        s.Interact(0,8,Dt,true);
        OK(s.Served==1 && s.ShowTips==5 && s.Together==1 && s.Coop==4 && s.PerfectServed==1 && s.DuetServed==1 && s.FlipServed==1,"credit on sale");
        int tips=s.Tips;
        s.Interact(0,8,Dt,true);
        OK(s.Tips==tips && tips==11,"exact tips, once");
        var result=RoundTrip(s);
        OK(result.ShowTips==5 && result.FlipServed==1 && result.DuetServed==1 && result.PerfectServed==1,"replicated show report");
    }
    static void Paths()
    {
        for(int path=0;path<4;path++)
        {
            var s=Make();
            var p=Position(s,0,3);
            var cmd=new Keys[4];
            if(path==1) p.Walking=false;
            for(int k=0;k<120;k++)
            {
                if(path==1) cmd[0].Hold=true;
                if(path==2 && k==3)cmd[0]=Tap(TapKind.Mix,p.MixId,p.Cup.Progress);
                if(path==3 && k==80)cmd[0]=Tap(TapKind.Mix,p.MixId,.28f);
                s.Tick(Dt,cmd);
            }
            OK(p.Cup.Sealed && !p.Cup.Perfect && p.Made==1 && p.Foams==(path==2 ? 1:0),"auto / hold / miss / stale "+path);
            OK(p.Cup.ExtraTips==0 && p.Cup.Mask==3,"no extra cost");
        }
        var twin=Make(2);
        var a=Position(twin,0,3); var b=Position(twin,1,7,11);
        var keys=new Keys[4];
        for(int i=0;i<31;i++)twin.Tick(Dt,keys);
        keys[0]=Tap(TapKind.Mix,a.MixId,a.Cup.Progress);
        twin.Tick(Dt,keys);
        keys[1]=Tap(TapKind.Mix,b.MixId,b.Cup.Progress);
        twin.Tick(Dt,keys);
        OK(a.Doubles==1 && b.Doubles==1 && a.Cup.Notes==5 && b.Cup.Notes==5,"two mixers together");
    }
    static void Latency()
    {
        var s=Make(2);
        Worker mixer=Position(s,0,3), helper=s.Team[1];
        helper.X=mixer.X+1.8f; helper.Y=mixer.Y;
        var keys=new Keys[4];
        void Tick(int n) { while(n-->0)s.Tick(Dt,keys); }
        Tick(30);
        keys[0]=Tap(TapKind.Mix,mixer.MixId,mixer.Cup.Progress);
        Tick(47);
        keys[0]=Tap(TapKind.Mix,mixer.MixId,mixer.Cup.Progress);
        Tick(9);
        OK(mixer.Cup.Perfect && mixer.Cup.Sealed,"sealed before helper packet arrived");
        keys[1]=Tap(TapKind.Support,mixer.MixId,.696f,0);
        Tick(1);
        OK(mixer.Cup.Notes==7 && helper.Doubles==1,"late duet after instant sealing");
        for(int i=0;i<4;i++)
        {
            s=Make(2);
            mixer=Position(s,0,3);
            mixer.Walking=false; mixer.Cup.Progress=1; helper=s.Team[1];
            helper.X=mixer.X+1.83f;helper.Y=mixer.Y;
            keys[0]=new Keys{Toss=true,To=2};
            Tick(1);
            var toss=s.Throws[0];
            Tick((int)MathF.Ceiling(toss.Duration/Dt)+(i==1?24:7));
            OK(helper.Cup.Full && helper.Flips==0,"basic catch");
            if(i==2)helper.Cup=new Cup{Mask=3,Progress=1};
            for(int k=0;k<2;k++)
            {
                keys[1]=Tap(TapKind.Catch,toss.Serial,i==3?.94f:.808f);
                Tick(1);
            }
            OK(helper.Flips==(i==0 ? 1 : 0) && helper.Foams==(i==3 ? 1 : 0),"bounded late catch, expire, new cup, miss");
        }
    }
    static void UI()
    {
        var canvas=new Canvas();
        canvas.Load("Game/Art");
        using var app=new WorldApp(canvas,new[]{"--bot","--day","1","--plan"});
        void Frame(Frame f=null) => app.Update(f??new Frame(),Dt);
        Frame(new Frame{Beat=true}); Frame();
        OK(app.AtStreet && canvas.World.Any(m=>m.Name=="busk") && canvas.World.Count(m=>m.Name.StartsWith("boutique"))==4,"street by keyboard");
        Frame(new Frame{MouseX=536,MouseY=244,Click=true});Frame();
        OK(app.LetterIndex==0,"read a bakery sign");
        Frame(new Frame{Cancel=true}); Frame();
        Frame(new Frame{Portrait=true});Frame();
        OK(app.InPortrait,"photo mode");
        Frame(new Frame{Ping=3});Frame();
        OK(app.Game.Team[0].Gesture==PoseKind.Foam && app.Game.Team[0].Foams==0 && canvas.World.Any(m=>m.Name=="whip"),"free emote");
        Frame(new Frame{Click=true,MouseX=1210,MouseY=743});
        OK(app.PrintRequested,"explicit local capture");
        int clean=canvas.Quads.Count;
        Frame();
        OK(!app.PrintRequested && canvas.Quads.Count>clean,"photo controls suppressed for one frame");
        Frame(new Frame{Portrait=true});Frame();
        Frame(new Frame{Album=true}); Frame();
        for(int i=0;i<4;i++)
        {
            OK(canvas.Quads.Count(q=>q.Card==i+1)==1 && app.LetterIndex==i,"full illustration "+i);
            Frame(new Frame{Click=true,MouseX=1044,MouseY=692});Frame();
        }
        Frame(new Frame{Cancel=true});Frame();
        OK(app.LetterIndex<0 && app.AtStreet,"back from postcard");
        Frame(new Frame{Click=true,MouseX=966,MouseY=718});
        var band=app.Game.Street;
        int played=0,guard=0;
        while(band.Live && guard++<600)
        {
            float fraction=band.Progress-band.Bar;
            if(band.Playing && played<8 && played/2==band.Bar && fraction>=Tempo.At(band.Pattern(band.Bar),played%2))
                Frame((played++%2)==0?new Frame{Beat=true}:new Frame{Click=true,MouseX=618,MouseY=719});
            else Frame();
        }
        OK(band.Total==8 && band.Gift && played==8,"solo mouse + keyboard");
        Frame(new Frame{Enter=true});
        for(int i=0;i<230 && app.PlanPage==-1;i++)Frame();
        OK(!app.AtStreet && app.PlanPage==0,"return to gate on foot");
        using var jump=new WorldApp(canvas,new[]{"--bot","--day","6","--play","--four","--rhythm"});
        var me=jump.Game.Team[0];
        for(int i=0;i<31;i++)jump.Update(new Frame(),Dt);
        jump.Update(new Frame{Click=true,MouseX=1044,MouseY=702},Dt);
        OK(me.Cup.Perfect && me.Cup.Sealed && !me.Walking,"meter button consumes click");
        jump.Update(new Frame{Click=true,MouseX=92,MouseY=379},Dt);
        OK(jump.Game.Throws[0].Receiver==3 && jump.Game.Throws[0].Active,"crew card selects receiver");
    }
    static void FileTest()
    {
        string folder=Storage.Folder;
        Storage.Folder=Path.Combine(folder,"music");
        try
        {
            var s=Make(2);
            s.Shop.Tales=0x22;
            for(int z=0;z<4;z++)
            {
                s.Shop.RecordConcert(z,8-z,false);
                s.Shop.RecordConcert(z,7-z,true);
            }
            OK(Storage.Save(s.Shop),"save records");
            Shop read=Storage.Load();
            OK(read.Postmarks==3 && read.Outcome(0)==2 && read.Outcome(1)==4 && read.ConcertBest(3,true)==4 && read.ConcertBest(0)==8,"save high bits and old choices");
            s.Team[1].Cup=new Cup{Mask=7,Progress=.421f,Hands=3,Tried=1,Notes=5};
            s.Team[1].MixId=54;s.Team[1].Hits=7;s.Team[1].Foams=2;
            s.ShowTips=5;
            OK(Storage.Checkpoint(s),"music session");
            var copy=Storage.RestoreSession();
            OK(copy!=null && copy.Suspended && copy.ShowTips==5 && copy.Team[1].Cup.Notes==5 && copy.Team[1].MixId==54 && copy.Team[1].Hits==7 && copy.Team[1].Foams==2,"recover skill and cup");
        }
        finally
        {
            Storage.Folder=folder;
            string path=Path.Combine(folder,"music");
            foreach(var file in Directory.GetFiles(path)) File.Delete(file);
            Directory.Delete(path);
        }
    }
    public static void Run()
    {
        var input=Tap(TapKind.Support,22818,.817f,3);
        input.Toss=true; input.To=2; input.OnStage=true;
        using var data=new MemoryStream();
        input.Write(new BinaryWriter(data));data.Position=0;
        var received=Keys.Read(new BinaryReader(data));
        OK(received.To==2 && received.Rhythm==TapKind.Support && received.OnStage && received.Partner==3 && received.Sample==817 && received.BeatId==22818,"command roundtrip");
        received.ClearClicks();
        OK(received.Rhythm==TapKind.None && !received.Toss && received.To==0 && received.OnStage,"clear only edge triggers");
        for(int zone=0;zone<4;zone++)for(int crew=1;crew<=4;crew++)Concert(zone,crew);
        AllRecipes();Paths();Serving();Latency();UI();FileTest();
        Console.WriteLine($"RHYTHM_OK {asserts} assertions, 16 street sessions, four charts, all recipes, solo and ensemble, handoff, snapshots, report and save");
    }
}
