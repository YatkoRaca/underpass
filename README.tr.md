<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass">

# Underpass

<a href="README.md"><img src="docs/lang-en.svg" height="32" alt="English"></a>
<img src="docs/lang-tr-on.svg" height="32" alt="Türkçe">
<a href="README.ru.md"><img src="docs/lang-ru.svg" height="32" alt="Русский"></a>
<a href="README.ar.md"><img src="docs/lang-ar.svg" height="32" alt="العربية"></a>
<a href="README.fa.md"><img src="docs/lang-fa.svg" height="32" alt="فارسی"></a>
<a href="README.zh.md"><img src="docs/lang-zh.svg" height="32" alt="中文"></a>
<a href="README.vi.md"><img src="docs/lang-vi.svg" height="32" alt="Tiếng Việt"></a>
<a href="README.es.md"><img src="docs/lang-es.svg" height="32" alt="Español"></a>

### Sadece seçtiğin uygulamalara özel VPN gibi, ama VPN değil.

<a href="../../releases/latest"><img src="docs/button-download-tr.svg" height="48" alt="Windows için indir"></a>
<a href="https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f"><img src="docs/button-virustotal-tr.svg" height="48" alt="VirusTotal raporu"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-tr.svg" height="48" alt="Kreosus'ta destek ol"></a>

Tamamen ücretsiz. Kurulum yok, hesap yok, reklam yok. Şimdilik sadece Windows için.

</div>

> [!WARNING]
> **Antivirüsün indirmeyi engelleyebilir.** Bunun yanlış alarm olduğunu düşünüyoruz ve sorun sadece zip'i indirirken çıktı. Kendi bilgisayarımızda Windows Güvenliği'nden **İzin ver** deyip yeniden indirdik, program normal açıldı ve çalıştı. Microsoft Defender, içindeki dosyaları tek tek tarattığımızda hiçbir şey bulmadı. **Antivirüsü kapatmana gerek yok.**
>
> Engellendiyse **Windows Güvenliği > Virüs ve tehdit koruması > Koruma geçmişi** bölümünü aç, Underpass kaydını seç, **İzin ver** de ve yeniden indir. Karantinadaysa önce **Geri yükle**, sonra **Cihazda izin ver** de. Bunu sadece bu sayfadan indirdiğin dosya için yap; emin değilsen engelli bırak. **İzin ver**, aynı alarm adını alan bütün dosyaları kapsar; zip'i çıkardıktan sonra **İzin verilen tehditler** bölümünden izni geri al.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark-tr.svg">
  <img src="docs/compare-light-tr.svg" width="640" alt="VPN ile Discord, tarayıcı ve oyun hep birlikte VPN sunucusundan geçer. Underpass ile sadece Discord kapıdan geçer; tarayıcı ve oyun doğrudan internete gider.">
</picture>

</div>

**Discord ya da Roblox engelli** diye açılmıyor mu? Underpass engeli sadece seçtiğin uygulamalar için aşar. Discord'u açarsan sadece Discord değişir. Oyunların, tarayıcın ve indirmelerin eskisi gibi, aynı ping'le bağlanmaya devam eder.

<div align="center">
<img src="docs/underpass-tr.gif" width="540" alt="Underpass çalışırken: uygulamalar kapıdan geçip korunan tarafa yürüyor">
</div>

