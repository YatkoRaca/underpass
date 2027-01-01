// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.Text;

namespace Underpass
{
    static class Packet
    {
        public const int MaxSegment = 1300;

        public static int Read16(byte[] p, int o) { return (p[o] << 8) | p[o + 1]; }
        public static void Write16(byte[] p, int o, int d) { p[o] = (byte)(d >> 8); p[o + 1] = (byte)d; }
        public static uint Read32(byte[] p, int o) { return ((uint)p[o] << 24) | ((uint)p[o + 1] << 16) | ((uint)p[o + 2] << 8) | p[o + 3]; }
        static void Write32(byte[] p, int o, uint d) { p[o] = (byte)(d >> 24); p[o + 1] = (byte)(d >> 16); p[o + 2] = (byte)(d >> 8); p[o + 3] = (byte)d; }

        public static int IpLength(byte[] p, int length, int protocol)
        {
            if (length < 20) return -1;
            int version = p[0] >> 4;
            if (version == 4)
            {
                int headerLength = (p[0] & 15) * 4;
                return headerLength >= 20 && length >= headerLength && p[9] == protocol ? headerLength : -1;
            }
            return version == 6 && length >= 40 && p[6] == protocol ? 40 : -1;
        }

        public static int TcpData(byte[] p, int length, int ip)
        {
            if (ip < 0 || length < ip + 20) return -1;
            int data = ip + (p[ip + 12] >> 4) * 4;
            return data >= ip + 20 && data <= length ? data : -1;
        }

        public static List<byte[]> Split(byte[] p, int length, int ip, int data)
        {
            var result = new List<byte[]>();
            int total = length - data;
            for (int o = 0; o < total; )
            {
                int n = o == 0 ? 1 : Math.Min(MaxSegment, total - o);
                bool end = o + n >= total;
                var y = new byte[data + n];
                Buffer.BlockCopy(p, 0, y, 0, data);
                Buffer.BlockCopy(p, data + o, y, data, n);
                Write32(y, ip + 4, unchecked(Read32(p, ip + 4) + (uint)o));
                if (!end) y[ip + 13] = (byte)(y[ip + 13] & ~0x09);
                if ((p[0] >> 4) == 4)
                {
                    Write16(y, 2, y.Length);
                    Write16(y, 4, (Read16(p, 4) + result.Count) & 0xFFFF);
                }
                else Write16(y, 4, y.Length - 40);
                result.Add(y);
                o += n;
            }
            return result;
        }

        static int Extension(byte[] p, int o, int end, int wanted, out int length)
        {
            length = 0;
            try
            {
                int recordEnd = o + 5 + Read16(p, o + 3);
                o += 5 + 4 + 2 + 32;
                o += 1 + p[o];
                o += 2 + Read16(p, o);
                o += 1 + p[o];
                o += 2;
                while (o + 4 <= end && o + 4 <= recordEnd)
                {
                    length = Read16(p, o + 2);
                    if (Read16(p, o) == wanted) return o + 4 + length <= end ? o + 4 : -2;
                    o += 4 + length;
                }
                return recordEnd > end ? -2 : -1;
            }
            catch (IndexOutOfRangeException) { return -2; }
        }

        public static string SiteName(byte[] p, int o, int end)
        {
            int n, v = Extension(p, o, end, 0, out n);
            if (v < 0 || n < 6) return null;
            int name = Read16(p, v + 3);
            return name > 0 && name < 256 && 5 + name <= n ? Encoding.ASCII.GetString(p, v + 5, name) : null;
        }

        public static bool IsOldTls(byte[] p, int o, int end)
        {
            int n, v = Extension(p, o, end, 43, out n);
            if (v == -2) return false;
            for (int i = v + 1; v >= 0 && i + 1 < v + n; i += 2) if (Read16(p, i) == 0x0304) return false;
            return true;
        }

        public static int Distance(byte ttl) { return (ttl <= 64 ? 64 : ttl <= 128 ? 128 : 255) - ttl; }

        public static byte[] Decoy(byte[] p, int ip, int data, int ttl)
        {
            byte[] name = Encoding.ASCII.GetBytes("www.w3.org"), random = new byte[32];
            new Random().NextBytes(random);
            var extension = new List<byte> { 0, 0, 0, (byte)(name.Length + 5), 0, (byte)(name.Length + 3), 0, 0, (byte)name.Length };
            extension.AddRange(name);
            extension.AddRange(new byte[] { 0, 10, 0, 4, 0, 2, 0, 23, 0, 11, 0, 2, 1, 0, 0, 13, 0, 4, 0, 2, 4, 1 });
            var body = new List<byte> { 3, 3 };
            body.AddRange(random);
            body.AddRange(new byte[] { 0, 0, 4, 0xC0, 0x2F, 0xC0, 0x30, 1, 0, 0, (byte)extension.Count });
            body.AddRange(extension);
            var y = new byte[data + 9 + body.Count];
            Buffer.BlockCopy(p, 0, y, 0, data);
            new byte[] { 0x16, 3, 1, 0, (byte)(body.Count + 4), 1, 0, 0, (byte)body.Count }.CopyTo(y, data);
            body.CopyTo(y, data + 9);
            Write16(y, 2, y.Length);
            y[8] = (byte)ttl;
            return y;
        }

        public static byte[] Reset(byte[] p, int ip, bool toProgram, uint sequence, uint ack)
        {
            bool v6 = p[0] >> 4 == 6;
            int b = v6 ? 40 : 20, n = v6 ? 16 : 4, source = v6 ? 8 : 12, target = source + n;
            var y = new byte[b + 20];
            if (v6) { y[0] = 0x60; y[5] = 20; y[6] = 6; y[7] = 64; } else { y[0] = 0x45; y[3] = 40; y[8] = 64; y[9] = 6; }
            Buffer.BlockCopy(p, toProgram ? target : source, y, source, n);
            Buffer.BlockCopy(p, toProgram ? source : target, y, target, n);
            Buffer.BlockCopy(p, toProgram ? ip + 2 : ip, y, b, 2);
            Buffer.BlockCopy(p, toProgram ? ip : ip + 2, y, b + 2, 2);
            Write32(y, b + 4, sequence); Write32(y, b + 8, ack);
            y[b + 12] = 0x50; y[b + 13] = 0x14;
            return y;
        }

        public static byte[] ReplaceUdp(byte[] p, int ip, byte[] data)
        {
            var y = new byte[ip + 8 + data.Length];
            Buffer.BlockCopy(p, 0, y, 0, ip + 8);
            Buffer.BlockCopy(data, 0, y, ip + 8, data.Length);
            Write16(y, ip + 4, 8 + data.Length);
            if ((p[0] >> 4) == 4) Write16(y, 2, y.Length); else Write16(y, 4, y.Length - 40);
            return y;
        }
    }
}
