using System;
using static Boba.Canvas;
namespace Boba
{
    public sealed partial class WorldApp
    {
        bool helpSteps = true, compact;

        void Ticket(Order o, int i, int count, ref Keys key)
        {
            var r = Menu.Drinks[o.Recipe];
            float w = count >= 5 ? 179 : 211, x = 720 - (w + 8) * count / 2 + i * (w + 8) + 4;
            float frac = M.Clamp(o.Life / o.Max, 0, 1);
            int accent = frac < .23f ? Coral : shop.Special(o.Recipe) ? Gold : r.Color;
            bool active = o.Assigned >= 0, mine = o.Assigned == me, over = !f.Tab && f.Over(x, 13, w, 118);
            if (active)
                accent = Menu.PlayerColor[o.Assigned];
            c.Panel(x, 13, w, 116, 16, over ? Cream : mine ? 0xDDFAE8 : Paper, active ? accent : Ink, active ? 4 : 2.3f, 3);
            c.Round(x + 9, 22, 38, 25, 8, accent);
            c.Text(active ? mine ? "我" : (o.Assigned + 1) + "P" : "#" + o.Id, x + 28, 34, 15, Ink, 0, 255, 34);
            if (!f.Tab && c.Tap(x, 13, w, 118))
                key.Claim = o.Id;
            c.Text(r.Name, x + 55, 35, 18, Ink, -1, 255, w - 79);
            if (shop.Special(o.Recipe))
                c.Icon(2, x + w - 18, 34, 23);
            Ingredients(r.Mask, x + 28, 66, 32);
            c.Text(shop.Prices[o.Recipe] + "元", x + w - 10, 66, 15, Deep, 1);
            string extra = s.Badge(o);
            int col = o.Has(Label.Ice) ? 0xC1EEFF : o.Has(Label.Express) ? 0xFFE4A1 : o.Has(Label.Finish) ? 0xFFCDCD : 0xF8E5C5;
            if (over)
                extra = mine ? "取消认领" : active ? "可以帮忙" : "点我认领";
            if (extra != "")
            {
                c.Round(x + 10, 86, w - 67, 21, 7, col);
                c.Text(extra, x + (w - 47) * .5f, 96, 15, Ink, 0, 255, w - 72);
            }
            else
                c.Text("普通出餐", x + 13, 96, 14, Subtle, -1);
            c.Text((int)Math.Ceiling(o.Life) + "s", x + w - 12, 96, 15, frac < .24f ? 0xC53A3B : Subtle, 1);
            c.Bar(x + 11, 112, w - 22, 8, frac, frac < .23f ? Coral : frac < .5f ? Gold : Teal);
        }
        public Point StationPoint(int i, bool tag = false)
        {
            int zone = s.Chapter;
            float x = s.Map.X[i], y = s.Map.Y[i];
            if (tag && zone == 0 && (i == 10 || i == 11))
                x = 0;
            var p = c.Cam.Screen(x, y, i < 6 ? 1.71f : i < 10 || i == 16 ? 1.216f : i < 12 ? 1.177f : .957f);
            if (!tag)
                return p;
            p.X = M.Clamp(p.X, 242, 1196);
            p.Y = i < 6 ? 161 : i < 10 || i == 16 ? M.Clamp(c.Cam.Screen(x, y - .958f, .619f).Y, 575, 642) :
                i < 12 ? c.Cam.Screen(x, y - .558f, .395f).Y : i < 16 ? c.Cam.Screen(x, y - .58f, .236f).Y :
                i == 17 ? p.Y - 13 : p.Y + 20;
            return p;
        }
        void Station(int i, float x, float y, string title, float w, int icon, int emphasis, ref Keys key)
        {
            if (!s.Unlocked(i))
            {
                c.Round(x - 37, y - 14, 74, 28, 12, Ink, 169);
                c.Icon(10, x - 17, y, 20);
                c.Text("未开", x + 11, y, 14, Paper);
                return;
            }
            bool hot = f.Over(x - w * .5f, y - 19, w, 38);
            int col = hot ? Gold : emphasis == 2 ? 0xA9F1D1 : emphasis == 1 ? 0xFFDD87 : i == 16 && s.Broken ? 0xFF8277 : i >= 14 ? 0xEAE8FF : Paper;
            c.Panel(x - w * .5f, y - 16, w, 32, 13, col, Ink, 2, 2);
            if (icon > 0)
                c.Icon(icon, x - w * .5f + 17, y, 24);
            c.Text(title, x + (icon > 0 ? 12 : 0), y - 1, 16, Ink, 0, 255, w - (icon > 0 ? 34 : 9));
            if (room.InTransit && (room.LastStop == i || s.Chapter == 0 && i == 10 && room.LastStop == 11))
                Acknowledging(x, y - 23);
            if (c.Tap(x - w * .5f, y - 18, w, 38))
            {
                key.Walk = true;
                key.Station = i;
            }
        }
        void PlayerBubble(int j)
        {
            var p = j == me ? scene.LocalPose ?? s.Team[j] : s.Team[j];
            if (!p.Online)
                return;
            var pos = c.Cam.Screen(p.X, p.Y, 2.205f);
            if (p.Shaking)
                c.Bar(pos.X - 38, pos.Y - 19, 76, 10, p.Cup.Progress, Gold, Ink);
            if (p.MessageTime > 0)
            {
                float w = Math.Min(250, c.Width(p.Message, 16) + 25), xx = M.Clamp(pos.X, 190 + w / 2, 1250 - w / 2);
                float yy = Math.Max(204, pos.Y - 36);
                c.Panel(xx - w / 2, yy - 16, w, 32, 13, Paper, Ink, 2, 2);
                c.Text(p.Message, xx, yy, 16, Ink, 0, 255, w - 17);
            }
            if (s.Count > 1)
            {
                c.Round(pos.X - 16, pos.Y - 11, 32, 21, 9, Ink);
                c.Text(j == me ? "我" : (j + 1) + "P", pos.X, pos.Y - 1, 14, Menu.PlayerColor[j]);
            }
        }
        string GuideAction(Worker p, int k)
        {
            if (p.Shaking && !p.Cup.Sealed) return "R 双拍封杯";
            if (k == -3) return "留手接杯";
            if (k == -2)
                return "等待交杯";
            if (k < 0)
                return "检查配方";
            if (p.Loaded) return "补" + Menu.Ingredients[p.Cargo];
            if (k < 6)
                return "加" + Menu.Ingredients[k];
            if (k == 6)
                return s.Queue > 0 ? "收银接单" : "等候客人";
            if (k == 7 || k == 12)
                return p.Cup.Full ? "放杯交接" : "接手饮品";
            if (k == 8 || k == 13)
                return "出餐";
            if (k == 9)
                return "货架选箱";
            if (k == 10 || k == 11)
                return "摇匀封杯";
            if (k == 14 && s.Match(p.Cup, 14, me) is Order order)
                return s.FinishLabel(order);
            if (k == 15)
                return "送到" + s.WindowName;
            if (k == 17)
                return "投入传送带";
            if (k == 18)
                return s.BeltTime > 0 ? "等待传送" : "取走饮品";
            return s.StationName(k);
        }
        void SideGuide(Worker p, int suggest, ref Keys key)
        {
            const int x = 1239, w = 182, mid = 1330;
            c.Panel(x, 218, w, 130, 19, Paper, Ink, 2, 3);
            c.Round(x + 9, 227, w - 18, 31, 11, s.Award ? 0xBEF0DC : 0xFFE5A3);
            c.Icon(s.Award ? 15 : 2, x + 29, 243, 24);
            c.Text(s.Award ? "挑战完成" : s.Boss ? "关底验收" : "今日印章", mid + 12, 242, 16, s.Award ? Deep : Ink);
            c.Text(s.Boss ? s.Trial : s.Story.Stamp, mid, 283, 16, Ink, 0, 255, w - 22);
            if (s.Boss && !s.BossClear)
                c.Text("第 " + (s.BossStep+1) + " 轮  ·  " + s.BossGauge + " / " + s.BossNeed,mid,319,18,Deep);
            else c.Text((s.CurrentDay == 1 && s.Elapsed > 60 && !s.Award) ? "下次再试" : Math.Min(s.Story.Count, s.EventProgress) + " / " + s.Story.Count, mid, 319, 21, s.Award ? Deep : Subtle);
            float y = 362;
            string status = "", timer = "";
            int timecol = Deep;
            if (s.Broken)
            {
                status = "停电 · 修电箱";
                timer = Math.Max(0, 8 - (int)s.RepairAge) + "s";
                timecol = 0xB83934;
            }
            else if (s.Script == 11)
            {
                status = s.Truck > 0 ? "货台卸货" : "货车到站";
                timer = (int)Math.Ceiling(s.Truck > 0 ? s.Truck : s.NextTruck) + "s";
            }
            else if (s.Script == 8)
            {
                status = s.Music ? "收入双倍" : "乐队开场";
                timer = (int)Math.Ceiling((s.Music ? 28 : 15) - s.Elapsed % 28) + "s";
            }
            else if (s.Script == 16 && !s.Boss)
            {
                status = s.Act == 1 ? "一幕 · 加冰" : s.Act == 2 ? "二幕 · 花印" : "终幕 · 花车";
                timer = (int)Math.Ceiling(s.Act * s.Duration / 3 - s.Elapsed) + "s";
            }
            else if (s.WarnOutage)
            {
                status = "电力预警";
                timer = (int)Math.Ceiling(s.Fault) + "s";
                if (s.Fault <= 5) timecol = 0xB83934;
            }
            else if (s.Trips)
            {
                status = s.Chapter == 1 ? "渡轮离港" : s.Chapter == 2 ? "列车发车" : "花车出发";
                timer = (int)Math.Ceiling(s.Trip) + "s";
            }
            else if (s.Script == 14)
            {
                status = s.Fire > 0 ? "烟花加价" : "下轮烟花";
                timer = s.Fire > 0 ? (int)Math.Ceiling(s.Fire) + "s" : (s.FireCycle - s.Served % s.FireCycle) + "杯";
            }
            else if (s.Script == 3)
            {
                status = s.Spill > 0 ? "冲刺扫珍珠" : "下次撒落";
                timer = (int)Math.Ceiling(s.Spill > 0 ? s.Spill : s.SpillNext) + "s";
            }
            else if (s.Script == 2 && s.TwinTimer > 0)
            {
                status = "双杯约定";
                timer = (int)Math.Ceiling(s.TwinTimer) + "s";
            }
            else if (s.Rush > 0)
            {
                status = "客流高峰";
                timer = (int)Math.Ceiling(s.Rush) + "s";
            }
            if (status != "")
            {
                c.Panel(x, y, w, 48, 15, timecol == Deep ? 0xDBF2EA : 0xFFD3CA, Ink, 2, 2);
                c.Text(status, x + 13, y + 24, 16, timecol, -1, 255, 105);
                c.Text(timer, x + w - 14, y + 24, 18, timecol, 1);
                y += 61;
            }
            if (helpSteps)
            {
                c.Panel(x, y, w, 147, 19, Paper, Ink, 2, 3);
                c.Text("下一步", mid, y + 24, 16, Subtle);
                c.Icon(suggest < 0 ? 4 : suggest < 6 ? 20 + suggest : suggest == 6 ? 19 : suggest == 9 ? 5 : suggest >= 14 ? SpecialIcon(suggest) : 27, x + 35, y + 63, 39);
                c.Text(GuideAction(p, suggest), x + 107, y + 63, 18, Ink, 0, 255, 107);
                if (c.Button(p.Shaking && !p.Cup.Sealed ? "看下方节拍" : "点击前往", x + 15, y + 92, 152, 37, Gold, 17, 0, suggest >= 0 && !p.Shaking))
                {
                    key.Walk = true;
                    key.Station = suggest;
                }
                y += 160;
            }
            if (c.Button(helpSteps ? "收起提示" : "开启提示", x + 14, y, w - 28, 35, Paper, 16))
                helpSteps = !helpSteps;
            if (c.Button(s.Praise ? "F   释放茶气" : s.Cheer > 0 ? "茶气  " + (int)Math.Ceiling(s.Cheer) + "s" : "茶气  " + s.Charge + " / 3", x, 666, w, 45, s.Praise ? Gold : s.Cheer > 0 ? Teal : Cream, 18, 30, s.Praise))
                key.Rally = true;
        }
        int SpecialIcon(int i) => i == 14 ? s.Ice ? 34 : 38 : i == 15 ? s.Chapter == 1 ? 35 : 36 : i == 16 ? s.VisitorCup ? 27 : s.Script == 11 ? 5 : 30 : 37;
        Keys Service()
        {
            if (f.Compact)
                compact = !compact;
            var p = s.Team[me];
            int near = s.Nearest(scene.LocalPose ?? p), suggest = s.Suggest(p);
            Keys key = new Keys { X = f.DX, Y = f.DY, Use = f.Use, Hold = f.Hold, Dash = f.Dash, Toss = f.Toss || f.Right, Dump = f.Dump, Call = f.Ping >= 0, Ping = Math.Max(0, f.Ping), Rally = f.Rally };
            c.Panel(19, 15, 211, 111, 21);
            c.Icon(1, 51, 47, 41);
            c.Text("营业额", 81, 46, 19, Subtle, -1);
            c.Text(s.Gross + " / " + s.Goal, 210, 79, 24, s.Win ? Deep : Ink, 1);
            c.Bar(36, 102, 178, 11, s.Gross / (float)s.Goal, s.Win ? Teal : Gold);
            c.Panel(1210, 15, 211, 111, 21);
            c.Icon(3, 1249, 56, 53);
            int sec = Math.Max(0, (int)Math.Ceiling(s.Time));
            c.Text((sec / 60).ToString("00") + ":" + (sec % 60).ToString("00"), 1341, 55, 33, sec <= 30 ? 0xD74940 : Ink);
            c.Text("第 " + s.StartDay + " 天   ·   " + Menu.Area(s.StartDay), 1315, 98, 17, Subtle, 0, 255, 188);
            if (c.Circle(14, 1393, 171, 50) || f.Cancel || f.Toggle)
                overlay = 2;
            if (c.Circle(Muted ? 12 : 11, 1330, 171, 50))
                ToggleSound();
            if (c.Circle(8, 1267, 171, 50))
                overlay = 1;
            if (s.Tickets.Count == 0)
            {
                c.Panel(485, 23, 470, 87, 23, Paper, Ink, 2, 3);
                c.Icon(19, 533, 66, 56);
                c.Text(s.Queue > 0 ? "有客人啦，去左下角收银！" : "等客人时可以提前备杯", 752, 65, 22, Ink);
            }
            for (int j = 0; j < s.Tickets.Count; j++)
                Ticket(s.Tickets[j], j, s.Tickets.Count, ref key);
            if (!compact)
            for (int j = 0; j < 4; j++)
            {
                var a = s.Team[j];
                if (!a.Online)
                    continue;
                float y = 178 + j * 67;
                bool target = s.CanPass(me, j);
                c.Panel(19, y - 30, 163, 59, 15, target ? Gold : Paper, j == me ? Deep : Ink, 2, 2);
                c.Round(26, y - 22, 35, 42, 11, Menu.PlayerColor[j]);
                c.Text((j + 1) + "P", 43, y, 15);
                c.Text(a.Record.Alias + " · " + Menu.Duties[a.Duty], 71, y - 12, 15, Subtle, -1);
                if (j == me && c.Tap(19, y - 30, 163, 59))
                    CycleDuty();
                if (target && !f.Tab && c.Tap(19,y-30,163,59))
                {
                    key.Toss = true;
                    key.To = j+1;
                }
                string held = target ? "点我抛杯" : a.Loaded ? "箱 · " + Menu.Ingredients[a.Cargo] + " ×" + a.Units : a.Cup.Full ? (a.Cup.Pressed ? "已加工 · " : "") + a.Cup.Label : "空手";
                c.Text(held, 71, y + 10, 15, a.Cup.Sealed ? Deep : Ink, -1, 255, 102);
            }
            if (!compact && s.Rush > 0)
            {
                c.Panel(19, 452, 163, 44, 14, Coral, Ink, 2, 2);
                c.Text("高峰 " + (int)Math.Ceiling(s.Rush) + "s", 100, 474, 17, White);
            }
            if (!compact && s.Combo > 1)
            {
                c.Panel(19, 512, 163, 68, 16, Gold, Ink, 2, 3);
                c.Text(s.Combo + " 连单！", 101, 536, 21);
                c.Bar(35, 559, 130, 8, s.ComboTime / (s.People == 1 ? 24 : 15), Deep, 0xE69C3D);
            }
            if (s.Win && Owner && c.Button("达标打烊", 19, 665, 163, 45, Gold, 19, 15))
                overlay = 3;
            if (!compact)
                SideGuide(p, suggest, ref key);
            else
            {
                c.Panel(20, 145, 168, 54, 15);
                c.Text(p.Loaded ? Menu.Ingredients[p.Cargo] + " × " + p.Units : p.Cup.Full ? (p.Cup.Pressed ? "已加工 · " : "") + p.Cup.Label : "空手", 104, 171, 17, p.Cup.Sealed ? Deep : Ink, 0, 255, 147);
                string status = s.Broken ? "停电，修电箱" : s.Truck > 0 ? "货车到了" : s.Trips ? s.WindowName + "  " + (int)Math.Ceiling(s.Trip) + "s" : s.Music ? "音乐节加价" : s.Story.Stamp;
                c.Round(20, 213, 169, 42, 16, Ink, 214);
                c.Text(status, 104, 233, 16, Paper, 0, 255, 156);
                if (c.Button(s.Praise ? "F   释放茶气" : "茶气  " + s.Charge + " / 3", 1247, 665, 172, 45, Gold, 18, 30, s.Praise))
                    key.Rally = true;
            }
            for (int i = 0; i < Menu.StationCount; i++)
            {
                if ((i == 11 && s.Chapter == 0) || (i >= 12 && !s.Unlocked(i)))
                    continue;
                int index = i == 10 && s.Chapter == 0 && p.X > 0 ? 11 : i;
                Point a = StationPoint(i, true);
                float x = a.X, y = a.Y;
                int emphasis = !p.Shaking && (suggest == index || s.Chapter == 0 && i == 10 && (suggest == 10 || suggest == 11)) ? 2 : near == index ? 1 : 0;
                if (i < 6)
                    Station(i, x, y, Menu.Ingredients[i] + " " + shop.Stock[i], Math.Min(106, (s.Map.X[1] - s.Map.X[0]) * c.Cam.Scale - 4), 20 + i, emphasis, ref key);
                else
                {
                    string label = i == 6 ? "收银  " + s.Queue : i == 7 && s.Tray.Full ? s.Tray.Label : i == 12 && s.Extra.Full ? s.Extra.Label : i == 18 && s.Belt.Full ? (s.BeltTime > 0 ? "传送中" : "取杯！") : s.StationName(i);
                    int icon = i == 6 ? 19 : i == 9 ? 5 : i < 12 && i >= 10 ? 27 : i >= 14 ? SpecialIcon(i) : 0;
                    if (i >= 12 && i <= 15)
                        x = M.Clamp(x, 239, 1183);
                    float w = i == 7 ? 125 : i < 10 ? 101 : i == 16 ? 96 : i == 14 && s.Script == 16 ? 97 : 88;
                    Station(index, x, y, label, w, icon, emphasis, ref key);
                }
            }
            if (suggest >= 0 && !p.Shaking && helpSteps && !compact)
            {
                Point pt = StationPoint(suggest);
                float y = pt.Y - (suggest < 6 ? -21 : 10);
                c.Icon(31, pt.X, y + 4 * M.Sin(t * 5), 28);
            }
            for (int j = 0; j < 4; j++)
                PlayerBubble(j);
            if (s.FloatTime > 0)
            {
                var pos = c.Cam.Screen(s.FloatX, s.FloatY, 2.91f + 1.4f - s.FloatTime);
                c.Panel(pos.X - 96, pos.Y - 19, 192, 38, 16, Gold, Ink, 2, 3);
                c.Text(s.FloatText, pos.X, pos.Y, 17, Ink, 0, 255, 180);
            }
            c.Panel(19, 744, 1402, 50, 19, Paper, Ink, 2, 3);
            c.Round(30, 751, 214, 36, 13, Teal);
            c.Text("E  " + s.ActionLabel(p, near), 136, 767, 17, White);
            c.Text("WASD 移动   空格 冲刺   Q 抛杯   R 踩拍   X 倒杯或退箱   F 茶气   Tab 配方   1-6 喊话   点单认领", 681, 768, 17, Ink);
            if (c.Button(compact ? "H  展开界面" : "H  精简界面", 1216, 752, 189, 31, Cream, 16))
                compact = !compact;
            c.Icon(30, 1126, 767, 28);
            c.Bar(1147, 764, 43, 9, 1 - p.Cool / s.Cooldown, Gold);
            bool beatHud = !f.Tab && TempoPad(p,ref key);
            if (f.Tab)
            {
                c.Box(-2000, -2000, 5440, 4810, Ink, 118);
                c.Panel(196, 72, 1048, 664, 29);
                c.Text("配方速查    ·    松开 Tab 返回", 720, 119, 25);
                for (int i = 0; i < shop.Recipes; i++)
                {
                    float x = 264 + (i / 10) * 494, y = 183 + (i % 10) * 55;
                    c.Text(Menu.Drinks[i].Name, x, y, 19, Ink, -1);
                    Ingredients(Menu.Drinks[i].Mask, x + 148, y, 42);
                    c.Text(shop.Prices[i] + " 元", x + 344, y, 20, Deep);
                }
            }
            else if (!c.Ate && f.Click)
            {
                int k = -1;
                float best = 1;
                for (int i = 0; i < Menu.StationCount; i++)
                if (s.Unlocked(i))
                {
                    var pos = StationPoint(i);
                    float d = M.Sq((f.MouseX - pos.X) / (i < 6 ? 52 : i < 10 ? 74 : 53)) + M.Sq((f.MouseY - pos.Y) / (i < 6 ? 65 : i < 10 ? 52 : 43));
                    if (d < best)
                    {
                        best = d;
                        k = i;
                    }
                }
                var ground = c.Cam.Floor(f.MouseX, f.MouseY);
                if (k >= 0 || (Math.Abs(ground.X) < s.Half + .5f && Math.Abs(ground.Y) < s.Map.Depth + .49f))
                {
                    key.Walk = true;
                    key.Station = k;
                    key.Tx = ground.X;
                    key.Ty = ground.Y;
                }
            }
            if (p.Walking && p.Auto < 0)
            {
                var target = c.Cam.Screen(p.Tx, p.Ty, .1f);
                c.Icon(16, target.X, target.Y, 21);
            }
            if (!beatHud && (opening > 0 || s.NewsTime > 0) && !f.Tab)
            {
                int a = (int)Math.Min(239, Math.Max(opening, s.NewsTime) * 360);
                string tip = s.NewsTime > 0 ? s.News : s.Story.Rule;
                float width = Math.Min(878, c.Width(tip, 19) + 58);
                c.Round(720 - width * .5f, 680, width, 45, 20, Ink, a);
                c.Text(tip, 720, 702, 19, Paper, 0, a, width - 30);
            }
            if (!beatHud && (p.Loaded || s.Boss))
            {
                string hint = p.Loaded ? "搬运 " + Menu.Ingredients[p.Cargo] + " × " + p.Units + "   ·   送到同名料机   X 退箱" :
                    s.BossName + "   " + (s.BossClear ? "三轮通过！" : "第 " + (s.BossStep + 1) + " 轮   " + s.Trial + "   " + s.BossGauge + " / " + s.BossNeed);
                if (s.NewsTime <= 0 && opening <= 0 && !f.Tab)
                {
                    c.Panel(431, 676, 578, 46, 19, p.Loaded ? Cream : Gold, Ink, 2, 3);
                    c.Text(hint, 720, 699, 19, Ink);
                }
            }
            if (!beatHud && !p.Loaded && !f.Tab && opening <= 0 && s.NewsTime <= 0)
                VisitorHint(p, ref key);
            return key;
        }
        void Report()
        {
            c.Box(-2000, -2000, 5440, 4810, Ink, 150);
            c.Panel(274, 30, 892, 745, 34);
            c.Text(Voyage.Places[s.Chapter] + "   /   第 " + s.StartDay + " 天   ·   " + Menu.Area(s.StartDay), 720, 73, 19, Subtle);
            c.Text(s.Win ? "今日达标！" : "再接再厉", 499, 137, 40, s.Win ? Deep : Ink);
            for (int i = 0; i < 3; i++)
                c.Icon(i < s.DayStars ? 2 : 28, 891 + (i - 1) * 79, 139 + (i == 1 ? -6 : 3), i == 1 ? 77 : 60);
            c.Round(319, 192, 802, 105, 21, 0xFFEBBD);
            c.Text("营业额 / 目标", 458, 223, 17, Subtle);
            c.Text(s.Gross + " / " + s.Goal, 458, 265, 28);
            c.Text("小费 + 奖励 - 支出", 728, 223, 17, Subtle);
            c.Text(s.Tips + " + " + s.Bonus + " - " + s.Expenses, 728, 263, 23);
            c.Text("入账后余额  " + shop.Cash, 983, 223, 17, Subtle);
            c.Text((s.Income >= 0 ? "+" : "") + s.Income + " 元", 983, 264, 27, Deep);
            string award = s.StampEarned ? "新印章 +" + s.RouteBonus : shop.Badged(Voyage.Index(s.StartDay)) ? "印章已收集" : s.Award ? "达标可领印章" : "挑战未完成";
            c.Icon(38, 346, 334, 34);
            c.Text(award, 373, 333, 18, Deep, -1);
            c.Text("活动加价 " + s.ExtraGross + " 元已计入营业额", 723, 334, 17, Subtle);
            c.Text("分店分红 " + s.Dividends + " 元  ·  原料 +" + s.StockBonus, 1110, 334, 17, Subtle, 1);
            c.Text("售出 " + s.Served + " 杯      超时 " + s.Missed + " 单      连单 " + s.Longest + "      合作 " + s.Together + " 杯（+" + s.Coop + "）      废弃 " + s.Waste + " 杯", 720, 368, 18, Ink);
            ShowReport();
            for (int i = 0; i < 4; i++)
            {
                float x = 319 + i * 203;
                c.Round(x, 430, 193, 82, 17, 0xDAF0DB);
                c.Text(Menu.Roles[i], x + 96, 452, 17, Deep);
                c.Text(Menu.Level[shop.Rank(i)] + "  +" + (shop.XP[i] - s.XP0[i]), x + 96, 487, 21, Ink);
            }
            string next = s.FirstClear ? Voyage.Milestone(s.StartDay) : "";
            string news = s.Win ? s.FirstClear ? "下一站   " + Menu.Area(shop.Day) : "重温完成，回到第 " + shop.Day + " 天。" : "保留本日收入和精通，补好库存再试一次吧。";
            if (s.FirstClear && shop.Day <= Voyage.Total) news = "明日   ·   " + Growth.News(shop.Day);
            if (!s.BossClear) news = "关底进度 " + s.BossStep + " / 3  ·  未通过" + s.Trial + "，下次再来！";
            string extra = next != "" ? "收到新来信   /   " + next : s.NewRecord ? "店铺新纪录！   " + s.Gross + " 元" : "营业额达到目标的 125% 评两星，165% 评三星";
            if (s.Choice != 0)
            {
                extra = s.VisitorLine;
                if (s.Gift + s.Refund > 0) extra += "  +" + (s.Gift + s.Refund) + " 元";
                if (s.Paid > 0) extra += "  -" + s.Paid + " 元";
            }
            if (s.Choice != 0 && s.MeetingId >= 0 && shop.HasGift(s.MeetingId + 1))
                news = "来客回礼   ·   " + Keepsake.Items[s.MeetingId].Name + (shop.Progress >= 6 ? "   /   去回礼摊试戴" : "   /   去团队衣橱试戴");
            c.Text(news, 720, 551, 21, s.Win ? Deep : Subtle);
            c.Text(extra, 720, 599, 19, next != "" || s.Choice != 0 ? 0xA85722 : Subtle, 0, 255, 799);
            if (c.Button("返回主页", 323, 651, 202, 66, Paper, 22, 17))
            {
                if (Multi)
                    overlay = 5;
                else
                    Home();
            }
            if (c.Button("P  今日合影",543,651,221,66,Teal,21,26) || f.Portrait) InPortrait = true;
            if (c.Button(!Owner ? "等待店长" : next != "" ? "拆开来信" : s.Win ? "准备下一天" : "重新备货", 783, 651, 333, 66, Gold, 24, next != "" ? 40 : 6, Owner) || (f.Enter && Owner))
            {
                s.ReturnToTown();
                tab = -1;
                book = 0;
                confirm = 0;
            }
        }
    }
}
