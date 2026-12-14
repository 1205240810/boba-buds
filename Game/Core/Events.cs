using System;
using System.IO;

namespace Boba;

[Flags]
public enum Label : byte
{
    None = 0, Finish = 1, Express = 2, Guest = 4, Twin = 8, Ice = 16
}
public partial class Shift
{
    public const int Charger = 14, Window = 15, ServiceBox = 16, LoadBelt = 17, TakeBelt = 18;
    public float Cooldown => 1.55f - .15f * Shop.Tools[1];
    public bool Ice => Script <= 8 || Script == 16 && Act == 1;
    public string WindowName => Chapter == 1 ? "船窗" : Chapter == 2 ? "月台" : "花车窗";
    public string FinishName => Ice ? "加冰" : Chapter == 2 ? "套杯套" : "盖花印";
    public string FinishLabel(Order o) => o.Has(Label.Ice) ? "加冰" : Chapter == 2 ? "套杯套" : "盖花印";
    public string StationName(int i) => i switch
    {
        Charger => Script == 16 ? "冰 / 印" : FinishName,
        Window => WindowName,
        ServiceBox => VisitorCup ? Caller.Name : Script == 11 ? "货台" : Broken ? "修电箱" : "电箱",
        LoadBelt => "投杯",
        TakeBelt => "取杯",
        _ => Menu.Stations[i]
    };
    public bool StationOpen(int i) => i switch
    {
        14 => Script is 5 or 7 or 8 or 12 or 13 or 14 or 15 or 16,
        15 => Script is 6 or 8 or 10 or 12 or 15 or 16,
        16 => VisitorCup || Script is 7 or 11 or 15,
        17 or 18 => Chapter == 2,
        _ => false
    };
    public bool Broken, StampEarned, FirstClear, NewRecord;
    public int Swept, Run, Pairs, Trophies, FastRepair, ExpressCount, FinishedCount, ExpressOnTime, Shipments, FireCount, BeltCount, ActFlags, Charge, RouteBonus, Dividends, StockBonus, LastRecipe, LastTwin, ExtraGross;
    public float Cheer, Fire, Fault, RepairAge, Truck, NextTruck, FirstDrink, TwinTimer, Trip, BeltTime, NewsTime, Afterglow;
    public string News = "";
    public Cup Belt;
    public int Act => Boss ? Math.Min(3, BossStep + 1) : Script == 16 ? (Elapsed < Duration / 3 ? 1 : Elapsed < 2 * Duration / 3 ? 2 : 3) : 0;
    public float TripLength => (Script == 12 ? 32 : Script == 10 ? 36 : 38) + (Shop.Built(5) ? 5 : 0);
    public bool Trips => Script is 6 or 8 or 10 or 12 or 15 or 16;
    public bool Music => Script == 8 && Elapsed % 28 >= 15;
    public bool Lightning => Script is 7 or 15;
    const float NoOutageAtClose = 10;
    public bool OutagePending => Stage == Stage.Open && Lightning && !Broken &&
        Fault > 0 && Time - Fault > NoOutageAtClose;
    public bool WarnOutage => OutagePending && (!Trips || Fault <= 5 && Fault <= Trip);
    int StoryCount => Script switch
    {
        1 => FirstDrink > 0 && FirstDrink <= 60 ? 1 : 0,
        2 or 10 => Pairs,
        3 => Swept,
        4 => Trophies,
        5 or 13 => FinishedCount,
        6 or 12 => ExpressOnTime,
        7 or 15 => FastRepair,
        8 => FireCount,
        9 => BeltCount,
        11 => Shipments,
        14 => FireCount,
        16 => M.Count(ActFlags),
        _ => 0
    };
    public bool Award => EventProgress >= Story.Count;
    public int FireCycle => Shop.Built(10) ? 2 : 3;
    public bool Praise => Charge >= 3 && Cheer <= 0;
    public int TotalStampCost => 40 + Chapter * 15;
    void StartEvents()
    {
        BossStep = BossGauge = Varieties = ChallengeCount = Deliveries = 0;
        Swept = Pairs = Trophies = FastRepair = ExpressCount = FinishedCount = ExpressOnTime = Shipments = FireCount = BeltCount = 0;
        ActFlags = Charge = RouteBonus = Dividends = StockBonus = LastRecipe = LastTwin = ExtraGross = 0;
        Broken = StampEarned = FirstClear = NewRecord = false;
        Cheer = Fire = RepairAge = Truck = FirstDrink = TwinTimer = BeltTime = NewsTime = Afterglow = 0;
        News = "";
        Belt = default;
        Run = 1;
        Trip = TripLength;
        Fault = Script == 7 ? 27 : 22;
        NextTruck = 14;
        if (Script == 3)
            SpillNext = 9;
        if (Script == 15)
            SpillNext = 15;
        if (Script is 2 or 10)
            Queue = Math.Max(2, Queue);
    }
    void Notice(string text, float time = 3.3f, Sound cue = Sound.Bell)
    {
        News = text;
        NewsTime = time;
        SoundAt(cue);
    }
    public void Rally()
    {
        if (Praise && Stage == Stage.Open)
        {
            Charge = 0;
            Cheer = 8 + Shop.Tools[3] * 2 + (Shop.Built(11) ? 4 : 0);
            Notice("茶气满满！全员加速，订单暂停倒计时", 3.3f, Sound.Cheer);
        }
    }
    void Events(float dt)
    {
        Cheer -= dt;
        Fire -= dt;
        NewsTime -= dt;
        Farewell = Math.Max(0, Farewell - dt);
        Afterglow -= dt;
        TwinTimer -= dt;
        if (BeltTime > 0)
        {
            BeltTime -= dt;
            if (BeltTime <= 0)
                SoundAt(Sound.Ding);
        }
        if (Trips)
        {
            Trip -= dt;
            if (Trip <= 0)
            {
                Run++;
                Trip += TripLength;
                Queue = Math.Min(LineLimit, Queue + (Script == 10 ? 3 : 2));
                Rush = 13;
                Notice(Chapter == 1 ? "渡轮到港！船窗接到新订单" : Chapter == 2 ? "列车进站！乘客涌进店里" : "花车巡游！客人来了", 3.3f, Chapter == 1 ? Sound.Horn : Chapter == 2 ? Sound.Chime : Sound.Cheer);
            }
        }
        if (Lightning)
        {
            if (!Broken)
            {
                Fault = Math.Max(0, Fault - dt);
                if (Fault <= 0 && Time > NoOutageAtClose)
                {
                    Broken = true;
                    RepairAge = 0;
                    Notice("停电啦！点前方的电箱复电", 4, Sound.Storm);
                }
            }
            else
            {
                RepairAge += dt;
                if (RepairAge > (Shop.Built(4) ? 9 : 16))
                {
                    Broken = false;
                    Fault = Script == 7 ? 43 : 30;
                    Notice("备用电源启动，摇茶台恢复了");
                }
            }
        }
        if (Script == 11)
        {
            NextTruck -= dt;
            Truck -= dt;
            if (NextTruck <= 0)
            {
                NextTruck = 37;
                Truck = 16;
                Notice("货车来了！去货台领一箱原料", 3.3f, Sound.Horn);
            }
        }
        if (Script == 8 && Elapsed % 28 >= 15 && (Elapsed - dt) % 28 < 15)
            Notice("乐队开唱！接下来 13 秒收入翻倍");
        if (Script == 16 && !Boss)
        {
            int was = Elapsed - dt < Duration / 3 ? 1 : Elapsed - dt < 2 * Duration / 3 ? 2 : 3;
            if (was != Act)
            {
                Queue = Math.Min(LineLimit, Queue + 2);
                Rush = 15;
                Notice(Act == 2 ? "第二幕 · 到左侧为茶杯盖上花印" : "终幕 · 花车来了，去右侧送茶！", 4);
            }
        }
    }
    void PlacePearls()
    {
        Spill = Script == 3 ? 14 : 17;
        SpillNext = Script == 3 ? 18 : Script == 15 ? 21 : 27 + Roll(13);
        SpillX = (Roll(2) == 0 ? -1 : 1) * (2.65f + Roll(22) * .1f);
        SpillY = Roll(2) == 0 ? -Map.Depth + .59f : Map.Depth - .57f;
        if (Script == 3)
        {
            SpillX = Roll(2) == 0 ? -3.38f : 2.98f;
            Notice("珍珠撒了！对着珍珠堆按空格冲刺");
        }
    }
    public int OrderStation(Order order, Cup cup)
    {
        if (NeedsTray(order, cup)) return 7;
        if (NeedsBelt(order, cup)) return LoadBelt;
        if (order.Has(Label.Finish) && (!cup.Pressed || cup.Iced != order.Has(Label.Ice)))
            return Charger;
        if (order.Has(Label.Express))
            return Window;
        return 8;
    }
    public Order Match(Cup cup, int stop = -1, int maker = -1)
    {
        if (maker >= 0)
        foreach (var t in Tickets)
            if (t.Assigned == maker && Menu.Drinks[t.Recipe].Mask == cup.Mask &&
                (stop < 0 || (stop == 13 ? 8 : stop) == OrderStation(t, cup)))
                return t;
        Order first = null;
        foreach (var o in Tickets)
        if (Menu.Drinks[o.Recipe].Mask == cup.Mask)
        {
            int i = OrderStation(o, cup);
            if ((stop == 13 ? 8 : stop) == i)
                return o;
            if (first == null)
                first = o;
        }
        return first;
    }
    public string Badge(Order o)
    {
        if (Boss && o.Act > 0) return TrialTag(o);
        string text = o.Has(Label.Finish) ? FinishLabel(o) : "";
        if (o.Has(Label.Express))
            text += (text == "" ? "" : " · ") + WindowName;
        if (o.Has(Label.Guest))
            return "房东";
        if (o.Has(Label.Twin) && text == "")
            return "双杯 " + ((o.Id + 1) / 2);
        return text;
    }
    Order MakeOrder(int r, float life, int id)
    {
        int no = Number + 1;
        if (Script is 2 or 10)
        {
            if (no % 2 == 0)
                r = LastRecipe;
            else
            {
                LastRecipe = r;
                Queue = Math.Min(LineLimit, Queue + 1);
            }
        }
        Label tag = Script switch
        {
            2 => Label.Twin,
            4 when no % 3 == 1 => Label.Guest,
            5 when no % 3 != 0 => Label.Finish | Label.Ice,
            6 when no % 3 != 0 => Label.Express,
            7 when no % 3 == 1 => Label.Finish | Label.Ice,
            8 => (no % 4) switch { 1 => Label.Finish | Label.Ice, 2 => Label.Express, 3 => Label.Express | Label.Finish | Label.Ice, _ => Label.None },
            10 => Label.Twin | (((no + 1) / 2) % 2 == 1 ? Label.Express : Label.None),
            12 => (no % 3) switch { 1 => Label.Express, 2 => Label.Finish | Label.Express, _ => Label.Finish },
            13 when no % 4 != 0 => Label.Finish,
            14 when no % 3 == 1 => Label.Finish,
            15 => (no % 3) switch { 1 => Label.Finish, 2 => Label.Express, _ => Label.None },
            16 => Act == 1 ? Label.Finish | Label.Ice : Act == 2 ? Label.Finish : (no % 3 == 0 ? Label.Finish : Label.None) | Label.Express,
            _ => Label.None
        };
        if (Boss && !BossClear)
        {
            tag = TrialLabel(Act);
            life += Chapter == 0 && Act == 2 ? 15 : 10;
        }
        if (tag.HasFlag(Label.Guest))
            life = Math.Max(35, life * .78f);
        if (tag.HasFlag(Label.Finish))
            life += 7;
        if (tag.HasFlag(Label.Twin))
            life += 8;
        if (tag.HasFlag(Label.Express))
            life += 4;
        return new Order(++Number, r, life + Shop.Tools[2] * 3) { Cashier = id, Tag = tag, Run = Run, Act = Boss && BossClear ? 0 : Act };
    }
    void SpecialStation(int id, int i)
    {
        var p = Team[id];
        var c = p.Cup;
        if (i == Charger)
        {
            if (!c.Sealed)
            {
                p.Say("请先摇匀封杯");
                return;
            }
            Order o = Match(c, Charger, id);
            if (o == null || !o.Has(Label.Finish))
            {
                p.Say("这杯不用加工");
                return;
            }
            if (c.Pressed && c.Iced == o.Has(Label.Ice))
            {
                p.Say("已经做好啦");
                return;
            }
            p.Cup.Pressed = true;
            p.Cup.Iced = o.Has(Label.Ice);
            p.Cup.Hands |= 1 << id;
            p.Say(FinishLabel(o) + "完成！", 1);
            SoundAt(Sound.Stamp);
        }
        else if (i == ServiceBox)
        {
            if (VisitorCup) { ServeVisitor(p); return; }
            if (Script == 11)
            {
                if (Truck <= 0)
                {
                    p.Say("货车还没到");
                    return;
                }
                Truck = 0;
                Shipments++;
                for (int a = 0; a < Shop.Inputs; a++)
                    Shop.Reserve[a] += Math.Max(0, Math.Min(Shop.Built(7) ? 4 : 2, 99 - Shop.Total(a)));
                p.Say("后仓各到货 " + (Shop.Built(7) ? 4 : 2) + " 份");
                SoundAt(Sound.Buy);
            }
            else if (Broken)
            {
                if (RepairAge <= 8)
                    FastRepair++;
                Broken = false;
                Fault = Script == 7 ? 43 : 30;
                p.Say("来电啦！");
                Notice("灯亮了，继续摇茶！", 1.55f);
            }
            else
                p.Say("电力正常");
        }
        else if (i == LoadBelt)
        {
            if (Belt.Full)
            {
                p.Say("先取走另一端的杯子");
                return;
            }
            if (!c.Full)
            {
                p.Say("拿杯子来投放");
                return;
            }
            Belt = c;
            Belt.Hands |= 1 << id;
            Belt.Sent = true;
            p.Cup = default;
            BeltTime = Shop.Built(6) ? .9f : 1.8f;
            SoundAt(Sound.Pass);
        }
        else if (i == TakeBelt)
        {
            if (!Belt.Full || BeltTime > 0)
            {
                p.Say(BeltTime > 0 ? "马上到！" : "上方投杯，下方取杯");
                return;
            }
            if (c.Full)
            {
                p.Say("要空手来取");
                return;
            }
            p.Cup = Belt;
            p.Cup.Hands |= 1 << id;
            Belt = default;
            SoundAt(Sound.Pass);
        }
    }
    void AwardOrder(Order o, Cup c, ref int price, ref int tip)
    {
        int regular = price;
        ChallengeOrder(o, c, ref price, ref tip);
        if (Served == 0)
            FirstDrink = Math.Max(.01f, Elapsed);
        if (o.Has(Label.Twin))
        {
            int twin = (o.Id + 1) / 2;
            if (LastTwin == twin && TwinTimer > 0)
            {
                Pairs++;
                int pair = Shop.Built(2) ? 16 : 10;
                price += pair;
                Notice("双杯约定成功！团费 +" + pair, 1.65f);
            }
            else
            {
                LastTwin = twin;
                TwinTimer = 26;
            }
        }
        if (o.Has(Label.Guest))
        {
            price += 6;
            if (o.Life >= o.Max * .5f)
            {
                Trophies++;
                tip += 6;
                Notice("房东比了个大拇指！", 1.5f);
            }
        }
        if (o.Has(Label.Finish))
        {
            FinishedCount++;
            price += 3;
            if (o.Has(Label.Ice) && Shop.Built(3)) price += 4;
            if (Chapter == 2 && Shop.Built(8)) price += 5;
            if (Chapter == 3 && !o.Has(Label.Ice) && Shop.Built(9)) price += 5;
        }
        if (o.Has(Label.Express))
        {
            ExpressCount++;
            if (o.Run == Run)
            {
                price += Shop.Built(8) ? 11 : 8;
                ExpressOnTime++;
            }
        }
        if (c.Sent)
        {
            BeltCount++;
            if (Script == 9)
                price += 6;
        }
        if (Music)
        {
            price += regular;
            FireCount++;
        }
        if (Script is 14 or 16)
        {
            if (Fire > 0)
                price += 9;
            if ((Served + 1) % FireCycle == 0)
            {
                Fire = 12;
                FireCount++;
                Notice("烟花盛放！12 秒内每杯多收 9 元", 3.3f, Sound.Firework);
            }
        }
        if (Script == 16 && o.Act >= 1)
            ActFlags |= 1 << (o.Act - 1);
        ExtraGross += price - regular;
        Afterglow = .9f;
        Charge = Math.Min(3, Charge + 1);
    }
    void SettleRoute()
    {
        FirstClear = Win && StartDay == Shop.Progress;
        int index = Voyage.Index(StartDay);
        StampEarned = Win && Award && !Shop.Badged(index);
        if (StampEarned)
        {
            Shop.Stamps |= 1UL << index;
            RouteBonus = TotalStampCost;
        }
        NewRecord = Gross > Shop.Records[index];
        if (StartDay <= Voyage.Total)
        {
            Shop.Records[index] = Math.Max(Shop.Records[index], Gross);
            Shop.Medals[index] = Math.Max(Shop.Medals[index], DayStars);
        }
        if (Win)
        for (int j = 0; j < Shop.BranchCount; j++)
        {
            if (Shop.Modes[j] == 0)
                Dividends += Shop.Share(j);
            else
            for (int i = 2 * j; i < 2 * j + 2; i++)
            {
                int gift = Math.Max(0, Math.Min(99 - Shop.Total(i), Shop.Supply(j)));
                StockBonus += gift;
                Shop.Reserve[i] += gift;
            }
        }
        Bonus += RouteBonus + Dividends;
        if (Win)
        {
            if (FirstClear)
            {
                int count = Shop.Inputs;
                Shop.Day = Shop.Peak = Math.Min(100000, Shop.Day + 1);
                if (Shop.Inputs > count)
                    Shop.Reserve[count] += Math.Max(0, Math.Min(6, 99 - Shop.Total(count)));
            }
            else
                Shop.Day = Shop.Progress;
        }
    }
    public void WriteEvents(BinaryWriter w)
    {
        w.Write(Broken);
        w.Write(StampEarned);
        w.Write(FirstClear);
        w.Write(NewRecord);
        foreach (int n in new[] { Swept, Run, Pairs, Trophies, FastRepair, ExpressCount, FinishedCount, ExpressOnTime, Shipments, FireCount, BeltCount, ActFlags, Charge, RouteBonus, Dividends, StockBonus, LastRecipe, LastTwin, ExtraGross })
            w.Write(n);
        foreach (float v in new[] { Cheer, Fire, Fault, RepairAge, Truck, NextTruck, FirstDrink, TwinTimer, Trip, BeltTime, NewsTime, Afterglow })
            w.Write(v);
        w.Write(News);
        Belt.Write(w);
        WriteExtra(w);
    }
    public void ReadEvents(BinaryReader r)
    {
        Broken = r.ReadBoolean();
        StampEarned = r.ReadBoolean();
        FirstClear = r.ReadBoolean();
        NewRecord = r.ReadBoolean();
        Swept = r.ReadInt32();
        Run = r.ReadInt32();
        Pairs = r.ReadInt32();
        Trophies = r.ReadInt32();
        FastRepair = r.ReadInt32();
        ExpressCount = r.ReadInt32();
        FinishedCount = r.ReadInt32();
        ExpressOnTime = r.ReadInt32();
        Shipments = r.ReadInt32();
        FireCount = r.ReadInt32();
        BeltCount = r.ReadInt32();
        ActFlags = r.ReadInt32();
        Charge = r.ReadInt32();
        RouteBonus = r.ReadInt32();
        Dividends = r.ReadInt32();
        StockBonus = r.ReadInt32();
        LastRecipe = r.ReadInt32();
        LastTwin = r.ReadInt32();
        ExtraGross = r.ReadInt32();
        Cheer = r.ReadSingle();
        Fire = r.ReadSingle();
        Fault = r.ReadSingle();
        RepairAge = r.ReadSingle();
        Truck = r.ReadSingle();
        NextTruck = r.ReadSingle();
        FirstDrink = r.ReadSingle();
        TwinTimer = r.ReadSingle();
        Trip = r.ReadSingle();
        BeltTime = r.ReadSingle();
        NewsTime = r.ReadSingle();
        Afterglow = r.ReadSingle();
        News = r.ReadString();
        Belt = Cup.Read(r);
        ReadExtra(r);
    }
}
