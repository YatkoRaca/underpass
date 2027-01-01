<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass">

# Underpass

<img src="docs/lang-en-on.svg" height="32" alt="English">
<a href="README.tr.md"><img src="docs/lang-tr.svg" height="32" alt="Türkçe"></a>
<a href="README.ru.md"><img src="docs/lang-ru.svg" height="32" alt="Русский"></a>
<a href="README.ar.md"><img src="docs/lang-ar.svg" height="32" alt="العربية"></a>
<a href="README.fa.md"><img src="docs/lang-fa.svg" height="32" alt="فارسی"></a>
<a href="README.zh.md"><img src="docs/lang-zh.svg" height="32" alt="中文"></a>
<a href="README.vi.md"><img src="docs/lang-vi.svg" height="32" alt="Tiếng Việt"></a>
<a href="README.es.md"><img src="docs/lang-es.svg" height="32" alt="Español"></a>

### Like a VPN for only the apps you pick, without the VPN.

<a href="../../releases/latest"><img src="docs/button-download.svg" height="48" alt="Download for Windows"></a>
<a href="https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f"><img src="docs/button-virustotal.svg" height="48" alt="VirusTotal report"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

Completely free. No installer, no account, no ads. For Windows only, for now.

</div>

> [!WARNING]
> **Your antivirus may block the download.** We believe this is a false alarm, and it only came up while downloading the zip. On our PC we chose **Allow** in Windows Security and downloaded it again, and the program opened and worked normally. Microsoft Defender found nothing when we scanned the files inside one by one. **You don't need to turn your antivirus off.**
>
> If it was blocked, open **Windows Security > Virus & threat protection > Protection history**, select the Underpass entry, choose **Allow** and download it again. If it is in quarantine, choose **Restore**, then **Allow on device**. Do this only for a file you downloaded from this page; if you are not sure, leave it blocked. **Allow** covers every file that gets the same alarm name, so once you have extracted the zip, take it back under **Allowed threats**.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark.svg">
  <img src="docs/compare-light.svg" width="640" alt="With a VPN, Discord, the browser and the game all go through the VPN server. With Underpass only Discord goes through the gate; the browser and the game go straight to the internet.">
</picture>

</div>

Is **Discord or Roblox blocked** by your internet provider? Underpass gets past the block for only the apps you choose. Switch on Discord and only Discord changes. Your games, your browser and your downloads connect exactly as before, with the same ping.

<div align="center">
<img src="docs/underpass.gif" width="540" alt="Underpass at work: apps walk through a gate into the protected side">
</div>

