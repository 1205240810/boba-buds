using System;
using System.IO;
using static Boba.Canvas;
namespace Boba;
public sealed partial class WorldApp
{
    bool cloud = true;
    int profileSlot, profileCard, profileAlias;
    readonly string[] slots = new string[3], detail = new string[3];
    void Profiles()
    {
        page = 4;
        profileSlot = Storage.Slot;
        profileCard = Storage.Card;
        profileAlias = Storage.Alias;
        for (int i = 0; i < 3; i++)
        {
            if (demo)
            {
                slots[i] = i == 0 ? "花信街角" : "新店铺";
                detail[i] = i == 0 ? "第 1 天" : "还没有开始经营";
            }
            else
            {
                var peek = Storage.Inspect(i + 1);
                slots[i] = peek == null ? "新店铺" : Voyage.Places[Voyage.Zone(peek.Day)];
                detail[i] = peek == null ? "还没有开始经营" :
                    "第 " + peek.Day + " 天   " + peek.Roster.Count + " 位店员   " + peek.MedalsTotal + " 星";
            }
        }
    }
    void ChooseCard()
    {
        c.Box(-2000, -2000, 5440, 4810, Ink, 132);
        c.Panel(217, 57, 1006, 695, 33);
        c.Icon(29, 285, 121, 54);
        c.Text("店铺与工牌", 335, 122, 32, Ink, -1);
        c.Text("开店用本机存档，加入别人时用我的工牌", 1142, 121, 18, Subtle, 1);
        if (c.Circle(9, 1176, 115, 43, Cream) || f.Cancel) { page = 0; return; }
        c.Text("选择店铺", 274, 188, 21, Deep, -1);
        for (int j = 0; j < 3; j++)
        {
            bool chosen = j + 1 == profileSlot;
            float x = 273 + 302 * j;
            c.Panel(x, 222, 288, 119, 21, chosen ? 0xD5F1DD : 0xF6E9D0, chosen ? Deep : Ink, chosen ? 3 : 2, 3);
            c.Icon(chosen ? 15 : 6, x + 37, 262, 38);
            c.Text((j + 1) + "  " + slots[j], x + 76, 262, 22, Ink, -1);
            c.Text(detail[j], x + 144, 308, 17, Subtle);
            if (c.Tap(x, 222, 288, 119)) profileSlot = j + 1;
        }
        c.Text("选择工牌", 274, 393, 21, Deep, -1);
        c.Text("昵称可以改，换工牌会切换到另一位店员。", 1167, 393, 18, Subtle, 1);
        for (int i = 0; i < 4; i++)
        {
            if (c.Button("工牌 " + (i + 1), 273 + i * 229, 429, 206, 54, i + 1 == profileCard ? Gold : Cream, 20, i + 1 == profileCard ? 15 : 26))
            {
                profileCard = i + 1;
                profileAlias = demo ? i : Storage.AliasFor(profileCard);
            }
        }
        c.Round(272, 514, 892, 75, 17, 0xF7E4C4);
        c.Text("昵称", 310, 552, 20, Ink, -1);
        if (c.Button("上一个", 437, 528, 162, 45, Paper, 18))
            profileAlias = (profileAlias + Career.Names.Length - 1) % Career.Names.Length;
        c.Text(Career.Names[profileAlias], 720, 552, 27, Deep);
        if (c.Button("下一个", 843, 528, 162, 45, Paper, 18))
            profileAlias = (profileAlias + 1) % Career.Names.Length;
        c.Text("每家店独立记录工牌履历。退出或重连，请使用原来的工牌。", 720, 621, 17, Subtle);
        if (c.Button("使用这家店和工牌", 496, 656, 448, 60, Gold, 23, 15) || f.Enter)
        {
            if (!demo)
            {
                Storage.Pick(profileSlot, profileCard, profileAlias);
                started = Storage.Exists;
                Fresh();
            }
            page = 0;
        }
    }
    void CreateCloud()
    {
        if (!TakeShop()) return;
        if (room.CloudHost())
        {
            page = 2;
            tab = -1;
            if (!demo && !s.Suspended && shop.OpenLetter) Launch(5);
            if (Storage.Warning.Length > 0) Toast(Storage.Warning);
        }
        else { ReleaseShop(); Toast(room.Error); }
    }
}
