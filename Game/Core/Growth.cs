using System;
using System.Collections.Generic;
using System.Linq;
using static Boba.Canvas;

namespace Boba;

// Read the same progression thresholds the shops actually enforce. Unreleased
// content can be previewed, but a route only starts from an accessible place.
public static class Growth
{
    public sealed record Entry(string Text, int Stand);
    public static readonly Entry[][] Days = Enumerable.Range(1,Voyage.Total).Select(Features).ToArray();
    static Entry[] Features(int day)
    {
        var result = new List<Entry>();
        void Add(string text, int stand) => result.Add(new Entry(text,stand));
        if (day == 1) Add("集市采购与手工送货",Plaza.Vendor);
        if (day > 1 && Voyage.Local(day)==1)
            Add(Voyage.ShortNames[Voyage.Zone(day)-1] + "托管与分红", Plaza.Branch);
        if (day > Voyage.Length && Voyage.Local(day)==9)
            Add(Voyage.ShortNames[Voyage.Zone(day)-1] + "三级培训", Plaza.Branch);
        if (day == 6) Add("回礼摊与个人装扮", Plaza.Gifts);
        if (day == 2) Add("调整价格和人气", Plaza.Price);
        foreach (var project in Project.Catalog)
            if (project.Day==day) Add("街坊 · " + project.Name, Plaza.Works);
        for (int j = 0; j < Menu.Decor.Length; j++)
            if (Menu.Unlock[j]==day) Add((j>=4 ? "扩建 · " : "装修 · ")+Menu.Decor[j], Plaza.Decor);
        for (int j = 0; j < Shop.ToolName.Length; j++)
        for (int k = 0; k < 3; k++)
            if (Shop.ToolStart[j,k]==day) Add(Shop.ToolName[j] + " " + (k+1) + " 级", Plaza.Tools);
        foreach (var r in Menu.Drinks)
            if (r.Day==day) Add("新茶 · "+r.Name, Plaza.Price);
        string change = day switch
        {
            3 => "双杯约定", 4 => "交接杯加价", 5 => "冲刺扫珍珠", 7 => "房东金签",
            13 => "冰槽与冰签", 15 => "渡轮窗口", 17 => "电箱抢修", 19 => "乐队双倍时段",
            25 => "行李传送带", 27 => "特快月台", 29 => "到站货车", 31 => "保温杯套",
            37 => "花印工位", 39 => "烟花加价", 41 => "雷雨巡游", 46 => "三幕轮换", _ => ""
        };
        if (change.Length != 0) Add(change,Plaza.Gate);
        if (Voyage.Get(day).Boss) Add("信物 · " + Voyage.Prizes[Voyage.Zone(day)],Plaza.Gate);
        if (result.Count == 0) Add("挑战 · " + Voyage.Get(day).Stamp,Plaza.Gate);
        return result.ToArray();
    }
    public static string News(int day) => day is <1 or >Voyage.Total ? "周游再出发" :
        string.Join("   /   ", Days[day-1].Take(2).Select(e=>e.Text));
    public static bool Fresh(Shop shop, int stand)
    {
        if (shop.Day != shop.Progress || shop.Day < 2 || shop.Day > Voyage.Total || stand == Plaza.Gate) return false;
        foreach (var e in Days[shop.Day - 1]) if (e.Stand==stand) return true;
        return false;
    }
}

public sealed partial class WorldApp
{
    int agendaDay;
    void OpenCalendar()
    {
        Launch(10);
        agendaDay = Math.Min(Voyage.Total,shop.Day);
        selected = Voyage.Zone(agendaDay);
    }
    void Calendar()
    {
        int bossDay = (selected+1)*Voyage.Length;
        bool collected = shop.Medals[bossDay-1] > 0;
        scene.StoryStage(shop, selected, -1, collected);
        c.Round(39, 38, 594, 69, 23, Ink, 223);
        c.Icon(collected ? 2 : 28, 84, 73, 44);
        c.Text(Voyage.BossNames[selected] + "   ·   " + Voyage.Prizes[selected], 123, 72, 23, Gold, -1);
        c.Text(collected ? "已收藏" : "第 " + bossDay + " 天", 604, 73, 18, Paper, 1);
        c.Panel(39, 463, 597, 312, 25);
        var ep = Voyage.Get(agendaDay);
        bool opened = shop.Progress >= agendaDay;
        int star = shop.Medals[agendaDay - 1];
        c.Text("第 " + agendaDay + " 天   " + ep.Name, 71, 510, 25, Ink, -1);
        for (int i=0;i<3;i++) c.Icon(star>i ? 2 : 28,490+42*i,508,38);
        c.Text(ep.Story, 71, 562, 18, Deep, -1, 255, 534);
        var entries = Growth.Days[agendaDay-1];
        c.Text("解锁与挑战", 69, 616, 18, Subtle,-1);
        c.Text(string.Join("   /   ", entries.Select(e=>e.Text)), 69, 656, 18, Ink, -1, 255, 536);
        int dest = entries[0].Stand;
        if (agendaDay==1 && dest==Plaza.Price) dest=Plaza.Vendor;
        if (c.Button(opened ? "走去" + Plaza.Signs[dest] : "通过第 " + (agendaDay-1)+" 天后开放",65,692,537,54,Gold,21,opened ? 13 : 10, opened))
            Navigate(dest);
        c.Panel(669, 32, 740, 743, 30);
        c.Icon(29, 732, 87, 48);
        c.Text("成长日历", 778, 87, 30, Ink, -1);
        c.Text("店铺第 " + shop.Progress + " 天", 1197, 87, 18, Deep, 1);
        if (c.Button("回广场", 1225, 63, 151, 49, Cream, 19, 17) || f.Cancel) { CloseJournal(); return; }
        for(int j=0;j<4;j++)
        {
            float x = 697+j*172;
            if (c.Button(Voyage.Places[j],x,142,158,47,j==selected?Gold:Cream,19))
            {
                selected=j;
                agendaDay = M.Limit(shop.Progress, j*Voyage.Length+1, (j+1)*Voyage.Length);
            }
        }
        for (int n = 0; n < Voyage.Length; n++)
        {
            int d = selected*Voyage.Length+n+1;
            bool ready = d <= shop.Progress, viewing = d == agendaDay;
            float x = 697+344*(n%2), y = 209+84*(n/2);
            c.Panel(x,y,330,74,15,viewing?0xD0F0DF:ready?0xFFEDCF:0xECE1D3,viewing?Deep:ready?0xEDCE9E:0xE5D7C5,2,viewing?3:1);
            c.Round(x+11,y+11,53,52,14,viewing?Teal:!ready?0xDED2C3:Gold);
            c.Text(d.ToString("00"),x+37,y+37,22,viewing?White:ready?Ink:Subtle);
            c.Text(Voyage.Get(d).Name,x+79,y+22,18,ready?Ink:Subtle,-1);
            c.Text(Growth.Days[d-1][0].Text,x+79,y+51,16,ready?Deep:Subtle,-1,255,234);
            c.Icon(!ready?10:shop.Medals[d-1]>0?15:16,x+298,y+21,24);
            if(c.Tap(x,y,330,74)) agendaDay=d;
        }
        c.Text("选日期看解锁内容，去邮船码头可以重温已通过的关卡。",1039,734,17,Subtle);
    }
}
