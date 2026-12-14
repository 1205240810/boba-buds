using System;
using System.IO;
using System.Linq;
using Boba;

static class SessionCheck
{
    static int count;
    static void OK(bool yes, string what)
    {
        count++;
        if (!yes) throw new InvalidOperationException("Resume: " + what);
    }
    static void Tap(WorldApp app, int x, int y)
    {
        app.Update(new Frame{Click=true, MouseX=x, MouseY=y},1f/60);
        app.Update(new Frame(),1f/60);
    }
    public static void Run()
    {
        var root = Storage.Folder;
        Storage.Folder = Path.Combine(root,"resume");
        var ui = new Canvas();
        ui.Load("Game/Art");
        try
        {
            Storage.Pick(1,1,0);
            using var hostKey = new BadgeKey(Storage.CardName);
            var ids = new[] {hostKey.Id, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()};
            var state = new Shift(new Shop{Day=36,Peak=36,Letters=7,Cash=564});
            for (int i=0; i<4; i++) state.Attach(i,ids[i],1);
            OK(Storage.Save(state.Shop),"baseline");
            state.Start(193);
            state.BossStep = 1;
            state.BossGauge = 1;
            state.Gross = 144;
            state.Team[1].Record.XP[0] = 53;
            state.Team[1].Crate = 1;
            state.Team[1].Units = 6;
            state.Team[2].Cup = new Cup{Mask=3,Hands=4,Progress=1};
            state.Team[3].Crate = 2;
            state.Team[3].Units = 4;
            state.Shop.Reserve[1] = 5;
            state.Interact(0,6,.016f,true);
            state.Interact(0,6,.016f,true);
            state.Tickets[0].Assigned=3;
            for(int i=0;i<100;i++) state.Tick(1f/60,new Keys[4]);
            OK(Storage.Checkpoint(state),"write checkpoint");
            var good=File.ReadAllBytes(Storage.CurrentSession);
            OK(Storage.Checkpoint(state),"backup revision");
            File.WriteAllBytes(Storage.CurrentSession,new byte[36]);
            var recovered = Storage.RestoreSession();
            OK(recovered!=null && recovered.Suspended && recovered.Awaiting==15 && recovered.Count==1 && Storage.Warning.Contains("备份"),"validated backup");
            OK(recovered.Tickets.Count==2 && recovered.BossStep==1 && recovered.BossGauge==1 && recovered.Gross==144,"orders & trial");
            OK(recovered.Team[1].Loaded && recovered.Team[2].Cup.Sealed && recovered.Shop.Roster.Count==4,"two kinds of items");
            for (int i=0; i<70; i++) OK(recovered.PickRecipe()==state.PickRecipe(),"deterministic order stream");
            foreach (int i in new[]{2,1}) recovered.Attach(i,ids[i],1);
            recovered.Depart(1);
            OK(recovered.Team[1].Loaded && recovered.Team[3].Loaded,"hold parcels during waiting");
            recovered.Attach(1,ids[1],1);
            for (int i=0; i<600; i++) recovered.Tick(1f/60,new Keys[4]);
            OK(state.Time==recovered.Time && recovered.Team[1].Record.XP[0]==53,"freeze time");
            recovered.ResumeService();
            OK(recovered.People==3 && recovered.Goal < state.Goal && recovered.Team[1].Loaded && recovered.Team[2].Cup.Full,"resume with 3");
            OK(!recovered.Team[3].Loaded && recovered.Shop.Reserve[1]==9 && recovered.Tickets[0].Assigned==-1,"one release");
            recovered.ResumeService();
            OK(recovered.Shop.Reserve[1]==9 && recovered.People==3,"repeated click");
            OK(ReferenceEquals(recovered.Team[1].Record,recovered.Shop.Roster[ids[1]]),"identity after resume");
            File.WriteAllBytes(Storage.CurrentSession,good);
            Storage.Pick(2,1,0);
            OK(!Storage.HasSession && Storage.RestoreSession()==null,"isolated slot");
            Storage.Pick(1,2,0);
            using (var other = new WorldApp(ui,Array.Empty<string>()))
            {
                Tap(other,259,376);
                OK(other.Screen==0 && Storage.HasSession,"wrong card protected");
                Tap(other,519,415);
            }
            Storage.Pick(1,1,0);
            using (var app=new WorldApp(ui, Array.Empty<string>()))
            {
                Tap(app,250,390);
                OK(app.Screen==2 && app.Game.Suspended && app.Game.People==4,"continue dialog");
                using (var also = new WorldApp(ui,Array.Empty<string>()))
                {
                    Tap(also,250,390);
                    OK(also.Screen==0,"only one writer per slot");
                }
                Tap(app,853,634);
                OK(!app.Game.Suspended && app.Game.People==1 && app.Game.Time < state.Time && app.Game.Shop.Reserve[1]==9,"unfreeze single player");
                app.Game.Gross=233;
                app.Update(new Frame{Cancel=true},1f/60);
                Tap(app,750,652);
                OK(app.Screen==0 && Storage.RestoreSession().Gross==233,"save and exit menu");
            }
            using (var app=new WorldApp(ui, Array.Empty<string>()))
            {
                Tap(app,255,380);
                OK(app.Game.Suspended && app.Game.Gross==233 && !app.Game.Team[1].Loaded,"re-enter without cloning");
                Tap(app,842,631);
                app.Game.Gross=app.Game.Goal;
                app.Game.BossStep=3;
                app.Game.Finish();
                OK(Storage.Load().Day==37 && Storage.Load().Roster[ids[1]].Shifts==1,"saved offline careers");
                OK(!Storage.HasSession,"retired suspended state");
            }
            File.WriteAllBytes(Storage.CurrentSession, good);
            OK(Storage.RestoreSession()==null && Storage.Load().Day==37, "no payout twice after interrupted cleanup");
            Storage.RetireSession();
            Console.WriteLine("Session checkpoints OK " + count + " assertions: disk roundtrip, guest hands, deterministic orders, backup, ownership, UI, no duplicated payouts");
        }
        finally { Storage.Folder=root; Storage.Slot=Storage.Card=1; Storage.Alias=0; }
    }
}
