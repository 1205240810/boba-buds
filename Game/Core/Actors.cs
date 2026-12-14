using System;

namespace Boba;

public sealed partial class Scene
{
    int uniform;
    // All joints use Blender local space, with each foot planted independently.
    // Face details stay attached to the neck as it nods. Paws track the carried cup.
    void Doll(int k, float x, float y, float z, float size, float ang, bool crew, float walk = 0, Cup cup = default,
        float shake = 0, bool wave = false, float spin = 0, float run = 0, float joy = 0, float reach = 0, bool disappointed = false, float seed = 0, int accessory = 0, int crate = 0,
        float foam = 0, bool mixer = false, float stunt = 0)
    {
        float time = t + k * .613f + seed;
        float pace = Math.Abs(walk);
        float skid = Math.Min(1, Math.Abs(spin) * 1.6f);
        float breath = M.Sin(time * 3.63f);
        float jump = joy > 0 ? .157f * Math.Max(0, M.Sin(time * 8)) * joy : 0;
        // Keep both hands on the cup through a springing turn. The shadow stays put.
        float turn = 1 - M.Clamp(stunt / .63f, 0, 1);
        if (stunt > 0)
        {
            jump += 2.02f * turn * (1 - turn);
            ang += 2 * MathF.PI * turn * turn * (3 - 2 * turn);
            walk += M.Sin(turn * MathF.PI) * .79f;
        }
        float baseZ = z + size * jump;
        float bob = .014f * breath + .072f * pace + .041f * Math.Abs(shake) - .078f * skid;
        float tilt = walk * .077f + spin * .65f + .03f * M.Sin(time * 2.2f) + .056f * shake;
        float dive = .082f * pace + run * .396f + reach * .173f + .043f * shake - .064f * joy;
        float ax = M.Cos(ang), ay = M.Sin(ang);
        Shadow(x, y, z, .477f * size);
        void Part(string n, float xx, float yy, float zz, float s = 1, float pitch = 0, float roll = 0, float yaw = 0, int color = 0xffffff, float sy = 0, float sz = 0)
        {
            Add(n, x + (ax * xx - ay * yy) * size, y + (ay * xx + ax * yy) * size, baseZ + zz * size, s * size, ang + yaw, pitch, roll, color, 255, sy * size, sz * size);
        }
        float trunkX = .26f * tilt, trunkY = -dive * .34f;
        Part((crew ? "crew" : "guest") + k, -.061f * tilt, .088f * dive, bob, 1, dive, tilt, walk * .103f);
        if (k == 0 || k == 1 || k == 3)
            Part((crew ? "tail" : "tuft") + k, trunkX, .13f + trunkY, .394f + bob, 1, .13f * breath, 0, .56f * M.Sin(time * 5.61f + walk));
        if (crew && uniform > 0)
            Part("necker", trunkX, -.354f + trunkY, .659f + bob, 1, dive, tilt, 0, uniform == 1 ? 0xF06A60 : uniform == 2 ? 0x68C3F9 : 0xFFBD3B);
        float neckX = .719f * tilt, neckY = -.689f * dive, neckZ = .825f + bob - .16f * Math.Abs(dive);
        float nod = dive * .54f + walk * .067f + shake * .13f + .049f * breath + (disappointed ? .219f : 0);
        float roll = tilt * .76f + .058f * M.Sin(time * 3.92f) + .077f * shake + joy * .074f;
        float yaw = (pace < .1f ? .109f : .021f) * M.Sin(time * 2.56f);
        float cx = M.Cos(nod), sx = M.Sin(nod), cy = M.Cos(roll), syny = M.Sin(roll), cz = M.Cos(yaw), sn = M.Sin(yaw);
        void Head(string n, float xx = 0, float yy = 0, float zz = 0, float s = 1, float lean = 0, float a = 0, float height = 0)
        {
            float ny = yy * cx - zz * sx, nz = yy * sx + zz * cx;
            float nx = xx * cy + nz * syny;
            nz = nz * cy - xx * syny;
            Part(n, neckX + nx * cz - ny * sn, neckY + nx * sn + ny * cz, neckZ + nz, s, nod + lean, roll + a, yaw, 0xffffff, 0, height);
        }
        Head((crew ? "face" : "friend") + k);
        if (k == 1)
            Head(crew ? "ears1" : "ears0", 0, 0, .515f, 1, .163f * walk + .057f * breath - .26f * run, .036f * shake);
        if (foam > 0)
        {
            float q = M.Clamp((1.2f - foam) * 3.6f, 0, 1);
            float squeeze = 1 + .116f * M.Sin(q * MathF.PI * 4) * (1-q);
            Head("whip", 0, -.06f, .652f + .51f * (1-q)*(1-q), 1.16f / squeeze, 0,
                .13f * M.Sin(time * 11) * foam, 1.16f * squeeze);
        }
        if (crew && accessory == 0 && foam <= 0)
        {
            if (uniform != 2)
                Head("cap" + k, 0, 0, .597f + .018f * pace, 1, walk * .037f, tilt * .082f);
            if (uniform == 1)
                Head("garland", 0, -.04f, .721f, .94f);
            if (uniform == 2)
                Head("sailhat", 0, -.08f, .543f, 1.08f);
            if (uniform == 3)
                Head("crown", 0, -.046f, .704f, .918f);
        }
        if (!crew && accessory == 1)
        {
            Head("bowler", 0, -.015f, .61f, .898f);
            Part("necker", 0, -.312f, .571f + bob, .831f, 0, 0, 0, 0xE5524A);
        }
        if (!crew && accessory == 2)
        {
            Head("schoolhat", 0, -.038f, .581f, .949f);
            Part("bag", 0, .32f, .494f + bob, .944f);
        }
        if (!crew && accessory == 3)
            Part("umbrella", -.123f, .083f, bob + .027f, 1, .071f, .052f * M.Sin(time * 2.147f));
        if (!crew && accessory == 4)
            Head("garland", 0, -.032f, .576f, 1);
        if (!crew && accessory is >= 5 and <= 8)
        {
            Head(new[] { "garland", "sailhat", "bowler", "crown" }[accessory - 5], 0, -.03f, .614f, 1.08f);
            Part("necker", 0, -.326f, .575f + bob, .904f, 0, 0, 0, new[] { 0xE45366,0x2B80CC,0xEBAB27,0xC854AE }[accessory - 5]);
        }
        if (foam <= 0 && accessory is >= 9 and <= 14)
        {
            int style = accessory - 9;
            Head(new[] { "blackcap", "mangohead", "headset", "artcap", "postcap", "blackcap" }[style],
                 0, -.027f, !crew && k == 2 ? .774f : .603f, !crew && k == 2 ? .811f : .972f, 0, -.084f);
            if (!crew) Part("necker", 0, -.331f, .619f + bob, .941f, 0, 0, 0,
                new[] { 0xA63241, 0xFFAE37, 0xEF5784, 0xFFA24C, 0x24AF9A, 0x2CAF99 }[style]);
            if (!crew && (style == 5 || style == 4)) Part("bag", 0, .314f, .521f + bob, .934f);
            if (style == 5) Head("postpin", 0, -.369f, .73f, 1.047f, 0, -.074f);
        }
        bool frog = k == 2 && !crew;
        float blink = (time * .937f) % (k % 2 == 0 ? 3.141f : 4.072f);
        for (int side = -1; side <= 1; side += 2)
        {
            float a = side * (frog ? .286f : .183f), b = frog ? -.244f : k == 5 ? -.49f : -.444f, h = (frog ? 1.36f : 1.039f) - .825f;
            if (blink < .118f || skid > .2f || joy > .5f && M.Sin(time * 8) > .37f)
                Head("blink", a, b - .006f, h, 1.21f);
            else
                Head((crew ? "stafflook" : "look") + k + (side < 0 ? "a" : "b"), a, b, h, 1, 0, 0, blink < .16f ? .54f : 1);
        }
        Head(disappointed || skid > .2f ? "oops" : joy > .1f || Math.Abs(shake) > .25f ? "laugh" : (crew ? "catmouth" : "mouth") + k, 0, -.478f, .089f);
        // Limb cylinders point down local Z. The two segments meet at a free elbow.
        void Limb(string joint, float u, float v, float w, float u2, float v2, float w2, float unit)
        {
            float a = u2 - u, b = v2 - v, h = w2 - w;
            float d = (float)Math.Sqrt(a * a + b * b + h * h);
            float pitch = (float)Math.Asin(M.Clamp(b / Math.Max(.001f, d), -1, 1));
            float roll = (float)Math.Atan2(-a, -h);
            Part(joint, u, v, w, 1, pitch, roll, 0, 0xffffff, 1, M.Clamp(d / unit, .71f, 1.55f));
        }
        float cupX = shake * .148f + tilt * .172f;
        float cupY = -.576f - dive * .43f - .147f * reach;
        float cupZ = .301f + bob + .087f * pace + .116f * shake + .13f * reach;
        for (int sg = -1; sg <= 1; sg += 2)
        {
            float swing = walk * sg, lift = Math.Max(0, swing);
            float fx = sg * (.17f + .066f * skid);
            float fy = -swing * (.207f + .106f * run) + .101f * run;
            float fz = .127f + .115f * lift + .111f * skid + .062f * run;
            Limb("leg", .161f * sg, .01f, .302f + bob, fx, fy, fz, .175f);
            Part("shoe", fx, fy, fz, 1, .376f * swing + .126f * run, sg * .082f * skid);
            float u = .294f * sg + trunkX, v = -.022f + trunkY, w = .607f + bob;
            float hu = u + sg * (.092f + .04f * breath), hv = v + .246f * swing + .187f * run - .054f, hw = w - .313f + .07f * pace;
            float eu = u + sg * .096f, ev = v + .111f * swing + .125f * run, ew = w - .154f;
            if (crate > 0)
            {
                hu = .386f * sg + trunkX;
                hv = -.585f + trunkY;
                hw = .494f + bob + .036f * walk * sg;
                eu = u + .087f * sg;
                ev = -.301f + trunkY;
                ew = w - .183f;
            }
            else if (cup.Full)
            {
                hu = cupX + .188f * sg + (mixer ? .065f * shake : 0);
                hv = cupY - .041f;
                hw = cupZ + .236f - .064f * shake * sg;
                eu = u + .078f * sg;
                ev = (v + hv) * .5f;
                ew = (w + hw) * .5f - .075f;
            }
            else if (wave && sg == 1 || joy > .4f || skid > .2f)
            {
                float beat = M.Sin(time * 7);
                hu = u + sg * (.279f + .087f * beat);
                hv = v - .348f;
                hw = w + .147f + .14f * beat;
                eu = u + .188f * sg;
                ev = v - .206f;
                ew = w + .014f;
            }
            else if (reach > .02f)
            {
                hv = v - .46f * reach;
                hw = w - .222f + .374f * reach;
                ev = v - .257f * reach;
                ew = w - .111f + .089f * reach;
            }
            Limb("arm", u, v, w, eu, ev, ew, .21f);
            Limb("paw", eu, ev, ew, hu, hv, hw, .179f);
        }
        if (crate > 0)
        {
            Part("cargo" + (crate - 1), trunkX, -.611f + trunkY, .498f + bob, .956f, dive * .206f, walk * .081f);
            if (cup.Full) Part(CupModel(cup), .391f + trunkX, .14f + trunkY, .231f + bob, .654f, 0, .11f * walk);
        }
        else if (cup.Full)
        {
            float a = .38f * shake;
            Part(mixer ? "shakertin" : CupModel(cup), cupX, cupY, cupZ, mixer ? .934f : .771f, 0, a);
            if (cup.Pressed)
                Part(cup.Iced ? "icing" : area == 2 ? "paperwrap" : "stamp", cupX, cupY - (cup.Iced || area == 2 ? 0 : .18f), cupZ + (cup.Iced ? .51f : .244f), .81f, 0, a);
        }
        if (run > .2f)
            Part("speedmark", 0, .511f, .02f, run);
    }
}
