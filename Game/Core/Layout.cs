using System;
using System.Collections.Generic;

namespace Boba;

// All distances are shop metres. The host uses the same expanded edges for contact,
// mouse routing, station approach and the visible Blender counter arrangement.
public sealed class Layout
{
    public readonly struct Counter
    {
        public readonly float X, Y, W, D;
        public float L => X - W;
        public float R => X + W;
        public float B => Y - D;
        public float T => Y + D;
        public Counter(float x, float y, float w, float d)
        {
            X = x;
            Y = y;
            W = w;
            D = d;
        }
        public bool Inside(float x, float y) => x > L && x < R && y > B && y < T;
        public bool Cuts(float x, float y, float a, float b)
        {
            float lo = 0, hi = 1;
            return Clip(x, a - x, L + .008f, R - .008f, ref lo, ref hi) && Clip(y, b - y, B + .008f, T - .008f, ref lo, ref hi);
        }
        static bool Clip(float v, float dv, float left, float right, ref float lo, ref float hi)
        {
            if (Math.Abs(dv) < .0001f)
                return v > left && v < right;
            float t1 = (left - v) / dv, t2 = (right - v) / dv;
            lo = Math.Max(lo, Math.Min(t1, t2));
            hi = Math.Min(hi, Math.Max(t1, t2));
            return hi > lo;
        }
        public void Push(ref float x, ref float y, ref float vx, ref float vy)
        {
            if (!Inside(x, y))
                return;
            if (W - Math.Abs(x - X) < D - Math.Abs(y - Y))
            {
                x = x < X ? L : R;
                vx = 0;
            }
            else
            {
                y = y < Y ? B : T;
                vy = 0;
            }
        }
    }
    public readonly int Zone, Wings;
    public readonly float Base, Half, Depth;
    public readonly float[] X = new float[Menu.StationCount], Y = new float[Menu.StationCount];
    public readonly List<Counter> Islands = new();
    readonly List<Point> corners = new();
    readonly float[,] lengths;
    static readonly Layout[,] cache = new Layout[4, 3];
    public static Layout Town { get; } = new Layout(-1, 0);
    public static Layout Get(int day, int wings)
    {
        int zone = Voyage.Zone(day);
        return cache[zone, wings] ??= new Layout(zone, wings);
    }
    Layout(int zone, int wings)
    {
        Zone = zone;
        Wings = wings;
        if (zone == -1)
        {
            Base = Half = 8.35f;
            Depth = 2.77f;
            float[] points = { -6.72f, -2.4f, 2.18f, 6.50f, -7.06f, -3.6f, 0, 3.6f, 7.06f, 4.307f, -4.608f };
            for (int i = 0; i < points.Length; i++)
            {
                X[i] = points[i];
                Y[i] = (Plaza.North(i) ? 1 : -1) * (Depth + .74f);
            }
            lengths = new float[0, 0];
            return;
        }
        Base = new[] { 6.95f, 7.8f, 8.52f, 9.18f }[zone];
        Half = Base + 1.14f * wings;
        Depth = new[] { 2.73f, 3.16f, 3.62f, 3.98f }[zone];
        for (int k = 0; k < 6; k++)
        {
            X[k] = (k - 2.5f) * (Base - .9f) / 2.5f;
            Y[k] = Depth + .95f;
        }
        // The supply shelf sits across from milk and pearls, with the hand-off between
        // the shakers and the right pickup counter. Keep opposite flows in separate lanes.
        X[6] = -.78f * Base;
        X[9] = -.26f * Base;
        X[7] = .26f * Base;
        X[8] = .78f * Base;
        for (int k = 6; k < 10; k++) Y[k] = -Depth - .84f;
        X[10] = -.91f;
        X[11] = .91f;
        Y[10] = Y[11] = .12f;
        void Block(float x, float y, float w, float d)
        {
            var rect = new Counter(x, y, w, d);
            Islands.Add(rect);
            for (int i = -1; i < 2; i += 2)
            for (int j = -1; j < 2; j += 2)
                corners.Add(new Point(x + i * (w + .145f), y + j * (d + .145f)));
        }
        if (zone == 0)
            Block(0, .12f, 2.04f, 1);
        else
        {
            float spread = zone == 1 ? 2.34f : zone == 2 ? 3.35f : 3.72f;
            float stagger = zone == 1 ? 0 : zone == 2 ? .38f : .82f;
            X[10] = -spread;
            X[11] = spread;
            Y[10] = stagger;
            Y[11] = -stagger;
            Block(X[10], Y[10], 1.23f, .98f);
            Block(X[11], Y[11], 1.23f, .98f);
        }
        X[12] = -Half - .45f;
        X[13] = Half + .45f;
        X[14] = -Half - .45f;
        X[15] = Half + .45f;
        Y[12] = Y[13] = zone == 0 ? 0 : -1.72f;
        Y[14] = Y[15] = .73f;
        X[16] = 0;
        Y[16] = -Depth - .84f;
        X[17] = X[18] = 0;
        Y[17] = 1.02f;
        Y[18] = -1.02f;
        if (zone == 2)
            Block(0, 0, .871f, 1.59f);
        lengths = new float[corners.Count, corners.Count];
        for (int i = 0; i < corners.Count; i++)
        for (int j = 0; j < corners.Count; j++)
        {
            var a = corners[i];
            var b = corners[j];
            lengths[i, j] = Clear(a.X, a.Y, b.X, b.Y) ? M.Len(a.X - b.X, a.Y - b.Y) : 1000;
        }
        for (int k = 0; k < corners.Count; k++)
        for (int i = 0; i < corners.Count; i++)
        for (int j = 0; j < corners.Count; j++)
            lengths[i, j] = Math.Min(lengths[i, j], lengths[i, k] + lengths[k, j]);
    }
    public void Constrain(ref float x, ref float y, ref float vx, ref float vy)
    {
        x = M.Clamp(x, -Half, Half);
        y = M.Clamp(y, -Depth, Depth);
        foreach (var r in Islands)
            r.Push(ref x, ref y, ref vx, ref vy);
    }
    public void Approach(Worker p, int k)
    {
        p.Tx = X[k];
        p.Ty = Y[k];
        if (Zone < 0)
            p.Ty = Math.Sign(Y[k]) * (Depth - .24f);
        else if (k < 6)
            p.Ty = Depth - .1f;
        else if (k < 10 || k == 16)
            p.Ty = -Depth + .19f;
        else if (k < 12)
        {
            float side = p.Y < Y[k] ? -1 : 1;
            p.Ty = Y[k] + side * 1.135f;
            if (Zone > 0 && Math.Abs(p.X - X[k]) > 1.39f && Math.Abs(p.Y - Y[k]) < .93f)
            {
                p.Tx = X[k] + Math.Sign(p.X - X[k]) * 1.34f;
                p.Ty = Y[k];
            }
        }
        else if (k < 16)
            p.Tx = Math.Sign(X[k]) * (Half - .6f);
        else
            p.Ty = Math.Sign(Y[k]) * 1.87f;
        float zero = 0;
        Constrain(ref p.Tx, ref p.Ty, ref zero, ref zero);
    }
    bool Clear(float x, float y, float tx, float ty)
    {
        foreach (var r in Islands)
        if (r.Cuts(x, y, tx, ty))
            return false;
        return true;
    }
    public void Waypoint(Worker p, out float x, out float y)
    {
        x = p.Tx;
        y = p.Ty;
        if (Clear(p.X, p.Y, x, y))
            return;
        Span<float> tail = stackalloc float[corners.Count];
        for (int i = 0; i < corners.Count; i++)
        {
            var a = corners[i];
            tail[i] = Clear(a.X, a.Y, p.Tx, p.Ty) ? M.Len(p.Tx - a.X, p.Ty - a.Y) : 1000;
        }
        float best = float.MaxValue;
        for (int i = 0; i < corners.Count; i++)
        {
            var a = corners[i];
            float d = M.Len(p.X - a.X, p.Y - a.Y);
            if (d < .09f || !Clear(p.X, p.Y, a.X, a.Y))
                continue;
            float after = tail[i];
            for (int j = 0; j < corners.Count; j++)
                after = Math.Min(after, lengths[i, j] + tail[j]);
            if (d + after < best)
            {
                x = a.X;
                y = a.Y;
                best = d + after;
            }
        }
    }
}

public partial class Shift
{
    public int CurrentDay => Stage == Stage.Plan ? Shop.Day : StartDay;
    public int Chapter => Voyage.Zone(CurrentDay);
    public int Script => Story.Script;
    public Episode Story => Voyage.Get(CurrentDay);
    public Layout Map => Layout.Get(CurrentDay, Shop.Expansion);
    public Layout Navigation => Stage == Stage.Plan ? Layout.Town : Map;
    public float Half => Map.Half;
    public void ClampBody(Worker p) => Navigation.Constrain(ref p.X, ref p.Y, ref p.Vx, ref p.Vy);
    public void Target(Worker p, Keys key)
    {
        int k = key.Station;
        if (k >= 0 && (Stage == Stage.Plan ? k >= Plaza.Count : !Unlocked(k)))
            return;
        p.Auto = k;
        p.Walking = true;
        if (k < 0)
        {
            p.Tx = key.Tx;
            p.Ty = key.Ty;
            float zero = 0;
            Navigation.Constrain(ref p.Tx, ref p.Ty, ref zero, ref zero);
        }
        else
            Navigation.Approach(p, k);
    }
}
