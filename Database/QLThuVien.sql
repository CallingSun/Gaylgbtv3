-- Tạo CSDL
USE master;
GO
IF DB_ID(N'QLThuVien_De05') IS NOT NULL
BEGIN
    ALTER DATABASE QLThuVien_De05 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLThuVien_De05;
END
GO
CREATE DATABASE QLThuVien_De05;
GO
USE QLThuVien_De05;
GO

-- Tạo bảng

CREATE TABLE TheLoai (
    MaTL      VARCHAR(10)   NOT NULL PRIMARY KEY,
    TenTL     NVARCHAR(80)  NOT NULL UNIQUE,
    HoatDong  BIT           NOT NULL DEFAULT 1
);

CREATE TABLE DauSach (
    MaDauSach VARCHAR(15)   NOT NULL PRIMARY KEY,
    TenSach   NVARCHAR(200) NOT NULL,
    MaTL      VARCHAR(10)   NOT NULL REFERENCES TheLoai(MaTL),
    TacGia    NVARCHAR(150) NULL,
    NhaXB     NVARCHAR(150) NULL,
    NamXB     INT           NOT NULL,
    HoatDong  BIT           NOT NULL DEFAULT 1
);

CREATE TABLE BanSao (
    MaBanSao  VARCHAR(40)   NOT NULL PRIMARY KEY,
    MaDauSach VARCHAR(15)   NOT NULL REFERENCES DauSach(MaDauSach),
    TrangThai NVARCHAR(20)  NOT NULL DEFAULT N'Sẵn sàng',
    CONSTRAINT CK_BanSao_TrangThai
        CHECK (TrangThai IN (N'Sẵn sàng', N'Đang mượn', N'Hỏng', N'Mất', N'Ngừng lưu hành'))
);

CREATE TABLE DocGia (
    MaDG      VARCHAR(15)   NOT NULL PRIMARY KEY,
    HoTen     NVARCHAR(100) NOT NULL,
    NgaySinh  DATE          NOT NULL,
    GioiTinh  NVARCHAR(10)  NOT NULL,
    DiaChi    NVARCHAR(250) NULL,
    DienThoai VARCHAR(15)   NULL,
    Email     VARCHAR(150)  NULL,
    HanThe    DATE          NOT NULL,
    HoatDong  BIT           NOT NULL DEFAULT 1
);

CREATE TABLE MucPhat (
    MaMuc       INT IDENTITY(1,1) PRIMARY KEY,
    NgayApDung  DATE          NOT NULL UNIQUE,
    PhatTreNgay INT           NOT NULL CHECK (PhatTreNgay > 0),
    PhiHong     INT           NOT NULL CHECK (PhiHong > 0),
    PhiMat      INT           NOT NULL CHECK (PhiMat > 0),
    HoatDong    BIT           NOT NULL DEFAULT 1
);

CREATE TABLE NhanVien (
    MaNV      VARCHAR(15)   NOT NULL PRIMARY KEY,
    HoTen     NVARCHAR(100) NOT NULL,
    DienThoai VARCHAR(15)   NULL,
    Email     VARCHAR(150)  NULL,
    HoatDong  BIT           NOT NULL DEFAULT 1
);

CREATE TABLE VaiTro (
    MaVT  VARCHAR(15)  NOT NULL PRIMARY KEY,
    TenVT NVARCHAR(60) NOT NULL
);

CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50)  NOT NULL PRIMARY KEY,
    MatKhau     VARCHAR(64)  NOT NULL,
    MaNV        VARCHAR(15)  NOT NULL UNIQUE REFERENCES NhanVien(MaNV),
    MaVT        VARCHAR(15)  NOT NULL REFERENCES VaiTro(MaVT),
    HoatDong    BIT          NOT NULL DEFAULT 1
);

CREATE TABLE PhieuMuon (
    MaPM     INT IDENTITY(1,1) PRIMARY KEY,
    MaDG     VARCHAR(15) NOT NULL REFERENCES DocGia(MaDG),
    MaNV     VARCHAR(15) NOT NULL REFERENCES NhanVien(MaNV),
    NgayMuon DATE        NOT NULL,
    MaMuc    INT         NOT NULL REFERENCES MucPhat(MaMuc)
);

