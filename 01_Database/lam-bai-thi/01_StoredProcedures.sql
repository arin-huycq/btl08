USE BTL08_ThiTracNghiem;
GO
IF COL_LENGTH('dbo.BaiThi','LuotThi') IS NULL
    ALTER TABLE dbo.BaiThi ADD LuotThi uniqueidentifier NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.BaiThi') AND name = 'UX_BaiThi_LuotThi')
    CREATE UNIQUE INDEX UX_BaiThi_LuotThi ON dbo.BaiThi(LuotThi) WHERE LuotThi IS NOT NULL;
GO
IF TYPE_ID(N'dbo.LuaChonThi') IS NULL
    EXEC(N'CREATE TYPE dbo.LuaChonThi AS TABLE (MaCauHoi int NOT NULL, MaDapAn int NOT NULL, PRIMARY KEY (MaCauHoi,MaDapAn))');
GO
CREATE OR ALTER PROCEDURE dbo.sp_SinhDeThiNgauNhien @MaMonHoc varchar(20), @SoCauHoi int
AS
BEGIN
    SET NOCOUNT ON;
    IF @SoCauHoi IS NULL OR @SoCauHoi < 1 THROW 50401, N'Số câu thi không hợp lệ.', 1;
    ;WITH De AS (
        SELECT TOP (@SoCauHoi) c.MaCauHoi, c.NoiDung, NEWID() AS ThuTu
        FROM dbo.CauHoi c
        WHERE c.MaMonHoc = @MaMonHoc AND EXISTS (
            SELECT 1 FROM dbo.DapAn d WHERE d.MaCauHoi = c.MaCauHoi
            GROUP BY d.MaCauHoi HAVING COUNT(*) >= 2 AND MAX(CONVERT(int,d.LaDapAnDung)) = 1
        )
        ORDER BY ThuTu
    )
    SELECT c.MaCauHoi, c.NoiDung AS NoiDungCauHoi, d.MaDapAn, d.NoiDungDapAn, d.LaDapAnDung
    FROM De c JOIN dbo.DapAn d ON d.MaCauHoi = c.MaCauHoi
    ORDER BY c.ThuTu, c.MaCauHoi, d.MaDapAn;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_LuuBaiThi
    @LuotThi uniqueidentifier, @MaNguoiDung varchar(20), @MaMonHoc varchar(20),
    @DiemSo float, @LuaChon dbo.LuaChonThi READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    IF NOT EXISTS (SELECT 1 FROM dbo.BaiThi WITH (UPDLOCK,HOLDLOCK) WHERE LuotThi = @LuotThi)
    BEGIN
        INSERT dbo.BaiThi (LuotThi, MaNguoiDung, MaMonHoc, DiemSo)
        VALUES (@LuotThi, @MaNguoiDung, @MaMonHoc, @DiemSo);
        DECLARE @MaBaiThi int = CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.ChiTietBaiThi (MaBaiThi, MaCauHoi, MaDapAn)
        SELECT @MaBaiThi, MaCauHoi, MaDapAn FROM @LuaChon;
    END;
    COMMIT;
END;
GO
