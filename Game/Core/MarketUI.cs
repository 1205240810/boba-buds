using System;
using System.Linq;
using static Boba.Canvas;

namespace Boba;
public sealed partial class WorldApp
{
    int visitSerial, rosterPage, routePage, autoStop = -1;
    bool supplyMenu;
    public int PlanPage => tab;
    public bool Picking => supplyMenu;
    void Navigate(int stop)
    {
        tab = -1;
        journal = confirm = book = 0;
        autoStop = stop;
        preview = false;
    }
    void CheckVisit()
    {
        var p = s.Team[me];
        if (visitSerial == p.VisitSerial) return;
        visitSerial = p.VisitSerial;
        if (p.Loaded || p.Visit < 0) return;
        if (s.Stage == Stage.Open)
        {
            if (p.Visit == 9) supplyMenu = true;
            return;
        }
        if (s.Stage != Stage.Plan) return;
        Play(Sound.Pop);
        confirm = book = 0;
        switch (p.Visit)
        {
            case Plaza.Gifts: OpenGifts(0, shop.ThankYou); break;
            case Plaza.Works: district = shop.Contract >= 0 ? shop.Contract / 3 : s.Chapter; journal = 8; break;
            case Plaza.Vendor: supplyMenu = true; break;
            case Plaza.Dock: tab = 1; break;
            case Plaza.Price: tab = 2; break;
            case Plaza.Gate: tab = 0; break;
            case Plaza.Decor: tab = 3; break;
            case Plaza.Tools: Launch(3); break;
            case Plaza.Map: Launch(1); break;
            case Plaza.Branch: Launch(2); break;
            case Plaza.Club: tab = 4; break;
        }
    }
    void DrawTeam(float left, float top, float stride)
    {
        for (int j = 0; j < 4; j++)
        {
            var p = s.Team[j];
            float x = left + j * stride, w = stride - 8;
            c.Round(x, top, w, 74, 17, p.Online ? Menu.PlayerColor[j] : 0xE9E0CF);
            if (p.Online)
            {
                c.Text((j + 1) + "P  " + p.Record.Alias, x + w / 2, top + 22, 19, Ink);
                string state = p.Loaded ? "搬货" : j == 0 ? "店长" : (room.Ready & (1 << j)) != 0 ? "就绪" : (s.Street.Members & (1 << j)) != 0 ? "合奏" : "逛街";
                c.Text(Menu.Duties[p.Duty] + " · " + state, x + w / 2, top + 52, 16, Ink);
                if (j == me && c.Tap(x, top, w, 74)) CycleDuty();
            }
            else c.Text(Multi ? "等店员" : "空位", x + w / 2, top + 37, 17, Subtle);
        }
    }
    public Point MarketPoint(int i)
    {
        var map = Layout.Town;
        var pos = c.Cam.Screen(map.X[i], map.Y[i], 0);
        if (i == Plaza.Works) pos.X += 6;
        if (i == Plaza.Gifts) pos.X += 6;
        pos.Y = (Plaza.North(i) ? 160 : 614) + 2.6f * M.Sin(t * 2.9f + i * 2);
        return pos;
    }
    // Prefer the space above a worker. Move below when a sign is above the hat,
    // and stagger other nameplates when partners crowd the same stand.
    void MarketNames()
    {
        Span<Point> drawn = stackalloc Point[4];
        Span<float> widths = stackalloc float[4];
        int used = 0;
        for (int order = 0; order < 4; order++)
        {
            int j = (me + order) % 4;
            var a = j == me ? scene.LocalPose ?? s.Team[j] : s.Team[j];
            if (!a.Online) continue;
            var pos = c.Cam.Screen(a.X, a.Y, a.Record.Hat > 0 || shop.Outfit == 3 ? 2.495f : 2.18f);
            string label = a.MessageTime > 0 ? a.Message : a.Loaded ? Menu.Ingredients[a.Cargo] + " × " + a.Units : (j + 1) + "P  " + a.Record.Alias;
            float w = Math.Min(226, c.Width(label, 16) + 24);
            float x = M.Clamp(pos.X, w / 2 + 12, 1428 - w / 2);
            float y = pos.Y < 218 ? c.Cam.Screen(a.X, a.Y, 0).Y + 28 : pos.Y;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                bool overlap = false;
                for (int k = 0; k < used; k++)
                    overlap |= Math.Abs(drawn[k].X - x) < (widths[k] + w) / 2 + 3 && Math.Abs(drawn[k].Y - y) < 35;
                if (!overlap) break;
                y += pos.Y < 300 ? 37 : -37;
            }
            widths[used] = w;
            drawn[used++] = new Point(x, y);
            c.Panel(x - w / 2, y - 15, w, 30, 12, a.MessageTime > 0 ? Paper : Menu.PlayerColor[j], j == me ? Deep : Ink, 2, 2);
            c.Text(label, x, y, 16, Ink, 0, 255, w - 13);
        }
    }
    void Acknowledging(float x, float y)
    {
        c.Round(x - 16, y - 8, 32, 16, 8, Ink);
        for (int k = -1; k <= 1; k++)
            c.Round(x - 2.3f + k * 8, y - 2.3f + 2.6f * M.Sin(t * 10 - k * 1.7f), 4.6f, 4.6f, 2.3f, Gold);
    }
    void InviteButton(float x, float y, float w)
    {
        if (room.CloudFailed && Owner)
        {
            if (c.Button("重新开房", x, y, w, 48, Gold, 18, 7))
                Toast(room.CloudHost() ? "保留进度重新开房，请把新房间码发给伙伴" : room.Error);
        }
        else if (c.Button("复制邀请", x, y, w, 48, Gold, 18, 7, room.Pin.Length > 0 && !room.Connecting))
            Toast(CopyInvite?.Invoke(room.Invite) == true ? "邀请已复制，朋友在加入小店时按 Ctrl + V" : "请手动分享房间码");
    }
    Keys Market()
    {
        var p = s.Team[me];
        var map = Layout.Town;
        Keys key = new Keys { X = f.DX, Y = f.DY, Dash = f.Dash, Use = f.Use, Dump = f.Dump,
            Call = f.Ping >= 0, Ping = Math.Max(0, f.Ping) };
        int near = s.MarketNear(scene.LocalPose ?? p), zone = s.Chapter;
        bool build = p.Loaded && shop.WorkOrder?.Ingredient == p.Cargo;
        int tip = p.Loaded ? (build ? Plaza.Works : Plaza.Dock) : shop.WorkOrder != null || shop.Waiting >= 0 || HasShortage() ? Plaza.Vendor : Plaza.Gate;
        if (f.Enter) autoStop = tip;
        if (autoStop >= 0) { key.Walk = true; key.Station = autoStop; autoStop = -1; }
        c.Panel(23, 20, 419, 89, 23);
        c.Icon(new[] { 6,35,36,43 }[zone], 69, 63, 59);
        c.Text(Voyage.Places[zone] + "  /  " + Voyage.Local(shop.Day).ToString("00") + " · 12", 113, 47, 23, Ink, -1);
        c.Text("第 " + shop.Day + " 天   " + s.Story.Name, 113, 80, 18, Deep, -1);
        if (c.Circle(40, 399, 62, 48, Cream)) Launch(5);
        c.Panel(455, 20, 354, 89, 23);
        Coin(493, 48, shop.Cash, 23);
        c.Text("目标 " + s.Predict() + " 元", 783, 48, 20, Deep, 1);
        c.Icon(38, 493, 82, 30);
        c.Text(shop.BadgeCount + " / 48", 520, 82, 17, Subtle, -1);
        c.Icon(2, 662, 82, 28);
        c.Text(shop.MedalsTotal + " / 144", 783, 82, 17, Subtle, 1);
        if (c.Tap(455, 20, 354, 89)) Launch(6);
        if (Multi)
        {
            c.Panel(822, 20, 390, 89, 22);
            c.Text(room.Cloud ? "腾讯云  ·  " + (room.CloudFailed ? "已断开" : room.Pin == "" ? "正在开房" : room.Pin) : "房间码  " + room.Pin, 845, 48, 20, Ink, -1);
            c.Text(room.Cloud ? (Owner ? "店长存档" : room.RoundTripMs > 0 ? room.RoundTripMs + " ms" : "工牌已绑定") + "   " + s.Count + " / 4" : room.Address, 845, 80, 16, Deep, -1, 255, 197);
            InviteButton(1054, 39, 140);
        }
        else
        {
            c.Panel(822, 20, 390, 89, 22);
            c.Icon(29, 861, 64, 47);
            c.Text("店铺 " + Storage.Slot + "   ·   " + p.Record.Alias + " 的工牌", 903, 46, 20, Ink, -1);
            c.Text("已出勤 " + p.Record.Shifts + " 天  ·  搬运 " + p.Record.Boxes + " 箱", 903, 80, 17, Deep, -1);
            if (c.Tap(822, 20, 390, 89)) { rosterPage = 0; journal = 7; }
        }
        if (c.Circle(8, 1257, 62, 54)) overlay = 1;
        if (c.Circle(Muted ? 12 : 11, 1323, 62, 54)) ToggleSound();
        if (c.Circle(17, 1388, 62, 54) || f.Cancel)
        {
            if (Multi) overlay = 5;
            else Home();
            return default;
        }
        MarketNames();
        for (int i = 0; i < Plaza.Count; i++)
        {
            var pos = MarketPoint(i);
            bool open = shop.Progress >= Plaza.Unlock[i], focus = tip == i;
            string label = open ? Plaza.Signs[i] : Plaza.Signs[i] + " · " + Plaza.Unlock[i] + " 天";
            if (i == Plaza.Vendor && shop.Waiting >= 0) label = "集市 · 待取货";
            if (i == Plaza.Dock && p.Loaded && !build) label = "送到这里";
            if (i == Plaza.Works) label = !open ? "街坊·3天" : build ? "交工" : "街坊";
            if (i == Plaza.Gifts && !open) label = "回礼·6天";
            float w = i is Plaza.Works or Plaza.Gifts ? 107 : open ? 153 : 163;
            if (c.Button(label, pos.X - w / 2, pos.Y - 21, w, 42, focus ? Gold : near == i ? Teal : open ? Paper : 0xE7DCC9,
                         open ? 19 : 16, open ? Plaza.Icons[i] : 10))
            {
                key.Walk = true;
                key.Station = i;
            }
            if (open && (Growth.Fresh(shop, i) || i == Plaza.Gifts && shop.ThankYou >= 0))
                c.Icon(2, pos.X + w / 2 - 7, pos.Y - 19 + 2 * M.Sin(t * 5 + i), 28);
            if (room.InTransit && room.LastStop == i)
                Acknowledging(pos.X, pos.Y + (Plaza.North(i) ? 36 : -34));
            else if (focus)
                c.Icon(31, pos.X, pos.Y + (Plaza.North(i) ? 36 : -34), 27 + 3 * M.Sin(t * 5));
        }
        c.Panel(24, 675, 1392, 112, 24, Paper, Ink, 3, 5);
        DrawTeam(42, 693, 122);
        string guide = build ? "把这箱" + Menu.Ingredients[p.Cargo] + "送给街坊，完成" + shop.WorkOrder.Name : p.Loaded ? "正搬着" + Menu.Ingredients[p.Cargo] + "  ·  送到收货仓，按 E 入库" :
            shop.WorkOrder != null ? "街坊委托  ·  " + shop.WorkOrder.Name + "需要一箱" + Menu.Ingredients[shop.WorkOrder.Ingredient] :
            shop.Waiting >= 0 ? "集市有已付货款的箱子，可直接领取" :
            HasShortage() ? "余料见底，开门前先去集市买一箱" : s.Boss ? "关底  ·  " + s.BossName + "   三轮验收" :
            s.Street.Gift ? "合奏奖励就绪  ·  今天开门时茶气 +1" :
            s.Story.Story;
        c.Text(guide, 548, 710, 19, Deep, -1, 255, p.Loaded ? 594 : 403);
        c.Text(p.Loaded ? "WASD 移动   空格 冲刺   X 暂存   点招牌自动走过去" :
          "WASD 移动   E 互动   空格 冲刺   点工牌换主岗", 548, 751, 16, Subtle, -1, 255, p.Loaded ? 594 : 410);
        if (!p.Loaded && (c.Button(s.Street.Live ? "R  加入合奏" : "R  街角合奏",968,700,184,60,s.Street.Live ? Gold : Teal,20)
            || f.Beat || f.Album))
        {
            StreetEnter(f.Album);
            return new Keys{ OnStage=true };
        }
        if (f.Ready && !Owner) room.ClientReady = !room.ClientReady;
        if (c.Button(build ? "去交工" : p.Loaded ? "去交货" : near >= 0 ? "E  " + Plaza.Signs[near] : tip == 0 ? "去采购" : "去店门", 1166, 700, 221, 60, Gold, 22, 13))
        {
            if (!p.Loaded && near >= 0) key.Use = true;
            else { key.Walk = true; key.Station = tip; }
        }
        if (!c.Ate && f.Click)
        {
            var ground = c.Cam.Floor(f.MouseX, f.MouseY);
            if (f.MouseY > 112 && f.MouseY < 667)
            {
                key.Walk = true;
                key.Station = -1;
                key.Tx = ground.X;
                key.Ty = ground.Y;
                float best = 116;
                for (int i = 0; i < Plaza.Count; i++)
                {
                    var pos = c.Cam.Screen(map.X[i], map.Y[i], Plaza.North(i) ? 1.2f : .53f);
                    float d = M.Len(pos.X - f.MouseX, (pos.Y - f.MouseY) * 1.6f);
                    if (d < best) { best = d; key.Station = i; }
                }
            }
        }
        return key;
    }

    Keys PickBox(bool town)
    {
        Keys key = default;
        var p = s.Team[me];
        if (p.Loaded || f.Cancel || f.Right || f.Dump) { supplyMenu = false; return key; }
        int need = s.NeedItem(p);
        var forecast = shop.Recommend(s.Predict());
        c.Box(-2000, -2000, 5440, 4810, Ink, 120);
        c.Panel(207, 150, 1026, 526, 34);
        c.Icon(5, 267, 209, 60);
        c.Text(town ? "果蔬集市" : "后仓货架", 319, 208, 31, Ink, -1);
        c.Text(town ? "每箱 6 份   ·   今日建议另购 " + forecast.Count + " 箱" : "营业中仍会计时   ·   急购每箱 3 份", 577, 210, 19, Deep, -1);
        if (town) Coin(1015, 208, shop.Cash);
        else c.Text(Math.Ceiling(s.Time) + " 秒", 1050, 208, 24, Ink);
        if (c.Circle(9, 1174, 208, 48)) { supplyMenu = false; return key; }
        for (int i = 0; i < 6; i++)
        {
            float x = 245 + i % 3 * 320, y = 267 + i / 3 * 155;
            bool open = town ? shop.CanOrder(i) : i < shop.Inputs, paid = shop.Pending[i] > 0, held = s.Carried(i);
            bool can = open && (town ? !held && (paid || shop.Cash >= shop.PackCost(i) && shop.Total(i) <= 93) : shop.Stock[i] < shop.Tank);
            bool job = town && shop.WorkOrder?.Ingredient == i;
            bool want = town ? job || paid || forecast.Packs[i] > 0 : i == need;
            c.Round(x, y, 306, 142, 21, !open ? 0xEDE5DB : want ? 0xD6EFE0 : 0xFCECCF);
            c.Icon(open ? 20 + i : 10, x + 40, y + 43, 49);
            c.Text((i + 1) + "  " + Menu.Ingredients[i], x + 76, y + 29, 21, Ink, -1);
            if (!open)
            {
                c.Text("随新配方开放", x + 153, y + 97, 18, Subtle);
                continue;
            }
            c.Text("机内 " + shop.Stock[i] + " / " + shop.Tank + "   后仓 " + shop.Reserve[i], x + 76, y + 61, 16, Subtle, -1);
            if (want) c.Text(job ? "委托" : town ? paid ? "待取" : "建议 +" + forecast.Packs[i] : "优先补", x + 287, y + 29, 16, Deep, 1);
            string label = town ? held ? "搬运中" : paid ? "领取已购箱" : shop.Total(i) > 93 ? "满仓" : !can ? "资金不足" : "买一箱   " + shop.PackCost(i) + " 元" :
                !can ? "料机已满" : shop.Reserve[i] > 0 ? "从后仓取箱" : "急购   " + s.Emergency(i) + " 元";
            if (c.Button(label, x + 17, y + 82, 272, 45, want ? Gold : Paper, 18, 5, can) || f.Ping == i && can)
            {
                key.Cargo = i + 1;
                supplyMenu = false;
                return key;
            }
        }
        c.Text(town ? "选 1 - 6 或点击拿箱，走到收货仓按 E 入库。每种货可有一箱待取。" :
            "选 1 - 6 或点击拿箱，亲自送到对应料机。手里的杯子会保留，X 可退箱。", 720, 616, 19, Deep);
        return key;
    }
    void Roster()
    {
        scene.Market(s, me, .016f);
        c.Box(-2000, -2000, 5440, 4810, Ink, 115);
        c.Panel(140, 61, 1160, 686, 33);
        c.Icon(29, 204, 119, 54);
        c.Text("合伙人履历", 251, 118, 32, Ink, -1);
        c.Text(Owner ? "店长保存的全部工牌   ·   亮色表示在线" : "今日同伴   ·   个人记录由本店店长保管", 527, 119, 19, Deep, -1);
        if (c.Button("回广场", 1091, 94, 166, 51, Cream, 19, 17) || f.Cancel) { CloseJournal(); return; }
        var active = s.Team.Where(w => w.Online).Select(w => w.Record).ToArray();
        var all = Owner ? active.Concat(shop.Roster.Values.Except(active).OrderByDescending(w => w.LastDay)).ToArray() : active;
        rosterPage = M.Limit(rosterPage, 0, Math.Max(0, (all.Length - 1) / 4));
        string[] labels = { "工牌", "出勤", "送杯", "搬箱", "通关", "收银", "摇茶", "跑堂", "进货" };
        int[] col = { 277, 418, 520, 622, 724, 851, 954, 1057, 1160 };
        for (int i = 0; i < labels.Length; i++) c.Text(labels[i], col[i], 189, 18, Subtle);
        for (int j = 0; j < 4 && j + rosterPage * 4 < all.Length; j++)
        {
            var card = all[rosterPage * 4 + j];
            float y = 256 + j * 99;
            int k = Array.FindIndex(s.Team, w => w.Online && w.Record == card);
            c.Round(183, y - 41, 1073, 86, 17, k >= 0 ? 0xD7F0E1 : 0xF3E7D1);
            c.Text((k >= 0 ? (k + 1) + "P  " : "") + card.Alias, col[0], y - 13, 20);
            c.Text(Menu.Duties[card.Duty] + (k == me ? " · 我" : ""), col[0], y + 16, 16, Deep);
            int[] counts = { card.Shifts, card.Cups, card.Boxes, card.Cleared };
            for (int i = 0; i < 4; i++)
            {
                c.Text(counts[i].ToString(), col[i + 1], y, 22);
                c.Text(Menu.Level[card.Rank(i)], col[i + 5], y - 13, 18, Deep);
                c.Text(card.XP[i] + " 经验", col[i + 5], y + 16, 15, Subtle);
            }
        }
        c.Text("专精加成   ·   更多耐心、摇茶加速、送餐小费、搬货加速", 196, 677, 18, Subtle, -1);
        if (c.Button("前页", 897, 653, 108, 45, Cream, 18, 0, rosterPage > 0)) rosterPage--;
        c.Text((rosterPage + 1) + " / " + Math.Max(1, (all.Length + 3) / 4), 1081, 676, 18, Ink);
        if (c.Button("后页", 1146, 653, 108, 45, Cream, 18, 0, (rosterPage + 1) * 4 < all.Length)) rosterPage++;
    }
}
