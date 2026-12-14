using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace Boba;

// A local card proves ownership of a seat independently of IP, nickname and join order.
// Only a fingerprint is stored in the host's ledger. No private keys or addresses in saves.
public sealed class BadgeKey : IDisposable
{
    readonly ECDsa key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
    public readonly byte[] Public;
    public Guid Id => Fingerprint(Public);
    public static Guid Fingerprint(byte[] data) => new(SHA256.HashData(data).AsSpan(0, 16));
    public BadgeKey(string path = null)
    {
        if (path != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            if (!File.Exists(path))
            {
                string tmp = path + "." + Guid.NewGuid().ToString("N");
                File.WriteAllBytes(tmp, key.ExportPkcs8PrivateKey());
                try { File.Move(tmp, path); }
                catch (IOException) when (File.Exists(path)) { File.Delete(tmp); }
            }
            key.ImportPkcs8PrivateKey(File.ReadAllBytes(path), out _);
        }
        Public = key.ExportSubjectPublicKeyInfo();
    }
    public byte[] Sign(byte[] ticket) => key.SignData(ticket, HashAlgorithmName.SHA256);
    public static Guid Verify(byte[] nonce, byte[] data, byte[] signature)
    {
        if (nonce == null || nonce.Length != 32 || data.Length != 91 || signature.Length != 64)
            return Guid.Empty;
        using var e = ECDsa.Create();
        e.ImportSubjectPublicKeyInfo(data, out int n);
        return n == data.Length && e.KeySize == 256 && e.VerifyData(nonce, signature, HashAlgorithmName.SHA256)
             ? Fingerprint(data) : Guid.Empty;
    }
    public void Dispose() => key.Dispose();
}

public sealed class Career
{
    public static readonly string[] Names = { "米粒", "桃酥", "小满", "芝麻", "布丁", "阿芋", "桑葚", "糯米", "柚子", "椰椰", "小葵", "豆沙", "汽水", "檬檬", "小麦", "果冻" };
    // Hat 0 follows the team outfit. A personal gift is one-based.
    public int Hat;
    public int Accessory => Hat == 0 ? 0 : Visitor.Book[Hat-1].Hat;
    public int Name, Duty, Shifts, Cups, Boxes, Best, LastDay;
    public ulong Wins;
    public readonly int[] XP = new int[4];
    public int Cleared => System.Numerics.BitOperations.PopCount(Wins);
    public string Alias => Names[Name];
    public int Rank(int role)
    {
        int n = 0;
        while (n < 5 && XP[role] >= Menu.Tiers[n + 1]) n++;
        return n;
    }
    public void Write(BinaryWriter w)
    {
        w.Write((byte)Name);
        // The lower three bits remain the role and legacy role-only cards still load.
        w.Write((byte)(Duty | (Hat << 3)));
        w.Write(Shifts);
        w.Write(Cups);
        w.Write(Boxes);
        w.Write(Best);
        w.Write(LastDay);
        w.Write(Wins);
        foreach (int n in XP) w.Write(n);
    }
    public static Career Read(BinaryReader r)
    {
        var c = new Career { Name = r.ReadByte(), Duty = r.ReadByte(), Shifts = r.ReadInt32(), Cups = r.ReadInt32(),
            Boxes = r.ReadInt32(), Best = r.ReadInt32(), LastDay = r.ReadInt32(), Wins = r.ReadUInt64() };
        c.Hat = c.Duty >> 3;
        c.Duty &= 7;
        if (c.Hat > Visitor.Book.Length || c.Name >= Names.Length || c.Duty > 4 || c.Shifts < 0 || c.Cups < 0 || c.Boxes < 0 || c.Best < 0 ||
            c.LastDay < 0 || c.LastDay > 100000 || c.Wins >> Voyage.Total != 0) throw new InvalidDataException();
        for (int i = 0; i < 4; i++) c.XP[i] = M.Limit(r.ReadInt32(), 0, 100000000);
        return c;
    }
}

public sealed partial class Shop
{
    public const int MaxPartners = 1024;
    // This dictionary is deliberately excluded from Write(), which is used for live snapshots.
    public readonly Dictionary<Guid, Career> Roster = new();
    public Career Partner(Guid id, int name)
    {
        if (!Roster.TryGetValue(id, out Career c))
        {
            if (Roster.Count >= MaxPartners) return null;
            Roster.Add(id, c = new Career());
        }
        c.Name = M.Limit(name, 0, Career.Names.Length - 1);
        return c;
    }
    public void WriteRoster(BinaryWriter w)
    {
        w.Write(Roster.Count);
        foreach (var (id, card) in Roster)
        {
            w.Write(id.ToByteArray());
            card.Write(w);
        }
    }
    public void ReadRoster(BinaryReader r)
    {
        int count = r.ReadInt32();
        if (count < 0 || count > MaxPartners) throw new InvalidDataException();
        for (int i = 0; i < count; i++)
        {
            Guid id = new(r.ReadBytes(16));
            if (id == Guid.Empty || !Roster.TryAdd(id, Career.Read(r))) throw new InvalidDataException();
        }
    }
    public int Inherited;
    public int[] Reserve = new int[6], Pending = new int[6];
    public int Tank => 8 + (Built(1) ? 2 : 0) + Expansion + (Progress > 24 ? 1 : 0);
    public int Total(int i) => Stock[i] + Reserve[i] + Pending[i];
    public int Waiting => Array.FindIndex(Pending, n => n > 0);
    public void WriteSupply(BinaryWriter w)
    {
        w.Write((byte)Inherited);
        for (int i = 0; i < 6; i++)
        {
            w.Write((byte)Reserve[i]);
            w.Write((byte)Pending[i]);
        }
        SaveProjects(w);
        SaveTales(w);
    }
    public void ReadSupply(BinaryReader r)
    {
        Inherited = r.ReadByte();
        if (Inherited > 12) throw new InvalidDataException();
        for (int i = 0; i < 6; i++)
        {
            Reserve[i] = r.ReadByte();
            Pending[i] = r.ReadByte();
            if (Pending[i] is not (0 or 6) || Total(i) > 120) throw new InvalidDataException();
        }
        LoadProjects(r);
        LoadTales(r);
    }
    public void InheritShop()
    {
        int[] oldDays = { 1, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 12 };
        foreach (int d in oldDays) if (Progress >= d) Inherited++;
        ulong old = Stamps;
        Stamps = 0;
        for (int i = 15; i >= 0; i--)
        {
            int k = Voyage.Migrate(i + 1) - 1;
            if ((old & (1UL << i)) != 0) Stamps |= 1UL << k;
            if (k == i) continue;
            Medals[k] = Medals[i];
            Records[k] = Records[i];
            Medals[i] = Records[i] = 0;
        }
        Day = Voyage.Migrate(Day);
        Peak = Voyage.Migrate(Peak);
        foreach (var row in Diary) row.Day = Voyage.Migrate(row.Day);
        for (int i = 0; i < 6; i++)
        {
            Reserve[i] = Math.Max(0, Stock[i] - Tank);
            Stock[i] -= Reserve[i];
        }
    }
}
