using System;
using System.Collections.Generic;

namespace Boba;
public partial class Worker
{
    // Draw-only pose. Cup is a value type. Career is never written by movement.
    internal Worker Pose() => (Worker)MemberwiseClone();
}

// Rewind just this client's pose to the last confirmed position and replay outstanding
// movement inputs at the host's 60 Hz. Never tick order logic, spending, Jolt or audio.
sealed class LocalWalk
{
    readonly record struct Stroke(float At, Keys Keys);
    readonly List<Stroke> history = new(64);
    int next;
    Stage stage;
    public float Latency { get; private set; }
    public void Accept(Shift s, int seat, float now)
    {
        if (stage != s.Stage || s.Talking || s.Suspended || s.Stage==Stage.Report)
        {
            stage = s.Stage;
            history.Clear();
            return;
        }
        int ack = s.Team[seat].Ack;
        int n = 0;
        while (n < history.Count && history[n].Keys.Packet <= ack)
        {
            if (history[n].Keys.Packet == ack)
            {
                float elapsed = now - history[n].At;
                Latency = Latency <= 0 ? elapsed : .9f * Latency + .1f * elapsed;
            }
            n++;
        }
        if (n > 0) history.RemoveRange(0,n);
    }
    public void Sent(Shift s, float now, ref Keys batch)
    {
        if (stage != s.Stage || s.Talking || s.Suspended || s.Stage == Stage.Report)
        {
            history.Clear();
            stage = s.Stage;
            return;
        }
        batch.Packet = ++next;
        if (history.Count >= 56) history.RemoveAt(0);
        history.Add(new Stroke(now,batch));
    }
    public Worker Predict(Shift s, int seat, float now)
    {
        var p = s.Team[seat];
        if (stage != s.Stage || s.Talking || s.Suspended || !p.Online || history.Count == 0) return p;
        if (now - history[0].At > 1.6f) return p;
        var model = p.Pose();
        const float step = 1f / 60;
        int steps = 0;
        for (int j = 0; j < history.Count; j++)
        {
            Keys k = history[j].Keys;
            float until = j + 1 == history.Count ? now : history[j + 1].At;
            int end = (int)MathF.Round((until - history[0].At) / step);
            while (steps < end)
            {
                model.Dash -= step; model.Bump -= step; model.Cool -= step; model.Slip -= step;
                s.MoveBody(model,seat,k,step,true);
                k.ClearClicks();
                steps++;
                if (!model.Walking) continue;
                float distance = M.Len(model.X - model.Tx,model.Y - model.Ty);
                if (model.Auto < 0) { if (distance < .11f) model.Walking = false; continue; }
                if (s.Stage == Stage.Plan)
                {
                    if (distance < .94f && s.MarketNear(model) == model.Auto) model.Walking = false;
                }
                else if (distance < .92f && model.Auto != 10 && model.Auto != 11 &&
                    M.Len(model.X - s.Map.X[model.Auto], model.Y - s.Map.Y[model.Auto]) <= 1.62f)
                    model.Walking = false;
            }
        }
        return model;
    }
}
public sealed partial class Room
{
    readonly LocalWalk walker = new();
    public int RoundTripMs => (int)Math.Round(walker.Latency*1000);
    public Worker MyPose() => Client && Connected ? walker.Predict(state,Me,clock) : state.Team[Me];
}
public sealed partial class Scene
{
    public Worker LocalPose;
}
