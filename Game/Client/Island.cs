using System;
using System.IO;
using System.Collections.Generic;
using Godot;
using GFile = Godot.FileAccess;
using Environment = Godot.Environment;

namespace Boba;

public partial class Island : Node3D
{
    readonly Canvas canvas = new();
    Interface hud;
    WorldApp app;
    Camera3D camera;
    Frame keys = new();
    string[] args;
    string photo;
    int ticks, exitCode;
    double untilExit = -1;
    readonly AudioStreamPlayer[] arrangements = new AudioStreamPlayer[4];
    int audibleSerial;
    readonly AudioStreamPlayer[] score = new AudioStreamPlayer[4];
    readonly float[] gain = new float[4];
    readonly Dictionary<Sound, AudioStreamPlayer> sounds = new();
    bool qa;
    Input.CursorShape cursor;

    public static Color Swatch(int value, int alpha = 255) => Color.Color8((byte)(value >> 16), (byte)(value >> 8), (byte)value, (byte)alpha);
    public static Vector3 Pos(float x, float y, float z) => new(x, z, -y);
    public static MemoryStream Blob(string name) => new(GFile.GetFileAsBytes("res://Art/" + name), false);
    string Value(string name)
    {
        int i = Array.IndexOf(args, "--" + name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : "";
    }
    public override void _Ready()
    {
        GetTree().AutoAcceptQuit = false;
        args = OS.GetCmdlineUserArgs();
        photo = Value("shot");
        qa = photo != "" || Array.IndexOf(args, "--bot") >= 0;
        canvas.Load(Blob("glyphs.bin"));
        app = new WorldApp(canvas, args);
        if (!qa && DisplayServer.GetName() != "headless")
        {
            FitDesktop();
            app.CopyInvite = text =>
            {
                if (!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))
                    return false;
                DisplayServer.ClipboardSet(text);
                return true;
            };
        }
        LoadArt();
        SetupLighting();
        CreateBodies();
        app.Scene.NativePhysics = true;
        app.Scene.Burst = Scatter;
        var layer = new CanvasLayer { Name = "店铺界面" };
        AddChild(layer);
        hud = new Interface { Name = "绘本", Layout = canvas };
        layer.AddChild(hud);
        Playthrough.Init(args);
        if (!qa || Array.IndexOf(args, "--audio-test") >= 0)
            InitAudio();
        GD.Print("ISLAND_READY ", Engine.GetVersionInfo()["string"], " maps/models ", batches.Count, " ", ProjectSettings.GetSetting("physics/3d/physics_engine"));
    }
    void FitDesktop()
    {
        var window = GetWindow();
        if (window.Mode != Window.ModeEnum.Windowed)
            return;
        var area = DisplayServer.ScreenGetUsableRect(window.CurrentScreen);
        int units = Math.Min((area.Size.X - 32) / 16, (area.Size.Y - 68) / 9);
        if (units <= 0 || window.Size.X <= units * 16 && window.Size.Y <= units * 9)
            return;
        window.Size = new Vector2I(16 * units, 9 * units);
        window.Position = area.Position + (area.Size - window.Size) / 2;
    }
    void InitAudio()
    {
        AudioStreamPlayer Track(string name, float db)
        {
            var p = new AudioStreamPlayer { Name = name, Stream = GD.Load<AudioStream>("res://Art/" + name + ".wav"), VolumeDb = db, MaxPolyphony = 4 };
            AddChild(p);
            return p;
        }
        foreach (Sound e in Enum.GetValues<Sound>())
            sounds[e] = Track(e.ToString(), -5f);
        string[] names = { "lantern", "SaltAir", "RailWaltz", "Fireflies" };
        for (int i = 0; i < names.Length; i++)
        {
            arrangements[i] = Track("StreetJam"+i, -6.3f);
            var music = score[i] = Track(names[i], -70f);
            music.MaxPolyphony = 1;
            if (music.Stream is AudioStreamWav wav)
            {
                wav.LoopEnd = (int)Math.Round(wav.GetLength() * wav.MixRate);
                wav.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
            }
        }
        app.Sfx = e =>
        {
            var player = sounds[e];
            if (e == Sound.Pour || e == Sound.Pass || e == Sound.Shake)
                player.PitchScale = .973f + .055f * dice.NextSingle();
            player.Play();
        };
    }
    void AudioMix(float dt)
    {
        if (score[0] == null)
            return;
        int main = app.Scene.Area;
        var band = app.Game.Street;
        bool playing = app.Scene.OnBandstand && band.Live && !app.Muted;
        for (int i = 0; i < arrangements.Length; ++i)
        {
            var tune = arrangements[i];
            if (!playing || band.Area != i)
            {
                if (tune.Playing) tune.Stop();
                continue;
            }
            // Join mid-bar, and resync only after a pause or a large network stall.
            if (!tune.Playing || audibleSerial != band.Serial)
            {
                tune.Play(band.Time);
                audibleSerial = band.Serial;
            }
            else if (Math.Abs(tune.GetPlaybackPosition() - band.Time) > .184f)
                tune.Seek(band.Time);
        }
        for (int i = 0; i < 4; i++)
        {
            var p = score[i];
            float target = app.Muted || i != main ? 0 : app.Scene.PowerOff ? .046f : app.Scene.OnBandstand && app.Scene.Show ? .065f : app.Scene.Show ? .48f : app.Screen == 2 && app.Game.Stage == Stage.Open ? .309f : .337f;
            gain[i] = Mathf.MoveToward(gain[i], target, dt * (app.Muted ? 3 : .465f));
            if (gain[i] > .0001f)
            {
                if (!p.Playing)
                    p.Play();
                p.VolumeDb = Mathf.LinearToDb(gain[i]);
            }
            else if (p.Playing)
                p.Stop();
        }
        if (qa && ticks == 8)
            GD.Print("AUDIO_TEST ", sounds.Count, " effects, ", score.Length, " scores, street=",arrangements[main].Playing," active=", score[main].Playing, " loop=", ((AudioStreamWav)score[main].Stream).LoopEnd);
    }
    public override void _Input(InputEvent input)
    {
        if (input is InputEventMouseButton mb && mb.Pressed)
        {
            if (mb.ButtonIndex == MouseButton.WheelUp)
                keys.Wheel++;
            if (mb.ButtonIndex == MouseButton.WheelDown)
                keys.Wheel--;
            keys.Click |= mb.ButtonIndex == MouseButton.Left;
            keys.Right |= mb.ButtonIndex == MouseButton.Right;
            keys.MouseX = mb.Position.X;
            keys.MouseY = mb.Position.Y;
        }
        if (input is InputEventMouseMotion mo && mo.ButtonMask.HasFlag(MouseButtonMask.Left))
            keys.Turn += mo.Relative.X;
        if (input is not InputEventKey k || !k.Pressed)
            return;
        if (k.Keycode == Key.Backspace)
            keys.Backspace = true;
        if (k.Keycode == Key.V && (k.CtrlPressed || k.MetaPressed) && app?.Screen is 1 or 3)
            keys.Type += DisplayServer.ClipboardGet().Trim();
        else if (k.Unicode >= 32 && k.Unicode < 127)
            keys.Type += (char)k.Unicode;
        if (k.Echo)
            return;
        switch (k.Keycode)
        {
            case Key.F8:
                keys.Shutter = true;
                break;
            case Key.R:
                keys.Beat = true;
                break;
            case Key.B:
                keys.Album = true;
                break;
            case Key.T:
                keys.Ready = true;
                break;
            case Key.E:
                keys.Use = true;
                break;
            case Key.Space:
                keys.Dash = true;
                break;
            case Key.H:
                keys.Compact = true;
                break;
            case Key.F:
                keys.Rally = true;
                break;
            case Key.Q:
                keys.Toss = true;
                break;
            case Key.X:
                keys.Dump = true;
                break;
            case Key.Escape:
                keys.Cancel = true;
                break;
            case Key.Enter:
            case Key.KpEnter:
                keys.Enter = true;
                break;
            case Key.P:
                keys.Toggle = keys.Portrait = true;
                break;
            case Key.M:
                keys.Mute = true;
                break;
            case Key.F1:
                keys.Next = true;
                break;
            case Key.F11:
                GetWindow().Mode = GetWindow().Mode == Window.ModeEnum.Fullscreen ? Window.ModeEnum.Windowed : Window.ModeEnum.Fullscreen;
                break;
        }
        int n = (int)k.Keycode - 49;
        if (n >= 0 && n < 6)
            keys.Ping = n;
    }
    Frame GetInput()
    {
        var f = keys;
        keys = new Frame();
        var mouse = GetViewport().GetMousePosition();
        if (!f.Click && !f.Right)
        {
            f.MouseX = mouse.X;
            f.MouseY = mouse.Y;
        }
        if (qa)
        {
            f.MouseX = f.MouseY = -500;
            return f;
        }
        static bool Is(Key k) => Input.IsKeyPressed(k);
        f.Hold = Is(Key.E);
        f.Tab = Is(Key.Tab);
        f.DX = ((Is(Key.D) || Is(Key.Right)) ? 1 : 0) - ((Is(Key.A) || Is(Key.Left)) ? 1 : 0);
        f.DY = ((Is(Key.W) || Is(Key.Up)) ? 1 : 0) - ((Is(Key.S) || Is(Key.Down)) ? 1 : 0);
        return f;
    }
    partial void Direct(ref Frame f);
    partial void Compose();
    public override void _Process(double delta)
    {
        if (untilExit >= 0)
        {
            untilExit -= delta;
            if (untilExit <= 0)
                GetTree().Quit(exitCode);
            return;
        }
        float dt = photo != "" ? 1f / 60 : Math.Min(.085f, (float)delta);
        if (Array.IndexOf(args, "--bot") >= 0 && Array.IndexOf(args, "--physics") >= 0 && ticks > 3)
        {
            TestPhysics();
            return;
        }
        Frame f = Playthrough.Running ? Playthrough.Next(app, dt) : GetInput();
        Direct(ref f);
        BindWorld();
        app.Update(f, dt);
        Compose();
        FollowBodies();
        if (app.Quit)
        {
            CloseIsland();
            return;
        }
        AudioMix(dt);
        if (!qa)
        {
            var shape = canvas.Hover == 1 ? Input.CursorShape.PointingHand : Input.CursorShape.Arrow;
            if (cursor != shape)
            {
                cursor = shape;
                Input.SetDefaultCursorShape(shape);
            }
        }
        RenderWorld();
        if (qa && Array.IndexOf(args, "--clean") >= 0)
            hud.Visible = false;
        hud.QueueRedraw();
        ticks++;
        if (app.PrintRequested && (!qa || Playthrough.Running) && DisplayServer.GetName() != "headless")
            PrintPortrait(app);
        if (Playthrough.Running && !string.IsNullOrEmpty(Playthrough.Photo))
        {
            if (DisplayServer.GetName() != "headless")
                Capture(Playthrough.Photo, false);
            Playthrough.Photo = "";
        }
        if (photo != "" && ticks == (int.TryParse(Value("frames"), out int n) ? Math.Max(n, 3) : 32))
            Capture(photo, true);
    }
    async void PrintPortrait(WorldApp origin)
    {
        try
        {
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var frame = GetViewport().GetTexture().GetImage();
            string folder = Path.Combine(Storage.Folder, "Photos");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "Boba-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".png");
            origin.PrintFinished(!File.Exists(path) && frame.SavePng(path) == Error.Ok);
        }
        catch (Exception) { origin.PrintFinished(false); }
    }
    async void Capture(string path, bool quit)
    {
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var image = GetViewport().GetTexture().GetImage();
        var result = image.SavePng(path);
        GD.Print("PHOTO ", path, " ", result);
        if (quit)
            CloseIsland(result == Error.Ok ? 0 : 1);
    }
    void CloseIsland(int result = 0)
    {
        if (untilExit >= 0)
            return;
        exitCode = result;
        if (score[0] == null)
        {
            GetTree().Quit(result);
            return;
        }
        foreach (var player in arrangements)
        {
            player.Stop();
            player.Stream = null;
        }
        foreach (var player in score)
        {
            player.Stop();
            player.Stream = null;
        }
        foreach (var player in sounds.Values)
        {
            player.Stop();
            player.Stream = null;
        }
        untilExit = .19;
    }
    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest)
            CloseIsland();
    }
    public override void _ExitTree()
    {
        if (qa)
            GD.Print("JOLT_CONTACTS ", impacts);
        app?.Dispose();
    }
}
