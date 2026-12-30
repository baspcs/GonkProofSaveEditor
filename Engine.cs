// GonkProof Save Editor
// Created by baspcs with the assistance of Claude.
// Free. Download it only from Nexus Mods or github.com/baspcs, and report bugs there too. It never connects to the internet.
// Provided as is, with no warranty of any kind. Use at your own risk and keep backups. See README.txt.
// Unofficial fan tool. Not affiliated with or endorsed by CD PROJEKT RED or Anthropic.

// Cyberpunk 2077 save engine: reads sav.dat, changes only the requested values, keeps every other byte.
// The guide at the top of App.cs explains in plain English how this works, step by step.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace CpSaveEditor
{
    public class SaveFormatException : Exception { public SaveFormatException(string m) : base(m) { } }

    public static class Lz4
    {
        public static void Decode(byte[] src, int sp, int slen, byte[] dst, int dp, int dlen)
        {
            int se = sp + slen, de = dp + dlen, d0 = dp;
            while (true)
            {
                if (sp >= se) throw new SaveFormatException("Compressed data ended early.");
                int t = src[sp++], lit = t >> 4, b;
                if (lit == 15) do { b = src[sp++]; lit += b; } while (b == 255);
                if (sp + lit > se || dp + lit > de) throw new SaveFormatException("Compressed data is damaged.");
                Buffer.BlockCopy(src, sp, dst, dp, lit); sp += lit; dp += lit;
                if (sp == se) break;
                int off = src[sp] | src[sp + 1] << 8; sp += 2;
                int ml = t & 15;
                if (ml == 15) do { b = src[sp++]; ml += b; } while (b == 255);
                ml += 4;
                int m = dp - off;
                if (off == 0 || m < d0 || dp + ml > de) throw new SaveFormatException("Compressed data is damaged.");
                for (int i = 0; i < ml; i++) dst[dp++] = dst[m++];
            }
            if (dp != de) throw new SaveFormatException("Unpacked size does not match.");
        }

        public static byte[] Encode(byte[] s, int start, int len)
        {
            var o = new MemoryStream(len / 2 + 64);
            int end = start + len, anchor = start, p = start, limit = end - 12;
            var tab = new int[1 << 16];
            for (int i = 0; i < tab.Length; i++) tab[i] = -1;
            while (p < limit)
            {
                uint v = BitConverter.ToUInt32(s, p);
                int h = (int)((v * 2654435761u) >> 16);
                int m = tab[h]; tab[h] = p;
                if (m < 0 || p - m > 65535 || BitConverter.ToUInt32(s, m) != v) { p++; continue; }
                int ml = 4, max = end - 5 - p;
                while (ml < max && s[m + ml] == s[p + ml]) ml++;
                Seq(o, s, anchor, p - anchor, p - m, ml);
                p += ml; anchor = p;
            }
            Seq(o, s, anchor, end - anchor, 0, 0);
            return o.ToArray();
        }

        static void Seq(MemoryStream o, byte[] s, int lp, int lit, int off, int ml)
        {
            int mc = off == 0 ? 0 : ml - 4;
            o.WriteByte((byte)(Math.Min(lit, 15) << 4 | Math.Min(mc, 15)));
            if (lit >= 15) Ext(o, lit - 15);
            o.Write(s, lp, lit);
            if (off == 0) return;
            o.WriteByte((byte)off); o.WriteByte((byte)(off >> 8));
            if (mc >= 15) Ext(o, mc - 15);
        }
        static void Ext(MemoryStream o, int n) { while (n >= 255) { o.WriteByte(255); n -= 255; } o.WriteByte((byte)n); }
    }

    class Node { public string Name; public int Child, Off, Size, TablePos; public int End { get { return Off + Size; } } }
    class Field { public string Name, Type; public int Pos, HeadPos; }

    /// <summary>The game's self-describing data package (names, types and offsets are stored with the values).</summary>
    class Package
    {
        public readonly byte[] D; public readonly int Start, Base;
        public int Nd, Co, Cd, No, HeadPos; public List<string> Names = new List<string>();
        public List<KeyValuePair<string, int>> Chunks = new List<KeyValuePair<string, int>>();
        public Package(byte[] d, int start, bool scripts)
        {
            D = d; Start = start; int p = start;
            int ver = d[p], sec = BitConverter.ToUInt16(d, p + 2); p += 8;
            if (ver != 4 || sec < 6 || sec > 7) throw new SaveFormatException("Unknown data package version (" + ver + "/" + sec + ").");
            if (sec == 7) p += 8;
            HeadPos = p;
            No = I(p); Nd = I(p + 4); Co = I(p + 8); Cd = I(p + 12); p += 16;
            if (scripts) p += 4 + 8 * I(p);
            Base = p;
            for (int i = 0; i < (Nd - No) / 4; i++)
            {
                int q = Base + (I(Base + No + 4 * i) & 0xFFFFFF), e = q; while (d[e] != 0) e++;
                Names.Add(Encoding.UTF8.GetString(d, q, e - q));
            }
            for (int i = 0; i < (Cd - Co) / 8; i++)
                Chunks.Add(new KeyValuePair<string, int>(Names[I(Base + Co + 8 * i)], Base + I(Base + Co + 8 * i + 4)));
        }
        int I(int p) { return BitConverter.ToInt32(D, p); }
        public List<Field> Fields(int at)
        {
            var r = new List<Field>(); int n = BitConverter.ToUInt16(D, at);
            for (int i = 0; i < n; i++)
            {
                int h = at + 2 + 8 * i;
                r.Add(new Field { Name = Names[BitConverter.ToUInt16(D, h)], Type = Names[BitConverter.ToUInt16(D, h + 2)], Pos = at + I(h + 4), HeadPos = h });
            }
            return r;
        }
        public static int FlatSize(string t)
        {
            switch (t)
            {
                case "Int32": case "Uint32": case "Float": return 4;
                case "Bool": case "Uint8": case "Int8": return 1;
                case "TweakDBID": case "Uint64": case "Int64": return 8;
                case "CName": case "Uint16": case "Int16": return 2;
            }
            if (t.StartsWith("gamedata")) return 2; // enums are stored as a name index
            throw new SaveFormatException("Unexpected value type " + t + ".");
        }
        public int StructEnd(int at) { var f = Fields(at); int e = at + 2 + 8 * f.Count; foreach (var x in f) e = Math.Max(e, x.Pos + FlatSize(x.Type)); return e; }
    }

    public class SaveFile
    {
        static readonly string[] AttrNames = { "Strength", "Reflexes", "TechnicalAbility", "Intelligence", "Cool" };
        static readonly string[] ProfNames = { "Level", "StreetCred", "StrengthSkill", "ReflexesSkill", "TechnicalAbilitySkill", "IntelligenceSkill", "CoolSkill" };
        public static readonly string[] ItemNames = {
            "Items.money", "Ammo.HandgunAmmo", "Ammo.RifleAmmo", "Ammo.ShotgunAmmo", "Ammo.SniperRifleAmmo",
            "Items.CommonMaterial1", "Items.UncommonMaterial1", "Items.RareMaterial1", "Items.EpicMaterial1", "Items.LegendaryMaterial1",
            "Items.QuickHackUncommonMaterial1", "Items.QuickHackRareMaterial1", "Items.QuickHackEpicMaterial1", "Items.QuickHackLegendaryMaterial1" };

        byte[] raw, data, origData; int fz, dataStart, footer; List<int[]> chunks = new List<int[]>(); List<Node> nodes = new List<Node>();
        const int Block = 0x40000;
        public uint GameVersion, SaveVersion;
        /// <summary>Values that exist in this save. Keys: lvl.X, xp.X, attr.X, pts.X, item.X</summary>
        public Dictionary<string, long> Values = new Dictionary<string, long>();
        public string StatsNote; public bool StatsOk;

        class Slot { public int Pos = -1; public int StructPos; public string FieldName; public string[] Order; public int FloatPos = -1; }
        Dictionary<string, Slot> slots;

        public SaveFile(byte[] file)
        {
            raw = file; Unpack(); origData = (byte[])data.Clone(); Locate();
        }

        #region container
        static int Find(byte[] b, string s, int from, int to)
        {
            for (int i = from; i <= to - s.Length; i++) { int j = 0; while (j < s.Length && b[i + j] == s[j]) j++; if (j == s.Length) return i; }
            return -1;
        }
        static bool Is(byte[] b, int p, string s) { if (p < 0 || p + s.Length > b.Length) return false; for (int i = 0; i < s.Length; i++) if (b[p + i] != s[i]) return false; return true; }
        static int Vlq(byte[] b, ref int p)
        {
            int c = b[p++]; bool neg = (c & 0x80) != 0; int v = c & 0x3F;
            if ((c & 0x40) != 0) { int s = 6; do { c = b[p++]; v |= (c & 0x7F) << s; s += 7; } while ((c & 0x80) != 0); }
            return neg ? -v : v;
        }
        static string Str(byte[] b, ref int p)
        {
            int n = Vlq(b, ref p); string s;
            if (n < 0) { s = Encoding.UTF8.GetString(b, p, -n); p -= n; } else { s = Encoding.Unicode.GetString(b, p, 2 * n); p += 2 * n; }
            return s;
        }
        void Unpack()
        {
            if (raw.Length < 64 || !Is(raw, 0, "VASC")) throw new SaveFormatException("This is not a Cyberpunk 2077 save.");
            SaveVersion = BitConverter.ToUInt32(raw, 4); GameVersion = BitConverter.ToUInt32(raw, 8);
            if (GameVersion < 2000) throw new SaveFormatException("Saves from before version 2.0 are not supported.");
            fz = Find(raw, "FZLC", 0, Math.Min(raw.Length, 4096));
            if (fz < 0 || !Is(raw, raw.Length - 4, "ENOD")) throw new SaveFormatException("The save looks incomplete or damaged.");
            int n = BitConverter.ToInt32(raw, fz + 4), total = 0;
            for (int i = 0; i < n; i++)
            {
                int q = fz + 8 + 12 * i; var c = new[] { BitConverter.ToInt32(raw, q), BitConverter.ToInt32(raw, q + 4), BitConverter.ToInt32(raw, q + 8) };
                if (!Is(raw, c[0], "4ZLX") || (i < n - 1 && c[2] != Block)) throw new SaveFormatException("Unexpected layout in the compressed data.");
                chunks.Add(c); total += c[2];
            }
            data = new byte[total]; int dp = 0; dataStart = chunks[0][0];
            foreach (var c in chunks) { Lz4.Decode(raw, c[0] + 8, c[1] - 8, data, dp, c[2]); dp += c[2]; }
            footer = BitConverter.ToInt32(raw, raw.Length - 8);
            var last = chunks[n - 1];
            if (!Is(raw, footer, "EDON") || last[0] + last[1] != footer) throw new SaveFormatException("The save's index is not where it should be.");
            int p = footer + 4; int cnt = Vlq(raw, ref p);
            for (int i = 0; i < cnt; i++)
            {
                var nd = new Node { Name = Str(raw, ref p) }; nd.TablePos = p + 8 - footer;
                nd.Child = BitConverter.ToInt32(raw, p + 4); nd.Off = BitConverter.ToInt32(raw, p + 8) - dataStart; nd.Size = BitConverter.ToInt32(raw, p + 12); p += 16;
                nodes.Add(nd);
            }
            if (p != raw.Length - 8) throw new SaveFormatException("The save's index has unexpected extra data.");
        }
        public byte[] Pack()
        {
            var o = new MemoryStream(raw.Length + 65536); o.Write(raw, 0, dataStart);
            var table = new List<int[]>(); int i = 0;
            for (int p = 0; p < data.Length; p += Block, i++)
            {
                int len = Math.Min(Block, data.Length - p), at = (int)o.Position;
                bool same = i < chunks.Count && chunks[i][2] == len && Equal(data, origData, p, len);
                if (same) o.Write(raw, chunks[i][0], chunks[i][1]);
                else
                {
                    var z = Lz4.Encode(data, p, len);
                    o.Write(Encoding.ASCII.GetBytes("4ZLX"), 0, 4); o.Write(BitConverter.GetBytes(len), 0, 4); o.Write(z, 0, z.Length);
                }
                table.Add(new[] { at, (int)o.Position - at, len });
            }
            if (fz + 8 + 12 * table.Count > dataStart) throw new SaveFormatException("The save is too large to edit.");
            int foot = (int)o.Position;
            var f = new byte[raw.Length - footer]; Buffer.BlockCopy(raw, footer, f, 0, f.Length);
            foreach (var n in nodes) { Put(f, n.TablePos, n.Off + dataStart); Put(f, n.TablePos + 4, n.Size); }
            Put(f, f.Length - 8, foot); o.Write(f, 0, f.Length);
            var r = o.ToArray(); Put(r, fz + 4, table.Count);
            // the game leaves old entries behind the used part of the table; they are kept as they are
            for (i = table.Count; i < chunks.Count; i++) for (int k = 0; k < 12; k++) r[fz + 8 + 12 * i + k] = 0;
            for (i = 0; i < table.Count; i++) for (int k = 0; k < 3; k++) Put(r, fz + 8 + 12 * i + 4 * k, table[i][k]);
            return r;
        }
        static bool Equal(byte[] a, byte[] b, int p, int n) { if (p + n > b.Length) return false; for (int i = p; i < p + n; i++) if (a[i] != b[i]) return false; return true; }
        static void Put(byte[] b, int p, int v) { b[p] = (byte)v; b[p + 1] = (byte)(v >> 8); b[p + 2] = (byte)(v >> 16); b[p + 3] = (byte)(v >> 24); }
        #endregion

        #region locating values
        static ulong Fnv(string s) { ulong v = 0xcbf29ce484222325UL; foreach (char c in s) v = unchecked((v ^ c) * 0x100000001b3UL); return v; }
        static uint Crc(string s) { uint c = 0xFFFFFFFF; foreach (char ch in s) { c ^= ch; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? c >> 1 ^ 0xEDB88320 : c >> 1; } return ~c; }
        static ulong TweakId(string s) { return Crc(s) | (ulong)s.Length << 32; }
        Node One(string name)
        {
            var l = nodes.Where(x => x.Name == name).ToList();
            if (l.Count != 1) throw new SaveFormatException("Could not find the " + name + " section."); return l[0];
        }
        Package Scripts() { var n = One("ScriptableSystemsContainer"); return new Package(data, n.Off + 8, true); }

        void Locate()
        {
            slots = new Dictionary<string, Slot>(); Values.Clear();
            var k = Scripts(); int dev = -1;
            foreach (var c in k.Chunks) if (c.Key == "PlayerDevelopmentData")
                {
                    var o = k.Fields(c.Value).FirstOrDefault(x => x.Name == "ownerID"); if (o == null) continue;
                    var h = k.Fields(o.Pos).FirstOrDefault(x => x.Name == "hash");
                    if (h != null && BitConverter.ToUInt64(data, h.Pos) == 1) { if (dev >= 0) throw new SaveFormatException("Found V's data twice."); dev = c.Value; }
                }
            if (dev < 0) throw new SaveFormatException("Could not find V's character data.");
            Each(k, dev, "proficiencies", "type", "", (t, at) =>
            {
                if (!ProfNames.Contains(t)) return;
                var ord = new[] { "type", "currentLevel", "maxLevel", "isAtMaxLevel", "currentExp", "expToLevel", "spentPerkPoints" };
                Add(k, "lvl." + t, at, "currentLevel", ord); Add(k, "xp." + t, at, "currentExp", ord);
            });
            Each(k, dev, "attributes", "attributeName", "", (t, at) => { if (AttrNames.Contains(t)) Add(k, "attr." + t, at, "value", new[] { "attributeName", "value", "id" }); });
            // the first point type (Attribute) is the default, so the game leaves its name out
            Each(k, dev, "devPoints", "type", "Attribute", (t, at) => { if (t == "Attribute" || t == "Primary" || t == "Espionage") Add(k, "pts." + t, at, "unspent", new[] { "type", "spent", "unspent" }); });
            LocateStats(); LocateItems();
        }
        void Each(Package k, int cls, string array, string typeField, string dflt, Action<string, int> f)
        {
            var a = k.Fields(cls).FirstOrDefault(x => x.Name == array); if (a == null) return;
            int n = BitConverter.ToInt32(data, a.Pos), p = a.Pos + 4;
            for (int i = 0; i < n; i++)
            {
                var t = k.Fields(p).FirstOrDefault(x => x.Name == typeField);
                f(t == null ? dflt : k.Names[BitConverter.ToUInt16(data, t.Pos)], p); p = k.StructEnd(p);
            }
        }
        void Add(Package k, string key, int at, string field, string[] order)
        {
            if (slots.ContainsKey(key)) throw new SaveFormatException("Found " + key + " twice.");
            var f = k.Fields(at).FirstOrDefault(x => x.Name == field);
            if (f != null && f.Type != "Int32") throw new SaveFormatException("Unexpected type for " + field + ".");
            slots[key] = new Slot { Pos = f == null ? -1 : f.Pos, StructPos = at, FieldName = field, Order = order };
            Values[key] = f == null ? 0 : BitConverter.ToInt32(data, f.Pos);
        }
        void LocateStats()
        {
            var n = One("StatsSystem"); var pre = Encoding.ASCII.GetBytes("\0gameConstantStatModifier"); pre[0] = 0x80 | 24;
            var want = new Dictionary<ulong, string>();
            foreach (var a in AttrNames) want[Fnv(a)] = "attr." + a;
            foreach (var a in ProfNames) want[Fnv(a)] = "lvl." + a;
            StatsOk = true; StatsNote = null; var hits = new Dictionary<string, int>();
            for (int p = n.Off; p < n.End - 41; p++)
            {
                if (data[p] != pre[0] || data[p + 1] != pre[1]) continue;
                int j = 2; while (j < pre.Length && data[p + j] == pre[j]) j++; if (j < pre.Length) continue;
                string key; if (!want.TryGetValue(BitConverter.ToUInt64(data, p + 25), out key)) continue;
                int c; hits.TryGetValue(key, out c); hits[key] = c + 1;
                if (slots.ContainsKey(key)) slots[key].FloatPos = p + 37;
            }
            foreach (var key in want.Values)
            {
                int c; hits.TryGetValue(key, out c);
                if (c != 1 || !slots.ContainsKey(key) || BitConverter.ToSingle(data, slots[key].FloatPos) != Values[key]) StatsOk = false;
            }
            if (!StatsOk) StatsNote = "Level, skill levels and attributes are locked for this save, because its second copy of them could not be matched safely.";
        }
        void LocateItems()
        {
            var want = ItemNames.ToDictionary(TweakId, x => "item." + x);
            var n = One("inventory"); int p = n.Off + 4, inv = BitConverter.ToInt32(data, p), ch = n.Child; p += 4;
            for (int i = 0; i < inv; i++)
            {
                ulong id = BitConverter.ToUInt64(data, p); int cnt = BitConverter.ToInt32(data, p + 8); p += 12;
                for (int j = 0; j < cnt; j++)
                {
                    ulong item = BitConverter.ToUInt64(data, p); uint seed = BitConverter.ToUInt32(data, p + 8); int st = data[p + 12]; p += 16;
                    var nd = nodes[ch++];
                    if (nd.Name != "itemData" || nd.Off != p) throw new SaveFormatException("The inventory is not laid out as expected.");
                    string key; bool qty = (st & 2) != 0 || (st == 0 && seed == 2);
                    if (id == 1 && qty && want.TryGetValue(item, out key) && !slots.ContainsKey(key))
                    { slots[key] = new Slot { Pos = p + 25 }; Values[key] = BitConverter.ToUInt32(data, p + 25); }
                    p = nd.End;
                }
            }
            if (p != n.End) throw new SaveFormatException("The inventory is not laid out as expected.");
        }
        #endregion

        #region changing values
        public void Set(string key, long v)
        {
            // (level and attributes are stored twice, so both copies are written)
            Slot s; if (!slots.TryGetValue(key, out s)) throw new SaveFormatException(key + " is not in this save.");
            if (v < 0 || v > int.MaxValue) throw new SaveFormatException("Value out of range.");
            if (Values[key] == v) return;
            bool twin = key.StartsWith("lvl.") || key.StartsWith("attr.");
            if (twin && !StatsOk) throw new SaveFormatException(StatsNote);
            if (s.Pos < 0) { InsertField(key); Locate(); s = slots[key]; if (s.Pos < 0) throw new SaveFormatException("Could not add the value."); }
            Put(data, s.Pos, (int)v);
            if (twin) Buffer.BlockCopy(BitConverter.GetBytes((float)v), 0, data, s.FloatPos, 4);
            Values[key] = v;
        }

        // The game leaves out values that are 0. To set one, room is made for it and every offset after it is moved along.
        void InsertField(string key)
        {
            NameIndex("Int32"); NameIndex(slots[key].FieldName); // may add to the name list and move things
            Locate(); var s = slots[key];
            var k = Scripts(); var f = k.Fields(s.StructPos); int rank = Array.IndexOf(s.Order, s.FieldName);
            int idx = f.Count(x => Array.IndexOf(s.Order, x.Name) < rank);
            int head = s.StructPos + 2 + 8 * idx, body = idx < f.Count ? f[idx].Pos : k.StructEnd(s.StructPos);
            var h = new byte[8]; int ni = k.Names.IndexOf(s.FieldName), ti = k.Names.IndexOf("Int32");
            h[0] = (byte)ni; h[1] = (byte)(ni >> 8); h[2] = (byte)ti; h[3] = (byte)(ti >> 8); Put(h, 4, body + 8 - s.StructPos);
            var ptr = Pointers(k);
            foreach (var x in f) ptr.Add(new[] { x.HeadPos + 4, s.StructPos, x.Pos, 0 });
            int owner = k.Chunks.Where(c => c.Value < s.StructPos).OrderByDescending(c => c.Value).First().Value;
            foreach (var x in k.Fields(owner)) ptr.Add(new[] { x.HeadPos + 4, owner, x.Pos, 0 });
            int sp = s.StructPos, cnt = f.Count + 1;
            Insert(k, ptr, head, h, body, new byte[4]);
            data[sp] = (byte)cnt; data[sp + 1] = (byte)(cnt >> 8);
        }
        void NameIndex(string name)
        {
            var k = Scripts(); if (k.Names.Contains(name)) return;
            var txt = Encoding.UTF8.GetBytes(name + "\0"); int p1 = k.Base + k.Nd, p2 = k.Base + k.Co;
            int lastDesc = BitConverter.ToInt32(data, p1 - 4), lastLen = Encoding.UTF8.GetByteCount(k.Names[k.Names.Count - 1]);
            int szExtra = (int)((uint)lastDesc >> 24) - lastLen; // whether the stored length counts the ending zero
            var d = BitConverter.GetBytes((p2 + 4 - k.Base) | (txt.Length - 1 + szExtra) << 24);
            Insert(k, Pointers(k), p1, d, p2, txt);
        }
        // {position of the offset, what it is relative to, what it points at, 1 = only the low 24 bits}
        List<int[]> Pointers(Package k)
        {
            var r = new List<int[]>(); int b = k.Base;
            r.Add(new[] { k.HeadPos + 4, b, b + k.Nd, 0 }); r.Add(new[] { k.HeadPos + 8, b, b + k.Co, 0 }); r.Add(new[] { k.HeadPos + 12, b, b + k.Cd, 0 });
            for (int i = 0; i < k.Names.Count; i++) { int q = b + k.No + 4 * i; r.Add(new[] { q, b, b + (BitConverter.ToInt32(data, q) & 0xFFFFFF), 1 }); }
            for (int i = 0; i < k.Chunks.Count; i++) r.Add(new[] { b + k.Co + 8 * i + 4, b, k.Chunks[i].Value, 0 });
            return r;
        }
        void Insert(Package k, List<int[]> ptr, int a, byte[] ab, int b, byte[] bb)
        {
            Func<int, int> sh = x => x + (x >= a ? ab.Length : 0) + (x >= b ? bb.Length : 0);
            var n = One("ScriptableSystemsContainer"); int add = ab.Length + bb.Length;
            var o = new byte[data.Length + add];
            Buffer.BlockCopy(data, 0, o, 0, a); Buffer.BlockCopy(ab, 0, o, a, ab.Length);
            Buffer.BlockCopy(data, a, o, a + ab.Length, b - a); Buffer.BlockCopy(bb, 0, o, b + ab.Length, bb.Length);
            Buffer.BlockCopy(data, b, o, b + add, data.Length - b);
            foreach (var p in ptr)
            {
                int at = sh(p[0]), v = sh(p[2]) - sh(p[1]);
                if (p[3] == 1) { if (v > 0xFFFFFF) throw new SaveFormatException("The save is too large to edit."); v |= BitConverter.ToInt32(o, at) & unchecked((int)0xFF000000); }
                Put(o, at, v);
            }
            Put(o, n.Off + 4, BitConverter.ToInt32(data, n.Off + 4) + add);
            foreach (var x in nodes)
            {
                if (x.Off >= b) x.Off += add;
                else if (x.Off < a && x.End > b) x.Size += add;
            }
            data = o;
        }
        #endregion

        /// <summary>Applies the changes, packs the save, then opens the result again to prove that it holds exactly those changes.</summary>
        public static byte[] Edit(byte[] file, Dictionary<string, long> changes)
        {
            var s = new SaveFile(file); var before = new Dictionary<string, long>(s.Values);
            foreach (var c in changes) s.Set(c.Key, c.Value);
            var r = s.Pack(); var t = new SaveFile(r);
            if (t.StatsOk != s.StatsOk || t.Values.Count != before.Count || t.nodes.Count != s.nodes.Count) throw new SaveFormatException("The edited save did not pass its check, so nothing was written.");
            foreach (var v in before)
            {
                long want; if (!changes.TryGetValue(v.Key, out want)) want = v.Value;
                if (t.Values[v.Key] != want) throw new SaveFormatException("The edited save did not pass its check (" + v.Key + "), so nothing was written.");
            }
            return r;
        }
        internal byte[] Data { get { return data; } }
    }
}
