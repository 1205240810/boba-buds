using Boba;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

static class CloudParty
{
    static void Check(bool ok, string text)
    {
        if (!ok) throw new Exception("Cloud: " + text);
    }
    public static void Run(Uri endpoint)
    {
        var timer = Stopwatch.StartNew();
        void Log(string text) => Console.WriteLine($"{timer.Elapsed.TotalSeconds:0.00}s {text}");
        var states = new Shift[4];
        var rooms = new Room[4];
        var paths = Enumerable.Range(0,4).Select(i => Path.Combine(Storage.Folder,"Test" + i + ".key")).ToArray();
        var inputs = new Keys[4];
        var host = states[0] = new Shift(new Shop());
        host.Persist = () => Check(Storage.Save(host.Shop), "host save");
        var id = new BadgeKey(paths[0]);
        host.Attach(0,id.Id,2);
        rooms[0] = new Room(host,id,2);
        var server = rooms[0];
        const float dt = 1f / 60;
        void Step()
        {
            for (int i = 0; i < 4; i++)
            {
                var r = rooms[i];
                if (r == null || r.Disposed) continue;
                r.Pump(dt);
                if (r.Error.Length > 0) throw new Exception("Peer " + i + " " + r.Error);
                r.Send(inputs[i]);
                inputs[i] = default;
            }
            host.Tick(dt,server.Inputs);
            Thread.Sleep(16);
        }
        void Until(Func<bool> test, string description, int limit = 800)
        {
            while (!test() && --limit > 0) Step();
            Check(limit > 0, "timeout " + description + " hostCount=" + host.Count + " room=" + server.Connections);
            Log(description);
        }
        void Join(int i)
        {
            states[i] = new Shift(new Shop());
            rooms[i] = new Room(states[i],new BadgeKey(paths[i]),2); // Same name, four separate keys.
            Check(rooms[i].BeginCloud(server.Pin,endpoint),"begin");
            Until(()=>rooms[i].Connected && states[i].Team[rooms[i].Me].Online, "authenticated remote " + i);
        }
        void Move(int i, int station) => inputs[i] = new Keys { Walk = true, Station = station };
        try
        {
            server.BeginCloud(null,endpoint);
            Until(() => server.Connected && Room.TeaCode(server.Pin), "created encrypted room");
            Check(Room.CloudInvite(server.Invite,out string pin) && pin == server.Pin, "invite");
            for (int i = 1; i <= 3; i++) Join(i);
            Until(()=>states.All(s=>s.Count==4),"all peers online");
            Check(host.Shop.Roster.Count==4 && states.Skip(1).All(s=>s.Shop.Roster.Count==0),"private roster");
            int slot = rooms[1].Me;
            Check(!rooms[1].ChooseGift(2), "cannot wear locked gift");
            host.Shop.Tales=1;
            Until(()=>states.All(s=>s.Shop.HasGift(1)), "visitor completion shared");
            Check(rooms[1].ChooseGift(1),"wear unlocked gift");
            Until(()=>states.All(s=>s.Team[slot].Record.Hat==1 && s.Team[0].Record.Hat==0), "individual badge gift synced");
            rooms[1].MyDuty = 3;
            Move(1,Plaza.Vendor);
            Until(()=>states[1].Team[slot].Visit==0,"remote visits vendor");
            inputs[1]=new Keys{Cargo=1};
            Until(()=>states[2].Team[slot].Crate==1,"box in transit");
            Check(host.Shop.Stock[0]==8 && Storage.Load().Pending[0]==6,"paid, undelivered");
            Move(1,Plaza.Dock);
            Until(()=>states.All(s=>s.Team[slot].Record.Boxes==1 && !s.Team[slot].Loaded),"box delivered");
            Check(host.Shop.Reserve[0]==6,"reserve");
            var employee=host.Team[slot].Id;
            host.Start(321);
            Until(()=>states.All(s=>s.Stage==Stage.Open),"four-player shift starts");
            Check(host.Goal==161 && host.Queue>=4,"four-player demand");
            Move(1,6);
            Until(()=>states[3].Tickets.Count==1 && host.Team[slot].Record.XP[0]==1,"cashier input replicated");
            int recoveryGoal=host.Goal;
            rooms[1].Dispose();
            Until(()=>host.Count==3 && states[3].Count==3,"disconnect adjusts demand");
            Check(host.Goal<recoveryGoal,"disconnect goal");
            Join(1);
            Check(rooms[1].Me==slot && rooms[1].MyDuty==3 && host.Team[slot].Id==employee && host.Team[slot].Record.XP[0]==1 && host.People==4,"rejoin preserves seat, duty and XP");
            if (endpoint.IsLoopback)
            {
                // Kill the whole test room, rebuild from the host's session file, and
                // authenticate in reverse order with entirely new client instances.
                var left = host.Time;
                Check(Storage.Checkpoint(host),"suspend host on disk");
                for(int i=3;i>=0;i--) rooms[i].Dispose();
                host = states[0] = Storage.RestoreSession();
                Check(host != null && host.Suspended && host.Time==left,"frozen");
                host.Persist = ()=>Check(Storage.Save(host.Shop),"resumed store");
                server = rooms[0] = new Room(host,new BadgeKey(paths[0]),2);
                server.BeginCloud(null,endpoint);
                Until(()=>server.Connected,"re-opened with restored shop");
                for (int i=3; i>0; i--) Join(i);
                Until(()=>states.All(s=>s.Suspended && s.Count==4 && s.Time==left),"all players frozen on return");
                Check(rooms[1].Me==slot && host.Team[slot].Id==employee && rooms[1].MyDuty==3,"reverse arrival restores identities");
                host.ResumeService();
                Until(()=>states.All(s=>!s.Suspended && s.Time<left && s.Tickets.Count==1),"all clocks running");
            }
            host.Finish();
            Until(()=>states.All(s=>s.Stage==Stage.Report && s.Team[slot].Record.Shifts==1),"host settlement replicated");
            var saved=Storage.Load();
            Check(saved.Roster.Count==4 && saved.Roster[employee].Boxes==1 && saved.Roster[employee].XP[0]==1 && saved.Roster[employee].Duty==3 && saved.Roster[employee].Hat==1,"saved ledger");
            Log("CLOUD_OK 4 players, unique identities, trip, reconnect, settlement, disk readback");
        }
        finally
        {
            for(int i=3;i>=0;i--) rooms[i]?.Dispose();
        }
    }
}
