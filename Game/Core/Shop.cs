using System;
using System.IO;
using System.Collections.Generic;

namespace Boba
{
    public static class M
    {
        public static float Sin(float a) => (float)Math.Sin(a);
        public static float Cos(float a) => (float)Math.Cos(a);
        public static float Sq(float x) => x * x;
        public static float Len(float x, float y) => (float)Math.Sqrt(x * x + y * y);
        public static float Clamp(float x, float a, float b) => Math.Max(a, Math.Min(x, b));
        public static int Limit(int x, int a, int b) => Math.Max(a, Math.Min(x, b));
        public static float Damp(float a, float b, float k, float dt) => b + (a - b) * (float)Math.Exp(-k * dt);
        public static int Count(int mask)
        {
            int n = 0;
            while (mask > 0)
            {
                n += mask & 1;
                mask >>= 1;
            }
            return n;
        }
    }
    public class Recipe
    {
        public readonly string Name; public readonly int Mask, Price, Day, Color;
        public Recipe(string n, int m, int p, int d, int color)
        {
            Name = n;
            Mask = m;
            Price = p;
            Day = d;
            Color = color;
        }
        public bool Uses(int i) => (Mask & (1 << i)) != 0;
    }
    public static class Menu
    {
        public static readonly string[] Ingredients = { "红茶", "鲜奶", "珍珠", "草莓", "抹茶", "芒果" };
        public static readonly int[] Colors = { 0xC46A37, 0xFFF6DE, 0x744752, 0xF86274, 0x75BB75, 0xFFB52D };
        public static readonly int[] Cost = { 1, 2, 1, 3, 2, 3 };
        public static readonly Recipe[] Drinks ={
        new Recipe("原味奶茶",3,12,1,0xE3A56B),new Recipe("珍珠奶茶",7,15,1,0xBC754B),
        new Recipe("草莓牛乳",10,16,3,0xFF95A1), new Recipe("莓莓红茶",9,14,4,0xF66F65),
        new Recipe("抹茶拿铁",18,16,6,0x93CA7C),new Recipe("珍珠抹茶",22,19,8,0x75B967),
        new Recipe("芒果牛乳",34,17,11,0xFBC447),new Recipe("双果冰茶",41,21,14,0xFF9958),
        new Recipe("草莓抹茶",26,22,17,0xE98698),new Recipe("芒芒珠珠",38,21,20,0xFBB441),
        new Recipe("芒果青沫",50,23,23,0xCADB64),new Recipe("双果奶昔",42,24,26,0xFF906F),
        new Recipe("莓果奶红",11,20,29,0xF58E8E),new Recipe("双茶云顶",19,21,32,0xA8C280),
        new Recipe("粉雪珍珠",14,21,35,0xEE8397),new Recipe("落日奶茶",35,22,38,0xF99A42),
        new Recipe("灯市三色",21,22,41,0x76A665),new Recipe("青芒叠翠",49,23,44,0xBDD665),
        new Recipe("金珠红茶",37,22,46,0xFFB439),new Recipe("四季花信",25,24,48,0xE57B94)};
        public static readonly string[] Duties = { "机动", "收银", "备料", "摇茶", "跑堂" };
        public static readonly string[] Roles = { "收银员", "调茶师", "服务员", "进货员" };
        public static readonly string[] Bonuses = { "客人更有耐心", "摇茶速度提升", "成功送餐加小费", "每包原料打折" };
        public static readonly string[] Animals = { "橘团", "桃桃", "薄荷", "芝麻" };
        public static readonly int[] PlayerColor = { 0xFF944D, 0xF47F9D, 0x35BFAC, 0x8585EB };
        public static readonly string[] Pings = { "快来帮忙！", "我来收银", "我在调茶", "交给我送", "要补货啦", "好耶！" };
        public static string Area(int d) => Voyage.Name(d);
        public static int Find(int mask)
        {
            for (int i = 0; i < Drinks.Length; i++)
            if (Drinks[i].Mask == mask)
                return i;
            return -1;
        }
        public static string Mix(int mask, string sep = " + ")
        {
            string s = "";
            for (int i = 0; i < 6; i++)
            if ((mask & (1 << i)) != 0)
                s += (s == "" ? "" : sep) + Ingredients[i];
            return s;
        }
        public static string Cup(int mask, bool sealedCup)
        {
            if (mask == 0)
                return "空手";
            int r = Find(mask);
            return sealedCup && r >= 0 ? Drinks[r].Name : Mix(mask, "·");
        }
        public static readonly string[] Decor = { "窗边花房", "条纹遮阳棚", "暖光小夜灯", "晴空地砖", "海景露台", "双翼大店" };
        public static readonly int[] DecorCost = { 105, 165, 240, 335, 420, 825 };
        public static readonly string[] Effect = { "每杯小费 +1", "耐心 +4 秒", "迟到也有小费", "移动速度 +8%", "扩宽后厨，增加备餐架", "再次扩建，增加出餐口" };
        public static readonly int[] Unlock = { 2, 4, 7, 9, 6, 18 };
        public static readonly int[] Tiers = { 0, 6, 18, 42, 86, 150 };
        public static readonly string[] Level = { "见习", "熟手", "能手", "专家", "大师", "传奇" };
        public static readonly string[] Stations = { "红茶", "鲜奶", "珍珠", "草莓", "抹茶", "芒果", "收银", "交接台", "出餐", "货架", "摇茶", "摇茶", "备餐架", "快送", "冰槽", "外带", "电箱", "投杯", "取杯" };
        public static readonly float[] SX = { -5, -3, -1, 1, 3, 5, -4.7f, -1.6f, 1.6f, 4.7f, -.91f, .91f, -7.22f, 8.3f };
        public static readonly float[] SY = { 3.26f, 3.26f, 3.26f, 3.26f, 3.26f, 3.26f, -3.15f, -3.15f, -3.15f, -3.15f, .12f, .12f, 0, 0 };
        public const int StationCount = 19;
    }
    public sealed partial class Shop
    {
        public int Day = 1, Cash = 135, Attempts, TotalServed, Stars, BestCombo, Owned, Active;
        public int[] Stock = { 8, 8, 5, 0, 0, 0 }, Prices = new int[Menu.Drinks.Length], XP = new int[4];
        public Shop()
        {
            for (int i = 0; i < Prices.Length; i++)
                Prices[i] = Menu.Drinks[i].Price;
        }
        public bool Has(int i) => (Active & (1 << i)) != 0;
        public bool Bought(int i) => (Owned & (1 << i)) != 0;
        public int Expansion => Has(5) ? 2 : Has(4) ? 1 : 0;
        public int Recipes
        {
            get
            {
                int n = 0;
                foreach (var r in Menu.Drinks)
                if (Day >= r.Day)
                    n++;
                return Math.Max(n, Inherited);
            }
        }
        public int Inputs => Recipes >= 7 ? 6 : Recipes >= 5 ? 5 : Recipes >= 3 ? 4 : 3;
        public int Rank(int skill)
        {
            int n = 0;
            while (n < 5 && XP[skill] >= Menu.Tiers[n + 1])
                n++;
            return n;
        }
        public int PackCost(int i) => UnitPrice(i, Rank(3));
        public int Cost(int r)
        {
            int c = 0;
            for (int i = 0; i < 6; i++)
            if (Menu.Drinks[r].Uses(i))
                c += PackCost(i);
            return (c + 5) / 6;
        }
        public int CanMake(int r)
        {
            int n = 999;
            for (int i = 0; i < 6; i++)
            if (Menu.Drinks[r].Uses(i))
                n = Math.Min(n, Stock[i]);
            return n;
        }
        public int SpecialPay => Day <= 1 ? 0 : Day % 3 == 0 ? 5 : 3;
        public int Spotlight => Day <= 1 ? -1 : Menu.Drinks[Recipes - 1].Day == Day ? Recipes - 1 : ((Day * 7 + 2) % Recipes);
        public bool Special(int r) => r == Spotlight;
        public int Trend(int r) => Special(r) ? 1 : 0;
        public int Demand(int r) => M.Limit(100 + Trend(r) * 30 - (Prices[r] - Menu.Drinks[r].Price) * 9, 45, 155);
        // A clerk can finish an outstanding delivery even while revisiting the first kitchen.
        public bool CanOrder(int i) => i >= 0 && i < 6 && (i < Inputs || Pending[i] > 0 || WorkOrder?.Ingredient == i);
        public bool Buy(int i)
        {
            if (!CanOrder(i) || Cash < PackCost(i) || Total(i) > 93 || Pending[i] > 0)
                return false;
            Purchases += PackCost(i);
            Cash -= PackCost(i);
            Pending[i] += 6;
            XP[3]++;
            return true;
        }
        public void Price(int r, int delta)
        {
            if (r < 0 || r >= Recipes)
                return;
            int p = Menu.Drinks[r].Price;
            Prices[r] = M.Limit(Prices[r] + Math.Sign(delta), p - 4, p + 5);
        }
        public bool Decorate(int i)
        {
            if (i < 0 || i >= 6 || Progress < Menu.Unlock[i] || (i == 5 && !Has(4)))
                return false;
            if (Bought(i))
            {
                if (i >= 4)
                    return false;
                Active ^= 1 << i;
                return true;
            }
            if (Cash < Menu.DecorCost[i])
                return false;
            Investments += Menu.DecorCost[i];
            Cash -= Menu.DecorCost[i];
            Owned |= 1 << i;
            Active |= 1 << i;
            return true;
        }
        public void Write(BinaryWriter w)
        {
            foreach (int a in new[] { Day, Cash, Attempts, TotalServed, Stars, BestCombo, Owned, Active })
                w.Write(a);
            foreach (int a in Stock)
                w.Write(a);
            foreach (int a in Prices)
                w.Write(a);
            foreach (int a in XP)
                w.Write(a);
            WriteRoute(w);
            WriteBooks(w);
            WriteSupply(w);
        }
        public static Shop Read(BinaryReader r, bool old = false, bool withoutBooks = false, bool islands = false)
        {
            Shop s = new Shop();
            s.Day = r.ReadInt32();
            s.Cash = r.ReadInt32();
            s.Attempts = r.ReadInt32();
            s.TotalServed = r.ReadInt32();
            s.Stars = r.ReadInt32();
            s.BestCombo = r.ReadInt32();
            s.Owned = r.ReadInt32();
            s.Active = r.ReadInt32();
            if (s.Day < 1 || s.Day > 100000 || s.Cash < 0 || s.Cash > 100000000 || (s.Owned & ~63) != 0 || (s.Active & ~s.Owned) != 0)
                throw new InvalidDataException();
            for (int i = 0; i < 6; i++)
                s.Stock[i] = M.Limit(r.ReadInt32(), 0, 99);
            for (int i = 0; i < (old || islands ? 12 : s.Prices.Length); i++)
            {
                int p = Menu.Drinks[i].Price;
                s.Prices[i] = M.Limit(r.ReadInt32(), p - 4, p + 5);
            }
            for (int i = 0; i < 4; i++)
                s.XP[i] = M.Limit(r.ReadInt32(), 0, 10000000);
            s.ReadRoute(r, old, islands);
            if (!old && !withoutBooks)
                s.ReadBooks(r);
            if (old || islands) s.InheritShop();
            else s.ReadSupply(r);
            return s;
        }
    }
    public static partial class Storage
    {
        public static string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BobaBuds");
        public static int Slot = 1, Card = 1, Alias;
        public static string FileName => Path.Combine(Folder, "Partners-" + Slot + ".boba");
        public static string IslandName => Path.Combine(Folder, "Islands-v2.boba");
        public static string CardName => Path.Combine(Folder, "Crew-" + Card + ".key");
        public static string Settings => Path.Combine(Folder, "Partners.cfg");
        public static Shop Inspect(int slot)
        {
            int old = Slot;
            string warn = Warning, previousBad = badPrimary;
            try
            {
                Slot = slot;
                return Exists ? Load() : null;
            }
            finally { Slot = old; Warning = warn; badPrimary = previousBad; }
        }
        public static int AliasFor(int card)
        {
            try { return M.Limit(File.ReadAllBytes(Settings)[card + 1], 0, Career.Names.Length - 1); }
            catch { return card - 1; }
        }
        public static void LoadChoice()
        {
            try
            {
                var b = File.ReadAllBytes(Settings);
                Slot = M.Limit(b[0], 1, 3);
                Card = M.Limit(b[1], 1, 4);
                Alias = M.Limit(b[Card + 1], 0, Career.Names.Length - 1);
            }
            catch { Slot = Card = 1; Alias = 0; }
        }
        public static void Pick(int slot, int card, int name = -1)
        {
            Slot = M.Limit(slot, 1, 3);
            Card = M.Limit(card, 1, 4);
            byte[] b = { 1, 1, 0, 1, 2, 3 };
            try
            {
                Directory.CreateDirectory(Folder);
                if (File.Exists(Settings) && new FileInfo(Settings).Length == 6) b = File.ReadAllBytes(Settings);
                b[0] = (byte)Slot;
                b[1] = (byte)Card;
                Alias = M.Limit(name < 0 ? b[Card + 1] : name, 0, Career.Names.Length - 1);
                b[Card + 1] = (byte)Alias;
                File.WriteAllBytes(Settings, b);
            }
            catch { Warning = "工牌设置未保存"; }
        }
        public static string OldName => Path.Combine(Folder, "Shop01.boba");
        public static bool Exists => File.Exists(FileName) || File.Exists(FileName + ".bak") || Slot == 1 && (File.Exists(IslandName) || File.Exists(IslandName + ".bak") || File.Exists(OldName) || File.Exists(OldName + ".bak"));
        public static string Warning = "";
        static string badPrimary;
        const int magic = 0x54454105, islands = 0x54454104, legacy = 0x54454103;
        static uint Hash(byte[] bytes, int count)
        {
            uint h = 2166136261;
            for (int i = 0; i < count; i++)
                h = unchecked((h ^ bytes[i]) * 16777619);
            return h;
        }
        public static Shop Load()
        {
            Warning = "";
            badPrimary = null;
            foreach (string p in Slot == 1 && !File.Exists(FileName) && !File.Exists(FileName + ".bak")
                ? new[] { IslandName, IslandName + ".bak", OldName, OldName + ".bak" }
                : new[] { FileName, FileName + ".bak" })
                try
                {
                    if (!File.Exists(p))
                        continue;
                    if (new FileInfo(p).Length > 131072) throw new InvalidDataException();
                    bool v2 = p == IslandName || p == IslandName + ".bak";
                    var b = File.ReadAllBytes(p);
                    bool old = p.StartsWith(OldName, StringComparison.OrdinalIgnoreCase);
                    if ((old ? b.Length != 128 : b.Length < 316 || (v2 && b.Length > 700)) || BitConverter.ToUInt32(b, b.Length - 4) != Hash(b, b.Length - 4))
                        throw new InvalidDataException();
                    using (var r = new BinaryReader(new MemoryStream(b)))
                    {
                        if (r.ReadInt32() != (old ? legacy : v2 ? islands : magic))
                            throw new InvalidDataException();
                        var s = Shop.Read(r, old, b.Length == 316, v2);
                        if (!old && !v2) s.ReadRoster(r);
                        if (r.BaseStream.Position != b.Length - 4)
                            throw new InvalidDataException();
                        if (old || v2)
                            Warning = "已继承旧店进度，原存档保留";
                        else if (p.EndsWith(".bak"))
                            Warning = "已恢复备份";
                        return s;
                    }
                }
                catch (Exception) { if (p == FileName) badPrimary = p; Warning = "存档无法读取"; }
            return new Shop();
        }
        public static bool Save(Shop s)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                var m = new MemoryStream();
                using (var w = new BinaryWriter(m))
                {
                    w.Write(magic);
                    s.Write(w);
                    s.WriteRoster(w);
                    w.Write(Hash(m.ToArray(), (int)m.Length));
                }
                string p = FileName;
                using (var file = new FileStream(p + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    file.Write(m.ToArray());
                    file.Flush(true);
                }
                // A corrupt primary must not replace the known good backup after recovery.
                if (File.Exists(p))
                    File.Replace(p + ".tmp", p, p + (p == badPrimary ? ".rejected" : ".bak"));
                else
                    File.Move(p + ".tmp", p);
                badPrimary = null;
                Warning = "";
                return true;
            }
            catch (Exception) { Warning = "存档失败，请检查磁盘"; return false; }
        }
    }
}
