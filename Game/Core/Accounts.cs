using System;
using System.Collections.Generic;
using System.IO;
namespace Boba;

public sealed class Closing
{
    public int Day, Target, Gross, Tips, Bonus, Stock, Work, Emergency, Gifts, Cups, Rating, Support, EndCash;
    public int Receipts => Gross + Tips + Bonus;
    public int Net => Receipts + Support - Stock - Work - Emergency;
    public void Write(BinaryWriter w)
    {
        foreach (int n in new[] { Day, Target, Gross, Tips, Bonus, Stock, Work, Emergency, Gifts, Cups, Rating, Support, EndCash })
            w.Write(n);
    }
    public static Closing Read(BinaryReader r)
    {
        var b = new Closing
        {
            Day = r.ReadInt32(),
            Target = r.ReadInt32(),
            Gross = r.ReadInt32(),
            Tips = r.ReadInt32(),
            Bonus = r.ReadInt32(),
            Stock = r.ReadInt32(),
            Work = r.ReadInt32(),
            Emergency = r.ReadInt32(),
            Gifts = r.ReadInt32(),
            Cups = r.ReadInt32(),
            Rating = r.ReadInt32(),
            Support = r.ReadInt32(),
            EndCash = r.ReadInt32()
        };
        if (b.Day < 1 || b.Day > 100000 || b.Rating < 0 || b.Rating > 3)
            throw new InvalidDataException();
        return b;
    }
}
public sealed class Purchase
{
    public readonly int[] Packs = new int[6];
    public int Cost, Count;
}
public sealed partial class Shop
{
    public int Purchases, Investments;
    public readonly List<Closing> Diary = new();
    public void CloseBooks(Shift s)
    {
        if (Diary.Count >= 7)
            Diary.RemoveAt(0);
        Diary.Add(new Closing
        {
            Day = s.StartDay,
            Target = s.Goal,
            Gross = s.Gross,
            Tips = s.Tips,
            Bonus = s.Bonus,
            Stock = Purchases,
            Work = Investments,
            Emergency = s.Expenses,
            Gifts = s.StockBonus,
            Cups = s.Served,
            Rating = s.DayStars,
            Support = Cash - (s.DayStartCash + s.Income),
            EndCash = Cash
        });
        Purchases = Investments = 0;
    }
    public void WriteBooks(BinaryWriter w)
    {
        w.Write(Purchases);
        w.Write(Investments);
        w.Write((byte)Diary.Count);
        foreach (var row in Diary)
            row.Write(w);
    }
    public void ReadBooks(BinaryReader r)
    {
        Purchases = r.ReadInt32();
        Investments = r.ReadInt32();
        int count = r.ReadByte();
        if (count > 7 || Purchases < 0 || Investments < 0)
            throw new InvalidDataException();
        for (int j = 0; j < count; j++)
            Diary.Add(Closing.Read(r));
    }
    // Price the basket using the exact mastery threshold at the time each pack is bought.
    public Purchase Recommend(int target)
    {
        var basket = new Purchase();
        int salesWeight = 0;
        int[] weights = new int[6];
        for (int j = 0; j < Recipes; j++)
        {
            int freq = Demand(j);
            salesWeight += freq * Prices[j];
            for (int k = 0; k < Inputs; k++)
            if (Menu.Drinks[j].Uses(k))
                weights[k] += freq;
        }
        int xp = XP[3], rank = Rank(3);
        for (int i = 0; i < Inputs; i++)
        {
            int want = Math.Max(3, (int)Math.Ceiling(1.24 * target * weights[i] / Math.Max(1, salesWeight)) + 2);
            int packs = Math.Max(0, (want - Total(i) + 5) / 6);
            basket.Packs[i] = Math.Min((99 - Total(i)) / 6, packs);
            for (int j = 0; j < basket.Packs[i]; j++)
            {
                basket.Cost += UnitPrice(i, rank);
                basket.Count++;
                xp++;
                if (rank < 5 && xp >= Menu.Tiers[rank + 1])
                    rank++;
            }
        }
        return basket;
    }
    int UnitPrice(int i, int rank) => Math.Max(3, Menu.Cost[i] * 6 + ((Day * 13 + i * 7) % 4) - rank - (Built(0) ? 1 : 0));
}