| 🎯 Sadece seçtiğin | ⚡ Aynı ping | 🪶 Hafif |
|:--|:--|:--|
| Her uygulamanın kendi düğmesi var. Discord ve Roblox hazır gelir, diğer uygulama ve oyunların kendiliğinden bulunur. | Arada sunucu yok. [Denememizde](docs/DETAILS.md#how-it-works) ping Underpass kapalıyken de açıkken de 68 ms çıktı. | Arka planda 50 MB'ın altında bellek kullanır. Tek klasör, kurulum yok. |
| 🔒 **Gizli** | 🌍 **On iki dil** | 💚 **Ücretsiz** |
| Girdiğin siteler kaydedilmez, hiçbir yere gönderilmez. | Windows'unun dilinde açılır, aydınlık ve karanlık görünümü var. | Reklam yok, hesap yok, süre ya da hız sınırı yok. |

## VPN mi, Underpass mi?

| | Underpass | GoodbyeDPI | Sıradan bir VPN |
|---|---|---|---|
| Neyi kapsar | **Sadece açtığın uygulamaları** | Bütün bilgisayarı ya da bir site listesini | Ayrıca uygulama seçmezsen bütün bilgisayarı |
| Nasıl kullanılır | Düğmeli bir pencere | Komut satırı | Uygulama, çoğunda hesap gerekir |
| Arada sunucu | Yok | Yok | Var |
| Oyunlarda ping | Eskisiyle aynı | Sunucu yok ama oyunları da kapsar | Genelde yükselir |
| Tek uygulama için kapatmak | Bir tık | Olmaz | Sadece uygulama seçme özelliği varsa |
| IP adresini gizler mi | **Hayır** | Hayır | Evet |
| Ücret | Ücretsiz | Ücretsiz, açık kaynak | Çoğunda abonelik ya da kota var |

- **Underpass'i seç:** engelli uygulama açılsın, oyunların, tarayıcın ve indirmelerin hızlı kalsın istiyorsan.
- **VPN'i seç:** IP adresini gizlemek ya da ortak bir Wi-Fi'da gizlilik istiyorsan.

[Ayrıntılı karşılaştırma (İngilizce)](docs/DETAILS.md#vpn-or-underpass)

## Nerelerde engelli?

| Uygulama | Engellediği bildirilen ülkeler |
|---|---|
| **Discord** | Türkiye, Rusya, İran, Çin, Kamboçya, Tanzanya |
| **Roblox** | Türkiye, Mısır, Irak, Umman, Katar, Filistin |

Türkiye'de Roblox Ağustos 2024'ten, Discord Ekim 2024'ten beri kapalı. Liste 1 Ocak 2027'de [OONI](https://explorer.ooni.org/) ölçümlerine ve haberlere bakılarak hazırlandı, her an değişebilir. Underpass'i şimdiye kadar sadece Türkiye'de, tek bir ev internetinde denedik. Başka bir sağlayıcıda ya da ülkede çalışmayabilir; İran ve Çin'deki engeli aşmak daha zor. [Sende nasıl çalıştığını yaz](../../issues/new/choose), listeyi ve programı ona göre geliştirelim.

## Nasıl kullanılır?

1. [Zip dosyasını indir](../../releases/latest), sağ tıkla ve **Tümünü ayıkla**'yı seç.
2. `Underpass.exe`'yi aç, yönetici iznine **Evet** de; ağ sürücüsü bu izin olmadan çalışmaz.
3. İstediğin uygulamaları, sonra en üstteki büyük düğmeyi aç. Bu kadar.

> [!TIP]
> Uygulama zaten açık mıydı? Kapatıp yeniden aç. Açık bir VPN varsa önce onu kapat. Uygulaman listede yoksa alttaki **Uygulama seç** düğmesini kullan.

| Uygulamada yazan | Anlamı |
|---|---|
| **hazır** | Uygulamayı açmanı bekliyor |
| **devrede** | Uygulama bağlandı, engele rastlamadı |
| **bağlandı** | Bir engeli aştı |
| **tespit edilemedi** | Uygulama bu bilgisayarda yok |

64 bit Windows 10 ve 11 için yapıldı. Windows 7 ve 8.1'de çalışabilir ama garantisi yok; çalışmazsa [günlük dosyanı gönder](#bir-sorun-mu-var), çözüm arayalım.

## Ayarlar

- **Windows açılınca başlat:** pencere açılmaz, program saatin yanında hazır bekler.
- **Yönetici iznini bir kez iste:** sonraki açılışlarda izin penceresi çıkmaz.
- **Yeni sürümü haber ver:** günde bir kez GitHub'a bakar, kendiliğinden bir şey indirmez.
- **Görünüm:** Windows gibi, aydınlık ya da karanlık.
- **Günlük tut:** sorun çıkınca nedenini bulmaya yarar. Sen açmadıkça kapalıdır.

## Nasıl çalışıyor?

İnternet sağlayıcın, bağlantının ilk paketindeki site adını okuyup bağlantıyı kesiyor. Buna DPI engeli deniyor. Underpass, açtığın uygulamalarda sadece bu ilk paketi ikiye böler, böylece ad okunamaz; sahte DNS cevaplarını da şifreli DNS ile düzeltir. Oyun ve ses trafiği dahil bağlantının geri kalanı programdan hiç geçmez.

Engel sağlayıcıya göre değişir. Sende çalışmazsa hangi interneti kullandığını yaz.

## Güvenli mi?

- **Kodları burada.** İsteyen açıp okuyabilir, kontrol edebilir.
- **VirusTotal, 1.0 sürümü:** zip dosyasında 67 tarayıcının [64'ü](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f), exe dosyasında 69 tarayıcının [67'si](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea) hiçbir şey bulmadı; Microsoft ikisinde de bir şey bulmadı. Zip'teki üç uyarının ikisi (Kaspersky, Elastic) WinDivert ağ sürücüsünü gösteriyor; GoodbyeDPI da aynı sürücüyü kullanır. Kaspersky'nin kendi etiketi bile "not-a-virus" (virüs değil) diyor. [Exe'yi kim, neden işaretledi (İngilizce)](docs/DETAILS.md#is-it-safe)
- **Windows "bilinmeyen yayımcı" uyarısı verebilir,** çünkü programın ücretli imza sertifikası yok. Sadece bu sayfadan indir.

> [!WARNING]
> Hile korumalı bazı oyunlar ağ sürücüsünden hoşlanmayabilir. Böyle bir oyunu açmadan önce saatin yanındaki simgeye sağ tıklayıp **Çıkış** de. Ban yemeyeceğine kimse söz veremez.

Bulunduğun yerin kurallarına uymak senin sorumluluğunda.

## Sık sorulanlar

<details>
<summary><b>Oyunlarım kasar mı?</b></summary>

Hayır. Açmadığın oyunlara hiç dokunmaz. Açtığın uygulamalarda da sadece yeni bağlantının ilk paketiyle ilgilenir.

</details>
<details>
<summary><b>Engelli başka uygulamalarda ya da tarayıcıda olur mu?</b></summary>

Olur. Listeden istediğin uygulamayı aç. Engel site adına bakıyorsa ya da sahte DNS cevabı veriyorsa çalışır. IP adresinden engellenen ya da ülkene kapalı olan hizmetleri açamaz.

</details>
<details>
<summary><b>VPN ile birlikte kullanabilir miyim?</b></summary>

Gerek yok. Önce VPN'i kapat; bazı tarayıcıların içindeki VPN de buna dahil.

</details>
<details>
<summary><b>Güncellemeler nasıl geliyor?</b></summary>

Yeni sürüm çıkınca Underpass haber verir. İndirip indirmemek sana kalmış, kendi kendine bir şey kurulmaz.

</details>
<details>
<summary><b>Nasıl kaldırırım?</b></summary>

Ayarlar'dan **Windows açılınca başlat** ve **Yönetici iznini bir kez iste** seçeneklerini kapat, saatin yanındaki simgeden **Çıkış** de ve klasörü sil.

</details>
<details>
<summary><b>Pencereyi kapatabilir miyim?</b></summary>

Evet. Underpass saatin yanında çalışmaya devam eder. Tamamen kapatmak için simgeye sağ tıklayıp **Çıkış** de; internetin eskisi gibi çalışır.

</details>
<details>
<summary><b>GoodbyeDPI ya da zapret aynı anda açık kalabilir mi?</b></summary>

Önce onları kapat. Aynı işi yaptıkları için birbirlerini bozabilirler.

</details>
<details>
<summary><b>Discord "hazır" yazısında kaldı, ne yapayım?</b></summary>

Discord büyük ihtimalle Underpass'ten önce açılmıştır. Discord'u saatin yanındaki simgesinden de tamamen kapat ve yeniden aç. Düzelmezse bilgisayarı yeniden başlatıp önce Underpass'i aç.

</details>
<details>
<summary><b>Arkadaşıma nasıl göndereyim?</b></summary>

Bu sayfanın bağlantısını at. Böylece hep son sürümü indirir ve dosyanın değiştirilmediğinden emin olur.

</details>

## Bir sorun mu var?

**Ayarlar**'dan **Günlük tut**'u aç, sorunu tekrar yaşat ve **Dosyayı göster**'e bas. Sonra o dosya ve bir ekran görüntüsüyle [bize bildir](../../issues/new/choose). Form İngilizce ama Türkçe yazabilirsin. Günlükte girdiğin siteler yazmaz.

Bir fikrin ya da başka bir iş için küçük bir ücretsiz uygulamaya ihtiyacın mı var? [Onu da yaz](../../issues/new/choose).

## Destek ol

Underpass'i tek kişi yapıyor ve hep ücretsiz kalacak. İşine yaradıysa bir sonraki hata düzeltmesine kahve ısmarlayabilirsin. Bu sayfaya yıldız vermen ya da bir arkadaşınla paylaşman da en az o kadar işe yarar.

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-tr.svg" height="48" alt="Kreosus'ta destek ol"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Sponsor olmak ister misin?** [Kreosus](https://kreosus.com/yatkoraca)'tan özel mesaj at ya da herkese açık bir [sponsorluk isteği](../../issues/new?template=sponsor.yml) aç.

## Lisans

Telif hakkı © 2026 [YatkoRaca](https://github.com/YatkoRaca). Ücretsiz kullanabilir, değiştirmeden paylaşabilirsin. Satmak, değiştirilmiş halini yayınlamak ya da kendin yapmış gibi göstermek yasak; geçerli metin [LICENSE](LICENSE) dosyasıdır. Discord, Roblox ve Microsoft ile bağlantısı yoktur.

[Bütün ayrıntılar: denemeler, ayarlar, kaldırma, diğer sorular (İngilizce)](docs/DETAILS.md)
