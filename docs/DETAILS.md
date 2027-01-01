# Underpass in detail

The short version is on the [main page](../README.md). This page has the full tables, the test results and the small print.

[VPN](#vpn-or-underpass) &nbsp;|&nbsp; [GoodbyeDPI](#how-it-compares-to-goodbyedpi) &nbsp;|&nbsp; [Using it](#getting-started) &nbsp;|&nbsp; [Windows 7 and 8.1](#windows-7-and-81) &nbsp;|&nbsp; [How it works](#how-it-works) &nbsp;|&nbsp; [Is it safe?](#is-it-safe) &nbsp;|&nbsp; [Questions](#questions) &nbsp;|&nbsp; [License](#license)

## VPN or Underpass?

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

<div align="center">
<img src="underpass-light.png" width="380" alt="Underpass in the light look"> <img src="underpass.png" width="380" alt="Underpass in the dark look">
</div>

1. [Download the zip](https://github.com/YatkoRaca/UnderPass/releases/latest), right-click it and choose **Extract All**. A good place is `C:\Program Files\Underpass`: only an administrator can write there, so a bad program on your PC cannot swap the files.
2. Open `Underpass.exe` and accept the Windows administrator prompt. The network driver does not work without it.
3. Switch on the apps you want, then turn on the big switch at the top. That's it.

If your app is not in the list, use **Choose app** at the bottom and pick its shortcut or exe. No app is modified and nothing is placed in its folder. Closing the window keeps Underpass running next to the clock; right-click its icon and choose **Exit** to stop it completely.

**What the tiles say:** *ready* (no connection seen yet), *active* (connected, no block met), *connected* (got past a block), *not detected* (not on this PC). Staying on *active* is normal for sites that are not blocked.

**If something was already open:** an app that was opened before Underpass can be stuck on the block. Underpass restarts it, or shows a **Restart** button if the app may be in the middle of something. Close and reopen browsers, Microsoft Store apps, apps running as administrator and games started by a launcher such as Steam or Epic yourself. If a blocked site fails the first time in a browser, refresh the page. Turn off the browser's own VPN.

**Requirements:** 64-bit Windows 10 or 11. Versions of Windows 10 older than 1903 need [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48).

### Windows 7 and 8.1

Underpass may work on 64-bit Windows 7 and 8.1, but there is no guarantee. The program is written with them in mind; we haven't tried it on a real PC yet, and the makers of the network driver list only Windows 10, 11 and Server.

Want to help? Install every Windows update and .NET Framework 4.8, try it and [tell us how it went](https://github.com/YatkoRaca/UnderPass/issues/new/choose), even if it just worked. If it didn't, add the [log file and a screenshot](../README.md#something-not-working). Every log shows us where it stops, and we fix what we can in the next version.

## How it works

The block looks at the site name in the first packet of a connection. When a switched-on app connects to a blocked site, Underpass splits only that first packet in two and corrects forged DNS answers with encrypted DNS. The rest of the connection, including game and voice traffic, never passes through the program.

Measured on one home connection in Turkey, December 2026:

| | Off | On |
|---|---|---|
| Ping | 68 ms | 68 ms |
| Connecting to a site that is not blocked | 148 ms | 150 ms |
| Extra work per new connection | - | about 0.3 ms |

Blocks differ between providers, so it may not work on yours. If it doesn't, [tell us](https://github.com/YatkoRaca/UnderPass/issues/new/choose) which provider you use.

## Is it safe?

You don't have to take our word for it. Open the [VirusTotal report of the zip](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f) or upload your own download there.

- **The code is here.** Anyone can read it, check it and [build it](#build-it-yourself).
- **Antivirus results.** VirusTotal, 1 January 2027, version 1.0. You can open the reports and check them yourself:
  - [The zip you download](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f): 64 of 67 scanners found nothing. Two of the other three (Kaspersky, Elastic) name the WinDivert driver; Kaspersky's own label starts with "not-a-virus". The third (DeepInstinct) gives no name or reason.
  - [Underpass.exe alone](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea): 67 of 69 found nothing, Microsoft included. DeepInstinct and SecureAge marked it "malicious" without naming a virus. New programs without a paid certificate often get warnings like this.
- **Why a warning is possible.** Underpass uses [WinDivert](https://reqrypt.org/windivert.html), a signed network driver that many tools share. Because it can change network packets, some antivirus programs call it a "risk tool". The two files are the unmodified official 2.2.2 release, and Underpass checks them on every start and refuses to load them if they were changed. If your antivirus removes one, Underpass tells you which file is missing and what to do. If it removes `Underpass.exe` itself, open Protection history in Windows Security and choose whether to restore it.
- **If Microsoft Defender blocks the download.** On 1 January 2027 it blocked the first package of version 1.0 on our PC while the browser was downloading it, as `Trojan:Script/Wacatac.C!ml`. The `!ml` means a machine-learning guess. We chose *Allow* in Protection history, downloaded it again, and the program opened and worked normally. That package was replaced the same day; VirusTotal shows no Microsoft warning for the new one, but Defender on a PC can still decide differently. *Allow* covers every file that gets the same alarm name, so take it back under *Allowed threats* once you have extracted the zip.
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

Underpass tells you when a new version is on GitHub. You decide whether to download it; nothing is installed by itself.

</details>

## What the log contains

The log is off by default, stays on your PC and is never sent by itself. It is added to, not overwritten, when you turn it on again. It contains app names, your Windows version, antivirus and network adapter names, but not the sites you visit, passwords or your user name. While it is on, Underpass also tests the connection to discord.com, www.roblox.com and example.com.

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

Having an AI do any of the forbidden things is forbidden too. This table is only a summary; the [LICENSE](../LICENSE) applies. It is not an open source license: the code is public so that everyone can check it.

WinDivert in the `windivert\` folder belongs to basil00 and comes under [LGPLv3 / GPLv2](../windivert/LICENSE). Underpass is not affiliated with Discord, Roblox, Microsoft or any other company mentioned here.
