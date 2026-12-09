# Quản lý thi trắc nghiệm · Đề 08

## Chạy bộ dữ liệu tích hợp trên nhánh dev

Từ thư mục gốc của repo, chạy lệnh sau trên instance SQL Server dùng để thử. **Mỗi lần chạy sẽ thay toàn bộ dữ liệu trong bảy bảng của `BTL08_ThiTracNghiem`, kể cả tài khoản và lịch sử thi.**

```powershell
sqlcmd -S localhost -E -C -b -f 65001 -i 01_Database/dev/01_SetupDev.sql
```

[Script cài đặt dev](01_Database/dev/01_SetupDev.sql) tạo lược đồ, cài thủ tục cho đăng nhập và năm chức năng, rồi nạp [dữ liệu tích hợp](01_Database/dev/02_TestData.sql). Bỏ qua các bộ dữ liệu riêng của từng nhánh khi chạy dev. Sau lần cài đầu, có thể mở riêng `01_Database/dev/02_TestData.sql` trong SSMS để đưa dữ liệu về trạng thái mẫu.

| Phần cần thử | Dữ liệu và kết quả dự kiến ngay sau khi nạp |
|---|---|
| Đăng nhập và quản lý học sinh | Giáo viên `GV001`, học sinh `HS001` đến `HS006`, cùng mật khẩu `Demo@123`. Ba lớp `10A1`, `10A2`, `10A3` có hai học sinh mỗi lớp. `HS006` chưa thi, có thể dùng để thử xóa. |
| Môn học, câu hỏi và làm bài | Toán học (`TOAN`), Vật lý (`LY`), Tin học (`TIN`). Mỗi môn có 45 câu, mỗi câu có bốn phương án. Khi học sinh vào thi, ứng dụng sinh đề ngẫu nhiên 40 câu trong 45 phút. |
| Báo cáo thống kê | Có sáu lượt thi kèm chi tiết đáp án. Lọc lớp `10A1` và môn `TOAN` sẽ thấy `HS001` đạt 8 điểm và `HS002` đạt 4 điểm, trung bình 6 điểm. |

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

### Chạy riêng nhánh quản lý câu hỏi

Sau ba script chung ở mục đăng nhập, chạy [thủ tục quản lý câu hỏi](01_Database/quan-ly-cau-hoi/01_StoredProcedures.sql) rồi [dữ liệu thử](01_Database/quan-ly-cau-hoi/02_TestData.sql). Đăng nhập bằng `GV001` / `Demo@123` và mở tab **Quản lý câu hỏi** bằng **Ctrl+3**.

Lọc môn **Toán đại số**, tìm “nguyên tố” rồi bấm vào dòng câu hỏi. Bốn phương án lần lượt là 2, 4, 5, 9. Ô A và C phải được đánh dấu. Chuyển bộ lọc sang **Tin học cơ sở** với cùng từ khóa để kiểm tra danh sách rỗng.

Để thử ghi dữ liệu, làm mới bằng **F5**, tạo một câu riêng với bốn phương án và đánh dấu hai đáp án đúng. Dùng **Ctrl+N** để thêm. Chọn lại dòng để xem đáp án, đổi dấu chọn rồi bấm **Ctrl+S**. Mở lại để đối chiếu và dùng **Ctrl+D** để xóa câu thử.

### Mật khẩu tài khoản

### Chạy riêng nhánh quản lý học sinh

Sau ba script chung ở mục đăng nhập, chạy lần lượt [thủ tục quản lý học sinh](01_Database/quan-ly-hoc-sinh/01_StoredProcedures.sql) và [dữ liệu thử học sinh](01_Database/quan-ly-hoc-sinh/02_TestData.sql) trên cùng SQL Server. Có thể chạy lại script dữ liệu để bổ sung bản ghi mẫu còn thiếu.

Đăng nhập bằng `GV001` / `Demo@123`, chọn **Menu → Chức năng → Quản lý học sinh** hoặc nhấn **Ctrl+2**. Tìm `HS102`, lọc lớp `10A2` để thấy Trần Thu Hà, rồi đổi sang `10A1` để kiểm tra danh sách rỗng. Học sinh mẫu `HS101` thuộc lớp `10A1`. Cả hai học sinh đều chưa có bài thi khi khởi tạo dữ liệu mới.

Nhập một mã mới rồi nhấn **Ctrl+N** để thêm. Thử thêm lại cùng mã để kiểm tra thông báo trùng. Bấm vào dòng học sinh để sửa họ tên hoặc lớp và nhấn **Ctrl+S**. Để trống ô mật khẩu khi muốn giữ mật khẩu hiện tại. **Ctrl+D** yêu cầu xác nhận trước khi xóa. **Ctrl+L** hoặc **F5** làm mới vùng nhập liệu.

### Mật khẩu tài khoản

### Chạy riêng chức năng quản lý môn học

Sau ba script chung ở mục đăng nhập, chạy [thủ tục môn học](01_Database/quan-ly-mon-hoc/01_StoredProcedures.sql), rồi [dữ liệu thử môn học](01_Database/quan-ly-mon-hoc/02_TestData.sql). Đăng nhập bằng `GV001` / `Demo@123`, nhấn **Ctrl+1** để mở tab **Quản lý môn học**.

- Tìm theo mã `MH_TOAN` hoặc tên **Toán học**. Chọn môn này và thử xóa để kiểm tra thông báo môn đã có câu hỏi.
- Môn `MH_TRONG` chưa có câu hỏi hay lượt thi khi khởi tạo, có thể dùng để kiểm tra xóa thành công. Chạy lại script dữ liệu thử để tạo lại môn vừa xóa.
- Nhập mã mới, tên môn, số câu và thời gian thi. Dùng **Ctrl+N** để thêm và nhập lại cùng mã để thử trường hợp trùng. Chọn dòng trong bảng để sửa bằng **Ctrl+S**, xóa bằng **Ctrl+D**. **Ctrl+L** và **F5** làm mới vùng nhập.

### Mật khẩu tài khoản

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

### Chạy riêng nhánh làm bài thi

Chạy ba script chung theo thứ tự ở trên, sau đó chạy [thủ tục thi](01_Database/lam-bai-thi/01_StoredProcedures.sql) và [dữ liệu mẫu](01_Database/lam-bai-thi/02_TestData.sql). Đăng nhập bằng `HS001` / `Demo@123`. Chọn **Số học thực hành**, vào phòng thi rồi bấm **Bắt đầu làm bài** để chạy đồng hồ.

Mỗi lần chạy, script dữ liệu mẫu xóa toàn bộ lịch sử thi, đáp án, câu hỏi và môn học trong CSDL thử `BTL08_ThiTracNghiem`. Thao tác này cũng xóa dữ liệu thi do các nhánh khác tạo trong cùng CSDL. Các lớp và tài khoản đăng nhập được giữ lại. Script tạo lại đúng hai môn **Số học thực hành** và **Tin học cơ bản**, mỗi môn có 12 câu hỏi với bốn phương án mỗi câu. Một lượt thi lấy ngẫu nhiên 10 câu trong 15 phút. Mỗi câu đúng trọn bộ đáp án được 1 điểm.

### Mật khẩu tài khoản

Nhánh chức năng kế thừa bảy bảng của CSDL. Khi thêm tài khoản học sinh, dùng salt ngẫu nhiên 16 byte và PBKDF2-HMAC-SHA256 với 600.000 vòng trên mật khẩu UTF-8 để tạo giá trị 32 byte cho `MatKhauHash`. Ghi salt vào `MatKhauSalt`. Hai tài khoản mẫu đã có sẵn các giá trị này trong script dữ liệu thử.
