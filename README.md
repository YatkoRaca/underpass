<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass">

# Underpass

<img src="docs/lang-en-on.svg" height="32" alt="English">
<a href="docs/languages/README.tr.md"><img src="docs/lang-tr.svg" height="32" alt="Türkçe"></a>
<a href="docs/languages/README.ru.md"><img src="docs/lang-ru.svg" height="32" alt="Русский"></a>
<a href="docs/languages/README.ar.md"><img src="docs/lang-ar.svg" height="32" alt="العربية"></a>
<a href="docs/languages/README.fa.md"><img src="docs/lang-fa.svg" height="32" alt="فارسی"></a>
<a href="docs/languages/README.zh.md"><img src="docs/lang-zh.svg" height="32" alt="中文"></a>
<a href="docs/languages/README.vi.md"><img src="docs/lang-vi.svg" height="32" alt="Tiếng Việt"></a>
<a href="docs/languages/README.es.md"><img src="docs/lang-es.svg" height="32" alt="Español"></a>

### Access blocked apps without a VPN, only for the apps you select.

<a href="../../releases/latest"><img src="docs/button-download.svg" height="48" alt="Download for Windows"></a>
<a href="https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f"><img src="docs/button-virustotal.svg" height="48" alt="VirusTotal report"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

Completely free. No installer, no account and no advertising. Currently available for Windows only.

</div>

> [!WARNING]
> **Your antivirus software may block the download.** This warning is believed to be a false positive. It has only been observed while the zip file was being downloaded, and the program ran normally once permission was given. **There is no need to turn off your antivirus software.**
>
> **If the download is blocked:**
>
> 1. Open **Windows Security > Virus & threat protection > Protection history**.
> 2. Select the Underpass entry and click **Allow**. If the file is in quarantine, click **Restore** first and then **Allow on device**.
> 3. Download the file again from this page.
>
> Apply these steps only to a file downloaded from this page. If you are not certain of its source, leave it blocked. The permission also covers other files detected under the same threat name, so removing it under **Allowed threats** is recommended once the zip file has been extracted.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark.svg">
  <img src="docs/compare-light.svg" width="640" alt="With a VPN, Discord, the browser and the game all go through the VPN server. With Underpass, only Discord goes through the gate; the browser and the game connect directly to the internet.">
</picture>

</div>

Underpass restores access to apps such as **Discord and Roblox when they are blocked** by an internet provider, and only for the apps you select. When Discord is switched on, only the connection of Discord changes. Games, browsers and downloads continue to connect as before, with the same ping.

<div align="center">
<img src="docs/underpass.gif" width="540" alt="Underpass in operation: apps pass through a gate to the protected side">
</div>

