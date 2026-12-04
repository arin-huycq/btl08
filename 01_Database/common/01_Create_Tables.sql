-- =========================================================
-- PHẦN 1: TẠO CƠ SỞ DỮ LIỆU VÀ CÁC BẢNG HỆ THỐNG
-- =========================================================
IF DB_ID(N'BTL08_ThiTracNghiem') IS NULL CREATE DATABASE BTL08_ThiTracNghiem;
GO
USE BTL08_ThiTracNghiem;
GO

-- 1. Bảng Lớp học
IF OBJECT_ID(N'dbo.Lop', N'U') IS NULL
CREATE TABLE dbo.Lop (
    MaLop VARCHAR(20) NOT NULL PRIMARY KEY,
    TenLop NVARCHAR(100) NOT NULL
);
GO

-- 2. Bảng Môn học
IF OBJECT_ID(N'dbo.MonHoc', N'U') IS NULL
CREATE TABLE dbo.MonHoc (
    MaMonHoc VARCHAR(20) PRIMARY KEY,
    TenMonHoc NVARCHAR(100) NOT NULL,
	SoCauHoi INT NULL,
	ThoiGianPhut INT NULL
);
GO

-- 3. Bảng Người dùng gộp chung (Giáo viên và Học sinh)
IF OBJECT_ID(N'dbo.NguoiDung', N'U') IS NULL
CREATE TABLE dbo.NguoiDung (
    MaNguoiDung VARCHAR(20) NOT NULL PRIMARY KEY, -- Mã đăng nhập (Mã GV hoặc Mã HS)
    MatKhauSalt BINARY(16) NOT NULL, MatKhauHash BINARY(32) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE NULL, -- Có thể NULL nếu là Giáo viên
    GioiTinh NVARCHAR(10) NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    VaiTro NVARCHAR(20) NOT NULL CHECK (VaiTro IN (N'GiaoVien', N'HocSinh')),
    MaLop VARCHAR(20) NULL, -- Khóa ngoại trỏ đến Lop (chỉ áp dụng với Học sinh)
    CONSTRAINT FK_NguoiDung_Lop FOREIGN KEY (MaLop) REFERENCES Lop(MaLop) ON DELETE SET NULL
);
GO

-- 4. Bảng Ngân hàng Câu hỏi
IF OBJECT_ID(N'dbo.CauHoi', N'U') IS NULL
CREATE TABLE dbo.CauHoi (
    MaCauHoi INT IDENTITY(1,1) PRIMARY KEY,
    NoiDung NVARCHAR(MAX) NOT NULL,
    MaMonHoc VARCHAR(20) NOT NULL,
    CONSTRAINT FK_CauHoi_MonHoc FOREIGN KEY (MaMonHoc) REFERENCES MonHoc(MaMonHoc) ON DELETE CASCADE
);
GO

-- 5. Bảng Phương án / Đáp án (Hỗ trợ câu hỏi có nhiều phương án đúng)
IF OBJECT_ID(N'dbo.DapAn', N'U') IS NULL
CREATE TABLE dbo.DapAn (
    MaDapAn INT IDENTITY(1,1) PRIMARY KEY,
    MaCauHoi INT NOT NULL,
    NoiDungDapAn NVARCHAR(MAX) NOT NULL,
    LaDapAnDung BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_DapAn_CauHoi FOREIGN KEY (MaCauHoi) REFERENCES CauHoi(MaCauHoi) ON DELETE CASCADE
);
GO

-- 6. Bảng Bài thi (Lưu thông tin lượt thi của Học sinh)
IF OBJECT_ID(N'dbo.BaiThi', N'U') IS NULL
CREATE TABLE dbo.BaiThi (
    MaBaiThi INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung VARCHAR(20) NOT NULL, -- Mã học sinh làm bài
    NgayGioThi DATETIME DEFAULT GETDATE() NOT NULL,
    DiemSo FLOAT NULL,
	MaMonHoc VARCHAR(20) NULL,
    CONSTRAINT FK_BaiThi_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung) ON DELETE CASCADE
);
GO

-- 7. Bảng Chi tiết Bài thi (Lưu các phương án học sinh chọn cho từng câu)
IF OBJECT_ID(N'dbo.ChiTietBaiThi', N'U') IS NULL
CREATE TABLE dbo.ChiTietBaiThi (
    MaBaiThi INT NOT NULL,
    MaCauHoi INT NOT NULL,
    MaDapAn INT NOT NULL,
    PRIMARY KEY (MaBaiThi, MaCauHoi, MaDapAn),
    CONSTRAINT FK_ChiTiet_BaiThi FOREIGN KEY (MaBaiThi) REFERENCES BaiThi(MaBaiThi) ON DELETE CASCADE,
    CONSTRAINT FK_ChiTiet_CauHoi FOREIGN KEY (MaCauHoi) REFERENCES CauHoi(MaCauHoi),
    CONSTRAINT FK_ChiTiet_DapAn FOREIGN KEY (MaDapAn) REFERENCES DapAn(MaDapAn)
);
GO
