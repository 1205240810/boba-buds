using System;

namespace Boba;

public sealed partial class Scene
{
    void Gull(float x, float y, float z, float size)
    {
        Add("bird", x, y, z, size);
        for (int j = -1; j <= 1; j += 2)
            Add("feather", x, y + .056f * j, z + .013f, size, j < 0 ? 3.14159f : 0, .25f + .497f * M.Sin(t * 6 + .26f * x));
    }
    void Train(float x, float y, float z, float s)
    {
        Add("locomotive", x, y, z, s);
        for (int i = 1; i <= 3; i++)
            Add("carriage", x - i * 5.132f * s, y, z, s);
        for (int j = 0; j < 9; j++)
        {
            float f = (t * .616f + .117f * j) % 1;
            Add("puff", x + (1.516f - 3.145f * f) * s, y + .076f * M.Sin(f * 6.28f), z + (2.708f + f * 1.849f) * s, s * (.224f + .19f * f) * (1 - f * f));
        }
    }
    void Surroundings(Shift s, bool plan)
    {
        var map = s.Map;
        float h = map.Half, d = map.Depth;
        float front = -d - 3.738f;
        float departure = plan ? (t * 1.1f) % 34 : s.Trip;
        float approach = M.Clamp((departure - 6) / 8, 0, 1), leave = M.Clamp((4 - departure) / 4, 0, 1);
        float crossing = (s.Trips || plan) ? 8.5f - approach * 22 + leave * 18 : (t * 2) % 42 - 17;
        if (area == 0)
        {
            Add("coast", 0, 0);
            for (int j = -1; j <= 1; j += 2)
            {
                for (int i = 0; i < 6; i++)
                {
                    Add((i + s.Script) % 3 == 0 ? "sakura" : "tree", j * (h + 1.676f + i * 1.076f), 5.912f + M.Sin(i * 9) * .75f, -.413f, 1 + .116f * (i % 3), i * .25f);
                    Add("garden", j * (h + 1.62f + i * .916f), -3.913f, -.386f, 1.194f);
                }
                Add("bench", j * (h + 3.162f), 2.443f, -.434f, 1.086f, j * .612f);
                Add("parasol", j * (h + 4.677f), -.972f, -.405f, 1.016f, -.368f);
                Add("sakura", j * (h + 1.941f), front - 3.042f, -.418f, 1.292f, j);
                Add("garden", j * (h + 1.311f), 1.317f, -.389f, 1.503f);
            }
            if (s.Script == 3)
                Add("van", -h - 3.06f + M.Sin(t * .431f) * .136f, -5.124f, -.279f, .896f, .06f);
            if (s.Script == 4)
                Add("award", h + 1.514f, -1.632f, -.258f, 1.96f);
            for (int i = -6; i <= 6; i++)
            {
                Add((i + s.Script) % 3 == 0 ? "sakura" : "tree", i * 1.742f, 7.334f + M.Sin(i * 8) * .664f, -.417f, .899f + .223f * M.Cos(i * 6.74f), .3f * i);
                Add("garden", i * 1.373f, 5.822f, -.405f, 1.33f);
            }
            for (int i = 0; i < 27; i++)
            {
                float f = (i * .3761f + t * .0821f) % 1;
                float x = M.Sin(i * 42.16f) * 11.7f + 1.7f * f;
                if (Math.Abs(x) < h - .39f)
                    continue;
                Add("flower", x, M.Cos(i * 5.799f) * 5, 6.7f - 7 * f, .143f + .067f * M.Sin(i), i + t, t * .73f, i * .29f);
            }
        }
        else
        {
            for (int j = -4; j <= 4; j++)
                Add("pier", j * 5.872f, front, -.247f, 1);
            if (area == 1)
            {
                for (int j = -1; j <= 1; j += 2)
                {
                    Add("pier", j * (h + 2.12f), 1.29f, -.345f, 1, 1.571f);
                    Add("pier", j * (h + 2.12f), -3.343f, -.342f, 1, 1.571f);
                    Add("palmtree", j * (h + 2.051f), 3.03f, -.268f, 1.085f, j);
                    for (int i = 0; i < 4; i++)
                        Add("buoy", j * (h + 5.374f), -4.7f + i * 2.543f, -.674f + .061f * M.Sin(t * 2 + i), 1.25f);
                    Add("reef", j * (h + 5.785f), 5.509f, -.667f, 1.291f);
                }
                Add("lighthouse", -h - 3.644f, 3.1f, -.395f, 1.111f);
                Add("boat", crossing, 7.585f, -.694f + .053f * M.Sin(2.443f * t), 1.592f, .029f, .021f * M.Sin(t * 3));
                Add("boat", h + 4.393f, -1.014f + M.Cos(t * .231f) * 1.613f, -.659f + .036f * M.Cos(t * 2), .758f, 1.677f);
                for (int i = 0; i < 6; i++)
                    Gull((i * 4.836f + t * 1.23f) % 30 - 15, 5.93f + 1.291f * M.Sin(i * 3.661f), 4.4f + .516f * M.Cos(t + i), .913f);
                for (int i = -1; i <= 1; i += 2)
                    Add("buoy", i * (h + .09f), front - 2.666f, -.661f + .047f * M.Cos(t * 2), 1.27f);
            }
            else if (area == 2)
            {
                Add("coast", 0, 0, -.631f, 1.288f, 0, 0, 0, 0xDBAB98);
                for (int j = -3; j <= 3; j++)
                {
                    Add("track", j * 6.44f, 6.93f, -.73f);
                    Add("track", j * 6.44f, front - 2.521f, -.744f);
                }
                Train(crossing + 1.115f, 6.937f, -.477f, 1.114f);
                for (int j = -1; j <= 1; j += 2)
                {
                    Add("pier", j * (h + 2.742f), 1.429f, -.378f, 1.312f, 1.571f);
                    Add("pier", j * (h + 2.742f), -2.877f, -.376f, 1.312f, 1.571f);
                    Add("clocktower", j * (h + 2.26f), 2.796f, -.291f, 1.174f, .162f * j);
                    Add("bench", j * (h + 3.59f), .029f, -.298f, 1.012f, j * 1.571f);
                    Add("luggage", j * (h + 1.741f), -3.881f, -.291f, 1.017f, j * .271f);
                    for (int q = 0; q < 4; q++)
                        Add("tree", j * (h + 4.925f), -3.341f + 2.252f * q, -.98f, 1.117f, q);
                }
                if (s.Script == 11)
                {
                    float f = plan ? .993f : M.Clamp(s.Truck / 2, 0, 1) * M.Clamp((16 - s.Truck) / 2, 0, 1);
                    Add("van", -18.859f + f * 9.234f, front - .357f, -.226f, 1.024f);
                }
            }
            else
            {
                Add("pagoda", h + 3.521f, 4.796f, -.564f, 1.104f, .403f);
                Add("pagoda", -h - 3.439f, 5.973f, -.56f, .873f, -.267f);
                for (int i = 0; i < 6; i++)
                    Add("pavilion", -10 + i * 4.014f, d + 3.938f, -.546f, 1.061f);
                for (int j = -1; j <= 1; j += 2)
                {
                    Add("pier", j * (h + 2.857f), 1.059f, -.383f, 1.106f, 1.571f);
                    Add("pier", j * (h + 2.857f), -3.669f, -.374f, 1.106f, 1.571f);
                    Add("pavilion", j * (h + 3.461f), .853f, -.263f, 1.088f, -j * 1.486f);
                    Add("sakura", j * (h + 2.082f), -4.614f, -.379f, 1.292f);
                    for (int i = 0; i < 4; i++)
                        Add(i % 2 == 0 ? "lamp" : "goldlamp", j * (h + 1.364f), -3.144f + 1.79f * i, 2.242f + .116f * M.Sin(t * 2.437f + i), 1.114f, 0, .156f * M.Sin(t * 1.82f + i));
                    for (int i = 0; i < 8; i++)
                        Add("lily", j * (h + 5.109f + .48f * M.Sin(i * 4.27f)), -6.884f + 2.11f * i, -.622f + .025f * M.Sin(t * 2 + i), 1.315f, i);
                }
                if (s.Trips)
                    Add("float", crossing, front - .617f, -.243f, 1.039f);
                for (int i = 0; i < 41; i++)
                {
                    float x = 14.1f * M.Sin(18.7662f * i + t * .055f), y = 8.727f * M.Cos(i * 4.728f + t * .096f);
                    if (Math.Abs(x) < h - .137f && Math.Abs(y) < d + .879f)
                        continue;
                    Add("glow", x, y, 1.53f + 1.347f * M.Sin(t * .8f + i), .038f + .023f * M.Sin(i + t * 3.971f), 0, 0, 0, 0xFFDB6F);
                }
            }
        }
        for (int j = 0; j < 4; j++)
        {
            int sign = j % 2 == 1 ? 1 : -1;
            Doll((j + 3) % 6, sign * ((t * (.88f + j * .098f) + 7 * j) % 32 - 16), front - .816f + j % 2 * .346f, -.246f, .864f, sign * 1.571f, false, M.Sin(t * 6 + j));
        }
        if (Rain)
        for (int j = 0; j < 270; j++)
        {
            float f = (j * .07273f + t * 1.317f) % 1;
            Add("drop", M.Sin(j * 417.127f) * 16 + f * 2.13f, M.Cos(j * 19.055f) * 11 + f * 1.883f, 10 * (1 - f), .864f);
        }
        if (Show)
        for (int side = -1; side <= 1; side += 2)
            Fireworks(side * (h + 2.77f), 1.628f, 2.813f, side == 1 ? 0 : .55f);
    }
    void Fireworks(float x, float y, float z, float offset)
    {
        float f = (t * .752f + offset) % 1;
        if (f < .236f)
        {
            Add("glow", x, y, z - 2.9f + f * 13, .092f, 0, 0, 0, 0xFFFFC7);
            return;
        }
        float a = (f - .236f) / .764f;
        for (int i = 0; i < 32; i++)
        {
            float rad = (1 - (1 - a) * (1 - a)) * (i % 2 == 0 ? 2.311f : 1.451f);
            Add("glow", x + M.Cos(i * .9817f) * rad, y + M.Sin(i * 42) * rad * .546f, z + M.Sin(i * .9817f) * rad - 1.664f * a * a, .076f * (1 - a * a),
                0, 0, 0, i % 3 == 0 ? 0xFFD259 : i % 3 == 1 ? 0xFF9CAF : 0x78FFF8);
        }
    }
    void Shopfront(Shift s, bool plan)
    {
        var map = s.Map;
        var shop = s.Shop;
        float size = map.Base + .78f;
        Add("deck" + area, 0, 0);
        if (shop.Has(3))
            Add("aqua", 0, -.129f, .006f, size / 6.717f, 0, 0, 0, 0xffffff, 255, (map.Depth + 2.08f) / 4.54f, 1);
        else
            Add("tile" + area, 0, 0, 0, 1, 0, 0, 0, shop.Interior switch
            {
                1 => 0xF1F7FF,
                2 => 0xFFDEDE,
                3 => 0xD5F0FF,
                _ => 0xFFFFFF
            });
        Add("counter" + area, 0, 0);
        if (shop.Interior > 0)
        {
            string art = shop.Interior == 1 ? "themeMint" : shop.Interior == 2 ? "themePeach" : "themeSky";
            int hue = shop.Interior == 1 ? 0x38BF90 : shop.Interior == 2 ? 0xF292AE : 0x788BDD;
            for (int j = -1; j <= 1; j += 2)
            {
                Add(art, j * (map.Half + .593f), map.Depth - .18f, .639f, .923f, j * .271f);
                Add(art, j * (map.Half + .533f), -map.Depth - .776f, .817f, .789f, j * .239f);
                Add("doormat", j * (map.Base - .938f), -map.Depth + .529f, .026f, .929f, 0, 0, 0, hue);
                Add("doormat", j * 2.915f, map.Depth - .496f, .026f, .849f, 0, 0, 0, hue);
                for (int k = 0; k < 3; k++)
                    Add(shop.Interior == 1 ? "flower" : shop.Interior == 2 ? "heart" : "goldlamp", j * (.691f + k * 1.212f), map.Depth + 1.713f, 3.1f + .037f * M.Sin(t * 2 + k),
                    shop.Interior == 3 ? .638f : .811f, 0, .091f * M.Sin(t + k));
            }
        }
        for (int j = -1; j <= 1; j += 2)
        {
            for (int i = 0; i < map.Wings; i++)
                Add("wing" + area, j * (map.Base + 1.29f + 1.14f * i), 0);
            Add("rail" + area, j * (map.Half + .625f), 0);
            if (shop.Has(0))
            for (int k = 0; k < 5; k++)
                Add("garden", j * (map.Half + .973f), -map.Depth + 1.312f * k, .363f, .938f);
        }
        if (shop.Has(1))
            Add("awning", 0, map.Depth - 2.162f, .325f, size / 6.808f, 0, 0, 0, 0xffffff, 255, 1, 1);
        if (shop.Has(2))
            Add("lamps", 0, map.Depth - 2.315f, .263f, size / 6.856f, 0, 0, 0, 0xffffff, 255, 1, 1);
        if (shop.BadgeCount > 0)
        for (int j = 0; j < Math.Min(4, 1 + (shop.BadgeCount - 1) / 4); j++)
            Add("award", (j % 2 == 0 ? -1 : 1) * (map.Base - .579f - (j / 2) * .81f), map.Depth + 1.438f, .925f, .718f);
        for (int j = 0; j < 4; j++)
            if (shop.Medals[(j + 1) * Voyage.Length - 1] > 0)
                Add("relic" + j, (j - 1.5f) * .685f, map.Depth + 1.479f, .926f, .841f, .215f * M.Sin(t + j));
        if (area == 0)
            Add("twinstand", 0, .12f);
        if (area == 2)
        {
            Add("belt", 0, 0);
            for (int j = 0; j < 11; j++)
                Add("roller", 0, 1.018f - .195f * j - (t * .94f) % .195f, .813f);
            if (!plan && s.Belt.Full)
                Add(CupModel(s.Belt), 0, s.BeltTime > 0 ? 1.02f * (s.BeltTime / (s.Shop.Built(6) ? .45f : .9f) - 1) : -1.02f, .901f);
        }
        for (int i = 0; i < Menu.StationCount; i++)
        {
            float x = map.X[i], y = map.Y[i];
            if (i < 6)
            {
                Shadow(x, y, .905f, .74f, .452f);
                Add(s.Unlocked(i) ? "jar" + i : "locked", x, y, .911f);
                continue;
            }
            if (!s.Unlocked(i))
                continue;
            if (i == 10 || i == 11)
            {
                if (area != 0)
                    Add("mixerstand", x, y);
                Add("motor", x, y, .911f);
                bool running = false;
                foreach (var p in s.Team)
                if (!plan && p.Online && p.Shaking && M.Len(x - p.X, y - p.Y) < 1.79f)
                    running = true;
                for (int j = -1; j <= 1; j += 2)
                {
                    float beat = running ? j * M.Sin(t * 25) : 0;
                    Add("canister", x + .275f * j, y - .123f, 1.364f + beat * .129f, 1, 0, beat * .235f, .094f * beat);
                }
                continue;
            }
            if (i < 14)
            {
                if (i >= 12)
                    Add("wingtray", x, y, 0, .921f);
                string name = i == 6 ? "cash" : i == 7 || i == 12 ? "tray" : i == 9 ? "stockrack" : "serve";
                Shadow(x, y, .812f, .837f, .48f);
                Add(name, x, y, .82f, i >= 12 ? .689f : 1, i >= 12 ? 1.571f : 0);
                Cup slot = i == 7 ? s.Tray : i == 12 ? s.Extra : default;
                if (!plan && slot.Full)
                    Add(CupModel(slot), x, y, .995f, 1.022f);
            }
            else if (i == 14)
                Add(s.Ice ? "ice" : area == 2 ? "sleeve" : "press", x, y, 0, 1, .29f);
            else if (i == 15)
                Add("pickup", x, y, 0, 1, -.27f);
            else if (i == 16)
            {
                if (s.VisitorCup)
                {
                    Add("guestbell", x, y, .858f, 1.079f, 0, .083f * M.Sin(t * 4));
                    Doll(s.Caller.Animal, x + .417f, y - .949f, -.224f, 1.137f, -2.926f, false,
                         wave: M.Sin(t * 2.14f) > .54f, accessory: s.Caller.Hat);
                }
                else if (s.Script == 11)
                    Add("supply", x, y, .836f, plan || s.Truck > 0 ? 1.21f : .81f);
                else
                {
                    Add("breaker", x, y, .838f);
                    Add("lever", x, y - .462f, 1.253f, 1, 0, PowerOff ? 3.1f : 0);
                }
            }
        }
        if (!plan && s.LeavingWithTea)
        {
            var g = s.Caller;
            float elapsed = Shift.VisitGoodbye - s.Farewell;
            float outTime = Math.Max(0, elapsed - 1.985f);
            float x = .417f + outTime * 4.06f;
            float turn = M.Clamp(outTime * 4.833f, 0, 1);
            float reveal = M.Clamp(elapsed * 3.51f, 0, 1);
            float hop = M.Sin(reveal * 3.14159f) * .314f;
            Doll(g.Animal, x, -map.Depth - 2.01f, -.201f + hop, 1.14f, -2.926f + reveal * 3.016f + turn * 1.46f, false,
                turn * M.Sin(t * 11.7f), new Cup { Mask = Menu.Drinks[g.Recipe].Mask, Progress = 1 },
                joy: 1 - turn, accessory: g.Hat);
        }
        if (s.Script == 13 || s.Script == 14 || s.Script == 16)
            for (int i = 0; i < 9; i++)
                Add(i < s.FinishedCount && !plan ? "goldlamp" : "lamp", (i - 4) * 1.735f, map.Depth + 1.871f, 3.657f + .161f * M.Cos(i + t), 1.219f, .155f * M.Sin(t + i));
    }
}
