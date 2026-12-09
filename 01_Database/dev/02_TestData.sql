USE BTL08_ThiTracNghiem;
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO
-- Chỉ chạy trên CSDL thử: thay toàn bộ dữ liệu nghiệp vụ, kể cả tài khoản và lịch sử thi.
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DELETE FROM dbo.ChiTietBaiThi;
    DELETE FROM dbo.BaiThi;
    DELETE FROM dbo.DapAn;
    DELETE FROM dbo.CauHoi;
    DELETE FROM dbo.MonHoc;
    DELETE FROM dbo.NguoiDung;
    DELETE FROM dbo.Lop;

    INSERT dbo.Lop (MaLop, TenLop) VALUES ('10A1',N'Lớp 10A1'),('10A2',N'Lớp 10A2'),('10A3',N'Lớp 10A3');
    -- Demo@123, PBKDF2-HMAC-SHA256, 600.000 vòng và salt riêng cho từng tài khoản.
    INSERT dbo.NguoiDung (MaNguoiDung, HoTen, NgaySinh, GioiTinh, VaiTro, MaLop, MatKhauSalt, MatKhauHash)
    VALUES
('GV001', N'Giáo viên mẫu', NULL, NULL, N'GiaoVien', NULL, 0x470D01082B202F1C6408292655F085BA, 0x9F85C48A68134672DC2037907A701824B582B610E58099FBC3E5E487727146D0),
('HS001', N'Nguyễn Minh An', '20100401', N'Nam', N'HocSinh', '10A1', 0xD218DCD1C3FFF5BA720991FAE0A072E7, 0x5C2CC6C1429A3EF67958EC5A4D1181BE26FB1149C73751816B26E94BD9257147),
('HS002', N'Trần Ngọc Hà', '20100402', N'Nữ', N'HocSinh', '10A1', 0x2B2A864B9ED242C96D4697DAD7761940, 0x62BDB80215CC532E00832AD4BEFF550E9DF86ED63F56E735D2C4B028D31A2190),
('HS003', N'Lê Quang Huy', '20100403', N'Nam', N'HocSinh', '10A2', 0xC237F084A55ADCB569510215CC25C1DB, 0xB5CAFC0AA2717A59B56688D3393B8ED623C904F0DC7CD4AC69FE8708F1A4B190),
('HS004', N'Phạm Thu Trang', '20100404', N'Nữ', N'HocSinh', '10A2', 0x4CA017B283012A3BD184393160872D42, 0x93F639FBBA1CCBDE7B1785FA702BAE352048B69C633FADD2399A6B8654D59CE4),
('HS005', N'Vũ Hoàng Nam', '20100405', N'Nam', N'HocSinh', '10A3', 0xD9743ED79918296A95BB011D3D9E705D, 0xC760C3B9DCA0F10E88373DA11D9F51577361CFF8384178FF8D7A9797E3E03BDA),
('HS006', N'Đỗ Mai Anh', '20100406', N'Nữ', N'HocSinh', '10A3', 0xB03B3743324208AB461D536B58986DC5, 0xE11BAD9A73DC0B12AB988C655384EDD6B7C29BA010C8E0239A31F831D5CFDADB);

    INSERT dbo.MonHoc (MaMonHoc, TenMonHoc, SoCauHoi, ThoiGianPhut)
    VALUES ('TOAN',N'Toán học',40,45), ('LY',N'Vật lý',40,45), ('TIN',N'Tin học',40,45);

    -- Bit 1, 2, 4, 8 lần lượt chỉ đáp án A, B, C, D đúng.
    DECLARE @NganHang TABLE (
        Mon varchar(20), STT int, Cau nvarchar(300), A nvarchar(100), B nvarchar(100),
        C nvarchar(100), D nvarchar(100), DapAnDung int, PRIMARY KEY (Mon,STT), UNIQUE (Mon,Cau)
    );
    INSERT @NganHang VALUES
