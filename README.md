# Quản lý thi trắc nghiệm · Đề 08

## Chạy phần đăng nhập

1. Kết nối tới SQL Server bằng Windows Authentication. Chạy lần lượt [01_Create_Tables.sql](01_Database/common/01_Create_Tables.sql), [02_StoredProcedures.sql](01_Database/common/02_StoredProcedures.sql) và [03_TestData.sql](01_Database/common/03_TestData.sql). Bộ script tạo CSDL `BTL08_ThiTracNghiem`.
2. Mặc định ứng dụng kết nối SQL Server tại `localhost`. Nếu dùng instance khác, sửa `Data Source` trong [App.config](02_SourceCode/QLThiTracNghiem/App.config).
3. Mở [QLThiTracNghiem.slnx](QLThiTracNghiem.slnx) trong Visual Studio có hỗ trợ WinForms và .NET Framework 4.8.1. Build và nhấn F5.

| Tài khoản thử | Mật khẩu | Kết quả |
|---|---|---|
| `GV001` | `Demo@123` | Mở màn hình giáo viên |
| `HS001` | `Demo@123` | Mở khung chọn môn của học sinh lớp 10A1 |

Nhập sai mật khẩu để kiểm tra thông báo trên màn hình đăng nhập. Dùng **Đăng xuất** để trở về và thử tài khoản còn lại.

## Dữ liệu dùng chung

### Chạy riêng nhánh báo cáo thống kê

Ứng dụng dùng Crystal Reports for Visual Studio (assembly 13.0.4000.0). Máy phát triển cần bộ SDK tương ứng và máy chạy cần Crystal Reports runtime 64-bit.

Sau ba script chung ở mục đăng nhập, chạy [thủ tục báo cáo](01_Database/bao-cao-thong-ke/01_StoredProcedures.sql), rồi [dữ liệu mẫu](01_Database/bao-cao-thong-ke/02_TestData.sql). Dùng `GV001` / `Demo@123` mở tab **Báo cáo**. Mỗi dòng trên bảng tương ứng với một lượt thi. Chọn **In báo cáo** để xem các dòng đang hiển thị trong Crystal Report.

| Bộ lọc mẫu | Kết quả dự kiến |
|---|---|
| Lớp báo cáo A, Toán (báo cáo) | Hai lượt thi đạt 8 và 4 điểm. Điểm trung bình 6, tỷ lệ đạt 50%. |
| Cùng lớp và môn, chọn theo học sinh, nhập `BC_HS01` | Một lượt thi đạt 8 điểm, tỷ lệ đạt 100%. |
| Lớp báo cáo B, Tin học (báo cáo) | Một lượt thi đạt 5 điểm, tỷ lệ đạt 100%. |
| Lớp báo cáo B, Toán (báo cáo) | Danh sách rỗng, tổng lượt thi bằng 0. Khi in, ứng dụng thông báo không có dữ liệu. |

### Mật khẩu tài khoản

Nhánh chức năng kế thừa bảy bảng của CSDL. Khi thêm tài khoản học sinh, dùng salt ngẫu nhiên 16 byte và PBKDF2-HMAC-SHA256 với 600.000 vòng trên mật khẩu UTF-8 để tạo giá trị 32 byte cho `MatKhauHash`. Ghi salt vào `MatKhauSalt`. Hai tài khoản mẫu đã có sẵn các giá trị này trong script dữ liệu thử.
