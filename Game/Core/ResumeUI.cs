using System;
using System.IO;
using static Boba.Canvas;

namespace Boba;

public sealed partial class WorldApp
{
    FileStream lease;
    float nextCheckpoint;
    int ownerCard;
    void ReleaseShop()
    {
        lease?.Dispose();
        lease = null;
    }
    bool TakeShop()
    {
        if (demo) return true;
        try
        {
            // Joining somebody else's room never acquires a shop or writes a save.
            ReleaseShop();
            var open = Storage.Lease();
            try { Fresh(); }
            catch { open.Dispose(); throw; }
            lease = open;
            var resumed = Storage.RestoreSession();
            if (resumed == null) return true;
            if (resumed.Team[0].Id != s.Team[0].Id)
            {
                ownerCard = resumed.OriginalCard;
                overlay = 6;
                return false;
            }
            s = resumed;
            s.Persist = Save;
            s.Play = Broadcast;
            s.Team[0].Record.Name = room.Alias;
            room.RestoreHost(s);
            nextCheckpoint = t + 7;
            return true;
        }
        catch (Exception)
        {
            ReleaseShop();
            Toast("店铺正在使用或无法写入，请换一家店铺");
            return false;
        }
    }
    void PendingCard()
    {
        c.Panel(376, 213, 688, 378, 31);
        if (overlay == 6)
        {
            c.Text("这家店还在营业", 720, 278, 32);
            c.Text("上次的店长使用工牌 " + ownerCard + "，请用原工牌接着营业。", 720, 337, 20, Deep);
            if (c.Button("返回", 419, 388, 186, 58, Cream, 22, 17) || f.Cancel)
            { overlay = 0; ReleaseShop(); }
            if (c.Button("去选工牌 " + ownerCard, 625, 388, 397, 58, Gold, 22, 29))
            {
                overlay = 0;
                ReleaseShop();
                Profiles();
                profileCard = ownerCard;
                profileAlias = Storage.AliasFor(profileCard);
            }
            if (c.Button("原工牌已丢失，回到开门前", 493, 481, 454, 50, Paper, 18))
                overlay = 7;
        }
        else
        {
            c.Text("放弃本次未结算的营业？", 720, 282, 30);
            c.Text("本局的收入与经验将丢失。之前的店铺与履历仍然保留。", 720, 359, 19, Subtle);
            if (c.Button("取消", 437, 435, 236, 61, Cream, 22) || f.Cancel) overlay = 6;
            if (c.Button("回到开门前", 698, 435, 308, 61, Coral, 22))
            {
                Storage.RetireSession();
                ReleaseShop();
                page = overlay = 0;
                Toast(Storage.HasSession ? "暂存移除失败" : "已回到开门前");
            }
        }
    }
    void Autosave()
    {
        if (demo || !Owner || page != 2 || s.Stage != Stage.Open || s.Suspended || t < nextCheckpoint) return;
        if (!Storage.Checkpoint(s)) Toast(Storage.Warning);
        nextCheckpoint = t + 7;
    }
    void LeaveAndKeep()
    {
        if (!demo && Owner && s.Stage == Stage.Open && !Storage.Checkpoint(s))
        {
            Toast(Storage.Warning);
            return;
        }
        Home();
    }
    void ResumeDesk()
    {
        c.Box(-2000,-2000,5440,4810,Ink,117);
        c.Panel(289, 88, 862, 630, 35);
        c.Icon(29, 364, 159, 58);
        c.Text("接着营业", 410, 159, 34, Ink, -1);
        c.Text("第 " + s.StartDay + " 天  ·  " + Menu.Area(s.StartDay), 1094, 159, 23, Deep, 1, 255, 414);
        c.Round(342, 211, 756, 95, 20, 0xD6F1DE);
        c.Text("还剩 " + (int)Math.Ceiling(s.Time) + " 秒", 477, 257, 27, Deep);
        c.Text("营业额  " + s.Gross + " / " + s.Goal, 720, 257, 24);
        c.Text(s.Boss ? "验收 " + s.BossStep + " / 3" : "已出 " + s.Served + " 杯", 972, 257, 23);
        for (int j = 0; j < 4; j++)
        {
            var a = s.Team[j];
            float x = 342 + 191 * j;
            c.Round(x, 331, 183, 105, 17, a.Online ? Menu.PlayerColor[j] : 0xEFE3CD);
            c.Text(a.Participated ? (j+1) + "P  " + a.Record.Alias : "空位", x + 91, 365, 20);
            c.Text(!a.Participated ? "未出勤" : a.Online ? j == 0 ? "店长" : "已归队" : "待归队", x + 91, 402, 18, Ink);
        }
        if (Multi)
        {
            string addressLabel = room.Cloud ? "腾讯云" : room.Address;
            c.Text(addressLabel + "   " + (room.CloudFailed ? "已断开" : room.Pin == "" ? "开房中" : room.Pin), 348, 485, 22, Ink, -1, 255, 528);
            InviteButton(895, 461, 196);
        }
        else c.Text("想等伙伴一起玩？返回主页选腾讯云开房，使用同一家店。", 720, 485, 19, Deep);
        c.Text(Owner ? "等人时不计时。开始后缺席的伙伴仍可重连，货箱会退回后仓。" :
                "等待店长继续营业，手里的货箱和饮品都在。", 720, 555, 18, Subtle);
        if (c.Button(Owner ? "暂存离开" : "离开房间", 361, 608, 283, 62, Cream, 21, 17) || f.Cancel)
        {
            LeaveAndKeep();
            return;
        }
        if (c.Button(Owner ? "开始计时" : "等待店长", 672, 608, 405, 62, Gold, 24, 13, Owner) || Owner && f.Enter)
        {
            s.ResumeService();
            Array.Clear(room.Inputs);
            nextCheckpoint = t;
            opening = 1.2f;
        }
    }
}
