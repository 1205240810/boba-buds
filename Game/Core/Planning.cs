using System;
using static Boba.Canvas;
namespace Boba
{
    public sealed partial class WorldApp
    {
        void Coin(float x, float y, int value, int size = 22)
        {
            c.Icon(1, x, y, size * 1.35f);
            c.Text(value.ToString(), x + size * .89f, y, size, Ink, -1);
        }
        void Ingredients(int mask, float x, float y, float size)
        {
            for (int i = 0; i < 6; i++)
            if ((mask & (1 << i)) != 0)
            {
                c.Icon(20 + i, x, y, size);
                x += size + 2;
            }
        }
        void CycleDuty()
        {
            int next = (room.MyDuty + 1) % Menu.Duties.Length;
            room.MyDuty = next;
            s.Team[me].Duty = next;
            s.Team[me].Record.Duty = next;
            if (Owner && s.Stage == Stage.Plan) Save();
            Toast("主岗改为" + Menu.Duties[next] + "，仍可操作所有工位");
        }
        void Plan()
        {
            if (preview)
            {
                scene.Turn = M.Clamp(scene.Turn + f.Turn * .004f + f.DX * .019f, -1.25f, 1.25f);
                scene.Zoom = M.Clamp(scene.Zoom + f.Wheel * .09f + f.DY * .014f, .64f, 1.55f);
                c.Round(31, 29, 398, 58, 20, Ink, 211);
                c.Text("拖动旋转   ·   滚轮缩放   ·   WASD 调整", 230, 57, 18, White);
                if (c.Button("重置镜头", 478, 707, 193, 60, Paper, 21, 16))
                {
                    scene.Turn = 0;
                    scene.Zoom = 1;
                }
                if (c.Button("回到备货", 690, 707, 277, 60, Gold, 23, 17) || f.Cancel)
                    preview = false;
                return;
            }
            if (s.Boss && tab == 0) BossCall();
            c.Panel(36, 32, 594, 75, 23);
            if (c.Button("回广场", 51, 46, 150, 45, Cream, 19, 17) || f.Cancel)
            {
                tab = -1;
                confirm = book = 0;
                return;
            }
            c.Text("第 " + shop.Day + " 天   ·   " + Menu.Area(shop.Day), 220, 68, 21, Ink, -1, 255, 380);
            c.Panel(36, 584, 593, 187, 25);
            c.Text(Multi ? "今日小队" : "我的店员", 64, 620, 23, Ink, -1);
            c.Text("点自己切换主岗    " + s.Count + " / 4", 598, 620, 18, Subtle, 1);
            DrawTeam(55, 655, 140);
            if (c.Button("查看全店", 43, 514, 168, 49, Cream, 19, 16))
            {
                preview = true;
                scene.Zoom = 1;
                scene.Turn = 0;
            }
            if (c.Button("看账本", 225, 514, 163, 49, Cream, 19, 29)) Launch(6);
            if (c.Button("团队衣橱", 403, 514, 208, 49, Cream, 19, 42)) Launch(4);
            c.Panel(668, 25, 744, 752, 29);
            c.Icon(4, 721, 74, 48);
            c.Text(Voyage.Places[s.Chapter], 763, 74, 28, Ink, -1);
            c.Round(1024, 49, 158, 50, 23, 0xF9E6BA);
            Coin(1051, 74, shop.Cash, 22);
            c.Round(1192, 49, 191, 50, 23, 0xD3F1DD);
            c.Text("目标  " + s.Predict() + " 元", 1288, 74, 21, Deep);
            if (c.Circle(40, 979, 72, 46, Cream))
                Launch(5);
            if (c.Tap(1024, 49, 158, 50))
                Launch(6);
            string[] tabs = { "今日营业计划", "原料与库存", "定价与人气", "装修与扩建", "全店精通" };
            int[] ic = { 6, 5, 1, 16, 2 };
            c.Icon(ic[tab], 728, 147, 37);
            c.Text(tabs[tab], 761, 146, 24, Ink, -1);
            c.Text(tab == 0 ? s.Boss ? "关底挑战  ·  " + s.BossName : "本章第 " + Voyage.Local(shop.Day) + " / 12 关" :
                tab == 1 ? "到集市采购  ·  送到收货仓" : tab == 4 ? "累积经验提升全员能力" : Owner ? "店长可调整" : "由店长调整",
                1362, 146, 18, Deep, 1);
            if (tab == 0)
                Overview();
            if (tab == 1)
                Stock();
            if (tab == 2)
                Pricing();
            if (tab == 3)
                Decor();
            if (tab == 4)
                Mastery();
            c.Round(699, 647, 680, 2, 1, 0xE9D8BE);
            if (tab != 0)
            {
                if (c.Button("回广场", 703, 680, 205, 55, Cream, 21, 17)) tab = -1;
                if (tab == 4 && c.Button("成长日历", 926, 680, 210, 55, Cream, 20, 29)) OpenCalendar();
                if (c.Button(tab == 4 ? "伙伴履历" : tab == 1 ? "走去集市" : "走去店门", tab == 4 ? 1153 : 936, 680, tab == 4 ? 218 : 435, 55, Gold, 22, 13))
                {
                    if (tab == 4) { rosterPage = 0; journal = 7; }
                    else Navigate(tab == 1 ? Plaza.Vendor : Plaza.Gate);
                }
                return;
            }
            if (Owner)
            {
                if (c.Button("走去集市", 699, 676, 224, 49, Cream, 18, 5)) Navigate(Plaza.Vendor);
                c.Text(s.Street.Gift ? "开门茶气 +1  ·  合奏奖励" : "每 7 秒暂存  ·  打烊结算", 814, 744, 16, s.Street.Gift ? Deep : Subtle);
                if (c.Button("开门营业", 992, 675, 381, 66, Gold, 28, 13) || f.Enter)
                {
                    if (s.CargoInTransit) Toast("还有伙伴在搬货，先送到收货仓再开门");
                    else if (confirm == 0 && room.Host && M.Count(room.Ready) < s.Count)
                    {
                        confirm = 1;
                        Toast("还有店员没准备好，等一等或再点一次开门");
                    }
                    else if (confirm == 0 && (HasShortage() || shop.Waiting >= 0))
                    {
                        confirm = 1;
                        Toast(shop.Waiting >= 0 ? "集市有已付款的箱子，再点一次暂存并开门" : "有原料快用完了，再点一次直接开门");
                    }
                    else
                    {
                        if (shop.Day == 1)
                            shop.Letters |= 1;
                        Save();
                        confirm = 0;
                        s.Start();
                        room.Ready = 1;
                        opening = 1.7f;
                    }
                }
            }
            else
            {
                c.Text("大家都可以搬货", 704, 692, 19, Ink, -1);
                c.Text("共享店铺成长进度", 704, 722, 17, Subtle, -1);
                if (c.Button(room.ClientReady ? "T  已准备" : "T  我准备好了", 985, 675, 390, 67, room.ClientReady ? Teal : Gold, 25, 15) || f.Ready)
                    room.ClientReady = !room.ClientReady;
            }
        }
        bool HasShortage()
        {
            for (int i = 0; i < shop.Inputs; i++)
            if (shop.Stock[i] + shop.Reserve[i] < 2)
                return true;
            return false;
        }
        void Overview()
        {
            var ep = s.Story;
            int zone = s.Chapter;
            c.Round(698, 193, 683, 147, 21, zone == 0 ? 0xD4EFE2 : zone == 1 ? 0xD7F0F7 : zone == 2 ? 0xFDE4BD : 0xEDDEFF);
            c.Icon(new[] { 6, 35, 36, 43 }[zone], 746, 233, 51);
            c.Text(ep.Name, 790, 230, 26, Ink, -1);
            c.Text("营业 " + s.PredictTime + " 秒", 1356, 231, 19, Voyage.Hues[zone], 1);
            c.Text(ep.Story, 722, 274, 18, Subtle, -1, 255, 637);
            c.Text(ep.Rule, 722, 309, 18, Deep, -1, 255, 638);
            c.Round(699, 355, 681, 55, 15, 0xFCE8BB);
            bool awarded = shop.Badged(Voyage.Index(s.CurrentDay));
            c.Icon(38, 730, 383, 33);
            c.Text("挑战  " + ep.Stamp + (ep.Count > 1 ? " × " + ep.Count : ""), 759, 382, 18, Ink, -1);
            c.Text(awarded ? "印章已收集" : "首获 +" + s.TotalStampCost + " 元", 1358, 382, 17, Deep, 1);
            c.Text(shop.Day > 1 ? "招牌 " + Menu.Drinks[shop.Spotlight].Name + "    小费 +" + shop.SpecialPay : "今日推荐", 708, 439, 19, Ink, -1);
            c.Text("共 " + shop.Recipes + " 款  ·  价目板看全部", 1371, 439, 16, Subtle, 1);
            for (int j = 0; j < 2; j++)
            {
                int k = shop.Day > 1 ? (shop.Spotlight + shop.Recipes - j) % shop.Recipes : shop.Recipes - 1 - j;
                var recipe = Menu.Drinks[k];
                float x = 699 + j * 347;
                c.Round(x, 465, 333, 101, 19, 0xF9E7C9);
                c.Icon(27, x + 39, 495, 44);
                c.Text(recipe.Name, x + 74, 494, 20, Ink, -1);
                c.Text(shop.Prices[k] + " 元", x + 310, 494, 19, Deep, 1);
                Ingredients(recipe.Mask, x + 38, 539, 35);
                c.Text("机内可做 " + shop.CanMake(k) + " 杯", x + 311, 539, 17, Subtle, 1);
            }
            string message = shop.Day == 1 ? "先去左下收银。点工位自动操作，按 F1 看完整指南。" :
                shop.Day > Voyage.Total ? "小岛周游  ·  再次挑战老朋友的委托" : shop.Day < shop.Progress ? "正在重温旧日，达标后返回最新营业日。" :
                "第 " + (Voyage.Length * (zone + 1)) + " 天达标后   " + Voyage.Milestone(Voyage.Length * (zone + 1));
            if (s.Boss)
                message = "每轮 " + s.BossNeed + " 杯   ·   " + string.Join("   /   ", Shift.Trials[zone]);
            if (HasShortage())
                message = "有原料少于 2 份，建议先去集市采购。";
            c.Text(message, 706, 606, 19, HasShortage() ? 0xB74034 : Deep, -1, 255, 660);
        }
        void Row(int j, float h = 58)
        {
            c.Round(699, 237 + j * 65, 681, h, 15, j % 2 == 0 ? 0xF7E8CD : 0xFFF1DB);
        }
        void Stock()
        {
            var forecast = shop.Recommend(s.Predict());
            c.Text("原料", 714, 207, 17, Subtle, -1);
            c.Text("机内 / 建议加购", 912, 207, 17, Subtle);
            c.Text("每包 6 份", 1056, 207, 17, Subtle);
            c.Text("后仓 / 集市", 1264, 207, 17, Subtle);
            for (int i = 0; i < 6; i++)
            {
                float y = 266 + i * 65;
                Row(i);
                c.Icon(20 + i, 735, y, 46);
                c.Text(Menu.Ingredients[i], 777, y, 21, Ink, -1);
                if (i >= shop.Inputs)
                {
                    c.Icon(10, 908, y, 28);
                    c.Text("解锁对应配方后到货", 1187, y, 18, Subtle);
                }
                else
                {
                    c.Text(shop.Stock[i] + " 份", 878, y, 18, shop.Stock[i] < 3 ? 0xBD4534 : Deep);
                    c.Text(forecast.Packs[i] > 0 ? "+" + forecast.Packs[i] + "包" : "充足", 955, y, 16, forecast.Packs[i] > 0 ? 0x9A5D26 : Subtle);
                    Coin(1029, y, shop.PackCost(i), 20);
                    c.Text(shop.Pending[i] > 0 ? "集市待取 6 份" : "后仓  " + shop.Reserve[i] + " 份", 1256, y, 18, Deep);
                }
            }
        }
        void Pricing()
        {
            if (c.Button("前页", 701, 188, 83, 35, Cream, 16, 0, book > 0))
                book--;
            c.Text("单杯成本   /   人气       调整售价", 1065, 207, 17, Subtle);
            if (c.Button("后页", 1295, 188, 83, 35, Cream, 16, 0, (book + 1) * 6 < Menu.Drinks.Length))
                book++;
            for (int j = 0; j < 6; j++)
            {
                int k = j + book * 6;
                if (k >= Menu.Drinks.Length) break;
                var r = Menu.Drinks[k];
                float y = 266 + j * 65;
                Row(j);
                c.Text(r.Name, 715, y, 19, Ink, -1);
                Ingredients(r.Mask, 839, y, 30);
                if (k >= shop.Recipes)
                {
                    c.Icon(10, 1048, y, 26);
                    c.Text("第 " + r.Day + " 天解锁", 1250, y, 18, Subtle);
                }
                else
                {
                    c.Text(shop.Cost(k) + " 元", 976, y, 18, Subtle);
                    c.Text(shop.Demand(k) + "%", 1064, y, 18, shop.Demand(k) < 95 ? 0xB44734 : Deep);
                    if (c.Button("-", 1130, y - 21, 53, 42, Paper, 27, 0, Owner && shop.Prices[k] > r.Price - 4))
                    {
                        shop.Price(k, -1);
                        Save();
                    }
                    c.Text(shop.Prices[k] + " 元", 1240, y, 22, Ink);
                    if (c.Button("+", 1299, y - 21, 53, 42, Gold, 24, 0, Owner && shop.Prices[k] < r.Price + 5))
                    {
                        shop.Price(k, 1);
                        Save();
                    }
                }
            }
        }
        void Decor()
        {
            c.Text("装修效果会随店铺保存，前四项可随时收起或摆回。", 711, 206, 18, Subtle, -1);
            for (int j = 0; j < 6; j++)
            {
                float y = 266 + j * 65;
                Row(j);
                c.Icon(j >= 4 ? 6 : 16, 731, y, 36);
                c.Text(Menu.Decor[j], 765, y, 19, Ink, -1);
                c.Text(Menu.Effect[j], 887, y, 17, Subtle, -1, 255, 268);
                bool bought = shop.Bought(j), active = shop.Has(j), unlocked = shop.Progress >= Menu.Unlock[j] && (j != 5 || shop.Has(4));
                string label = bought ? (j >= 4 ? "已扩建" : active ? "收起" : "摆回") : unlocked ? Menu.DecorCost[j] + " 元" : shop.Progress < Menu.Unlock[j] ? "第 " + Menu.Unlock[j] + " 天" : "先建露台";
                if (c.Button(label, 1172, y - 21, 185, 42, bought ? Cream : Gold, 18, unlocked && !bought ? 1 : 0, Owner && unlocked && (!bought ? shop.Cash >= Menu.DecorCost[j] : j < 4)))
                {
                    if (shop.Decorate(j))
                    {
                        Play(Sound.Buy);
                        Save();
                    }
                }
            }
        }
        void Mastery()
        {
            c.Text("在对应工位工作即可提升全店精通，最高 5 级。", 712, 207, 18, Subtle, -1);
            int[] icons = { 19, 27, 4, 5 };
            for (int i = 0; i < 4; i++)
            {
                int rank = shop.Rank(i), xp = shop.XP[i];
                int goal = rank < 5 ? Menu.Tiers[rank + 1] : Menu.Tiers[5];
                float y = 281 + i * 101;
                c.Round(700, y - 44, 679, 91, 19, i % 2 == 0 ? 0xF7E8CD : 0xFFF1DB);
                c.Icon(icons[i], 750, y, 58);
                c.Text(Menu.Roles[i] + "   " + Menu.Level[rank], 800, y - 15, 21, Ink, -1);
                c.Text(Menu.Bonuses[i], 1344, y - 15, 18, Deep, 1);
                c.Bar(800, y + 16, 405, 13, (xp - Menu.Tiers[rank]) / (float)Math.Max(1, goal - Menu.Tiers[rank]), Teal);
                c.Text(rank < 5 ? xp + " / " + goal : "满级", 1343, y + 20, 17, Subtle, 1);
            }
        }
    }
}
