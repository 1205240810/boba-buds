using System;
using static Boba.Canvas;

namespace Boba;
public sealed partial class WorldApp
{
    bool wasTalking;
    int memory;
    float storyAt;
    void StoryCaption(Visitor g, bool conversation)
    {
        int id = Visitor.Find(g.Day);
        c.Round(43, 43, 578, 60, 24, Ink, 222);
        c.Icon(40, 79, 73, 36);
        c.Text("第 " + g.Day + " 天   /   " + Voyage.Places[Voyage.Zone(g.Day)] + (conversation ? "   ·   已停表" : "   ·   来客手记"), 114, 73, 21, Paper, -1);
        c.Panel(43, 605, 578, 147, 26, Paper, Ink, 3, 5);
        c.Text(g.Name, 83, 648, 30, Ink, -1);
        c.Text(g.Role, 176, 650, 20, Deep, -1);
        c.Text("喜欢  " + Menu.Drinks[g.Recipe].Name, 84, 707, 21, Ink, -1);
        Ingredients(Menu.Drinks[g.Recipe].Mask, 400, 704, 43);
    }
    Keys Conversation()
    {
        if (f.Cancel || f.Toggle) overlay = 2;
        var g = s.Caller;
        scene.StoryStage(shop, s.Chapter, s.MeetingId);
        StoryCaption(g, true);
        float slide = Math.Max(0, 1 - (t - storyAt) * 3.9f);
        float x = 661 + 116 * slide * slide;
        c.Panel(x, 35, 747, 737, 32);
        c.Icon(38, x + 62, 94, 47);
        c.Text(g.Title, x + 108, 94, 32, Ink, -1);
        Coin(x + 619, 95, Math.Max(0, shop.Cash - s.Expenses), 21);
        c.Text(g.Entrance, x + 43, 155, 20, Subtle, -1, 255, 664);
        c.Round(x + 38, 193, 671, 63, 17, 0xD9EFE1);
        c.Text(Visitor.Greeting(shop, s.MeetingId), x + 58, 224, 20, Deep, -1, 255, 626);
        string[] labels = { "请喝一杯" + Menu.Drinks[g.Recipe].Name, g.TeamAction + " " + g.Need + " 杯", g.Expense + "   " + g.Price + " 元" };
        string[] rewards = { "摇匀后送给" + g.Name + "，小费 +" + s.Appreciation + " 元", "完成后全队获得 16 秒茶气",
            s.CanPay ? "立即办好，订单耐心恢复 12 秒，下位客人晚到 6 秒" : "余额不足，可以换个办法" };
        int myVote = s.Votes[me];
        bool can = t - storyAt > .27f;
        var keys = new Keys();
        for (int i = 0; i < 3; i++)
        {
            float yy = 281 + i * 100;
            bool ok = i != 2 || s.CanPay, marked = myVote == i + 1;
            c.Panel(x + 38, yy, 671, 87, 19, marked ? 0xFFE5A1 : ok ? 0xFFF0D6 : 0xE5DCCD, marked ? Ink : 0xECD9B9, 2, marked ? 4 : 1);
            c.Icon(i == 0 ? 27 : i == 1 ? 26 : 1, x + 80, yy + 44, 42);
            c.Text((i + 1) + "   " + labels[i], x + 120, yy + 29, 20, ok ? Ink : Subtle, -1, 255, 476);
            c.Text(rewards[i], x + 120, yy + 60, 16, ok ? Deep : Subtle, -1, 255, 464);
            for (int k = 0; k < 4; k++)
            {
                if (!s.Team[k].Online || s.Votes[k] != i + 1) continue;
                float xx = x + 619 + k % 2 * 38, y = yy + 26 + k / 2 * 35;
                c.Round(xx - 17, y - 14, 34, 28, 11, Menu.PlayerColor[k]);
                c.Text((k + 1) + "P", xx, y, 15, Ink);
            }
            if (can && ok && (c.Tap(x + 38, yy, 671, 87) || f.Ping == i))
                keys.Response = i + 1;
        }
        string hint = s.ReturnMoney > 0 ? "这回帮到阿炭，他还会还你 " + s.ReturnMoney + " 元。" : Multi ?
            "各自选一个办法，店长确认后继续计时。" : "点选办法或按 1 - 4，确认后继续计时。";
        c.Text(hint, x + 45, 613, 19, Deep, -1, 255, 650);
        if (c.Button(Owner ? "4   婉拒，先忙店里" : "4   建议婉拒", x + 39, 666, 253, 60, myVote == 4 ? Gold : Cream, 20, 0, can) || can && f.Ping == 3)
            keys.Response = 4;
        int no = 0;
        for (int i = 0; i < 4; i++) if (s.Team[i].Online && s.Votes[i] == 4) no++;
        if (no > 0) c.Text(no + " 人建议婉拒", x + 682, 614, 16, Subtle, 1);
        bool confirmable = Owner && myVote is >= 1 and <= 4 && can;
        if (c.Button(Owner ? myVote == 0 ? "先选个办法" : myVote == 4 ? "确认婉拒" : "就这样办" : myVote == 0 ? "等待店长决定" : "已表态，等店长", x + 316, 666, 392, 60, Gold, 22, 15, confirmable) || confirmable && f.Enter)
            keys.Response = 4 + myVote;
        return keys;
    }
    void VisitorHint(Worker p, ref Keys keys)
    {
        if (!s.VisitTask) return;
        var g = s.Caller;
        if (s.VisitorCup)
        {
            var recipe = Menu.Drinks[g.Recipe];
            int next = p.Loaded ? p.Cargo : s.GuestAction(p);
            c.Panel(309, 674, 824, 55, 17, 0xFFEDBD, Ink, 2, 3);
            c.Icon(27, 341, 701, 36);
            c.Text(g.Name + "  ·  " + recipe.Name, 372, 701, 19, Ink, -1);
            Ingredients(recipe.Mask, 570, 701, 37);
            string label = p.Loaded ? "先送箱" : next == 16 ? "交给" + g.Name : next < 0 ? "先放手里的杯" : next == 9 ? "去货架补料" : next >= 10 ? "去摇匀" : "加入" + Menu.Ingredients[next];
            c.Text("特饮送到下方客人处", 743, 701, 16, Deep, -1);
            if (c.Button(label, 929, 683, 186, 37, Gold, 17, 13, next >= 0))
            { keys.Walk = true; keys.Station = next; }
        }
        else
        {
            c.Round(388, 678, 664, 48, 19, Ink, 235);
            c.Text(g.Name + "   " + g.TeamAction + "   " + s.Favors + " / " + g.Need, 720, 702, 19, Gold, 0, 255, 643);
        }
    }
    void GuestBook()
    {
        var g = Visitor.Book[memory];
        int outcome = shop.Outcome(memory);
        scene.StoryStage(shop, Voyage.Zone(g.Day), memory, outcome is >= 1 and <= 3);
        StoryCaption(g, false);
        c.Panel(664, 35, 744, 739, 32);
        c.Icon(40, 727, 94, 53);
        c.Text("来客手记", 780, 94, 32, Ink, -1);
        c.Text("已遇见 " + shop.VisitorsMet + " / " + Visitor.Book.Length, 1237, 94, 21, Deep, 1);
        if (c.Button("返回", 1261, 69, 113, 48, Cream, 19, 17) || f.Cancel) { Launch(1); return; }
        for (int i = 0; i < Visitor.Book.Length; i++)
        {
            var other = Visitor.Book[i];
            float x = 700 + i % 3 * 224, y = 154 + i / 3 * 100;
            bool seen = shop.Outcome(i) > 0;
            bool open = seen || other.Day <= shop.Progress && shop.Day != other.Day;
            c.Panel(x, y, 209, 85, 16, i == memory ? 0xD0EFDF : open ? 0xFFF1D8 : 0xE6DBCD, i == memory ? Deep : 0xE6D2AF, 2, 2);
            c.Text("第 " + other.Day + " 天", x + 104, y + 24, 16, Subtle);
            c.Text(seen ? other.Name + " · " + other.Role : open ? "错过的来信" : "尚未相遇", x + 104, y + 55, 18, open ? Ink : Subtle, 0, 255, 188);
            if (open && c.Tap(x, y, 209, 85)) memory = i;
        }
        c.Text(g.Title, 715, 395, 29, Ink, -1);
        c.Text(g.Entrance, 715, 454, 20, Subtle, -1, 255, 635);
        c.Text(Visitor.Greeting(shop,memory), 715, 507, 20, Deep, -1, 255, 635);
        c.Round(700, 568, 661, 131, 23, 0xF9E7BF);
        c.Text(outcome == 1 ? "我们请客喝了" + Menu.Drinks[g.Recipe].Name : outcome == 2 ? "我们一起帮了忙" :
            outcome == 3 ? "我们选择了" + g.Expense : outcome == 4 ? "那天我们在忙" : "还没有留下回忆", 731, 610, 22, Ink, -1);
        c.Text(Visitor.Reply(memory,outcome), 731, 659, 18, Deep, -1, 255, 595);
        c.Text("重温关卡会保留这段故事。", 712, 732, 17, Subtle, -1);
        if (c.Button("我的回礼", 1133, 709, 222, 45, Cream, 19, 42)) OpenGifts(9, outcome == 0 ? -1 : memory);
    }
    void BrowseVisitors()
    {
        int recent = Array.FindLastIndex(Visitor.Book, v => shop.Outcome(Visitor.Find(v.Day)) != 0);
        memory = Math.Max(0, recent);
        Launch(9);
    }
    void BossCall()
    {
        int zone = s.Chapter;
        c.Panel(51, 439, 558, 55, 17, Paper, Ink, 2, 3);
        c.Icon(2, 87, 466, 36);
        c.Text(s.BossName + "    ·    信物  " + Voyage.Prizes[zone], 349, 466, 22, Ink);
    }
}
