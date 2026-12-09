USE BTL08_ThiTracNghiem;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Xóa toàn bộ lịch sử thi và ngân hàng câu hỏi trong CSDL thử, từ bảng con đến bảng cha.
DELETE FROM dbo.ChiTietBaiThi;
DELETE FROM dbo.BaiThi;
DELETE FROM dbo.DapAn;
DELETE FROM dbo.CauHoi;
DELETE FROM dbo.MonHoc;

INSERT dbo.MonHoc (MaMonHoc, TenMonHoc, SoCauHoi, ThoiGianPhut)
VALUES ('THI_SO', N'Số học thực hành', 10, 15), ('THI_TIN', N'Tin học cơ bản', 10, 15);

DECLARE @Cau TABLE (
    MaMon varchar(20), NoiDung nvarchar(200),
    A nvarchar(100), DungA bit, B nvarchar(100), DungB bit,
    C nvarchar(100), DungC bit, D nvarchar(100), DungD bit
);
INSERT @Cau VALUES
('THI_SO', N'Số nào là số nguyên tố?', N'2', 1, N'9', 0, N'15', 0, N'17', 1),
('THI_SO', N'Phân số nào bằng một nửa?', N'2/4', 1, N'3/8', 0, N'5/10', 1, N'4/6', 0),
('THI_SO', N'Giá trị của 7 × 8 là bao nhiêu?', N'54', 0, N'56', 1, N'58', 0, N'64', 0),
('THI_SO', N'Chọn các số chia hết cho 3.', N'21', 1, N'22', 0, N'24', 1, N'25', 0),
('THI_SO', N'Ước chung lớn nhất của 18 và 24 là bao nhiêu?', N'3', 0, N'6', 1, N'9', 0, N'12', 0),
('THI_SO', N'Chọn các số chính phương.', N'16', 1, N'20', 0, N'25', 1, N'30', 0),
('THI_SO', N'Giá trị của 2 mũ 5 là bao nhiêu?', N'10', 0, N'16', 0, N'25', 0, N'32', 1),
('THI_SO', N'Bội chung nhỏ nhất của 4 và 6 là bao nhiêu?', N'2', 0, N'10', 0, N'12', 1, N'24', 0),
('THI_SO', N'Số nào nhỏ hơn 0?', N'−7', 1, N'0', 0, N'3', 0, N'−1', 1),
('THI_SO', N'Tổng các góc trong một tam giác bằng bao nhiêu độ?', N'90', 0, N'120', 0, N'180', 1, N'360', 0),
('THI_SO', N'Một phần tư của 80 bằng bao nhiêu?', N'15', 0, N'20', 1, N'25', 0, N'40', 0),
('THI_SO', N'Chọn các số chia hết cho cả 2 và 5.', N'20', 1, N'25', 0, N'32', 0, N'40', 1),
('THI_TIN', N'Một byte gồm bao nhiêu bit?', N'4', 0, N'8', 1, N'16', 0, N'32', 0),
('THI_TIN', N'Chọn các thiết bị nhập dữ liệu.', N'Máy in', 0, N'Chuột', 1, N'Màn hình chỉ xuất hình', 0, N'Bàn phím', 1),
('THI_TIN', N'Lệnh SQL nào dùng để truy vấn dữ liệu?', N'SELECT', 1, N'DELETE', 0, N'UPDATE', 0, N'INSERT', 0),
('THI_TIN', N'Chọn các hệ điều hành.', N'Windows', 1, N'Excel', 0, N'Linux', 1, N'PowerPoint', 0),
('THI_TIN', N'Hệ nhị phân sử dụng những chữ số nào?', N'0', 1, N'1', 1, N'2', 0, N'3', 0),
('THI_TIN', N'Trong C#, kiểu nào lưu giá trị đúng hoặc sai?', N'string', 0, N'int', 0, N'bool', 1, N'char', 0),
('THI_TIN', N'Thiết bị nào thường mất nội dung khi mất điện?', N'SSD', 0, N'RAM', 1, N'Đĩa quang', 0, N'Ổ cứng HDD', 0),
('THI_TIN', N'Chọn các hệ quản trị cơ sở dữ liệu.', N'SQL Server', 1, N'PowerPoint', 0, N'PostgreSQL', 1, N'Paint', 0),
('THI_TIN', N'Trong WinForms, sự kiện nào xảy ra khi nhấn nút bằng chuột?', N'Load', 0, N'Resize', 0, N'Shown', 0, N'Click', 1),
('THI_TIN', N'Lệnh Git nào hiển thị trạng thái thư mục làm việc?', N'git add', 0, N'git status', 1, N'git merge', 0, N'git init', 0),
('THI_TIN', N'Chọn các giao thức truyền thông mạng.', N'HTTP', 1, N'PNG', 0, N'TCP', 1, N'JPEG', 0),
('THI_TIN', N'Từ khóa SQL nào sắp xếp kết quả truy vấn?', N'GROUP BY', 0, N'WHERE', 0, N'JOIN', 0, N'ORDER BY', 1);

DECLARE @Moi TABLE (MaCauHoi int, MaMon varchar(20), NoiDung nvarchar(200));
INSERT dbo.CauHoi (MaMonHoc, NoiDung)
OUTPUT inserted.MaCauHoi, inserted.MaMonHoc, inserted.NoiDung INTO @Moi
SELECT MaMon, NoiDung FROM @Cau;

INSERT dbo.DapAn (MaCauHoi, NoiDungDapAn, LaDapAnDung)
SELECT m.MaCauHoi, d.NoiDung, d.Dung
FROM @Moi m JOIN @Cau c ON c.MaMon = m.MaMon AND c.NoiDung = m.NoiDung
CROSS APPLY (VALUES (1,c.A,c.DungA),(2,c.B,c.DungB),(3,c.C,c.DungC),(4,c.D,c.DungD)) d(ThuTu,NoiDung,Dung)
ORDER BY m.MaCauHoi, d.ThuTu;

COMMIT;
GO
