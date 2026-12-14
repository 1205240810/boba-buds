using System;
using System.IO;
using System.Collections.Generic;
namespace Boba
{
    public struct Point
    {
        public float X, Y;
        public Point(float x, float y)
        {
            X = x;
            Y = y;
        }
    }
    public sealed class View
    {
        public float X, Y, Z, Pitch, Yaw, Scale;
        public void Set(float x, float y, float z, float pitch, float yaw, float scale)
        {
            X = x;
            Y = y;
            Z = z;
            Pitch = pitch;
            Yaw = yaw;
            Scale = scale;
        }
        public Point Screen(float x, float y, float z)
        {
            float c = M.Cos(Yaw), s = M.Sin(Yaw);
            float a = (x - X) * c + (y - Y) * s, b = (y - Y) * c - (x - X) * s;
            return new Point(720 + a * Scale, 405 - (b * M.Sin(Pitch) + (z - Z) * M.Cos(Pitch)) * Scale);
        }
        public Point Floor(float sx, float sy)
        {
            float a = (sx - 720) / Scale, b = ((405 - sy) / Scale + Z * M.Cos(Pitch)) / M.Sin(Pitch);
            return new Point(X + a * M.Cos(Yaw) - b * M.Sin(Yaw), Y + a * M.Sin(Yaw) + b * M.Cos(Yaw));
        }
    }
    public struct Model
    {
        public string Name;
        public float X, Y, Z, S, T, U, Yaw, Lean, Tilt; public int Color, Alpha;
        public Model(string name, float x, float y, float z, float s = 1, float yaw = 0, float lean = 0, float tilt = 0, int color = 0xffffff, int alpha = 255, float sy = 0, float sz = 0)
        {
            Name = name;
            X = x;
            Y = y;
            Z = z;
            S = s;
            T = sy == 0 ? s : sy;
            U = sz == 0 ? s : sz;
            Yaw = yaw;
            Lean = lean;
            Tilt = tilt;
            Color = color;
            Alpha = alpha;
        }
    }
    public class MeshData
    {
        public string Name; public float[] Pos, Normals; public byte[] Colors; public int[] Index;
        public static IEnumerable<MeshData> Read(string path) => Read(File.OpenRead(path));
        public static IEnumerable<MeshData> Read(Stream stream)
        {
            using (var r = new BinaryReader(stream))
            {
                if (new string(r.ReadChars(4)) != "TEA2")
                    throw new InvalidDataException();
                int count = r.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    string n = new string(r.ReadChars(r.ReadByte()));
                    int vc = r.ReadInt32(), tc = r.ReadInt32();
                    var data = new MeshData { Name = n, Pos = new float[vc * 3], Normals = new float[vc * 3], Colors = new byte[vc * 4], Index = new int[tc * 3] };
                    for (int j = 0; j < vc; j++)
                    {
                        int p = j * 3;
                        data.Pos[p] = r.ReadSingle();
                        data.Pos[p + 1] = r.ReadSingle();
                        data.Pos[p + 2] = r.ReadSingle();
                        float a = r.ReadSingle(), b = r.ReadSingle(), c = r.ReadSingle();
                        data.Normals[p] = a;
                        data.Normals[p + 1] = b;
                        data.Normals[p + 2] = c;
                        for (int k = 0; k < 4; k++)
                            data.Colors[j * 4 + k] = r.ReadByte();
                    }
                    for (int j = 0; j < tc * 3; j++)
                        data.Index[j] = r.ReadInt32();
                    yield return data;
                }
            }
        }
    }
    public struct Quad
    {
        public float X, Y, W, H, U, V, A, B; public int Color, Alpha, Card;
        public Quad(float x, float y, float w, float h, float u, float v, float a, float b, int c, int alpha)
        {
            X = x;
            Y = y;
            W = w;
            H = h;
            U = u;
            V = v;
            A = a;
            B = b;
            Card = 0;
            Color = c;
            Alpha = alpha;
        }
    }
    public sealed class Frame
    {
        public float MouseX, MouseY, DX, DY, Wheel, Turn;
        public bool Beat, Album, Ready, Portrait, Shutter, Click, Right, Use, Hold, Dash, Toss, Dump, Cancel, Enter, Backspace, Toggle, Settings, Tab, Mute, Next, Rally, Compact, Drag;
        public string Type = ""; public int Ping = -1;
        public bool Over(float x, float y, float w, float h) => MouseX >= x && MouseX < x + w && MouseY >= y && MouseY < y + h;
    }
    public sealed class Canvas
    {
        public const int Ink = 0x443033, Subtle = 0x86615B, Paper = 0xFFF8E9, White = 0xffffff, Cream = 0xFFEAC0, Gold = 0xFFC642, Coral = 0xFA725C, Teal = 0x24B59A, Deep = 0x146D66;
        public List<Model> World = new List<Model>(480);
        public List<Quad> Quads = new List<Quad>(4000);
        public View Cam = new View(); public Frame F = new Frame();
        public int Hover;
        public float T;
        public bool Ate; public Action<Sound> Play;
        public struct UV
        {
            public int X, Y, W, H, Advance;
        }
        public Dictionary<int, UV> Atlas = new Dictionary<int, UV>();
        public void Load(string dir) => Load(File.OpenRead(Path.Combine(dir, "glyphs.bin")));
        public void Load(Stream stream)
        {
            using (var r = new BinaryReader(stream))
            {
                int total = r.ReadInt32();
                for (int j = 0; j < total; j++)
                {
                    int key = r.ReadInt32();
                    Atlas[key] = new UV { X = r.ReadUInt16(), Y = r.ReadUInt16(), W = r.ReadUInt16(), H = r.ReadUInt16(), Advance = r.ReadUInt16() };
                }
            }
        }
        public void Begin(Frame f, float t)
        {
            F = f;
            T = t;
            World.Clear();
            Quads.Clear();
            Ate = false;
            Hover = 0;
        }
        public void Photo(int index, float x, float y, float w, float h, int alpha = 255)
        {
            const float width = 1536, height = 1024;
            float ratio = Math.Min(width / w, height / h);
            float a = w * ratio, b = h * ratio;
            Quads.Add(new Quad(x, y, w, h, (width-a)/2, (height-b)/2, a, b, White, alpha) { Card = index + 1 });
        }
        public void Sprite(int id, float x, float y, float w, float h, int c = White, int alpha = 255)
        {
            if (!Atlas.TryGetValue(id, out UV s))
                return;
            Quads.Add(new Quad(x, y, w, h, s.X, s.Y, s.W, s.H, c, alpha));
        }
        public void Icon(int id, float x, float y, float size, int color = White, int alpha = 255) => Sprite(-id, x - size / 2, y - size / 2, size, size, color, alpha);
        public void Box(float x, float y, float w, float h, int c, int alpha = 255)
        {
            if (w <= 0 || h <= 0)
                return;
            var p = Atlas[0];
            Quads.Add(new Quad(x, y, w, h, p.X + 48, p.Y + 48, 1, 1, c, alpha));
        }
        public void Round(float x, float y, float w, float h, float radius, int c, int alpha = 255)
        {
            if (w <= .01f || h <= .01f)
                return;
            float r = Math.Min(radius, Math.Min(w, h) * .5f);
            if (r < .75f)
            {
                Box(x, y, w, h, c, alpha);
                return;
            }
            var tex = Atlas[0];
            float u = tex.X, v = tex.Y;
            if (w > r * 2)
                Box(x + r, y, w - r * 2, h, c, alpha);
            if (h > r * 2)
            {
                Box(x, y + r, r, h - 2 * r, c, alpha);
                Box(x + w - r, y + r, r, h - 2 * r, c, alpha);
            }
            Quads.Add(new Quad(x, y, r, r, u, v, 48, 48, c, alpha));
            Quads.Add(new Quad(x + w - r, y, r, r, u + 48, v, 48, 48, c, alpha));
            Quads.Add(new Quad(x, y + h - r, r, r, u, v + 48, 48, 48, c, alpha));
            Quads.Add(new Quad(x + w - r, y + h - r, r, r, u + 48, v + 48, 48, 48, c, alpha));
        }
        public void Panel(float x, float y, float w, float h, float r = 24, int c = Paper, int border = Ink, float edge = 3, float lift = 5)
        {
            if (lift > 0)
                Round(x + 1, y + lift + 4, w, h, r, 0x4C3136, 56);
            Round(x, y, w, h + lift, r, border);
            Round(x + edge, y + edge, w - 2 * edge, h - 2 * edge, r - edge, c);
        }
        public void Bar(float x, float y, float w, float h, float value, int color = Teal, int bg = 0xE9D8B9)
        {
            Round(x, y, w, h, h * .5f, bg);
            Round(x, y, w * M.Clamp(value, 0, 1), h, h * .5f, color);
        }
        public float Width(string s, float size)
        {
            float sum = 0;
            foreach (char c in s)
                sum += Atlas.TryGetValue(c, out UV p) ? p.Advance : 48;
            return sum * size / 48;
        }
        // align: -1 left, 0 center, 1 right. Y denotes optical text center.
        public void Text(string text, float x, float y, float size = 22, int c = Ink, int align = 0, int alpha = 255, float fit = 0)
        {
            if (string.IsNullOrEmpty(text))
                return;
            float w = Width(text, size);
            if (fit > 0 && w > fit)
            {
                size *= fit / w;
                w = fit;
            }
            x -= w * (align + 1) * .5f;
            float scale = size / 48;
            foreach (char a in text)
            {
                if (!Atlas.TryGetValue(a, out UV s))
                    s = Atlas['?'];
                if (a != ' ')
                    Quads.Add(new Quad(x + (s.Advance - s.W) * scale * .5f, y - s.H * scale * .5f, s.W * scale, s.H * scale, s.X, s.Y, s.W, s.H, c, alpha));
                x += s.Advance * scale;
            }
        }
        public bool Tap(float x, float y, float w, float h, bool act = true)
        {
            if (!act || Ate || !F.Over(x, y, w, h))
                return false;
            Hover = 1;
            if (!F.Click)
                return false;
            Ate = true;
            Play?.Invoke(Sound.Click);
            return true;
        }
        public bool Button(string label, float x, float y, float w, float h, int color = Teal, int size = 24, int icon = 0, bool enabled = true, int fg = -1)
        {
            bool over = enabled && F.Over(x, y, w, h);
            float dy = over ? -3 : 0;
            int tc = fg >= 0 ? fg : color == Teal || color == Deep || color == Coral ? White : Ink;
            if (!enabled)
            {
                color = 0xE2D8C7;
                tc = 0xA59582;
            }
            Panel(x, y + dy, w, h, Math.Min(24, h * .42f), color, enabled ? Ink : 0xB6A590, h > 41 ? 3 : 2, over ? 6 : 3);
            float offset = icon > 0 ? h * .32f : 0;
            if (icon != 0)
                Icon(icon, x + 12 + h * .304f, y + dy + h / 2, h * .675f);
            Text(label, x + w * .5f + offset, y + dy + h * .493f, size, tc, 0, 255, w - 14 - offset * 2);
            return Tap(x, y, w, h, enabled);
        }
        public bool Circle(int icon, float x, float y, float size, int color = Paper)
        {
            bool over = F.Over(x - size / 2, y - size / 2, size, size);
            float d = over ? -2 : 0;
            Panel(x - size / 2, y - size / 2 + d, size, size, size / 2, color, Ink, 2.5f, 3);
            Icon(icon, x, y + d, size * .62f);
            return Tap(x - size / 2, y - size / 2, size, size);
        }
    }
}
