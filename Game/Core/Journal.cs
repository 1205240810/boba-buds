using System;
using static Boba.Canvas;

namespace Boba;

public sealed partial class WorldApp
{
    int fittingAnimal, district;
    static readonly string[] Clothes = { "招牌小花帽", "海岛花环", "远航水手帽", "金色小王冠" };
    static readonly int[] Required = { 0, 2, 9, 21 };
    static readonly string[] Designs = { "本店原色", "薄荷花园", "蜜桃茶会", "星夜海风" };
    static readonly int[] DesignPrices = { 0, 8, 28, 64 };
    void Launch(int n)
    {
        journal = n;
        selected = s.Chapter;
        routePage = (Voyage.Local(shop.Day) - 1) / 4;
        letter = shop.ReadLetter;
        wear = shop.Outfit;
        style = shop.Interior;
        if (n == 2)
            selected = Math.Max(0, shop.BranchCount - 1);
        cut = t;
        preview = false;
    }
    void CloseJournal()
    {
        journal = 0;
        tab = -1;
        confirm = 0;
    }
    void Journal()
    {
        if (journal == 11) { PersonalRack(); return; }
        if (journal == 10) { Calendar(); return; }
        if (journal == 9) { GuestBook(); return; }
        if (journal == 8) { District(); return; }
        if (journal == 7) { Roster(); return; }
        if (journal == 6)
        {
            Ledger();
            return;
        }
        if (journal == 5)
        {
            Postcard();
            return;
        }
        if (journal == 1)
        {
            MapJournal();
            return;
        }
        scene.Studio(shop, journal, journal == 4 ? wear : selected, style, fittingAnimal);
        c.Panel(38, 31, 595, 78, 25);
        if (c.Button("回店", 52, 45, 136, 47, Cream, 19, 17) || f.Cancel)
        {
            CloseJournal();
            return;
        }
        if (c.Button("分店", 198, 45, 132, 47, journal == 2 ? Gold : Paper, 19, 6, shop.BranchCount > 0))
            Launch(2);
        if (c.Button("工坊", 340, 45, 132, 47, journal == 3 ? Gold : Paper, 19, 39, shop.Progress >= Plaza.Unlock[5]))
            Launch(3);
        if (c.Button("衣橱", 482, 45, 135, 47, journal == 4 ? Gold : Paper, 19, 42))
            Launch(4);
        c.Panel(666, 30, 742, 744, 30);
        c.Icon(journal == 2 ? 6 : journal == 3 ? 39 : 42, 726, 86, 51);
        c.Text(journal == 2 ? "分店经营" : journal == 3 ? "小岛工坊" : "团队衣橱", 773, 86, 32, Ink, -1);
        c.Round(1148, 59, 222, 54, 22, 0xFFEAB9);
        Coin(1184, 86, shop.Cash, 23);
        if (journal == 2)
            Branches();
        else if (journal == 3)
            Workshop();
        else
            Fitting();
        c.Round(37, 681, 599, 85, 24, Ink, 221);
        c.Text(journal == 2 ? "已托管 " + shop.BranchCount + " 家旧店" : journal == 3 ? "累计送出 " + shop.TotalServed + " 杯，最高连单 " + shop.BestCombo : Clothes[wear] + "   ·   " + Designs[style], 336, 707, 22, Gold);
        c.Text(journal == 2 ? "店长可随时切换分红或供货，营业达标后到账。" : journal == 3 ? "设备随店搬迁，升级对所有店员都生效。" : "团队换装会保留每位店员单独佩戴的回礼。", 336, 739, 17, Paper);
    }
    void Branches()
    {
        c.Text("旧店交给常驻店员后，每个达标日可获得分红或原料。", 705, 155, 19, Subtle, -1);
        for (int i = 0; i < 3; i++)
        {
            bool open = i < shop.BranchCount, active = selected == i;
            float y = 188 + i * 169;
            c.Round(699, y, 675, 155, 20, active ? 0xCFEEE0 : open ? 0xF8EBD2 : 0xEDE3D3);
            c.Icon(open ? 6 : 10, 739, y + 42, 42);
            c.Text(Voyage.Places[i], 775, y + 40, 24, open ? Ink : Subtle, -1);
            if (!open)
            {
                c.Text("通过第 " + ((i + 1) * Voyage.Length) + " 天后托管", 1344, y + 42, 19, Subtle, 1);
                c.Text("可领分红，或" + Voyage.Specialties[i], 721, y + 102, 19, Subtle, -1);
            }
            else
            {
                int level = shop.Stores[i];
                for (int q = 0; q < 3; q++)
                    c.Icon(q < level ? 2 : 28, 948 + q * 29, y + 42, 26);
                string label = level == 3 ? "已满级" : shop.Progress < shop.TrainOn(i) ? "第 " + shop.TrainOn(i) + " 天培训" : "培训  " + shop.StoreCost(i) + " 元";
                if (c.Button(label, 1132, y + 18, 217, 43, Gold, 18, 0, Owner && level < 3 && shop.Progress >= shop.TrainOn(i) && shop.Cash >= shop.StoreCost(i)) && shop.Manage(i, true))
                {
                    selected = i;
                    Save();
                    Play(Sound.Buy);
                }
                bool give = shop.Modes[i] == 1;
                string supply = Menu.Ingredients[i * 2] + "、" + Menu.Ingredients[i * 2 + 1] + " 各 " + shop.Supply(i) + " 份";
                if (c.Button("分红  " + shop.Share(i) + " 元", 718, y + 85, 242, 48, give ? Paper : Teal, 18, 1, Owner, (!give && Owner) ? White : Ink))
                {
                    if (give && shop.Manage(i, false))
                        Save();
                    selected = i;
                }
                if (c.Button("供货  " + supply, 975, y + 85, 375, 48, give ? Teal : Paper, 18, 5, Owner, give && Owner ? White : Ink))
                {
                    if (!give && shop.Manage(i, false))
                        Save();
                    selected = i;
                }
            }
            if (c.Tap(699, y, 675, 155))
                selected = i;
        }
        int cash = 0, stock = 0;
        for (int j = 0; j < shop.BranchCount; j++)
        if (shop.Modes[j] == 0)
            cash += shop.Share(j);
        else
            stock += shop.Supply(j) * 2;
        c.Text("今日预计    分红 " + cash + " 元      原料 " + stock + " 份", 1035, 724, 21, Deep);
    }
    void Workshop()
    {
        c.Text("每项设备有三级，可以用营业收入升级。", 705, 152, 19, Subtle, -1);
        for (int j = 0; j < 4; j++)
        {
            float y = 188 + j * 128;
            int level = shop.Tools[j];
            bool open = level == 3 || shop.Progress >= shop.NextResearch(j);
            c.Round(699, y, 676, 114, 19, j % 2 == 0 ? 0xF9E7C8 : 0xF6F0DE);
            c.Icon(new[] { 27, 30, 5, 3 }[j], 749, y + 56, 51);
            c.Text(Shop.ToolName[j], 798, y + 36, 23, Ink, -1);
            for (int i = 0; i < 3; i++)
                c.Round(967 + 40 * i, y + 29, 34, 14, 6, i < level ? Teal : 0xD8C29F);
            c.Text(Shop.ToolNote[j], 798, y + 78, 17, Subtle, -1);
            string label = !open ? "第 " + shop.NextResearch(j) + " 天解锁" : level >= 3 ? "已满级" : "升级 " + shop.ToolCost(j) + " 元";
            if (c.Button(label, 1142, y + 29, 208, 54, Gold, 19, 0, Owner && open && level < 3 && shop.Cash >= shop.ToolCost(j)) && shop.Research(j))
            {
                Save();
                Play(Sound.Buy);
            }
        }
        c.Text("送出三杯可蓄满茶气。按 F 全队加速，订单倒计时暂停。", 1036, 726, 18, Deep);
    }
    void Fitting()
    {
        for (int i = 0; i < 4; i++)
        if (c.Button(Menu.Animals[i], 84 + 128 * i, 613, 114, 41, i == fittingAnimal ? Gold : Paper, 18))
            fittingAnimal = i;
        c.Text("完成挑战并达标获印章。", 706, 153, 18, Subtle, -1);
        if (c.Button("我的回礼", 947, 130, 194, 45, Cream, 18, 42)) OpenGifts(4);
        c.Icon(38, 1223, 154, 35);
        c.Text(shop.BadgeCount + " / 48", 1294, 153, 21, Deep);
        for (int j = 0; j < 4; j++)
        {
            float y = 193 + j * 76;
            bool ready = shop.BadgeCount >= Required[j];
            c.Round(699, y, 676, 65, 17, wear == j ? 0xCAEFDB : 0xF8EACE);
            c.Icon(j == 0 ? 27 : j == 1 ? 38 : j == 2 ? 35 : 2, 741, y + 32, 39);
            c.Text(Clothes[j], 784, y + 33, 21, Ink, -1);
            c.Text(j == shop.Outfit ? "穿戴中" : ready ? "已解锁" : Required[j] + " 枚印章", 1124, y + 33, 17, ready ? Deep : Subtle, 1);
            if (c.Button(wear == j ? "预览中" : "试穿", 1167, y + 11, 185, 41, wear == j ? Gold : Paper, 18))
                wear = j;
        }
        c.Text("店铺主题", 707, 521, 21, Ink, -1);
        c.Text("收集关卡星星解锁   " + shop.MedalsTotal + " / 144", 1360, 521, 17, Subtle, 1);
        for (int j = 0; j < 4; j++)
        {
            float x = 700 + j * 171;
            bool ok = shop.MedalsTotal >= DesignPrices[j];
            if (c.Button(Designs[j], x, 552, 159, 45, style == j ? Gold : Paper, 17))
                style = j;
            c.Text(ok ? "已解锁" : DesignPrices[j] + " 颗星", x + 79, 624, 16, ok ? Deep : Subtle);
        }
        bool can = shop.MedalsTotal >= DesignPrices[style] && shop.BadgeCount >= Required[wear];
        if (c.Button(!Owner ? "由店长保存" : can ? "保存装扮" : "还有装扮未解锁", 762, 667, 548, 63, Teal, 24, 15, Owner && can))
        {
            shop.Outfit = wear;
            shop.Interior = style;
            Save();
            Play(Sound.Ding);
            Toast("已换装，回店就能看到新布置");
            CloseJournal();
        }
    }
    void Postcard()
    {
        scene.Letter(shop, letter, t - cut);
        int color = Voyage.Hues[Math.Min(3, letter)];
        c.Panel(46, 94, 630, 618, 37, Paper, Ink, 4, 7);
        c.Round(72, 122, 576, 50, 20, color);
        c.Icon(40, 107, 148, 36);
        c.Text(letter == 0 ? "序章  /  花信街角" : letter == 4 ? "终章  /  全岛茶会" : "第 " + (letter + 1) + " 章  /  " + Voyage.Places[letter], 141, 146, 21, White, -1);
        c.Text("海风邮局", 618, 146, 17, White, 1);
        c.Text(Voyage.Acts[letter], 97, 227, 40, Ink, -1);
        for (int i = 0; i < 3; i++)
        {
            float y = 296 + i * 57;
            c.Text(Voyage.Letters[letter][i], 97, y, 20, Ink, -1, 255, 527);
            c.Box(95, y + 25, 527, 2, 0xEAD7BA);
        }
        if (letter is > 0 and < 4)
        {
            int j = letter - 1;
            c.Text(Voyage.ShortNames[j] + "交给老店员，选一份支援", 97, 471, 19, Deep, -1);
            bool supply = shop.Modes[j] != 0;
            if (c.Button("分红  " + shop.Share(j) + " 元", 96, 505, 232, 51, !supply ? Gold : Paper, 19, 1, Owner) && supply)
            {
                shop.Manage(j, false);
                Save();
            }
            if (c.Button("供货  " + Menu.Ingredients[j * 2] + "和" + Menu.Ingredients[j * 2 + 1], 342, 505, 281, 51, supply ? Gold : Paper, 19, 5, Owner) && !supply)
            {
                shop.Manage(j, false);
                Save();
            }
        }
        else
        {
            c.Round(94, 466, 533, 94, 19, 0xF6E6CC);
            c.Icon(letter == 0 ? 27 : 2, 143, 512, 55);
            c.Text(letter == 0 ? "店长手记" : "岛屿纪念册", 192, 492, 21, Deep, -1);
            c.Text(letter == 0 ? "点工位自动走过去，按 F1 随时翻看指南。" : "送出 " + shop.TotalServed + " 杯   ·   " + shop.MedalsTotal + " 颗星   ·   " + shop.BadgeCount + " 枚印章", 192, 529, 17, Ink, -1, 255, 402);
        }
        string go = letter switch
        {
            0 => "接过钥匙",
            1 => "搬去柠檬港",
            2 => "开张车站分店",
            3 => "点亮灯市",
            _ => "继续周游"
        };
        if (c.Button(go, 95, 601, 531, 65, Gold, 25, 13) || f.Enter || f.Cancel)
        {
            if (Owner)
            {
                shop.Letters |= 1 << letter;
                Save();
            }
            CloseJournal();
            Play(Sound.Finish);
        }
    }
}
