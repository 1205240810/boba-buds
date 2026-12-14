using System;
using System.IO;
namespace Boba
{
    public partial class Shift
    {
        // The Godot host sweeps the full movement through Jolt. The portable simulator
        // uses the same counter edges so complete shifts can also run without a renderer.
        public Func<int, Worker, float, bool> Sweep;
        void TickPlayer(int id, Keys key, float dt)
        {
            var p = Team[id];
            if (!p.Online)
                return;
            if (key.Packet > 0) p.Ack = key.Packet;
            if (key.Sequence > 0) p.Receipt = key.Sequence;
            p.Act -= dt;
            p.WasMixing = p.Shaking;
            p.Shaking = false;
            p.MessageTime -= dt;
            p.Slip -= dt;
            p.Cool -= dt;
            p.Bump -= dt;
            p.Dash -= dt;
            p.CallTimer -= dt;
            p.ShakeSound -= dt;
            bool town = Stage == Stage.Plan;
            if (town && key.OnStage && !p.Loaded)
            {
                p.Walking = p.Moving = false;
                p.Vx = p.Vy = p.Dash = 0;
                return;
            }
            if (!town && key.Rally)
                Rally();
            if (!town && key.Claim > 0)
                Mark(id, key.Claim);
            if (key.Call && p.CallTimer <= 0)
            {
                p.Say(Menu.Pings[key.Ping], 2);
                p.CallTimer = 1;
                SoundAt(Sound.Pop);
            }
            MoveBody(p, id, key, dt, false);
            if (!town && Spill > 0 && M.Len(p.X - SpillX, p.Y - SpillY) < .72f && p.Slip <= 0)
            {
                Spill = 0;
                if (p.Dash > 0)
                {
                    Swept++;
                    p.Say("珍珠回收！");
                    SoundAt(Sound.Sweep);
                }
                else
                {
                    p.Slip = .53f;
                    p.Vx = M.Sin(p.Angle) * 7.5f;
                    p.Vy = -M.Cos(p.Angle) * 7.5f;
                    p.Say("珍珠溜冰场！");
                    SoundAt(Sound.Slip);
                }
            }
            if (p.Slip > 0)
                return;
            if (key.Dump && p.Loaded) { PutBack(p); return; }
            if (key.Cargo > 0) { TakeBox(p, key.Cargo - 1); return; }
            if (town) { MarketInteraction(p, key); return; }
            if (key.Toss && !p.Loaded)
                Pass(p, key.To);
            if (key.Dump && p.Cup.Full)
            {
                p.Cup = default;
                Waste++;
                p.Say("倒掉了…");
                SoundAt(Sound.Lose);
            }
            int st = Nearest(p);
            bool auto = p.Walking && p.Auto >= 0 && M.Len(p.X - p.Tx, p.Y - p.Ty) < (Count > 1 ? .92f : .47f) && M.Len(p.X - Map.X[p.Auto], p.Y - Map.Y[p.Auto]) <= 1.62f;
            if (auto && Count == 1 && st != p.Auto && M.Len(p.X - p.Tx, p.Y - p.Ty) > .09f)
                auto = false;
            if (auto)
                st = p.Auto;
            if (p.Walking && p.Auto < 0 && M.Len(p.X - p.Tx, p.Y - p.Ty) < .11f)
                p.Walking = false;
            if ((key.Use || key.Hold || auto) && st >= 0)
            {
                if (!p.Moving || auto)
                    p.Angle = (float)Math.Atan2(Map.X[st] - p.X, p.Y - Map.Y[st]);
                Interact(id, st, dt, key.Use || auto);
                if (auto && (st != 10 && st != 11))
                    p.Walking = false;
            }
            else if (key.Use)
                p.Say("再靠近一点");
        }
        internal void MoveBody(Worker p, int id, Keys key, float dt, bool predict)
        {
            bool town = Stage == Stage.Plan;
            if (key.Walk)
                Target(p, key);
            if (key.X != 0 || key.Y != 0 || key.Use || key.Dump || key.Toss)
                p.Walking = false;
            float dx = key.X, dy = key.Y;
            if (p.Walking)
            {
                Navigation.Waypoint(p, out float a, out float b);
                dx = a - p.X;
                dy = b - p.Y;
            }
            float l = M.Len(dx, dy);
            if (l > .001f)
            {
                dx /= l;
                dy /= l;
            }
            else
                dx = dy = 0;
            if (p.Slip <= 0 && p.Dash <= 0)
            {
                float speed = (town ? 6.15f : 5.38f + .23f * Chapter) * (Shop.Has(3) ? 1.08f : 1) * (Cheer > 0 ? 1.21f : 1);
                if (p.Loaded) speed *= .84f + p.Record.Rank(3) * .03f;
                if (p.Walking)
                    speed = Math.Min(l * 13, speed);
                if (l > .04f)
                    p.Angle = (float)Math.Atan2(dx, -dy);
                if (key.Dash && p.Cool <= 0)
                {
                    p.Cool = Cooldown;
                    p.Dash = .155f;
                    p.Vx = M.Sin(p.Angle) * 12;
                    p.Vy = -M.Cos(p.Angle) * 12;
                    if (!predict) SoundAt(Sound.Dash);
                }
                else
                {
                    p.Vx = M.Damp(p.Vx, dx * speed, 21, dt);
                    p.Vy = M.Damp(p.Vy, dy * speed, 21, dt);
                }
            }
            else if (p.Slip > 0)
            {
                p.Angle += dt * 17;
                p.Vx *= 1 - dt * 1.6f;
                p.Vy *= 1 - dt * 1.6f;
            }
            bool wall;
            if (predict || Sweep == null)
            {
                float tx = p.X + dt * p.Vx, ty = p.Y + dt * p.Vy;
                p.X = tx;
                p.Y = ty;
                ClampBody(p);
                wall = M.Len(tx - p.X, ty - p.Y) > .026f;
            }
            else
            {
                wall = Sweep(id, p, dt);
                ClampBody(p);
            }
            if (wall && p.Dash > .014f && p.Bump <= 0)
            {
                p.Bump = .317f;
                p.Dash = 0;
                p.Slip = .16f;
                p.Vx = -M.Sin(p.Angle) * 3.4f;
                p.Vy = M.Cos(p.Angle) * 3.4f;
                p.Say("弹回来啦！", .611f);
                if (!predict) SoundAt(Sound.Slip);
            }
            p.Moving = Math.Abs(p.Vx) + Math.Abs(p.Vy) > .42f;
        }
        void Bump(Worker a, Worker b)
        {
            if (!a.Online || !b.Online)
                return;
            float x = b.X - a.X, y = b.Y - a.Y, d = M.Len(x, y);
            if (d >= .77f)
                return;
            if (d < .001f)
            {
                x = 1;
                y = 0;
            }
            else
            {
                x /= d;
                y /= d;
            }
            float push = (.77f - d) * .505f;
            a.X -= x * push;
            a.Y -= y * push;
            b.X += x * push;
            b.Y += y * push;
            // If two walking partners meet head on, normal separation alone can
            // lock them forever on the centreline of a doorway. Let the pair
            // sidestep, keeping the direction they have already started to pass.
            bool crossing = (a.Walking || b.Walking) && a.Dash <= 0 && b.Dash <= 0 &&
                a.Slip <= 0 && b.Slip <= 0 && (!a.Shaking || !b.Shaking);
            if (crossing)
            {
                float sliding = (a.Vx - b.Vx) * y - (a.Vy - b.Vy) * x;
                float side = sliding < -.12f ? -.062f : .062f;
                a.X += y * side;
                a.Y -= x * side;
                b.X -= y * side;
                b.Y += x * side;
            }
            ClampBody(a);
            ClampBody(b);
            if ((a.Dash > 0 || b.Dash > 0) && a.Bump <= 0 && b.Bump <= 0)
            {
                a.Bump = b.Bump = .95f;
                a.Dash = b.Dash = 0;
                a.Vx = -x * 6;
                a.Vy = -y * 6;
                b.Vx = x * 6;
                b.Vy = y * 6;
                a.Slip = b.Slip = .24f;
                a.Say("哎哟！", .8f);
                b.Say("弹开！", .8f);
                SoundAt(Sound.Slip);
            }
        }
        public void Tick(float dt, Keys[] keys)
        {
            if (Stage == Stage.Plan)
            {
                StreetTick(dt, keys);
                for (int i = 0; i < 4; i++)
                {
                    TickPlayer(i, keys[i], dt);
                    keys[i].ClearClicks();
                    for (int j = 0; j < i; j++)
                        if ((Street.Members & ((1<<j)|(1<<i))) == 0) Bump(Team[j], Team[i]);
                }
                return;
            }
            if (Stage != Stage.Open)
                return;
            if (Suspended)
            {
                Array.Clear(keys);
                return;
            }
            if (Discuss(keys)) return;
            Time -= dt;
            Next -= dt;
            Rush -= dt;
            Spill -= dt;
            SpillNext -= dt;
            ComboTime -= dt;
            FloatTime -= dt;
            MusicTick(dt, keys);
            Flight(dt);
            if (ComboTime <= 0)
                Combo = 0;
            Events(dt);
            if (SpillNext <= 0 && Time > 12)
            {
                PlacePearls();
            }
            if ((Elapsed >= 44 && Elapsed - dt < 44) || (Time <= 33 && Time + dt > 33))
            {
                Rush = 19;
                Queue = Math.Min(LineLimit, Queue + People + 1);
                SoundAt(Sound.Bell);
            }
            if (Next <= 0)
            {
                float demand = 0;
                for (int r = 0; r < Shop.Recipes; r++)
                    demand += Shop.Demand(r);
                Next = (10.5f - Math.Min(8, StartDay) * .34f) / (1 + (People - 1) * .74f) * (Rush > 0 ? .52f : 1) * 100 * Shop.Recipes / demand;
                CrowdSpawned++;
                if (Queue < LineLimit)
                {
                    Queue++;
                    if (Queue == 1)
                        SoundAt(Sound.Bell);
                }
            }
            for (int t = Tickets.Count - 1; t >= 0; t--)
            {
                var o = Tickets[t];
                if (Cheer <= 0)
                    o.Life -= dt;
                if (o.Life <= 0)
                {
                    Tickets.RemoveAt(t);
                    Missed++;
                    Combo = 0;
                    SoundAt(Sound.Lose);
                }
            }
            for (int i = 0; i < 4; i++)
            {
                TickPlayer(i, keys[i], dt);
                keys[i].ClearClicks();
            }
            for (int i = 0; i < 3; i++)
            for (int j = i + 1; j < 4; j++)
                Bump(Team[i], Team[j]);
            if (Time <= 0)
                Finish();
        }
        public void Write(BinaryWriter w)
        {
            Shop.Write(w);
            w.Write((byte)Stage);
            foreach (var p in Team)
                p.Write(w);
            w.Write((byte)Tickets.Count);
            foreach (var t in Tickets)
            {
                w.Write(t.Id);
                w.Write(t.Recipe);
                w.Write(t.Cashier);
                w.Write(t.Max);
                w.Write(t.Life);
                w.Write((byte)t.Tag);
                w.Write(t.Run);
                w.Write(t.Act);
                w.Write((byte)(t.Assigned + 1));
            }
            Tray.Write(w);
            Extra.Write(w);
            foreach (int n in new[] { Queue, Number, Goal, Gross, Tips, Expenses, Served, Missed, Combo, Longest, DayStars, StartDay, People, Waste, Bonus, DayStartCash })
                w.Write(n);
            foreach (float v in new[] { Time, Duration, Next, Rush, ComboTime, SpillX, SpillY, Spill, FloatTime, FloatX, FloatY })
                w.Write(v);
            w.Write(FloatText);
            foreach (var toss in Throws) toss.Write(w);
            w.Write(Coop);
            w.Write(Together);
            foreach (int n in XP0)
                w.Write(n);
            WriteEvents(w);
            WriteMusic(w);
        }
        public void Read(BinaryReader r) => Read(r, true);
        internal void Read(BinaryReader r, bool withMusic)
        {
            Shop = Shop.Read(r);
            Stage = (Stage)r.ReadByte();
            if (Stage > Stage.Report)
                throw new InvalidDataException();
            foreach (var p in Team)
                p.Read(r);
            Tickets.Clear();
            int n = r.ReadByte();
            if (n > 5)
                throw new InvalidDataException();
            for (int i = 0; i < n; i++)
            {
                int id = r.ReadInt32(), recipe = r.ReadInt32();
                if (recipe < 0 || recipe >= Shop.Recipes)
                    throw new InvalidDataException();
                int cashier = M.Limit(r.ReadInt32(), 0, 3);
                Tickets.Add(new Order(id, recipe, r.ReadSingle()) { Life = r.ReadSingle(), Cashier = cashier, Tag = (Label)r.ReadByte(), Run = r.ReadInt32(), Act = r.ReadInt32(), Assigned = M.Limit(r.ReadByte() - 1, -1, 3) });
            }
            Tray = Cup.Read(r);
            Extra = Cup.Read(r);
            Queue = r.ReadInt32();
            Number = r.ReadInt32();
            Goal = r.ReadInt32();
            Gross = r.ReadInt32();
            Tips = r.ReadInt32();
            Expenses = r.ReadInt32();
            Served = r.ReadInt32();
            Missed = r.ReadInt32();
            Combo = r.ReadInt32();
            Longest = r.ReadInt32();
            DayStars = r.ReadInt32();
            StartDay = r.ReadInt32();
            People = r.ReadInt32();
            Waste = r.ReadInt32();
            Bonus = r.ReadInt32();
            DayStartCash = r.ReadInt32();
            Time = r.ReadSingle();
            Duration = r.ReadSingle();
            Next = r.ReadSingle();
            Rush = r.ReadSingle();
            ComboTime = r.ReadSingle();
            SpillX = r.ReadSingle();
            SpillY = r.ReadSingle();
            Spill = r.ReadSingle();
            FloatTime = r.ReadSingle();
            FloatX = r.ReadSingle();
            FloatY = r.ReadSingle();
            FloatText = r.ReadString();
            for (int i = 0; i < Throws.Length; i++) Throws[i] = Toss.Read(r);
            Coop = r.ReadInt32();
            Together = r.ReadInt32();
            for (int i = 0; i < 4; i++)
                XP0[i] = r.ReadInt32();
            ReadEvents(r);
            if (withMusic) ReadMusic(r);
            else
            {
                // A v3.0 checkpoint can contain a cup mid-flight or at the mixer.
                foreach (var p in Team) if (p.Shaking) p.MixId = NextBeatId();
                for (int k=0; k<Throws.Length; k++)
                    if (Throws[k].Active) Throws[k].Serial=NextBeatId();
            }
            if (Queue < 0 || Queue > 6 || People < 1 || People > 4 || StartDay < 1 || DayStars < 0 || DayStars > 3)
                throw new InvalidDataException();
        }
    }
}
