# Camera LoginWeb 0.14 – Tác giả: Dương Nguyễn

Ứng dụng Windows mở giao diện web gốc của đầu ghi qua trình duyệt tích hợp 32 bit. Người dùng đăng nhập trực tiếp trên trang của thiết bị. Cửa sổ chính chỉ có danh sách hãng, ô IP, ô Port và nút **Kết nối**.

## Dùng nhanh

1. Giải nén toàn bộ CameraLoginWeb-0.14.zip vào một thư mục. Giữ thư mục Plugins cạnh CameraLoginWeb.exe.
2. Chạy CameraLoginWeb.exe, chọn hãng và nhập IP nội bộ, ví dụ 192.168.1.108. Để trống **Port** khi dùng cổng HTTP mặc định 80. Nếu đã đổi cổng web, nhập số từ 1 đến 65535, ví dụ 8080. Cũng có thể dán 192.168.1.108:8080 vào ô IP và để trống Port.
3. Nhấn Enter. Nếu được hỏi cài đặt, kiểm tra tên nhà phát hành. Chọn Yes để chạy bộ cài hoặc No để chỉ mở web. Windows có thể yêu cầu quyền quản trị.
4. Đăng nhập trên web đầu ghi. Đóng cửa sổ web để quay lại và chọn đầu ghi khác.

Chỉ dùng với thiết bị và mạng nội bộ tin cậy. Ứng dụng dùng HTTP, không hỗ trợ kết nối HTTPS, IP công cộng hay tên miền. Máy cần Windows có .NET Framework 4.5 trở lên và thành phần WebBrowser 32 bit hỗ trợ ActiveX. Một số chính sách máy tính có thể chặn plugin.

## Bộ cài trong gói sử dụng

| Hãng | Đường dẫn | Ghi chú |
|---|---|---|
| Dahua | Plugins/Dahua/webplugin.exe | WebPlugin 3.1.0.512511 |
| KBVISION | Plugins/KBVISION/webplugin.exe | Dùng cùng gói Dahua cho thiết bị có mã ActiveX tương thích |
| Hikvision | Plugins/Hikvision/WebComponents.exe | WebComponents 3.0.8.54 |

Với ba hãng trên, ứng dụng kiểm tra dấu hiệu plugin đã cài. Trước khi đề nghị cài Dahua hoặc KBVISION, ứng dụng đối chiếu mã ActiveX trong pluginVersion.js của đầu ghi. Ba bộ cài mặc định được kiểm tra cả SHA-256 và chữ ký số. Nếu thay bằng bản khác, cần cập nhật mã kiểm tra tương ứng trong mã nguồn sau khi xác minh nguồn gốc.

## Thêm hãng dùng ActiveX đời cũ

1. Đóng Camera LoginWeb. Mở thư mục Plugins nằm cạnh CameraLoginWeb.exe.
2. Tạo thư mục con theo tên muốn thấy trong ô Hãng, ví dụ Xiongmai.
3. Chép đúng một bộ cài ActiveX .exe chính hãng tương thích 32 bit vào đó. Không chép tệp ZIP, DLL hoặc OCX thay cho bộ cài. Không đổi tên các thư mục mặc định.
4. Mở lại Camera LoginWeb. Chọn hãng mới, nhập IP và cổng HTTP rồi nhấn Kết nối.
5. Nếu chưa cài, đối chiếu nhà phát hành trước khi chọn Yes. Nếu đã cài, chọn No để vào web. Nếu bộ cài yêu cầu khởi động lại ứng dụng, đóng rồi mở lại sau khi cài xong.

Ví dụ với Xiongmai



    CameraLoginWeb.exe
    Plugins/
        Dahua/webplugin.exe
        KBVISION/webplugin.exe
        Hikvision/WebComponents.exe
        Xiongmai/Active.exe

Xiongmai chỉ là ví dụ, gói phát hành chưa kèm plugin này.

- Không cần biên dịch lại. Thư mục trống, có nhiều EXE hoặc là liên kết sẽ bị bỏ qua khi dò hãng mới.
- Ứng dụng kiểm tra chữ ký bằng [WinVerifyTrust của Windows](https://learn.microsoft.com/en-us/windows/win32/api/wintrust/nf-wintrust-winverifytrust) trước khi đề nghị cài. Nếu không xác minh được, ứng dụng chỉ mở web. Chỉ dùng bộ cài từ nguồn chính hãng và kiểm tra đúng nhà phát hành.
- Với hãng tự thêm, ứng dụng không biết plugin đã được cài chưa. Chọn No nếu đã cài. Tự nhận bộ cài không bảo đảm firmware, video trực tiếp hay xem lại sẽ tương thích ActiveX 32 bit.
- Nếu không hiện hình, kiểm tra phiên bản plugin do hãng cung cấp và mở lại chương trình sau khi cài. Không tắt bảo vệ Windows.

## Biên dịch mã nguồn

Gói mã nguồn không chứa bộ cài của các hãng. Trên Windows có trình biên dịch .NET Framework 4.x, mở PowerShell tại thư mục chứa build.ps1. Chạy lệnh sau để tạo ứng dụng không kèm bộ cài.

~~~powershell
.\build.ps1
~~~

Để tạo gói đầy đủ, chuẩn bị một thư mục chứa webplugin.exe và WebComponents.exe đúng phiên bản ở trên rồi chạy lệnh sau với đường dẫn tuyệt đối.

~~~powershell
.\build.ps1 -PluginDir "D:\CameraInstallers"
~~~

Kết quả nằm trong dist/CameraLoginWeb-0.14.zip. Dùng thư mục mã nguồn sạch khi tạo gói phát hành. Kiểm tra nội dung dist trước khi chia sẻ, đặc biệt nếu đã thêm plugin riêng.

- CameraLoginWeb.cs chứa giao diện và phần mở trang đầu ghi.
- Plugins.cs chứa phần dò thư mục, kiểm tra chữ ký và chạy bộ cài sau khi xác nhận.
- Camera.ico là biểu tượng dùng khi biên dịch. Có thể tạo lại với icon07.py bằng Python và Pillow.
- build.ps1 tự chạy kiểm thử --test. Mã thoát 0 nghĩa là kiểm thử nội bộ đạt. Kiểm thử này không cài phần mềm hay đăng nhập thiết bị.

## Đưa lên GitHub

Giải nén gói source rồi đưa các tệp bên trong lên kho để README.md nằm ngay thư mục gốc. Giữ bộ cài bên ngoài kho. Chỉ phân phối lại phần mềm bên thứ ba khi có quyền phù hợp. [Hướng dẫn thiết bị Hikvision](https://assets.hikvision.com/prd/normal/all/doc/m000141869/UD46233B_HiLook_Network-Video-Recorder_User-Manual_V4.85.010_20260415.pdf#page=104) có thông tin tải WebComponents.




