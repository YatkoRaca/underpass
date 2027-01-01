<div align="center">

<img src="../logo.png" width="88" alt="Underpass">

# Underpass

<a href="../../README.md"><img src="../lang-en.svg" height="32" alt="English"></a>
<img src="../lang-tr-on.svg" height="32" alt="Türkçe">
<a href="README.ru.md"><img src="../lang-ru.svg" height="32" alt="Русский"></a>
<a href="README.ar.md"><img src="../lang-ar.svg" height="32" alt="العربية"></a>
<a href="README.fa.md"><img src="../lang-fa.svg" height="32" alt="فارسی"></a>
<a href="README.zh.md"><img src="../lang-zh.svg" height="32" alt="中文"></a>
<a href="README.vi.md"><img src="../lang-vi.svg" height="32" alt="Tiếng Việt"></a>
<a href="README.es.md"><img src="../lang-es.svg" height="32" alt="Español"></a>

### Engellenen uygulamalara VPN kullanmadan erişim, yalnızca seçtiğiniz uygulamalar için.

<a href="https://github.com/YatkoRaca/UnderPass/releases/latest"><img src="../button-download-tr.svg" height="48" alt="Windows için indir"></a>
<a href="https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f"><img src="../button-virustotal-tr.svg" height="48" alt="VirusTotal raporu"></a>
<a href="https://kreosus.com/yatkoraca"><img src="../button-support-tr.svg" height="48" alt="Kreosus'ta destek olun"></a>

Tamamen ücretsizdir. Kurulum ve hesap gerektirmez, reklam içermez. Şu anda yalnızca Windows için sunulmaktadır.

</div>

> [!WARNING]
> **Antivirüs yazılımınız indirme işlemini engelleyebilir.** Bu uyarının yanlış alarm olduğu değerlendirilmektedir. Sorun yalnızca zip dosyası indirilirken görülmüş, izin verildikten sonra program normal şekilde çalışmıştır. **Antivirüs yazılımınızı kapatmanız gerekmez.**
>
> **İndirme engellendiyse:**
>
> 1. **Windows Güvenliği > Virüs ve tehdit koruması > Koruma geçmişi** bölümünü açınız.
> 2. Underpass kaydını seçerek **İzin ver** butonuna tıklayınız. Dosya karantinadaysa önce **Geri yükle**, ardından **Cihazda izin ver** butonuna tıklayınız.
> 3. Dosyayı bu sayfadan yeniden indiriniz.
>
> Bu işlemi yalnızca bu sayfadan indirilen dosya için uygulayınız; dosyanın kaynağından emin değilseniz engeli kaldırmayınız. Verilen izin, aynı tehdit adıyla algılanan diğer dosyaları da kapsar. Bu nedenle zip dosyasını çıkardıktan sonra izni **İzin verilen tehditler** bölümünden kaldırmanız önerilir.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="../compare-dark-tr.svg">
  <img src="../compare-light-tr.svg" width="640" alt="VPN kullanıldığında Discord, tarayıcı ve oyun trafiğinin tamamı VPN sunucusundan geçer. Underpass kullanıldığında yalnızca Discord kapıdan geçer; tarayıcı ve oyun doğrudan internete bağlanır.">
</picture>

</div>

Underpass, internet servis sağlayıcısı tarafından engellenen **Discord ve Roblox** gibi uygulamalara erişim sağlar. Engel yalnızca seçtiğiniz uygulamalar için aşılır. Discord etkinleştirildiğinde yalnızca Discord'un bağlantısı değişir. Oyunlar, tarayıcı ve indirmeler önceki gibi, aynı ping değeriyle bağlanmaya devam eder.

<div align="center">
<img src="../underpass-tr.gif" width="540" alt="Underpass çalışırken: uygulamalar kapıdan geçerek korunan tarafa ilerliyor">
</div>

