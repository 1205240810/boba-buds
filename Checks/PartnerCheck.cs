using System;
using System.IO;
using System.Linq;
using System.Text;
using Boba;

static class PartnerCheck
{
    static int total;
    static void Expect(bool ok,string why)
    {
        if(!ok)throw new InvalidOperationException("Partners: " + why);
        total++;
    }
    public static void Test()
    {
        var folder=Storage.Folder;
        try
        {
            Storage.Folder=Path.Combine(folder,"partner-files");
            Directory.CreateDirectory(Storage.Folder);
            Legacy();
            Identities();
            Contract();
            Supply();
            Demand();
            StaffChanges();
            Boss();
            Console.WriteLine($"Partners OK {total} assertions: v2 upgrade, private roster, slots, 12 projects, manual crates, 1-4 traffic, 4 bosses.");
        }
        finally { Storage.Folder=folder; Storage.Slot=Storage.Card=1; Storage.Alias=0; }
    }
    static void Legacy()
    {
        using var buf = new MemoryStream();
        using var w = new BinaryWriter(buf,Encoding.UTF8,true);
        w.Write(0x54454104);
        foreach(int x in new[]{6,797,13,84,11,7,29,25}) w.Write(x);
        foreach(int x in new[]{8,15,9,31,29,6}) w.Write(x);
        for(int i=0;i<12;i++)w.Write(Menu.Drinks[i].Price+(i%2));
        foreach(int x in new[]{4,12,18,3})w.Write(x);
        foreach(int x in new[]{10,549,7,1,2})w.Write(x);
        for(int i=0;i<16;i++)w.Write(i*10);
        for(int i=0;i<16;i++)w.Write(i<9?1+i%3:0);
        foreach(int x in new[]{2,3,1,1,0,0,1,2,3,0})w.Write(x);
        var old=new Shop{Purchases=72,Investments=115};
        old.Diary.Add(new Closing{Day=8,Gross=240,Cups=15,Rating=2});
        old.WriteBooks(w);
        uint sum=2166136261;
        foreach(byte b in buf.ToArray())sum=unchecked((sum^b)*16777619);
        w.Write(sum);
        Expect(buf.Length==377,"v2 example bytes");
        var bytes=buf.ToArray();
        File.WriteAllBytes(Storage.IslandName,bytes);
        var migrated=Storage.Load();
        Expect(migrated.Day==14 && migrated.Peak==26 && migrated.BranchCount==2,"correct islands while replaying");
        Expect(migrated.Records[24]==80 && migrated.Records[12]==40 && migrated.MedalsTotal==18 && migrated.Badged(25),"chapter records");
        Expect(migrated.Diary.Count==1 && migrated.Diary[0].Day==16 && migrated.Purchases==72 && migrated.Investments==115,"cash ledger");
        Expect(migrated.Recipes>=11 && migrated.Prices[7]==22 && migrated.Total(3)==31 && migrated.Stock[3]==migrated.Tank,"recipes prices stock");
        Expect(migrated.Stores[1]==3 && migrated.Tools[2]==3 && migrated.Outfit==1 && migrated.Active==25,"prior investments");
        Expect(Storage.Save(migrated) && File.ReadAllBytes(Storage.IslandName).SequenceEqual(bytes),"v2 must stay unchanged");
        Storage.Pick(2,3,4);
        Expect(!Storage.Exists && Storage.Load().Day==1,"second slot blank");
        Storage.Pick(3,1,2);
        Expect(Storage.Save(new Shop{Day=5}) && Storage.Inspect(1).Day==14 && Storage.Inspect(2)==null,"three independent slots");
        Storage.Pick(2,3);
        Storage.LoadChoice();
        Expect(Storage.Card==3 && Storage.Alias==4 && Storage.Slot==2,"card settings");
    }
    static void Identities()
    {
        using var owner=new BadgeKey(Storage.CardName);
        using var guest=new BadgeKey(Path.Combine(Storage.Folder,"friend.key"));
        using var returner=new BadgeKey(Path.Combine(Storage.Folder,"friend.key"));
        var s=new Shift(new Shop());
        s.Attach(0,owner.Id,0);
        s.Attach(1,guest.Id,0);
        Expect(owner.Id!=guest.Id && guest.Id==returner.Id,"private IDs");
        var nonce=new byte[32];
        var proof=guest.Sign(nonce);
        Expect(BadgeKey.Verify(nonce,guest.Public,proof)==guest.Id,"challenge reply");
        nonce[1]++;
        Expect(BadgeKey.Verify(nonce,guest.Public,proof)==Guid.Empty,"wrong challenge");
        s.Team[1].Duty=3;
        s.Start(48);
        s.Interact(1,6,.016f,true);
        s.Depart(1);
        s.Finish();
        s.Finish();
        Expect(Storage.Save(s.Shop),"save before roster readback");
        var copy=Storage.Load();
        var party=new Shift(copy);
        party.Attach(0,owner.Id,3);
        party.Attach(3,returner.Id,5);
        var record=party.Team[3].Record;
        Expect(copy.Roster.Count==2 && record.Shifts==1 && record.XP[0]==1 && record.Duty==3 && record.Name==5,"seat change + rename + offline XP");
        Expect(copy.Roster[owner.Id].XP[0]==0 && copy.Roster[owner.Id].Name==3,"separate owner progress");
        using var snapshot=new MemoryStream();
        party.Write(new BinaryWriter(snapshot));
        Expect(snapshot.ToArray().AsSpan().IndexOf(guest.Id.ToByteArray())<0,"crew IDs never transmitted to peers");
        for(int i=0;i<500;i++)copy.Partner(Guid.NewGuid(),i%16);
        Expect(Storage.Save(copy) && Storage.Load().Roster.Count==502,"large private crew archive");
        using var large=new MemoryStream();
        party.Write(new BinaryWriter(large));
        Expect(snapshot.Length==large.Length && large.Length<3000,"network independent of roster size");
    }
    static void Contract()
    {
        for(int i=0;i<Project.Catalog.Length;i++)
        {
            var job=Project.Catalog[i];
            var shop=new Shop { Day=job.Day-1, Cash=9999 };
            Expect(!shop.Commission(i),"future project locked "+i);
            shop.Day++;
            Expect(shop.Commission(i) && !shop.Commission(i) && shop.Cash==9999-job.Fee,"commission once");
            Expect(Storage.Save(shop),"save job");
            shop=Storage.Load();
            Expect(shop.Contract==i,"pending job restored");
            var state=new Shift(shop);
            state.Spawn(1,true);
            var keys=new Keys[4];
            TestSupply.WalkTo(state,keys,Plaza.Vendor,1);
            keys[1]=new Keys{Cargo=job.Ingredient+1};
            state.Tick(1f/60,keys);
            Expect(state.Team[1].Loaded && shop.Pending[job.Ingredient]==6,"partner collects");
            TestSupply.WalkTo(state,keys,Plaza.Works,1);
            Expect(!state.Team[1].Loaded && shop.Contract==-1 && shop.Built(i) && shop.Pending[job.Ingredient]==0,"partner construction delivery");
            Expect(!shop.Commission(i) && Storage.Save(shop) && Storage.Load().Built(i),"built project permanent");
        }
    }
    static void Supply()
    {
        var shop=new Shop{Day=6,Cash=800};
        var s=new Shift(shop);
        s.Spawn(1,true);
        var keys=new Keys[4];
        void Step()=>s.Tick(1f/60,keys);
        void Walk(int k)=>TestSupply.WalkTo(s,keys,k);
        keys[0]=new Keys{Cargo=1};
        Step();
        Expect(shop.Purchases==0,"no remote buying");
        var p=s.Team[0];
        s.Team[1].X=p.X=Layout.Town.X[0];
        s.Team[1].Y=p.Y=Layout.Town.Depth-.08f;
        int unit=shop.PackCost(0);
        keys[0]=keys[1]=new Keys{Cargo=1};
        Step();
        Expect(p.Loaded&&!s.Team[1].Loaded&&shop.Purchases==unit,"concurrent purchase reserves a single box");
        s.Start(23);
        Expect(s.Stage==Stage.Plan,"no lost cargo on open");
        Walk(Plaza.Price);
        Expect(p.Loaded&&shop.Stock[0]==8,"wrong delivery refused");
        keys[0]=new Keys{Dump=true};Step();
        Expect(!p.Loaded && shop.Pending[0]==6 && shop.Purchases==unit,"defer invoice");
        Walk(Plaza.Vendor);
        keys[0]=new Keys{Cargo=1}; Step();
        Expect(p.Loaded&&shop.Purchases==unit,"no duplicate charge");
        Walk(Plaza.Dock);
        Expect(shop.Reserve[0]==6 && !p.Loaded,"overflow into back room");
        s.Depart(1);
        s.Start(251);
        p=s.Team[0];
        shop.Stock[0]=0;
        p.Cup=new Cup{Mask=2,Hands=1};
        Walk(9);
        Expect(shop.Stock[0]==0 && !p.Loaded,"arriving alone does not refill");
        keys[0]=new Keys{Cargo=1};Step();
        Expect(p.Loaded&&p.Cup.Mask==2&&shop.Reserve[0]==0&&s.Expenses==0,"manual crate with parked cup");
        Walk(2);
        Expect(p.Loaded&&shop.Stock[0]==0&&p.Cup.Mask==2,"wrong dispenser blocked");
        Walk(0);
        Expect(!p.Loaded&&shop.Stock[0]==6&&p.Cup.Mask==2&&s.Deliveries==1,"manual stock received");
        shop.Stock[1]=0;
        Walk(9);
        keys[0]=new Keys{Cargo=2};Step();
        Expect(s.Expenses==s.Emergency(1)&&shop.Stock[1]==0&&p.Loaded,"emergency only on demand");
        keys[0]=new Keys{Dump=true};Step();
        Expect(shop.Reserve[1]==3&&!p.Loaded&&p.Cup.Mask==2,"crate returned not cup");
        keys[0]=new Keys{Cargo=2};Step();
        s.Finish();
        Expect(shop.Reserve[1]==3 && s.Expenses==s.Emergency(1),"closing returns held stock");
    }
    static void Demand()
    {
        int rate=0,goal=0,limit=0;
        for(int n=1;n<=4;n++)
        {
            var s=new Shift(new Shop{Day=24});
            for(int i=1;i<n;i++)s.Spawn(i,true);
            var keys=new Keys[4];
            s.Start(19);
            Expect(s.Queue==n && s.People==n, "counter at open");
            for(int j=0;j<3600;j++)s.Tick(1f/60,keys);
            Expect(s.Goal>goal && s.LineLimit>limit && s.CrowdSpawned>rate && s.Queue==s.LineLimit,"scaled demand");
            rate=s.CrowdSpawned;goal=s.Goal;limit=s.LineLimit;
            Console.WriteLine($"Players={n} arrivals at 60s={rate} quota={goal} queue={limit} tickets={s.Capacity} boss target={s.BossNeed}");
        }
    }
    static void StaffChanges()
    {
        var team=Enumerable.Range(0,4).Select(_=>Guid.NewGuid()).ToArray();
        var s=new Shift(new Shop{Day=24});
        for(int i=0;i<4;i++) s.Attach(i, team[i], i);
        s.Start(88);
        s.Time=s.Duration*.5f;
        int initial=s.Goal;
        s.BossGauge=5;
        for(int k=0;k<32;k++) {
            for(int i=3;i>=1;i--) s.Depart(i);
            Expect(s.People==1 && s.Goal==Math.Round((initial+s.Predict(1))*.5)
                && s.BossGauge==1 && s.BossNeed==2,"half shift for one after leaving together");
            for(int i=1;i<4;i++)s.Attach(i,team[i],i);
            Expect(s.Goal==initial && s.BossGauge==5 && s.BossNeed==6, "no quota drift after reconnect");
        }
        s.Depart(3);
        s.Time=s.Duration*.25f;
        s.Depart(2);
        double expected=.5*initial+.25*s.Predict(3)+.25*s.Predict(2);
        Expect(s.Goal==Math.Round(expected) && s.BossGauge==2 && s.BossNeed==3, "sequential departures");
        using var file=new MemoryStream();
        s.WriteSession(new BinaryWriter(file));
        file.Position=0;
        s=Shift.ReadSession(new BinaryReader(file));
        s.Attach(1,team[1],1);
        s.ResumeService();
        s.Attach(2,team[2],2);s.Attach(3,team[3],3);
        Expect(s.BossGauge==5 && s.Goal==Math.Round(.75*initial+.25*s.Predict(3)), "staff fractions survive checkpoint");
    }
    static void Boss()
    {
        for(int day=Voyage.Length;day<=Voyage.Total;day+=Voyage.Length)
        {
            var shop=new Shop{Day=day};
            var s=new Shift(shop);
            s.Start(88);
            s.Gross=s.Goal*3;
            s.Finish();
            Expect(shop.Day==day && !s.Win && !s.FirstClear && s.DayStars==0 && s.IsLost,"cannot buy through a boss");
            s.ReturnToTown();
            s.Start(97);
            s.BossStep=3;
            s.Finish();
            Expect(!s.Win && shop.Day==day,"needs quota too");
            s.ReturnToTown();
            s.Start(98);
            s.BossStep=3;
            s.Gross=s.Goal;
            s.Finish();
            Expect(s.Win && shop.Day==day+1 && s.FirstClear && shop.Badged(day-1),"boss earns stamp and progression");
        }
    }
}
