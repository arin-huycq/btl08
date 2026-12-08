USE BTL08_ThiTracNghiem;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT dbo.Lop (MaLop, TenLop)
SELECT s.MaLop, s.TenLop
FROM (VALUES ('BC_A', N'Lớp báo cáo A'), ('BC_B', N'Lớp báo cáo B')) s(MaLop, TenLop)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Lop WITH (UPDLOCK, HOLDLOCK) WHERE MaLop = s.MaLop);

INSERT dbo.MonHoc (MaMonHoc, TenMonHoc, SoCauHoi, ThoiGianPhut)
SELECT s.MaMonHoc, s.TenMonHoc, 10, 15
FROM (VALUES ('BC_TOAN', N'Toán (báo cáo)'), ('BC_TIN', N'Tin học (báo cáo)')) s(MaMonHoc, TenMonHoc)
WHERE NOT EXISTS (SELECT 1 FROM dbo.MonHoc WITH (UPDLOCK, HOLDLOCK) WHERE MaMonHoc = s.MaMonHoc);

-- Học sinh phục vụ bộ lọc. Dùng tài khoản giáo viên từ script chung để xem báo cáo.
INSERT dbo.NguoiDung (MaNguoiDung, HoTen, VaiTro, MaLop, MatKhauSalt, MatKhauHash)
SELECT s.MaHS, s.HoTen, N'HocSinh', s.MaLop, CRYPT_GEN_RANDOM(16), CRYPT_GEN_RANDOM(32)
FROM (VALUES ('BC_HS01', N'Nguyễn Minh An', 'BC_A'),
             ('BC_HS02', N'Trần Ngọc Hà', 'BC_A'),
             ('BC_HS03', N'Lê Gia Bảo', 'BC_B')) s(MaHS, HoTen, MaLop)
WHERE NOT EXISTS (SELECT 1 FROM dbo.NguoiDung WITH (UPDLOCK, HOLDLOCK) WHERE MaNguoiDung = s.MaHS);

INSERT dbo.BaiThi (MaNguoiDung, MaMonHoc, NgayGioThi, DiemSo)
SELECT s.MaHS, s.MaMonHoc, s.NgayGioThi, s.DiemSo
FROM (VALUES ('BC_HS01','BC_TOAN',CONVERT(datetime,'2026-12-01T08:00:00'),8),
             ('BC_HS02','BC_TOAN',CONVERT(datetime,'2026-12-01T08:30:00'),4),
             ('BC_HS01','BC_TIN', CONVERT(datetime,'2026-12-02T08:00:00'),9),
             ('BC_HS03','BC_TIN', CONVERT(datetime,'2026-12-02T08:30:00'),5)) s(MaHS, MaMonHoc, NgayGioThi, DiemSo)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.BaiThi WITH (UPDLOCK, HOLDLOCK)
    WHERE MaNguoiDung = s.MaHS AND MaMonHoc = s.MaMonHoc AND NgayGioThi = s.NgayGioThi
);
COMMIT;
GO
