USE BTL08_ThiTracNghiem;
GO
CREATE OR ALTER PROCEDURE dbo.sp_TimKiemMonHoc @TuKhoa nvarchar(100) = N''
AS
    SELECT MaMonHoc, TenMonHoc, ISNULL(SoCauHoi, 10) AS SoCauHoi,
           ISNULL(ThoiGianPhut, 15) AS ThoiGianPhut
    FROM dbo.MonHoc
    WHERE @TuKhoa = N'' OR CHARINDEX(@TuKhoa, MaMonHoc) > 0 OR CHARINDEX(@TuKhoa, TenMonHoc) > 0
    ORDER BY MaMonHoc;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ThemMonHoc
    @MaMonHoc varchar(20), @TenMonHoc nvarchar(100), @SoCauHoi int, @ThoiGianPhut int
AS
BEGIN
    BEGIN TRY
        INSERT dbo.MonHoc (MaMonHoc, TenMonHoc, SoCauHoi, ThoiGianPhut)
        VALUES (@MaMonHoc, @TenMonHoc, @SoCauHoi, @ThoiGianPhut);
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2601, 2627) THROW 50101, N'Mã môn học đã tồn tại.', 1;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SuaMonHoc
    @MaMonHoc varchar(20), @TenMonHoc nvarchar(100), @SoCauHoi int, @ThoiGianPhut int
AS
BEGIN
    SET NOCOUNT OFF;
    UPDATE dbo.MonHoc SET TenMonHoc = @TenMonHoc, SoCauHoi = @SoCauHoi, ThoiGianPhut = @ThoiGianPhut
    WHERE MaMonHoc = @MaMonHoc;
    IF @@ROWCOUNT = 0 THROW 50102, N'Không tìm thấy môn học cần sửa.', 1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_XoaMonHoc @MaMonHoc varchar(20)
AS
BEGIN
    SET NOCOUNT OFF;
    DELETE FROM dbo.MonHoc WHERE MaMonHoc = @MaMonHoc
      AND NOT EXISTS (SELECT 1 FROM dbo.CauHoi WITH (UPDLOCK, HOLDLOCK) WHERE MaMonHoc = @MaMonHoc)
      AND NOT EXISTS (SELECT 1 FROM dbo.BaiThi WITH (UPDLOCK, HOLDLOCK) WHERE MaMonHoc = @MaMonHoc);
    IF @@ROWCOUNT = 0 THROW 50103, N'Môn không tồn tại hoặc đã có câu hỏi, bài thi nên không thể xóa.', 1;
END;
GO
