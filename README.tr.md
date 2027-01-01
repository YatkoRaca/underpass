<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass simgesi">

# Underpass

<a href="README.md"><img src="docs/lang-en.svg" height="36" alt="English"></a> <img src="docs/lang-tr-on.svg" height="36" alt="Türkçe (bu sayfa)">

**Sadece seçtiğin uygulamalara özel VPN gibi, ama VPN değil.**

<a href="../../releases/latest"><img src="docs/button-download-tr.svg" height="48" alt="Windows için indir"></a>
<a href="https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b"><img src="docs/button-virustotal-tr.svg" height="48" alt="VirusTotal raporu"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-tr.svg" height="48" alt="Kreosus'ta destek ol"></a>

Tamamen ücretsiz. Kurulum yok, hesap yok, reklam yok. Şimdilik sadece Windows için.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark-tr.svg">
  <img src="docs/compare-light-tr.svg" width="640" alt="VPN ile Discord, tarayıcı ve oyun hep birlikte VPN sunucusundan geçer. Underpass ile sadece Discord kapıdan geçer; tarayıcı ve oyun doğrudan internete gider.">
</picture>

</div>

Discord ya da Roblox engelli diye açılmıyor mu? Underpass'te tikini aç, çalışsın. Oyunların, tarayıcın ve seçmediğin her şey eskisi gibi, aynı ping'le bağlanmaya devam eder.

<div align="center">
<img src="docs/underpass-tr.gif" width="540" alt="Underpass çalışırken: uygulamalar kapıdan geçip korunan tarafa yürüyor">
</div>

- **Uygulama uygulama.** Her uygulamanın kendi düğmesi var. Diğer uygulamaların ve oyunların kendiliğinden bulunur.
- **Ping eklemez.** Arada sunucu yok: [denememizde](docs/DETAILS.md#how-it-works) Underpass açıkken de kapalıyken de 68 ms.
- **Hafif.** Arka planda 50 MB'ın altında bellek kullanır.
- **Gizli.** Girdiğin siteler kaydedilmez, hiçbir yere gönderilmez.

## VPN mi, Underpass mi?

| | Underpass | Sıradan bir VPN |
|---|---|---|
| Neyi kapsar | Sadece açtığın uygulamaları | Bütün bilgisayarı |
| Arada sunucu | Yok | Var |
| Oyunlarda ping | Eskisiyle aynı | Genelde yükselir |
| IP adresini gizler mi | **Hayır** | Evet |
| Ücret | Ücretsiz, hesap istemez | Çoğunda abonelik ya da kota var |

Engelli uygulama açılsın, gerisi hızlı kalsın istiyorsan Underpass. IP adresini gizlemek istiyorsan VPN kullan.

**GoodbyeDPI'dan farkı ne?** O da aynı engeli aşar, ama bütün bilgisayarı etkiler ve komut satırıyla çalışır. Underpass'te bir pencere ve her uygulama için ayrı düğme var. [Ayrıntılı karşılaştırma (İngilizce)](docs/DETAILS.md#how-it-compares-to-goodbyedpi)

## Nasıl kullanılır?

1. [Zip dosyasını indir](../../releases/latest), sağ tıkla ve **Tümünü ayıkla**'yı seç.
2. `Underpass.exe`'yi aç, yönetici iznine **Evet** de; ağ sürücüsü bu izin olmadan çalışmaz.
3. İstediğin uygulamaları, sonra en üstteki büyük düğmeyi aç. Bu kadar.

Uygulama zaten açıksa kapatıp yeniden aç. Açık bir VPN varsa önce onu kapat. Uygulaman listede yoksa alttaki **Uygulama seç** düğmesini kullan.

64 bit Windows 10 ve 11 için yapıldı. Windows 7 ve 8.1'de çalışabilir ama garantisi yok; çalışmazsa [günlük dosyanı gönder](#bir-sorun-mu-var), çözmeye çalışalım. Engel internet sağlayıcısına göre de değişir; sende çalışmazsa hangisini kullandığını yaz.

## Güvenli mi?

- **Kodları burada.** İsteyen açıp okuyabilir, kontrol edebilir.
- **VirusTotal, 1.0 sürümü:** zip dosyasında 67 tarayıcının [65'i](https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b), exe dosyasında 70 tarayıcının [68'i](https://www.virustotal.com/gui/file/d5af92a3b68ffc998ded1e85dadde4d699e332dd8b246e8499c2266538473e21) hiçbir şey bulmadı. Zip'teki iki uyarı (Kaspersky, Elastic) Underpass'in kullandığı WinDivert ağ sürücüsünü gösteriyor; GoodbyeDPI da aynı sürücüyü kullanır. Kaspersky'nin kendi etiketi bile "not-a-virus" (virüs değil) diyor. [Exe'yi kim, neden işaretledi (İngilizce)](docs/DETAILS.md#is-it-safe)
- **Windows "bilinmeyen yayımcı" uyarısı verebilir,** çünkü programın ücretli imza sertifikası yok. Sadece bu sayfadan indir.
- **Hile korumalı oyunlar** ağ sürücüsünden hoşlanmayabilir. Böyle bir oyunu açmadan önce saatin yanındaki simgeye sağ tıklayıp **Çıkış** de. Ban yemeyeceğine kimse söz veremez.

Bulunduğun yerin kurallarına uymak senin sorumluluğunda.

## Bir sorun mu var?

**Ayarlar**'dan **Günlük tut**'u aç, sorunu tekrar yaşat ve **Dosyayı göster**'e bas. Sonra o dosya ve bir ekran görüntüsüyle [bize bildir](../../issues/new/choose). Form İngilizce ama Türkçe yazabilirsin. Günlükte girdiğin siteler yazmaz.

Bir fikrin ya da başka bir iş için küçük bir ücretsiz uygulamaya ihtiyacın mı var? [Onu da yaz](../../issues/new/choose).

## Destek ol

Underpass'i tek kişi yapıyor ve hep ücretsiz kalacak. İşine yaradıysa bir sonraki hata düzeltmesine kahve ısmarlayabilirsin:

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-tr.svg" height="48" alt="Kreosus'ta destek ol"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Sponsor olmak ister misin?** [Kreosus](https://kreosus.com/yatkoraca)'tan özel mesaj at ya da herkese açık bir [sponsorluk isteği](../../issues/new?template=sponsor.yml) aç.

## Lisans

Telif hakkı © 2026 [YatkoRaca](https://github.com/YatkoRaca). Ücretsiz kullanabilir, değiştirmeden paylaşabilirsin. Satmak, değiştirilmiş halini yayınlamak ya da kendin yapmış gibi göstermek yasak; geçerli metin [LICENSE](LICENSE) dosyasıdır. Discord, Roblox ve Microsoft ile bağlantısı yoktur.

[Bütün ayrıntılar: denemeler, ayarlar, kaldırma, sorular (İngilizce)](docs/DETAILS.md)
