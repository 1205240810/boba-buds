using Boba;
using System;
using System.IO;
using System.Linq;

static class VisitCheck
{
    static int n;
    static void Expect(bool ok,string why)
    {
        n++;
        if (!ok) throw new Exception("Guest: "+why);
    }
    static void Echo(Shift s)
    {
        using var m=new MemoryStream();
        s.Write(new BinaryWriter(m));
        m.Position=0;
        var net=new Shift(new Shop());
        net.Read(new BinaryReader(m));
        Expect(m.Position==m.Length && net.Talking==s.Talking && net.Votes.SequenceEqual(s.Votes) &&
            net.Choice==s.Choice && net.SceneState==s.SceneState && net.Favors==s.Favors &&
            net.Farewell==s.Farewell && net.Shop.Tales==s.Shop.Tales && net.Refund==s.Refund,"snapshot");
    }
    static void Dialogue(int ix, int option)
    {
        var g=Visitor.Book[ix];
        var shop=new Shop{Day=g.Day, Cash=800};
        Array.Fill(shop.Stock,8);
        if(ix==3) shop.Tales=3;
        var s=new Shift(shop);
        for(int i=0;i<4;i++) s.Attach(i,Guid.NewGuid(),2);
        Expect(Storage.Save(shop),"baseline");
        var input=new Keys[4];
        s.Start(730);
        s.Interact(1,6,.016f,true);
        for(int j=0;j<(g.At+1)*60;j++) s.Tick(1f/60,input);
        Expect(s.Talking && s.MeetingId==ix,"surprise "+g.Day);
        float time=s.Time, life=s.Tickets[0].Life;
        input[2].Response=7; input[3].Response=5;
        s.Tick(1f/60,input);
        Expect(s.Talking && s.Expenses==0 && s.Votes[2]==0,"guests cannot commit");
        input[1].Response=1; input[2].Response=2; input[3].Response=3;
        for(int j=0;j<100;j++) s.Tick(1f/60,input);
        Expect(s.Time==time && s.Tickets[0].Life==life && s.Votes[3]==3,"freeze + votes");
        Echo(s);
        Expect(Storage.Checkpoint(s),"suspend discussion");
        s=Storage.RestoreSession();
        Expect(s.Suspended && s.Talking && s.Votes[2]==2,"discussion survives restart");
        for (int k=1;k<4;k++) s.Attach(k,s.Team[k].Id,2);
        s.ResumeService();
        shop=s.Shop;
        shop.Cash=g.Price-1;
        input[0].Response=7;
        s.Tick(1f/60,input);
        Expect(s.Talking && s.Expenses==0,"insufficient cash");
        shop.Cash=800;
        input[0].Response=option+4;
        s.Tick(1f/60,input);
        Expect(!s.Talking && s.Choice==option,"commit");
        var p=s.Team[1];
        int money=s.Tips;
        if(option==1)
        {
            Expect(s.Unlocked(16),"guest bell opens");
            p.Cup=new Cup{Mask=g.Recipe==0?7:3,Progress=1};
            s.Interact(1,16,.016f,true);
            Expect(p.Cup.Full && s.VisitorCup && money==s.Tips,"not the right tea");
            p.Cup=default;
            int left=8;
            while (s.VisitorCup && --left>0)
            {
                int station=s.GuestAction(p);
                Expect(station>=0,"guest guidance");
                TestSupply.WalkTo(s,input,station,1);
            }
            Expect(left>0 && !s.Unlocked(16) && !p.Cup.Full && s.Gift==s.Appreciation &&
                 s.Tips==money+s.Gift+s.ReturnMoney && p.Record.Cups==1,"tea delivered in person "+g.Day);
            Expect(s.LeavingWithTea,"thankful guest");
            Echo(s);
            for(int j=0;j<330;j++) s.Tick(1f/60,input);
            s.Charge=3; s.Rally();
            Expect(!s.LeavingWithTea && s.NewsTime>0,"no second goodbye on later team cheer");
        }
        else if (option==2)
        {
            for (int j=0;j<g.Need;j++)
            {
                if (s.Tickets.Count==0)
                {
                    s.Queue=1;
                    s.Interact(0,6,.016f,true);
                }
                var order=s.Tickets[0];
                if (ix==2) { s.Charge=3; s.Rally(); }
                if (ix==4) s.Fire=10;
                if(ix==1) order.Life=order.Max;
                var drink=new Cup{Mask=Menu.Drinks[order.Recipe].Mask,Progress=1,Hands=2,Sent=ix==3,Handed=ix==5};
                p.Cup=drink;
                if (order.Has(Label.Finish)) s.Interact(1,14,.016f,true);
                s.Interact(1,s.OrderStation(order,p.Cup),.016f,true);
                Expect(s.Favors==j+1,"community solution "+g.Day);
            }
            Expect(s.Cheer>=16,"extra cheer");
        }
        if(option==3) Expect(s.Paid==g.Price && s.Expenses==g.Price && s.Tickets[0].Life>life,"fee");
        if(option==4) Expect(s.SceneState==Meeting.Passed && s.Expenses==0 && s.Refund==0,"decline");
        else Expect(s.SceneState==Meeting.Done && s.Refund==(ix==3?24:0),"refund on return only once");
        Echo(s);
        int paid=s.Expenses, tip=s.Tips;
        input[0].Response=7;
        s.Tick(1f/60,input);
        Expect(paid==s.Expenses && tip==s.Tips,"no duplicate resolution");
        s.Finish();
        Expect(shop.Outcome(ix)==option && Storage.Save(shop) && Storage.Load().Outcome(ix)==option,"persistent ending");
        s.ReturnToTown();
        Expect(shop.HasGift(ix+1)==(option<4),"gift for help with priority alternate condition");
        if (option==4) {
            Expect(!s.WearGift(1,ix+1),"undelivered request needs three stars");
            shop.Medals[g.Day-1]=3;
        }
        Expect(s.WearGift(1,ix+1) && s.Team[0].Record.Hat==0 && s.Team[1].Record.Accessory==g.Hat,"independent wearer");
        Expect(Storage.Save(shop) && Storage.Load().Roster[s.Team[1].Id].Hat==ix+1,"gift on disk");
        Echo(s);
        s.Start();
        Expect(!s.WearGift(1,0) && s.Team[1].Record.Hat==ix+1,"keep work clothes until closing");
        Expect(s.MeetingId==-1 && s.SceneState==Meeting.None,"no farming");
        Echo(s);
    }

