<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass">

# Underpass

<a href="README.md"><img src="docs/lang-en.svg" height="32" alt="English"></a>
<a href="README.tr.md"><img src="docs/lang-tr.svg" height="32" alt="Türkçe"></a>
<a href="README.ru.md"><img src="docs/lang-ru.svg" height="32" alt="Русский"></a>
<a href="README.ar.md"><img src="docs/lang-ar.svg" height="32" alt="العربية"></a>
<a href="README.fa.md"><img src="docs/lang-fa.svg" height="32" alt="فارسی"></a>
<img src="docs/lang-zh-on.svg" height="32" alt="中文">
<a href="README.vi.md"><img src="docs/lang-vi.svg" height="32" alt="Tiếng Việt"></a>
<a href="README.es.md"><img src="docs/lang-es.svg" height="32" alt="Español"></a>

### 只为你选中的应用服务，像 VPN，却不是 VPN。

<a href="../../releases/latest"><img src="docs/button-download-zh.svg" height="48" alt="下载 Windows 版"></a>
<a href="https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f"><img src="docs/button-virustotal-zh.svg" height="48" alt="VirusTotal 报告"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-zh.svg" height="48" alt="在 Kreosus 上支持"></a>

完全免费。无需安装，无需账号，没有广告。目前仅支持 Windows。

</div>

> [!WARNING]
> **杀毒软件可能会拦截下载。** 我们认为这是误报，而且只在下载 zip 时出现。在我们的电脑上，在“Windows 安全中心”里选择**允许**并重新下载后，程序正常打开并运行。我们逐个扫描其中的文件时，Microsoft Defender 没有发现任何问题。**不需要关闭杀毒软件。**
>
> 如果下载被拦截，请打开 **Windows 安全中心 > 病毒和威胁防护 > 保护历史记录**，选中 Underpass 的记录，选择**允许**，然后重新下载。如果文件已被隔离，请先选择**还原**，再选择**在设备上允许**。请只对从本页面下载的文件这样做；如果不确定，就让它保持拦截。**允许**会对所有报同一威胁名称的文件生效，所以解压 zip 之后，请在**允许的威胁**中撤销该许可。

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark-zh.svg">
  <img src="docs/compare-light-zh.svg" width="640" alt="使用 VPN 时，Discord、浏览器和游戏都要经过 VPN 服务器。使用 Underpass 时，只有 Discord 通过这道门，浏览器和游戏直接连接互联网。">
</picture>

</div>

你的网络运营商**屏蔽了 Discord 或 Roblox** 吗？Underpass 只为你选中的应用绕过屏蔽。打开 Discord 的开关，改变的就只有 Discord。你的游戏、浏览器和下载照常连接，延迟不变。

<div align="center">
<img src="docs/underpass-zh.gif" width="540" alt="Underpass 运行中：应用穿过一道门，走到受保护的一侧">
</div>

