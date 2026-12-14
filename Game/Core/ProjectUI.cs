using System;
using static Boba.Canvas;
namespace Boba;

public sealed partial class WorldApp
{
    void District()
    {
        scene.Market(s, me, .016f);
        c.Box(-2000, -2000, 5440, 4810, Ink, 116);
        c.Panel(138, 41, 1164, 727, 34);
        c.Icon(38, 201, 101, 56);
        c.Text("街坊共建", 254, 101, 31, Ink, -1);
        c.Text("新设施留在当地，经营加成带去下一站。", 453, 102, 19, Subtle, -1);
        Coin(930, 101, shop.Cash, 22);
        if (c.Button("回广场", 1085, 73, 162, 54, Cream, 20, 17) || f.Cancel) { CloseJournal(); return; }
        for (int i = 0; i < 4; i++)
        {
            int count = 0;
            for (int k = 0; k < 3; k++) if (shop.Built(i * 3 + k)) count++;
            if (c.Button(Voyage.Places[i] + "   " + count + " / 3", 186 + i * 270, 155, 255, 49,
                district == i ? Gold : Paper, 19, new[] { 6,35,36,43 }[i]))
                district = i;
        }
        for (int j = 0; j < 3; j++)
        {
            int index = district * 3 + j;
            var work = Project.Catalog[index];
            float y = 231 + 136 * j;
            int mat = work.Ingredient;
            bool done = shop.Built(index), current = shop.Contract == index, locked = shop.Progress < work.Day;
            c.Round(183, y, 1072, 121, 20, done ? 0xD3F0DF : current ? 0xFFE29D : 0xF7E6CB);
            c.Icon(20 + mat, 237, y + 57, 57);
            c.Text(work.Name, 289, y + 28, 22, Ink, -1);
            c.Text("需要" + Menu.Ingredients[mat] + "一箱", 490, y + 29, 17, Subtle, -1);
            c.Text(Voyage.Faces[district] + "   " + work.Request, 289, y + 62, 17, Subtle, -1, 255, 683);
            c.Text(work.Benefit, 289, y + 93, 18, Deep, -1);
            string label = done ? "已建成" : current ? "去取货" : locked ? "第 " + work.Day + " 天" :
                shop.Contract >= 0 ? "先完成委托" : !Owner ? "等待店长" : "签约 " + work.Fee + " 元";
            if (c.Button(label, 991, y + 33, 237, 54, done ? Teal : Gold, 19, done ? 15 : current ? 5 : locked ? 10 : 1,
                  current || Owner && shop.CanBuild(index)))
            {
                if (!current && shop.Commission(index))
                {
                    Save();
                    Play(Sound.Cheer);
                }
                Navigate(Plaza.Vendor);
                return;
            }
        }
        c.Round(184, 653, 1070, 76, 19, 0xF1E1C9);
        c.Text(shop.WorkOrder == null ? "店长支付建设款，另留一箱采购费。每次可签一项，未完成的委托会随店铺保存。" :
            "进行中   " + shop.WorkOrder.Name + "   ·   任一伙伴可从集市搬一箱" + Menu.Ingredients[shop.WorkOrder.Ingredient] + "到街坊处交工。", 720, 690, 19, Deep);
    }
}
