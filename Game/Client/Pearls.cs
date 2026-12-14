using System;
using System.Collections.Generic;
using Godot;

namespace Boba;

public partial class Island
{
    readonly List<(RigidBody3D Ball, float Expire)> loose = new();
    readonly Random dice = new(2026);
    float simulated;
    Node3D props;
    void CreateBodies()
    {
        props = new Node3D { Name = "Jolt · 珍珠弹跳" };
        AddChild(props);
        var floor = new StaticBody3D { Name = "地面" };
        props.AddChild(floor);
        floor.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(29, .4f, 18) }, Position = Vector3.Down * .2f });
    }
    void Scatter(float x, float y, float z, int kind)
    {
        var shape = new SphereShape3D { Radius = .098f };
        var material = new PhysicsMaterial { Friction = .62f, Bounce = .64f };
        for (int i = 0; i < 12 && loose.Count < 105; i++)
        {
            float a = dice.NextSingle() * 6.2832f, h = kind == 2 ? .456f + dice.NextSingle() * .543f : 1.25f + dice.NextSingle() * 2.1f;
            var p = new RigidBody3D
            {
                Mass = .25f,
                ContinuousCd = true,
                PhysicsMaterialOverride = material,
                CollisionLayer = 4,
                CollisionMask = 15,
                Position = Pos(x + .32f * M.Cos(a), y + .32f * M.Sin(a), z + .085f * i),
                LinearVelocity = Pos(h * M.Cos(a), h * M.Sin(a), kind == 2 ? .85f : 1.6f + dice.NextSingle() * 3.5f),
                AngularVelocity = new Vector3(i, 2, 4 - i),
                LinearDamp = .24f
            };
            p.AddChild(new CollisionShape3D { Shape = shape });
            p.AddChild(new MeshInstance3D { Mesh = batches[kind == 1 ? "voucher" : "bubble"].Mesh, Scale = Vector3.One * .103f });
            props.AddChild(p);
            loose.Add((p, simulated + 1.55f + dice.NextSingle() * .6f));
        }
    }
    public override void _PhysicsProcess(double dt)
    {
        simulated += (float)dt;
        for (int i = loose.Count - 1; i >= 0; i--)
        {
            var (p, expiry) = loose[i];
            if (simulated > expiry || app.Screen != 2 || app.Game.Stage != Stage.Open || app.Game.Talking || app.Game.Suspended)
            {
                p.QueueFree();
                loose.RemoveAt(i);
            }
            else if (expiry - simulated < .33f)
                p.GetChild<MeshInstance3D>(1).Scale = Vector3.One * (.312f * (expiry - simulated));
        }
    }
}
