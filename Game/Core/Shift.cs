using System;
using System.Collections.Generic;
using System.IO;
namespace Boba
{
    public enum Stage : byte
    {
        Plan, Open, Report
    }
    public enum Sound : byte
    {
        Click, Coin, Pop, Pour, Shake, Dash, Slip, Ding, Finish, Lose, Buy, Bell, Pass, Ready, Horn, Chime, Firework, Stamp, Cheer, Storm, Sweep, Bird, TapLow, TapHigh, Fizz, Harmony, Rim, Whoosh
    }
    public class Order
    {
        public int Id, Recipe, Cashier, Run, Act, Assigned = -1; public Label Tag;
        public bool Has(Label v) => (Tag & v) != 0; public float Life, Max;
        public Order(int id, int recipe, float max)
        {
            Id = id;
            Recipe = recipe;
            Max = Life = max;
        }
    }
    public partial struct Cup
    {
        public int Notes, Tried;
        // Short-lived host token for late input. Discarded with the cup.
        internal int CatchToken;
        public int Mask, Hands; public float Progress; public bool Pressed, Sent, Iced, Handed;
        public bool Full => Mask != 0;
        public bool Sealed => Progress >= 1;
        public string Label => Menu.Cup(Mask, Sealed);
        public void Write(BinaryWriter w)
        {
            // The original masks use 6 and 4 bits. Old cups have all spare bits clear.
            w.Write((byte)((Mask & 63) | (Tried & 3) << 6));
            w.Write((byte)((Hands & 15) | (Notes & 15) << 4));
            w.Write(Progress);
            w.Write(Pressed);
            w.Write(Sent);
            w.Write(Iced);
            w.Write(Handed);
        }
        public static Cup Read(BinaryReader r)
        {
            int m = r.ReadByte(), h = r.ReadByte();
            return new Cup
            {
                Mask = m & 63, Hands = h & 15, Tried = m >> 6, Notes = h >> 4,
                Progress = r.ReadSingle(), Pressed = r.ReadBoolean(), Sent = r.ReadBoolean(),
                Iced = r.ReadBoolean(), Handed = r.ReadBoolean()
            };
        }
    }
    public partial struct Keys
    {
        public bool OnStage;
        public TapKind Rhythm;
        public int To, BeatId, Sample, Partner;
        public float X, Y, Tx, Ty; public bool Use, Hold, Dash, Toss, Dump, Call, Walk, Rally;
        public int Station, Ping, Claim, Cargo, Sequence, Response, Packet;
        public void Write(BinaryWriter w)
        {
            w.Write(X);
            w.Write(Y);
            w.Write(Tx);
            w.Write(Ty);
            w.Write(Use);
            w.Write(Hold);
            w.Write(Dash);
            w.Write(Toss);
            w.Write(Dump);
            w.Write(Call);
            w.Write(Walk);
            w.Write(Station);
            w.Write(Ping);
            w.Write(Rally);
            w.Write(Claim);
            w.Write((byte)Cargo);
            w.Write(Sequence);
            w.Write((byte)Response);
            w.Write(Packet);
            WriteBeat(w);
        }
        static float Safe(float x) => float.IsNaN(x) || float.IsInfinity(x) ? 0 : M.Clamp(x, -12, 12);
        public static Keys Read(BinaryReader r) => new Keys { X = Safe(r.ReadSingle()), Y = Safe(r.ReadSingle()), Tx = Safe(r.ReadSingle()), Ty = Safe(r.ReadSingle()), Use = r.ReadBoolean(), Hold = r.ReadBoolean(), Dash = r.ReadBoolean(), Toss = r.ReadBoolean(), Dump = r.ReadBoolean(), Call = r.ReadBoolean(), Walk = r.ReadBoolean(), Station = M.Limit(r.ReadInt32(), -1, Menu.StationCount - 1), Ping = M.Limit(r.ReadInt32(), 0, 5), Rally = r.ReadBoolean(), Claim = Math.Max(0, r.ReadInt32()), Cargo = M.Limit(r.ReadByte(), 0, 6), Sequence = Math.Max(0,r.ReadInt32()), Response = r.ReadByte(), Packet = Math.Max(0,r.ReadInt32()), OnStage = r.ReadBoolean(), To = M.Limit(r.ReadByte(),0,4), Rhythm = (TapKind)r.ReadByte(), BeatId = r.ReadUInt16(), Sample = r.ReadUInt16(), Partner = M.Limit(r.ReadByte(),0,3) };
        public void Merge(Keys b)
        {
            OnStage = b.OnStage;
            if (b.Toss) To = b.To;
            if (b.Rhythm != TapKind.None)
            {
                Rhythm = b.Rhythm;
                BeatId = b.BeatId;
                Sample = b.Sample;
                Partner = b.Partner;
            }
            if (b.Packet != 0) Packet = b.Packet;
            if (b.Response != 0) Response = b.Response;
            if (b.Sequence != 0) Sequence = b.Sequence;
            X = b.X;
            Y = b.Y;
            Hold = b.Hold;
            Use |= b.Use;
            Dash |= b.Dash;
            Toss |= b.Toss;
            Dump |= b.Dump;
            Call |= b.Call;
            Rally |= b.Rally;
            if (b.Cargo > 0) Cargo = b.Cargo;
            if (b.Claim > 0)
                Claim = b.Claim;
            if (b.Call)
                Ping = b.Ping;
            if (b.Walk)
            {
                Walk = true;
                Tx = b.Tx;
                Ty = b.Ty;
                Station = b.Station;
            }
        }
        public void ClearClicks()
        {
            Rhythm = TapKind.None;
            To = BeatId = Sample = Partner = 0;
            Claim = Cargo = Sequence = Response = Packet = 0;
            Use = Dash = Toss = Dump = Call = Walk = Rally = false;
        }
    }
    public partial class Worker
    {
        public bool Online, Moving, Shaking, Walking;
        public float X, Y, Vx, Vy, Angle = 0, Dash, Slip, Cool, MessageTime, Act, Tx, Ty, Bump, CallTimer, ShakeSound;
        public int Duty, Auto = -1, Received, Made, Served, Helped;
        public string Message = "";
        public Cup Cup;
        public void Say(string s, float t = 1.35f)
        {
            Message = s;
            MessageTime = t;
        }
        public void Write(BinaryWriter w)
        {
            w.Write(Online);
            w.Write((byte)Duty);
            w.Write(Moving);
            w.Write(Shaking);
            w.Write(X);
            w.Write(Y);
            w.Write(Angle);
            w.Write(Dash);
            w.Write(Slip);
            w.Write(Cool);
            w.Write(MessageTime);
            w.Write(Act);
            w.Write(Message);
            Cup.Write(w);
            w.Write(Received);
            w.Write(Made);
            w.Write(Served);
            w.Write(Helped);
            w.Write(Auto);
            w.Write(Walking);
            w.Write(Tx);
            w.Write(Ty);
            WriteCargo(w);
        }
        public void Read(BinaryReader r)
        {
            Online = r.ReadBoolean();
            Duty = M.Limit(r.ReadByte(), 0, 4);
            Moving = r.ReadBoolean();
            Shaking = r.ReadBoolean();
            X = r.ReadSingle();
            Y = r.ReadSingle();
            Angle = r.ReadSingle();
            Dash = r.ReadSingle();
            Slip = r.ReadSingle();
            Cool = r.ReadSingle();
            MessageTime = r.ReadSingle();
            Act = r.ReadSingle();
            Message = r.ReadString();
            Cup = Cup.Read(r);
            Received = r.ReadInt32();
            Made = r.ReadInt32();
            Served = r.ReadInt32();
            Helped = r.ReadInt32();
            Auto = r.ReadInt32();
            Walking = r.ReadBoolean();
            Tx = r.ReadSingle();
            Ty = r.ReadSingle();
            ReadCargo(r);
        }
    }
    public partial class Shift
    {
        public Shop Shop;
        public Stage Stage;
        public Worker[] Team = { new Worker(), new Worker(), new Worker(), new Worker() };
        public List<Order> Tickets = new List<Order>();
        public Cup Tray, Extra;
        public int Queue, Number, Goal, Gross, Tips, Expenses, Served, Missed, Combo, Longest, DayStars, StartDay, People, Waste, Bonus, DayStartCash;
        public float Time, Duration, Next, Rush, ComboTime, SpillX, SpillY, Spill, SpillNext, FloatTime, FloatX, FloatY;
        public int Coop, Together;
        public int[] XP0 = new int[4];
        public string FloatText = "";
        public Action<Sound> Play;
        public Action Persist;
        public int Count
        {
            get
            {
                int n = 0;
                foreach (var p in Team)
                if (p.Online)
                    n++;
                return Math.Max(n, 1);
            }
        }
        public int Capacity => Math.Min(5, 1 + People);
        public float Elapsed => Duration - Time;
        public bool Win => Gross >= Goal && BossClear;
        public bool IsLost => Stage == Stage.Report && !Win;
        public int Income => Gross + Tips + Bonus - Expenses;
        public int Predict(int n = -1)
        {
            int d = Shop.Day;
            if (n < 0)
                n = Count;
            int baseGoal = Voyage.Get(d).Quota + Math.Min(80, Math.Max(0, d - Voyage.Total) * 3);
            return (int)Math.Round(baseGoal * (n switch { 1 => 1f, 2 => 1.68f, 3 => 2.28f, _ => 2.88f }));
        }
        // Only re-price the unplayed time. Repeated dropouts at the same instant
        // must not discount work already done, even after a save and restart.
        double goalFraction;
        void AdjustStaffing()
        {
            if (Stage != Stage.Open || Suspended || Count == People) return;
            int next = Count;
            double value = Goal + goalFraction + (Predict(next) - Predict(People)) * (double)Time / Duration;
            Goal = (int)Math.Round(value);
            goalFraction = value - Goal;
            People = next;
            Queue = Math.Min(Queue, LineLimit);
        }
        public int PredictTime => Voyage.Get(Shop.Day).Seconds;
        Random rng;
        public Shift(Shop shop)
        {
            Shop = shop;
            Spawn(0, true);
            StartDay = Shop.Day;
            People = 1;
        }
        public void SoundAt(Sound s)
        {
            Play?.Invoke(s);
        }
        public void Save()
        {
            Persist?.Invoke();
        }
        public void Resource(string s, float x, float y)
        {
            FloatText = s;
            FloatTime = 1.4f;
            FloatX = x;
            FloatY = y;
        }
        public void Start(int seed = 0)
        {
            if (Stage != Stage.Plan || CargoInTransit)
                return;
            BankConcert();
            People = Count;
            StartDay = Shop.Day;
            DayStartCash = Shop.Cash;
            Goal = Predict();
            goalFraction = 0;
            Duration = Time = PredictTime;
            Stage = Stage.Open;
            Next = 3;
            Rush = 0;
            Spill = 0;
            SpillNext = StartDay == 1 ? 56 : 31;
            Array.Clear(Throws);
            Coop = Together = 0;
            FloatTime = 0;
            ComboTime = 0;
            Gross = Tips = Served = Missed = Number = Combo = Longest = Waste = Bonus = DayStars = Expenses = 0;
            Queue = CrowdSpawned = People;
            Tickets.Clear();
            Extra = Tray = default;
            Array.Copy(Shop.XP, XP0, 4);
            SeedOrders(seed != 0 ? seed : unchecked(Environment.TickCount + Shop.Day * 1234), 0);
            StartEvents();
            StartMusic();
            PrepareVisit();
            for (int i = 0; i < 4; i++)
                Spawn(i, Team[i].Online);
            SoundAt(Sound.Bell);
        }
        public void Spawn(int i, bool online)
        {
            var old = Team[i];
            bool town = Stage == Stage.Plan;
            Team[i] = new Worker
            {
                Online = online, Duty = online ? old.Duty : 0, Record = online ? old.Record : new Career(),
                Id = online ? old.Id : Guid.Empty, Participated = online && Stage == Stage.Open,
                Receipt = online ? old.Receipt : 0,
                X = town ? (i - 1.5f) * 1.55f : new[] { Map.X[6], -1.5f, Map.X[8], Map.X[9] }[i],
                Y = town ? (i % 2 == 0 ? .32f : -.45f) : i == 1 ? Map.Depth - .4f : -Map.Depth + .55f
            };
            ClampBody(Team[i]);
        }
        public void Depart(int i)
        {
            var p = Team[i];
            if (!p.Online)
                return;
            if (Suspended) { p.Online = false; return; }
            PutBack(p);
            if (p.Cup.Full && !Tray.Full)
                Tray = p.Cup;
            else if (p.Cup.Full)
            for (int k = 0; k < 6; k++)
            if ((p.Cup.Mask & (1 << k)) != 0)
                Shop.Reserve[k]++;
            p.Cup = default;
            p.Online = false;
            foreach (var o in Tickets)
            if (o.Assigned == i)
                o.Assigned = -1;
            AdjustStaffing();
            if (Stage != Stage.Open) Save();
        }
        public void Finish(bool cancelled = false)
        {
            if (Stage != Stage.Open)
                return;
            if (Suspended) ResumeService();
            foreach (var p in Team) PutBack(p);
            Stage = Stage.Report;
            SettleCrew();
            EndVisit();
            Time = 0;
            Shop.Attempts++;
            DayStars = !Win ? 0 : Gross >= Goal * 1.65f ? 3 : Gross >= Goal * 1.25f ? 2 : 1;
            Bonus = DayStars * 10;
            SettleRoute();
            Shop.Stars += DayStars;
            Shop.BestCombo = Math.Max(Shop.BestCombo, Longest);
            Shop.TotalServed += Served;
            Shop.Cash = Math.Max(0, Shop.Cash + Gross + Tips + Bonus - Expenses);
            if (!Win && Shop.Cash < 25)
            {
                Shop.Cash = 25;
            }
            Shop.CloseBooks(this);
            SoundAt(Win ? Sound.Finish : Sound.Lose);
            Save();
        }
        public int PickRecipe()
        {
            if (Number == 0 || Story.Task == Challenge.Spotlight && Number % (Script is 2 or 10 ? 4 : 3) == 0)
                return StartDay == 1 ? 0 : Math.Max(0, Shop.Spotlight);
            int total = 0;
            for (int i = 0; i < Shop.Recipes; i++)
                total += Shop.Demand(i);
            int choice = Roll(total);
            for (int i = 0; i < Shop.Recipes; i++)
            if ((choice -= Shop.Demand(i)) < 0)
                return i;
            return 0;
        }
        public bool Unlocked(int i) => i >= 0 && i < Menu.StationCount && (i >= 14 ? StationOpen(i) : (i >= 6 || i < Shop.Inputs) && (i != 12 || Shop.Has(4)) && (i != 13 || Shop.Has(5)));
        public int Nearest(Worker p)
        {
            int b = -1;
            float best = 1.64f * 1.64f;
            for (int i = 0; i < Menu.StationCount; i++)
            if (Unlocked(i))
            {
                float d = M.Sq(p.X - Map.X[i]) + M.Sq(p.Y - Map.Y[i]);
                if (d < best)
                {
                    b = i;
                    best = d;
                }
            }
            return b;
        }
        public bool CanMix(int mask)
        {
            for (int i = 0; i < Shop.Recipes; i++)
            if ((Menu.Drinks[i].Mask & mask) == mask)
                return true;
            return false;
        }
        // A marker guides the worker, never reserves ingredients or prevents a teammate from helping.
        void Mark(int id, int number)
        {
            var ticket = Tickets.Find(o => o.Id == number);
            if (ticket == null)
                return;
            if (ticket.Assigned >= 0 && ticket.Assigned != id)
            {
                Team[id].Say(Team[ticket.Assigned].Record.Alias + "在做，可以帮忙");
                return;
            }
            bool release = ticket.Assigned == id;
            foreach (var o in Tickets)
            if (o.Assigned == id)
                o.Assigned = -1;
            if (!release)
                ticket.Assigned = id;
            Team[id].Say(release ? "取消认领" : "我来做 " + ticket.Id + " 号", 1.13f);
        }
        int Ingredient(Recipe recipe, int mask, float x)
        {
            for (int i = 0; i < 6; i++)
            if (recipe.Uses(i) && (mask & (1 << i)) == 0)
                return Shop.Stock[i] > 0 ? i : 9;
            return x < 0 ? 10 : 11;
        }
        // Count exact matches, including cups in transit. One finished cup
        // cannot cover two identical orders. A marker still allows assistance.
        bool InProduction(Order order, int worker)
        {
            int mask = Menu.Drinks[order.Recipe].Mask, demand = 0, made = 0;
            foreach (var t in Tickets) if (t.Recipe == order.Recipe) demand++;
            for (int i=0; i<Team.Length; i++)
            {
                var partner = Team[i];
                if (i != worker && partner.Online && partner.Cup.Mask == mask &&
                    (partner.Shaking || partner.Cup.Sealed || partner.Cup.Progress > 0))
                    ++made;
                if (Throws[i].Active && Throws[i].Drink.Mask == mask) ++made;
            }
            return made >= demand;
        }
        public int Suggest(Worker p)
        {
            if (p.Loaded) return p.Cargo;
            int worker = Array.IndexOf(Team, p);
            if (worker >= 0 && !p.Cup.Full && Incoming(worker)) return -3;
            if (Broken)
                return ServiceBox;
            if (Truck > 0 && Script == 11 && !p.Cup.Full)
                return ServiceBox;
            if (VisitorCup && p.Cup.Sealed && !p.Cup.Pressed && GuestAction(p) == ServiceBox) return ServiceBox;
            if (p.Cup.Sealed)
            {
                var order = Match(p.Cup, -1, Array.IndexOf(Team, p));
                if (order != null)
                {
                    int dest = OrderStation(order, p.Cup);
                    if ((Script == 9 && Story.Task == Challenge.Story || Chapter == 2 && Story.Task == Challenge.Relay) && !Belt.Full && !p.Cup.Sent && !Award)
                        return LoadBelt;
                    if (Story.Task == Challenge.Relay && Chapter != 2 && !Award && !p.Cup.Handed && !Tray.Full)
                        return 7;
                    return dest == 8 && Shop.Has(5) && p.X > 5 ? 13 : dest;
                }
                return Queue > 0 && Tickets.Count < Capacity ? 6 : (!Tray.Full && Tickets.Count > 0) ? 7 : -1;
            }
            Order free = null;
            foreach (var o in Tickets)
            {
                if (free == null && o.Assigned < 0 && !InProduction(o,worker))
                    free = o;
                if (worker >= 0 && o.Assigned == worker)
                {
                    var recipe = Menu.Drinks[o.Recipe];
                    if ((recipe.Mask & p.Cup.Mask) == p.Cup.Mask)
                    {
                        if (!p.Cup.Full && Tray.Mask == recipe.Mask)
                            return 7;
                        if (!p.Cup.Full && Extra.Mask == recipe.Mask && Shop.Has(4))
                            return 12;
                        if (!p.Cup.Full && Belt.Mask == recipe.Mask && Chapter == 2)
                            return TakeBelt;
                        if (!p.Cup.Full && InProduction(o,worker)) continue;
                        return Ingredient(recipe, p.Cup.Mask, p.X);
                    }
                }
            }
            if (p.Cup.Full)
            {
                int mask = p.Cup.Mask;
                for (int i = 0; i < Tickets.Count; i++)
                if (Menu.Drinks[Tickets[i].Recipe].Mask == mask)
                    return p.X < 0 ? 10 : 11;
                foreach (var t in Tickets)
                {
                    int want = Menu.Drinks[t.Recipe].Mask;
                    if ((want & mask) != mask)
                        continue;
                    for (int i = 0; i < 6; i++)
                    if (((want ^ mask) & (1 << i)) != 0)
                        return Shop.Stock[i] > 0 ? i : 9;
                }
                return Menu.Find(mask) >= 0 ? 10 : -1;
            }
            if (Belt.Full && Chapter == 2)
                return TakeBelt;
            if (p.Duty == 1 && Queue > 0 && Tickets.Count < Capacity)
                return 6;
            if (Shop.Has(4) && Extra.Sealed && Tickets.Exists(o => Menu.Drinks[o.Recipe].Mask == Extra.Mask))
                return 12;
            if (p.Duty == 2 && free != null && Tray.Mask != Menu.Drinks[free.Recipe].Mask)
                return Ingredient(Menu.Drinks[free.Recipe], 0, p.X);
            if (Tray.Full && (!Tray.Sealed || Tickets.Exists(o => Menu.Drinks[o.Recipe].Mask == Tray.Mask)))
                return 7;
            if (Tickets.Count == 0)
                return 6;
            if (free != null)
                return Ingredient(Menu.Drinks[free.Recipe], 0, p.X);
            return Queue > 0 && Tickets.Count < Capacity ? 6 : -2;
        }
        public string ActionLabel(Worker p, int i)
        {
            if (p.Loaded) return "送至" + Menu.Ingredients[p.Cargo] + "机";
            if (i < 0)
                return "靠近工位操作";
            if (i == ServiceBox && VisitorCup) return "送给" + Caller.Name;
            if (i < 6)
                return "加入" + Menu.Ingredients[i];
            if (i == 6)
                return Queue > 0 ? "收银接单" : "等待客人";
            if (i == 7 || i == 12)
                return (i == 7 ? Tray : Extra).Full ? (p.Cup.Full ? "交换饮品" : "取走饮品") : "放下饮品";
            if (i == 8 || i == 13)
                return "送出成品";
            if (i == 9)
                return "挑选原料箱";
            if (i >= 14)
                return StationName(i);
            return "按住摇匀";
        }
        public void Interact(int id, int i, float dt, bool initial)
        {
            if (Talking || Suspended || !Unlocked(i) || Stage != Stage.Open)
                return;
            var p = Team[id];
            var c = p.Cup;
            if (i != 10 && i != 11 && !initial)
                return;
            if (initial)
                p.Act = .27f;
            if (p.Loaded) { if (initial) DeliverBox(p, i); return; }
            if (i < 6)
            {
                if (c.Sealed)
                {
                    p.Say("已经封杯啦");
                    return;
                }
                int m = c.Mask | 1 << i;
                if (m == c.Mask)
                {
                    p.Say("已经加过了");
                    return;
                }
                if (!CanMix(m))
                {
                    p.Say("配方不搭哦");
                    return;
                }
                if (Shop.Stock[i] == 0)
                {
                    p.Say("缺" + Menu.Ingredients[i] + "，去货架搬箱");
                    return;
                }
                Shop.Stock[i]--;
                p.Cup.Mask = m;
                p.Cup.Hands |= 1 << id;
                p.Cup.Progress = 0;
                p.Cup.Tried = 0;
                p.Cup.Notes &= Cup.Flip;
                SoundAt(Sound.Pour);
                p.MessageTime = 0;
            }
            else if (i == 6)
            {
                if (Queue <= 0)
                {
                    p.Say("客人还在路上");
                    return;
                }
                if (Tickets.Count >= Capacity)
                {
                    p.Say("先完成手上的单");
                    return;
                }
                int r = PickRecipe();
                float life = (StartDay == 1 ? 78 : Math.Max(36, 57 - StartDay)) + (Shop.Has(1) ? 4 : 0) + Shop.Rank(0) + p.Record.Rank(0)
                   - (Shop.Prices[r] - Menu.Drinks[r].Price) * 2 + (People == 1 ? 8 : 0);
                Tickets.Add(MakeOrder(r, life, id));
                Queue--;
                p.Received++;
                Shop.XP[0]++;
                p.Record.XP[0]++;
                SoundAt(Sound.Pop);
                p.MessageTime = 0;
            }
            else if (i == 7 || i == 12)
            {
                ref Cup slot = ref (i == 7 ? ref Tray : ref Extra);
                if (!slot.Full && !p.Cup.Full)
                {
                    p.Say("这里可以传杯");
                    return;
                }
                p.Cup = slot;
                p.LastBeat = p.RecentlySealed = 0;
                if (p.Cup.Full) { p.Cup.Handed = true; p.Cup.Hands |= 1 << id; }
                slot = c;
                p.Helped++;
                SoundAt(Sound.Pass);
            }
            else if (i == 8 || i == 13 || i == Window)
            {
                if (!c.Full || !c.Sealed)
                {
                    p.Say(c.Full ? "先去中间摇茶" : "手上没有饮品");
                    return;
                }
                var t = Match(c, i, id);
                if (t == null)
                {
                    p.Say("没有对应订单");
                    return;
                }
                int dest = OrderStation(t, c);
                if ((i == 13 ? 8 : i) != dest)
                {
                    p.Say(dest == Charger ? "先去" + FinishLabel(t) : "请送到" + StationName(dest));
                    return;
                }
                int k = Tickets.IndexOf(t), price = Shop.Prices[t.Recipe];
                Combo = ComboTime > 0 ? Combo + 1 : 1;
                ComboTime = People == 1 ? 24 : 15;
                Longest = Math.Max(Combo, Longest);
                int tip = (t.Life > t.Max * .56f ? 2 : Shop.Has(2) ? 1 : 0) + Math.Min(Combo - 1, 4) + (Shop.Has(0) ? 1 : 0) + Shop.Rank(2) + p.Record.Rank(2) / 2;
                int hands = M.Count(c.Hands | (1 << id) | (1 << t.Cashier));
                if (hands > 1)
                {
                    int share = (hands - 1) * 2;
                    tip += share;
                    Coop += share;
                    Together++;
                }
                if (Shop.Special(t.Recipe))
                    tip += Shop.SpecialPay;
                OrderFavor(t, c);
                AddShowTips(c, ref tip);
                AwardOrder(t, c, ref price, ref tip);
                Gross += price;
                Tips += tip;
                Served++;
                p.Cup = default;
                p.Served++;
                Shop.XP[2]++;
                p.Record.XP[2]++;
                p.Record.Cups++;
                Tickets.RemoveAt(k);
                p.MessageTime = 0;
                Resource("+" + price + (hands > 1 ? "   合作小费 +" : "   小费 +") + tip, Map.X[i], Map.Y[i]);
                SoundAt(Sound.Coin);
            }
            else if (i == 9)
            {
                p.Arrive(9);
                SoundAt(Sound.Click);
            }
            else if (i >= 14)
            {
                SpecialStation(id, i);
            }
            else
            {
                if (Broken)
                {
                    p.Say("停电了，去修电箱");
                    p.Walking = false;
                    return;
                }
                int r = Menu.Find(c.Mask);
                if (c.Sealed || r < 0 || r >= Shop.Recipes)
                {
                    if (initial)
                        p.Say(c.Sealed ? "已经摇好了" : "还缺原料哦");
                    p.Walking = false;
                    return;
                }
                if (!p.WasMixing && !p.Shaking)
                {
                    p.MixId = NextBeatId();
                    p.SupportMask = 0;
                    p.RecentlySealed = 0;
                }
                p.Shaking = true;
                p.Cup.Progress += dt * MixRate(p);
                if (p.ShakeSound <= 0)
                {
                    SoundAt(Sound.Shake);
                    p.ShakeSound = .24f;
                }
                if (p.Cup.Sealed) Seal(id, p);
            }
        }
    }
}
