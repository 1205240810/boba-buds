using System;
using System.IO;
using System.Numerics;

namespace Boba;

public enum Challenge { Story, Variety, Fresh, Relay, Rally, Rush, Cargo, Combo, Spotlight, Timely, Bright, Finish, Boss }
public sealed record Episode(string Name, int Quota, int Seconds, string Story, string Rule,
                             string Stamp, int Count, int Script, Challenge Task = Challenge.Story)
{
    public bool Boss => Task == Challenge.Boss;
}
public static class Voyage
{
    public const int Length = 12, Total = 4 * Length;
    public static readonly string[] Places = { "花信街角", "柠檬港湾", "云雀车站", "流萤灯市" };
    public static readonly int[] Hues = { 0x35AA8A, 0x2693B7, 0xC56C47, 0x8158AE };
    public static readonly string[] ShortNames = { "花信街", "柠檬港", "云雀站", "流萤市" };
    public static readonly string[] Specialties = { "每次送来红茶和鲜奶", "每次送来珍珠和草莓", "每次送来抹茶和芒果" };
    public static readonly string[] Acts = { "迟到十二年的信", "蓝钥匙与搬家日", "一张去山上的票", "最后一盏灯", "写给明年的我们" };
    public static readonly string[] BossNames = { "房东 · 蓝姨", "潮汐号船长", "云雀总站长", "巡游总导演" };
    public static readonly string[] Prizes = { "蓝钥匙", "黄铜船铃", "云雀怀表", "星光花灯" };
    public static readonly string[] Faces = { "邮差阿梨", "船长小满", "列车员芽芽", "灯匠阿竹" };
    public static readonly string[][] Letters ={
        new[]{"阿梨把一封旧信塞进卷闸门。信封上画着四盏灯。","「我答应过，沿着邮路给每个晚归的人留杯热茶。」","外婆只来得及点亮街角这一盏。今天轮到我们接班了。"},
        new[]{"蓝姨认出了杯套上的花。那是她和外婆一起画的。","她把港口仓库的蓝钥匙交给了我们。把摇茶机搬上货车吧！","阿梨接管街角外带窗。让老店寄原料，或帮忙攒新店的租金。"},
        new[]{"最后一班船没接到人。山里塌方，邮差们都被困在云雀站。","小满敲响船铃，带着我们和一整车鲜奶从旧货运线进山。","港湾留下伙伴看店。新分店借用行李传送带，把热茶送上月台。"},
        new[]{"隧道修好了！末班车捎来一盏没点亮的纸灯。","「奶奶说，要等四间铺子一起亮灯，巡游才算开始。」","把车站交给芽芽，跟阿竹去灯市开旗舰店。最后一个约定等着你。"},
        new[]{"阿梨从花车上跳下来，掏出四张沾着茶渍的明信片。","街角、港口、车站和灯市，在同一晚亮起了灯。","在信封背面写下大家的名字。明年再出发，一起环岛送茶！"}
    };
    // Scripts select equipment and timed events. Tasks are composable second objectives.
    public static readonly Episode[] Book ={
        new("巷口第一杯",56,155,"阿梨守着红色邮筒，等第一杯原味奶茶。","收银接单，按图加料，摇匀后送到出餐口。","60 秒内送出首杯",1,1),
        new("空箱子的秘密",68,160,"空箱底下压着外婆的批发票。阿梨带你去认货。","货架选料，抱箱送到同色料机。前台容量有限，多余的留在后仓。","亲手补料",1,1,Challenge.Cargo),
        new("草莓野餐日",78,160,"花田寄来第一筐草莓。两个小客人想喝一样的。","相邻两单同款，送出首杯后 26 秒内送另一杯有奖。","完成双杯约定",2,2),
        new("交换日记",86,165,"隔壁两扇窗之间搭起了一块木板。","杯子在交接台放下再取走，或传给伙伴。交接杯额外加钱。","用交接杯出餐",2,1,Challenge.Relay),
        new("珍珠大逃跑",90,165,"路过的货车一颠，珍珠滚了满地。","按空格冲过珍珠堆能扫干净。普通走过会打滑。","冲刺扫掉珍珠堆",2,3),
        new("春茶试饮会",102,170,"蓝姨捧来一盒抹茶，请大家挑选春季招牌。","第一次卖出一种口味可获试饮费。多接不同配方的订单。","卖出不同口味",3,1,Challenge.Variety),
        new("写在金签上",109,175,"神秘房东悄悄坐在靠窗的位置，掏出一本笔记。","金签客人多付 6 元，耐心剩一半以上还能获得好评。","赢得房东好评",2,4),
        new("两人一把伞",119,175,"突然下雨，来躲雨的小情侣排成了长队。","双杯约定遇上避雨客流。高峰期每杯都有避雨小费。","高峰时送餐",3,2,Challenge.Rush),
        new("邮差的鞋带",116,175,"阿梨系紧鞋带。今天的最后一封信一定要准时。","冲刺清理珍珠，连续出餐别丢单。连击达到目标可领邮资。","最高连击",4,3,Challenge.Combo),
        new("街坊应援团",124,180,"街坊为老店凑了一只铃铛，挂在收银台。","每送出三杯可按 F 发动茶气。加速期间订单暂停倒计时。","茶气中送餐",2,4,Challenge.Rally),
        new("最后一张桌子",136,185,"蓝姨预订整条街的茶点，她似乎要宣布一件大事。","两杯同款的街宴开始了。做出今日招牌可以额外收红包。","售出招牌",2,2,Challenge.Spotlight),
        new("蓝姨的考卷",148,205,"她拿出一把蓝钥匙。接下这间海边的铺子前，先过三试。","三试都要完成并达标。先送金签，再趁热送，最后交接后出餐。","通过三次试喝",3,4,Challenge.Boss),

        new("海风开箱",123,180,"旧仓库漏着光。第一位客人是只怕热的海鸥。","冰签饮料封杯后去左侧冰槽，再拿到出餐口。","送出冰饮",3,5),
        new("海边特调",131,180,"码头工人投票选出了今天的海报主角。","沿街广告吸引招牌订单。冰签先加冰，招牌另有推广费。","售出招牌",2,5,Challenge.Spotlight),
        new("汽笛响之前",136,185,"一艘黄渡轮靠岸了。船长小满拎着空壶冲上栈桥。","船签订单送右侧船窗，赶上本班渡轮可额外收 8 元。","赶上本班船",3,6),
        new("栈桥接力赛",142,185,"船和岸相隔一块跳板。敢试试水手们的接力吗？","交接台取回或互相抛杯再送。船签别忘了去右侧船窗。","用交接杯出餐",3,6,Challenge.Relay),
        new("晒化的电线",150,190,"午后电扇停转，仓库里的老电线被太阳晒得发烫。","断电暂停摇茶，去前方电箱复电。杯子和摇茶进度保留。","8 秒内复电",2,7),
        new("冷柜保卫战",156,190,"小满捎来一台备用冷柜，却只装得下一半冰。","停电期间仍可搬料。冰签订单越快出餐，小费越多。","半程前送达",4,7,Challenge.Fresh),
        new("海浪试听会",170,190,"贝斯手在空仓库里试音，第一排坐满了海鸥。","每 28 秒有 13 秒音乐时间，期间收入翻倍。看清冰签和船签。","在节拍中出餐",3,8),
        new("涨潮的栈桥",156,190,"涨潮封住小路，游客一下挤上了最后几班船。","渡轮到站触发客流高峰。高峰时多收船票补贴。","高峰时送餐",4,6,Challenge.Rush),
        new("寄给街角的冰",162,195,"阿梨寄来红茶和一张空白明信片。画上冰饮吧。","连续加冰出杯，别让客人离开。集齐连击可换纪念邮票。","最高连击",5,5,Challenge.Combo),
        new("港口大合唱",190,195,"乐队请全港一起唱，连远处的船也跟着鸣笛。","音乐收入翻倍。摇响应援铃，在茶气中出餐还有合唱奖金。","茶气中送餐",3,8,Challenge.Rally),
        new("最后的停泊夜",175,200,"一场雷暴吹断了旧仓库的线。小满带人赶来抢修。","看住电箱。冰饮卖得快，去货架抱箱手动补充原料。","亲手补料",2,7,Challenge.Cargo),
        new("潮汐号出航",208,220,"船长要带补给进山。最后这船客人，能让他们满意吗？","三轮试航并达标。冰饮、船窗、双签依次完成，音乐时收入翻倍。","完成三轮试航",3,8,Challenge.Boss),

        new("行李架改装日",158,190,"芽芽卸下行李箱，腾出一条传送带给我们试用。","上方投杯，下方取杯。坐过传送带的杯子多收 6 元。","用传送带出餐",3,9),
        new("邮包与茶包",165,190,"失散的邮包装满半节车厢，搬货的人都来喝茶。","传送带继续营业。原料不足时抱起货箱，补满下一个工位。","亲手补料",2,9,Challenge.Cargo),
        new("春游专列",188,195,"小旗子先出车门，后面跟着两人一组的小客人。","相邻两单同款。26 秒内连送一对可获团费，车签送月台。","完成成对团单",3,10),
        new("检票口接力",194,195,"芽芽在两道闸机之间来回奔跑，团体还差几杯。","双杯团单搭配月台快送。赶上接单时的那班车有奖。","准点的月台单",3,10,Challenge.Timely),
        new("迟到的货车",172,200,"山路塌方。货车只能跟在列车后面进站。","货车到站时从货台领免费后仓物料，再从货架搬。急购价翻倍。","从货车卸货",2,11),
        new("山里的菜单",178,200,"留宿候车室的人摊开各地车票，聊起家乡味道。","货车间歇到站。卖出未重复的口味可以获得明信片补贴。","卖出不同口味",5,11,Challenge.Variety),
        new("末班车的暖意",188,205,"列车员剪下硬纸票，给夜行乘客做成了杯套。","暖签要加杯套，车签送月台，赶上发车可多收 8 元。","及时送达月台",3,12),
        new("双层卧铺",206,205,"上下铺的旅客都伸出了手。芽芽指向传送带。","团单涌来。投杯再取杯，送出走过传送带的同款茶。","用传送带出餐",4,10,Challenge.Relay),
        new("邮路恢复中",190,205,"抢修队清理了第一段山路，车站收到一箱纸灯。","货车补给有限。连出好茶不断单，修路工人会送来奖金。","最高连击",6,11,Challenge.Combo),
        new("带着温度上车",202,210,"隧道里的寒风穿过站台。每张车票都附上暖心问候。","认准暖签，去左侧套杯套。车签单仍要送月台。","送出暖杯",5,12,Challenge.Finish),
        new("广播里的名字",215,210,"广播里喊出阿梨的名字。她带来整个邮班的订单。","优先做招牌双杯团单，列车开走前从月台送出。","售出招牌",3,10,Challenge.Spotlight),
        new("总站长的怀表",224,235,"站长按下怀表，满载纸灯的云雀号就等这声哨。","三道检票并达标。传送带、杯套，最后传送带加杯套送月台。","通过三道检票",3,12,Challenge.Boss),

        new("第一枚花印",188,200,"灯匠阿竹替我们挂起灯笼，刻了一枚小花印。","花签饮料封杯后要去左侧盖花印，完成一杯点亮一盏灯。","点亮花灯",5,13),
        new("剪纸窗花",196,205,"灯纸剪成窗花，每一扇窗都有自己的口味。","花签别忘了盖印。新口味可以点亮更多窗户，收取额外小费。","卖出不同口味",6,13,Challenge.Variety),
        new("一杯小烟花",202,205,"烟花师守在屋顶，等我们从窗口递出第三杯茶。","每送出三杯点一轮烟花。烟花下出餐加收 9 元。","点燃烟花",3,14),
        new("看星星的孩子",208,210,"小客人们数着星星，想在烟花盛开时许下愿望。","每三杯触发烟花。在烟花熄灭前再送茶，收集心愿。","烟花下送餐",3,14,Challenge.Bright),
        new("风雨不打烊",207,215,"雷雨拦住了花车，大家挤进店里躲雨。","雷击后修电箱，雨里小心滑倒。花签盖印，车签走花车窗。","8 秒内复电",3,15),
        new("湿掉的灯笼",213,215,"淋湿的纸灯一盏盏熄灭。花车改道去接灯匠。","电力不稳，花车照常巡游。赶在本轮结束前送出车签杯。","追上花车",3,15,Challenge.Timely),
        new("街角来客",214,215,"蓝姨坐在花车第一排，手里握着当年的空茶杯。","接力做盖印茶。交接台放下再取，或者让伙伴接住抛杯。","用交接杯出餐",4,13,Challenge.Relay),
        new("船长的焰火",225,220,"小满把备用船灯绑上了屋顶。满街跟着摇起铃铛。","烟花亮起时发动茶气，利用加速和停止倒计时集中出餐。","茶气中送餐",4,14,Challenge.Rally),
        new("最后一趟邮班",222,220,"芽芽把整列火车的纸灯送来了。今天不能掉队。","雷雨和花车轮替。盯紧剩余时间，连续送单拿下邮班奖励。","最高连击",6,15,Challenge.Combo),
        new("三幕彩排",235,225,"阿竹把四座店的招牌挂上花车。先试一次完整巡游！","按时间轮换三幕。先做冰饮，再盖花印，最后给花车送茶。","三幕都完成特单",3,16),
        new("致晚归的人",241,230,"第一张明信片贴上了花车。最后的空位留给当年的字条。","三幕巡游中收集今日招牌，记得按订单上的原签完成老单。","售出招牌",3,16,Challenge.Spotlight),
        new("万灯茶会",258,250,"总导演递来四座店的灯芯。等你送完最后一杯，一起点灯。","三幕验收并达标。冰饮、花印、盖印送花车，送完才换幕。","点亮四座茶社",3,16,Challenge.Boss)
    };
    public static int Zone(int day) => Index(day) / Length;
    public static int Local(int day) => Index(day) % Length + 1;
    public static int Index(int day) => day <= Total ? M.Limit(day - 1, 0, Total - 1) : ((day - Total - 1) * 13 + 2) % Total;
    public static Episode Get(int day) => Book[Index(day)];
    public static string Name(int day) => day <= Total ? Get(day).Name : "周游 " + (day - Total) + " · " + Get(day).Name;
    public static string Milestone(int day) => day switch { 12 => "搬家 · 柠檬港湾", 24 => "开分店 · 云雀车站", 36 => "旗舰店 · 流萤灯市", 48 => "大结局 · 全岛的约定", _ => "" };
    public static int Migrate(int day) => day <= 16 ? (day - 1) / 4 * Length + (day - 1) % 4 + 1 : Math.Min(100000, day + Total - 16);
}
public sealed partial class Shop
{
    public ulong Stamps;
    public int Peak = 1, Letters, Outfit, Interior;
    public int[] Records = new int[Voyage.Total], Medals = new int[Voyage.Total], Stores = { 1, 1, 1 }, Modes = { 0, 1, 1 }, Tools = new int[4];
    public int Progress => Math.Max(Peak, Day);
    public int BranchCount => Math.Min(3, (Progress - 1) / Voyage.Length);
    public int BadgeCount => BitOperations.PopCount(Stamps);
    public bool Badged(int i) => (Stamps & (1UL << i)) != 0;
    public int MedalsTotal
    {
        get
        {
            int n = 0;
            foreach (int i in Medals)
                n += i;
            return n;
        }
    }
    public int ReadLetter => Progress > Voyage.Total ? 4 : BranchCount;
    public bool OpenLetter =>
        (Letters & (1 << ReadLetter)) == 0 && Day == Progress;
    public int TrainOn(int i) => (i + 1) * Voyage.Length + (Stores[i] == 1 ? 1 : 9);
    public int StoreCost(int i) => 90 + Stores[i] * 75 + i * 20;
    public int Share(int i) => 10 + Stores[i] * 11;
    public int Supply(int i) => 2 + Stores[i] + (Built(7) ? 1 : 0);
    public bool Manage(int i, bool invest)
    {
        if (i < 0 || i >= BranchCount)
            return false;
        if (invest)
        {
            if (Stores[i] >= 3 || Cash < StoreCost(i) || Progress < TrainOn(i))
                return false;
            Investments += StoreCost(i);
            Cash -= StoreCost(i);
            Stores[i]++;
        }
        else
            Modes[i] = 1 - Modes[i];
        return true;
    }
    public bool Select(int day)
    {
        if (day < 1 || day > Progress || (day > Voyage.Total && day != Progress))
            return false;
        Peak = Progress;
        Day = day;
        return true;
    }
    public static readonly string[] ToolName = { "双速马达", "软底鞋", "保温杯架", "应援铃" };
    public static readonly string[] ToolNote = { "每级摇茶速度 +10%", "每级冲刺冷却缩短 0.15 秒", "每级订单耐心 +3 秒", "每级茶气持续时间 +2 秒" };
    // Each tier arrives alongside a different shop. Purchased tiers survive replays.
    public static readonly int[,] ToolStart = { { 4, 16, 30 }, { 7, 20, 34 }, { 14, 26, 38 }, { 19, 32, 42 } };
    public int NextResearch(int i) => ToolStart[i, Math.Min(2, Tools[i])];
    public int ToolCost(int i) => 85 + 35 * i + Tools[i] * 115;
    public bool Research(int i)
    {
        if (i < 0 || i >= 4 || Tools[i] >= 3 || Cash < ToolCost(i) || Progress < NextResearch(i))
            return false;
        Investments += ToolCost(i);
        Cash -= ToolCost(i);
        Tools[i]++;
        return true;
    }
    public void WriteRoute(BinaryWriter w)
    {
        w.Write(Progress);
        w.Write(Stamps);
        w.Write(Letters);
        w.Write(Outfit);
        w.Write(Interior);
        foreach (var arr in new[] { Records, Medals, Stores, Modes, Tools })
        foreach (int v in arr)
            w.Write(v);
    }
    public void ReadRoute(BinaryReader r, bool old, bool islands)
    {
        if (old)
        {
            Peak = Day;
            for (int i = 0; i < Math.Min(16, Day - 1); i++)
                Medals[i] = 1;
            return;
        }
        Peak = M.Limit(r.ReadInt32(), Day, 100000);
        Stamps = islands ? (uint)r.ReadInt32() & 0xffffUL : r.ReadUInt64() & ((1UL << Voyage.Total) - 1);
        Letters = r.ReadInt32() & 31;
        Outfit = M.Limit(r.ReadInt32(), 0, 3);
        Interior = M.Limit(r.ReadInt32(), 0, 3);
        void Load(int[] a, int lo, int hi)
        {
            for (int i = 0; i < a.Length; i++)
                a[i] = M.Limit(r.ReadInt32(), lo, hi);
        }
        if (islands)
        {
            for (int i = 0; i < 16; i++) Records[i] = M.Limit(r.ReadInt32(), 0, 9999999);
            for (int i = 0; i < 16; i++) Medals[i] = M.Limit(r.ReadInt32(), 0, 3);
        }
        else
        {
            Load(Records, 0, 9999999);
            Load(Medals, 0, 3);
        }
        Load(Stores, 1, 3);
        Load(Modes, 0, 1);
        Load(Tools, 0, 3);
    }
}
