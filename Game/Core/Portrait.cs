using System;
using static Boba.Canvas;
namespace Boba;

public sealed partial class WorldApp
{
    public bool InPortrait { get; private set; }
    public bool PrintRequested { get; private set; }
    bool proof;
    float printedUntil;
    bool printOK;
    public void PrintFinished(bool ok)
    {
        printOK=ok;
        printedUntil=t+5;
        if (ok) Play(Sound.Stamp);
    }
    Keys PoseCommand()
    {
        Keys key=new() { OnStage=true };
        if (!s.Street.Live && f.Ping is >=0 and <4)
            key.Play(TapKind.Pose,s.Street.Serial,0,f.Ping);
        return key;
    }
    static (string title,string act) Headline(Worker p)
    {
        if (p.Foams>=2 || p.Foams>0 && p.Hits==0) return ("奶盖发型师","奶盖上头 " + p.Foams + " 次");
        if (p.Flips>0) return ("空中接力王","旋转接杯 " + p.Flips + " 次");
        if (p.Hits>=2) return ("人形节拍器","踩中 " + p.Hits + " 拍");
        if (p.Refills>0 && p.Refills*2>=p.Received) return ("移动小仓库","送到料机 " + p.Refills + " 箱");
        if (p.Doubles>0 && p.Doubles*2>=p.Received) return ("气氛担当","帮忙合拍 " + p.Doubles + " 次");
        if (p.Received>0 && p.Received>=p.Made && p.Received>=p.Served) return ("金牌掌柜","收银接单 " + p.Received + " 笔");
        if (p.Served>0 && p.Served>=p.Made) return ("飞毛腿","出餐 " + p.Served + " 杯");
        if (p.Made>0) return ("摇壶高手","摇匀 " + p.Made + " 杯");
        if (p.Helped>0) return ("万能搭子","搭把手 " + p.Helped + " 次");
        if (p.Hits>0) return ("踩拍新星","踩中 " + p.Hits + " 拍");
        return ("街角合伙人","主岗  ·  " + Menu.Duties[p.Duty]);
    }
    Keys Portrait()
    {
        bool shift=s.Stage==Stage.Report;
        bool canPose=!shift && !s.Street.Live;
        Keys key=shift ? default : PoseCommand();
        scene.Bandstand(s,me);
        // The clean print never draws network controls, invitation codes, chat
        // notifications or real-world paths. Only the person clicking saves it.
        bool back=f.Portrait || f.Cancel || f.Right;
        PrintRequested=f.Shutter || f.Click && f.Over(1124,721,274,55);
        bool printing=PrintRequested || proof;
        int zone=s.Chapter, accent=TownInk[zone];
        c.Box(0,0,1440,10,Paper);
        c.Box(0,800,1440,10,Paper);
        c.Box(0,10,10,790,Paper);
        c.Box(1430,10,10,790,Paper);
        c.Panel(39,34,367,71,22,Paper,Ink,3,5);
        c.Icon(TownIcon[zone],82,69,52);
        c.Text("摇摇茶社",124,57,24,accent,-1);
        c.Text(Voyage.Places[zone] + "    /    第 " + s.CurrentDay + " 天",125,85,16,Ink,-1);
        c.Text(shift ? "打烊" : "开店前",378,68,20,Deep,1);
        string stats=shift ? "营业额 " + s.Gross + " 元    ·    接力 " + s.Together + " 杯    ·    表演小费 +" + s.ShowTips :
            s.Street.Result ? "街角合奏    ·    命中 " + s.Street.Total + " 拍    ·    同拍 " + s.Street.Pairs + " 次" :
            "当班合伙人 " + Scene.PhotoCount(s) + " 位     ·     " + Songs[zone];
        c.Panel(957,34,444,71,22,Paper,Ink,3,5);
        c.Text(stats,1178,69,20,Ink,0,255,409);
        for (int j=0;j<4;j++)
        {
            if (!Scene.InPhoto(s,j)) continue;
            var p=s.Team[j];
            float x=c.Cam.Screen(Scene.MusicianX(s,j),-1.266f,.229f).X;
            float y=582;
            var (title,act)=Headline(p);
            if (!shift)
            {
                title=Menu.Duties[p.Duty] + "  ·  " + (j==0 ? "店长" : "店员");
                act=s.Street.Result ? "合奏 " + s.Street.ProgressAt(j) + " 拍" : "出勤 " + p.Record.Shifts + " 天";
            }
            c.Panel(x-89,y,178,105,18,Paper,Ink,3,4);
            c.Round(x-82,y+7,164,30,11,Menu.PlayerColor[j]);
            c.Text((j+1)+"P   "+p.Record.Alias,x,y+22,18,Ink);
            c.Text(title,x,y+57,20,accent);
            c.Text(act,x,y+85,16,Deep);
            c.Icon(2,x-78,y+8,26);
        }
        c.Round(10,712,1420,88,0,Paper);
        c.Box(10,712,1420,3,0xE4BE83);
        if (printing)
        {
            c.Text("BOBA    BUDS      /      0" + (zone+1),52,755,20,accent,-1);
            c.Text(shift ? s.Win ? "打烊啦，明天见！" : "明天，再摇一杯。" : "下一杯，一起摇！",720,753,29,Ink);
            c.Text(FromShop[zone]+"   ·   街坊留影",1382,754,17,Subtle,1);
        }
        else
        {
            if (c.Button(shift ? "返回结算" : "回舞台",42,721,201,55,Cream,20,17)) back=true;
            string tip=printedUntil>t ? printOK ? "已保存到本机   %LOCALAPPDATA%\\BobaBuds\\Photos" : "保存失败，请检查磁盘空间和写入权限" :
                canPose ? "1 挥手      2 欢呼      3 转身      4 奶盖上头      ·      伙伴也能看到" :
                shift ? "称号来自今天的表现    ·    只保存到自己的电脑" : "演出进行中    ·    按 P 回舞台";
            c.Text(tip,680,750,19,Deep,0,255,832);
            c.Button("F8  保存合影",1124,721,274,55,Gold,21,26);
        }
        if (back && !printing) InPortrait=false;
        return key;
    }
}
