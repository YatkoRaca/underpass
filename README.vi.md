<div align="center">

<img src="docs/logo.png" width="88" alt="Underpass">

# Underpass

<a href="README.md"><img src="docs/lang-en.svg" height="32" alt="English"></a>
<a href="README.tr.md"><img src="docs/lang-tr.svg" height="32" alt="Türkçe"></a>
<a href="README.ru.md"><img src="docs/lang-ru.svg" height="32" alt="Русский"></a>
<a href="README.ar.md"><img src="docs/lang-ar.svg" height="32" alt="العربية"></a>
<a href="README.fa.md"><img src="docs/lang-fa.svg" height="32" alt="فارسی"></a>
<a href="README.zh.md"><img src="docs/lang-zh.svg" height="32" alt="中文"></a>
<img src="docs/lang-vi-on.svg" height="32" alt="Tiếng Việt">
<a href="README.es.md"><img src="docs/lang-es.svg" height="32" alt="Español"></a>

### Như VPN chỉ dành cho ứng dụng bạn chọn, nhưng không phải VPN.

<a href="../../releases/latest"><img src="docs/button-download-vi.svg" height="48" alt="Tải cho Windows"></a>
<a href="https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b"><img src="docs/button-virustotal-vi.svg" height="48" alt="Báo cáo VirusTotal"></a>
<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-vi.svg" height="48" alt="Ủng hộ trên Kreosus"></a>

Hoàn toàn miễn phí. Không cần cài đặt, không cần tài khoản, không quảng cáo. Hiện chỉ dành cho Windows.

</div>

> [!WARNING]
> **Phần mềm diệt vi-rút có thể chặn lượt tải.** Chúng tôi cho rằng đây là cảnh báo nhầm: Microsoft Defender đánh dấu tệp zip của chúng tôi, nhưng không tìm thấy gì khi chúng tôi quét từng tệp bên trong. **Bạn không cần tắt phần mềm diệt vi-rút.** Trên các máy chúng tôi đã thử, Underpass vẫn chạy khi phần mềm đó đang bật.
>
> Nếu bị chặn, hãy mở **Bảo mật Windows > Bảo vệ khỏi vi-rút và mối đe dọa > Lịch sử bảo vệ**, chọn mục Underpass, chọn **Cho phép** rồi tải lại. Nếu tệp đang bị cách ly, hãy chọn **Khôi phục**, sau đó chọn **Cho phép trên thiết bị**. Chỉ làm vậy với tệp bạn tải từ trang này; nếu không chắc, hãy để nguyên trạng thái chặn.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/compare-dark-vi.svg">
  <img src="docs/compare-light-vi.svg" width="640" alt="Với VPN, Discord, trình duyệt và trò chơi đều đi qua máy chủ VPN. Với Underpass, chỉ Discord đi qua cổng; trình duyệt và trò chơi kết nối thẳng ra internet.">
</picture>

</div>

Nhà mạng của bạn **chặn Discord hoặc Roblox**? Underpass vượt chặn chỉ cho những ứng dụng bạn chọn. Bật Discord thì chỉ Discord thay đổi. Trò chơi, trình duyệt và các lượt tải của bạn vẫn kết nối như trước, với ping như cũ.

<div align="center">
<img src="docs/underpass.gif" width="540" alt="Underpass đang chạy: các ứng dụng đi qua cổng sang phía được bảo vệ">
</div>

