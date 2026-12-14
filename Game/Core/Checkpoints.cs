using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace Boba;

public partial class Shift
{
    // The host alone owns the random sequence. Replaying bounded draws preserves
    // the next orders and spill locations without sending the seed to clients.
    int orderSeed, orderDraws;
    int Roll(int bound) { orderDraws++; return rng.Next(bound); }
    void SeedOrders(int seed, int draws)
    {
        orderSeed = seed;
        orderDraws = draws;
        rng = new Random(seed);
        for (int i = 0; i < draws; i++) rng.Next(2);
    }

    public int Awaiting;
    public bool Suspended => Stage == Stage.Open && Awaiting != 0;
    internal void WriteSession(BinaryWriter writer)
    {
        Write(writer);
        Shop.WriteRoster(writer);
        writer.Write(goalFraction);
        writer.Write(orderSeed);
        writer.Write(orderDraws);
        foreach (var p in Team)
        {
            writer.Write(p.Id.ToByteArray());
            writer.Write(p.Bump); writer.Write(p.CallTimer);
        }
    }
    internal static Shift ReadSession(BinaryReader reader, bool withMusic = true)
    {
        var s = new Shift(new Shop());
        s.Read(reader, withMusic);
        if (s.Stage != Stage.Open || !s.Team[0].Online || s.StartDay != s.Shop.Day ||
            s.People != s.Count || !float.IsFinite(s.Time) || s.Time <= 0 || s.Time > s.Duration)
            throw new InvalidDataException();
        s.Shop.ReadRoster(reader);
        s.goalFraction = reader.ReadDouble();
        if (!double.IsFinite(s.goalFraction) || Math.Abs(s.goalFraction) > .500001) throw new InvalidDataException();
        int seed = reader.ReadInt32(), draws = reader.ReadInt32();
        if (draws < 0 || draws > 100000) throw new InvalidDataException();
        s.SeedOrders(seed, draws);
        for (int i = 0; i < 4; i++)
        {
            var p = s.Team[i];
            p.Id = new Guid(reader.ReadBytes(16));
            p.Bump = reader.ReadSingle(); p.CallTimer = reader.ReadSingle();
            p.Walking = p.Moving = false;
            p.Receipt = p.Ack = 0;
            if (p.Id != Guid.Empty)
            {
                if (!s.Shop.Roster.TryGetValue(p.Id, out p.Record))
                    throw new InvalidDataException();
            }
            else if (p.Online || p.Participated) throw new InvalidDataException();
            if (p.Online) s.Awaiting |= 1 << i;
            if (i > 0) p.Online = false;
        }
        return s;
    }
    public void ResumeService()
    {
        if (!Suspended) return;
        int before = Awaiting;
        Awaiting = 0;
        // A returning employee keeps their hands intact. Release a missing worker's
        // box and order claim exactly once through the normal disconnect path.
        for (int i = 1; i <= 3; i++)
        {
            if ((before & (1 << i)) == 0 || Team[i].Online) continue;
            Team[i].Online = true;
            Depart(i);
        }
        AdjustStaffing();
        SoundAt(Sound.Bell);
    }
}

public static partial class Storage
{
    const int PreviousSession = 0x53455302, SessionFormat = 0x53455303;
    public static string CurrentSession => FileName + ".shift";
    public static bool HasSession => File.Exists(CurrentSession) || File.Exists(CurrentSession + ".bak");
    public static FileStream Lease()
    {
        Directory.CreateDirectory(Folder);
        return new FileStream(FileName + ".play", FileMode.OpenOrCreate, FileAccess.ReadWrite,
            FileShare.None, 1, FileOptions.DeleteOnClose);
    }
    // Bind the in-progress shift to the last committed shop. A crash between
    // settlement and removing this file cannot credit the same shift twice.
    static byte[] Revision()
    {
        using var stream = File.OpenRead(FileName);
        return SHA256.HashData(stream);
    }
    public static bool Checkpoint(Shift state)
    {
        if (state.Stage != Stage.Open || state.Team[0].Id == Guid.Empty) return false;
        if (state.Suspended) return HasSession;
        try
        {
            var path = CurrentSession;
            using var m = new MemoryStream();
            using (var w = new BinaryWriter(m, System.Text.Encoding.UTF8, true))
            {
                w.Write(SessionFormat);
                w.Write(Revision());
                w.Write((byte)Card);
                state.WriteSession(w);
                w.Write(Hash(m.GetBuffer(), (int)m.Length));
            }
            using (var file = new FileStream(path + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None))
            {
                file.Write(m.GetBuffer(), 0, (int)m.Length);
                file.Flush(true);
            }
            if (File.Exists(path)) File.Replace(path + ".tmp", path, path + ".bak");
            else File.Move(path + ".tmp", path);
            return true;
        }
        catch (Exception) { Warning = "本局暂存失败，请检查磁盘空间"; return false; }
    }
    public static Shift RestoreSession()
    {
        if (!HasSession || !File.Exists(FileName)) return null;
        foreach (string path in new[] { CurrentSession, CurrentSession + ".bak" })
        {
            try
            {
                if (!File.Exists(path)) continue;
                if (new FileInfo(path).Length is < 44 or > 196608) throw new InvalidDataException();
                var bytes = File.ReadAllBytes(path);
                if (BitConverter.ToUInt32(bytes, bytes.Length - 4) != Hash(bytes, bytes.Length - 4)) throw new InvalidDataException();
                using var r = new BinaryReader(new MemoryStream(bytes, false));
                int format = r.ReadInt32();
                if (format != PreviousSession && format != SessionFormat || !r.ReadBytes(32).SequenceEqual(Revision())) continue;
                var card = r.ReadByte();
                var restored = Shift.ReadSession(r, format == SessionFormat);
                if (r.BaseStream.Position != bytes.Length - 4 || card is < 1 or > 4) throw new InvalidDataException();
                restored.OriginalCard = card;
                Warning = path.EndsWith(".bak") ? "从备份恢复了营业进度" : "";
                return restored;
            }
            catch (Exception) { Warning = "暂存无法读取，回到上次开门前"; }
        }
        return null;
    }
    public static void RetireSession()
    {
        // Only generated transient data for the open slot. The committed store
        // and its last good backup are never removed here.
        foreach (var path in new[] { CurrentSession, CurrentSession + ".bak" })
            try { if (File.Exists(path)) File.Delete(path); } catch (IOException) { }
            catch (UnauthorizedAccessException) { }
    }
}

public partial class Shift
{
    public int OriginalCard;
}
