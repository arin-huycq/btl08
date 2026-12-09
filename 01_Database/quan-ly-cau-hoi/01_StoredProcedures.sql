USE BTL08_ThiTracNghiem;
GO
CREATE OR ALTER PROCEDURE dbo.sp_LayDanhSachMonHoc
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        MaMonHoc, 
        TenMonHoc, 
        ISNULL(SoCauHoi, 10) AS SoCauHoi, 
        ISNULL(ThoiGianPhut, 15) AS ThoiGianPhut
    FROM MonHoc 
    ORDER BY TenMonHoc ASC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_ThemCauHoiVoi4DapAn
    @NoiDung NVARCHAR(MAX),
    @MaMonHoc VARCHAR(20),
    @DapAnA NVARCHAR(MAX), @DungA BIT,
    @DapAnB NVARCHAR(MAX), @DungB BIT,
    @DapAnC NVARCHAR(MAX), @DungC BIT,
    @DapAnD NVARCHAR(MAX), @DungD BIT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Thêm câu hỏi vào bảng CauHoi (SQL Server tự sinh MaCauHoi kiểu INT)
        INSERT INTO CauHoi (NoiDung, MaMonHoc)
        VALUES (@NoiDung, @MaMonHoc);

        -- 2. Lấy MaCauHoi vừa tự động sinh ra trong phiên làm việc này
        DECLARE @MaCauHoiVuaTao INT = SCOPE_IDENTITY();

        -- 3. Thêm 4 phương án vào bảng DapAn dựa theo MaCauHoi vừa lấy
        INSERT INTO DapAn (MaCauHoi, NoiDungDapAn, LaDapAnDung) VALUES
        (@MaCauHoiVuaTao, @DapAnA, @DungA),
        (@MaCauHoiVuaTao, @DapAnB, @DungB),
        (@MaCauHoiVuaTao, @DapAnC, @DungC),
        (@MaCauHoiVuaTao, @DapAnD, @DungD);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_SuaCauHoiVoi4DapAn
    @MaCauHoi INT,
    @NoiDung NVARCHAR(MAX),
    @MaMonHoc VARCHAR(20),
    @DapAnA NVARCHAR(MAX), @DungA BIT,
    @DapAnB NVARCHAR(MAX), @DungB BIT,
    @DapAnC NVARCHAR(MAX), @DungC BIT,
    @DapAnD NVARCHAR(MAX), @DungD BIT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra sự tồn tại của câu hỏi
    IF NOT EXISTS (SELECT 1 FROM CauHoi WHERE MaCauHoi = @MaCauHoi)
    BEGIN
        RAISERROR(N'Không tìm thấy câu hỏi có mã %d!', 16, 1, @MaCauHoi);
        RETURN;
    END

    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Cập nhật bảng CauHoi
        UPDATE CauHoi
        SET NoiDung = @NoiDung,
            MaMonHoc = @MaMonHoc
        WHERE MaCauHoi = @MaCauHoi;

        -- 2. Xóa các đáp án cũ và chèn lại 4 đáp án mới
        DELETE FROM DapAn WHERE MaCauHoi = @MaCauHoi;

        INSERT INTO DapAn (MaCauHoi, NoiDungDapAn, LaDapAnDung) VALUES
        (@MaCauHoi, @DapAnA, @DungA),
        (@MaCauHoi, @DapAnB, @DungB),
        (@MaCauHoi, @DapAnC, @DungC),
        (@MaCauHoi, @DapAnD, @DungD);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_XoaCauHoi
    @MaCauHoi INT
AS
BEGIN
    -- Bỏ dòng SET NOCOUNT ON để SQL Server trả về số dòng thực sự bị xóa
    -- SET NOCOUNT ON;

    -- 1. Kiểm tra sự tồn tại của câu hỏi
    IF NOT EXISTS (SELECT 1 FROM CauHoi WHERE MaCauHoi = @MaCauHoi)
    BEGIN
        RAISERROR(N'Không tìm thấy câu hỏi cần xóa trong hệ thống!', 16, 1);
        RETURN;
    END

    -- 2. Kiểm tra ràng buộc: Nếu câu hỏi đã nằm trong bài thi của học sinh thì không được xóa
    IF EXISTS (SELECT 1 FROM ChiTietBaiThi WHERE MaCauHoi = @MaCauHoi)
    BEGIN
        RAISERROR(N'Câu hỏi (ID: %d) đã có trong lịch sử thi của học sinh, không thể xóa!', 16, 1, @MaCauHoi);
        RETURN;
    END

    -- 3. Thực hiện xóa (Bảng DapAn tự động xóa theo nhờ khóa ngoại CASCADE)
    DELETE FROM CauHoi WHERE MaCauHoi = @MaCauHoi;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_LayChiTietDapAnTheoCauHoi
    @MaCauHoi INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        MaDapAn,
        NoiDungDapAn,
        LaDapAnDung
    FROM DapAn
    WHERE MaCauHoi = @MaCauHoi
    ORDER BY MaDapAn ASC;
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_TimKiemCauHoi
    @MaMonHoc VARCHAR(20) = 'ALL',
    @TuKhoa NVARCHAR(100) = N''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.MaCauHoi,
        c.NoiDung,
        m.TenMonHoc,
        c.MaMonHoc,
        (SELECT COUNT(*) 
         FROM DapAn d 
         WHERE d.MaCauHoi = c.MaCauHoi AND d.LaDapAnDung = 1) AS SoDapAnDung
    FROM CauHoi c
    INNER JOIN MonHoc m ON c.MaMonHoc = m.MaMonHoc
    WHERE (@MaMonHoc = 'ALL' OR c.MaMonHoc = @MaMonHoc)
      AND (
            @TuKhoa = N'' 
            OR CAST(c.MaCauHoi AS VARCHAR(20)) LIKE '%' + @TuKhoa + '%' 
            OR c.NoiDung LIKE N'%' + @TuKhoa + '%'
            OR m.TenMonHoc LIKE N'%' + @TuKhoa + '%'
          )
    ORDER BY c.MaCauHoi ASC;
END
GO
