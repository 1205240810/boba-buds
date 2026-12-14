using Godot;
using System;

namespace Boba;

public partial class Island
{
    Layout physicsLayout;
    Shift tracked;
    readonly CharacterBody3D[] members = new CharacterBody3D[4];
    readonly float[] slide = new float[4];
    StaticBody3D limits;
    int impacts;
    bool canSpill = true;
    const float Width = .322f;

    void BindWorld() => BindShift(app.Game);
    void BindShift(Shift s)
    {
        if (tracked != s)
        {
            tracked = s;
            s.Sweep = Sweep;
            canSpill = true;
        }
        var m = s.Navigation;
        if (physicsLayout == m)
            return;
        physicsLayout = m;
        if (limits != null)
        {
            limits.CollisionLayer = 0;
            limits.QueueFree();
        }
        limits = new StaticBody3D { Name = "Jolt · 柜台与边界", CollisionLayer = 8, CollisionMask = 6 };
        props.AddChild(limits);
        void Obstacle(float x, float y, float rx, float ry, float top)
        {
            limits.AddChild(new CollisionShape3D
            {
                Shape = new BoxShape3D { Size = Pos(2 * rx, -2 * ry, top), Margin = .004f },
                Position = Pos(x, y, top / 2)
            });
        }
        foreach (var r in m.Islands)
            Obstacle(r.X, r.Y, r.W - Width, r.D - Width, r.W < 1 ? .88f : 1.237f);
        Obstacle(0, -m.Depth - Width - .811f, m.Half + 1, .811f, .804f);
        Obstacle(0, m.Depth + Width - .002f + .856f, m.Half + 1, .856f, .918f);
        for (int j = -1; j <= 1; j += 2)
        {
            Obstacle(j * (m.Half + Width + .272f), 0, .272f, m.Depth + .52f, .646f);
            if (m.Zone >= 0)
            for (int i = 0; i < 3; i++)
                Obstacle(m.X[i + (j == 1 ? 3 : 0)], m.Y[i], .524f, .47f, 2.362f);
        }
        for (int i = 0; i < 4; i++)
        {
            if (members[i] != null)
                continue;
            var actor = new CharacterBody3D
            {
                Name = "店员" + (i + 1),
                MotionMode = CharacterBody3D.MotionModeEnum.Floating,
                CollisionLayer = 2,
                CollisionMask = 8,
                Position = Vector3.Down * 23
            };
            actor.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = new Vector3(2 * Width, 1.055f, 2 * Width), Margin = .009f } });
            props.AddChild(actor);
            members[i] = actor;
        }
    }
    bool Sweep(int i, Worker p, float dt)
    {
        var body = members[i];
        body.Position = Pos(p.X, p.Y, .611f);
        var motion = Pos(p.Vx, p.Vy, 0) * dt;
        bool bonk = false;
        for (int j = 0; j < 3 && motion.LengthSquared() > 1e-9f; j++)
        {
            var hit = body.MoveAndCollide(motion, false, .001f, false, 2);
            if (hit == null)
                break;
            var normal = hit.GetNormal();
            if (Math.Abs(normal.Y) > .87f)
                break;
            normal.Y = 0;
            normal = normal.Normalized();
            var speed = Pos(p.Vx, p.Vy, 0);
            if (speed.Dot(normal) < -4.65f)
                bonk = true;
            if (speed.Dot(normal) < 0)
            {
                speed = speed.Slide(normal);
                p.Vx = speed.X;
                p.Vy = -speed.Z;
            }
            motion = hit.GetRemainder().Slide(normal);
            impacts++;
        }
        p.X = body.Position.X;
        p.Y = -body.Position.Z;
        return bonk;
    }
    void FollowBodies()
    {
        var s = app.Game;
        for (int i = 0; i < members.Length; i++)
        {
            var p = s.Team[i];
            if (!p.Online || s.Stage == Stage.Report)
            {
                members[i].Position = Vector3.Down * 23;
                slide[i] = 0;
                continue;
            }
            members[i].Position = Pos(p.X, p.Y, .61f);
            if (p.Slip > 0 && slide[i] <= 0)
                Scatter(p.X, p.Y, .69f, 0);
            slide[i] = p.Slip;
        }
        if (s.Stage != Stage.Open || s.Spill <= 0)
            canSpill = true;
        else if (canSpill)
        {
            Scatter(s.SpillX, s.SpillY, .78f, 2);
            canSpill = false;
        }
    }
}