CREATE TABLE ChiTietMuon (
    MaCT        INT IDENTITY(1,1) PRIMARY KEY,
    MaPM        INT         NOT NULL REFERENCES PhieuMuon(MaPM),
    MaBanSao    VARCHAR(40) NOT NULL REFERENCES BanSao(MaBanSao),
    HanTra      DATE        NOT NULL,
    SoLanGiaHan INT         NOT NULL DEFAULT 0 CHECK (SoLanGiaHan BETWEEN 0 AND 2),
    DaTra       BIT         NOT NULL DEFAULT 0
);
CREATE UNIQUE INDEX UX_BanSaoDangMuon ON ChiTietMuon(MaBanSao) WHERE DaTra = 0;

CREATE TABLE GiaHan (
    MaGH       INT IDENTITY(1,1) PRIMARY KEY,
    MaCT       INT         NOT NULL REFERENCES ChiTietMuon(MaCT),
    NgayGiaHan DATE        NOT NULL,
    HanCu      DATE        NOT NULL,
    HanMoi     DATE        NOT NULL,
    MaNV       VARCHAR(15) NOT NULL REFERENCES NhanVien(MaNV),
    CHECK (HanMoi > HanCu)
);

CREATE TABLE PhieuTra (
    MaPT    INT IDENTITY(1,1) PRIMARY KEY,
    MaPM    INT         NOT NULL REFERENCES PhieuMuon(MaPM),
    MaNV    VARCHAR(15) NOT NULL REFERENCES NhanVien(MaNV),
    NgayTra DATE        NOT NULL
);

CREATE TABLE ChiTietTra (
    MaCT      INT          NOT NULL PRIMARY KEY REFERENCES ChiTietMuon(MaCT),
    MaPT      INT          NOT NULL REFERENCES PhieuTra(MaPT),
    TinhTrang NVARCHAR(20) NOT NULL CHECK (TinhTrang IN (N'Nguyên vẹn', N'Hỏng', N'Mất')),
    SoNgayTre INT          NOT NULL DEFAULT 0
);

CREATE TABLE TienPhat (
    MaCT          INT         NOT NULL PRIMARY KEY REFERENCES ChiTietTra(MaCT),
    TienTre       INT         NOT NULL DEFAULT 0,
    TienBoiThuong INT         NOT NULL DEFAULT 0,
    TongTien      INT         NOT NULL,
    DaThu         BIT         NOT NULL DEFAULT 0,
    NgayThu       DATE        NULL,
    MaNVThu       VARCHAR(15) NULL REFERENCES NhanVien(MaNV)
);
GO

-- Dữ liệu mẫu (mật khẩu các tài khoản: 123456)
INSERT INTO VaiTro VALUES
('ADMIN',   N'Quản trị viên'),
('THUTHU',  N'Thủ thư'),
('BOSUNG',  N'Nhân viên bổ sung sách'),
('THONGKE', N'Cán bộ thống kê');

INSERT INTO NhanVien(MaNV, HoTen, DienThoai, Email, HoatDong) VALUES
('NV01', N'Nguyễn Minh Châu', '0912000001', 'chau.nm@thuvien.vn', 1),
('NV02', N'Trần Thu Trang',   '0912000002', 'trang.tt@thuvien.vn', 1),
('NV03', N'Lê Hoàng Anh',     '0912000003', 'anh.lh@thuvien.vn', 1),
('NV04', N'Phạm Khánh Linh',  '0912000004', 'linh.pk@thuvien.vn', 1),
('NV05', N'Đỗ Quang Huy',     '0912000005', 'huy.dq@thuvien.vn', 0);

