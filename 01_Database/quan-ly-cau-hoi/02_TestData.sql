USE BTL08_ThiTracNghiem;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF NOT EXISTS (SELECT 1 FROM dbo.MonHoc WITH (UPDLOCK,HOLDLOCK) WHERE MaMonHoc='CH_TOAN')
    INSERT dbo.MonHoc (MaMonHoc, TenMonHoc, SoCauHoi, ThoiGianPhut) VALUES ('CH_TOAN', N'Toán đại số', 10, 15);
IF NOT EXISTS (SELECT 1 FROM dbo.MonHoc WITH (UPDLOCK,HOLDLOCK) WHERE MaMonHoc='CH_TIN')
    INSERT dbo.MonHoc (MaMonHoc, TenMonHoc, SoCauHoi, ThoiGianPhut) VALUES ('CH_TIN', N'Tin học cơ sở', 10, 15);
IF NOT EXISTS (SELECT 1 FROM dbo.CauHoi WITH (UPDLOCK,HOLDLOCK) WHERE MaMonHoc='CH_TOAN' AND NoiDung=N'Chọn các số nguyên tố.')
    EXEC dbo.sp_ThemCauHoiVoi4DapAn N'Chọn các số nguyên tố.', 'CH_TOAN', N'2',1, N'4',0, N'5',1, N'9',0;
IF NOT EXISTS (SELECT 1 FROM dbo.CauHoi WITH (UPDLOCK,HOLDLOCK) WHERE MaMonHoc='CH_TIN' AND NoiDung=N'Đơn vị nào bằng 8 bit?')
    EXEC dbo.sp_ThemCauHoiVoi4DapAn N'Đơn vị nào bằng 8 bit?', 'CH_TIN', N'Byte',1, N'Kilobyte',0, N'Megabyte',0, N'Gigabyte',0;
COMMIT;
GO