| 🎯 只管你选的 | ⚡ 延迟不变 | 🪶 轻巧 |
|:--|:--|:--|
| 每个应用都有自己的开关。Discord 和 Roblox 已经内置，其他应用和游戏会自动找到。 | 中间没有服务器。在[我们的测试](docs/DETAILS.md#how-it-works)中，关闭和打开 Underpass 时的延迟都是 68 毫秒。 | 后台占用内存不到 50 MB。只有一个文件夹，无需安装。 |
| 🔒 **保护隐私** | 🌍 **十二种语言** | 💚 **免费** |
| 你访问的网站不会被保存，也不会发送到任何地方。 | 自动使用你的 Windows 语言，支持中文，有浅色和深色外观。 | 没有广告，没有账号，不限时间，不限速度。 |

## 选 VPN 还是 Underpass？

| | Underpass | GoodbyeDPI | 普通 VPN |
|---|---|---|---|
| 作用范围 | **只有你打开的应用** | 整台电脑，或一份网站列表 | 整台电脑，除非设置分流 |
| 使用方式 | 带开关的窗口 | 命令行 | 应用程序，通常需要账号 |
| 中间服务器 | 没有 | 没有 | 有 |
| 游戏延迟 | 和以前一样 | 没有服务器，但游戏也会受影响 | 通常更高 |
| 只为一个应用关闭 | 点一下 | 做不到 | 只有支持分流时才行 |
| 隐藏 IP 地址 | **不能** | 不能 | 能 |
| 价格 | 免费 | 免费，开源 | 通常需要订阅或有流量限制 |

- **选 Underpass**：你想让被屏蔽的应用能用，同时让游戏、浏览器和下载保持原来的速度。
- **选 VPN**：你想隐藏 IP 地址，或者在公共 Wi-Fi 上需要保护隐私。

[完整对比（英文）](docs/DETAILS.md#vpn-or-underpass)

## 哪些地方屏蔽了它们？

| 应用 | 据报道有屏蔽的国家 |
|---|---|
| **Discord** | 土耳其、俄罗斯、伊朗、中国、柬埔寨、坦桑尼亚 |
| **Roblox** | 土耳其、埃及、伊拉克、阿曼、卡塔尔、巴勒斯坦 |

此列表于 2027 年 1 月 1 日根据 [OONI](https://explorer.ooni.org/) 的测量数据和新闻整理，随时可能变化。

> [!IMPORTANT]
> 到目前为止，我们只在土耳其的一条家庭网络上测试过 Underpass，没有在中国测试过。中国的屏蔽方式更严格，这个程序很可能不够用。[请告诉我们你那里的结果](../../issues/new/choose)。

## 开始使用

1. [下载 zip 文件](../../releases/latest)，右键点击它，选择**全部解压缩**。
2. 打开 `Underpass.exe`，同意管理员权限提示；网络驱动需要这个权限。
3. 打开你需要的应用的开关，再打开最上面的大开关。这样就好了。

> [!TIP]
> 应用之前已经打开了？请关闭后重新打开。先关掉所有 VPN。如果列表里没有你的应用，请点下方的**选择应用**。

| 程序显示 | 含义 |
|---|---|
| **就绪** | 正在等你打开应用 |
| **运行中** | 应用已连接，没有遇到屏蔽 |
| **已连接** | 已经绕过一次屏蔽 |
| **未检测到** | 这台电脑上没有这个应用 |

适用于 64 位 Windows 10 和 11。Windows 7 和 8.1 也许能用，但不作保证；如果不能用，[请把日志发给我们](#遇到问题了)，我们会寻找解决办法。

## 设置

- **随 Windows 启动：** 不会弹出窗口，程序在时钟旁边等待。
- **只请求一次管理员权限：** 之后打开时不再询问。
- **有新版本时通知我：** 每天检查一次 GitHub，不会自动下载任何东西。
- **外观：** 跟随 Windows、浅色或深色。
- **记录日志：** 帮助查找问题原因。在你打开之前，它是关闭的。

## 工作原理

运营商会读取连接的第一个数据包里的网站名称，然后切断连接。这叫做 DPI 屏蔽。对于你打开的应用，Underpass 只把这一个数据包拆成两部分，让名称无法被读取，并用加密 DNS 纠正伪造的 DNS 结果。连接的其余部分，包括游戏和语音流量，都不会经过本程序。

不同运营商的屏蔽方式不一样。如果在你那里不起作用，请告诉我们你用的是哪一家。

## 安全吗？

- **代码就在这里。** 任何人都可以阅读和检查。
- **VirusTotal，1.0 版：** 对于 zip 文件，[67 个扫描引擎中有 64 个](https://www.virustotal.com/gui/file/e8e1892e3dbf647cf52aa7f3f906634e131e374a958bcaa01d2da852b692ef9f)没有发现问题；对于 exe 文件，[69 个中有 67 个](https://www.virustotal.com/gui/file/449d5b51eedc9f3ab8ff2b2ef3843854f15ee81e0c5251920db5bfb7c39756ea)没有发现问题；Microsoft 在两个文件中都没有发现问题。zip 的三个警告中有两个（Kaspersky 和 Elastic）指向 WinDivert，也就是 GoodbyeDPI 同样在用的网络驱动。Kaspersky 自己给它的标签就是 "not-a-virus"（不是病毒）。[哪些引擎标记了 exe，原因是什么（英文）](docs/DETAILS.md#is-it-safe)
- **Windows 可能会提示**发布者未知，因为 Underpass 没有付费证书。请只从本页面下载。

> [!WARNING]
> 有些带反作弊系统的游戏可能不喜欢这个网络驱动。打开这类游戏之前，请右键点击时钟旁边的图标，选择**退出**。没有人能保证你不会被封号。

遵守你所在地的规定是你自己的责任。

## 常见问题

<details>
<summary><b>我的游戏会卡吗？</b></summary>

不会。没有打开开关的游戏完全不受影响。对于打开了开关的应用，也只处理每个新连接的第一个数据包。

</details>
<details>
<summary><b>能用于其他被屏蔽的应用或浏览器吗？</b></summary>

可以。打开列表中的任何应用即可。如果屏蔽依靠网站名称或伪造的 DNS 结果，它就有效。按 IP 地址屏蔽的服务，或者不向你所在国家开放的服务，它无法打开。

</details>
<details>
<summary><b>可以和 VPN 一起用吗？</b></summary>

没有必要。请先关闭 VPN，包括某些浏览器内置的 VPN。

</details>
<details>
<summary><b>怎样获得更新？</b></summary>

有新版本时 Underpass 会告诉你。是否下载由你决定，不会自动安装任何东西。

</details>
<details>
<summary><b>怎样删除它？</b></summary>

在设置中关闭**随 Windows 启动**和**只请求一次管理员权限**，在时钟旁边的图标上选择**退出**，然后删除文件夹。

</details>
<details>
<summary><b>可以关闭窗口吗？</b></summary>

可以。Underpass 会在时钟旁边继续运行。要完全停止它，请右键点击图标并选择**退出**；你的网络会恢复原样。

</details>
<details>
<summary><b>可以同时运行 GoodbyeDPI 或 zapret 吗？</b></summary>

请先关闭它们。它们做的是同样的工作，可能会互相干扰。

</details>

## 遇到问题了

打开**设置**，启用**记录日志**，让问题再出现一次，然后点击**显示文件**。接着带上这个文件和一张截图[提交报告](../../issues/new/choose)。表单是英文的，但你可以用中文填写。日志里没有你访问过的网站。

有想法，需要一个免费的小程序，或者发现翻译有错误？[也请告诉我们](../../issues/new/choose)。

## 支持

Underpass 由一个人开发，并且会一直免费。如果它帮到了你，可以为下一次修复请一杯咖啡。给本页面点一颗星，或者分享给朋友，同样很有帮助。

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-zh.svg" height="48" alt="在 Kreosus 上支持"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**想赞助吗？** 请在 [Kreosus](https://kreosus.com/yatkoraca) 上发私信，或者公开提交[赞助申请](../../issues/new?template=sponsor.yml)。

## 许可

版权所有 © 2026 [YatkoRaca](https://github.com/YatkoRaca)。可以免费使用，也可以在不修改的情况下分享。不允许出售、发布修改版或冒充为自己的作品；以 [LICENSE](LICENSE) 文件为准。与 Discord、Roblox 和 Microsoft 没有关联。

[全部细节：测试、设置、删除和更多问题（英文）](docs/DETAILS.md)
