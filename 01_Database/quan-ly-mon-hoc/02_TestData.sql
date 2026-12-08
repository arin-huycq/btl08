USE BTL08_ThiTracNghiem;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DELETE FROM dbo.MonHoc;
IF NOT EXISTS (SELECT 1 FROM dbo.MonHoc WITH (UPDLOCK, HOLDLOCK) WHERE MaMonHoc = 'MH_TRONG')
    INSERT dbo.MonHoc VALUES ('MH_TRONG', N'Môn thực hành', 10, 15);
IF NOT EXISTS (SELECT 1 FROM dbo.MonHoc WITH (UPDLOCK, HOLDLOCK) WHERE MaMonHoc = 'MH_TOAN')
    INSERT dbo.MonHoc VALUES ('MH_TOAN', N'Toán học', 10, 20);
IF NOT EXISTS (SELECT 1 FROM dbo.CauHoi WITH (UPDLOCK, HOLDLOCK)
               WHERE MaMonHoc = 'MH_TOAN' AND NoiDung = N'Số nào là số chẵn?')
BEGIN
    INSERT dbo.CauHoi (MaMonHoc, NoiDung) VALUES ('MH_TOAN', N'Số nào là số chẵn?');
    DECLARE @MaCauHoi int = CONVERT(int, SCOPE_IDENTITY());
    INSERT dbo.DapAn (MaCauHoi, NoiDungDapAn, LaDapAnDung)
    VALUES (@MaCauHoi, N'2', 1), (@MaCauHoi, N'3', 0), (@MaCauHoi, N'4', 1), (@MaCauHoi, N'5', 0);
END;
COMMIT;
GO
