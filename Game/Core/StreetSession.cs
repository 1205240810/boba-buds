using System;
using System.IO;
namespace Boba;

// The low 32 bits are reserved for visitor endings. Street records occupy
// two nibbles per town in the high half of the existing story ledger.
// Both the old shop and the old in-progress checkpoint remain readable.
public sealed partial class Shop
{
    public int ConcertBest(int area, bool paired = false) =>
        (int)((Tales >> ((paired ? 48 : 32) + area * 4)) & 15);
    internal bool RecordConcert(int area, int points, bool paired)
    {
        if (area < 0 || area >= 4 || points < 1 || points > 8 || points <= ConcertBest(area,paired))
            return false;
        int start = (paired ? 48 : 32) + area * 4;
        Tales = (Tales & ~(15UL << start)) | ((ulong)points << start);
        return true;
    }
    public int Postmarks
    {
        get
        {
            int result = 0;
            for (int i = 0; i < 4; i++) if (ConcertBest(i) >= StreetSession.Target) result++;
            return result;
        }
    }
}

public sealed class StreetSession
{
    public const int Target = 6;
    public const float Lead = 1.46f, Measure = 1.58f, Length = Measure * 4, Grace = .39f;
    public int Area, Serial, Members;
    public bool Live, Gift, Record;
    public float Time;
    public readonly byte[] Scores = new byte[4], Spent = new byte[4];
    public int Total => M.Count(Scores[0] | Scores[1] | Scores[2] | Scores[3]);
    public int Pairs
    {
        get
        {
            int shared = 0, union = 0;
            foreach (int n in Scores) { shared |= union & n; union |= n; }
            return M.Count(shared);
        }
    }
    public bool Playing => Live && Time >= Lead && Time < Lead + Length;
    public bool Result => !Live && Serial > 0;
    public float Progress => M.Clamp((Time - Lead) / Measure, 0, 4);
    public int Bar => Math.Min(3, (int)Progress);
    public int Pattern(int bar) => Area switch
    {
        1 => bar == 1 || bar == 3 ? 1 : 0,
        2 => bar % 2 == 0 ? 2 : 0,
        3 => (bar + 3) % 4,
        _ => 0
    };
    public int ProgressAt(int id) => M.Count(Scores[id]);
    public int PlayersOn(int note)
    {
        int result = 0;
        for (int i = 0; i < 4; ++i)
            if ((Scores[i] & (1<<note)) != 0) result |= 1<<i;
        return result;
    }
    public void Clear()
    {
        Serial = Members = 0;
        Live = Gift = Record = false;
        Time = 0;
        Array.Clear(Scores); Array.Clear(Spent);
    }
    public void Begin(int area, int serial)
    {
        Area = area; Serial = serial; Record = false;
        Array.Clear(Scores); Array.Clear(Spent);
        Time = 0; Live = true;
    }
    internal void Write(BinaryWriter w)
    {
        w.Write((byte)Area); w.Write((ushort)Serial); w.Write((byte)Members);
        w.Write(Live); w.Write(Gift); w.Write(Record); w.Write(Time);
        w.Write(Scores); w.Write(Spent);
    }
    internal void Read(BinaryReader r)
    {
        Area = r.ReadByte(); Serial = r.ReadUInt16(); Members = r.ReadByte();
        Live = r.ReadBoolean(); Gift = r.ReadBoolean(); Record = r.ReadBoolean(); Time = r.ReadSingle();
        if (Area > 3 || Members > 15 || !float.IsFinite(Time) || Time < 0 || Time > 10)
            throw new InvalidDataException();
        r.BaseStream.ReadExactly(Scores); r.BaseStream.ReadExactly(Spent);
    }
}

public partial class Shift
{
    void BankConcert()
    {
        var band=Street;
        if (!band.Live || band.Area!=Chapter) return;
        band.Live=false;
        band.Record = Shop.RecordConcert(Chapter,band.Total,false) |
                      Shop.RecordConcert(Chapter,band.Pairs,true);
        if (band.Record) Save();
    }
    void StreetTick(float dt, Keys[] keys)
    {
        var band = Street;
        if (band.Area != Chapter) { band.Clear(); band.Area = Chapter; }
        band.Members = 0;
        for (int id = 0; id < 4; id++)
        {
            var p = Team[id];
            p.CoolPose(dt);
            if (!p.Online || !keys[id].OnStage || p.Loaded) continue;
            band.Members |= 1 << id;
            if (!band.Live && p.PoseTime <= .08f && keys[id].Rhythm == TapKind.Pose &&
                keys[id].BeatId == band.Serial)
            {
                switch (keys[id].Partner)
                {
                    case 0: p.Show(PoseKind.Wave,1.57f); break;
                    case 1: p.Show(PoseKind.Encore,1.06f); break;
                    case 2: p.Show(PoseKind.Somersault,.63f); break;
                    case 3: p.Show(PoseKind.Foam,1.2f); break;
                }
            }
            if (!band.Live && keys[id].Rhythm == TapKind.CountIn && keys[id].BeatId == band.Serial)
            {
                band.Begin(Chapter, NextBeatId());
                SoundAt(Sound.Rim);
            }
        }
        if (!band.Live) return;
        float old = band.Time;
        band.Time += dt;
        if (old < StreetSession.Lead*.5f && band.Time >= StreetSession.Lead*.5f) SoundAt(Sound.Rim);
        for (int id = 0; id < 4; id++)
        {
            var input = keys[id];
            if ((band.Members & (1<<id)) == 0 || input.Rhythm != TapKind.Rehearse ||
                input.BeatId != band.Serial) continue;
            float sample = input.Sample * .001f;
            if (sample < StreetSession.Lead || sample >= StreetSession.Lead + StreetSession.Length ||
                sample > band.Time + .022f || band.Time - sample > StreetSession.Grace) continue;
            float u = (sample - StreetSession.Lead) / StreetSession.Measure;
            int bar = Math.Min(3, (int)u);
            float f = u - bar;
            int pattern = band.Pattern(bar);
            int side = Tempo.Nearest(pattern,f), note = bar * 2 + side;
            int bit = 1 << note;
            if ((band.Spent[id] & bit) != 0) continue;
            band.Spent[id] |= (byte)bit;
            var player = Team[id];
            if (!Tempo.Good(pattern,f)) { Foam(player); continue; }
            int chorus = band.PlayersOn(note);
            band.Scores[id] |= (byte)bit;
            if (chorus == 0)
            {
                player.Show(side == 0 ? PoseKind.Left : PoseKind.Right);
                SoundAt(side == 0 ? Sound.TapLow : Sound.TapHigh);
            }
            else
            {
                for (int j = 0; j < 4; j++)
                    if ((band.Scores[j] & bit) != 0) Team[j].Show(PoseKind.Duet,.55f);
                if (M.Count(chorus) == 1) SoundAt(Sound.Harmony);
            }
            if (band.Total >= StreetSession.Target) band.Gift = true;
        }
        if (band.Time < StreetSession.Lead + StreetSession.Length + StreetSession.Grace) return;
        BankConcert();
        bool won = band.Total >= StreetSession.Target;
        if (won)
            for (int i = 0; i < 4; i++)
                if (band.Scores[i] != 0) Team[i].Show(PoseKind.Encore,1.06f);
        SoundAt(won ? Sound.Cheer : Sound.Bird);
    }
}
