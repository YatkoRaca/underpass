// Underpass - Copyright (c) 2026-2027 YatkoRaca - https://github.com/YatkoRaca/UnderPass
// Free to use. You are welcome to share the official package and to read the code.
// Please do not sell it, present it as your own work, or remove or replace the owner's name or donation link. Terms: LICENSE

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Underpass
{
    static class Dns
    {
        static volatile HashSet<IPAddress> blockAddresses = new HashSet<IPAddress>
        {
            IPAddress.Parse("195.175.254.2"),
            IPAddress.Parse("2a01:358:4014:a00::3"),
        };
        static readonly string[] servers = { "https://1.1.1.1/dns-query", "https://8.8.8.8/dns-query", "https://1.0.0.1/dns-query" };

        static int QuestionEnd(byte[] m)
        {
            if (m.Length < 17 || (m[2] & 0x80) == 0 || Packet.Read16(m, 4) != 1) return -1;
            int o = 12;
            while (o < m.Length && m[o] != 0)
            {
                if (m[o] > 63) return -1;
                o += 1 + m[o];
            }
            return o + 5 <= m.Length ? o + 5 : -1;
        }

        public static bool IsBlockAddress(byte[] a) { return blockAddresses.Contains(new IPAddress(a)); }

        public static bool? LearnBlockAddresses(Func<string, IPAddress[]> ask)
        {
            var unblocked = ask("example.com");
            if (unblocked.Length == 0) return null;
            var common = CommonAddresses(ask("discord.com"), ask("www.roblox.com"), unblocked);
            var added = new HashSet<IPAddress>(blockAddresses);
            added.UnionWith(common);
            if (added.Count == blockAddresses.Count) return false;
            blockAddresses = added;
            return true;
        }

        internal static List<IPAddress> CommonAddresses(IPAddress[] blocked1, IPAddress[] blocked2, IPAddress[] unblocked)
        {
            var l = new List<IPAddress>();
            foreach (var a in blocked1)
                if (Array.IndexOf(blocked2, a) >= 0 && Array.IndexOf(unblocked, a) < 0 && IsPublic(a) && !l.Contains(a)) l.Add(a);
            return l;
        }

        static bool IsPublic(IPAddress a)
        {
            byte[] b = a.GetAddressBytes();
            if (b.Length == 16) return (b[0] & 0xE0) == 0x20;
            return b[0] != 0 && b[0] != 10 && b[0] != 127 && b[0] < 224 && !(b[0] == 192 && b[1] == 168) && !(b[0] == 172 && (b[1] & 0xF0) == 16)
                && !(b[0] == 169 && b[1] == 254) && !(b[0] == 100 && (b[1] & 0xC0) == 64);
        }

        public static IPAddress[] AskWindows(string name)
        {
            try { return System.Net.Dns.GetHostAddresses(name); }
            catch (System.Net.Sockets.SocketException) { return new IPAddress[0]; }
        }

        public static bool IsFake(byte[] m)
        {
            foreach (byte[] a in Addresses(m)) if (IsBlockAddress(a)) return true;
            return false;
        }

        public static IEnumerable<byte[]> Addresses(byte[] m)
        {
            int o = QuestionEnd(m);
            if (o < 0) yield break;
            for (int i = Packet.Read16(m, 6); i > 0; i--)
            {
                while (o < m.Length && m[o] != 0 && m[o] < 192) o += 1 + m[o];
                if (o >= m.Length) yield break;
                o += m[o] == 0 ? 1 : 2;
                if (o + 10 > m.Length) yield break;
                int recordType = Packet.Read16(m, o), n = Packet.Read16(m, o + 8);
                o += 10;
                if (o + n > m.Length) yield break;
                if ((recordType == 1 && n == 4) || (recordType == 28 && n == 16))
                {
                    var a = new byte[n];
                    Buffer.BlockCopy(m, o, a, 0, n);
                    yield return a;
                }
                o += n;
            }
        }

        public static string QuestionName(byte[] m)
        {
            int end = QuestionEnd(m);
            if (end < 0) return null;
            var name = new System.Text.StringBuilder();
            for (int o = 12; m[o] != 0; o += 1 + m[o])
            {
                if (name.Length > 0) name.Append('.');
                name.Append(System.Text.Encoding.ASCII.GetString(m, o + 1, m[o]));
            }
            return name.ToString().ToLowerInvariant();
        }

        public static byte[] AskTrusted(byte[] fake)
        {
            int end = QuestionEnd(fake);
            if (end < 0) return null;
            var question = new byte[end];
            Buffer.BlockCopy(fake, 0, question, 0, end);
            question[0] = question[1] = 0; question[2] = 1; question[3] = 0;
            for (int i = 6; i < 12; i++) question[i] = 0;
            if (Packet.Read16(fake, end - 4) == 28)
            {
                question[0] = fake[0]; question[1] = fake[1]; question[2] = 0x81; question[3] = 0x80;
                return question;
            }
            var elapsed = System.Diagnostics.Stopwatch.StartNew();
            foreach (string s in servers)
            {
                int remaining = 3000 - (int)elapsed.ElapsedMilliseconds;
                if (remaining < 100) break;
                try
                {
                    byte[] c = Send(s, question, Math.Min(1500, remaining));
                    if (QuestionEnd(c) != end || c.Length > 1232 || IsFake(c) || !SameQuestion(c, question, end)) continue;
                    c[0] = fake[0]; c[1] = fake[1];
                    return c;
                }
                catch (WebException e) { Log.Error("encrypted DNS " + s, e); }
                catch (IOException e) { Log.Error("encrypted DNS " + s, e); }
            }
            return null;
        }

        static bool SameQuestion(byte[] a, byte[] b, int end)
        {
            for (int i = 12; i < end; i++) if (a[i] != b[i]) return false;
            return true;
        }

        internal static bool IsCertificateValid(X509Certificate certificate, SslPolicyErrors error, string address)
        {
            if (error == SslPolicyErrors.None) return true;
            if (error != SslPolicyErrors.RemoteCertificateNameMismatch || certificate == null) return false;
            foreach (X509Extension u in new X509Certificate2(certificate).Extensions)
                if (u.Oid.Value == "2.5.29.17") return ListsAddress(u.RawData, IPAddress.Parse(address).GetAddressBytes());
            return false;
        }

        internal static bool ListsAddress(byte[] b, byte[] ip)
        {
            int o = 1;
            if (b.Length < 2 || b[0] != 0x30 || DerLength(b, ref o) != b.Length - o) return false;
            while (o < b.Length)
            {
                int recordType = b[o++], n = DerLength(b, ref o);
                if (n < 0 || n > b.Length - o) return false;
                if (recordType == 0x87 && n == ip.Length)
                {
                    int i = 0;
                    while (i < n && b[o + i] == ip[i]) i++;
                    if (i == n) return true;
                }
                o += n;
            }
            return false;
        }

        static int DerLength(byte[] b, ref int o)
        {
            if (o >= b.Length) return -1;
            int n = b[o++], k = n & 0x7F;
            if (n < 0x80) return n;
            if (k < 1 || k > 2 || o + k > b.Length) return -1;
            for (n = 0; k > 0; k--) n = n << 8 | b[o++];
            return n;
        }

        static byte[] Send(string address, byte[] question, int timeout)
        {
            var r = (HttpWebRequest)WebRequest.Create(address);
            r.Method = "POST"; r.Proxy = null; r.AllowAutoRedirect = false;
            r.ContentType = r.Accept = "application/dns-message";
            r.Timeout = r.ReadWriteTimeout = timeout;
            r.ServerCertificateValidationCallback = (g, s, z, h) => IsCertificateValid(s, h, r.RequestUri.Host);
            using (var g = r.GetRequestStream()) g.Write(question, 0, question.Length);
            using (var c = r.GetResponse())
            using (var a = c.GetResponseStream())
            using (var m = new MemoryStream())
            {
                var t = new byte[2048]; int n;
                while ((n = a.Read(t, 0, t.Length)) > 0 && m.Length < 8192) m.Write(t, 0, n);
                return m.ToArray();
            }
        }
    }
}
