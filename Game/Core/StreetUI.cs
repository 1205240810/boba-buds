using System;
using static Boba.Canvas;
namespace Boba;

public sealed partial class WorldApp
{
    public bool AtStreet { get; private set; }
    public int LetterIndex { get; private set; } = -1;
    bool greeted;
    static readonly int[] TownIcon = { 6, 35, 36, 43 };
    static readonly int[] TownInk = { 0xAA4240, 0x11697A, 0x704384, 0xAD365B };
    static readonly string[] Songs = { "黄油香的早晨", "冰船汽水", "晚点三分钟", "一尾流星" };
    static readonly string[] FromShop = { "月牙面包房", "蓝鲸冰室", "云雀唱片行", "锦鲤灯铺" };
    static readonly string[,] FromTown =
    {
        { "今天头一炉牛角包，", "出炉时正好听见你们的摇壶。", "我跟着敲了两下烤盘。", "结果隔壁书店的猫也来排队了。", "下次开门，记得给我留杯热的！" },
        { "船笛一响，我定的冰就到了。", "每次听你们加冰，", "都会想起渡轮靠岸时，", "碎浪打在舷窗上的声音。", "尝尝信封里那片晒干的柠檬吧。" },
        { "昨天末班车晚了三分钟。", "有人在月台上哼起了你们的歌。", "等我把唱针放下去，", "整节车厢都在打拍子。", "下次来录一面自己的唱片吧。" },
        { "去年那条没点亮的小鱼灯，", "今年终于游到了街口。", "它肚子里有张小纸条，", "写着你们第一天的营业额。", "收摊后来找我，一起放灯吧。" }
    };
    void StreetEnter(bool album = false)
    {
        if (s.Team[me].Loaded) { Toast("先把手上的箱子送到仓库，或按 X 暂存"); return; }
        tab = autoStop = -1;
        preview = supplyMenu = false;
        AtStreet = true;
        LetterIndex = album ? s.Chapter : -1;
    }
    void StreetReset()
    {
        AtStreet = InPortrait = proof = false;
        LetterIndex = -1;
        lastClick = -1;
    }
    void Album()
    {
        int i = LetterIndex;
        bool visited = i <= shop.BranchCount;
        int best = shop.ConcertBest(i);
        bool stamped = best >= StreetSession.Target;
        c.Box(-2000,-2000,5440,4810,0x322032,163);
        c.Panel(63,43,1314,716,29,0xFFF4DA,Ink,4,9);
        c.Round(91,72,81,36,12,TownInk[i]);
        c.Text("0" + (i+1) + " / 04",131,90,17,White);
        c.Text("街坊来信",195,88,28,Ink,-1);
        c.Text("邮戳 " + shop.Postmarks + " / 4", 362,91,19,Deep,-1);
        for (int k = 0; k < 4; k++)
        {
            float x = 585 + k * 166;
            bool active = k == i;
            if (c.Button(Voyage.Places[k],x,67,156,42,active ? Gold : Paper,18,
                shop.ConcertBest(k) >= StreetSession.Target ? 2 : TownIcon[k])) LetterIndex = k;
        }
        bool back = c.Circle(9,1317,89,46) || f.Cancel || f.Right || f.Album;
        c.Box(95,140,832,557,0xDBC5A8);
        c.Box(91,134,830,556,White);
        c.Photo(i,98,141,816,544);
        c.Text("BOBA  BUDS     /     " + Songs[i] + "     ·     " + Voyage.Places[i], 107,718,17,Subtle,-1);
        for (int k=0; k<29; k++) c.Box(951,133+k*20,2,9,0xDAB990);
        c.Text("来自  " + Voyage.Places[i], 991,163,19,TownInk[i],-1);
        c.Text(FromShop[i], 988,211,34,Ink,-1);
        for (int k=0; k<5; k++)
        {
            int y = 281 + k*45;
            c.Text(FromTown[i,k],990,y,20,Ink,-1,255,344);
            c.Box(991,y+20,337,2,0xEDD7B7);
        }
        c.Round(989,512,340,111,18,stamped ? 0xCFEADE : 0xF7E3C3);
        c.Icon(stamped ? 38 : visited ? TownIcon[i] : 10,1039,568,62);
        c.Text(stamped ? "街角邮戳  ·  已收集" : visited ? "合奏满 6 拍可盖章" : "第 " + (1+Voyage.Length*i) + " 天开街",1082,545,19,Deep,-1);
        c.Text("最佳 " + best + "/8     同拍 " + shop.ConcertBest(i,true) + "/8",1082,586,18,Ink,-1);
        if (c.Button("下一封",988,661,140,56,Cream,21) || f.DX > 0 && t > nextLetter)
        {
            LetterIndex = (i+1)%4;
            nextLetter = t + .34f;
        }
        if (f.DX < 0 && t > nextLetter) { LetterIndex = (i+3)%4; nextLetter = t + .34f; }
        if (c.Button("回舞台  B",1140,661,188,56,Teal,21,13) || back) LetterIndex = -1;
    }
    float nextLetter;
    int lastClick = -1; // last local metronome tick
    // Draw the identical timing window in the street and over a mixing station.
    // Rhythm taps supply their own instrument sounds, without a menu click.
    bool BeatPad(float x, float y, float w, float h, bool active)
    {
        if (active && f.Over(x,y,w,h) && !c.Ate)
        {
            c.Hover = 1;
            if (f.Click) { c.Ate = true; return true; }
        }
        return active && f.Beat;
    }
    void Timeline(float x, float y, float width, float fraction, int pattern, int hits, int spent,
        bool catching = false, bool moving = true)
    {
        c.Round(x-4,y-17,width+8,34,17,Ink);
        c.Round(x,y-13,width,26,13,0x775453);
        for (int i=0; i<(catching ? 1 : 2); i++)
        {
            float mid = catching ? .5625f : Tempo.At(pattern,i);
            float reach = catching ? .3075f : Tempo.Window;
            bool good = (hits & 1<<i) != 0, used = (spent & 1<<i) != 0;
            bool hot = moving && !used && Math.Abs(fraction-mid) <= reach;
            int color = good ? Teal : used ? 0xF6AFA1 : hot ? 0xFFE682 : Gold;
            float cy = x + mid*width;
            float band = reach * width;
            c.Round(cy-band,y-13,2*band,26,12,color);
            if (good) c.Icon(15,cy,y,26);
            else if (used) c.Icon(9,cy,y,21);
            else c.Text(catching ? "接住" : (i+1).ToString(),cy,y-1,17,Ink);
        }
        if (!moving) return;
        float mark = x + width*M.Clamp(fraction,0,1);
        c.Round(mark-6,y-24,12,48,6,Ink);
        c.Round(mark-3,y-21,6,42,3,White);
    }
    void BandNames()
    {
        var b = s.Street;
        for (int j = 0; j < 4; j++)
        {
            var p = s.Team[j];
            if (!p.Online) continue;
            var pos = c.Cam.Screen(Scene.MusicianX(s,j),-1.3f,.23f);
            float x = pos.X, y = 585 + (pos.Y-556)*.68f;
            bool ready = (room.Ready & (1<<j)) != 0, here = (b.Members & (1<<j)) != 0 || me==j;
            bool mine = j == me;
            c.Panel(x-86,y-28,172,59,18,Paper,mine ? Deep : Ink,mine ? 4 : 2,3);
            c.Round(x-80,y-22,48,47,14,Menu.PlayerColor[j]);
            c.Text((j+1) + "P",x-56,y,20,Ink);
            c.Text(p.Record.Alias + (mine ? " · 我" : ""),x+23,y-10,17,Ink,0,255,99);
            string act = j == 0 ? "店长" : ready ? "就绪" : here ? "上台" : p.Loaded ? "搬货" : "逛街";
            string status = (b.Live || b.Result) && (here || b.Scores[j] != 0) ? b.ProgressAt(j) + " 拍" : Menu.Duties[p.Duty];
            c.Text(status + " · " + act,x+24,y+13,14,ready ? Deep : Subtle,0,255,103);
            if (mine && c.Tap(x-86,y-28,172,59)) CycleDuty();
            if (p.Gesture is PoseKind.None or PoseKind.Left or PoseKind.Right or PoseKind.Wave or PoseKind.Somersault) continue;
            string cheer = p.Gesture == PoseKind.Foam ? "奶盖上头！" : p.Gesture == PoseKind.Duet ? "合拍！" : "再来！";
            float sy = 292 + 8*M.Sin(9*t+j);
            c.Panel(x-60,sy,120,36,16,p.Gesture==PoseKind.Foam ? Paper : Gold,Ink,2,2);
            c.Text(cheer,x,sy+17,17);
        }
    }
    Keys Busk()
    {
        scene.Bandstand(s,me);
        if (LetterIndex >= 0) { Album(); return new Keys { OnStage = true }; }
        int zone = s.Chapter;
        var b = s.Street;
        Keys key = PoseCommand();
        c.Panel(24,22,367,82,24);
        c.Icon(TownIcon[zone],73,64,58);
        c.Text(Voyage.Places[zone] + "  ·  街角合奏",118,47,23,Ink,-1);
        c.Text("第 " + s.CurrentDay + " 天   /   " + Songs[zone],119,80,17,Deep,-1);
        if (Multi)
        {
            c.Panel(405,22,410,82,24);
            c.Text(room.CloudFailed ? "已断开" : room.Pin=="" ? "正在开房" : "房间码  " + room.Pin,429,48,20,Ink,-1,255,194);
            c.Text((room.Cloud ? "腾讯云" : room.Relayed ? "中继" : "局域网") + "    " + s.Count + " / 4   ·   就绪 " + M.Count(room.Ready),429,79,16,Deep,-1);
            InviteButton(649,39,146);
        }
        else
        {
            c.Panel(405,22,370,82,24);
            c.Icon(38,454,61,54);
            c.Text("最佳 " + shop.ConcertBest(zone) + "/8   ·   同拍 " + shop.ConcertBest(zone,true) + "/8",499,46,20,Ink,-1);
            c.Text("点自己的工牌可以换主岗",500,78,17,Deep,-1);
        }
        if (c.Button("街坊来信  B",838,34,191,58,Paper,20,40) || f.Album)
            LetterIndex = zone;
        if (c.Button("逛广场",1043,34,154,58,Cream,21,5) || f.Cancel || f.Right)
        {
            StreetReset();
            return default;
        }
        if (c.Circle(8,1250,62,54)) overlay = 1;
        if (c.Circle(Muted ? 12 : 11,1318,62,54)) ToggleSound();
        if (c.Circle(17,1386,62,54))
        {
            if (Multi) overlay = 5;
            else Home();
            return default;
        }
        BandNames();
        if (!b.Live)
        {
            for (int i=0;i<4;i++)
            {
                var pos=c.Cam.Screen((i-1.5f)*4.42f,1.37f,3.18f);
                if (!f.Over(pos.X-69,pos.Y-69,138,138)) continue;
                int which=Scene.Neighbour(zone,i);
                bool go= c.Tap(pos.X-69,pos.Y-69,138,138);
                string tip=which<4 ? FromShop[which]+"的信" : which==4 ? "去经营广场" : "翻开街坊来信";
                c.Panel(pos.X-96,pos.Y+68,192,37,16,Paper,Ink,2,3);
                c.Text(tip,pos.X,pos.Y+86,17,Deep);
                if (!go) break;
                if (which==4) { StreetReset(); return default; }
                LetterIndex=which<4?which:zone;
                break;
            }
        }
        c.Panel(25,640,1390,143,28);
        c.Text(b.Live ? "合奏中" : b.Result ? b.Record ? "新纪录！" : "演出结束" : "开店前热身",56,675,24,Ink,-1);
        c.Text(b.Total + " / 8 拍   ·   同拍 " + b.Pairs,56,714,19,Deep,-1);
        for (int i = 0; i < 8; i++)
        {
            int n = M.Count(b.PlayersOn(i));
            float x = 68+i*26;
            c.Round(x-10,740,20,20,10,n>1 ? Gold : n>0 ? Teal : 0xDEC9AD);
            if (n>1) c.Icon(2,x,749,21);
        }
        c.Box(292,666,2,90,0xECD5BA);
        if (b.Live)
        {
            int bar = b.Bar, pattern = b.Pattern(bar);
            float frac = b.Progress - bar;
            string how = b.Playing ? "第 " + (bar+1) + " / 4 小节    " + Tempo.Names[pattern] + "    白线进入金色区，各按一次 R" :
                b.Time < StreetSession.Lead ? "准备  ·  " + (b.Time < StreetSession.Lead / 2 ? "2" : "1") + "    听鼓点，每小节按两次 R" : "尾声    听听伙伴的最后一拍";
            c.Text(how,330,679,19,Deep,-1,255,552);
            Timeline(335,732,520,frac,pattern,b.Scores[me]>>(2*bar),b.Spent[me]>>(2*bar),moving:b.Playing);
            if (b.Playing)
            {
                int click = bar*2 + (frac >= Tempo.At(pattern,1) ? 1 : frac >= Tempo.At(pattern,0) ? 0 : -1);
                if (click > lastClick) { lastClick = click; Play(Sound.Rim); }
            }
            bool hot = b.Playing && Tempo.Good(pattern,frac);
            c.Panel(895,670,190,78,22,hot ? Gold : Cream,Ink,3,4);
            c.Text(hot ? "R  摇！" : "R  摇壶",990,709,26,Ink);
            if (BeatPad(319,652,775,119,b.Playing)) key.Play(TapKind.Rehearse,b.Serial,b.Time);
        }
        else
        {
            lastClick = -1;
            string title = !b.Result ? "来一段八拍合奏？" :
                b.Total == 8 ? "全中！街坊们听得正起劲" : b.Total >= StreetSession.Target ? "盖上街角邮戳！" : "慢一点，看准金色区再按";
            c.Text(title,328,684,24,Ink,-1,255,415);
            c.Text(b.Gift ? "开店茶气 +1 已备好   ·   再演一次可刷新纪录" :
                "看白线进金色区，按 R 或点击   ·   合计 6 拍送 1 茶气",329,730,18,Deep,-1,255,430);
            if (c.Button("P  合影",781,670,136,78,Cream,21) || f.Portrait) InPortrait=true;
            if (c.Button(b.Result ? "R  再来" : "R  开演",930,670,161,78,Gold,23) || f.Beat)
                key.Play(TapKind.CountIn,b.Serial,0);
        }
        c.Box(1114,666,2,90,0xECD5BA);
        if (Owner)
        {
            if (c.Button("去店门",1145,661,238,59,Teal,22,13) || f.Enter)
            {
                StreetReset();
                Navigate(Plaza.Gate);
                return default;
            }
            c.Text(b.Live ? "可以随时回广场采购" : "按 1 - 4 一起摆姿势",1264,749,16,Subtle);
        }
        else
        {
            if (c.Button(room.ClientReady ? "T  已准备" : "T  我准备好了",1145,661,238,59,room.ClientReady ? Gold : Teal,22,15) || f.Ready)
                room.ClientReady = !room.ClientReady;
            c.Text(room.ClientReady ? "等店长开门，随时能加入" : "店长负责开门和存档",1264,749,16,Subtle);
        }
        return key;
    }
}
