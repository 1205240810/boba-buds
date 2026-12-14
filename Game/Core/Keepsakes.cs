using System;
using static Boba.Canvas;

namespace Boba;

// The shop earns a gift as a team. Wearing it is the badge owner's decision.
public sealed record Keepsake(string Name, string Note, int Icon)
{
    public static readonly Keepsake[] Items =
    {
        new("爪印礼帽", "帽檐里的爪印洗不掉啦。戴着它，请大家喝茶！", 22),
        new("芒果发夹", "这回我学聪明了，上船前先看一眼海平线。", 25),
        new("主唱耳麦", "舞台上听不清自己的时候，我就想起那天你们的声音。", 11),
        new("飞信徽帽", "帽子还是那一顶。只是现在敲门，是给人送好消息。", 40),
        new("橘子画帽", "我敢睁开眼看烟花了。先看杯子里，再看天上。", 16),
        new("海风邮帽", "以后轮到你们写信了。全岛的邮筒都等着呢。", 33)
    };
}

public sealed partial class Shop
{
    public bool HasGift(int code)
    {
        if (code == 0) return true;
        if (code < 1 || code > Visitor.Book.Length) return false;
        int memory = code - 1, result = Outcome(memory);
        return result is 1 or 2 or 3 || result == 4 && Medals[Visitor.Book[memory].Day - 1] == 3;
    }
    public int ThankYou
    {
        get
        {
            int i = Visitor.Find(Day - 1);
            return i >= 0 && HasGift(i + 1) ? i : -1;
        }
    }
}

public partial class Shift
{
    internal bool WearGift(int seat, int code)
    {
        if (Stage != Stage.Plan || !Team[seat].Online || !Shop.HasGift(code)) return false;
        var worker = Team[seat];
        if (worker.Record.Hat == code) return true;
        worker.Record.Hat = code;
        worker.Act = .33f;
        worker.Say(code == 0 ? "换回团队帽" : Keepsake.Items[code - 1].Name);
        Save();
        return true;
    }
}

public sealed partial class WorldApp
{
    int present, fromGift;
    void OpenGifts(int source, int focus = -1)
    {
        fromGift = source;
        journal = 11;
        int worn = s.Team[me].Record.Hat;
        present = focus >= 0 && shop.HasGift(focus + 1) ? focus + 1 : worn;
        if (present == 0)
            for (int i = Keepsake.Items.Length; i > 0; i--)
                if (shop.HasGift(i)) { present = i; break; }
    }
    void PersonalRack()
    {
        var meCard = s.Team[me].Record;
        int total = 0;
        for (int i = 0; i < Keepsake.Items.Length; i++) if (shop.HasGift(i + 1)) total++;
        int hat = present > 0 ? Visitor.Book[present - 1].Hat : 0;
        scene.Studio(shop, 11, shop.Outfit, shop.Interior, me, hat);
        c.Panel(38, 41, 592, 72, 22);
        c.Icon(29, 84, 77, 44);
        c.Text((me + 1) + "P   " + meCard.Alias + "   ·   " + Menu.Animals[me], 128, 77, 22, Ink, -1);
        if (c.Button("随团队穿戴", 427, 53, 181, 47, present == 0 ? Gold : Cream, 18, 42))
            present = 0;
        c.Panel(39, 635, 592, 136, 26);
        if (present == 0)
        {
            c.Text("团队制服   ·   " + Clothes[shop.Outfit], 335, 678, 25);
            c.Text("跟随店长保存的团队造型。", 335, 727, 19, Deep);
        }
        else
        {
            var gift = Keepsake.Items[present - 1];
            var person = Visitor.Book[present - 1];
            bool stars = shop.Outcome(present - 1) == 4;
            c.Icon(gift.Icon, 88, 677, 42);
            c.Text(gift.Name, 129, 677, 25, Ink, -1);
            c.Text(stars ? "三星纪念" : person.Name + " 的便笺", 594, 678, 19, Deep, 1);
            c.Text(stars ? "虽然那天没来得及说上话，但我一直记得你们的店。" : gift.Note, 335, 729, 19, Subtle, 0, 255, 541);
        }

        c.Panel(666, 30, 742, 744, 30);
        c.Icon(42, 725, 88, 50);
        c.Text("我的回礼", 771, 88, 33, Ink, -1);
        c.Text("收集  " + total + " / " + Keepsake.Items.Length, 1173, 88, 21, Deep, 1);
        if (c.Button("返回", 1212, 61, 159, 50, Cream, 20, 17) || f.Cancel)
        { if (fromGift != 0) journal = fromGift; else CloseJournal(); return; }
        c.Text("店里收到的礼物人人可用，搭配会存到你自己的工牌上。", 706, 150, 19, Subtle, -1);
        for (int i = 0; i < Keepsake.Items.Length; i++)
        {
            int code = i + 1;
            var person = Visitor.Book[i];
            var gift = Keepsake.Items[i];
            bool ready = shop.HasGift(code), previewing = present == code;
            float y = 184 + i * 69;
            c.Round(699, y, 675, 59, 18, previewing ? 0xC9EEDC : ready ? 0xFFECCB : 0xEBE2D5);
            c.Icon(ready ? gift.Icon : 10, 745, y + 30, 37);
            c.Text(ready ? gift.Name : "第 " + person.Day + " 天", 787, y + 30, 20, ready ? Ink : Subtle, -1);
            string status = ready ? person.Name + (meCard.Hat == code ? "  ·  佩戴中" : " 的回礼") :
                shop.Outcome(i) == 4 ? "重温这天拿三星" : shop.Progress > person.Day ? "重温这天遇见客人" : "尚未相遇";
            c.Text(status, 1143, y + 30, 17, ready ? Deep : Subtle, 1);
            if (c.Button(!ready ? "待解锁" : previewing ? "试戴中" : "试戴", 1171, y + 9, 180, 41, previewing ? Gold : Paper, 18, 0, ready))
                present = code;
        }
        c.Text("完成来客心愿即可收到。若错过心愿，当天拿到三星也能补领。", 1036, 624, 17, Subtle);
        if (c.Button("来客手记", 703, 672, 231, 62, Cream, 20, 40, shop.VisitorsMet > 0))
        { BrowseVisitors(); if (present > 0) memory = present - 1; return; }
        if (c.Button(meCard.Hat == present ? "穿好了，回广场" : "保存到我的工牌", 956, 672, 407, 62, Gold, 22, 15) || f.Enter)
        {
            if (room.ChooseGift(present)) { Play(Sound.Ding); CloseJournal(); }
            else Toast("还没有收到这份回礼");
        }
    }
}
