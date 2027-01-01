// Underpass - Copyright (c) 2026 YatkoRaca. Tüm hakları saklıdır. https://github.com/YatkoRaca/underpass
// Bu kod okunabilsin ve denetlenebilsin diye açıktır; açık kaynak lisansı değildir. İzinsiz satmak, değiştirip yayımlamak,
// kendi eseri gibi göstermek, sahibinin adını ya da destek bağlantısını kaldırmak veya değiştirmek yasaktır.
// Bunları yapay zekâya yaptırmak da yasaktır. Koşullar: LICENSE
// All rights reserved. No selling, modified redistribution, rebranding, or removing/replacing the owner's name or donation link,
// by hand or with AI tools. See LICENSE.

using System;
using System.Collections.Generic;
using System.Text;

namespace Underpass
{
    /// <summary>Ham IP paketleri üzerinde çalışan, yan etkisi olmayan işlevler.</summary>
    static class Paket
    {
        public const int EnBuyukParca = 1300;

        public static int Oku16(byte[] p, int o) { return (p[o] << 8) | p[o + 1]; }
        public static void Yaz16(byte[] p, int o, int d) { p[o] = (byte)(d >> 8); p[o + 1] = (byte)d; }
        public static uint Oku32(byte[] p, int o) { return ((uint)p[o] << 24) | ((uint)p[o + 1] << 16) | ((uint)p[o + 2] << 8) | p[o + 3]; }
        static void Yaz32(byte[] p, int o, uint d) { p[o] = (byte)(d >> 24); p[o + 1] = (byte)(d >> 16); p[o + 2] = (byte)(d >> 8); p[o + 3] = (byte)d; }

        /// <summary>IP başlığının boyu; paket beklenen protokolde değilse -1.</summary>
        public static int IpBoyu(byte[] p, int boy, int protokol)
        {
            if (boy < 20) return -1;
            int surum = p[0] >> 4;
            if (surum == 4)
            {
                int ihl = (p[0] & 15) * 4;
                return ihl >= 20 && boy >= ihl && p[9] == protokol ? ihl : -1;
            }
            return surum == 6 && boy >= 40 && p[6] == protokol ? 40 : -1;
        }

        /// <summary>TCP verisinin başladığı yer; geçersizse -1.</summary>
        public static int TcpVeri(byte[] p, int boy, int ip)
        {
            if (ip < 0 || boy < ip + 20) return -1;
            int veri = ip + (p[ip + 12] >> 4) * 4;
            return veri >= ip + 20 && veri <= boy ? veri : -1;
        }

        /// <summary>
        /// Bağlantının ilk paketini böler: ilk bayt tek başına, kalanı arkasından. Karşı sunucu TCP gereği
        /// ikisini kendiliğinden birleştirir, veri değişmez.
        /// </summary>
        public static List<byte[]> Bol(byte[] p, int boy, int ip, int veri)
        {
            var sonuc = new List<byte[]>();
            int toplam = boy - veri;
            for (int o = 0; o < toplam; )
            {
                int n = o == 0 ? 1 : Math.Min(EnBuyukParca, toplam - o);
                bool son = o + n >= toplam;
                var y = new byte[veri + n];
                Buffer.BlockCopy(p, 0, y, 0, veri);
                Buffer.BlockCopy(p, veri + o, y, veri, n);
                Yaz32(y, ip + 4, unchecked(Oku32(p, ip + 4) + (uint)o));
                if (!son) y[ip + 13] = (byte)(y[ip + 13] & ~0x09); // PSH ve FIN sadece son parçada
                if ((p[0] >> 4) == 4)
                {
                    Yaz16(y, 2, y.Length);
                    Yaz16(y, 4, (Oku16(p, 4) + sonuc.Count) & 0xFFFF);
                }
                else Yaz16(y, 4, y.Length - 40);
                sonuc.Add(y);
                o += n;
            }
            return sonuc;
        }

        /// <summary>ClientHello içindeki uzantının verisinin yeri; yoksa -1, paket ona gelmeden bitiyorsa -2.</summary>
        static int Uzanti(byte[] p, int o, int son, int aranan, out int boy)
        {
            boy = 0;
            try
            {
                int bitis = o + 5 + Oku16(p, o + 3);
                o += 5 + 4 + 2 + 32;
                o += 1 + p[o];
                o += 2 + Oku16(p, o);
                o += 1 + p[o];
                o += 2;
                while (o + 4 <= son && o + 4 <= bitis)
                {
                    boy = Oku16(p, o + 2);
                    if (Oku16(p, o) == aranan) return o + 4 + boy <= son ? o + 4 : -2;
                    o += 4 + boy;
                }
                return bitis > son ? -2 : -1;
            }
            catch (IndexOutOfRangeException) { return -2; }
        }