| 🎯 Per-app control | ⚡ Same ping | 🪶 Lightweight |
|:--|:--|:--|
| Each app has its own switch. Discord and Roblox are included; other apps and games are detected automatically. | There is no server in between. In [testing](docs/DETAILS.md#how-it-works), the ping was 68 ms both with Underpass off and with it on. | Uses less than 50 MB of memory in the background. Runs from a single folder and requires no installation. |
| 🔒 **Private** | 🌍 **Twelve languages** | 💚 **Free** |
| The sites you visit are never recorded or sent anywhere. | Opens in the language of Windows, with a light and a dark appearance. | No advertising, no account and no time or speed limit. |

## VPN or Underpass?

| | Underpass | GoodbyeDPI | Typical VPN |
|---|---|---|---|
| Coverage | **Only the apps you switch on** | The whole computer, or a list of sites | The whole computer, unless split tunneling is configured |
| Interface | A window with switches | Command line | An app, often with an account |
| Server in between | None | None | Yes |
| Ping in games | Unchanged | No server, but games are also covered | Usually higher |
| Turning it off for one app | One click | Not possible | Only with split tunneling |
| Hides your IP address | **No** | No | Yes |
| Price | Free | Free, open source | Often a subscription or a data limit |

- **Underpass** is suitable when a blocked app is needed and games, browsers and downloads must keep their normal speed.
- **A VPN** is suitable when the IP address must be hidden or privacy is required on a public Wi-Fi network.

[Full comparison](docs/DETAILS.md#vpn-or-underpass)

## Where are they blocked?

| App | Countries reported to block it |
|---|---|
| **Discord** | Turkey, Russia, Iran, China, Cambodia, Tanzania |
| **Roblox** | Turkey, Egypt, Iraq, Oman, Qatar, Palestine |

This list was compiled on 1 January 2027 from [OONI](https://explorer.ooni.org/) measurements and news reports and is subject to change. Underpass has so far been tested only in Turkey, on a single home connection. It may not work with other providers or in other countries, and the blocks in Iran and China are more difficult to bypass. Results from other countries can be shared through the [feedback form](../../issues/new/choose).

## Getting started

1. [Download the zip file](../../releases/latest), right-click it and select **Extract All**.
2. Open `Underpass.exe` and accept the administrator prompt. The network driver requires this permission.
3. Switch on the required apps, then the main switch at the top of the window.

> [!TIP]
> If the app was already open, close it and open it again. Turn off any active VPN first. If the app is not in the list, use the **Choose app** button at the bottom.

| Status | Meaning |
|---|---|
| **ready** | Waiting for the app to be opened |
| **active** | The app is connected and no block was encountered |
| **connected** | A block was bypassed |
| **not detected** | The app was not found on this computer |

Underpass is developed for 64-bit Windows 10 and 11. It may work on Windows 7 and 8.1, but this is not guaranteed. If a problem occurs, please [submit the log file](#reporting-a-problem).

## Settings

- **Start with Windows:** The program starts without opening a window and waits in the notification area.
- **Ask for admin permission only once:** The administrator prompt is not shown on subsequent starts.
- **Tell me about new versions:** Checks GitHub once a day; nothing is downloaded automatically.
- **Appearance:** Follows Windows, or can be set to light or dark.
- **Keep a log:** Helps identify the cause of a problem. Off by default.

## How it works

The internet provider reads the site name in the first packet of a connection and terminates the connection. This method is known as DPI blocking. For the apps that are switched on, Underpass splits only this first packet in two so that the name cannot be read, and corrects forged DNS answers with encrypted DNS. The rest of the connection, including game and voice traffic, does not pass through the program.

Blocking methods differ between providers. If the program does not work, please state your provider in the report.

## Is it safe?

- **The source code is available for review.** Anyone can read and examine it on this page.
- **VirusTotal, version 1.0:** [64 of 67](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f) scanners found no threat in the zip file and [67 of 69](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea) found no threat in the exe file. Microsoft found no threat in either file. Two of the three warnings on the zip file (Kaspersky, Elastic) refer to WinDivert, the network driver that is also used by GoodbyeDPI. Kaspersky labels this driver "not-a-virus". [Details of the warnings on the exe file](docs/DETAILS.md#is-it-safe)
- **Windows may display an "unknown publisher" warning,** because the program does not have a paid signing certificate. Download the program only from this page.

> [!WARNING]
> Some games with anti-cheat systems may not be compatible with the network driver. Before starting such a game, right-click the icon next to the clock and select **Exit**. It cannot be guaranteed that no action will be taken against a game account.

Users are responsible for complying with the rules that apply in their location.

## Frequently asked questions

<details>
<summary><b>Does Underpass affect game performance?</b></summary>

No. Games that are not switched on are left untouched. For apps that are switched on, only the first packet of each new connection is processed.

</details>
<details>
<summary><b>Can it be used for other blocked apps or a browser?</b></summary>

Yes. Any app in the list can be switched on. Underpass is effective when the block relies on the site name or on forged DNS answers. It does not provide access to services that are blocked by IP address or unavailable in your country.

</details>
<details>
<summary><b>Can it be used together with a VPN?</b></summary>

This is not necessary. Turn off any active VPN first, including the VPN built into some browsers.

</details>
<details>
<summary><b>How are updates delivered?</b></summary>

Underpass displays a notification when a new version is released. The decision to download it rests with the user; nothing is installed automatically.

</details>
<details>
<summary><b>How is the program removed?</b></summary>

Turn off **Start with Windows** and **Ask for admin permission only once** in Settings. Then right-click the icon next to the clock, select **Exit** and delete the program folder.

</details>
<details>
<summary><b>Does the program keep running when the window is closed?</b></summary>

Yes. Underpass continues to run in the notification area. To stop it completely, right-click the icon and select **Exit**. The internet connection then returns to its previous state.

</details>
<details>
<summary><b>Can it run at the same time as GoodbyeDPI or zapret?</b></summary>

This is not recommended. These programs perform the same function and may interfere with each other. Close them before using Underpass.

</details>

## Reporting a problem

1. Open **Settings** and turn on **Keep a log**.
2. Reproduce the problem and click **Show file**.
3. Submit the log file with a screenshot through the [report form](../../issues/new/choose).

The log does not contain the sites you visit. Suggestions and requests for new free apps can be submitted through the same [form](../../issues/new/choose).

## Support

Underpass is developed independently and will remain free. Contributions to its development can be made through Kreosus. Starring this page or sharing it also supports the project.

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support.svg" height="48" alt="Support on Kreosus"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Sponsorship:** Please send a private message on [Kreosus](https://kreosus.com/yatkoraca) or open a public [sponsorship request](../../issues/new?template=sponsor.yml).

## License

Copyright © 2026-2027 [YatkoRaca](https://github.com/YatkoRaca). The program may be used free of charge and shared unmodified. Selling it, publishing modified versions or presenting it as the work of another person is prohibited. The [LICENSE](LICENSE) file applies. Underpass is not affiliated with Discord, Roblox or Microsoft.

[Full details: tests, settings, removal, further questions and building](docs/DETAILS.md)
