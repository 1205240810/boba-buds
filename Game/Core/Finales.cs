using System;
using System.IO;
namespace Boba;

public partial class Shift
{
    public int BossStep, Varieties, ChallengeCount, Deliveries, CrowdSpawned;
    // 30 is a common multiple of all four tasting quotas. Keep exact fractional
    // progress as the crew size changes, including a partial round at a checkpoint.
    const int TrialTotal = 30;
    int trialPoints;
    public int BossGauge
    {
        get => trialPoints * BossNeed / TrialTotal;
        set => trialPoints = value * TrialTotal / BossNeed;
    }
    public bool Boss => Story.Boss;
    public bool BossClear => !Boss || BossStep >= 3;
    public int BossNeed => (Stage == Stage.Plan ? Count : People) switch { 1 => 2, 2 => 3, 3 => 5, _ => 6 };
    public string BossName => Voyage.BossNames[Chapter];
    public static readonly string[][] Trials =
    {
        new[]{"金签送餐", "半程前送达", "交接后送餐"},
        new[]{"冰饮出餐", "船窗送餐", "加冰送船窗"},
        new[]{"走传送带", "加杯套", "传送带 · 杯套 · 月台"},
        new[]{"冰饮出餐", "盖印出餐", "盖印送花车"}
    };
    public string Trial => BossClear ? "挑战完成" : Trials[Chapter][BossStep];
    public string TrialTag(Order o) => o.Act is >= 1 and <= 3 ? Trials[Chapter][o.Act - 1] : "";
    public int EventProgress => Story.Task switch
    {
        Challenge.Story => StoryCount,
        Challenge.Variety => M.Count(Varieties),
        Challenge.Combo => Longest,
        Challenge.Cargo => Deliveries,
        Challenge.Timely => ExpressOnTime,
        Challenge.Finish => FinishedCount,
        Challenge.Boss => BossStep,
        _ => ChallengeCount
    };
    Label TrialLabel(int phase) => Chapter switch
    {
        0 => phase == 1 ? Label.Guest : Label.None,
        1 => phase == 1 ? Label.Finish | Label.Ice : phase == 2 ? Label.Express : Label.Finish | Label.Ice | Label.Express,
        2 => phase == 1 ? Label.None : phase == 2 ? Label.Finish : Label.Finish | Label.Express,
        _ => phase == 1 ? Label.Finish | Label.Ice : phase == 2 ? Label.Finish : Label.Finish | Label.Express
    };
    public bool NeedsTray(Order o, Cup c) => Boss && Chapter == 0 && o.Act == 3 && !c.Handed;
    public bool NeedsBelt(Order o, Cup c) => Boss && Chapter == 2 && (o.Act == 1 || o.Act == 3) && !c.Sent;
    public bool RelayBonus(Cup c) => Chapter == 2 ? c.Sent : c.Handed;
    void CheckTrial(Order o, Cup c, ref int price)
    {
        if (BossClear || o.Act != BossStep + 1) return;
        if (Chapter == 0 && o.Act == 2 && o.Life < o.Max * .5f)
        {
            Notice("蓝姨想喝热的！下一杯在耐心过半前送到");
            return;
        }
        // The station gate has already enforced the required process and window.
        price += 4;
        trialPoints += TrialTotal / BossNeed;
        if (trialPoints < TrialTotal) return;
        trialPoints = 0;
        BossStep++;
        if (BossClear)
            Notice("三轮通过！" + (Gross + price >= Goal ? "营业额也达标了" : "再冲一把营业额"), 4, Sound.Firework);
        else
        {
            Queue = Math.Min(LineLimit, Queue + People);
            Rush = 13;
            Notice("第 " + (BossStep + 1) + " 轮 · 新单要" + Trial, 4, Sound.Chime);
        }
    }
    void ChallengeOrder(Order o, Cup c, ref int price, ref int tip)
    {
        bool met = Story.Task switch
        {
            Challenge.Variety => (Varieties & 1 << o.Recipe) == 0,
            Challenge.Relay => RelayBonus(c),
            Challenge.Fresh => o.Life >= o.Max * .5f,
            Challenge.Rally => Cheer > 0,
            Challenge.Rush => Rush > 0,
            Challenge.Spotlight => Shop.Special(o.Recipe),
            Challenge.Bright => Fire > 0,
            Challenge.Combo => Combo == Story.Count,
            _ => false
        };
        Varieties |= 1 << o.Recipe;
        if (met)
        {
            ChallengeCount++;
            tip += Story.Task == Challenge.Combo ? 12 : 5;
        }
        if (Boss) CheckTrial(o, c, ref price);
    }
    void WriteExtra(BinaryWriter w)
    {
        w.Write((byte)BossStep);
        w.Write((byte)trialPoints);
        w.Write(Varieties);
        w.Write(ChallengeCount);
        w.Write(Deliveries);
        w.Write(CrowdSpawned);
        w.Write(SpillNext);
        w.Write((byte)Awaiting);
        WriteMeeting(w);
    }
    void ReadExtra(BinaryReader r)
    {
        BossStep = M.Limit(r.ReadByte(), 0, 3);
        trialPoints = r.ReadByte();
        if (trialPoints >= TrialTotal) throw new InvalidDataException();
        Varieties = r.ReadInt32();
        ChallengeCount = r.ReadInt32();
        Deliveries = r.ReadInt32();
        CrowdSpawned = r.ReadInt32();
        SpillNext = r.ReadSingle();
        Awaiting = r.ReadByte() & 15;
        ReadMeeting(r);
    }
}