| 🎯 Only what you pick | ⚡ Same ping | 🪶 Light |
|:--|:--|:--|
| One switch for each app. Discord and Roblox are built in; your other apps and games are found automatically. | No server in between. In [our test](docs/DETAILS.md#how-it-works) the ping was 68 ms with Underpass off and 68 ms with it on. | Under 50 MB of memory in the background. Just a folder, nothing to install. |
| 🔒 **Private** | 🌍 **Twelve languages** | 💚 **Free** |
| The sites you visit are never saved or sent anywhere. | It starts in the language of your Windows, in a light or a dark look. | No ads, no account, no time or speed limit. |

## VPN or Underpass?

| | Underpass | GoodbyeDPI | A typical VPN |
|---|---|---|---|
| What it covers | **Only the apps you switch on** | The whole computer, or a list of sites | The whole computer, unless you set up split tunneling |
| How you use it | A window with switches | Command line | An app, often with an account |
| Server in between | None | None | Yes |
| Ping in games | Same as before | No server, but games are covered too | Usually higher |
| Turning it off for one app | One click | Not possible | Only with split tunneling |
| Hides your IP address | **No** | No | Yes |
| Price | Free | Free, open source | Often a subscription or a data limit |

- **Choose Underpass** if you want a blocked app to work while your games, browser and downloads stay fast.
- **Choose a VPN** if you want to hide your IP address or need privacy on a public Wi-Fi.

[Full comparison](docs/DETAILS.md#vpn-or-underpass)

## Where are they blocked?

| App | Countries reported to block it |
|---|---|
| **Discord** | Turkey, Russia, Iran, China, Cambodia, Tanzania |
| **Roblox** | Turkey, Egypt, Iraq, Oman, Qatar, Palestine |

Checked on 1 January 2027 with [OONI](https://explorer.ooni.org/) measurements and news reports; this can change at any time. So far we have tested Underpass only in Turkey. Elsewhere it may or may not work, and the blocks in Iran and China are harder to get past. [Tell us how it goes in your country](../../issues/new/choose).

## Getting started

1. [Download the zip](../../releases/latest), right-click it and choose **Extract All**.
2. Open `Underpass.exe` and accept the administrator prompt; the network driver needs it.
3. Switch on your apps, then the big switch at the top. That's it.

> [!TIP]
> Was the app already open? Close it and open it again. Turn off any VPN first. If your app is not in the list, use **Choose app** at the bottom.

| The app says | What it means |
|---|---|
| **ready** | Waiting for you to open the app |
| **active** | The app is connected and met no block |
| **connected** | It got past a block |
| **not detected** | The app is not on this PC |

Made for 64-bit Windows 10 and 11. Windows 7 and 8.1 may work, but there is no guarantee; [send us your log](#something-not-working) if they don't and we will look for a fix.

## Settings

- **Start with Windows:** opens no window and waits next to the clock.
- **Ask for admin permission only once:** opens without the prompt from then on.
- **Tell me about new versions:** checks GitHub once a day and downloads nothing.
- **Appearance:** like Windows, light or dark.
- **Keep a log:** helps to find a problem. It is off until you turn it on.

## How it works

Your provider reads the site name in the first packet of a connection and cuts it off. This is called DPI blocking. For the apps you switch on, Underpass splits that one packet in two, so the name can't be read, and corrects forged DNS answers with encrypted DNS. The rest of the connection, including game and voice traffic, never passes through the program.

Blocks differ between providers. If it doesn't work on yours, tell us which one you use.

## Is it safe?

- **The code is here.** Anyone can read and check it.
- **VirusTotal, version 1.0:** [64 of 67](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f) scanners found nothing in the zip and [67 of 69](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea) found nothing in the exe; Microsoft found nothing in either. Two of the three warnings on the zip (Kaspersky, Elastic) name WinDivert, the network driver that GoodbyeDPI uses too. Kaspersky itself labels it "not-a-virus". [Who flagged the exe and why](docs/DETAILS.md#is-it-safe)
- **Windows may warn you** about an unknown publisher, because Underpass has no paid certificate. Download it only from this page.

> [!WARNING]
> Some games with anti-cheat may not like the network driver. Right-click the icon next to the clock and choose **Exit** before you open one. Nobody can promise that you won't be banned.

You are responsible for following the rules of the place where you live.

## Questions

<details>
<summary><b>Will my games lag?</b></summary>

No. Games you don't switch on are left alone. For the apps you do switch on, only the first packet of a new connection is touched.

</details>
<details>
<summary><b>Can I use it for other blocked apps or my browser?</b></summary>

Yes. Switch on any app in the list. It works when the block looks at the site name or gives false DNS answers. It cannot open services that are blocked by IP address or closed to your country.

</details>
<details>
<summary><b>Can I use it together with a VPN?</b></summary>

You don't need to. Turn the VPN off first, including the one built into some browsers.

</details>
<details>
<summary><b>How do I get updates?</b></summary>

Underpass tells you when a new version is here. You decide whether to download it; nothing is installed by itself.

</details>
<details>
<summary><b>How do I remove it?</b></summary>

Turn off **Start with Windows** and **Ask for admin permission only once** in Settings, choose **Exit** next to the clock and delete the folder.

</details>
<details>
<summary><b>Can I close the window?</b></summary>

Yes. Underpass keeps working next to the clock. To stop it completely, right-click the icon and choose **Exit**; your internet works as it did before.

</details>
<details>
<summary><b>Can GoodbyeDPI or zapret run at the same time?</b></summary>

Close them first. They do the same job and can get in each other's way.

</details>

## Something not working?

Open **Settings**, turn on **Keep a log**, make the problem happen again and click **Show file**. Then [open a report](../../issues/new/choose) with that file and a screenshot. The log does not contain the sites you visit.

Have an idea, or need a small free app for something else? [Tell us that too](../../issues/new/choose).

## Support

Underpass is made by one person and will stay free. If it helped you, you can buy the next bug fix a coffee. A star on this page or a share with a friend helps just as much.

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Want to sponsor it?** Write a private message on [Kreosus](https://kreosus.com/yatkoraca) or open a public [sponsorship request](../../issues/new?template=sponsor.yml).

## License

Copyright © 2026 [YatkoRaca](https://github.com/YatkoRaca). Free to use and to share unmodified. Selling it, publishing modified versions or presenting it as your own is not allowed; the [LICENSE](LICENSE) applies. Not affiliated with Discord, Roblox or Microsoft.

[All the details: tests, settings, removal, more questions, building](docs/DETAILS.md)
