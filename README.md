<div align="center">

<img src="docs/logo.png" width="96" alt="Underpass icon">

# Underpass

**Like a VPN for only the apps you pick, without the VPN.**<br>
Your games, your browser and everything else you don't select keep their normal connection.

<a href="../../releases/latest"><img src="docs/button-download.svg" height="48" alt="Download for Windows"></a>
<a href="https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b"><img src="docs/button-virustotal.svg" height="48" alt="VirusTotal report"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

Completely free. No installer, no account, no ads. For Windows only, for now.

<img src="docs/underpass.gif" width="540" alt="Underpass at work: apps walk through a gate into the protected side">

[VPN or Underpass?](#vpn-or-underpass) &nbsp;|&nbsp; [Getting started](#getting-started) &nbsp;|&nbsp; [Is it safe?](#is-it-safe) &nbsp;|&nbsp; [Questions](#questions) &nbsp;|&nbsp; [Support](#support) &nbsp;|&nbsp; [Report a problem](../../issues/new/choose)

</div>

## Why Underpass exists

In some countries apps like Discord and Roblox are blocked by the internet provider. There are two common ways around it, and both change more than you asked for:

- **A VPN** sends your traffic through someone else's server. You wanted Discord, but now your game's ping goes up and every page takes the longer road too.
- **A system-wide tool** such as GoodbyeDPI changes the traffic of the whole computer. No server is involved, but programs that had no problem go through the same tricks: browser tabs can load slowly and games can act up.

Underpass turns it around: **you choose what it covers.** Switch on Discord and only Discord gets help. The game you are playing, your browser tabs and your downloads connect exactly as they did before, with the same ping. Want your browser to open blocked sites too? Switch it on as well. Done with it? Switch it off. That is the whole idea.

- **Per app.** One switch for each app. Discord and Roblox are built in, and your other apps and games are found automatically.
- **Not a VPN.** There is no server in between. In our test the ping was the same with Underpass on and off.
- **Light.** It works in the background with under 50 MB of memory; Task Manager showed 13 MB after four hours. With its window open it is about 50 MB. No installer, just a folder.
- **Free.** No ads, no account, no time or speed limit.
- **Private.** The sites you visit are never saved, shown or sent anywhere.
- **Easy.** One big switch, a light and a dark look, and ten languages. It starts in the language of your Windows.

<div align="center">
<img src="docs/underpass-light.png" width="380" alt="Underpass in the light look"> <img src="docs/underpass.png" width="380" alt="Underpass in the dark look">
</div>

## VPN or Underpass?

<div align="center">
<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark.svg">
  <img src="docs/compare-light.svg" width="700" alt="With a VPN, Discord, the browser and the game all go through the VPN server. With Underpass only Discord goes through the gate; the browser and the game go straight to the internet.">
</picture>
</div>

| | Underpass | A typical VPN |
|---|---|---|
| What it covers | Only the apps you switch on | The whole computer, unless it has split tunneling and you set it up |
| Server in between | None | Yes, all covered traffic goes through it |
| Ping in games | Same as before (68 ms on and off in [our test](#how-it-works)) | Usually higher; depends on how far the server is |
| Speed | Your own connection | Limited by the server and how busy it is |
| Hides your IP address | **No** | Yes |
| Encrypts all your traffic | **No** | Yes, up to the VPN server |
| Who carries your traffic | Your internet provider, as always | The VPN company too |
| Opens services blocked by IP address or closed to your country | **No** | Usually |
| Account and price | No account, free | Often an account, a subscription or a data limit |

**In short:** choose Underpass if you want a blocked app to work while everything else stays fast. Choose a VPN if you want to hide your IP address or need privacy on a public Wi-Fi. Underpass does not replace a VPN for that.

## How it compares to GoodbyeDPI

[GoodbyeDPI](https://github.com/ValdikSS/GoodbyeDPI) is a well-known open source tool that solves the same kind of block. It is a good choice if you want one rule for the whole computer. Underpass is built for a different need:

| | Underpass | GoodbyeDPI |
|---|---|---|
| What it affects | Only the apps you switch on | Every app on the computer; can be narrowed to a list of sites |
| How you use it | A window with switches | Command line and script files |
| Finds your apps | Yes | Not app based |
| Forged DNS answers | Corrected automatically with encrypted DNS | Needs a DNS option or separate DNS settings |
| App opened too early and stuck | Restarted, or a **Restart** button | Restart it yourself |
| Turning it off for one app | One click | Not possible per app |
| Windows versions | 10 and 11 (64-bit); [7 and 8.1 may work](#windows-7-and-81) | 7 to 11 |
| License | Free to use, code open to read | Open source |

Underpass was written from scratch in C# and contains no GoodbyeDPI or zapret code. Do not run them at the same time: they share the same driver and can get in each other's way.

## Getting started

1. [Download the zip](../../releases/latest), right-click it and choose **Extract All**. A good place is `C:\Program Files\Underpass`: only an administrator can write there, so a bad program on your PC cannot swap the files.
2. Open `Underpass.exe` and accept the Windows administrator prompt. The network driver does not work without it.
3. Switch on the apps you want, then turn on the big switch at the top. That's it.

If your app is not in the list, use **Choose app** at the bottom and pick its shortcut or exe. No app is modified and nothing is placed in its folder. Closing the window keeps Underpass running next to the clock; right-click its icon and choose **Exit** to stop it completely.

**What the tiles say:** *ready* (no connection seen yet), *active* (connected, no block met), *connected* (got past a block), *not detected* (not on this PC). Staying on *active* is normal for sites that are not blocked.

**If something was already open:** an app that was opened before Underpass can be stuck on the block. Underpass restarts it, or shows a **Restart** button if the app may be in the middle of something. Close and reopen browsers, Microsoft Store apps, apps running as administrator and games started by a launcher such as Steam or Epic yourself. If a blocked site fails the first time in a browser, refresh the page. Turn off the browser's own VPN.

**Requirements:** 64-bit Windows 10 or 11. Versions of Windows 10 older than 1903 need [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48).

### Windows 7 and 8.1

Underpass may work on 64-bit Windows 7 and 8.1, but there is no guarantee. The program is written with them in mind; we haven't tried it on a real PC yet, and the makers of the network driver list only Windows 10, 11 and Server.

Want to help? Install every Windows update and .NET Framework 4.8, try it and [tell us how it went](../../issues/new/choose), even if it just worked. If it didn't, add the [log file and a screenshot](#something-not-working). Every log shows us where it stops, and we fix what we can in the next version.

## How it works

The block looks at the site name in the first packet of a connection. When a switched-on app connects to a blocked site, Underpass splits only that first packet in two and corrects forged DNS answers with encrypted DNS. The rest of the connection, including game and voice traffic, never passes through the program.

Measured on one home connection in Turkey, December 2026:

| | Off | On |
|---|---|---|
| Ping | 68 ms | 68 ms |
| Connecting to a site that is not blocked | 148 ms | 150 ms |
| Extra work per new connection | - | about 0.3 ms |

Blocks differ between providers, so it may not work on yours. If it doesn't, [tell us](../../issues/new/choose) which provider you use.

## Is it safe?

You don't have to take our word for it. Open the [VirusTotal report of the zip](https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b) or upload your own download there.

- **The code is here.** Anyone can read it, check it and [build it](#build-it-yourself).
- **Antivirus results.** VirusTotal, 31 December 2026, version 1.0. You can open the reports and check them yourself:
  - [The zip you download](https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b): 65 of 67 scanners found nothing. The other two (Kaspersky, Elastic) name the WinDivert driver; Kaspersky's own label starts with "not-a-virus".
  - [Underpass.exe alone](https://www.virustotal.com/gui/file/d5af92a3b68ffc998ded1e85dadde4d699e332dd8b246e8499c2266538473e21): 68 of 70 found nothing. Microsoft and Trapmine marked it with a machine-learning guess (the `!ml` and `ml.score` in the names), not with the signature of a known virus. This happens to new programs without a paid certificate. Windows Defender on our own PC found no threat in the same file.
- **Why a warning is possible.** Underpass uses [WinDivert](https://reqrypt.org/windivert.html), a signed network driver that many tools share. Because it can change network packets, some antivirus programs call it a "risk tool". The two files are the unmodified official 2.2.2 release, and Underpass checks them on every start and refuses to load them if they were changed. If your antivirus removes one, Underpass tells you which file is missing and what to do. If it removes `Underpass.exe` itself, open Protection history in Windows Security and choose whether to restore it.
- **The blue Windows screen.** Underpass has no paid signing certificate, so Windows may say "unknown publisher" the first time. Download it only from this page; you can compare the SHA-256 value shown with each release.

## Good to know

- **It does not hide you.** Your IP address does not change.
- **Connections of its own.** At start it asks Windows for discord.com, www.roblox.com and example.com to recognise your provider's block address. Affected addresses are looked up with the encrypted DNS of Cloudflare (1.1.1.1) or Google (8.8.8.8). Once a day it checks this GitHub page for a new version; it only tells you, never downloads anything by itself, and can be turned off in Settings. Nothing else is sent.
- **Games with anti-cheat.** Some anti-cheat systems do not like the WinDivert driver. Choose **Exit** before you open such a game; the driver is unloaded too. Nobody can promise that you won't be banned.
- **Settings and removal.** *Start with Windows* and *Ask for admin permission only once* each add a scheduled task and share a copy of the program in `C:\Program Files\Underpass App`. Turn both off before you delete Underpass. They also remove the Windows permission prompt for Underpass, which malware already on your PC could take advantage of, so leave them off if you are unsure.
- You are responsible for following the rules of the place where you live.

## Questions

<details>
<summary><b>Will my games lag while Underpass is on?</b></summary>

Games you don't switch on are left alone. For the apps you do switch on, only the first packet of a new connection is touched; game and voice traffic does not pass through the program. In our test the ping was 68 ms with Underpass on and off.

</details>
<details>
<summary><b>Can I use it for my browser only?</b></summary>

Yes. Switch on your browser and leave the rest off. Every tab of that browser is then covered, and other browsers are not.

</details>
<details>
<summary><b>Does it make my internet faster?</b></summary>

No. It opens blocked apps without slowing down the others. It cannot be faster than your own connection.

</details>
<details>
<summary><b>Can I use it together with a VPN?</b></summary>

You don't need to. If a VPN is on, turn it off first, including the one built into some browsers.

</details>
<details>
<summary><b>Is there a version for phones, Mac or Linux?</b></summary>

Not for now. Underpass uses a network driver and a window made for Windows, so a Mac or Linux version would be a separate program. On Windows, 10 and 11 are supported and [7 and 8.1 may work](#windows-7-and-81).

</details>
<details>
<summary><b>How do I get updates?</b></summary>

Underpass tells you when a new version is on this page. You decide whether to download it; nothing is installed by itself.

</details>
<details>
<summary><b>I don't read English well. Can I read this page in my language?</b></summary>

GitHub does not translate pages, but most browsers do: right-click an empty spot on the page and choose Translate. The program itself speaks English, Turkish, German, French, Spanish, Portuguese, Italian, Russian, Arabic and Chinese.

</details>

## Something not working?

1. Open **Settings** (the gear) and turn on **Keep a log**.
2. Make the problem happen again, wait a minute, then click **Show file**. The file is `Underpass-log.txt`.
3. [Open a report](../../issues/new/choose) and add the file and a screenshot.

The log is off by default, stays on your PC and is never sent by itself. It is added to, not overwritten, when you turn it on again. It contains app names, your Windows version, antivirus and network adapter names, but not the sites you visit, passwords or your user name. While it is on, Underpass also tests the connection to discord.com, www.roblox.com and example.com.

## Have an idea, or need an app?

Tell us what would make Underpass better, or describe a problem you would like a small free app for. [Open a request](../../issues/new/choose) and we will look at it. We can't build everything, but we read every request.

## Support

Underpass is made by one person, is free and will stay free. If it helped you, you can buy the next bug fix a coffee:

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

Donations go into keeping Underpass working when blocks change, making it better, and building more free apps, including ones that start as your ideas and problems. A donation is a thank-you, not a purchase: the program works the same with or without one. Starring this page or sending it to a friend helps just as much.

### Sponsors

Do you have a company, a channel or a community and want to sponsor Underpass? Write a private message on [Kreosus](https://kreosus.com/yatkoraca), or [open a sponsorship request](../../issues/new?template=sponsor.yml) here if you don't mind that it is public. The program itself stays free of ads.

## Build it yourself

<details>
<summary>Building and testing</summary>

You don't need Visual Studio; the compiler that comes with Windows is enough:

```powershell
powershell -ExecutionPolicy Bypass -File derle.ps1
```

The result goes to `cikti\`. For the tests run `derle.ps1 -Ne test -Cikti cikti\test`, then `BirimTest.exe`, `KapsamaTest.exe`, `EkranTest.exe <picture folder>`, and the last one again with `dil`, `takili`, `yok`, `teshis` or `ayar` at the end. `CanliTest.exe` uses the real driver and needs administrator rights.

</details>

## License

Copyright © 2026 [YatkoRaca](https://github.com/YatkoRaca)

| You may | Not without permission |
| --- | --- |
| Use it for free | Sell it or put it in a paid or ad-supported product |
| Share the **unmodified** package anywhere, with a link to this page | Publish a modified version or reuse its code |
| Read and test the code, report bugs | Claim it as yours, or change the name or the donation link |

Having an AI do any of the forbidden things is forbidden too. This table is only a summary; the [LICENSE](LICENSE) applies. It is not an open source license: the code is public so that everyone can check it.

WinDivert in the `windivert\` folder belongs to basil00 and comes under [LGPLv3 / GPLv2](windivert/LICENSE). Underpass is not affiliated with Discord, Roblox, Microsoft or any other company mentioned here.
