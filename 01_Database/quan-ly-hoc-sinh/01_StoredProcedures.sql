USE BTL08_ThiTracNghiem;
GO
CREATE OR ALTER PROCEDURE dbo.sp_LayDanhSachLop
AS
    SELECT MaLop, TenLop FROM dbo.Lop ORDER BY TenLop, MaLop;
GO
CREATE OR ALTER PROCEDURE dbo.sp_TimKiemHocSinh
    @MaLop varchar(20) = 'ALL', @TuKhoa nvarchar(100) = N''
AS
    SELECT MaNguoiDung, HoTen, NgaySinh, GioiTinh, MaLop
    FROM dbo.NguoiDung
    WHERE VaiTro = N'HocSinh' AND (@MaLop = 'ALL' OR MaLop = @MaLop)
      AND (@TuKhoa = N'' OR CHARINDEX(@TuKhoa, MaNguoiDung) > 0 OR CHARINDEX(@TuKhoa, HoTen) > 0)
    ORDER BY MaNguoiDung;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ThemHocSinh
    @MaNguoiDung varchar(20), @HoTen nvarchar(100), @MatKhauSalt binary(16), @MatKhauHash binary(32),
    @NgaySinh date, @GioiTinh nvarchar(10), @MaLop varchar(20)
AS
BEGIN
    BEGIN TRY
        INSERT dbo.NguoiDung (MaNguoiDung, HoTen, MatKhauSalt, MatKhauHash, NgaySinh, GioiTinh, MaLop, VaiTro)
        VALUES (@MaNguoiDung, @HoTen, @MatKhauSalt, @MatKhauHash, @NgaySinh, @GioiTinh, @MaLop, N'HocSinh');
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2601, 2627)
            THROW 50001, N'Mã học sinh đã tồn tại trong hệ thống.', 1;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SuaHocSinh
    @MaNguoiDung varchar(20), @HoTen nvarchar(100), @MatKhauSalt binary(16), @MatKhauHash binary(32),
    @NgaySinh date, @GioiTinh nvarchar(10), @MaLop varchar(20)
AS
BEGIN
    SET NOCOUNT OFF;
    UPDATE dbo.NguoiDung
    SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, MaLop = @MaLop,
        MatKhauSalt = COALESCE(@MatKhauSalt, MatKhauSalt), MatKhauHash = COALESCE(@MatKhauHash, MatKhauHash)
    WHERE MaNguoiDung = @MaNguoiDung AND VaiTro = N'HocSinh';
    IF @@ROWCOUNT = 0 THROW 50002, N'Không tìm thấy học sinh cần sửa.', 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_XoaHocSinh @MaNguoiDung varchar(20)
AS
BEGIN
    SET NOCOUNT OFF;
    DELETE FROM dbo.NguoiDung
    WHERE MaNguoiDung = @MaNguoiDung AND VaiTro = N'HocSinh'
      AND NOT EXISTS (SELECT 1 FROM dbo.BaiThi WITH (UPDLOCK, HOLDLOCK) WHERE MaNguoiDung = @MaNguoiDung);
    IF @@ROWCOUNT = 0 THROW 50003, N'Học sinh không tồn tại hoặc đã có lịch sử làm bài thi.', 1;
END;
GO
