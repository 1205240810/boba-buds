using System;
using Boba;
static class TestSupply
{
    public static void PurchaseAll(Shop shop, Purchase plan)
    {
        var s = new Shift(shop);
        var keys = new Keys[4];
        var p = s.Team[0];
        for (int k = 0; k < shop.Inputs; k++)
        for (int j = 0; j < plan.Packs[k]; j++)
        {
            WalkTo(s, keys, Plaza.Vendor);
            keys[0] = new Keys { Cargo = k + 1 };
            s.Tick(1f / 60, keys);
            if (p.Cargo != k) throw new Exception("Cannot pick " + k);
            WalkTo(s, keys, Plaza.Dock);
            if (p.Loaded || shop.Pending[k] != 0) throw new Exception("Bad invoice");
        }
    }
    public static void WalkTo(Shift s, Keys[] keys, int k, int j = 0)
    {
        var p = s.Team[j];
        keys[j] = new Keys { Walk = true, Station = k };
        int left = 480;
        do { s.Tick(1f / 60, keys); } while (p.Walking && --left > 0 && s.Stage != Stage.Report);
        if (left <= 0) throw new Exception($"Day {s.CurrentDay} stuck {k} at {p.X},{p.Y}");
    }
}
