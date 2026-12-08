USE BTL08_ThiTracNghiem;
GO
CREATE OR ALTER PROCEDURE dbo.sp_KiemTraDangNhap @TaiKhoan VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaNguoiDung, HoTen, VaiTro, MatKhauSalt, MatKhauHash
    FROM dbo.NguoiDung
    WHERE MaNguoiDung = @TaiKhoan;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_LayDanhSachMonHoc
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaMonHoc, TenMonHoc, ISNULL(SoCauHoi, 10) AS SoCauHoi,
           ISNULL(ThoiGianPhut, 15) AS ThoiGianPhut
    FROM dbo.MonHoc
    ORDER BY TenMonHoc, MaMonHoc;
END;
GO