| 🎯 Uygulama bazlı | ⚡ Aynı ping | 🪶 Hafif |
|:--|:--|:--|
| Her uygulamanın ayrı bir anahtarı vardır. Discord ve Roblox hazır olarak sunulur, diğer uygulama ve oyunlar otomatik olarak bulunur. | Arada sunucu bulunmaz. [Yapılan ölçümde](../DETAILS.md#how-it-works) ping değeri Underpass kapalıyken de açıkken de 68 ms olmuştur. | Arka planda 50 MB'ın altında bellek kullanır. Tek klasörden çalışır, kurulum gerektirmez. |
| 🔒 **Gizlilik** | 🌍 **On iki dil** | 💚 **Ücretsiz** |
| Ziyaret edilen siteler kaydedilmez ve hiçbir yere gönderilmez. | Windows'un dilinde açılır; aydınlık ve karanlık görünüm seçenekleri sunar. | Reklam, hesap zorunluluğu, süre veya hız sınırı yoktur. |

## VPN ve Underpass karşılaştırması

| | Underpass | GoodbyeDPI | Standart VPN |
|---|---|---|---|
| Kapsam | **Yalnızca etkinleştirilen uygulamalar** | Bilgisayarın tamamı veya bir site listesi | Uygulama seçimi yapılmadıkça bilgisayarın tamamı |
| Kullanım şekli | Anahtarlı pencere | Komut satırı | Uygulama; çoğunlukla hesap gerektirir |
| Aradaki sunucu | Yok | Yok | Var |
| Oyunlarda ping | Değişmez | Sunucu yoktur, ancak oyunlar da kapsama girer | Genellikle yükselir |
| Tek bir uygulama için kapatma | Tek tıklama | Mümkün değildir | Yalnızca uygulama seçme özelliği varsa |
| IP adresini gizleme | **Hayır** | Hayır | Evet |
| Ücret | Ücretsiz | Ücretsiz, açık kaynak | Çoğunlukla abonelik veya kota |

- **Underpass**, engellenen bir uygulamaya erişirken oyun, tarayıcı ve indirme hızının korunması istenen durumlar için uygundur.
- **VPN**, IP adresinin gizlenmesi veya ortak bir Wi-Fi ağında gizlilik gereken durumlar için uygundur.

[Ayrıntılı karşılaştırma (İngilizce)](../DETAILS.md#vpn-or-underpass)

## Engellemenin bulunduğu ülkeler

| Uygulama | Engelleme bildirilen ülkeler |
|---|---|
| **Discord** | Türkiye, Rusya, İran, Çin, Kamboçya, Tanzanya |
| **Roblox** | Türkiye, Mısır, Irak, Umman, Katar, Filistin |

Türkiye'de Roblox Ağustos 2024'ten, Discord ise Ekim 2024'ten bu yana erişime kapalıdır. Liste, 1 Ocak 2027 tarihinde [OONI](https://explorer.ooni.org/) ölçümleri ve haber kaynakları esas alınarak hazırlanmıştır ve değişebilir. Underpass bugüne kadar yalnızca Türkiye'de, tek bir ev internet bağlantısında test edilmiştir. Farklı bir servis sağlayıcıda veya ülkede çalışmayabilir; İran ve Çin'deki engellemelerin aşılması daha zordur. Kullanım sonuçlarınızı [geri bildirim formu](https://github.com/YatkoRaca/UnderPass/issues/new/choose) üzerinden iletebilirsiniz.

## Kullanım

1. [Zip dosyasını indiriniz](https://github.com/YatkoRaca/UnderPass/releases/latest), dosyaya sağ tıklayarak **Tümünü ayıkla** seçeneğini seçiniz.
2. `Underpass.exe` dosyasını açınız ve yönetici izni penceresinde **Evet** butonuna tıklayınız. Ağ sürücüsünün çalışması için bu izin gereklidir.
3. Kullanmak istediğiniz uygulamaları, ardından pencerenin üst kısmındaki ana anahtarı etkinleştiriniz.

> [!TIP]
> Uygulama önceden açıksa kapatıp yeniden açınız. Etkin bir VPN varsa öncelikle kapatınız. Uygulama listede yer almıyorsa alt kısımdaki **Uygulama seç** butonunu kullanınız.

| Durum | Açıklama |
|---|---|
| **hazır** | Uygulamanın açılması bekleniyor |
| **devrede** | Uygulama bağlandı, engelle karşılaşılmadı |
| **bağlandı** | Bir engel aşıldı |
| **tespit edilemedi** | Uygulama bu bilgisayarda bulunamadı |

Underpass, 64 bit Windows 10 ve 11 için geliştirilmiştir. Windows 7 ve 8.1 üzerinde çalışabilir, ancak bu sürümler için garanti verilmemektedir. Sorun yaşanması durumunda [günlük dosyasını iletebilirsiniz](#sorun-bildirimi).

## Ayarlar

- **Windows açılınca başlat:** Program pencere açmadan başlar ve saatin yanındaki bildirim alanında bekler.
- **Yönetici iznini bir kez iste:** Sonraki açılışlarda yönetici izni penceresi gösterilmez.
- **Yeni sürümü haber ver:** Günde bir kez GitHub üzerinden sürüm denetimi yapılır; otomatik indirme yapılmaz.
- **Görünüm:** Windows ile uyumlu, aydınlık veya karanlık görünüm seçilebilir.
- **Günlük tut:** Sorunların nedeninin belirlenmesine yardımcı olur. Varsayılan olarak kapalıdır.

## Çalışma yöntemi

İnternet servis sağlayıcısı, bağlantının ilk paketindeki site adını okuyarak bağlantıyı keser. Bu yöntem DPI engellemesi olarak adlandırılır. Underpass, etkinleştirilen uygulamalarda yalnızca bu ilk paketi ikiye bölerek site adının okunmasını önler ve sahte DNS yanıtlarını şifreli DNS ile düzeltir. Oyun ve ses trafiği dahil olmak üzere bağlantının geri kalanı programdan geçmez.

Engelleme yöntemi servis sağlayıcıya göre değişebilir. Programın çalışmaması durumunda bildiriminizde servis sağlayıcınızı belirtmeniz rica olunur.

## Güvenlik

- **Kaynak kodu incelemeye açıktır.** Kodlar bu sayfada herkes tarafından okunabilir ve denetlenebilir.
- **VirusTotal, 1.0 sürümü:** Zip dosyasında 67 tarayıcının [64'ü](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f), exe dosyasında 69 tarayıcının [67'si](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea) herhangi bir tehdit bulmamıştır. Microsoft her iki dosyada da tehdit bulmamıştır. Zip dosyasındaki üç uyarının ikisi (Kaspersky, Elastic), GoodbyeDPI tarafından da kullanılan WinDivert ağ sürücüsüne işaret etmektedir. Kaspersky bu sürücüyü "not-a-virus" (virüs değil) olarak etiketlemektedir. [Exe dosyasına ilişkin uyarıların ayrıntıları (İngilizce)](../DETAILS.md#is-it-safe)
- **Windows "bilinmeyen yayımcı" uyarısı gösterebilir.** Bunun nedeni, programın ücretli bir imza sertifikasının bulunmamasıdır. Programı yalnızca bu sayfadan indiriniz.

> [!WARNING]
> Hile koruması kullanan bazı oyunlar ağ sürücüsüyle uyumlu olmayabilir. Bu tür bir oyunu başlatmadan önce saatin yanındaki simgeye sağ tıklayarak **Çıkış** seçeneğini seçiniz. Oyun hesabınıza yaptırım uygulanmayacağına dair garanti verilemez.

Bulunulan yerde geçerli kurallara uyulması kullanıcının sorumluluğundadır.

## Sık sorulan sorular

<details>
<summary><b>Underpass oyun performansını etkiler mi?</b></summary>

Hayır. Etkinleştirilmeyen oyunlara müdahale edilmez. Etkinleştirilen uygulamalarda ise yalnızca yeni bağlantıların ilk paketi işlenir.

</details>
<details>
<summary><b>Engellenen diğer uygulamalarda veya tarayıcıda kullanılabilir mi?</b></summary>

Evet. Listedeki herhangi bir uygulama etkinleştirilebilir. Engelleme site adına veya sahte DNS yanıtlarına dayanıyorsa Underpass etkilidir. IP adresi üzerinden engellenen veya bulunduğunuz ülkeye kapalı olan hizmetlere erişim sağlamaz.

</details>
<details>
<summary><b>VPN ile birlikte kullanılabilir mi?</b></summary>

Birlikte kullanılması gerekmez. Bazı tarayıcılarda yerleşik olarak bulunan VPN dahil olmak üzere, etkin VPN bağlantılarını öncelikle kapatınız.

</details>
<details>
<summary><b>Güncellemeler nasıl sunulur?</b></summary>

Yeni bir sürüm yayımlandığında Underpass bildirim gösterir. İndirme kararı kullanıcıya aittir; otomatik kurulum yapılmaz.

</details>
<details>
<summary><b>Program nasıl kaldırılır?</b></summary>

Ayarlar bölümünden **Windows açılınca başlat** ve **Yönetici iznini bir kez iste** seçeneklerini kapatınız. Ardından saatin yanındaki simgeye sağ tıklayarak **Çıkış** seçeneğini seçiniz ve program klasörünü siliniz.

</details>
<details>
<summary><b>Pencere kapatıldığında program çalışmaya devam eder mi?</b></summary>

Evet. Underpass saatin yanındaki bildirim alanında çalışmayı sürdürür. Tamamen kapatmak için simgeye sağ tıklayarak **Çıkış** seçeneğini seçiniz. İnternet bağlantınız önceki durumuna döner.

</details>
<details>
<summary><b>GoodbyeDPI veya zapret ile aynı anda kullanılabilir mi?</b></summary>

Önerilmez. Aynı işlevi gördükleri için birbirlerinin çalışmasını etkileyebilirler. Underpass'i kullanmadan önce bu programları kapatınız.

</details>
<details>
<summary><b>Discord "hazır" durumunda kalırsa ne yapılmalıdır?</b></summary>

Bu durum çoğunlukla Discord'un Underpass'ten önce açılmış olmasından kaynaklanır. Discord'u saatin yanındaki simgesinden de tamamen kapatıp yeniden açınız. Sorun devam ederse bilgisayarı yeniden başlatınız ve önce Underpass'i açınız.

</details>
<details>
<summary><b>Program başkalarıyla nasıl paylaşılır?</b></summary>

Bu sayfanın bağlantısının paylaşılması önerilir. Böylece her zaman güncel ve değiştirilmemiş sürüm indirilir.

</details>

## Sorun bildirimi

1. **Ayarlar** bölümünden **Günlük tut** seçeneğini etkinleştiriniz.
2. Sorunu yeniden oluşturunuz ve **Dosyayı göster** butonuna tıklayınız.
3. Günlük dosyasını bir ekran görüntüsüyle birlikte [bildirim formu](https://github.com/YatkoRaca/UnderPass/issues/new/choose) üzerinden iletiniz.

Form İngilizcedir, ancak Türkçe doldurulabilir. Günlük dosyası ziyaret edilen siteleri içermez. Öneriler ve yeni ücretsiz uygulama talepleri de aynı [form](https://github.com/YatkoRaca/UnderPass/issues/new/choose) üzerinden iletilebilir.

## Destek

Underpass bağımsız olarak geliştirilmektedir ve ücretsiz kalacaktır. Projenin gelişimine Kreosus üzerinden katkıda bulunabilirsiniz. Bu sayfaya yıldız verilmesi ve sayfanın paylaşılması da projeye destek sağlar.

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="../button-support-tr.svg" height="48" alt="Kreosus'ta destek olun"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Sponsorluk:** [Kreosus](https://kreosus.com/yatkoraca) üzerinden özel mesaj gönderebilir veya herkese açık bir [sponsorluk talebi](https://github.com/YatkoRaca/UnderPass/issues/new?template=sponsor.yml) oluşturabilirsiniz.

## Lisans

Telif hakkı © 2026-2027 [YatkoRaca](https://github.com/YatkoRaca). Programın ücretsiz kullanılmasına ve değiştirilmeden paylaşılmasına izin verilir. Satılması, değiştirilmiş sürümlerinin yayımlanması veya başka bir kişiye ait gibi sunulması yasaktır. Geçerli metin [LICENSE](../../LICENSE) dosyasıdır. Underpass'in Discord, Roblox veya Microsoft ile bağlantısı yoktur.

[Tüm ayrıntılar: testler, ayarlar, kaldırma ve diğer sorular (İngilizce)](../DETAILS.md)
