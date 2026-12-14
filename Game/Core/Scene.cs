using System;
using System.Collections.Generic;
namespace Boba
{
    public sealed partial class Scene
    {
        Canvas c;
        float t;
        float[] xs = new float[4], ys = new float[4], aa = new float[4], gait = new float[4];
        bool[] visible = new bool[4];
        public bool NativePhysics;
        public Action<float, float, float, int> Burst;
        public Scene(Canvas canvas)
        {
            c = canvas;
        }
        void Add(string n, float x, float y, float z = 0, float scale = 1, float yaw = 0, float lean = 0, float tilt = 0, int color = 0xffffff, int alpha = 255, float sy = 0, float sz = 0)
           => c.World.Add(new Model(n, x, y, z, scale, yaw, lean, tilt, color, alpha, sy, sz));
        void Shadow(float x, float y, float z, float r, float v = 0)
        {
            float d = v == 0 ? r * .78f : v;
            Add("shade", x + .077f * r, y + .05f * r, z + .01f, r, 0, 0, 0, 0xffffff, 39, d, 1);
            Add("shade", x, y, z + .014f, r * .77f, 0, 0, 0, 0xffffff, 35, d * .77f, 1);
        }
        public static string CupModel(Cup cup)
        {
            if (cup.Sealed)
            {
                int i = Menu.Find(cup.Mask);
                if (i >= 0)
                    return "tea" + i;
            }
            int k = 5;
            while (k > 0 && ((cup.Mask >> k) & 1) == 0)
                k--;
            return "raw" + k;
        }
        int area;
        public float Turn, Zoom = 1;
        public int Area => area;
        public bool Night => area == 3;
        public bool Rain
        {
            get; private set;
        }
        public bool Show
        {
            get; private set;
        }
        public bool PowerOff
        {
            get; private set;
        }
        public int WeatherDay
        {
            get; private set;
        }
        public bool Showcase
        {
            get; private set;
        }
        public void Title(Shop shop)
        {
            t = c.T;
            crowd.Clear();
            area = shop.Progress >= 37 ? 3 : 0;
            uniform = shop.Outfit;
            WeatherDay = 0;
            Showcase = true;
            Rain = Show = PowerOff = false;
            float a = .32f + .03f * M.Sin(t * .34f);
            c.Cam.Set(-3.26f, -1.967f, 2.34f, .474f, a, 82.5f);
            Add("islet", 0, 0);
            Add("storefront", 0, 0);
            Add("pier", -8.96f, -3.91f, -.201f, .934f);
            Add("pier", -.542f, -7.497f, -.15f, 1.244f);
            if (shop.Progress >= 13)
                Add("van", -6.52f, -3.311f, -.139f, .778f, .262f);
            else
                Add("garden", -6.137f, -3.141f, .038f, 1.417f);
            if (shop.Progress >= 25)
                Add("award", 4.124f, -2.804f, 1.176f, .755f);
            if (shop.Progress >= 37)
            {
                for (int n = -2; n <= 2; n++)
                    Add(n % 2 == 0 ? "lamp" : "goldlamp", n * 1.476f, -2.559f, 2.686f, .631f, 0, .169f * M.Sin(t + n));
                Fireworks(-4.885f, 4.026f, 4.679f, .17f);
            }
            for (int i = -1; i <= 1; i += 2)
            {
                Add(i == 1 ? "sakura" : "palmtree", i * 5.283f, 1.382f, .027f, 1.32f, .324f);
                Add("garden", i * 5.092f, -.537f, .034f, 1.476f);
                Add("garden", i * 5.367f, -1.503f, .035f, 1.439f);
            }
            Add("parasol", 5.744f, -3.292f, .007f, .851f, -.327f);
            Add("palmtree", -5.939f, -.19f, .053f, 1.094f, .836f);
            Add("sandbank", -8.738f, 8.652f, -.734f, .538f);
            Add("lighthouse", -8.721f, 8.671f, -.401f, .266f);
            Add("reef", -8.139f, 7.807f, -.646f, .289f);
            Add("boat", 1.573f + M.Sin(t * .191f) * 5, 8.74f, -.688f + .048f * M.Cos(t * 3), 1.126f, .18f, .028f * M.Sin(t));
            Add("sakura", 4.3f, 3.085f, .05f, 1.54f, .359f);
            float[] xx = { -.871f, .887f, 2.737f, -2.695f };
            for (int i = 3; i >= 0; i--)
            {
                float x = xx[i], y = -4.434f - .409f * (i % 2) + .088f * Math.Abs(x);
                Doll(i, x, y, .021f, 1.407f - (i >= 2 ? .132f : 0), a - .152f * x + .046f * M.Sin(i + t * 2), true, 0,
                    i == 0 || i == 2 ? new Cup { Mask = i == 0 ? 7 : 10, Progress = 1 } : default, i == 2 ? .25f * M.Sin(t * 7) : 0, true, 0, 0, i == 1 && M.Sin(t * 1.859f) > 0 ? .984f : 0);
            }
            for (int j = 0; j < 4; j++)
                Gull(-12 + (t * 1.539f + j * 4.864f) % 20, 2.775f + j * 1.3f, 4.835f + .355f * M.Sin(t + j * 6.2f), 1.176f);
            for (int i = 0; i < 17; i++)
            {
                float n = (i * 2.31f + t * .344f) % 9.5f;
                float x = M.Sin(i * 3.78f + t * .24f) * 7, y = M.Cos(i * 6.6f) * 4;
                Add("flower", x, y, 8.2f - n, .184f + .101f * M.Sin(i), i + t, .6f * t, i * .17f);
            }
        }
        public void Room(Shift s, int local, float dt, bool plan, bool desk)
        {
            t = c.T;
            area = s.Chapter;
            uniform = s.Shop.Outfit;
            WeatherDay = s.CurrentDay;
            Showcase = false;
            Rain = s.Script == 15 || s.CurrentDay == 8 || s.CurrentDay == 23;
            Show = !plan && (s.Music || s.Fire > 0);
            PowerOff = s.Broken && !plan;
            var map = s.Map;
            c.Cam.Set(0, .114f, .999f, .86f, 0, Math.Min(66.5f, Math.Min(465 / (map.Half + .356f), 256 / (map.Depth * .761f + 1.87f))));
            if (plan)
            {
                float scale = desk ? 448 / (map.Base + 1.893f + map.Wings) : Math.Min(59, 583 / (map.Half + 1.46f));
                c.Cam.Set(desk ? 350 / scale : 0, .2f + (desk ? 1.3f : 0), 1.22f, desk ? .65f : .643f, desk ? .259f + .044f * M.Sin(t * .388f) : Turn + .067f * M.Sin(t * .43f), desk ? scale : scale * Zoom);
            }
            Surroundings(s, plan);
            Shopfront(s, plan);
            LocalEvent(s, plan);
            if (s.Boss)
            {
                float ax = map.Half - .326f, ay = -map.Depth - 2.987f;
                Doll(new[] { 1, 4, 3, 5 }[area], ax, ay, -.212f, 1.309f, -.614f, false,
                    wave: M.Sin(t * 2.1f) > .422f, joy: s.BossClear ? 1 : 0, accessory: 5 + area);
                Add("relic" + area, ax - 1.244f, ay, .149f + .123f * M.Sin(t * 3), 1.179f, t);
            }
            if (s.Spill > 0 && !plan)
            for (int j = 0; j < 11; j++)
            {
                float x = s.SpillX + M.Sin(j * 2.48f) * .49f * (.3f + j * .066f), y = s.SpillY + M.Cos(j * 2.48f) * .49f;
                Shadow(x, y, .012f, .122f);
                Add("bubble", x, y, .113f + .042f * M.Sin(t * 5.8f + j), .101f);
            }
            for (int j = 0; j < 4; j++)
            {
                var p = j == local && !plan ? LocalPose ?? s.Team[j] : s.Team[j];
                if (!p.Online)
                {
                    visible[j] = false;
                    continue;
                }
                float xx = plan ? -s.Map.Depth * 1.04f + 2.08f * j : p.X, yy = plan ? -s.Map.Depth + .48f : p.Y;
                float a = plan ? .266f * M.Sin(t * .9f + j) : p.Angle;
                if (!visible[j] || plan || M.Len(xx - xs[j], yy - ys[j]) > 2.4f)
                {
                    xs[j] = xx;
                    ys[j] = yy;
                    aa[j] = a;
                    visible[j] = true;
                }
                xs[j] = M.Damp(xs[j], xx, 32, dt);
                ys[j] = M.Damp(ys[j], yy, 32, dt);
                float diff = (float)Math.Atan2(M.Sin(a - aa[j]), M.Cos(a - aa[j]));
                aa[j] += diff * (1 - (float)Math.Exp(-26 * dt));
                gait[j] = M.Damp(gait[j], p.Moving && !plan ? 1 : 0, 24, dt);
                if (j == local && !plan)
                    Add("target", xs[j], ys[j], .044f, .797f + .034f * M.Cos(t * 5));
                Doll(j, xs[j], ys[j], .035f, 1.044f, aa[j], true, gait[j] * M.Sin(t * 15), plan ? default : p.Cup,
                     p.Shaking && !plan ? ShakePose(p, t * 22) : 0, plan && M.Sin(t * 2 + j) > .38f, p.Slip > 0 && !plan ? M.Sin(t * 19) * .77f : 0,
                     !plan && p.Dash > 0 ? 1 : 0, (!plan && s.Afterglow > 0 && p.Served > 0 || !plan && s.Stage == Stage.Report && s.Win) ? .91f : 0,
                     !plan && p.Act > 0 && !p.Shaking ? M.Sin(Math.Min(1, p.Act / .27f) * 3.14f) : 0, false, j * .437f, p.Record.Accessory, plan ? 0 : p.Crate,
                     !plan && p.Gesture == PoseKind.Foam ? p.PoseTime : 0, !plan && p.Shaking,
                     !plan && p.Gesture == PoseKind.Somersault ? p.PoseTime : 0);
                if (!plan) Flourish(p, xs[j], ys[j], .035f, 1.044f, j);
                MixEffects(s, j, dt, plan);
            }
            if (plan)
            {
                crowd.Clear();
                for (int j = 0; j < 4; j++)
                {
                    float spot = 1.63f * j - 2.418f;
                    Doll((j + 3) % 6, spot, -s.Map.Depth - 2.985f, -.274f, 1, 2.754f + M.Sin(t * .51f + j) * .41f, false, 0, default, 0, j == 2);
                }
            }
            if (!plan)
            {
                Customers(s, dt);
                foreach (var flight in s.Throws)
                    if (flight.Active) DrawPass(flight);
            }
            Particles(dt);
        }
        sealed class Customer
        {
            public int Id, Mask; public float X, Y, TX, TY, Life, Exit, Angle;
            public bool Seen, Waiting; public int Accessory;
        }
        readonly List<Customer> crowd = new List<Customer>();
        void Customers(Shift s, float dt)
        {
            foreach (var g in crowd)
                g.Seen = false;
            bool first = crowd.Count == 0;
            void Meet(int id, float x, float y, Order ticket)
            {
                Customer guest = null;
                foreach (var g in crowd)
                if (g.Id == id)
                {
                    guest = g;
                    break;
                }
                if (guest == null)
                {
                    guest = new Customer { X = first ? x : -11.8f, Y = y, Id = id, Angle = 1.6f };
                    crowd.Add(guest);
                }
                guest.Seen = true;
                guest.TX = x;
                guest.TY = y;
                guest.Waiting = ticket != null;
                guest.Accessory = s.Script == 4 && id % 3 == 1 ? 1 : s.Script == 10 ? 2 : s.Script == 15 && id % 2 == 0 ? 3 : s.Chapter == 3 && id % 2 == 0 ? 4 : 0;
                if (ticket != null)
                {
                    guest.Mask = Menu.Drinks[ticket.Recipe].Mask;
                    guest.Life = ticket.Life;
                }
            }
            float front = -s.Map.Depth - 2.904f;
            for (int i = 0; i < s.Queue; i++)
                Meet(s.Number + i + 1, s.Map.X[6] - i * 1.108f, front - .148f * (i % 2), null);
            // Keep a gap by the little guest bell so the recipient is visible in front of the counter.
            float line = s.VisitorCup || s.LeavingWithTea ? 2.187f : .07f;
            for (int i = 0; i < s.Tickets.Count; i++)
                Meet(s.Tickets[i].Id, line + i * 1.267f, front - .096f * (i % 2), s.Tickets[i]);
            for (int j = crowd.Count - 1; j >= 0; j--)
            {
                var v = crowd[j];
                bool leave = !v.Seen;
                if (leave)
                {
                    v.Exit += dt;
                    if (v.Exit > 3.6f || v.X >= 12)
                    {
                        crowd.RemoveAt(j);
                        continue;
                    }
                    v.TY = front - .949f;
                    v.TX = v.Exit < .235f ? v.X : 13;
                }
                float x = v.TX - v.X, y = v.TY - v.Y, d = M.Len(x, y);
                float step = Math.Min(d, dt * (leave ? 4.6f : v.Waiting ? 4.19f : 3.57f));
                if (d > .001f)
                {
                    v.X += x / d * step;
                    v.Y += y / d * step;
                }
                float face = d > .135f ? (float)Math.Atan2(x, -y) : (v.Waiting ? 2.41f : 2.92f) + .24f * M.Sin(t * 1.73f + j);
                float diff = (float)Math.Atan2(M.Sin(face - v.Angle), M.Cos(face - v.Angle));
                v.Angle += diff * (1 - (float)Math.Exp(-13 * dt));
                bool got = leave && v.Life > 1;
                float jump = got && v.Exit < .45f ? M.Sin(v.Exit * 6.98f) * .36f : 0;
                Doll((v.Id + 2) % 6, v.X, v.Y, -.273f + jump, v.Accessory == 2 ? .874f : 1, v.Angle, false, d > .08f ? M.Sin(t * 10 + v.Id) : 0,
                    got ? new Cup { Mask = v.Mask, Progress = 1 } : default, 0, v.Waiting && v.Life <= 12, 0, 0, got ? 1 : 0, 0, leave && !got, v.Id * .314f, v.Accessory);
                if (leave && v.Exit < .87f)
                {
                    var pt = c.Cam.Screen(v.X, v.Y, 1.72f + v.Exit * .74f);
                    if (got)
                        c.Icon(32, pt.X, pt.Y, 35);
                    else
                        c.Text("…", pt.X, pt.Y, 28);
                }
            }
        }
        struct Pop
        {
            public float X, Y, Z, U, V, W, T; public int Kind;
        }
        List<Pop> pops = new List<Pop>(); Random rand = new Random(92);
        public void Splash(float x, float y, float z, int kind)
        {
            if (NativePhysics)
            {
                Burst?.Invoke(x, y, z, kind);
                return;
            }
            for (int k = 0; k < 12; k++)
            {
                float a = (float)rand.NextDouble() * 6.283f;
                pops.Add(new Pop { X = x, Y = y, Z = z, U = M.Cos(a) * 2.47f, V = M.Sin(a) * 2.47f, W = 2.51f + rand.Next(50) * .066f, T = 1.51f, Kind = kind });
            }
        }
        void Particles(float dt)
        {
            for (int j = pops.Count - 1; j >= 0; j--)
            {
                Pop p = pops[j];
                p.T -= dt;
                if (p.T <= 0)
                {
                    pops.RemoveAt(j);
                    continue;
                }
                p.W -= dt * 13;
                p.X += dt * p.U;
                p.Y += dt * p.V;
                p.Z += dt * p.W;
                if (p.Z < .12f)
                {
                    p.Z = .12f;
                    p.W = -p.W * .57f;
                    p.U *= .71f;
                    p.V *= .71f;
                }
                pops[j] = p;
                Add(p.Kind == 0 ? "bubble" : "spark", p.X, p.Y, p.Z, .086f * Math.Min(1, p.T * 3));
            }
        }
    }
}
