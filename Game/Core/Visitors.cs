using System;
using System.IO;
using System.Linq;

namespace Boba;

// Authored moments only. A day outside this table never rolls a random interruption.
// The first six fields also determine how the visitor is staged in the 3D shop.
public sealed record Visitor(int Day, int At, int Animal, int Hat, int Recipe, string Name, string Role, string Title,
    string Entrance, string Speech, string TeamAction, int Need, string Expense, int Price, string TeaReply, string TeamReply, string PaidReply)
{
    public static readonly Visitor[] Book =
    {
        new(5,18,3,9,2,"阿炭","乌帽帮","招牌上的爪印",
            "戴黑帽的小猫一拍柜台，门口的珍珠又滚了一地。",
            "「这条街归我罩！保护费二十四块。咦，谁在煮草莓？」",
            "请老顾客作证，正常出餐",3,"付这次保护费",24,
            "阿炭抱着草莓牛乳，悄悄替你把歪掉的招牌扶正了。",
            "三位街坊一齐喊出他的小名。阿炭红着脸溜了。",
            "阿炭收了钱，塞给你一张写着自己名字的欠条。"),
        new(14,29,5,10,6,"盐盐","晕船的试饮师","一张皱海报",
            "盐盐一下船就抱紧柱子。她的海报上只有一杯黄色的茶。",
            "「能让我缓一会儿吗？我还要赶回船上，给大家选招牌。」",
            "帮她赶船，半程前送达",2,"替她寄回海报",12,
            "盐盐在海报上画了一颗芒果，给这杯茶打了满分。",
            "盐盐数过你们的出杯速度，把海报贴到了每一艘船上。",
            "邮船接走海报，盐盐终于舍得放开那根柱子。"),
        new(22,23,1,11,5,"小啾","临时主唱","少了一拍",
            "船笛声盖过了第一句歌词。小啾把麦克风藏进围巾里。",
            "「台下都是我的同学！要是有人愿意陪我唱第一句就好了。」",
            "按 F 发动茶气，期间出餐",2,"租一台伴唱机",18,
            "小啾嚼着珍珠打起拍子，唱了一整首外婆的旧歌。",
            "应援声比船笛还响。小啾喊着你们的名字谢了幕。",
            "伴唱机跑了调，反倒逗得小啾笑出了声。"),
        new(28,26,3,14,2,"阿炭","车站送信员","黑帽子又来了",
            "检票口站着一个熟悉的身影。黑帽子上多了一枚邮差徽章。",
            "「乌帽帮早散啦。我第一天送信，偏偏弄丢了车票。」",
            "借传送带帮忙，传送后出餐",2,"替他补车票",16,
            "阿炭把自己的邮差徽章别在草莓杯上，留下了一封旧信。",
            "传送带捎回了旧信和车票。阿炭高兴得原地转了三圈。",
            "阿炭赶上末班车，隔着车窗递来一封外婆的旧信。"),
        new(40,21,2,12,11,"果果","小画家","不敢抬头的画家",
            "屋檐下的孩子一直低着头。画纸上只有一片黑漆漆的天。",
            "「我想画一盏星星灯，可是烟花一响，我就闭上眼。」",
            "让烟花映在杯上，烟花中出餐",2,"买一盏手提灯",18,
            "果果把杯底的两种颜色涂在天上，画出粉红色的小星星。",
            "果果看着杯壁上的倒影，终于画出了第一朵烟花。",
            "果果提着灯在纸上绕了一圈。星星有了暖黄色的边。"),
        new(47,31,4,13,0,"阿梨","最后一班邮差","信封背面",
            "阿梨放下旧邮包。外婆的信封背面，最后一行被茶水洇开了。",
            "「原味奶茶的香气，你还记得吗？那天她也替我留了一杯。」",
            "请大家一起落款，交接后出餐",2,"寄出四张明信片",28,
            "阿梨写下了那一行字。再晚回家，也有人替你留一杯。",
            "一双双爪印落在了信封背面。阿梨把它挂在花车正中。",
            "四座岛的邮筒同时亮起。一封旧信终于送到了所有人手里。")
    };
    public static int Find(int day) => Array.FindIndex(Book, v => v.Day == day);
    public static string Reply(int index, int how)
    {
        var g = Book[index];
        return how switch { 1 => g.TeaReply, 2 => g.TeamReply, 3 => g.PaidReply, 4 => g.Name + "告辞了。店里的生意照常。", _ => "还没有见过这位客人。" };
    }
    public static string Greeting(Shop shop, int index)
    {
        if (index == 3) return shop.Outcome(0) switch
        {
            1 => "「还记得那杯草莓牛乳吗？我现在送信了，可车票丢了！」",
            2 => "「街坊帮我找了送信的活儿。糟了，我的车票呢？」",
            3 => "「那二十四块我一直攒着。帮我赶上这班车，我就还你！」",
            4 => "「上次没说完就跑了……我叫阿炭，今天想请你帮个忙。」",
            _ => Book[index].Speech
        };
        if (index == 5 && shop.Outcome(3) is >= 1 and <= 3) return "「阿炭捎来的信有一行洇开了。还记得第一天那杯茶吗？」";
        if (index == 2 && shop.Outcome(1) is >= 1 and <= 3) return "「盐盐说你们能帮忙。有人愿意陪我唱第一句吗？」";
        return Book[index].Speech;
    }
}

