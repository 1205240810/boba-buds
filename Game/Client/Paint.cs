using System;
using System.Collections.Generic;
using Godot;
using Environment = Godot.Environment;

namespace Boba;

public partial class Island
{
    sealed class Batch
    {
        public ArrayMesh Mesh;
        public MultiMesh Data;
        public MultiMeshInstance3D Node;
        public List<Model> Instances = new(8);
    }
    readonly Dictionary<string, Batch> batches = new();
    readonly HashSet<string> missing = new();
    Environment sky;
    ShaderMaterial sea;
    readonly OmniLight3D[] bulbs = new OmniLight3D[7];
    int lastMood = -1;
    float baseSun;
    bool compatible;
    DirectionalLight3D sun, rim;
    WorldEnvironment atmosphere;

    void LoadArt()
    {
        var matte = new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            VertexColorIsSrgb = true,
            Roughness = .77f,
            MetallicSpecular = .25f,
            DiffuseMode = BaseMaterial3D.DiffuseModeEnum.Burley
        };
        var clear = new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            VertexColorIsSrgb = true,
            Roughness = .31f,
            MetallicSpecular = .48f
        };
        var shade = new StandardMaterial3D
        {
            VertexColorUseAsAlbedo = true,
            VertexColorIsSrgb = true,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            DisableReceiveShadows = true
        };
        var parent = new Node3D { Name = "岛上剧场" };
        AddChild(parent);
        foreach (var d in MeshData.Read(Blob("atelier.boba")))
        {
            int n = d.Pos.Length / 3;
            var vertices = new Vector3[n];
            var normals = new Vector3[n];
            var colors = new Color[n];
            for (int i = 0; i < n; i++)
            {
                int v = i * 3, c = i * 4;
                vertices[i] = Pos(d.Pos[v], d.Pos[v + 1], d.Pos[v + 2]);
                normals[i] = Pos(d.Normals[v], d.Normals[v + 1], d.Normals[v + 2]).Normalized();
                colors[i] = Color.Color8(d.Colors[c], d.Colors[c + 1], d.Colors[c + 2], d.Colors[c + 3]);
            }
            for (int i = 0; i < d.Index.Length; i += 3)
                (d.Index[i + 1], d.Index[i + 2]) = (d.Index[i + 2], d.Index[i + 1]);
            using var arrays = new Godot.Collections.Array();
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = vertices;
            arrays[(int)Mesh.ArrayType.Normal] = normals;
            arrays[(int)Mesh.ArrayType.Color] = colors;
            arrays[(int)Mesh.ArrayType.Index] = d.Index;
            var mesh = new ArrayMesh { ResourceName = d.Name };
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            var shadow = d.Name == "shade";
            bool gloss = d.Name.StartsWith("tea") || d.Name.StartsWith("raw") || d.Name == "bubble";
            mesh.SurfaceSetMaterial(0, shadow ? shade : gloss ? clear : matte);
            if (d.Name is "glow" or "lamp" or "goldlamp" or "target")
            {
                bool star = d.Name == "glow";
                mesh.SurfaceSetMaterial(0, new StandardMaterial3D
                {
                    VertexColorUseAsAlbedo = true,
                    VertexColorIsSrgb = true,
                    EmissionEnabled = true,
                    Emission = Swatch(star ? 0xFFFFFF : d.Name == "lamp" ? 0xD4552B : 0xFDBF55),
                    EmissionEnergyMultiplier = star ? 1.35f : .36f,
                    EmissionOperator = BaseMaterial3D.EmissionOperatorEnum.Multiply
                });
            }
            var mm = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, Mesh = mesh };
            var node = new MultiMeshInstance3D { Name = d.Name, Multimesh = mm };
            if (shadow || d.Name == "target")
                node.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
            parent.AddChild(node);
            batches[d.Name] = new Batch { Mesh = mesh, Data = mm, Node = node };
        }
    }
    void SetupLighting()
    {
        compatible = RenderingServer.GetCurrentRenderingMethod() == "gl_compatibility";
        if (!compatible)
            GetViewport().ScreenSpaceAA = Viewport.ScreenSpaceAAEnum.Fxaa;
        sky = new Environment
        {
            BackgroundMode = Environment.BGMode.Color,
            BackgroundColor = Swatch(0x8EE3D4),
            AmbientLightSource = Environment.AmbientSource.Color,
            AmbientLightColor = Swatch(0xFFFAF8),
            AmbientLightEnergy = .422f,
            ReflectedLightSource = Environment.ReflectionSource.Disabled,
            SsaoEnabled = !compatible,
            SsaoRadius = .83f,
            SsaoIntensity = 2.25f,
            SsaoPower = 1.4f,
            SsaoDetail = .78f,
            TonemapMode = Environment.ToneMapper.Linear
        };
        atmosphere = new WorldEnvironment { Name = "海岛空气", Environment = sky };
        AddChild(atmosphere);
        sun = new DirectionalLight3D
        {
            Name = "阳光",
            LightColor = Swatch(0xFFF0D6),
            LightEnergy = 1.07f,
            ShadowEnabled = true,
            ShadowBias = compatible ? .165f : .027f,
            ShadowNormalBias = compatible ? 1.83f : .78f,
            ShadowBlur = 1.42f,
            ShadowOpacity = .84f,
            DirectionalShadowMaxDistance = 72,
            DirectionalShadowBlendSplits = true,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel2Splits
        };
        AddChild(sun);
        sun.LookAt(new Vector3(.43f, -1, -.48f), Vector3.Up);
        rim = new DirectionalLight3D { Name = "海面反光", LightColor = Swatch(0xB9E6FF), LightEnergy = .45f };
        AddChild(rim);
        rim.LookAt(new Vector3(-.24f, -.18f, .58f), Vector3.Up);
        camera = new Camera3D { Name = "绘本镜头", Projection = Camera3D.ProjectionType.Orthogonal, KeepAspect = Camera3D.KeepAspectEnum.Height, Near = 1f, Far = 90f };
        AddChild(camera);
        camera.Current = true;
        sea = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/Tide.gdshader") };
        var water = new MeshInstance3D
        {
            Name = "潮汐",
            Mesh = new PlaneMesh { Size = new Vector2(140, 140), SubdivideWidth = 111, SubdivideDepth = 111 },
            Position = Vector3.Down * .683f,
            MaterialOverride = sea,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off
        };
        AddChild(water);
        for (int i = 0; i < bulbs.Length; i++)
        {
            var lamp = new OmniLight3D { Name = "纸灯" + i, OmniRange = 5.5f, OmniAttenuation = 1.07f, LightSpecular = .49f };
            bulbs[i] = lamp;
            AddChild(lamp);
        }
    }
    void SetLight()
    {
        var scene = app.Scene;
        int area = scene.Area;
        bool night = scene.Night, festival = scene.Show;
        var g = app.Game;
        bool power = !scene.PowerOff, lamps = g.Shop.Has(2) && app.Screen == 2;
        int mood = scene.WeatherDay * 1000 + (scene.OnBandstand ? 100000000 : 0) + area + 4 * (scene.Showcase ? 1 : 0) + 8 * (power ? 1 : 0) + 16 * (lamps ? 1 : 0) + 32 * (festival ? 1 : 0) + 64 * (scene.Rain ? 1 : 0) + g.Shop.Expansion * 128;
        if (lastMood != mood)
        {
            lastMood = mood;
            bool train = area == 2, sunset = scene.WeatherDay == 4 || scene.WeatherDay == 8 || train;
            sky.AmbientLightColor = Swatch(night ? 0xA4BEFB : train ? 0xE7E6FF : 0xF6F5FF);
            sky.AmbientLightEnergy = night ? .527f : .43f;
            sun.LightColor = Swatch(night ? 0xA1CBFF : sunset ? 0xFFD3A4 : 0xFFF0D9);
            sun.LightEnergy = night ? .664f : sunset ? 1.177f : 1.043f;
            rim.LightColor = Swatch(night ? 0xFA78A2 : 0xB9E6FF);
            rim.LightEnergy = night ? .75f : .479f;
            sun.LookAt(new Vector3(sunset ? .754f : .43f, -1, -.511f), Vector3.Up);
            if (compatible)
            {
                // In LDR a white foam cap clips before the rest of its key-lit
                // face. Keep the warm bounce but soften directional highlights.
                sun.LightEnergy *= night ? .342f : .235f;
                rim.LightEnergy *= night ? .31f : .236f;
                sky.AmbientLightEnergy *= night ? 1.097f : 1.037f;
                sky.AmbientLightColor = Swatch(night ? scene.OnBandstand ? 0xE1C2E5 : 0xCEC1E7 : train ? 0xF6E4F1 : 0xFFEFF2);
                if (night) rim.LightColor = Swatch(0xFFA792);
                sky.AdjustmentEnabled = true;
                sky.AdjustmentContrast = night ? .852f : .938f;
                sky.AdjustmentSaturation = .956f;
            }
            baseSun = sun.LightEnergy;
            sky.GlowEnabled = !compatible && (night || scene.Showcase || sunset);
            sky.GlowIntensity = night ? .76f : .374f;
            sky.GlowBloom = night ? .124f : .021f;
            sky.GlowHdrThreshold = night ? .848f : 1.06f;
            sea.SetShaderParameter("deep", Swatch(night ? 0x20305A : 0x2698B3));
            sea.SetShaderParameter("shallows", Swatch(night ? 0x36517B : 0x72DCCF));
            sea.SetShaderParameter("cream", Swatch(night ? 0x80B4DC : 0xDCFFFF));
            for (int i = 0; i < bulbs.Length; i++)
            {
                var l = bulbs[i];
                l.Visible = night || lamps && i < 3 || festival;
                float x = i < 3 ? (i - 1) * 5.69f : i < 5 ? (i == 3 ? -1 : 1) * g.Map.Half : (i == 5 ? -1 : 1) * 3.44f;
                l.Position = Pos(x, i < 3 ? g.Map.Depth + .628f : i < 5 ? .218f : -g.Map.Depth - .9f, i < 3 ? 3.74f : 3.138f);
                if (scene.OnBandstand)
                    l.Position = i < 4 ? Pos((i-1.5f)*4.42f,.428f,3.149f) : Pos((i-5)*4.93f,-2.685f,2.756f);
                l.LightColor = Swatch(i == 2 || i == 4 ? 0xFF8463 : i == 1 || i == 6 ? 0xFFDB83 : 0xFFAB55);
                l.LightEnergy = (scene.OnBandstand ? night ? i < 4 ? 1.18f : 1.62f : .581f : night ? 3.9f : 1.29f) * (power ? 1 : .16f) * (compatible ? .28f : 1);
            }
        }
        if (festival)
        {
            for (int i = 0; i < bulbs.Length; i++)
                bulbs[i].LightEnergy = (scene.OnBandstand ? night ? i < 4 ? 1.31f : 1.79f : .795f : night ? 4.24f : 1.766f) * (compatible ? .28f : 1) * (1 + .33f * M.Sin(canvas.T * 5.71f + i * 2.223f));
        }
        // A countdown can cross zero after the last scheduled outage.
        // Fade back to normal instead of flashing through closing time.
        bool flash = scene.Rain && g.OutagePending && g.Fault < 1.65f;
        sun.LightEnergy = baseSun + (flash
            ? (compatible ? .52f : 2.91f) * MathF.Pow(MathF.Max(0, M.Cos(g.Fault * 14)), 14)
            : 0);
    }
    void RenderWorld()
    {
        SetLight();
        var v = canvas.Cam;
        var focus = Pos(v.X, v.Y, v.Z);
        camera.Size = 810f / v.Scale;
        camera.Position = focus + 40f * new Vector3(M.Sin(v.Yaw) * M.Cos(v.Pitch), M.Sin(v.Pitch), M.Cos(v.Yaw) * M.Cos(v.Pitch));
        camera.LookAt(focus, Vector3.Up);
        foreach (var b in batches.Values)
            b.Instances.Clear();
        foreach (var m in canvas.World)
        {
            if (batches.TryGetValue(m.Name, out var b))
                b.Instances.Add(m);
            else if (missing.Add(m.Name))
                GD.PushWarning("Unknown mesh ", m.Name);
        }
        foreach (var b in batches.Values)
        {
            int count = b.Instances.Count;
            var mm = b.Data;
            if (count == 0)
            {
                if (b.Node.Visible)
                    b.Node.Visible = false;
                continue;
            }
            if (!b.Node.Visible)
                b.Node.Visible = true;
            if (mm.InstanceCount < count)
                mm.InstanceCount = (int)System.Numerics.BitOperations.RoundUpToPowerOf2((uint)count);
            if (mm.VisibleInstanceCount != count)
                mm.VisibleInstanceCount = count;
            for (int i = 0; i < count; i++)
            {
                var m = b.Instances[i];
                var basis = new Basis(Vector3.Up, m.Yaw) * new Basis(Vector3.Forward, m.Tilt) * new Basis(Vector3.Right, m.Lean);
                var transform = new Transform3D(basis * Basis.FromScale(new Vector3(m.S, m.U, m.T)), Pos(m.X, m.Y, m.Z));
                mm.SetInstanceTransform(i, transform);
                mm.SetInstanceColor(i, Swatch(m.Color, m.Alpha));
            }
        }
    }
}