    public static void Run()
    {
        var root=Storage.Folder;
        Storage.Folder=Path.Combine(root,"visits");
        try
        {
            for(int ix=0;ix<Visitor.Book.Length;ix++)
            for(int option=1;option<=4;option++) Dialogue(ix,option);
            var cash=new Shop{Tales=3};
            Expect(Visitor.Greeting(cash,3).Contains("二十四"),"remember old fee");
            cash.Tales=1;
            Expect(Visitor.Greeting(cash,3).Contains("草莓"),"remember old drink");
            var ui=new Canvas(); ui.Load("Game/Art");
            using var app=new WorldApp(ui,new[]{"--bot","--play","--day","5"});
            void Step(Frame f=null)=>app.Update(f??new Frame(),1f/20);
            void Tap(int x,int y) { Step(new Frame{Click=true,MouseX=x,MouseY=y}); Step(); }
            for(int i=0;i<390;i++) Step();
            var s=app.Game;
            Expect(s.Talking,"appears during shift");
            Tap(932,325); Tap(1132,690);
            Expect(s.VisitorCup,"UI vote");
            int limit=600;
            while(s.VisitorCup && --limit>0)
            {
                if(s.NewsTime>0 || s.Team[0].Walking) Step();
                else Tap(1003,702);
            }
            Expect(limit>0 && s.Gift==25,"guest UI click path");
            using var square=new WorldApp(ui,new[]{"--bot","--day","29","--four","--plan","--reunion"});
            void MarketTap(int x,int y) => square.Update(new Frame{Click=true, MouseX=x,MouseY=y},1f/30);
            square.Update(new Frame(),1f/30);
            MarketTap(403,161);
            for(int j=0;j<104;j++) square.Update(new Frame(),1f/30);
            Expect(square.Game.Team[0].Visit==Plaza.Gifts, "walk to gift stall");
            MarketTap(1162,705);
            Expect(square.Game.Team[0].Record.Hat==4,"courier gift equipped from UI");
            Console.WriteLine($"Visitor journeys OK {n} assertions, 6 dates x 4 solutions, real controls from milk and berries to guest bell.");
        }
        finally {Storage.Folder=root;}
    }
}
