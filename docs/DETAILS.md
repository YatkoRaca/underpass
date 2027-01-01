# Underpass in detail

A summary is available on the [main page](../README.md). This page contains the full comparison tables, test results and technical details.

[VPN](#vpn-or-underpass) &nbsp;|&nbsp; [GoodbyeDPI](#how-it-compares-to-goodbyedpi) &nbsp;|&nbsp; [Using it](#getting-started) &nbsp;|&nbsp; [Windows 7 and 8.1](#windows-7-and-81) &nbsp;|&nbsp; [How it works](#how-it-works) &nbsp;|&nbsp; [Is it safe?](#is-it-safe) &nbsp;|&nbsp; [Questions](#frequently-asked-questions) &nbsp;|&nbsp; [License](#license)

## VPN or Underpass?

| | Underpass | A typical VPN |
|---|---|---|
| What it covers | Only the apps you switch on | The whole computer, unless it has split tunneling and you set it up |
| Server in between | None | Yes, all covered traffic goes through it |
| Ping in games | Same as before (68 ms on and off in [testing](#how-it-works)) | Usually higher; depends on how far the server is |
| Speed | Your own connection | Limited by the server and how busy it is |
| Hides your IP address | **No** | Yes |
| Encrypts all your traffic | **No** | Yes, up to the VPN server |
| Who carries your traffic | Your internet provider, as always | The VPN company too |
| Opens services blocked by IP address or closed to your country | **No** | Usually |
| Account and price | No account, free | Often an account, a subscription or a data limit |

**Summary:** Underpass is suitable when a blocked app is needed and all other traffic must keep its normal speed. A VPN is suitable when the IP address must be hidden or privacy is required on a public Wi-Fi network. Underpass does not replace a VPN for these purposes.

## How it compares to GoodbyeDPI

[GoodbyeDPI](https://github.com/ValdikSS/GoodbyeDPI) is a well-known open source tool that solves the same kind of block. It is suitable when a single rule is required for the whole computer. Underpass addresses a different need:

| | Underpass | GoodbyeDPI |
|---|---|---|
| What it affects | Only the apps you switch on | Every app on the computer; can be narrowed to a list of sites |
| How you use it | A window with switches | Command line and script files |
| Finds your apps | Yes | Not app based |
| Forged DNS answers | Corrected automatically with encrypted DNS | Needs a DNS option or separate DNS settings |
| App opened too early and stuck | Restarted, or a **Restart** button | Must be restarted manually |
| Turning it off for one app | One click | Not possible per app |
| Windows versions | 10 and 11 (64-bit); [7 and 8.1 may work](#windows-7-and-81) | 7 to 11 |
| License | Free to use, code open to read | Open source |

Underpass was written from scratch in C# and contains no GoodbyeDPI or zapret code. Running them at the same time is not recommended, because they share the same driver and may interfere with each other.

## Getting started

<div align="center">
<img src="underpass-light.png" width="380" alt="Underpass in the light look"> <img src="underpass.png" width="380" alt="Underpass in the dark look">
</div>

1. [Download the zip](https://github.com/YatkoRaca/UnderPass/releases/latest), right-click it and choose **Extract All**. The recommended location is `C:\Program Files\Underpass`: only an administrator can write to this folder, which prevents other programs from replacing the files.
2. Open `Underpass.exe` and accept the Windows administrator prompt. The network driver requires this permission.
3. Switch on the required apps, then the main switch at the top of the window.

If an app is not in the list, use **Choose app** at the bottom and select its shortcut or exe file. No app is modified and nothing is placed in its folder. Closing the window keeps Underpass running next to the clock; right-click its icon and choose **Exit** to stop it completely.

**Status labels:** *ready* (no connection seen yet), *active* (connected, no block met), *connected* (got past a block), *not detected* (not on this PC). Staying on *active* is normal for sites that are not blocked.

**If something was already open:** an app that was opened before Underpass can be stuck on the block. Underpass restarts it, or shows a **Restart** button if the app may be in use. Browsers, Microsoft Store apps, apps running as administrator and games started by a launcher such as Steam or Epic must be closed and reopened manually. If a blocked site fails the first time in a browser, refresh the page. Turn off the browser's own VPN.

**Requirements:** 64-bit Windows 10 or 11. Versions of Windows 10 older than 1903 need [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48).

### Windows 7 and 8.1

Underpass may work on 64-bit Windows 7 and 8.1, but there is no guarantee. The program is designed with these versions in mind, but it has not yet been tested on a physical computer, and the network driver is officially listed only for Windows 10, 11 and Server.

To test it on these versions, install all Windows updates and .NET Framework 4.8. Results, including successful ones, can be submitted through the [feedback form](https://github.com/YatkoRaca/UnderPass/issues/new/choose). If a problem occurs, please attach the [log file and a screenshot](../README.md#reporting-a-problem). Submitted logs are used to improve compatibility in later versions.

## How it works

The block looks at the site name in the first packet of a connection. When a switched-on app connects to a blocked site, Underpass splits only that first packet in two and corrects forged DNS answers with encrypted DNS. The rest of the connection, including game and voice traffic, does not pass through the program.

Measured on one home connection in Turkey, December 2026:

| | Off | On |
|---|---|---|
| Ping | 68 ms | 68 ms |
| Connecting to a site that is not blocked | 148 ms | 150 ms |
| Extra work per new connection | - | about 0.3 ms |

Blocking methods differ between providers, and the program may not work with every provider. In that case, please name the provider in a [report](https://github.com/YatkoRaca/UnderPass/issues/new/choose).

## Is it safe?

The results can be verified independently. Open the [VirusTotal report of the zip](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f) or upload the downloaded file there.

- **The source code is available for review.** Anyone can read it, examine it and [build it](#build-it-yourself).
- **Antivirus results.** VirusTotal, 1 January 2027, version 1.0:
  - [The zip you download](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f): 64 of 67 scanners found no threat. Two of the other three (Kaspersky, Elastic) refer to the WinDivert driver; the Kaspersky label starts with "not-a-virus". The third (DeepInstinct) gives no name or reason.
  - [Underpass.exe alone](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea): 67 of 69 found no threat, including Microsoft. DeepInstinct and SecureAge marked it "malicious" without naming a virus. Warnings of this kind are common for new programs without a paid certificate.
- **Why a warning is possible.** Underpass uses [WinDivert](https://reqrypt.org/windivert.html), a signed network driver that many tools share. Because it can change network packets, some antivirus programs call it a "risk tool". The two files are the unmodified official 2.2.2 release, and Underpass checks them on every start and refuses to load them if they were changed. If antivirus software removes one of them, Underpass displays which file is missing and the steps to follow. If `Underpass.exe` itself is removed, it can be reviewed and restored under Protection history in Windows Security.
- **If Microsoft Defender blocks the download.** On 1 January 2027, the first package of version 1.0 was blocked on a test computer during the download as `Trojan:Script/Wacatac.C!ml`. The `!ml` suffix indicates a machine-learning assessment. After *Allow* was selected in Protection history and the file was downloaded again, the program ran normally. The package was replaced on the same day. VirusTotal shows no Microsoft warning for the current package, but the result of Defender on an individual computer may differ. *Allow* applies to every file detected under the same threat name, so removing the permission under *Allowed threats* is recommended once the zip file has been extracted.
- **The blue Windows screen.** Underpass has no paid signing certificate, so Windows may say "unknown publisher" the first time. Download the program only from this page. The SHA-256 value published with each release can be used to verify the file.

## Additional information

- **No anonymity.** Underpass does not change or hide the IP address.
- **Connections of its own.** At start it asks Windows for discord.com, www.roblox.com and example.com to recognise your provider's block address. Affected addresses are looked up with the encrypted DNS of Cloudflare (1.1.1.1) or Google (8.8.8.8). Once a day it checks this GitHub page for a new version; it only tells you, never downloads anything by itself, and can be turned off in Settings. Nothing else is sent.
- **Games with anti-cheat.** Some anti-cheat systems may not be compatible with the WinDivert driver. Select **Exit** before starting such a game; this also unloads the driver. It cannot be guaranteed that no action will be taken against a game account.
- **Settings and removal.** *Start with Windows* and *Ask for admin permission only once* each add a scheduled task and share a copy of the program in `C:\Program Files\Underpass App`. Turn both off before deleting Underpass. These options also remove the Windows permission prompt for Underpass, which malware already present on the computer could exploit. If in doubt, leave them off.
- Users are responsible for complying with the rules that apply in their location.

## Frequently asked questions

<details>
<summary><b>Does Underpass affect game performance?</b></summary>

Games that are not switched on are left untouched. For apps that are switched on, only the first packet of each new connection is processed; game and voice traffic does not pass through the program. In testing, the ping was 68 ms both with Underpass on and with it off.

</details>
<details>
<summary><b>Can it be used for a browser only?</b></summary>

Yes. Switch on the browser and leave the other apps off. All tabs of that browser are then covered; other browsers are not.

</details>
<details>
<summary><b>Does it increase internet speed?</b></summary>

No. Underpass provides access to blocked apps without slowing down others. It cannot exceed the speed of the existing connection.

</details>
<details>
<summary><b>Can it be used together with a VPN?</b></summary>

This is not necessary. Turn off any active VPN first, including the VPN built into some browsers.

</details>
<details>
<summary><b>Is there a version for phones, Mac or Linux?</b></summary>

Not at this time. Underpass relies on a network driver and an interface built for Windows, so a Mac or Linux version would be a separate program. On Windows, 10 and 11 are supported and [7 and 8.1 may work](#windows-7-and-81).

</details>
<details>
<summary><b>How are updates delivered?</b></summary>

Underpass displays a notification when a new version is published on GitHub. The decision to download it rests with the user; nothing is installed automatically.

</details>

## What the log contains

The log is off by default, stays on your PC and is never sent by itself. It is added to, not overwritten, when you turn it on again. It contains app names, your Windows version, antivirus and network adapter names, but not the sites you visit, passwords or your user name. While it is on, Underpass also tests the connection to discord.com, www.roblox.com and example.com.

## Build it yourself

<details>
<summary>Building and testing</summary>

Visual Studio is not required; the compiler included with Windows is sufficient:

```powershell
powershell -ExecutionPolicy Bypass -File src\derle.ps1
```

The result goes to `cikti\`. For the tests run `src\derle.ps1 -Ne test -Cikti cikti\test`, then `BirimTest.exe`, `KapsamaTest.exe`, `EkranTest.exe <picture folder>`, and the last one again with `dil`, `takili`, `yok`, `teshis` or `ayar` at the end. `CanliTest.exe` uses the real driver and needs administrator rights.

</details>

## License

Copyright © 2026 [YatkoRaca](https://github.com/YatkoRaca)

| Permitted | Not permitted without authorization |
| --- | --- |
| Use it for free | Sell it or put it in a paid or ad-supported product |
| Share the **unmodified** package anywhere, with a link to this page | Publish a modified version or reuse its code |
| Read and test the code, report bugs | Present it as the work of another person, or change the name or the donation link |

Using an AI tool to carry out any of the prohibited actions is also prohibited. This table is only a summary; the [LICENSE](../LICENSE) applies. It is not an open source license: the code is public so that everyone can check it.

WinDivert in the `windivert\` folder belongs to basil00 and comes under [LGPLv3 / GPLv2](../windivert/LICENSE). Underpass is not affiliated with Discord, Roblox, Microsoft or any other company mentioned here.
