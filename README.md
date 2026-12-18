# ClickFix

Ứng dụng Windows nhỏ gọn giúp giảm lỗi bấm chuột trái một lần nhưng máy nhận hai lần. Giao diện tiếng Việt, chạy trực tiếp, không cần cài đặt hay kết nối mạng.

## Sử dụng

1. Thoát MouseFix, MouseFix40 hoặc MouseFix100 nếu đang chạy. Mở `ClickFix.exe` trên Windows 10/11 có .NET Framework 4.8. Nếu chưa có cấu hình riêng, ClickFix sẽ dùng ngưỡng đã lưu của MouseFix.
2. Bấm chậm 20 lần vào **Bấm thử** và so sánh số lần nhận được. Thử cả thao tác nhấp đúp trong File Explorer.
3. Mặc định là **100 ms**. Giảm từng 5 ms nếu mất lần nhấp chủ động. Tăng nhẹ nếu vẫn nhận lặp. Có thể nhập từ 10 đến 250 ms và nhấn Enter.
4. Thu nhỏ để chạy nền. Nhấp phải biểu tượng trong khay hệ thống để mở lại hoặc thoát. Nút × dừng ứng dụng. Ứng dụng không tự chạy khi đăng nhập.

## Cách hoạt động và giới hạn

ClickFix dùng Windows WH_MOUSE_LL trong phiên người dùng. Nếu lần nhấn trái tiếp theo cách lần nhả trước ít hơn ngưỡng và tọa độ lệch tối đa 4 pixel trên mỗi trục, ứng dụng chặn cả nhấn và nhả tương ứng. Tín hiệu có cờ injected được bỏ qua.

Bộ lọc áp dụng chung cho các chuột. Một lần nhấn nhanh có chủ ý, kể cả khi bắt đầu kéo, cũng có thể bị chặn. Dùng **Tạm dừng** khi cần nhấp nhanh. Ứng dụng không sửa công tắc hỏng hoặc lỗi tự nhả khi đang kéo. Một số trò chơi dùng Raw Input có thể không chịu tác động của bộ lọc.

Chỉ ngưỡng được lưu tại `%LOCALAPPDATA%\ClickFix\delay.txt`. Tọa độ và thời điểm dùng để so sánh nằm trong bộ nhớ. Không ghi lịch sử nhấp hoặc gửi dữ liệu đi. Để gỡ, thoát ứng dụng và xóa tệp chạy cùng tệp cấu hình nếu muốn.

## Biên dịch và kiểm thử

Trong PowerShell ở thư mục gốc trên Windows có .NET Framework 4.8, chạy

```powershell
.\build.cmd
.\bin\ClickFix.exe
```

Script dùng trình biên dịch C# của .NET Framework, chạy kiểm thử logic trong Tests.cs trước khi tạo bản chạy. Không cần NuGet. GitHub Actions kiểm thử và đóng gói tệp chạy cho mỗi push hoặc pull request.

Trước khi phát hành, thử nhấn đơn, nhấp đúp, kéo thả, tạm dừng, thu nhỏ và mở lại từ khay hệ thống. Kiểm tra ngưỡng sau khi thoát và khởi động lại. Bản build mặc định chưa ký số.
