using System;
namespace Boba;

public sealed partial class Scene
{
    static readonly string[] Tents = { "fruitshop", "receiving", "pricehouse", "teagate", "carpenter", "engineer", "postpier", "branchdesk", "clubdesk" };
    public void Market(Shift s, int local, float dt)
    {
        var map = Layout.Town;
        var shop = s.Shop;
        area = s.Chapter;
        uniform = shop.Outfit;
        WeatherDay = s.CurrentDay;
        Rain = PowerOff = Showcase = false;
        Show = s.Boss;
        crowd.Clear();
        t = c.T;
        c.Cam.Set(0, 0, .61f, .727f, 0, 64.2f);
        for (int side = -1; side <= 1; side+=2)
        {
            for (int n=0; n<3; n++)
            {
                float y = (n-1)*4.42f;
                Add("boutique" + Neighbour(area,(n+(side>0 ? 2 : 0))%4),side*10.48f,y,-.372f,1,-side*1.571f);
            }
        }
        if (area == 0) Add("coast", 0, 0, -.48f, 1.25f);
        if (area == 2)
        {
            for (int j = -3; j <= 3; j++) Add("track", j * 6.44f, 6.95f, -.572f);
            Train(-16 + t * 3.4f % 48, 6.95f, -.351f, .986f);
        }
        if (area == 1 || area == 3)
        {
            Add("boat", t * 1.26f % 36 - 18, 7.23f, -.729f + .054f * M.Sin(2.63f * t), 1.259f);
            Add(area == 1 ? "lighthouse" : "pagoda", -9.83f, 5.382f, -.614f, 1.19f);
        }
        Add("plaza", 0, 0, 0, 1, 0, 0, 0, area switch { 1 => 0xE3FCFF, 2 => 0xF9F1F3, 3 => 0xFFD7D1, _ => 0xFFFFFF });
        for (int j = -1; j <= 1; j += 2)
        {
            for (int i = 0; i < 3; i++)
            {
                float y = (i - 1) * 3.52f;
                bool built = shop.Built(area * 3 + (j < 0 ? 0 : 1));
                if (built && (i == 1 || j < 0 && i == 0 || j > 0 && i == 2)) continue;
                Add(area switch { 1 => "palmtree", 2 => "tree", 3 => "goldlamp", _ => "sakura" },
                    9.821f * j, y, -.245f, area == 3 ? 2.4f : .963f, .241f * j);
                Add("garden", 8.978f * j, y - .793f, .056f, 1.063f);
            }
            for (int i = 0; i < 4; i++)
                Add("garden", j * (1.79f + i * 2.11f), -4.938f, .049f, 1.317f);
        }
        for (int i = 0; i < Tents.Length; i++)
        {
            float x = map.X[i], y = map.Y[i] + (i < 4 ? .435f : .239f);
            bool open = shop.Progress >= Plaza.Unlock[i];
            Shadow(x, y, .015f, i < 4 ? 2.11f : 1.613f, 1.064f);
            Add(Tents[i], x, y, .02f, 1, 0, 0, 0, open ? 0xFFFFFF : 0xA69EA9);
            if (!open) Add("closedstall", x, map.Y[i] - (i < 4 ? .569f : -.427f), .023f);
            if (i < 4) Add("doormat", x, 2.706f, .031f, 1.105f, 0, 0, 0, i == 0 ? 0xFF9266 : i == 3 ? 0x4ED8A6 : 0xFFD789);
            if (area == 3 && i < 4 && i != 2)
                Add("goldlamp", x - 1.644f, y - 1, 2.001f + .052f * M.Sin(t * 2 + i), 1.25f);
        }
        for (int k = 0; k < 3; k++)
        {
            int n = area * 3 + k;
            if (!shop.Built(n)) continue;
            var project = Project.Catalog[n];
            float xx = k == 0 ? -8.919f : k == 1 ? 8.919f : -.093f;
            float yy = k == 0 ? -1.156f : k == 1 ? .387f : 3.724f;
            Add(project.Model, xx, yy, .02f, .901f, k == 0 ? .74f : k == 1 ? -.79f : .06f);
            if (n == 4) Add("blades", xx - .201f, yy - .205f, 1.542f, .901f, -.79f, 0, t * 1.9f);
            if (n == 10) Fireworks(xx, yy, 2.84f, .76f);
        }
        for (int k = 0; k < 6; k++)
        {
            if (shop.Pending[k] > 0 && !s.Carried(k)) Add("cargo" + k, -8.311f + k * .669f, 2.975f, .249f, .736f);
            if (shop.Reserve[k] > 0) Add("cargo" + k, -3.385f + (k % 3) * .653f, 3.089f, .385f + k / 3 * .366f, .678f);
        }
        for (int k = 0; k < 4; k++)
            if (shop.Medals[(k + 1) * Voyage.Length - 1] > 0)
                Add("relic" + k, map.X[8] + (k - 1.5f) * .62f, -3.726f, 1.086f, .76f, .31f * M.Sin(t + k));
        if (shop.Has(0)) Add("garden", 8.414f, 3.589f, .063f, 1.149f);
        if (shop.Has(2)) Add("goldlamp", 5.038f, 3.294f, 1.913f, 1.186f);
        int letter = Visitor.Find(shop.Day);
        if (letter >= 0 && shop.Outcome(letter) == 0)
        {
            var special = Visitor.Book[letter];
            Doll(special.Animal, -4.608f, 3.521f, .075f, 1.035f, -.34f, false,
                wave: M.Sin(t * 1.94f) > .1f, accessory:special.Hat);
        }
        else if (shop.ThankYou >= 0)
        {
            var visitor = Visitor.Book[shop.ThankYou];
            Doll(visitor.Animal, -4.608f, 3.521f, .075f, 1.035f, -.34f, false,
                wave: M.Sin(t * 1.94f) > .1f, joy:.84f, accessory:visitor.Hat);
        }
        else Doll((area + 4) % 6, -4.608f, 3.521f, .075f, 1.016f, -.36f, false, 0, default, 0, M.Sin(t * 1.625f) > .33f, accessory: 1 + area);
        Doll(s.Boss ? new[] { 1,4,3,5 }[area] : 0, 4.302f, 3.677f, .066f, 1.036f, .25f, false, 0, default, 0, M.Sin(t * 2) < -.16f, accessory: s.Boss ? area + 5 : 4);
        for (int j = 0; j < 4; j++)
        {
            var p = j == local ? LocalPose ?? s.Team[j] : s.Team[j];
            if (!p.Online) { visible[j] = false; continue; }
            if (!visible[j] || M.Len(p.X - xs[j], p.Y - ys[j]) > 1.88f)
            {
                xs[j] = p.X; ys[j] = p.Y; aa[j] = p.Angle;
                visible[j] = true;
            }
            xs[j] = M.Damp(xs[j], p.X, 34, dt);
            ys[j] = M.Damp(ys[j], p.Y, 34, dt);
            aa[j] += MathF.Atan2(M.Sin(p.Angle - aa[j]), M.Cos(p.Angle - aa[j])) * (1 - MathF.Exp(-22 * dt));
            gait[j] = M.Damp(gait[j], p.Moving ? 1 : 0, 22, dt);
            if (j == local)
            {
                Add("target", xs[j], ys[j], .068f, .831f + .046f * M.Cos(t * 5));
                if (p.Walking)
                {
                    Add("target", p.Tx, p.Ty, .073f, .612f + .092f * M.Sin(t * 7));
                    for (int k = 0; k < 11; k++)
                    {
                        float a = ((k + t * 2.8f) % 11) / 11;
                        Add("spark", p.X + (p.Tx - p.X) * a, p.Y + (p.Ty - p.Y) * a, .103f, .081f);
                    }
                }
            }
            Doll(j, xs[j], ys[j], .083f, 1.089f, aa[j], true, gait[j] * M.Sin(t * 14.82f), wave: !p.Moving && M.Sin(t * 1.628f + j) > .89f,
                 spin: p.Slip > 0 ? M.Sin(t * 19) * .77f : 0, run: p.Dash > 0 ? 1 : 0, joy: p.Act > 0 ? 1 : 0, accessory: p.Record.Accessory, crate: p.Crate);
        }
        // The island mail crosses the promenade between the visitors and the stalls.
        float birdX = (t * 3.004f + 18) % 60 - 30;
        if (birdX > -12 && birdX < 12)
        {
            float y = -4.74f + .334f * M.Sin(t), z = 2.585f + .215f * M.Sin(t * 3);
            Gull(birdX, y, z, .967f);
            Add("airmail", birdX + .296f, y, z - .077f, 1.036f, .17f, .09f, -.137f + .112f * M.Sin(t * 5.66f));
        }
        for (int i = 0; i < 17; i++)
        {
            float f = (i * .3287f + t * .081f) % 1;
            float x = M.Sin(i * 9.17f) * 10 + f * 1.7f;
            Add(area == 0 ? "flower" : "spark", x, 4 * M.Cos(i * 2.46f), 5.82f - f * 5.71f, .093f + .042f * M.Sin(t + i), t + i, t * .63f);
        }
        if (area is 1 or 0) Gull(t * 1.451f % 27 - 14, 1.75f + .944f * M.Cos(t), 3.21f, .688f);
    }
}
