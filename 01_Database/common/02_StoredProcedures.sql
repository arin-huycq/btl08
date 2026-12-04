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
