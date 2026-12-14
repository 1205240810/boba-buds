using System;
using System.IO;

namespace Boba;

// A neighbourhood can add projects without changing the town, payment or shipping code.
// The IDs are stable bit positions used on disk and for the decorations in the square.
public sealed record Project(string Name, int Day, int Fee, int Ingredient, string Request, string Benefit, string Model)
{
    public static readonly Project[] Catalog =
    {
        new("街坊菜篮",3,110,3,"让散户们也能来摆摊吧。先拿一箱草莓给大家试吃！","集市每箱便宜 1 元","fruitcart"),
        new("共享储物柜",7,230,1,"鲜奶总是用得太快，添一排大号密封罐吧。","各料机容量永久增加 2 份","lockers"),
        new("双人邮亭",10,350,0,"把两杯一组的约定写进邮票，邮差请客。","双杯约定额外加收 6 元","postoffice"),
        new("海盐冷藏船",14,430,5,"小满的旧木船装上冷柜就能送冰。先试试芒果冰。","冰签出餐额外加收 4 元","icebarge"),
        new("风力小电站",18,610,4,"给维修师傅送抹茶，海风也能帮忙发电。","停电后备用电源 9 秒启动","pinwheel"),
        new("靠岸信号灯",22,760,0,"码头装上信号灯，渡轮和列车都能再等一会儿。","每班船、列车、花车多等 5 秒","beacon"),
        new("行李速递",26,890,2,"把珍珠送来测试轴承。新滚筒能跑快一倍。","传送带耗时降至 0.9 秒","expresscart"),
        new("货运小站",30,980,5,"用芒果回礼，搭上每天最早的货运专列。","分店供货每种多 1 份，货车每种多 2 份","minitrain"),
        new("暖手候车亭",34,1120,1,"夜车旅客握着牛奶取暖。能给大家添个暖炉吗？","杯套单加收 5 元，准时快送再加 3 元","brazier"),
        new("手印灯廊",38,1260,3,"用草莓染灯纸，这样每一盏灯都留着甜味。","花印出餐额外加收 5 元","lampgate"),
        new("烟花工坊",42,1450,2,"烟花师需要灵感。用珍珠拼出满天星吧。","烟花每 2 杯绽放一次","firetower"),
        new("四岛茶会馆",46,1660,4,"把四张明信片贴成海报，用抹茶招待四座岛的朋友。","发动茶气后全队额外加速 4 秒","tealodge")
    };
}
public sealed partial class Shop
{
    public ulong Projects;
    public int Contract = -1;
    public Project WorkOrder => Contract < 0 ? null : Project.Catalog[Contract];
    public bool Built(int i) => (Projects & 1UL << i) != 0;
    public bool CanBuild(int i)
    {
        if (i < 0 || i >= Project.Catalog.Length || Contract >= 0 || Built(i)) return false;
        var job = Project.Catalog[i];
        return Progress >= job.Day && Inputs > job.Ingredient && Cash >= job.Fee +
            (Pending[job.Ingredient] > 0 ? 0 : PackCost(job.Ingredient)) && (Total(job.Ingredient) <= 93 || Pending[job.Ingredient] > 0);
    }
    public bool Commission(int i)
    {
        if (!CanBuild(i)) return false;
        int cost = Project.Catalog[i].Fee;
        Contract = i;
        Cash -= cost;
        Investments += cost;
        return true;
    }
    public void SaveProjects(BinaryWriter w) { w.Write(Projects); w.Write((byte)(Contract + 1)); }
    public void LoadProjects(BinaryReader r)
    {
        Projects = r.ReadUInt64();
        Contract = r.ReadByte() - 1;
        if (Contract >= Project.Catalog.Length || Contract >= 0 && Built(Contract)) throw new InvalidDataException();
    }
}

public partial class Shift
{
    void OpenProject(Worker p)
    {
        var job = Shop.WorkOrder;
        if (job == null || p.Cargo != job.Ingredient || Shop.Pending[p.Cargo] != 6)
        {
            p.Say(job == null ? "先找街坊接委托" : "需要一箱" + Menu.Ingredients[job.Ingredient]);
            return;
        }
        Shop.Pending[p.Cargo] -= 6;
        Shop.Projects |= 1UL << Shop.Contract;
        Shop.Contract = -1;
        p.Record.Boxes++;
        p.Record.XP[3] += 2;
        p.Crate = p.Units = 0;
        p.Act = .42f;
        p.Say(job.Name + "建好了！", 3);
        SoundAt(Sound.Firework);
        Save();
    }
}
