using System;

namespace Boba;
public sealed partial class Scene
{
    // A little stage on the island, viewed with the same camera as the wardrobe.
    // Props and people are posed separately, including the returning courier's badge.
    public void StoryStage(Shop shop, int zone, int visitor = -1, bool celebrated = false)
    {
        SetShow(shop, zone);
        bool caller = visitor >= 0;
        float yaw = .144f + .051f * M.Sin(t * .619f);
        c.Cam.Set(3.47f, .034f, caller ? 1.279f : .531f, .374f, yaw, 111f);
        Add("islet", 0, -.081f, -.024f, .838f);
        if (zone == 0)
        {
            Add("sakura", -2.591f, 2.26f, .039f, 1.091f);
            Add("postoffice", 2.185f, 2.132f, 0, 1.338f, -.408f);
            Add("tree", 4.273f, 1.946f, 0, 1.492f);
        }
        else if (zone == 1)
        {
            Add("palmtree", -2.456f, 1.722f, .018f, .979f);
            Add("lighthouse", 2.485f, 2.46f, .025f, .857f);
            Add("boat", -6 + (1.2f * t) % 15, 6.952f, -.691f + .065f * M.Sin(t * 3), 1.121f);
        }
        else if (zone == 2)
        {
            Add("clocktower", 2.887f, 1.437f, -.019f, 1.251f);
            Add("tree", -2.732f, 1.977f, .008f, 1.04f);
            for (int j = -2; j <= 2; j++) Add("track", j * 6.44f, 3.125f, -.099f);
            Train(-9.462f + t * 2.624f % 29, 3.125f, .051f, 1.032f);
        }
        else
        {
            Add("sakura", -2.741f, 2.216f, -.045f, 1.084f);
            Add("pavilion", 2.778f, 2.211f, .034f, 1.124f);
            for (int j = -2; j < 3; j++)
                Add("goldlamp", j * 1.281f, 1.654f, 3.266f + .081f * j * j + .066f * M.Sin(t * 2 + j), .978f, 0, .16f * M.Sin(t + j));
            Show = true;
            Fireworks(1.011f, 3.244f, 3.492f, .4f);
        }
        for (int j = -2; j <= 2; j++) Add("garden", 1.18f * j, 1.186f, .012f, 1.294f);
        if (!caller) Add("medalflag", -2.362f, .448f, 0, .937f, .071f + .063f * M.Sin(t * 3));
        var g = caller ? Visitor.Book[visitor] : null;
        int k = caller ? g.Animal : new[] { 1,4,3,5 }[zone];
        int hat = caller ? g.Hat : zone + 5;
        float size = caller ? 1.906f : 1.555f;
        float X = caller ? -.868f : -.807f, Y = -.764f;
        float sway = .263f + .158f * M.Sin(t * .872f);
        Doll(k, X, Y, .015f, size, sway, false, wave: M.Sin(t * 1.714f) > .16f,
             joy: celebrated ? .72f : 0, disappointed: caller && !celebrated && visitor is 1 or 4, accessory: hat);
        const float px = 1.349f, py = -.704f;
        const float stand = 1.238f;
        Add("medalstand", px, py, .016f, stand, .11f);
        float z = 1.223f + .014f * M.Sin(t * 2.39f);
        float turn = yaw + .336f * M.Sin(t * 1.31f);
        if (caller)
        {
            Add("tea" + g.Recipe, px, py, z, 1.731f, turn);
            if (visitor == 5 || visitor == 3) Add("airmail", 1.463f, -1.162f, 1.478f, 1.512f, -.037f, -.264f);
        }
        else Add("relic" + zone, px, py, z, 1.669f, turn);
        for (int j = 0; j < 10; j++)
        {
            float angle = j * 2.393f + .869f * t;
            float h = (j * .611f + .326f * t) % 1;
            Add("spark", px + .667f * M.Sin(angle), py + .66f * M.Cos(angle), 1.093f + 1.628f * h, .102f * M.Sin(3.14159f * h));
        }
    }
}