('TOAN', 1, N'Nghiệm của phương trình 3x + 2 = 11 là bao nhiêu?', N'3', N'4', N'2', N'5', 1),
('TOAN', 2, N'Hình chữ nhật dài 7 cm, rộng 3 cm có diện tích bao nhiêu cm²?', N'22', N'20', N'23', N'21', 8),
('TOAN', 3, N'Trung bình cộng của 3, 6 và 9 bằng bao nhiêu?', N'5', N'8', N'6', N'7', 4),
('TOAN', 4, N'Giá trị của 2 mũ 3 là bao nhiêu?', N'10', N'8', N'9', N'7', 2),
('TOAN', 5, N'Chọn các bội của 3 trong bốn số sau.', N'6', N'7', N'9', N'10', 5),
('TOAN', 6, N'Một tam giác có đáy 6 cm và chiều cao 4 cm. Diện tích bằng bao nhiêu cm²?', N'13', N'11', N'14', N'12', 8),
('TOAN', 7, N'Dãy số bắt đầu từ 3, mỗi bước tăng 4. Số hạng thứ tư bằng bao nhiêu?', N'14', N'17', N'15', N'16', 4),
('TOAN', 8, N'Tổng các số nguyên từ 1 đến 7 bằng bao nhiêu?', N'30', N'28', N'29', N'27', 2),
('TOAN', 9, N'Có 3 áo và 4 quần. Có bao nhiêu cách chọn một áo và một quần?', N'12', N'13', N'11', N'14', 1),
('TOAN', 10, N'Nghiệm của phương trình 3x + 2 = 14 là bao nhiêu?', N'5', N'3', N'6', N'4', 8),
('TOAN', 11, N'Hình chữ nhật dài 8 cm, rộng 4 cm có diện tích bao nhiêu cm²?', N'31', N'34', N'32', N'33', 4),
('TOAN', 12, N'Trung bình cộng của 4, 7 và 10 bằng bao nhiêu?', N'9', N'7', N'8', N'6', 2),
('TOAN', 13, N'Giá trị của 2 mũ 4 là bao nhiêu?', N'16', N'17', N'15', N'18', 1),
('TOAN', 14, N'Chọn các bội của 4 trong bốn số sau.', N'9', N'12', N'13', N'8', 10),
('TOAN', 15, N'Một tam giác có đáy 8 cm và chiều cao 5 cm. Diện tích bằng bao nhiêu cm²?', N'19', N'22', N'20', N'21', 4),
('TOAN', 16, N'Dãy số bắt đầu từ 4, mỗi bước tăng 5. Số hạng thứ tư bằng bao nhiêu?', N'21', N'19', N'20', N'18', 2),
('TOAN', 17, N'Tổng các số nguyên từ 1 đến 8 bằng bao nhiêu?', N'36', N'37', N'35', N'38', 1),
('TOAN', 18, N'Có 4 áo và 5 quần. Có bao nhiêu cách chọn một áo và một quần?', N'21', N'19', N'22', N'20', 8),
('TOAN', 19, N'Nghiệm của phương trình 3x + 2 = 17 là bao nhiêu?', N'4', N'7', N'5', N'6', 4),
('TOAN', 20, N'Hình chữ nhật dài 9 cm, rộng 5 cm có diện tích bao nhiêu cm²?', N'47', N'45', N'46', N'44', 2),
('TOAN', 21, N'Trung bình cộng của 5, 8 và 11 bằng bao nhiêu?', N'8', N'9', N'7', N'10', 1),
('TOAN', 22, N'Giá trị của 2 mũ 5 là bao nhiêu?', N'33', N'31', N'34', N'32', 8),
('TOAN', 23, N'Chọn các bội của 5 trong bốn số sau.', N'15', N'16', N'10', N'11', 5),
('TOAN', 24, N'Một tam giác có đáy 10 cm và chiều cao 6 cm. Diện tích bằng bao nhiêu cm²?', N'32', N'30', N'31', N'29', 2),
('TOAN', 25, N'Dãy số bắt đầu từ 5, mỗi bước tăng 6. Số hạng thứ tư bằng bao nhiêu?', N'23', N'24', N'22', N'25', 1),
('TOAN', 26, N'Tổng các số nguyên từ 1 đến 9 bằng bao nhiêu?', N'46', N'44', N'47', N'45', 8),
('TOAN', 27, N'Có 5 áo và 6 quần. Có bao nhiêu cách chọn một áo và một quần?', N'29', N'32', N'30', N'31', 4),
('TOAN', 28, N'Nghiệm của phương trình 3x + 2 = 20 là bao nhiêu?', N'8', N'6', N'7', N'5', 2),
('TOAN', 29, N'Hình chữ nhật dài 10 cm, rộng 6 cm có diện tích bao nhiêu cm²?', N'60', N'61', N'59', N'62', 1),
('TOAN', 30, N'Trung bình cộng của 6, 9 và 12 bằng bao nhiêu?', N'10', N'8', N'11', N'9', 8),
('TOAN', 31, N'Giá trị của 2 mũ 6 là bao nhiêu?', N'63', N'66', N'64', N'65', 4),
('TOAN', 32, N'Chọn các bội của 6 trong bốn số sau.', N'19', N'12', N'13', N'18', 10),
('TOAN', 33, N'Một tam giác có đáy 12 cm và chiều cao 7 cm. Diện tích bằng bao nhiêu cm²?', N'42', N'43', N'41', N'44', 1),
('TOAN', 34, N'Dãy số bắt đầu từ 6, mỗi bước tăng 7. Số hạng thứ tư bằng bao nhiêu?', N'28', N'26', N'29', N'27', 8),
('TOAN', 35, N'Tổng các số nguyên từ 1 đến 10 bằng bao nhiêu?', N'54', N'57', N'55', N'56', 4),
('TOAN', 36, N'Có 6 áo và 7 quần. Có bao nhiêu cách chọn một áo và một quần?', N'44', N'42', N'43', N'41', 2),
('TOAN', 37, N'Nghiệm của phương trình 3x + 2 = 23 là bao nhiêu?', N'7', N'8', N'6', N'9', 1),
('TOAN', 38, N'Hình chữ nhật dài 11 cm, rộng 7 cm có diện tích bao nhiêu cm²?', N'78', N'76', N'79', N'77', 8),
('TOAN', 39, N'Trung bình cộng của 7, 10 và 13 bằng bao nhiêu?', N'9', N'12', N'10', N'11', 4),
('TOAN', 40, N'Giá trị của 2 mũ 7 là bao nhiêu?', N'130', N'128', N'129', N'127', 2),
('TOAN', 41, N'Chọn các bội của 7 trong bốn số sau.', N'14', N'15', N'21', N'22', 5),
('TOAN', 42, N'Một tam giác có đáy 14 cm và chiều cao 8 cm. Diện tích bằng bao nhiêu cm²?', N'57', N'55', N'58', N'56', 8),
('TOAN', 43, N'Dãy số bắt đầu từ 7, mỗi bước tăng 8. Số hạng thứ tư bằng bao nhiêu?', N'30', N'33', N'31', N'32', 4),
('TOAN', 44, N'Tổng các số nguyên từ 1 đến 11 bằng bao nhiêu?', N'68', N'66', N'67', N'65', 2),
('TOAN', 45, N'Có 7 áo và 8 quần. Có bao nhiêu cách chọn một áo và một quần?', N'56', N'57', N'55', N'58', 1),
('LY', 1, N'Vật chạy đều với tốc độ 6 m/s trong 3 s. Quãng đường đi được là bao nhiêu mét?', N'18', N'19', N'17', N'20', 1),
('LY', 2, N'Điện trở 5 Ω có dòng điện 3 A chạy qua. Hiệu điện thế bằng bao nhiêu vôn?', N'16', N'14', N'17', N'15', 8),
('LY', 3, N'Vật có khối lượng 3 kg và gia tốc 2 m/s². Hợp lực bằng bao nhiêu niutơn?', N'5', N'8', N'6', N'7', 4),
('LY', 4, N'Lực 7 N cùng chiều chuyển động làm vật đi 3 m. Công của lực bằng bao nhiêu jun?', N'23', N'21', N'22', N'20', 2),
('LY', 5, N'Hai điện trở 3 Ω và 6 Ω mắc nối tiếp. Điện trở tương đương bằng bao nhiêu ôm?', N'9', N'10', N'8', N'11', 1),
('LY', 6, N'Lấy g = 10 m/s². Trọng lượng của vật 3 kg bằng bao nhiêu niutơn?', N'31', N'29', N'32', N'30', 8),
('LY', 7, N'Chọn hai giá trị biểu diễn cùng tốc độ với 15 m/s.', N'1500 cm/s', N'150 cm/s', N'54 km/h', N'15 km/h', 5),
('LY', 8, N'Máy thực hiện 300 J công trong 10 s. Công suất trung bình bằng bao nhiêu oát?', N'32', N'30', N'31', N'29', 2),
('LY', 9, N'Một vật có khối lượng 6 kg, thể tích 2 lít. Khối lượng riêng bằng bao nhiêu kg/m³?', N'3000', N'3001', N'2999', N'3002', 1),
('LY', 10, N'Vật chạy đều với tốc độ 7 m/s trong 4 s. Quãng đường đi được là bao nhiêu mét?', N'29', N'27', N'30', N'28', 8),
('LY', 11, N'Điện trở 6 Ω có dòng điện 4 A chạy qua. Hiệu điện thế bằng bao nhiêu vôn?', N'23', N'26', N'24', N'25', 4),
('LY', 12, N'Vật có khối lượng 4 kg và gia tốc 2 m/s². Hợp lực bằng bao nhiêu niutơn?', N'10', N'8', N'9', N'7', 2),
('LY', 13, N'Lực 8 N cùng chiều chuyển động làm vật đi 4 m. Công của lực bằng bao nhiêu jun?', N'32', N'33', N'31', N'34', 1),
('LY', 14, N'Hai điện trở 4 Ω và 7 Ω mắc nối tiếp. Điện trở tương đương bằng bao nhiêu ôm?', N'12', N'10', N'13', N'11', 8),
('LY', 15, N'Lấy g = 10 m/s². Trọng lượng của vật 4 kg bằng bao nhiêu niutơn?', N'39', N'42', N'40', N'41', 4),
('LY', 16, N'Chọn hai giá trị biểu diễn cùng tốc độ với 20 m/s.', N'200 cm/s', N'72 km/h', N'20 km/h', N'2000 cm/s', 10),
('LY', 17, N'Máy thực hiện 400 J công trong 10 s. Công suất trung bình bằng bao nhiêu oát?', N'40', N'41', N'39', N'42', 1),
('LY', 18, N'Một vật có khối lượng 8 kg, thể tích 2 lít. Khối lượng riêng bằng bao nhiêu kg/m³?', N'4001', N'3999', N'4002', N'4000', 8),
('LY', 19, N'Vật chạy đều với tốc độ 8 m/s trong 5 s. Quãng đường đi được là bao nhiêu mét?', N'39', N'42', N'40', N'41', 4),
('LY', 20, N'Điện trở 7 Ω có dòng điện 5 A chạy qua. Hiệu điện thế bằng bao nhiêu vôn?', N'37', N'35', N'36', N'34', 2),
('LY', 21, N'Vật có khối lượng 5 kg và gia tốc 2 m/s². Hợp lực bằng bao nhiêu niutơn?', N'10', N'11', N'9', N'12', 1),
('LY', 22, N'Lực 9 N cùng chiều chuyển động làm vật đi 5 m. Công của lực bằng bao nhiêu jun?', N'46', N'44', N'47', N'45', 8),
('LY', 23, N'Hai điện trở 5 Ω và 8 Ω mắc nối tiếp. Điện trở tương đương bằng bao nhiêu ôm?', N'12', N'15', N'13', N'14', 4),
('LY', 24, N'Lấy g = 10 m/s². Trọng lượng của vật 5 kg bằng bao nhiêu niutơn?', N'52', N'50', N'51', N'49', 2),
('LY', 25, N'Chọn hai giá trị biểu diễn cùng tốc độ với 25 m/s.', N'90 km/h', N'25 km/h', N'2500 cm/s', N'250 cm/s', 5),
('LY', 26, N'Máy thực hiện 500 J công trong 10 s. Công suất trung bình bằng bao nhiêu oát?', N'51', N'49', N'52', N'50', 8),
('LY', 27, N'Một vật có khối lượng 10 kg, thể tích 2 lít. Khối lượng riêng bằng bao nhiêu kg/m³?', N'4999', N'5002', N'5000', N'5001', 4),
('LY', 28, N'Vật chạy đều với tốc độ 9 m/s trong 6 s. Quãng đường đi được là bao nhiêu mét?', N'56', N'54', N'55', N'53', 2),
('LY', 29, N'Điện trở 8 Ω có dòng điện 6 A chạy qua. Hiệu điện thế bằng bao nhiêu vôn?', N'48', N'49', N'47', N'50', 1),
('LY', 30, N'Vật có khối lượng 6 kg và gia tốc 2 m/s². Hợp lực bằng bao nhiêu niutơn?', N'13', N'11', N'14', N'12', 8),
('LY', 31, N'Lực 10 N cùng chiều chuyển động làm vật đi 6 m. Công của lực bằng bao nhiêu jun?', N'59', N'62', N'60', N'61', 4),
('LY', 32, N'Hai điện trở 6 Ω và 9 Ω mắc nối tiếp. Điện trở tương đương bằng bao nhiêu ôm?', N'17', N'15', N'16', N'14', 2),
('LY', 33, N'Lấy g = 10 m/s². Trọng lượng của vật 6 kg bằng bao nhiêu niutơn?', N'60', N'61', N'59', N'62', 1),
('LY', 34, N'Chọn hai giá trị biểu diễn cùng tốc độ với 30 m/s.', N'30 km/h', N'3000 cm/s', N'300 cm/s', N'108 km/h', 10),
('LY', 35, N'Máy thực hiện 600 J công trong 10 s. Công suất trung bình bằng bao nhiêu oát?', N'59', N'62', N'60', N'61', 4),
('LY', 36, N'Một vật có khối lượng 12 kg, thể tích 2 lít. Khối lượng riêng bằng bao nhiêu kg/m³?', N'6002', N'6000', N'6001', N'5999', 2),
('LY', 37, N'Vật chạy đều với tốc độ 10 m/s trong 7 s. Quãng đường đi được là bao nhiêu mét?', N'70', N'71', N'69', N'72', 1),
('LY', 38, N'Điện trở 9 Ω có dòng điện 7 A chạy qua. Hiệu điện thế bằng bao nhiêu vôn?', N'64', N'62', N'65', N'63', 8),
('LY', 39, N'Vật có khối lượng 7 kg và gia tốc 2 m/s². Hợp lực bằng bao nhiêu niutơn?', N'13', N'16', N'14', N'15', 4),
('LY', 40, N'Lực 11 N cùng chiều chuyển động làm vật đi 7 m. Công của lực bằng bao nhiêu jun?', N'79', N'77', N'78', N'76', 2),
('LY', 41, N'Hai điện trở 7 Ω và 10 Ω mắc nối tiếp. Điện trở tương đương bằng bao nhiêu ôm?', N'17', N'18', N'16', N'19', 1),
('LY', 42, N'Lấy g = 10 m/s². Trọng lượng của vật 7 kg bằng bao nhiêu niutơn?', N'71', N'69', N'72', N'70', 8),
('LY', 43, N'Chọn hai giá trị biểu diễn cùng tốc độ với 35 m/s.', N'3500 cm/s', N'350 cm/s', N'126 km/h', N'35 km/h', 5),
('LY', 44, N'Máy thực hiện 700 J công trong 10 s. Công suất trung bình bằng bao nhiêu oát?', N'72', N'70', N'71', N'69', 2),
('LY', 45, N'Một vật có khối lượng 14 kg, thể tích 2 lít. Khối lượng riêng bằng bao nhiêu kg/m³?', N'7000', N'7001', N'6999', N'7002', 1),
('TIN', 1, N'Một bản tin dài 5 byte chứa bao nhiêu bit?', N'40', N'41', N'39', N'42', 1),
('TIN', 2, N'Trong C#, giá trị của phép chia nguyên 13 / 4 là bao nhiêu?', N'4', N'2', N'5', N'3', 8),
('TIN', 3, N'Mảng C# có 8 phần tử. Chỉ số của phần tử cuối là bao nhiêu?', N'6', N'9', N'7', N'8', 4),
('TIN', 4, N'Vòng lặp for (int i = 0; i < 6; i += 2) thực hiện thân vòng lặp bao nhiêu lần?', N'5', N'3', N'4', N'2', 2),
('TIN', 5, N'Mã nhị phân dài 3 bit có thể biểu diễn bao nhiêu tổ hợp khác nhau?', N'8', N'9', N'7', N'10', 1),
('TIN', 6, N'Bảng có 10 dòng, trong đó 3 dòng có điểm NULL. SELECT COUNT(Diem) trả về bao nhiêu?', N'8', N'6', N'9', N'7', 8),
('TIN', 7, N'Một tệp có kích thước 3 KiB. Chọn các biểu diễn đúng.', N'24576 bit', N'3072 bit', N'3072 byte', N'3000 byte', 5),
('TIN', 8, N'Một bảng có 3 dòng, bảng khác có 3 dòng. CROSS JOIN hai bảng trả về bao nhiêu dòng?', N'11', N'9', N'10', N'8', 2),
('TIN', 9, N'Đổi số nhị phân 1100 sang hệ thập phân.', N'12', N'13', N'11', N'14', 1),
('TIN', 10, N'Một bản tin dài 6 byte chứa bao nhiêu bit?', N'49', N'47', N'50', N'48', 8),
('TIN', 11, N'Trong C#, giá trị của phép chia nguyên 17 / 4 là bao nhiêu?', N'3', N'6', N'4', N'5', 4),
('TIN', 12, N'Mảng C# có 9 phần tử. Chỉ số của phần tử cuối là bao nhiêu?', N'10', N'8', N'9', N'7', 2),
('TIN', 13, N'Vòng lặp for (int i = 0; i < 8; i += 2) thực hiện thân vòng lặp bao nhiêu lần?', N'4', N'5', N'3', N'6', 1),
('TIN', 14, N'Mã nhị phân dài 4 bit có thể biểu diễn bao nhiêu tổ hợp khác nhau?', N'17', N'15', N'18', N'16', 8),
('TIN', 15, N'Bảng có 11 dòng, trong đó 4 dòng có điểm NULL. SELECT COUNT(Diem) trả về bao nhiêu?', N'6', N'9', N'7', N'8', 4),
('TIN', 16, N'Một tệp có kích thước 4 KiB. Chọn các biểu diễn đúng.', N'4096 bit', N'4096 byte', N'4000 byte', N'32768 bit', 10),
('TIN', 17, N'Một bảng có 4 dòng, bảng khác có 3 dòng. CROSS JOIN hai bảng trả về bao nhiêu dòng?', N'12', N'13', N'11', N'14', 1),
('TIN', 18, N'Đổi số nhị phân 1101 sang hệ thập phân.', N'14', N'12', N'15', N'13', 8),
('TIN', 19, N'Một bản tin dài 7 byte chứa bao nhiêu bit?', N'55', N'58', N'56', N'57', 4),
('TIN', 20, N'Trong C#, giá trị của phép chia nguyên 21 / 4 là bao nhiêu?', N'7', N'5', N'6', N'4', 2),
('TIN', 21, N'Mảng C# có 10 phần tử. Chỉ số của phần tử cuối là bao nhiêu?', N'9', N'10', N'8', N'11', 1),
('TIN', 22, N'Vòng lặp for (int i = 0; i < 10; i += 2) thực hiện thân vòng lặp bao nhiêu lần?', N'6', N'4', N'7', N'5', 8),
('TIN', 23, N'Mã nhị phân dài 5 bit có thể biểu diễn bao nhiêu tổ hợp khác nhau?', N'31', N'34', N'32', N'33', 4),
('TIN', 24, N'Bảng có 12 dòng, trong đó 5 dòng có điểm NULL. SELECT COUNT(Diem) trả về bao nhiêu?', N'9', N'7', N'8', N'6', 2),
('TIN', 25, N'Một tệp có kích thước 5 KiB. Chọn các biểu diễn đúng.', N'5120 byte', N'5000 byte', N'40960 bit', N'5120 bit', 5),
('TIN', 26, N'Một bảng có 5 dòng, bảng khác có 3 dòng. CROSS JOIN hai bảng trả về bao nhiêu dòng?', N'16', N'14', N'17', N'15', 8),
('TIN', 27, N'Đổi số nhị phân 1110 sang hệ thập phân.', N'13', N'16', N'14', N'15', 4),
('TIN', 28, N'Một bản tin dài 8 byte chứa bao nhiêu bit?', N'66', N'64', N'65', N'63', 2),
('TIN', 29, N'Trong C#, giá trị của phép chia nguyên 25 / 4 là bao nhiêu?', N'6', N'7', N'5', N'8', 1),
('TIN', 30, N'Mảng C# có 11 phần tử. Chỉ số của phần tử cuối là bao nhiêu?', N'11', N'9', N'12', N'10', 8),
('TIN', 31, N'Vòng lặp for (int i = 0; i < 12; i += 2) thực hiện thân vòng lặp bao nhiêu lần?', N'5', N'8', N'6', N'7', 4),
('TIN', 32, N'Mã nhị phân dài 6 bit có thể biểu diễn bao nhiêu tổ hợp khác nhau?', N'66', N'64', N'65', N'63', 2),
('TIN', 33, N'Bảng có 13 dòng, trong đó 6 dòng có điểm NULL. SELECT COUNT(Diem) trả về bao nhiêu?', N'7', N'8', N'6', N'9', 1),
('TIN', 34, N'Một tệp có kích thước 6 KiB. Chọn các biểu diễn đúng.', N'6000 byte', N'49152 bit', N'6144 bit', N'6144 byte', 10),
('TIN', 35, N'Một bảng có 6 dòng, bảng khác có 3 dòng. CROSS JOIN hai bảng trả về bao nhiêu dòng?', N'17', N'20', N'18', N'19', 4),
('TIN', 36, N'Đổi số nhị phân 1111 sang hệ thập phân.', N'17', N'15', N'16', N'14', 2),
('TIN', 37, N'Một bản tin dài 9 byte chứa bao nhiêu bit?', N'72', N'73', N'71', N'74', 1),
('TIN', 38, N'Trong C#, giá trị của phép chia nguyên 29 / 4 là bao nhiêu?', N'8', N'6', N'9', N'7', 8),
('TIN', 39, N'Mảng C# có 12 phần tử. Chỉ số của phần tử cuối là bao nhiêu?', N'10', N'13', N'11', N'12', 4),
('TIN', 40, N'Vòng lặp for (int i = 0; i < 14; i += 2) thực hiện thân vòng lặp bao nhiêu lần?', N'9', N'7', N'8', N'6', 2),
('TIN', 41, N'Mã nhị phân dài 7 bit có thể biểu diễn bao nhiêu tổ hợp khác nhau?', N'128', N'129', N'127', N'130', 1),
('TIN', 42, N'Bảng có 14 dòng, trong đó 7 dòng có điểm NULL. SELECT COUNT(Diem) trả về bao nhiêu?', N'8', N'6', N'9', N'7', 8),
('TIN', 43, N'Một tệp có kích thước 7 KiB. Chọn các biểu diễn đúng.', N'57344 bit', N'7168 bit', N'7168 byte', N'7000 byte', 5),
('TIN', 44, N'Một bảng có 7 dòng, bảng khác có 3 dòng. CROSS JOIN hai bảng trả về bao nhiêu dòng?', N'23', N'21', N'22', N'20', 2),
('TIN', 45, N'Đổi số nhị phân 10000 sang hệ thập phân.', N'16', N'17', N'15', N'18', 1);

    INSERT dbo.CauHoi (MaMonHoc, NoiDung) SELECT Mon, Cau FROM @NganHang;
    DECLARE @MaCau TABLE (Mon varchar(20), STT int, MaCauHoi int, PRIMARY KEY (Mon,STT));
    INSERT @MaCau
        SELECT n.Mon, n.STT, c.MaCauHoi FROM @NganHang n
        JOIN dbo.CauHoi c ON c.MaMonHoc=n.Mon AND c.NoiDung=n.Cau;
    INSERT dbo.DapAn (MaCauHoi, NoiDungDapAn, LaDapAnDung)
        SELECT c.MaCauHoi, d.NoiDung, IIF((n.DapAnDung & d.BitDung) <> 0,1,0)
        FROM @NganHang n JOIN @MaCau c ON c.Mon=n.Mon AND c.STT=n.STT
        CROSS APPLY (VALUES (1,n.A),(2,n.B),(4,n.C),(8,n.D)) d(BitDung,NoiDung)
        ORDER BY c.MaCauHoi,d.BitDung;

    -- Mỗi bài mẫu trả lời 40 câu. Các câu đầu được chọn đủ đáp án đúng,
    -- các câu còn lại chọn một đáp án sai. HS006 chưa thi, dùng thử sửa/xóa học sinh.
    DECLARE @BaiMau TABLE (HS varchar(20), Mon varchar(20), Ngay datetime, SoDung int, PRIMARY KEY (HS,Mon));
    INSERT @BaiMau VALUES
        ('HS001','TOAN','2026-12-01T08:00:00',32),('HS002','TOAN','2026-12-01T08:15:00',16),
        ('HS001','TIN','2026-12-02T08:00:00',36),('HS003','LY','2026-12-02T09:00:00',28),
        ('HS004','TIN','2026-12-03T08:00:00',20),('HS005','LY','2026-12-03T09:00:00',24);
    INSERT dbo.BaiThi (MaNguoiDung,MaMonHoc,NgayGioThi,DiemSo,LuotThi)
        SELECT HS,Mon,Ngay,SoDung*10.0/40,NEWID() FROM @BaiMau;
    ;WITH LuaChon AS (
        SELECT b.MaBaiThi, c.MaCauHoi, d.MaDapAn, d.LaDapAnDung, c.STT, s.SoDung,
               ROW_NUMBER() OVER (PARTITION BY b.MaBaiThi,c.MaCauHoi,d.LaDapAnDung ORDER BY d.MaDapAn) AS ThuTu
        FROM @BaiMau s JOIN dbo.BaiThi b ON b.MaNguoiDung=s.HS AND b.MaMonHoc=s.Mon AND b.NgayGioThi=s.Ngay
        JOIN @MaCau c ON c.Mon=s.Mon AND c.STT<=40
        JOIN dbo.DapAn d ON d.MaCauHoi=c.MaCauHoi
    )
    INSERT dbo.ChiTietBaiThi (MaBaiThi,MaCauHoi,MaDapAn)
        SELECT MaBaiThi,MaCauHoi,MaDapAn FROM LuaChon
        WHERE (STT<=SoDung AND LaDapAnDung=1) OR (STT>SoDung AND LaDapAnDung=0 AND ThuTu=1);

    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO
