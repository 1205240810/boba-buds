using System;
using System.IO;

namespace Boba;

public enum TapKind : byte { None, Mix, Catch, CountIn, Rehearse, Support, Pose }
public enum PoseKind : byte { None, Left, Right, Foam, Duet, Somersault, Encore, Wave }

public partial struct Keys
{
    public void Play(TapKind kind, int id, float value, int partner = 0)
    {
        Rhythm = kind;
        BeatId = id;
        Sample = (int)Math.Round(M.Clamp(value, 0, 12) * 1000);
        Partner = partner;
    }
    void WriteBeat(BinaryWriter w)
    {
        w.Write(OnStage); w.Write((byte)To); w.Write((byte)Rhythm);
        w.Write((ushort)BeatId); w.Write((ushort)Sample); w.Write((byte)Partner);
    }
}

public partial struct Cup
{
    // The first two bits are the successful beats. A cup carries its marks through
    // the conveyor, throws, station swaps and interruptions, including spills.
    public const int Duet = 4, Flip = 8;
    public bool Perfect => (Notes & 3) == 3;
    public int ExtraTips => M.Count(Notes & 3) + ((Notes & Duet) != 0 ? 1 : 0) + ((Notes & Flip) != 0 ? 2 : 0);
    public int Pattern => Mask == 3 || Mask == 7 ? 0 : (Mask >> 2) % 4;
}

public partial class Worker
{
    public int MixId, Hits, Flips, Doubles, Foams, Refills;
    public float PoseTime, RecentlySealed, LastBeat;
    internal float SealSample, CatchLife, CatchDuration;
    public PoseKind Gesture;
    public bool WasMixing;
    public int SupportMask;
    public void Show(PoseKind kind, float forSeconds = .47f)
    {
        Gesture = kind;
        PoseTime = forSeconds;
    }
    public void CoolPose(float dt)
    {
        PoseTime = Math.Max(0, PoseTime - dt);
        LastBeat = Math.Max(0, LastBeat - dt);
        RecentlySealed = Math.Max(0, RecentlySealed - dt);
        CatchLife = Math.Max(0,CatchLife-dt);
        if (PoseTime == 0) Gesture = PoseKind.None;
    }
    public void WritePose(BinaryWriter w)
    {
        w.Write((ushort)MixId); w.Write((byte)Gesture); w.Write(PoseTime);
        w.Write(LastBeat); w.Write(RecentlySealed);
        w.Write((ushort)Hits); w.Write((ushort)Flips); w.Write((ushort)Doubles); w.Write((ushort)Foams);
        w.Write(SupportMask); w.Write((ushort)Refills);
    }
    public void ReadPose(BinaryReader r)
    {
        MixId = r.ReadUInt16(); Gesture = (PoseKind)r.ReadByte(); PoseTime = r.ReadSingle();
        LastBeat = r.ReadSingle(); RecentlySealed = r.ReadSingle();
        Hits = r.ReadUInt16(); Flips = r.ReadUInt16(); Doubles = r.ReadUInt16(); Foams = r.ReadUInt16();
        SupportMask = r.ReadInt32(); Refills = r.ReadUInt16();
        if (Gesture > PoseKind.Wave || !float.IsFinite(PoseTime + LastBeat + RecentlySealed) ||
            PoseTime < 0 || PoseTime > 3 || RecentlySealed < 0 || RecentlySealed > .6f ||
            LastBeat < 0 || LastBeat > 1) throw new InvalidDataException();
    }
}

public static class Tempo
{
    public static readonly string[] Names = { "圆舞", "连跳", "后拍", "摇摆" };
    public static float At(int pattern, int note) => (pattern, note) switch
    {
        (1, 0) => .245f, (1, 1) => .605f,
        (2, 0) => .376f, (2, 1) => .754f,
        (3, 0) => .197f, (3, 1) => .814f,
        _ => note == 0 ? .28f : .72f
    };
    public const float Window = .142f, Grace = .38f;
    public static bool CatchGood(float at) => at is >= .255f and <= .87f;
    public static int Nearest(int pattern, float at) => at < (At(pattern,0)+At(pattern,1))*.5f ? 0 : 1;
    public static bool Good(int pattern, float at) => Math.Abs(at - At(pattern, Nearest(pattern, at))) <= Window;
}

