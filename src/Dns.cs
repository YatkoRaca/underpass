// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Underpass
{
    /// <summary>Sahte DNS cevabını tanır ve doğrusunu şifreli DNS ile sorar.</summary>
    static class Dns
    {
        // Türk Telekom hattında 29.12.2026'da ölçülen engel sayfası adresleri. Başka sağlayıcılarınkini EngelAdresleriniOgren bulur.
        static volatile HashSet<IPAddress> engelAdresleri = new HashSet<IPAddress>
        {
            IPAddress.Parse("195.175.254.2"),
            IPAddress.Parse("2a01:358:4014:a00::3"),
        };
        static readonly string[] sunucular = { "https://1.1.1.1/dns-query", "https://8.8.8.8/dns-query", "https://1.0.0.1/dns-query" }; // Windows 7 ve 8.1'in şifreleme listesi 8.8.8.8'e uymuyor

        /// <summary>Sorunun bittiği yer; mesaj tek soruluk düzgün bir cevap değilse -1.</summary>
        static int SoruSonu(byte[] m)
        {
            if (m.Length < 17 || (m[2] & 0x80) == 0 || Paket.Oku16(m, 4) != 1) return -1;
            int o = 12;
            while (o < m.Length && m[o] != 0)
            {
                if (m[o] > 63) return -1;
                o += 1 + m[o];
            }
            return o + 5 <= m.Length ? o + 5 : -1;
        }

        public static bool EngelAdresi(byte[] a) { return engelAdresleri.Contains(new IPAddress(a)); }

        /// <summary>
        /// Her sağlayıcının engel sayfası başka adrestedir. Birbiriyle ilgisi olmayan iki engelli site aynı adresi veriyorsa o, engel sayfasıdır.
        /// Yeni bir adres öğrenildiyse true, internet yoksa null. Ağ sorusu sorar, arka planda çağrılır.
        /// </summary>
        public static bool? EngelAdresleriniOgren(Func<string, IPAddress[]> sor)
        {
            var engelsiz = sor("example.com");
            if (engelsiz.Length == 0) return null;
            var ortak = OrtakAdresler(sor("discord.com"), sor("www.roblox.com"), engelsiz);
            var yeni = new HashSet<IPAddress>(engelAdresleri);
            yeni.UnionWith(ortak);
            if (yeni.Count == engelAdresleri.Count) return false;
            engelAdresleri = yeni;
            return true;
        }

        /// <summary>Engelsiz site de aynı adresi veriyorsa bu bir otel ya da kafe ağının giriş sayfasıdır; ona dokunulmaz. Ev içi adresler de sayılmaz.</summary>
        internal static List<IPAddress> OrtakAdresler(IPAddress[] engelli1, IPAddress[] engelli2, IPAddress[] engelsiz)
        {
            var l = new List<IPAddress>();
            foreach (var a in engelli1)
                if (Array.IndexOf(engelli2, a) >= 0 && Array.IndexOf(engelsiz, a) < 0 && GenelAdres(a) && !l.Contains(a)) l.Add(a);
            return l;
        }

        static bool GenelAdres(IPAddress a)
        {
            byte[] b = a.GetAddressBytes();
            if (b.Length == 16) return (b[0] & 0xE0) == 0x20; // 2000::/3
            return b[0] != 0 && b[0] != 10 && b[0] != 127 && b[0] < 224 && !(b[0] == 192 && b[1] == 168) && !(b[0] == 172 && (b[1] & 0xF0) == 16)
                && !(b[0] == 169 && b[1] == 254) && !(b[0] == 100 && (b[1] & 0xC0) == 64);
        }

        public static IPAddress[] WindowsaSor(string ad)
        {
            try { return System.Net.Dns.GetHostAddresses(ad); }
            catch (System.Net.Sockets.SocketException) { return new IPAddress[0]; }
        }

        public static bool SahteMi(byte[] m)
        {
            foreach (byte[] a in Adresler(m)) if (EngelAdresi(a)) return true;
            return false;
        }

        /// <summary>Cevaptaki IPv4 ve IPv6 adresleri.</summary>
        public static IEnumerable<byte[]> Adresler(byte[] m)
        {
            int o = SoruSonu(m);
            if (o < 0) yield break;
            for (int i = Paket.Oku16(m, 6); i > 0; i--)
            {
                while (o < m.Length && m[o] != 0 && m[o] < 192) o += 1 + m[o];
                if (o >= m.Length) yield break;
                o += m[o] == 0 ? 1 : 2;
                if (o + 10 > m.Length) yield break;
                int tur = Paket.Oku16(m, o), n = Paket.Oku16(m, o + 8);
                o += 10;
                if (o + n > m.Length) yield break;
                if ((tur == 1 && n == 4) || (tur == 28 && n == 16))
                {
                    var a = new byte[n];
                    Buffer.BlockCopy(m, o, a, 0, n);
                    yield return a;
                }
                o += n;
            }
        }

        /// <summary>Sorulan ad, küçük harfle; mesaj bozuksa null.</summary>
        public static string SoruAdi(byte[] m)
        {
            int son = SoruSonu(m);
            if (son < 0) return null;
            var ad = new System.Text.StringBuilder();
            for (int o = 12; m[o] != 0; o += 1 + m[o])
            {
                if (ad.Length > 0) ad.Append('.');
                ad.Append(System.Text.Encoding.ASCII.GetString(m, o + 1, m[o]));
            }
            return ad.ToString().ToLowerInvariant();
        }

        /// <summary>Aynı sorunun gerçek cevabı; alınamazsa null.</summary>
        public static byte[] DogrusunuSor(byte[] sahte)
        {
            int son = SoruSonu(sahte);
            if (son < 0) return null;
            var soru = new byte[son];
            Buffer.BlockCopy(sahte, 0, soru, 0, son);
            soru[0] = soru[1] = 0; soru[2] = 1; soru[3] = 0; // kimlik 0, özyineleme istenir
            for (int i = 6; i < 12; i++) soru[i] = 0;
            if (Paket.Oku16(sahte, son - 4) == 28)
            {
                // IPv6 sorusuna "adres yok" denir: engelli siteler tek yoldan, IPv4'ten gider ve tik kapanınca kesilebilir.
                soru[0] = sahte[0]; soru[1] = sahte[1]; soru[2] = 0x81; soru[3] = 0x80;
                return soru;
            }
            var sure = System.Diagnostics.Stopwatch.StartNew();
            foreach (string s in sunucular)
            {
                int kalan = 3000 - (int)sure.ElapsedMilliseconds;
                if (kalan < 100) break;
                try
                {
                    byte[] c = Gonder(s, soru, Math.Min(1500, kalan));
                    if (SoruSonu(c) != son || c.Length > 1232 || SahteMi(c) || !AyniSoru(c, soru, son)) continue;
                    c[0] = sahte[0]; c[1] = sahte[1];
                    return c;
                }
                catch (WebException e) { Gunluk.Hata("encrypted DNS " + s, e); }
                catch (IOException e) { Gunluk.Hata("encrypted DNS " + s, e); }
            }
            return null;
        }

        static bool AyniSoru(byte[] a, byte[] b, int son)
        {
            for (int i = 12; i < son; i++) if (a[i] != b[i]) return false;
            return true;
        }

        /// <summary>
        /// Sunucuya adıyla değil adresiyle bağlanılır (ad açıkta gitse o da engellenebilirdi). Windows 8.1 ve öncesi sertifikadaki adresleri
        /// tanımayıp "ad uymuyor" diyebilir; o zaman adresin sertifikada yazılı olduğuna burada bakılır. Başka hiçbir hata bağışlanmaz.
        /// </summary>
        internal static bool SertifikaUygun(X509Certificate sertifika, SslPolicyErrors hata, string adres)
        {
            if (hata == SslPolicyErrors.None) return true;
            if (hata != SslPolicyErrors.RemoteCertificateNameMismatch || sertifika == null) return false;
            foreach (X509Extension u in new X509Certificate2(sertifika).Extensions)
                if (u.Oid.Value == "2.5.29.17") return AdresYazili(u.RawData, IPAddress.Parse(adres).GetAddressBytes());
            return false;
        }

        /// <summary>Sertifikanın "diğer adlar" bölümünde bu IP adresi var mı?</summary>
        internal static bool AdresYazili(byte[] b, byte[] ip)
        {
            int o = 1;
            if (b.Length < 2 || b[0] != 0x30 || DerBoyu(b, ref o) != b.Length - o) return false;
            while (o < b.Length)
            {
                int tur = b[o++], n = DerBoyu(b, ref o);
                if (n < 0 || n > b.Length - o) return false;
                if (tur == 0x87 && n == ip.Length)
                {
                    int i = 0;
                    while (i < n && b[o + i] == ip[i]) i++;
                    if (i == n) return true;
                }
                o += n;
            }
            return false;
        }

        static int DerBoyu(byte[] b, ref int o)
        {
            if (o >= b.Length) return -1;
            int n = b[o++], k = n & 0x7F;
            if (n < 0x80) return n;
            if (k < 1 || k > 2 || o + k > b.Length) return -1;
            for (n = 0; k > 0; k--) n = n << 8 | b[o++];
            return n;
        }

        static byte[] Gonder(string adres, byte[] soru, int sinir)
        {
            var r = (HttpWebRequest)WebRequest.Create(adres);
            r.Method = "POST"; r.Proxy = null; r.AllowAutoRedirect = false;
            r.ContentType = r.Accept = "application/dns-message";
            r.Timeout = r.ReadWriteTimeout = sinir;
            r.ServerCertificateValidationCallback = (g, s, z, h) => SertifikaUygun(s, h, r.RequestUri.Host);
            using (var g = r.GetRequestStream()) g.Write(soru, 0, soru.Length);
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