| 🎯 Chỉ thứ bạn chọn | ⚡ Ping như cũ | 🪶 Nhẹ |
|:--|:--|:--|
| Mỗi ứng dụng có một công tắc riêng. Discord và Roblox có sẵn; các ứng dụng và trò chơi khác được tự động tìm thấy. | Không có máy chủ ở giữa. Trong [thử nghiệm của chúng tôi](docs/DETAILS.md#how-it-works), ping là 68 ms cả khi tắt và khi bật Underpass. | Dùng dưới 50 MB bộ nhớ khi chạy nền. Chỉ là một thư mục, không cần cài đặt. |
| 🔒 **Riêng tư** | 🌍 **Mười ngôn ngữ** | 💚 **Miễn phí** |
| Các trang bạn truy cập không bị lưu lại hay gửi đi đâu cả. | Cửa sổ chương trình chưa có tiếng Việt nên sẽ mở bằng tiếng Anh. Có giao diện sáng và tối. | Không quảng cáo, không tài khoản, không giới hạn thời gian hay tốc độ. |

## VPN hay Underpass?

| | Underpass | GoodbyeDPI | VPN thông thường |
|---|---|---|---|
| Phạm vi | **Chỉ các ứng dụng bạn bật** | Cả máy tính, hoặc một danh sách trang web | Cả máy tính, trừ khi bạn thiết lập chia đường hầm |
| Cách dùng | Cửa sổ có công tắc | Dòng lệnh | Một ứng dụng, thường cần tài khoản |
| Máy chủ ở giữa | Không | Không | Có |
| Ping trong trò chơi | Như cũ | Không có máy chủ, nhưng trò chơi cũng bị tác động | Thường cao hơn |
| Tắt cho một ứng dụng | Một cú nhấp | Không thể | Chỉ khi có chia đường hầm |
| Ẩn địa chỉ IP | **Không** | Không | Có |
| Giá | Miễn phí | Miễn phí, mã nguồn mở | Thường phải trả phí hoặc giới hạn dung lượng |

- **Chọn Underpass** nếu bạn muốn ứng dụng bị chặn hoạt động mà trò chơi, trình duyệt và lượt tải vẫn nhanh.
- **Chọn VPN** nếu bạn muốn ẩn địa chỉ IP hoặc cần riêng tư trên Wi-Fi công cộng.

[So sánh đầy đủ (tiếng Anh)](docs/DETAILS.md#vpn-or-underpass)

## Chúng bị chặn ở đâu?

| Ứng dụng | Các nước được ghi nhận là có chặn |
|---|---|
| **Discord** | Thổ Nhĩ Kỳ, Nga, Iran, Trung Quốc, Campuchia, Tanzania |
| **Roblox** | Thổ Nhĩ Kỳ, Ai Cập, Iraq, Oman, Qatar, Palestine |

Danh sách được lập ngày 1 tháng 1 năm 2027 dựa trên số liệu của [OONI](https://explorer.ooni.org/) và tin tức, và có thể thay đổi bất cứ lúc nào.

> [!IMPORTANT]
> Underpass **không** chuyển tài khoản từ Roblox VNG sang bản quốc tế. Giới hạn đó nằm ở tài khoản và khu vực, không phải ở nhà mạng. Chương trình chỉ có thể giúp mở trang web hoặc ứng dụng bị nhà mạng chặn. Chúng tôi mới thử ở Thổ Nhĩ Kỳ, chưa thử ở Việt Nam. [Hãy cho chúng tôi biết kết quả của bạn](../../issues/new/choose).

## Bắt đầu

1. [Tải tệp zip](../../releases/latest), nhấp chuột phải vào tệp và chọn **Extract All** (Giải nén tất cả).
2. Mở `Underpass.exe` và chấp nhận yêu cầu quyền quản trị; trình điều khiển mạng cần quyền này.
3. Bật các ứng dụng của bạn, rồi bật công tắc lớn ở trên cùng. Thế là xong.

> [!TIP]
> Ứng dụng đã mở từ trước? Hãy đóng rồi mở lại. Tắt mọi VPN trước. Nếu ứng dụng không có trong danh sách, hãy dùng nút **Choose app** ở phía dưới.

| Chương trình hiện | Ý nghĩa |
|---|---|
| **ready** | Đang chờ bạn mở ứng dụng |
| **active** | Ứng dụng đã kết nối và không gặp chặn |
| **connected** | Đã vượt qua một lần chặn |
| **not detected** | Ứng dụng không có trên máy này |

Dành cho Windows 10 và 11 bản 64 bit. Windows 7 và 8.1 có thể chạy được nhưng không bảo đảm; nếu không chạy, [hãy gửi nhật ký cho chúng tôi](#có-gì-không-ổn) để tìm cách sửa.

## Cài đặt

- **Start with Windows:** không mở cửa sổ, chương trình chờ cạnh đồng hồ.
- **Ask for admin permission only once:** những lần sau mở mà không hỏi lại.
- **Tell me about new versions:** kiểm tra GitHub mỗi ngày một lần và không tự tải gì.
- **Appearance:** theo Windows, sáng hoặc tối.
- **Keep a log:** giúp tìm nguyên nhân khi có lỗi. Mặc định là tắt.

## Cách hoạt động

Nhà mạng đọc tên trang web trong gói tin đầu tiên của kết nối rồi cắt kết nối. Cách này gọi là chặn DPI. Với các ứng dụng bạn bật, Underpass chỉ chia đúng gói tin đó làm hai để không đọc được tên, và sửa các câu trả lời DNS giả bằng DNS mã hóa. Phần còn lại của kết nối, kể cả dữ liệu trò chơi và giọng nói, không bao giờ đi qua chương trình.

Mỗi nhà mạng chặn một kiểu. Nếu không hoạt động, hãy cho chúng tôi biết bạn dùng mạng nào.

## Có an toàn không?

- **Mã nguồn ở ngay đây.** Ai cũng có thể đọc và kiểm tra.
- **VirusTotal, phiên bản 1.0:** [65 trên 67](https://www.virustotal.com/gui/file/6e9461d0e4aff7609a0184860fef89ec7262acb48e4aeb1ff3f193044fa6902b) trình quét không tìm thấy gì trong tệp zip và [68 trên 70](https://www.virustotal.com/gui/file/d5af92a3b68ffc998ded1e85dadde4d699e332dd8b246e8499c2266538473e21) không tìm thấy gì trong tệp exe. Hai cảnh báo của tệp zip (Kaspersky, Elastic) chỉ vào WinDivert, trình điều khiển mạng mà GoodbyeDPI cũng dùng. Chính Kaspersky gắn nhãn "not-a-virus" (không phải vi-rút). [Ai cảnh báo tệp exe và vì sao (tiếng Anh)](docs/DETAILS.md#is-it-safe)
- **Windows có thể cảnh báo** nhà phát hành không xác định, vì Underpass không có chứng chỉ trả phí. Chỉ tải từ trang này.

> [!WARNING]
> Một số trò chơi có chống gian lận có thể không chấp nhận trình điều khiển mạng. Trước khi mở trò chơi như vậy, hãy nhấp chuột phải vào biểu tượng cạnh đồng hồ và chọn **Exit**. Không ai có thể hứa rằng bạn sẽ không bị khóa tài khoản.

Bạn tự chịu trách nhiệm tuân thủ quy định ở nơi mình sống.

## Câu hỏi thường gặp

<details>
<summary><b>Trò chơi của tôi có bị lag không?</b></summary>

Không. Chương trình không đụng đến trò chơi bạn không bật. Với ứng dụng đã bật, chỉ gói tin đầu tiên của mỗi kết nối mới bị thay đổi.

</details>
<details>
<summary><b>Có dùng được cho ứng dụng bị chặn khác hoặc trình duyệt không?</b></summary>

Có. Hãy bật bất kỳ ứng dụng nào trong danh sách. Cách này có tác dụng khi việc chặn dựa vào tên trang web hoặc câu trả lời DNS giả. Nó không mở được dịch vụ bị chặn theo địa chỉ IP hoặc không phục vụ nước của bạn.

</details>
<details>
<summary><b>Có dùng cùng VPN được không?</b></summary>

Không cần. Hãy tắt VPN trước, kể cả VPN có sẵn trong một số trình duyệt.

</details>
<details>
<summary><b>Làm sao để cập nhật?</b></summary>

Underpass sẽ báo khi có phiên bản mới. Bạn quyết định có tải hay không; không có gì tự cài đặt.

</details>
<details>
<summary><b>Gỡ bỏ thế nào?</b></summary>

Trong **Settings**, tắt **Start with Windows** và **Ask for admin permission only once**, chọn **Exit** ở biểu tượng cạnh đồng hồ rồi xóa thư mục.

</details>

## Có gì không ổn?

Mở **Settings**, bật **Keep a log**, làm cho lỗi xảy ra lại rồi bấm **Show file**. Sau đó [gửi báo cáo](../../issues/new/choose) kèm tệp đó và một ảnh chụp màn hình. Biểu mẫu bằng tiếng Anh nhưng bạn có thể viết tiếng Việt. Nhật ký không chứa các trang bạn truy cập.

Bạn có ý tưởng, cần một ứng dụng nhỏ miễn phí, hay thấy lỗi dịch? [Hãy cho chúng tôi biết](../../issues/new/choose).

## Ủng hộ

Underpass do một người làm và sẽ luôn miễn phí. Nếu thấy hữu ích, bạn có thể mời lần sửa lỗi tiếp theo một ly cà phê. Một ngôi sao cho trang này hoặc chia sẻ với bạn bè cũng giúp ích không kém.

<div align="center">

<a href="https://kreosus.com/yatkoraca"><img src="docs/button-support-vi.svg" height="48" alt="Ủng hộ trên Kreosus"></a>

[$1](https://kreosus.com/yatkoraca?tier=1&monthly=0) &nbsp;|&nbsp; [$5](https://kreosus.com/yatkoraca?tier=5&monthly=0) &nbsp;|&nbsp; [$10](https://kreosus.com/yatkoraca?tier=10&monthly=0) &nbsp;|&nbsp; [$20](https://kreosus.com/yatkoraca?tier=20&monthly=0) &nbsp;|&nbsp; [$50](https://kreosus.com/yatkoraca?tier=50&monthly=0) &nbsp;|&nbsp; [$100](https://kreosus.com/yatkoraca?tier=100&monthly=0) &nbsp;|&nbsp; [$500](https://kreosus.com/yatkoraca?tier=500&monthly=0)

</div>

**Muốn tài trợ?** Hãy nhắn tin riêng trên [Kreosus](https://kreosus.com/yatkoraca) hoặc mở một [yêu cầu tài trợ](../../issues/new?template=sponsor.yml) công khai.

## Giấy phép

Bản quyền © 2026 [YatkoRaca](https://github.com/YatkoRaca). Được dùng miễn phí và chia sẻ nguyên bản. Không được bán, phát hành bản đã sửa hoặc nhận là của mình; áp dụng theo tệp [LICENSE](LICENSE). Không liên kết với Discord, Roblox hay Microsoft.

[Mọi chi tiết: thử nghiệm, cài đặt, gỡ bỏ và các câu hỏi khác (tiếng Anh)](docs/DETAILS.md)
