using System;
using System.IO;
namespace Boba;

public static class Plaza
{
    public const int Vendor = 0, Dock = 1, Price = 2, Gate = 3, Decor = 4, Tools = 5, Map = 6, Branch = 7, Club = 8, Works = 9, Gifts = 10, Count = 11;
    public static bool North(int stop) => stop < 4 || stop == Works || stop == Gifts;
    public static readonly string[] Signs = { "果蔬集市", "收货仓", "价目板", "进店营业", "木工坊", "研究所", "邮船码头", "分店行", "合伙人", "街坊", "回礼" };
    public static readonly int[] Unlock = { 1, 1, 2, 1, 2, 4, 1, 13, 1, 3, 6 };
    public static readonly int[] Icons = { 5, 37, 1, 6, 16, 39, 33, 6, 26, 38, 42 };
}
public partial class Worker
{
    // Crate is one-based, to keep default keys and an empty hand equal to zero.
    public int Crate, Units, Visit = -1, VisitSerial, Receipt, Ack;
    public int Cargo => Crate - 1;
    public bool Loaded => Crate > 0;
    public bool Participated;
    public Guid Id;
    public Career Record = new Career();
    public void Arrive(int i)
    {
        Visit = i;
        VisitSerial++;
    }
    public void WriteCargo(BinaryWriter w)
    {
        w.Write((byte)Crate);
        w.Write((byte)Units);
        w.Write((byte)(Visit + 1));
        w.Write(VisitSerial);
        w.Write(Receipt);
        w.Write(Ack); w.Write(Vx); w.Write(Vy);
        w.Write(Participated);
        Record.Write(w);
    }
    public void ReadCargo(BinaryReader r)
    {
        Crate = M.Limit(r.ReadByte(), 0, 6);
        Units = M.Limit(r.ReadByte(), 0, 6);
        Visit = M.Limit(r.ReadByte() - 1, -1, Plaza.Count - 1);
        VisitSerial = r.ReadInt32();
        Receipt = r.ReadInt32();
        Ack = r.ReadInt32(); Vx = r.ReadSingle(); Vy = r.ReadSingle();
        Participated = r.ReadBoolean();
        Record = Career.Read(r);
    }
}
public partial class Shift
{
    public int LineLimit => People + 2;
    public bool CargoInTransit => Array.Exists(Team, t => t.Online && t.Loaded);
    public bool Carried(int i) => Array.Exists(Team, t => t.Online && t.Cargo == i);
    public void ReturnToTown()
    {
        Stage = Stage.Plan;
        ClearShow();
        MeetingId = -1;
        SceneState = Meeting.None;
        People = Count;
        Tickets.Clear();
        Queue = 0;
        Spill = Cheer = FloatTime = 0;
        for (int i = 0; i < 4; i++)
            Spawn(i, Team[i].Online);
    }
    public void Attach(int index, Guid key, int name)
    {
        var p = Team[index];
        p.Id = key;
        p.Record = Shop.Partner(key, name) ?? throw new InvalidDataException("工牌册已满");
        p.Duty = p.Record.Duty;
        if (Stage == Stage.Open)
        {
            p.Online = true;
            p.Moving = p.Walking = false;
            p.Ack = p.Receipt = 0;
            p.Vx = p.Vy = 0;
            p.Say("回来啦！");
            AdjustStaffing();
        }
        else Spawn(index, true);
    }
    public int MarketNear(Worker p)
    {
        var map = Layout.Town;
        int near = -1;
        float best = 1.72f;
        for (int i = 0; i < Plaza.Count; i++)
        {
            float d = M.Len(p.X - map.X[i], p.Y - map.Y[i]);
            if (d < best) { near = i; best = d; }
        }
        return near;
    }
    public int Emergency(int i) => (Shop.PackCost(i) / 2 + 5) * (Script == 11 ? 2 : 1);
    public int NeedItem(Worker p)
    {
        if (VisitorCup)
        {
            int need = Menu.Drinks[Caller.Recipe].Mask;
            if ((p.Cup.Mask & need) == p.Cup.Mask)
            for (int i = 0; i < Shop.Inputs; i++)
                if ((need & ~p.Cup.Mask & (1 << i)) != 0 && Shop.Stock[i] == 0) return i;
        }
        foreach (var o in Tickets)
        {
            int want = Menu.Drinks[o.Recipe].Mask;
            if ((want & p.Cup.Mask) != p.Cup.Mask) continue;
            for (int i = 0; i < Shop.Inputs; i++)
                if ((want & ~p.Cup.Mask & (1 << i)) != 0 && Shop.Stock[i] == 0) return i;
        }
        int k = 0;
        for (int i = 1; i < Shop.Inputs; i++)
            if (Shop.Stock[i] < Shop.Stock[k]) k = i;
        return k;
    }
    // At the market a paid box stays on the invoice until delivery. A disconnect simply
    // releases the reservation. At work a held box has already left the storeroom.
    public void PutBack(Worker p)
    {
        if (!p.Loaded) return;
        if (Stage == Stage.Open) Shop.Reserve[p.Cargo] += p.Units;
        p.Crate = p.Units = 0;
        p.Walking = false;
        p.Say(Stage == Stage.Plan ? "留在摊位，回来可再领" : "已退回后仓");
    }
    void TakeBox(Worker p, int i)
    {
        if (p.Loaded || i < 0 || i >= 6 || (Stage == Stage.Plan ? !Shop.CanOrder(i) : i >= Shop.Inputs)) return;
        if (Stage == Stage.Plan)
        {
            if (MarketNear(p) != Plaza.Vendor) { p.Say("请靠近果蔬集市"); return; }
            if (Carried(i)) { p.Say("伙伴正在搬这箱"); return; }
            if (Shop.Pending[i] == 0 && !Shop.Buy(i))
            {
                p.Say(Shop.Total(i) > 93 ? "仓库已满" : "资金不足");
                return;
            }
            p.Units = Shop.Pending[i];
            p.Crate = i + 1;
            p.Say(Shop.WorkOrder?.Ingredient == i ? "送给街坊建新设施" : "送去收货仓", 1.1f);
            Save();
        }
        else if (Stage == Stage.Open)
        {
            if (Nearest(p) != 9) { p.Say("请靠近货架"); return; }
            int need = Shop.Tank - Shop.Stock[i];
            if (need <= 0) { p.Say("料机已满"); return; }
            if (Shop.Reserve[i] == 0)
            {
                Expenses += Emergency(i);
                Shop.Reserve[i] += 3;
                p.Say("急购 3 份 · 送到" + Menu.Ingredients[i]);
            }
            else p.Say("送去" + Menu.Ingredients[i] + "机");
            p.Units = Math.Min(need, Math.Min(6, Shop.Reserve[i]));
            Shop.Reserve[i] -= p.Units;
            p.Crate = i + 1;
        }
        p.Walking = false;
        SoundAt(Sound.Buy);
    }
    void DeliverBox(Worker p, int at)
    {
        int i = p.Cargo;
        bool town = Stage == Stage.Plan;
        if (town && at == Plaza.Works) { OpenProject(p); return; }
        if (at != (town ? Plaza.Dock : i))
        {
            p.Say(town ? "先送到收货仓" : "请送到" + Menu.Ingredients[i] + "机");
            p.Walking = false;
            return;
        }
        int n = Math.Max(0, Math.Min(Shop.Tank - Shop.Stock[i], p.Units));
        if (town) Shop.Pending[i] -= p.Units;
        Shop.Stock[i] += n;
        Shop.Reserve[i] += p.Units - n;
        if (n > 0 || town)
        {
            p.Record.Boxes++;
            p.Record.XP[3]++;
            if (!town)
            {
                Deliveries++;
                p.Refills++;
                Shop.XP[3]++;
                p.Helped++;
            }
        }
        p.Say(Menu.Ingredients[i] + (town ? "入库 +" + p.Units : n > 0 ? "补入 +" + n : "满了，已退仓"));
        p.Crate = p.Units = 0;
        p.Act = .31f;
        SoundAt(Sound.Stamp);
        if (town) Save();
    }
    void MarketInteraction(Worker p, Keys key)
    {
        int stop = MarketNear(p);
        bool auto = p.Walking && M.Len(p.X - p.Tx, p.Y - p.Ty) < (p.Auto < 0 ? .12f : Count > 1 ? .94f : .59f);
        if (auto && stop != p.Auto && p.Auto >= 0) return;
        if (auto) p.Walking = false;
        if (!(key.Use || auto && stop >= 0)) return;
        if (stop < 0) { p.Say("靠近摊位再互动"); return; }
        p.Angle = Plaza.North(stop) ? MathF.PI : 0;
        if (p.Loaded) { DeliverBox(p, stop); return; }
        if (Shop.Progress < Plaza.Unlock[stop]) { p.Say("第 " + Plaza.Unlock[stop] + " 天开放"); return; }
        p.Act = .27f;
        p.Arrive(stop);
        SoundAt(Sound.Click);
    }
    void SettleCrew()
    {
        foreach (var p in Team)
        {
            if (!p.Participated) continue;
            var card = p.Record;
            card.Shifts++;
            card.LastDay = StartDay;
            card.Best = Math.Max(card.Best, Longest);
            if (Win) card.Wins |= 1UL << Voyage.Index(StartDay);
            card.Duty = p.Duty;
        }
    }
}