public sealed partial class Shop
{
    // Append-only visitor IDs. Zero is unseen, 1/2/3 identify the chosen ending,
    // 4 means a missed or declined request. Slots 0..9 fit below the street scores (bits 32..63).
    public ulong Tales;
    public int Outcome(int id) => (int)(Tales >> (id * 3) & 7);
    public int VisitorsMet => Enumerable.Range(0,Visitor.Book.Length).Count(i => Outcome(i) != 0);
    public void SaveTales(BinaryWriter w) => w.Write(Tales);
    public void LoadTales(BinaryReader r)
    {
        Tales = r.ReadUInt64();
        for (int i = 0; i < Visitor.Book.Length; i++)
            if (Outcome(i) > 4) throw new InvalidDataException();
    }
}

public enum Meeting : byte { None, Later, Talking, Tea, Helping, Done, Passed }

public partial class Shift
{
    public int MeetingId = -1, Favors, Choice, Gift, Paid, Refund;
    // Keep the goodbye pose independent of unrelated order pop-ups.
    public const float VisitGoodbye = 5.2f;
    public float Farewell;
    public bool LeavingWithTea => Choice == 1 && SceneState == Meeting.Done && Farewell > 0;
    public Meeting SceneState;
    public readonly byte[] Votes = new byte[4];
    public Visitor Caller => MeetingId < 0 ? null : Visitor.Book[MeetingId];
    public bool Talking => Stage == Stage.Open && SceneState == Meeting.Talking;
    public bool VisitorCup => Stage == Stage.Open && SceneState == Meeting.Tea;
    public bool VisitTask => VisitorCup || SceneState == Meeting.Helping;
    public bool CanPay => Caller != null && Shop.Cash - Expenses >= Caller.Price;
    public int Appreciation => 25 + Chapter * 10;
    public int ReturnMoney => MeetingId == 3 && Shop.Outcome(0) == 3 ? Visitor.Book[0].Price : 0;
    public string VisitorLine => MeetingId < 0 ? "" : Visitor.Reply(MeetingId, Choice);
    void PrepareVisit()
    {
        MeetingId = Visitor.Find(StartDay);
        if (MeetingId >= 0 && Shop.Outcome(MeetingId) != 0) MeetingId = -1;
        SceneState = MeetingId >= 0 ? Meeting.Later : Meeting.None;
        Farewell = 0;
        Favors = Choice = Gift = Paid = Refund = 0;
        Array.Clear(Votes);
    }
    public void InviteVisitor()
    {
        if (SceneState != Meeting.Later || Stage != Stage.Open) return;
        SceneState = Meeting.Talking;
        SoundAt(Sound.Bird);
    }
    // No countdown, carried item or environmental hazard advances during the discussion.
    // Only seat 0 can make a decision. Everyone can change their own recommendation.
    bool Discuss(Keys[] keys)
    {
        if (SceneState == Meeting.Later && Time > 15 && Elapsed >= Caller.At) InviteVisitor();
        if (!Talking) return false;
        for (int i = 0; i < 4; i++)
        {
            int v = keys[i].Response;
            if (Team[i].Online && v is >= 1 and <= 4 && (v != 3 || CanPay)) Votes[i] = (byte)v;
        }
        int pick = keys[0].Response - 4;
        Array.Clear(keys);
        if (pick < 1 || pick > 4 || pick == 3 && !CanPay) return true;
        Choice = pick;
        if (pick == 1)
        {
            SceneState = Meeting.Tea;
            Notice("特饮  ·  " + Menu.Drinks[Caller.Recipe].Name + "摇匀后交给下方的" + Caller.Name, 4.4f, Sound.Pop);
        }
        else if (pick == 2)
        {
            SceneState = Meeting.Helping;
            Notice(Caller.TeamAction + " " + Caller.Need + " 杯", 4.4f, Sound.Pop);
        }
        else if (pick == 3)
        {
            Paid = Caller.Price;
            Expenses += Paid;
            Next += 6;
            foreach (var o in Tickets) o.Life = Math.Min(o.Max, o.Life + 12);
            CompleteVisit();
        }
        else
        {
            SceneState = Meeting.Passed;
            Notice(VisitorLine, 3.7f, Sound.Pop);
        }
        return true;
    }
    public int GuestAction(Worker p)
    {
        if (!VisitorCup || p.Loaded || p.Cup.Pressed) return -1;
        var drink = Menu.Drinks[Caller.Recipe];
        if ((drink.Mask & p.Cup.Mask) != p.Cup.Mask || p.Cup.Sealed && p.Cup.Mask != drink.Mask) return -1;
        return p.Cup.Sealed ? ServiceBox : Ingredient(drink, p.Cup.Mask, p.X);
    }
    void OrderFavor(Order ticket, Cup cup)
    {
        if (SceneState != Meeting.Helping) return;
        bool worked = MeetingId switch
        {
            0 => true,
            1 => ticket.Life >= ticket.Max * .5f,
            2 => Cheer > 0,
            3 => cup.Sent,
            4 => Fire > 0,
            5 => cup.Handed,
            _ => false
        };
        if (worked && ++Favors >= Caller.Need) CompleteVisit();
    }
    void ServeVisitor(Worker p)
    {
        var drink = Menu.Drinks[Caller.Recipe];
        if (!p.Cup.Sealed || p.Cup.Mask != drink.Mask || p.Cup.Pressed)
        {
            p.Say(Caller.Name + "想要" + drink.Name + "，摇匀就好");
            return;
        }
        p.Cup = default;
        p.Record.Cups++;
        p.Record.XP[2]++;
        p.Helped++;
        Shop.XP[2]++;
        p.Say("请慢用！");
        CompleteVisit();
    }
    void CompleteVisit()
    {
        if (SceneState is Meeting.Done or Meeting.Passed) return;
        SceneState = Meeting.Done;
        Gift = Choice == 1 ? Appreciation : 0;
        Refund = ReturnMoney;
        Tips += Gift + Refund;
        if (Choice == 2) Cheer = Math.Max(Cheer, 16);
        Farewell = VisitGoodbye;
        Notice(VisitorLine, Farewell, Sound.Chime);
    }
    void EndVisit()
    {
        if (MeetingId < 0 || SceneState == Meeting.Later) return;
        if (SceneState != Meeting.Done)
        {
            Choice = 4;
            SceneState = Meeting.Passed;
        }
        Shop.Tales |= (ulong)Choice << (MeetingId * 3);
    }
    void WriteMeeting(BinaryWriter w)
    {
        w.Write((byte)(MeetingId + 1));
        w.Write((byte)SceneState);
        w.Write((byte)Choice);
        w.Write((byte)Favors);
        w.Write((byte)Gift);
        w.Write((byte)Paid);
        w.Write((byte)Refund);
        w.Write(Farewell);
        w.Write(Votes);
    }
    void ReadMeeting(BinaryReader r)
    {
        MeetingId = r.ReadByte() - 1;
        SceneState = (Meeting)r.ReadByte();
        Choice = r.ReadByte(); Favors = r.ReadByte(); Gift = r.ReadByte(); Paid = r.ReadByte(); Refund = r.ReadByte();
        Farewell = r.ReadSingle();
        if (!float.IsFinite(Farewell) || Farewell is < 0 or > VisitGoodbye) throw new InvalidDataException();
        if (MeetingId >= Visitor.Book.Length || SceneState > Meeting.Passed || Choice > 4 ||
            (MeetingId < 0) != (SceneState == Meeting.None) || (MeetingId >= 0 && Visitor.Book[MeetingId].Day != StartDay)) throw new InvalidDataException();
        for (int i = 0; i < Votes.Length; i++) Votes[i] = r.ReadByte();
    }
}