INSERT INTO TaiKhoan(TenDangNhap, MatKhau, MaNV, MaVT) VALUES
('admin',   '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'NV01', 'ADMIN'),
('thuthu',  '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'NV02', 'THUTHU'),
('bosung',  '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'NV03', 'BOSUNG'),
('thongke', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'NV04', 'THONGKE');

INSERT INTO TheLoai(MaTL, TenTL, HoatDong) VALUES
('TL01', N'Văn học', 1), ('TL02', N'Kinh tế - Tài chính', 1), ('TL03', N'Công nghệ thông tin', 1),
('TL04', N'Kỹ năng sống', 1), ('TL05', N'Ngoại ngữ', 1), ('TL06', N'Truyện tranh', 0);

INSERT INTO MucPhat(NgayApDung, PhatTreNgay, PhiHong, PhiMat, HoatDong) VALUES
('2025-01-01', 3000, 30000, 100000, 1),
('2024-01-01', 2000, 20000, 80000, 0);

INSERT INTO DocGia(MaDG, HoTen, NgaySinh, GioiTinh, DiaChi, DienThoai, Email, HanThe, HoatDong) VALUES
('DG01', N'Nguyễn Minh An',   '2004-01-10', N'Nam', N'Đống Đa, Hà Nội',      '0987000001', 'an.nm@gmail.com',   DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 1),
('DG02', N'Trần Thu Hà',      '2005-05-12', N'Nữ',  N'Cầu Giấy, Hà Nội',     '0987000002', 'ha.tt@gmail.com',   DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 1),
('DG03', N'Lê Văn Bình',      '2003-09-20', N'Nam', N'Thanh Xuân, Hà Nội',   NULL,         NULL,                DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 1),
('DG04', N'Phạm Ngọc Mai',    '2004-12-02', N'Nữ',  N'Hai Bà Trưng, Hà Nội', '0987000004', 'mai.pn@gmail.com',  DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 1),
('DG05', N'Hoàng Đức Long',   '2002-03-15', N'Nam', N'Hoàng Mai, Hà Nội',    '0987000005', 'long.hd@gmail.com', DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 1),
('DG06', N'Vũ Thị Lan',       '2005-07-08', N'Nữ',  N'Long Biên, Hà Nội',    '0987000006', 'lan.vt@gmail.com',  DATEADD(MONTH, 8, CAST(GETDATE() AS DATE)), 1),
('DG07', N'Đặng Quốc Tuấn',   '2003-11-25', N'Nam', N'Hà Đông, Hà Nội',      '0987000007', NULL,                DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 0),
('DG08', N'Bùi Khánh Vy',     '2004-04-30', N'Nữ',  N'Tây Hồ, Hà Nội',       '0987000008', 'vy.bk@gmail.com',   DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 1);

INSERT INTO DauSach(MaDauSach, TenSach, MaTL, TacGia, NhaXB, NamXB, HoatDong) VALUES
('DS01', N'Nhà Giả Kim', 'TL01', N'Paulo Coelho', N'NXB Hội Nhà Văn', 2020, 1),
('DS02', N'Kinh tế học cơ bản', 'TL02', N'Thomas Sowell', N'NXB Trẻ', 2023, 1),
('DS03', N'Lập trình C# căn bản', 'TL03', N'Nhiều tác giả', N'NXB Giáo dục', 2024, 1),
('DS04', N'Đắc nhân tâm', 'TL04', N'Dale Carnegie', N'NXB Tổng hợp TP.HCM', 2021, 1),
('DS05', N'Cơ sở dữ liệu SQL Server', 'TL03', N'Nhiều tác giả', N'NXB Bách khoa', 2022, 1),
('DS06', N'Tôi thấy hoa vàng trên cỏ xanh', 'TL01', N'Nguyễn Nhật Ánh', N'NXB Trẻ', 2018, 1),
('DS07', N'Số đỏ', 'TL01', N'Vũ Trọng Phụng', N'NXB Văn học', 2016, 1),
('DS08', N'Nguyên lý kế toán', 'TL02', N'Học viện Ngân hàng', N'NXB Tài chính', 2023, 1),
('DS09', N'Tài chính doanh nghiệp', 'TL02', N'Học viện Ngân hàng', N'NXB Tài chính', 2022, 1),
('DS10', N'Cấu trúc dữ liệu và giải thuật', 'TL03', N'Đỗ Xuân Lôi', N'NXB ĐHQG Hà Nội', 2019, 1),
('DS11', N'English Grammar in Use', 'TL05', N'Raymond Murphy', N'Cambridge University Press', 2019, 1),
('DS12', N'Tuổi trẻ đáng giá bao nhiêu', 'TL04', N'Rosie Nguyễn', N'NXB Hội Nhà Văn', 2018, 1),
('DS13', N'Tin học văn phòng 2010', 'TL03', N'Nhiều tác giả', N'NXB Thống kê', 2011, 0);

INSERT INTO BanSao(MaBanSao, MaDauSach, TrangThai) VALUES
('SK_NhaGiaKim_01', 'DS01', N'Sẵn sàng'),
('SK_NhaGiaKim_02', 'DS01', N'Đang mượn'),
('SK_NhaGiaKim_03', 'DS01', N'Sẵn sàng'),
('SK_KinhTe_01', 'DS02', N'Đang mượn'),
('SK_KinhTe_02', 'DS02', N'Sẵn sàng'),
('SK_CSharp_01', 'DS03', N'Sẵn sàng'),
('SK_CSharp_02', 'DS03', N'Sẵn sàng'),
('SK_CSharp_03', 'DS03', N'Sẵn sàng'),
('SK_DacNhanTam_01', 'DS04', N'Sẵn sàng'),
('SK_DacNhanTam_02', 'DS04', N'Mất'),
('SK_DacNhanTam_03', 'DS04', N'Sẵn sàng'),
('SK_SQL_01', 'DS05', N'Sẵn sàng'),
('SK_SQL_02', 'DS05', N'Đang mượn'),
('SK_HoaVang_01', 'DS06', N'Sẵn sàng'),
('SK_HoaVang_02', 'DS06', N'Sẵn sàng'),
('SK_SoDo_01', 'DS07', N'Sẵn sàng'),
('SK_SoDo_02', 'DS07', N'Hỏng'),
('SK_KeToan_01', 'DS08', N'Sẵn sàng'),
('SK_KeToan_02', 'DS08', N'Sẵn sàng'),
('SK_TaiChinh_01', 'DS09', N'Sẵn sàng'),
('SK_TaiChinh_02', 'DS09', N'Sẵn sàng'),
('SK_CTDL_01', 'DS10', N'Sẵn sàng'),
('SK_CTDL_02', 'DS10', N'Đang mượn'),
('SK_Grammar_01', 'DS11', N'Sẵn sàng'),
('SK_Grammar_02', 'DS11', N'Đang mượn'),
('SK_TuoiTre_01', 'DS12', N'Sẵn sàng'),
('SK_TuoiTre_02', 'DS12', N'Đang mượn'),
('SK_TinHocVP_01', 'DS13', N'Ngừng lưu hành');

DECLARE @HomNay DATE = CAST(GETDATE() AS DATE);

SET IDENTITY_INSERT PhieuMuon ON;
INSERT INTO PhieuMuon(MaPM, MaDG, MaNV, NgayMuon, MaMuc) VALUES
(1, 'DG01', 'NV02', DATEADD(DAY, -150, @HomNay), 1),
(2, 'DG02', 'NV02', DATEADD(DAY, -140, @HomNay), 1),
(3, 'DG04', 'NV02', DATEADD(DAY, -120, @HomNay), 1),
(4, 'DG05', 'NV02', DATEADD(DAY, -110, @HomNay), 1),
(5, 'DG06', 'NV02', DATEADD(DAY, -95, @HomNay), 1),
(6, 'DG01', 'NV02', DATEADD(DAY, -80, @HomNay), 1),
(7, 'DG08', 'NV02', DATEADD(DAY, -70, @HomNay), 1),
(8, 'DG02', 'NV02', DATEADD(DAY, -60, @HomNay), 1),
(9, 'DG04', 'NV02', DATEADD(DAY, -50, @HomNay), 1),
(10, 'DG06', 'NV02', DATEADD(DAY, -40, @HomNay), 1),
(11, 'DG05', 'NV02', DATEADD(DAY, -30, @HomNay), 1),
(12, 'DG05', 'NV02', DATEADD(DAY, -25, @HomNay), 1),
(13, 'DG02', 'NV02', DATEADD(DAY, -20, @HomNay), 1),
(14, 'DG08', 'NV02', DATEADD(DAY, -18, @HomNay), 1),
(15, 'DG06', 'NV02', DATEADD(DAY, -12, @HomNay), 1),
(16, 'DG01', 'NV02', DATEADD(DAY, -5, @HomNay), 1),
(17, 'DG04', 'NV02', DATEADD(DAY, -3, @HomNay), 1);
SET IDENTITY_INSERT PhieuMuon OFF;

SET IDENTITY_INSERT ChiTietMuon ON;
INSERT INTO ChiTietMuon(MaCT, MaPM, MaBanSao, HanTra, SoLanGiaHan, DaTra) VALUES
(1, 1, 'SK_NhaGiaKim_01', DATEADD(DAY, -136, @HomNay), 0, 1),
(2, 1, 'SK_HoaVang_01', DATEADD(DAY, -136, @HomNay), 0, 1),
(3, 2, 'SK_CSharp_01', DATEADD(DAY, -126, @HomNay), 0, 1),
(4, 3, 'SK_DacNhanTam_01', DATEADD(DAY, -106, @HomNay), 0, 1),
(5, 3, 'SK_Grammar_01', DATEADD(DAY, -106, @HomNay), 0, 1),
(6, 4, 'SK_SoDo_02', DATEADD(DAY, -96, @HomNay), 0, 1),
(7, 5, 'SK_NhaGiaKim_02', DATEADD(DAY, -81, @HomNay), 0, 1),
(8, 5, 'SK_KinhTe_01', DATEADD(DAY, -81, @HomNay), 0, 1),
(9, 5, 'SK_CTDL_01', DATEADD(DAY, -81, @HomNay), 0, 1),
(10, 6, 'SK_SQL_01', DATEADD(DAY, -66, @HomNay), 0, 1),
(11, 7, 'SK_TuoiTre_01', DATEADD(DAY, -56, @HomNay), 0, 1),
(12, 7, 'SK_DacNhanTam_02', DATEADD(DAY, -56, @HomNay), 0, 1),
(13, 8, 'SK_KeToan_01', DATEADD(DAY, -46, @HomNay), 0, 1),
(14, 8, 'SK_NhaGiaKim_01', DATEADD(DAY, -46, @HomNay), 0, 1),
(15, 9, 'SK_CSharp_02', DATEADD(DAY, -36, @HomNay), 0, 1),
(16, 9, 'SK_HoaVang_02', DATEADD(DAY, -36, @HomNay), 0, 1),
(17, 10, 'SK_NhaGiaKim_03', DATEADD(DAY, -26, @HomNay), 0, 1),
(18, 10, 'SK_CSharp_01', DATEADD(DAY, -26, @HomNay), 0, 1),
(19, 11, 'SK_TaiChinh_01', DATEADD(DAY, -16, @HomNay), 0, 1),
(20, 12, 'SK_SoDo_01', DATEADD(DAY, -11, @HomNay), 0, 1),
(21, 13, 'SK_KinhTe_01', DATEADD(DAY, -6, @HomNay), 0, 0),
(22, 14, 'SK_Grammar_02', DATEADD(DAY, -4, @HomNay), 0, 0),
(23, 14, 'SK_DacNhanTam_03', DATEADD(DAY, -4, @HomNay), 0, 1),
(24, 15, 'SK_SQL_02', DATEADD(DAY, 9, @HomNay), 1, 0),
(25, 16, 'SK_NhaGiaKim_02', DATEADD(DAY, 9, @HomNay), 0, 0),
(26, 17, 'SK_CTDL_02', DATEADD(DAY, 11, @HomNay), 0, 0),
(27, 17, 'SK_TuoiTre_02', DATEADD(DAY, 11, @HomNay), 0, 0);
SET IDENTITY_INSERT ChiTietMuon OFF;

INSERT INTO GiaHan(MaCT, NgayGiaHan, HanCu, HanMoi, MaNV) VALUES
(24, DATEADD(DAY, -1, @HomNay), DATEADD(DAY, 2, @HomNay), DATEADD(DAY, 9, @HomNay), 'NV02');

SET IDENTITY_INSERT PhieuTra ON;
INSERT INTO PhieuTra(MaPT, MaPM, MaNV, NgayTra) VALUES
(1, 1, 'NV02', DATEADD(DAY, -138, @HomNay)),
(2, 2, 'NV02', DATEADD(DAY, -120, @HomNay)),
(3, 3, 'NV02', DATEADD(DAY, -108, @HomNay)),
(4, 3, 'NV02', DATEADD(DAY, -100, @HomNay)),
(5, 4, 'NV02', DATEADD(DAY, -97, @HomNay)),
(6, 5, 'NV02', DATEADD(DAY, -85, @HomNay)),
(7, 5, 'NV02', DATEADD(DAY, -79, @HomNay)),
(8, 6, 'NV02', DATEADD(DAY, -70, @HomNay)),
(9, 7, 'NV02', DATEADD(DAY, -60, @HomNay)),
(10, 7, 'NV02', DATEADD(DAY, -58, @HomNay)),
(11, 8, 'NV02', DATEADD(DAY, -50, @HomNay)),
(12, 9, 'NV02', DATEADD(DAY, -40, @HomNay)),
(13, 9, 'NV02', DATEADD(DAY, -30, @HomNay)),
(14, 10, 'NV02', DATEADD(DAY, -23, @HomNay)),
(15, 11, 'NV02', DATEADD(DAY, -16, @HomNay)),
(16, 12, 'NV02', DATEADD(DAY, -8, @HomNay)),
(17, 14, 'NV02', DATEADD(DAY, -10, @HomNay));
SET IDENTITY_INSERT PhieuTra OFF;

INSERT INTO ChiTietTra(MaCT, MaPT, TinhTrang, SoNgayTre) VALUES
(1, 1, N'Nguyên vẹn', 0),
(2, 1, N'Nguyên vẹn', 0),
(3, 2, N'Nguyên vẹn', 6),
(4, 3, N'Nguyên vẹn', 0),
(5, 4, N'Nguyên vẹn', 6),
(6, 5, N'Hỏng', 0),
(7, 6, N'Nguyên vẹn', 0),
(8, 6, N'Nguyên vẹn', 0),
(9, 7, N'Nguyên vẹn', 2),
(10, 8, N'Nguyên vẹn', 0),
(11, 9, N'Nguyên vẹn', 0),
(12, 10, N'Mất', 0),
(13, 11, N'Nguyên vẹn', 0),
(14, 11, N'Nguyên vẹn', 0),
(15, 12, N'Nguyên vẹn', 0),
(16, 13, N'Nguyên vẹn', 6),
(17, 14, N'Nguyên vẹn', 3),
(18, 14, N'Nguyên vẹn', 3),
(19, 15, N'Nguyên vẹn', 0),
(20, 16, N'Nguyên vẹn', 3),
(23, 17, N'Nguyên vẹn', 0);

INSERT INTO TienPhat(MaCT, TienTre, TienBoiThuong, TongTien, DaThu, NgayThu, MaNVThu) VALUES
(3, 18000, 0, 18000, 1, DATEADD(DAY, -120, @HomNay), 'NV02'),
(5, 18000, 0, 18000, 1, DATEADD(DAY, -100, @HomNay), 'NV02'),
(6, 0, 30000, 30000, 1, DATEADD(DAY, -97, @HomNay), 'NV02'),
(9, 6000, 0, 6000, 1, DATEADD(DAY, -79, @HomNay), 'NV02'),
(12, 0, 100000, 100000, 1, DATEADD(DAY, -58, @HomNay), 'NV02'),
(16, 18000, 0, 18000, 1, DATEADD(DAY, -30, @HomNay), 'NV02'),
(17, 9000, 0, 9000, 1, DATEADD(DAY, -23, @HomNay), 'NV02'),
(18, 9000, 0, 9000, 1, DATEADD(DAY, -23, @HomNay), 'NV02'),
(20, 9000, 0, 9000, 0, NULL, NULL);

GO

PRINT N'Đã tạo xong CSDL QLThuVien_De05. Tài khoản: admin / 123456';
GO