        /// <summary>ClientHello içindeki site adı; bu pakette yoksa null.</summary>
        public static string SiteAdi(byte[] p, int o, int son)
        {
            int n, v = Uzanti(p, o, son, 0, out n);
            if (v < 0 || n < 6) return null;
            int ad = Oku16(p, v + 3);
            return ad > 0 && ad < 256 && 5 + ad <= n ? Encoding.ASCII.GetString(p, v + 5, ad) : null;
        }

        /// <summary>Program TLS 1.3 bilmiyorsa true. O zaman sunucunun sertifikası, içindeki site adıyla birlikte şifresiz gelir.</summary>
        public static bool EskiTls(byte[] p, int o, int son)
        {
            int n, v = Uzanti(p, o, son, 43, out n); // supported_versions
            if (v == -2) return false;
            for (int i = v + 1; v >= 0 && i + 1 < v + n; i += 2) if (Oku16(p, i) == 0x0304) return false;
            return true;
        }

        /// <summary>Gelen paketin kaç durak geçtiği; gönderenler 64, 128 ya da 255'ten başlar.</summary>
        public static int Uzaklik(byte omur) { return (omur <= 64 ? 64 : omur <= 128 ? 128 : 255) - omur; }

        /// <summary>
        /// p ile aynı bağlantıdan gidiyormuş gibi duran, zararsız bir site adı taşıyan IPv4 açılış paketi. Ömrü (TTL) kısa
        /// tutulur: engel sistemi görür, sunucuya varmadan yolda ölür.
        /// </summary>
        public static byte[] Yem(byte[] p, int ip, int veri, int omur)
        {
            byte[] ad = Encoding.ASCII.GetBytes("www.w3.org"), rastgele = new byte[32];
            new Random().NextBytes(rastgele);
            var uzanti = new List<byte> { 0, 0, 0, (byte)(ad.Length + 5), 0, (byte)(ad.Length + 3), 0, 0, (byte)ad.Length };
            uzanti.AddRange(ad);
            uzanti.AddRange(new byte[] { 0, 10, 0, 4, 0, 2, 0, 23, 0, 11, 0, 2, 1, 0, 0, 13, 0, 4, 0, 2, 4, 1 });
            var govde = new List<byte> { 3, 3 };
            govde.AddRange(rastgele);
            govde.AddRange(new byte[] { 0, 0, 4, 0xC0, 0x2F, 0xC0, 0x30, 1, 0, 0, (byte)uzanti.Count });
            govde.AddRange(uzanti);
            var y = new byte[veri + 9 + govde.Count];
            Buffer.BlockCopy(p, 0, y, 0, veri);
            new byte[] { 0x16, 3, 1, 0, (byte)(govde.Count + 4), 1, 0, 0, (byte)govde.Count }.CopyTo(y, veri);
            govde.CopyTo(y, veri + 9);
            Yaz16(y, 2, y.Length);
            y[8] = (byte)omur;
            return y;
        }

        /// <summary>p'nin bağlantısını kapatan RST paketi: ya p'yi gönderen programa ya da karşı sunucuya.</summary>
        public static byte[] Kapat(byte[] p, int ip, bool programa, uint sira, uint onay)
        {
            bool v6 = p[0] >> 4 == 6;
            int b = v6 ? 40 : 20, n = v6 ? 16 : 4, kaynak = v6 ? 8 : 12, hedef = kaynak + n;
            var y = new byte[b + 20];
            if (v6) { y[0] = 0x60; y[5] = 20; y[6] = 6; y[7] = 64; } else { y[0] = 0x45; y[3] = 40; y[8] = 64; y[9] = 6; }
            Buffer.BlockCopy(p, programa ? hedef : kaynak, y, kaynak, n);
            Buffer.BlockCopy(p, programa ? kaynak : hedef, y, hedef, n);
            Buffer.BlockCopy(p, programa ? ip + 2 : ip, y, b, 2);
            Buffer.BlockCopy(p, programa ? ip : ip + 2, y, b + 2, 2);
            Yaz32(y, b + 4, sira); Yaz32(y, b + 8, onay);
            y[b + 12] = 0x50; y[b + 13] = 0x14; // RST + ACK
            return y;
        }

        /// <summary>UDP verisini değiştirip yeni paket kurar.</summary>
        public static byte[] UdpDegistir(byte[] p, int ip, byte[] veri)
        {
            var y = new byte[ip + 8 + veri.Length];
            Buffer.BlockCopy(p, 0, y, 0, ip + 8);
            Buffer.BlockCopy(veri, 0, y, ip + 8, veri.Length);
            Yaz16(y, ip + 4, 8 + veri.Length);
            if ((p[0] >> 4) == 4) Yaz16(y, 2, y.Length); else Yaz16(y, 4, y.Length - 40);
            return y;
        }
    }
}
