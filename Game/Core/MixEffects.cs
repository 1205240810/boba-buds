using System;
namespace Boba;

public sealed partial class Scene
{
    readonly Cup[] previous = new Cup[4];
    readonly int[] nozzle = new int[4];
    readonly float[] pouring = new float[4], sealedAt = new float[4];

    // Whipped topping, tea, milk and pearls all start at the jar spout.
    // Observe changes in the replicated cup, so remote players see the same actions.
    void MixEffects(Shift s, int j, float dt, bool plan)
    {
        Worker p = s.Team[j];
        var held = p.Cup;
        if (plan || !held.Full)
        {
            previous[j] = default;
            pouring[j] = sealedAt[j] = 0;
            return;
        }
        int delta = held.Mask & ~previous[j].Mask;
        if (delta != 0 && !held.Sealed && p.Act > 0)
        {
            for (int k = 0; k < 6; k++)
            {
                if (delta != 1 << k || M.Len(s.Map.X[k] - p.X, s.Map.Y[k] - p.Y) > 1.8f) continue;
                nozzle[j] = k;
                pouring[j] = .31f;
            }
        }
        if (held.Sealed && !previous[j].Sealed && previous[j].Progress > 0)
            sealedAt[j] = .42f;
        previous[j] = held;
        float reach = .595f + .172f * M.Sin(M.Clamp(p.Act / .27f, 0, 1) * MathF.PI);
        float x = xs[j] + M.Sin(aa[j]) * reach, y = ys[j] - M.Cos(aa[j]) * reach;
        float lip = .802f + .157f * (reach - .595f) / .172f;
        if (pouring[j] > 0)
        {
            int k = nozzle[j];
            float ox = s.Map.X[k], oy = s.Map.Y[k] - .419f, oz = 1.258f;
            float a = 1 - pouring[j] / .31f;
            int pieces = k == 2 ? 4 : 10;
            for (int n = 0; n < pieces; n++)
            {
                float u = (a - .31f * n / pieces) / .62f;
                if (u < 0 || u > 1) continue;
                float r = k == 2 ? .069f : .044f + .012f * M.Sin(3.14f * u);
                float px = ox + (x - ox) * u, py = oy + (y - oy) * u, z = oz + (lip - oz) * u * u;
                Add(k == 2 ? "bubble" : "puff", px, py, z, r, color: k == 2 ? 0xffffff : Menu.Colors[k], sz: k == 2 ? r : r * 1.62f);
            }
            for (int n = 0; n < 5; n++)
            {
                float u = 2 * a - 1 - .028f * n;
                if (u <= 0) continue;
                float angle = n * 2.77f, r = .09f + .29f * u;
                Add("puff", x + r * M.Cos(angle), y + r * M.Sin(angle), lip + .72f * u * (1 - u), .053f * (1 - u), color: Menu.Colors[k]);
            }
            pouring[j] -= dt;
        }
        if (sealedAt[j] <= 0) return;
        float g = 1 - sealedAt[j] / .42f;
        for (int n = 0; n < 7; n++)
        {
            float angle = n * .8976f + .45f * g, r = .18f + g * .54f;
            float px = x + r * M.Cos(angle), py = y + r * M.Sin(angle);
            float h = lip + .086f + .331f * g + .061f * (n % 3), size = .052f * M.Sin(MathF.PI * g) + .002f;
            Add("spark", px, py, h, size, sz: size * 2.73f);
            Add("spark", px, py, h, size * 2.19f, sy: size, sz: size);
        }
        sealedAt[j] -= dt;
    }

    void DrawPass(Toss flight)
    {
        float a = 1 - flight.Remaining / flight.Duration;
        float x = flight.X + (flight.EndX - flight.X) * a;
        float y = flight.Y + (flight.EndY - flight.Y) * a;
        // Same gravity as the Jolt scene. Rotate about the body of the drink instead of its base.
        float h = 6.25f * flight.Duration * flight.Duration * a * (1 - a);
        float z = 1.02f + h - .045f * a;
        float spin = flight.Drink.Sealed ? 2 * MathF.PI * a : .176f * M.Sin(a * MathF.PI * 2);
        float dx = M.Sin(spin), dz = M.Cos(spin);
        Shadow(x, y, .012f, .185f + h * .056f);
        Add(CupModel(flight.Drink), x - dx * .242f, y, z - dz * .242f, .884f, tilt: spin);
        if (flight.Drink.Pressed)
        {
            string prop = flight.Drink.Iced ? "icing" : area == 2 ? "paperwrap" : "stamp";
            float attachment = flight.Drink.Iced ? .212f : -.024f;
            Add(prop, x + dx * attachment, y - (prop == "stamp" ? .198f : 0), z + dz * attachment, .914f, tilt: spin);
        }
    }
}
