using System;
using static Boba.Canvas;

namespace Boba;

public sealed partial class WorldApp
{
    void MapJournal()
    {
        scene.Route(shop, selected);
        c.Panel(30, 24, 779, 88, 26);
        c.Icon(33, 83, 69, 54);
        c.Text("海风岛旅行手记", 128, 68, 27, Ink, -1);
        c.Icon(2, 424, 69, 34);
        c.Text(shop.MedalsTotal + " / 144", 452, 68, 19, Subtle, -1);
        c.Icon(38, 578, 68, 36);
        c.Text(shop.BadgeCount + " / 48", 605, 68, 19, Subtle, -1);
        if (c.Circle(17, 758, 66, 48) || f.Cancel)
        {
            CloseJournal();
            return;
        }
        for (int j = 0; j < 3; j++)
        {
            float ax = global::Boba.Scene.PortX[j], ay = global::Boba.Scene.PortY[j], bx = global::Boba.Scene.PortX[j + 1], by = global::Boba.Scene.PortY[j + 1];
            for (int k = 1; k < 15; k++)
            {
                float a = k / 15f, xx = ax + (bx - ax) * a, yy = ay + (by - ay) * a;
                if (j == 1)
                {
                    xx += 100 * M.Sin(a * 3.1416f);
                    if (a < .397f || a > .644f)
                        continue;
                }
                else
                {
                    yy += 26 * M.Sin(a * 3.1416f);
                    if (a < .327f || a > .687f)
                        continue;
                }
                c.Round(xx - 5, yy - 5, 10, 10, 5, shop.Progress >= Voyage.Length * (j + 1) + 1 ? Gold : White, 221);
            }
        }
        for (int i = 0; i < 4; i++)
        {
            float x = global::Boba.Scene.PortX[i], y = global::Boba.Scene.PortY[i];
            bool open = shop.Progress > Voyage.Length * i, now = selected == i;
            c.Panel(x - 112, y + 65, 224, 53, 22, now ? Gold : open ? Paper : 0xE5DBCF, Ink, 2.6f, 4);
            c.Icon(open ? s.Chapter == i ? 16 : 6 : 10, x - 77, y + 92, 32);
            c.Text(Voyage.Places[i], x + 19, y + 91, 22, open ? Ink : Subtle);
            if (c.Tap(x - 143, y - 138, 286, 258))
            {
                selected = i;
                routePage = selected == s.Chapter ? (Voyage.Local(shop.Day) - 1) / 4 : 0;
            }
        }
        c.Panel(31, 704, 781, 69, 19, Paper, Ink, 3, 4);
        c.Text("营业日  " + shop.Day + "   /   最远第 " + shop.Progress + " 天", 58, 738, 18, Deep, -1);
        if (c.Button("分店经营", 408, 716, 172, 42, Cream, 18, 6, shop.BranchCount > 0))
            Launch(2);
        if (c.Button("回到最新", 595, 716, 195, 42, Gold, 18, 13, Owner))
        {
            shop.Select(shop.Progress);
            Save();
            CloseJournal();
        }
        c.Panel(846, 24, 564, 750, 28);
        c.Round(868, 47, 520, 74, 21, Voyage.Hues[selected]);
        c.Text("0" + (selected + 1), 896, 82, 29, White, -1);
        c.Text(Voyage.Places[selected], 973, 82, 27, White, -1);
        c.Text("第 " + (selected * Voyage.Length + 1) + " - " + ((selected + 1) * Voyage.Length) + " 天", 1362, 83, 18, White, 1);
        for (int j = 0; j < Voyage.Length / 4; j++)
        {
            if (c.Button(j == 0 ? "01 - 04" : j == 1 ? "05 - 08" : "09 - 12  关底", 874 + j * 173, 136, 161, 40, routePage == j ? Gold : Cream, 17)) routePage = j;
        }
        for (int k = 0; k < 4; k++)
        {
            int day = selected * Voyage.Length + routePage * 4 + k + 1;
            var ep = Voyage.Get(day);
            float y = 192 + k * 122;
            bool open = day <= shop.Progress, active = day == shop.Day;
            c.Round(871, y, 514, 112, 19, active ? 0xCFECD9 : open ? 0xFBEAC8 : 0xEDE2D0);
            c.Text(day.ToString("00") + "   " + ep.Name, 892, y + 28, 21, open ? Ink : Subtle, -1, 255, 219);
            for (int i = 0; i < 3; i++)
                c.Icon(i < shop.Medals[day - 1] ? 2 : 28, 1131 + i * 25, y + 27, 24);
            if (shop.Badged(day - 1))
                c.Icon(38, 1212, y + 27, 27);
            c.Text((ep.Boss ? "关底   " : "挑战   ") + ep.Stamp + (ep.Count > 1 ? " × " + ep.Count : ""), 893, y + 60, 16, Subtle, -1);
            int gross = shop.Records[day - 1];
            string hint = gross > 0 ? "最高营业额 " + gross + " 元" : open ? "单人目标 " + ep.Quota + " 元" : "第 " + (day - 1) + " 天达标后解锁";
            c.Text(hint, 893, y + 89, 16, open ? Deep : Subtle, -1);
            if (c.Button(active ? "营业中" : open ? day < shop.Progress ? "重温" : "前往" : "未开", 1233, y + 29, 132, 51, active ? Teal : Gold, 19, open ? 0 : 10, open && Owner))
            {
                shop.Select(day);
                tab = -1;
                Save();
                CloseJournal();
                return;
            }
        }
        if (c.Button("成长日历", 878, 692, 237, 52, Gold, 19, 29)) OpenCalendar();
        if (c.Button("来客手记  " + shop.VisitorsMet + " / " + Visitor.Book.Length, 1132, 692, 246, 52, Cream, 19, 40, shop.VisitorsMet > 0))
            BrowseVisitors();
    }
}