public partial class Shift
{
    public int PerfectServed, FlipServed, DuetServed, ShowTips;
    int beatSerial;
    public readonly StreetSession Street = new();
    int NextBeatId() => beatSerial = beatSerial % 65535 + 1;
    void ClearShow()
    {
        Street.Clear();
        PerfectServed = FlipServed = DuetServed = ShowTips = 0;
    }
    void StartMusic()
    {
        bool extra = Street.Gift && Street.Area == Chapter;
        ClearShow();
        if (extra) Charge = Math.Min(3, Charge + 1);
    }
    void Seal(int id, Worker p)
    {
        // Early sealing jumps Progress to one. Record the true meter sample
        // for a partner whose final assist is still travelling to the host.
        p.SealSample = Math.Min(1,p.Cup.Progress);
        p.Cup.Progress = 1;
        p.Cup.Hands |= 1 << id;
        p.Made++;
        Shop.XP[1]++;
        p.Record.XP[1]++;
        p.RecentlySealed = Tempo.Grace;
        if (p.Cup.Perfect)
        {
            if (p.Gesture != PoseKind.Duet) p.Show(PoseKind.Encore, .65f);
            p.Say("双拍封杯！", .86f);
        }
        else if (p.Gesture != PoseKind.Foam) p.Say("封杯成功！", .92f);
        p.Walking = false;
        SoundAt(Sound.Ding);
    }
    void AddShowTips(Cup cup, ref int tip)
    {
        if (cup.Perfect) PerfectServed++;
        if ((cup.Notes & Cup.Duet) != 0) DuetServed++;
        if ((cup.Notes & Cup.Flip) != 0) FlipServed++;
        ShowTips += cup.ExtraTips;
        tip += cup.ExtraTips;
    }
    public int ToCatch(int id)
    {
        for (int n = 0; n < Throws.Length; n++)
            if (Throws[n].Active && Throws[n].Receiver == id && !Throws[n].Attempted &&
                (Throws[n].Drink.Notes & Cup.Flip) == 0) return n;
        return -1;
    }
    public int ToHelp(int id)
    {
        var p = Team[id];
        if (p.Loaded || p.Cup.Full || p.Slip > 0) return -1;
        int who = -1;
        float best = 3.65f;
        for (int i = 0; i < 4; i++)
        {
            var a = Team[i];
            if (i == id || !a.Online || !a.Shaking || !a.Cup.Full || a.Cup.Sealed ||
                (a.Cup.Notes & Cup.Duet) != 0 || (a.SupportMask & (1 << id)) != 0) continue;
            float d = M.Len(p.X-a.X,p.Y-a.Y);
            if (d < best) { who = i; best = d; }
        }
        return who;
    }
    void Foam(Worker p)
    {
        p.Show(PoseKind.Foam, 1.2f);
        p.Foams++;
        p.Say("奶盖上头啦！", 1.1f);
        SoundAt(Sound.Fizz);
    }
    void Harmonize(Worker p, Worker q)
    {
        foreach (var crew in new[]{p, q})
        {
            crew.Doubles++;
            crew.Show(PoseKind.Duet, .69f);
            crew.Say("同拍！", .81f);
            if (crew.Cup.Full) crew.Cup.Notes |= Cup.Duet;
        }
        SoundAt(Sound.Harmony);
    }
    // Inputs carry the meter sample that was actually drawn and a short-lived
    // identifier. Never accept a sample from the future, or an earlier drink.
    public float MixRate(Worker p) => (.56f + .045f * Shop.Rank(1) + .03f * p.Record.Rank(1))
        * (1 + .1f * Shop.Tools[0]) * (Cheer > 0 ? 1.32f : 1);
    bool SampleMix(Worker p, Keys k, out float position)
    {
        position = k.Sample * .001f;
        if (!p.Online || p.Slip > 0 || !p.Cup.Full || Broken || p.MixId == 0 ||
            p.MixId != k.BeatId || k.Sample > 1000 || (!p.Shaking && p.RecentlySealed <= 0)) return false;
        float actual = p.Cup.Sealed && p.SealSample>0 ? p.SealSample : p.Cup.Progress;
        float age = (actual - position) / MixRate(p);
        if (p.Cup.Sealed) age += Tempo.Grace - p.RecentlySealed;
        return age >= -.022f && age <= Tempo.Grace;
    }
    void PartnerBeat(int id, Keys k)
    {
        var p = Team[id];
        if (p.Cup.Full || p.Loaded || id == k.Partner || k.Partner is < 0 or > 3) return;
        var a = Team[k.Partner];
        if (!SampleMix(a,k,out float at) || M.Len(p.X-a.X,p.Y-a.Y) > 3.75f ||
            (a.SupportMask & (1 << id)) != 0 || (a.Cup.Notes & Cup.Duet) != 0) return;
        a.SupportMask |= 1 << id;
        if (!Tempo.Good(a.Cup.Pattern, at)) { Foam(p); return; }
        a.Cup.Hands |= 1 << id;
        p.Helped++;
        Harmonize(p, a);
    }
    void Hit(int id, Keys k)
    {
        var p = Team[id];
        if (!SampleMix(p, k, out float at)) return;
        int pattern = p.Cup.Pattern;
        int side = Tempo.Nearest(pattern, at);
        int bit = 1 << side;
        if ((p.Cup.Tried & bit) != 0) return;
        p.Cup.Tried |= bit;
        if (!Tempo.Good(pattern, at)) { Foam(p); return; }
        p.Cup.Notes |= bit;
        p.Hits++;
        p.LastBeat = .32f;
        p.Show(side == 0 ? PoseKind.Left : PoseKind.Right);
        SoundAt(side == 0 ? Sound.TapLow : Sound.TapHigh);
        if ((p.Cup.Notes & Cup.Duet) == 0)
        {
            foreach (var other in Team)
            {
                if (other == p || !other.Online || other.LastBeat <= 0 ||
                    !other.Cup.Full || (other.Cup.Notes & 7) is 0 or >= 4 ||
                    !other.Shaking && other.RecentlySealed <= 0) continue;
                Harmonize(p,other);
                break;
            }
        }
        if (p.Cup.Perfect && !p.Cup.Sealed) Seal(id,p);
    }
    void MusicTick(float dt, Keys[] input)
    {
        foreach (var p in Team) p.CoolPose(dt);
        for (int id = 0; id < 4; id++)
        {
            var p = Team[id];
            if (!p.Online || p.Slip > 0) continue;
            var cmd = input[id];
            if (cmd.Rhythm == TapKind.Mix) Hit(id, cmd);
            if (cmd.Rhythm == TapKind.Support) PartnerBeat(id, cmd);
            if (cmd.Rhythm != TapKind.Catch || p.Loaded || cmd.Sample > 1000 || cmd.BeatId<=0) continue;
            if (p.Cup.Full)
            {
                if (p.CatchLife<=0 || p.Cup.CatchToken!=cmd.BeatId || (p.Cup.Notes & Cup.Flip)!=0) continue;
                float at=cmd.Sample*.001f;
                if ((1-at)*p.CatchDuration > p.CatchLife) continue;
                p.Cup.CatchToken=0;
                if (Tempo.CatchGood(at)) Trick(p);
                else Foam(p);
                continue;
            }
            int who = ToCatch(id);
            if (who < 0) continue;
            ref var toss = ref Throws[who];
            float position = cmd.Sample * .001f;
            float lag = (1 - position) * toss.Duration - toss.Remaining;
            if (cmd.BeatId != toss.Serial || lag < -.022f || lag > Tempo.Grace) continue;
            toss.Attempted = true;
            toss.Success = Tempo.CatchGood(position);
            if (!toss.Success) Foam(p);
            else p.Show(PoseKind.Right, .24f);
        }
    }
    void WriteMusic(BinaryWriter w)
    {
        w.Write((ushort)beatSerial);
        w.Write(PerfectServed); w.Write(FlipServed); w.Write(DuetServed); w.Write(ShowTips);
        foreach (var p in Team) p.WritePose(w);
        foreach (var t in Throws)
        {
            if (!t.Active) continue;
            w.Write((ushort)t.Serial); w.Write(t.Attempted); w.Write(t.Success);
        }
        Street.Write(w);
    }
    void ReadMusic(BinaryReader r)
    {
        beatSerial = r.ReadUInt16();
        PerfectServed = r.ReadInt32(); FlipServed = r.ReadInt32();
        DuetServed = r.ReadInt32(); ShowTips = r.ReadInt32();
        foreach (var p in Team) p.ReadPose(r);
        for (int i = 0; i < Throws.Length; i++)
        {
            ref Toss t = ref Throws[i];
            if (!t.Active) continue;
            t.Serial = r.ReadUInt16(); t.Attempted = r.ReadBoolean(); t.Success = r.ReadBoolean();
        }
        Street.Read(r);
    }
}
