USE BTL08_ThiTracNghiem;
GO
CREATE OR ALTER PROCEDURE dbo.sp_LayDanhSachLop
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT MaLop, TenLop FROM Lop;
END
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
CREATE OR ALTER PROCEDURE dbo.sp_ThongKeKetQua
    @MaMonHoc VARCHAR(20) = 'ALL',
    @MaLop VARCHAR(20) = 'ALL',
    @TuKhoa NVARCHAR(100) = N''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        n.MaNguoiDung,
        n.HoTen,
        ISNULL(l.TenLop, N'Chưa phân lớp') AS TenLop,
        m.TenMonHoc,
        b.NgayGioThi,
        b.DiemSo
    FROM BaiThi b
    INNER JOIN NguoiDung n ON b.MaNguoiDung = n.MaNguoiDung
    LEFT JOIN Lop l ON n.MaLop = l.MaLop
    INNER JOIN MonHoc m ON b.MaMonHoc = m.MaMonHoc
    WHERE (@MaMonHoc = 'ALL' OR b.MaMonHoc = @MaMonHoc)
      AND (@MaLop = 'ALL' OR n.MaLop = @MaLop)
      AND (
            @TuKhoa = N'' 
            OR n.MaNguoiDung LIKE '%' + @TuKhoa + '%' 
            OR n.HoTen LIKE N'%' + @TuKhoa + '%'
          )
    ORDER BY b.NgayGioThi DESC, b.MaBaiThi DESC;
END
GO
