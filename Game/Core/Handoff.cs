using System;
using System.IO;
namespace Boba;

// One independently timed trajectory per thrower. Only the host decides who
// receives the cup. Clients see the full recipe and finishing details in flight.
public struct Toss
{
    public Cup Drink;
    public int Receiver, Serial;
    public bool Attempted, Success;
    public float Duration, Remaining, X, Y, EndX, EndY;
    public bool Active => Remaining > 0;
    public void Write(BinaryWriter w)
    {
        w.Write(Active);
        if (!Active) return;
        Drink.Write(w);
        w.Write((byte)(Receiver + 1));
        w.Write(Duration);
        w.Write(Remaining);
        w.Write(X);
        w.Write(Y);
        w.Write(EndX);
        w.Write(EndY);
    }
    public static Toss Read(BinaryReader r)
    {
        if (!r.ReadBoolean()) return default;
        var t = new Toss
        {
            Drink = Cup.Read(r), Receiver = r.ReadByte() - 1,
            Duration = r.ReadSingle(), Remaining = r.ReadSingle(),
            X = r.ReadSingle(), Y = r.ReadSingle(), EndX = r.ReadSingle(), EndY = r.ReadSingle()
        };
        if (t.Receiver > 3 || !t.Drink.Full || !(t.Duration >= .5f && t.Duration <= 1f) ||
            !(t.Remaining > 0 && t.Remaining <= t.Duration)) throw new InvalidDataException();
        return t;
    }
}

public partial class Shift
{
    public readonly Toss[] Throws = new Toss[4];

    bool Incoming(int id)
    {
        foreach (var t in Throws)
            if (t.Active && t.Receiver == id) return true;
        return false;
    }

    public bool CanPass(int from, int to)
    {
        if (from == to || to < 0 || to >= Team.Length || from < 0 || from >= Team.Length) return false;
        Worker p = Team[from], a = Team[to];
        return p.Online && !p.Loaded && p.Cup.Full && !Throws[from].Active && a.Online &&
            !a.Loaded && !a.Cup.Full && !Incoming(to) && M.Len(p.X-a.X,p.Y-a.Y) < 4.8f;
    }
    void Pass(Worker p, int target = 0)
    {
        int from = Array.IndexOf(Team, p);
        if (!p.Cup.Full) { p.Say("空手怎么抛呀"); return; }
        if (Throws[from].Active) { p.Say("等上一杯落地"); return; }
        float best = 4.8f;
        int to = -1;
        for (int i = 0; i < Team.Length; i++)
        {
            Worker other = Team[i];
            if ((target > 0 && i != target - 1) || !CanPass(from, i)) continue;
            float distance = M.Len(other.X - p.X, other.Y - p.Y);
            if (distance < best) { best = distance; to = i; }
        }
        if (target > 0 && to < 0) { p.Say("伙伴太远或腾不出手"); return; }
        if (to < 0 && (Tray.Full || Incoming(-1) || M.Len(p.X - Map.X[7], p.Y - Map.Y[7]) > 5.2f))
        {
            p.Say("靠近空手队友或交接台");
            return;
        }
        float x = to < 0 ? Map.X[7] : Team[to].X;
        float y = to < 0 ? Map.Y[7] : Team[to].Y;
        float distanceToCatch = M.Len(x - p.X, y - p.Y);
        float duration = .513f + .049f * distanceToCatch;
        p.Angle = MathF.Atan2(x - p.X, p.Y - y);
        p.Act = .19f;
        float reach = Math.Min(distanceToCatch * .35f, .54f);
        Throws[from] = new Toss
        {
            Drink = p.Cup, Receiver = to, Serial = NextBeatId(), Duration = duration, Remaining = duration,
            X = p.X + reach * M.Sin(p.Angle), Y = p.Y - reach * M.Cos(p.Angle),
            EndX = x, EndY = y
        };
        if (to >= 0) Team[to].Say("接杯！", duration);
        p.Cup = default;
        p.LastBeat = p.RecentlySealed = 0;
        p.Helped++;
        SoundAt(Sound.Pass);
    }

    void Trick(Worker catcher)
    {
        catcher.Cup.Notes |= Cup.Flip;
        catcher.Flips++;
        catcher.Show(PoseKind.Somersault,.63f);
        catcher.Say("旋转接杯！", 1.04f);
        SoundAt(Sound.Whoosh);
    }
    void Flight(float dt)
    {
        for (int i = 0; i < Throws.Length; i++)
        {
            ref Toss toss = ref Throws[i];
            if (!toss.Active) continue;
            toss.Remaining -= dt;
            var catcher = toss.Receiver >= 0 ? Team[toss.Receiver] : null;
            bool canCatch = catcher != null && catcher.Online && !catcher.Loaded && !catcher.Cup.Full;
            if (canCatch)
            {
                float angle = MathF.Atan2(toss.X - catcher.X, catcher.Y - toss.Y);
                float reach = Math.Min(.48f, .43f * M.Len(toss.X - catcher.X, toss.Y - catcher.Y));
                toss.EndX = catcher.X + reach * M.Sin(angle);
                toss.EndY = catcher.Y - reach * M.Cos(angle);
                if (toss.Remaining < .19f && !catcher.Moving && !catcher.Walking && catcher.Slip <= 0)
                {
                    catcher.Angle = angle;
                    catcher.Act = Math.Max(.01f, toss.Remaining + .092f);
                }
            }
            if (toss.Active) continue;
            if (canCatch)
            {
                catcher.Cup = toss.Drink;
                catcher.Cup.Handed = true;
                catcher.Cup.Hands |= 1 << toss.Receiver;
                catcher.LastBeat = catcher.RecentlySealed = 0;
                catcher.Cup.CatchToken = 0;
                if (!toss.Attempted && (catcher.Cup.Notes & Cup.Flip)==0)
                {
                    catcher.Cup.CatchToken = toss.Serial;
                    catcher.CatchLife = Tempo.Grace;
                    catcher.CatchDuration = toss.Duration;
                }
                if (toss.Success && (catcher.Cup.Notes & Cup.Flip) == 0) Trick(catcher);
                else if (catcher.Gesture != PoseKind.Foam) catcher.Say("接住啦！", .82f);
            }
            else if (!Tray.Full) Tray = toss.Drink;
            else if (Team[i].Online && !Team[i].Loaded && !Team[i].Cup.Full)
            {
                Team[i].Cup = toss.Drink;
                Team[i].Say("回旋奶茶！");
            }
            else if (Shop.Has(4) && !Extra.Full) Extra = toss.Drink;
            else
            {
                for (int k = 0; k < 6; k++)
                    if ((toss.Drink.Mask & (1 << k)) != 0)
                        Shop.Reserve[k]++;
                Resource("已回收原料", toss.EndX, toss.EndY);
            }
            toss = default;
        }
    }
}
