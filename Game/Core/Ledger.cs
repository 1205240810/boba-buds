using System;
using static Boba.Canvas;
namespace Boba;

public sealed partial class WorldApp
{
    void Ledger()
    {
        scene.Room(s, me, .016f, true, false);
        c.Box(-2000, -2000, 5440, 4810, Ink, 128);
        c.Panel(128, 43, 1184, 716, 33);
        c.Icon(29, 202, 104, 58);
        c.Text("经营账本", 250, 102, 33, Ink, -1);
        c.Text("最近 7 个营业日    ·    金额单位为元", 506, 104, 18, Subtle, -1);
        if (c.Button("回店", 1126, 72, 141, 53, Cream, 19, 17) || f.Cancel)
        {
            CloseJournal();
            return;
        }
        c.Round(174, 157, 1090, 97, 19, 0xD4EEE1);
        c.Text("可用资金", 298, 186, 17, Deep);
        c.Text(shop.Cash.ToString(), 298, 222, 26, Ink);
        c.Text("今日已进货", 555, 186, 17, Deep);
        c.Text(shop.Purchases.ToString(), 555, 222, 25, Ink);
        c.Text("今日已投资", 806, 186, 17, Deep);
        c.Text(shop.Investments.ToString(), 806, 222, 25, Ink);
        c.Text("待补原料估价", 1086, 186, 17, Deep);
        c.Text(shop.Recommend(s.Predict()).Cost.ToString(), 1086, 222, 25, Ink);
        int[] xs = { 247, 360, 462, 576, 692, 804, 918, 1035, 1184 };
        string[] names = { "营业日", "售出", "营业额", "小费", "奖励", "进货", "投资", "急补", "净现金流" };
        for (int i = 0; i < names.Length; i++)
            c.Text(names[i], xs[i], 290, 17, Subtle);
        int net = 0;
        for (int j = 0; j < shop.Diary.Count; j++)
        {
            var row = shop.Diary[shop.Diary.Count - 1 - j];
            float y = 341 + j * 48;
            c.Round(173, y - 21, 1092, 42, 13, j % 2 == 0 ? 0xF6E6CB : 0xFBEFDA);
            int[] fields = { row.Day, row.Cups, row.Gross, row.Tips, row.Bonus, row.Stock, row.Work, row.Emergency, row.Net };
            for (int i = 0; i < fields.Length; i++)
            {
                c.Text((i == 0 ? "第 " : i == 8 && fields[i] > 0 ? "+" : "") + fields[i] + (i == 0 ? " 天" : i == 1 ? " 杯" : ""), xs[i], y, 18,
                   i == 0 || i == 2 ? (row.Gross >= row.Target ? Deep : 0xBC493F) : i == 8 ? (row.Net < 0 ? 0xBC493F : Deep) : Ink);
            }
            net += row.Net;
        }
        if (shop.Diary.Count == 0)
        {
            c.Icon(6, 720, 427, 93);
            c.Text("第一笔账会在打烊时记下来。", 720, 514, 24);
            c.Text("买入的库存会保留，没用完的原料明天可以接着用。", 720, 562, 18, Subtle);
        }
        c.Box(174, 667, 1091, 2, 0xE8D5B4);
        c.Text("奖励含印章、星级和分红，净现金流含失败保底补助。", 185, 706, 17, Subtle, -1);
        c.Text("近 " + shop.Diary.Count + " 日合计   " + (net > 0 ? "+" : "") + net, 1253, 706, 22, net >= 0 ? Deep : 0xAC3C39, 1);
    }
}
