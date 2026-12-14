using System;
using static Boba.Canvas;
namespace Boba;

public sealed partial class WorldApp
{
    int chimeId = -1, chimeSide;
    bool TempoPad(Worker p, ref Keys key)
    {
        int from = s.ToCatch(me);
        bool catching = from >= 0 && !p.Loaded && !p.Cup.Full && p.Slip <= 0;
        bool mixing = p.Shaking && p.Cup.Full && !p.Cup.Sealed && !s.Broken;
        int helper = !mixing && !catching && !s.Broken ? s.ToHelp(me) : -1;
        if (!catching && !mixing && helper < 0) return false;
        int serial, marks, tried, pattern;
        float fraction;
        string label, hint;
        TapKind action;
        if (catching)
        {
            ref Toss flight = ref s.Throws[from];
            serial = flight.Serial;
            marks = tried = pattern = 0;
            fraction = 1 - flight.Remaining / flight.Duration;
            label = (from + 1) + "P  抛来一杯";
            hint = "踩中旋转接杯 +2元";
            action = TapKind.Catch;
        }
        else
        {
            Worker who = mixing ? p : s.Team[helper];
            serial = who.MixId;
            marks = who.Cup.Notes;
            tried = who.Cup.Tried;
            pattern = who.Cup.Pattern;
            fraction = who.Cup.Progress;
            label = mixing ? "摇茶  ·  " + Tempo.Names[pattern] : "给 " + (helper + 1) + "P 打拍子";
            hint = mixing ? "两次命中提前封杯" : "空手合拍 +1元";
            // A helper has a separate attempt even if the mixer has already played.
            if (!mixing) tried = marks = 0;
            action = mixing ? TapKind.Mix : TapKind.Support;
        }
        if (chimeId != serial) { chimeId=serial; chimeSide=0; }
        int current = Tempo.Nearest(pattern,fraction);
        bool spent = !catching && (tried & 1<<current) != 0;
        bool hit = catching ? Tempo.CatchGood(fraction) : Tempo.Good(pattern,fraction) && !spent;
        if (!catching && fraction >= Tempo.At(pattern,current) && (chimeSide & 1<<current)==0)
        {
            chimeSide |= 1<<current;
            if (!spent) Play(Sound.Rim);
        }
        c.Panel(258,662,924,69,20,Paper,Ink,3,4);
        c.Text(label,283,682,19,Deep,-1,255,186);
        c.Text(hint,283,711,15,Subtle,-1,255,185);
        Timeline(479,697,456,fraction,pattern,marks,tried,catching);
        bool over = f.Over(258,662,924,69);
        c.Panel(957,673,208,47,15,hit ? Gold : over ? Cream : 0xFFECC5,Ink,2,hit?2:4);
        c.Text(catching ? "R  旋转接杯" : hit ? "R  现在！" : spent ? current == 0 ? "等下一拍" : "等待封杯" : "金色区按 R",1061,696,19,spent?Subtle:Ink);
        if (BeatPad(258,662,924,69,true) && !spent)
            key.Play(action,serial,fraction,Math.Max(0,helper));
        return true;
    }
    void ShowReport()
    {
        int foam = 0;
        foreach (Worker p in s.Team) foam += p.Foams;
        c.Round(319,389,802,32,12,0xF7E7CF);
        if (s.ShowTips + foam > 0)
            c.Text("双拍封杯 " + s.PerfectServed + "       合拍 " + s.DuetServed + "       旋转接杯 " + s.FlipServed +
                "       奶盖上头 " + foam + " 次       已计入小费 +" + s.ShowTips + " 元",720,404,16,Deep,0,255,767);
        else c.Text("摇茶时等白线进入金色区，按两次 R 提前封杯。只用原来的操作也能做好。",720,404,16,Subtle);
    }
}
