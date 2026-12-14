using System;

namespace Boba;

public sealed partial class Scene
{
    public static readonly float[] PortX = { 221, 620, 622, 220 }, PortY = { 274, 273, 551, 555 };
    void SetShow(Shop shop, int i)
    {
        t = c.T;
        area = i;
        uniform = shop.Outfit;
        WeatherDay = shop.Day;
        PowerOff = Show = Rain = false;
        Showcase = true;
        crowd.Clear();
    }
    public void Route(Shop shop, int chosen)
    {
        SetShow(shop, 1);
        c.Cam.Set(3.272f, 0, 1.16f, .708f, 0, 75);
        for (int j = 0; j < 4; j++)
        {
            var loc = c.Cam.Floor(PortX[j], PortY[j]);
            float x = loc.X, y = loc.Y;
            float f = shop.Progress >= Voyage.Length * j + 1 ? 1 : .864f;
            Add("sandbank", x, y, -.734f, .706f * f);
            Add("pier", x + .14f, y - .684f, -.283f, .535f * f);
            if (j == 0)
            {
                Add("storefront", x + .125f, y + .125f, -.225f, .347f * f, .213f);
                Add("sakura", x - 1.393f, y + .334f, -.274f, .567f);
                Add("garden", x + 1.496f, y - .372f, -.136f, .797f);
            }
            else if (j == 1)
            {
                Add("lighthouse", x - .57f, y + .316f, -.234f, .376f * f);
                Add("boat", x + .56f, y - 1.236f, -.625f + .055f * M.Sin(t * 2.74f), .483f, .291f);
                Add("palmtree", x + .791f, y + .254f, -.192f, .511f, .212f);
            }
            else if (j == 2)
            {
                Add("clocktower", x + .51f, y + .587f, -.217f, .597f);
                Add("track", x - .066f, y - .584f, -.149f, .544f);
                Add("locomotive", x - .324f, y - .561f, -.08f, .579f * f, .013f);
                Add("tree", x - 1.201f, y + .539f, -.219f, .541f);
            }
            else
            {
                Add("pagoda", x + .309f, y + .292f, -.302f, .426f * f, .222f);
                Add("pavilion", x - .452f, y - .75f, -.171f, .528f);
                Add("sakura", x - 1.335f, y + .514f, -.191f, .596f);
                Add("goldlamp", x + .988f, y - .795f, .557f, .552f);
            }
            if (chosen == j)
                Add("target", x, y, -.196f, 2.906f + .068f * M.Sin(t * 4.617f));
        }
        for (int i = 0; i < 4; i++)
        {
            float x = -6 + (i * 3.287f + t * .617f) % 11.5f;
            Gull(x, -4.404f + .49f * i, 1.977f + .137f * M.Sin(t + i), .683f);
        }
        for (int j = -1; j <= 1; j += 2)
            Add("buoy", -1.104f + j * .543f, -.021f, -.646f + .036f * M.Sin(t * 3), .628f);
    }
    public void Letter(Shop shop, int episode, float at)
    {
        int zone = episode == 4 ? 3 : episode;
        SetShow(shop, zone);
        WeatherDay = 1 + Voyage.Length * zone;
        float yaw = .258f + .048f * M.Sin(t * .39f);
        c.Cam.Set(-3.766f, -.974f, 1.119f, .422f, yaw, 91.6f);
        if (episode == 0)
        {
            Add("islet", 0, .124f, -.032f, .866f);
            Add("storefront", 0, 1.526f, 0, .756f);
            Add("sakura", 3.659f, .71f, .026f, .993f);
            Add("garden", -3.725f, -1.043f, .014f, 1.534f);
            Add("palmtree", -4.393f, 1.792f, .017f, 1.039f);
            Doll(0, -1.454f, -2.48f, .013f, 1.583f, 1.11f, true, 0, new Cup { Mask = 7, Progress = 1 });
            Doll(4, .716f, -2.72f, .012f, 1.491f, -.61f, false, 0, default, 0, true, 0, 0, .616f);
            Add("garden", 2.418f, -2.111f, .009f, 1.713f);
        }
        else if (episode == 1)
        {
            float x = 1.584f - 9.6f * (float)Math.Exp(-1.27f * at);
            for (int j = -4; j <= 2; j++)
                Add("pier", j * 5.884f, -1.834f, -.28f);
            Add("sandbank", 1.299f, 3.614f, -.676f, 1.141f);
            Add("lighthouse", .691f, 3.447f, -.189f, .668f);
            Add("palmtree", 3.117f, 2.498f, -.272f, 1.131f);
            Add("boat", -2.458f + 1.209f * M.Cos(t * .38f), 3.688f, -.664f + .069f * M.Sin(t * 2.399f), .976f, .379f);
            Add("van", x, -1.568f, -.241f + .031f * M.Sin(20 * t), 1.218f, .026f, 0, .011f * M.Sin(t * 9));
            Doll(0, -2.016f, -2.666f, -.192f, 1.286f, .998f, true, 0, default, 0, true);
            Doll(1, -3.34f, -2.089f, -.192f, 1.215f, 1.162f, true, 0, new Cup { Mask = 3, Progress = 1 });
            for (int j = 0; j < 3; j++)
                Gull(-2.663f + j * 2.336f + M.Sin(t * .471f), 2.553f, 3.337f + j * .33f, 1.043f);
        }
        else if (episode == 2)
        {
            Add("coast", 0, 0, -.521f);
            for (int j = -3; j <= 3; j++)
            {
                Add("pier", j * 5.879f, -2.154f, -.283f);
                Add("track", j * 6.44f, .946f, -.332f);
                Add(j % 2 == 0 ? "sakura" : "tree", j * 2.614f, 3.853f, -.438f, 1.348f);
            }
            Train(2.271f - 15 * (float)Math.Exp(-1.489f * at), .968f, -.1f, 1.164f);
            Add("clocktower", 2.701f, -1.112f, -.22f, 1.253f, .213f);
            Add("luggage", -2.416f, -2.335f, -.289f, .9f, .28f);
            Doll(0, -1.484f, -2.56f, -.23f, 1.218f, .55f, true, 0, new Cup { Mask = 7, Progress = 1 });
            Doll(2, .061f, -2.707f, -.23f, 1.378f, .14f, true, 0, default, 0, true);
        }
        else
        {
            Show = true;
            for (int j = -3; j <= 3; j++)
                Add("pier", 5.874f * j, -1.877f, -.29f);
            Add("pagoda", .364f, 4.957f, -.491f, .946f, .182f);
            Add("sakura", 3.724f, 3.927f, -.357f, 1.41f);
            Add("pavilion", -2.194f, .544f, -.312f, 1.235f, .109f);
            Add("pavilion", 2.808f, 1.03f, -.312f, 1.18f, -.294f);
            for (int i = -4; i <= 4; i++)
                Add(i % 2 == 0 ? "lamp" : "goldlamp", i * 1.337f, -.024f, 3.421f + Math.Abs(i) * .194f + .059f * M.Sin(t * 2 + i), 1.084f, 0, .088f * M.Sin(t + i));
            for (int j = 0; j < 4; j++)
            {
                float x = (j - 1.5f) * 1.489f;
                Doll(j, x, -2.619f + Math.Abs(x) * .238f, -.204f, 1.319f, .261f - x * .138f, true, 0, j % 2 == 0 ? new Cup { Mask = j == 0 ? 7 : 3, Progress = 1 } : default, 0, true, 0, 0, .956f);
            }
            Fireworks(-2.974f, 4.215f, 3.914f, 0);
            Fireworks(3.149f, 2.519f, 4.436f, .46f);
            if (episode == 4)
                Add("award", 0, -3.175f, -.224f, 1.256f);
        }
    }
    public void Studio(Shop shop, int mode, int sel, int style, int animal, int gift = 0)
    {
        SetShow(shop, mode == 2 ? Math.Min(3, sel) : 0);
        float yaw = .237f + .122f * M.Sin(t * .401f);
        c.Cam.Set(3.061f, .168f, 1.503f, .411f, yaw, 115.6f);
        if (mode == 2)
        {
            Add("islet", .21f, 0, -.041f, .677f);
            if (sel == 0)
                Add("storefront", 0, .528f, -.014f, .742f);
            if (sel == 1)
            {
                Add("lighthouse", -.061f, 1.726f, 0, .77f);
                Add("palmtree", 1.651f, 1.107f, .047f, .818f);
                Add("boat", -1.578f, -.839f, 0, .708f);
            }
            if (sel == 2)
            {
                Add("clocktower", 1.38f, .927f, 0, .971f, .232f);
                Add("track", 0, -.56f, .024f, .796f);
                Add("locomotive", -.322f, -.592f, .181f, .782f);
            }
            if (sel == 3)
                Add("pavilion", 0, .202f, .04f, 1.511f);
            for (int j = -1; j <= 1; j += 2)
                Add("garden", j * 2.684f, -1.713f, .034f, 1.258f);
            Doll(sel, -.023f, -2.545f, .012f, 1.219f, yaw, true, 0, default, 0, true);
        }
        else
        {
            Add("islet", 0, 0, 0, .751f);
            Add("sakura", -2.553f, 2.254f, .014f, 1.237f);
            Add("tree", 2.305f, 2.752f, .029f, 1.069f);
            for (int i = -2; i <= 2; i++)
                Add("garden", 1.137f * i, 1.373f, .021f, 1.687f);
            if (mode == 3)
            {
                Add("mixerstand", 1.008f, -.63f, 0, 1.414f, .294f);
                Add("motor", 1.008f, -.63f, 1.274f, 1.414f, .294f);
                for (int j = -1; j <= 1; j += 2)
                    Add("canister", 1.029f + j * .395f, -.794f, 1.976f + j * .091f * M.Sin(t * 9), 1.393f, .294f, j * .143f * M.Sin(t * 9));
                Doll(2, -.976f, -.707f, .021f, 1.938f, .677f, true, 0, new Cup { Mask = 7 }, .594f * M.Sin(t * 9));
            }
            else
            {
                uniform = sel;
                if (style > 0)
                for (int side = -1; side <= 1; side += 2)
                    Add(style == 1 ? "themeMint" : style == 2 ? "themePeach" : "themeSky", side * 1.954f, -.309f, .041f, 1.047f, .293f * side);
                bool single = mode == 11;
                Doll(animal, single ? -.165f : .127f, single ? -.776f : -.419f, .015f, single ? 2.102f : 2.381f,
                    yaw + .403f * M.Sin(t * .964f), true, 0, default, 0, true, accessory: gift);
            }
        }
    }
}
