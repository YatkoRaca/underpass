<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass icon">

# Underpass

<img src="docs/lang-en-on.svg" height="36" alt="English (this page)"> <a href="README.tr.md"><img src="docs/lang-tr.svg" height="36" alt="Türkçe"></a>

**Like a VPN for only the apps you pick, without the VPN.**

<a href="../../releases/latest"><img src="docs/button-download.svg" height="48" alt="Download for Windows"></a>
<a href="https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b"><img src="docs/button-virustotal.svg" height="48" alt="VirusTotal report"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

Completely free. No installer, no account, no ads. For Windows only, for now.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark.svg">
  <img src="docs/compare-light.svg" width="640" alt="With a VPN, Discord, the browser and the game all go through the VPN server. With Underpass only Discord goes through the gate; the browser and the game go straight to the internet.">
</picture>

</div>

Discord or Roblox blocked by your internet provider? Switch them on in Underpass and they open. Your games, your browser and everything else you don't select connect exactly as before, with the same ping.

<div align="center">
<img src="docs/underpass.gif" width="540" alt="Underpass at work: apps walk through a gate into the protected side">
</div>

- **Per app.** One switch for each app. Your other apps and games are found automatically.
- **No added ping.** No server in between: 68 ms with Underpass on and off in [our test](docs/DETAILS.md#how-it-works).
- **Light.** Under 50 MB of memory in the background.
- **Private.** The sites you visit are never saved or sent anywhere.

## VPN or Underpass?

| | Underpass | A typical VPN |
|---|---|---|
| What it covers | Only the apps you switch on | The whole computer |
| Server in between | None | Yes |
| Ping in games | Same as before | Usually higher |
| Hides your IP address | **No** | Yes |
| Price | Free, no account | Often a subscription or a data limit |

Want a blocked app to work while everything else stays fast? Use Underpass. Want to hide your IP address? Use a VPN.

**And GoodbyeDPI?** It solves the same kind of block, but for the whole computer and from the command line. Underpass gives you a window with one switch per app. [Full comparison](docs/DETAILS.md#how-it-compares-to-goodbyedpi)

## Getting started

1. [Download the zip](../../releases/latest), right-click it and choose **Extract All**.
2. Open `Underpass.exe` and accept the administrator prompt; the network driver needs it.
3. Switch on your apps, then the big switch at the top. That's it.

If an app was already open, close and reopen it. Turn off any VPN first. Your app is not listed? Use **Choose app** at the bottom.

Made for 64-bit Windows 10 and 11. Windows 7 and 8.1 may work, but there is no guarantee; [send us your log](#something-not-working) if they don't. Blocks also differ between internet providers, so if it doesn't work on yours, tell us which one you use.

## Is it safe?

- **The code is here.** Anyone can read and check it.
- **VirusTotal, version 1.0:** [65 of 67](https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b) scanners found nothing in the zip, [68 of 70](https://www.virustotal.com/gui/file/d5af92a3b68ffc998ded1e85dadde4d699e332dd8b246e8499c2266538473e21) found nothing in the exe. The two warnings on the zip (Kaspersky, Elastic) name WinDivert, the network driver Underpass uses; GoodbyeDPI uses it too. Kaspersky itself labels it "not-a-virus". [Who flagged the exe and why](docs/DETAILS.md#is-it-safe)
- **Windows may warn you** about an unknown publisher, because Underpass has no paid certificate. Download it only from this page.
- **Games with anti-cheat** may not like the network driver. Right-click the icon next to the clock and choose **Exit** before you open one. Nobody can promise that you won't be banned.

You are responsible for following the rules of the place where you live.

## Something not working?

Open **Settings**, turn on **Keep a log**, make the problem happen again and click **Show file**. Then [open a report](../../issues/new/choose) with that file and a screenshot. The log does not contain the sites you visit.

Have an idea, or need a small free app for something else? [Tell us that too](../../issues/new/choose).

## Support

Underpass is made by one person and will stay free. If it helped you, you can buy the next bug fix a coffee:

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Want to sponsor it?** Write a private message on [Kreosus](https://kreosus.com/yatkoraca) or open a public [sponsorship request](../../issues/new?template=sponsor.yml).

## License

Copyright © 2026 [YatkoRaca](https://github.com/YatkoRaca). Free to use and to share unmodified. Selling it, publishing modified versions or presenting it as your own is not allowed; the [LICENSE](LICENSE) applies. Not affiliated with Discord, Roblox or Microsoft.

[All the details: tests, settings, removal, questions, building](docs/DETAILS.md)
