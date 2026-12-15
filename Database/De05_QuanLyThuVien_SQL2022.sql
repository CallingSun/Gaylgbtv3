USE master;
GO
IF DB_ID(N'QuanLyThuVien_De05_Moi') IS NULL
    EXEC(N'CREATE DATABASE QuanLyThuVien_De05_Moi');
GO
USE QuanLyThuVien_De05_Moi;
GO
IF OBJECT_ID(N'dbo.DauSach') IS NOT NULL
BEGIN
    PRINT N'CSDL đã được cài. Có thể mở ứng dụng.';
    SET NOEXEC ON;
END;
GO
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
GO
CREATE TABLE dbo.TheLoai (
    MaTL             INT             IDENTITY(1,1) NOT NULL,
    TenTL            NVARCHAR(80)    NOT NULL,
    HoatDong         BIT             NOT NULL CONSTRAINT DF_TheLoai_HoatDong DEFAULT 1,
    CONSTRAINT PK_TheLoai PRIMARY KEY (MaTL),
    CONSTRAINT UQ_TheLoai_TenTL UNIQUE (TenTL),
    CONSTRAINT CK_TL_Ten CHECK (LEN(TRIM(TenTL)) > 0)
);

CREATE TABLE dbo.DauSach (
    MaDauSach        VARCHAR(15)     NOT NULL,
    TenSach          NVARCHAR(200)   NOT NULL,
    MaTL             INT             NOT NULL,
    TacGia           NVARCHAR(250)   NULL,
    TenNXB           NVARCHAR(150)   NULL,
    NamXB            SMALLINT        NOT NULL,
    HoatDong         BIT             NOT NULL CONSTRAINT DF_DauSach_HoatDong DEFAULT 1,
    CONSTRAINT PK_DauSach PRIMARY KEY (MaDauSach),
    CONSTRAINT FK_DauSach_MaTL FOREIGN KEY (MaTL) REFERENCES dbo.TheLoai(MaTL),
    CONSTRAINT CK_Sach CHECK (LEN(TRIM(MaDauSach))>0 AND LEN(TRIM(TenSach))>0 AND NamXB BETWEEN 1 AND 9999)
);

CREATE TABLE dbo.BanSao (
    MaBanSao         VARCHAR(40)     NOT NULL,
    MaDauSach        VARCHAR(15)     NOT NULL,
    TrangThai        VARCHAR(12)     NOT NULL CONSTRAINT DF_BanSao_TrangThai DEFAULT 'SAN_SANG',
    CONSTRAINT PK_BanSao PRIMARY KEY (MaBanSao),
    CONSTRAINT FK_BanSao_MaDauSach FOREIGN KEY (MaDauSach) REFERENCES dbo.DauSach(MaDauSach),
    CONSTRAINT CK_BS CHECK (LEN(TRIM(MaBanSao))>0 AND MaBanSao NOT LIKE '%,%' AND TrangThai IN ('SAN_SANG','DANG_MUON','HONG','MAT','NGUNG'))
);

CREATE TABLE dbo.DocGia (
    MaDG             VARCHAR(15)     NOT NULL,
    HanThe           DATE            NOT NULL,
    HoTen            NVARCHAR(100)   NOT NULL,
    NgaySinh         DATE            NOT NULL,
    GioiTinh         NVARCHAR(10)    NOT NULL,
    DiaChi           NVARCHAR(250)   NULL,
    DienThoai        VARCHAR(15)     NULL,
    Email            VARCHAR(150)    NULL,
    HoatDong         BIT             NOT NULL CONSTRAINT DF_DocGia_HoatDong DEFAULT 1,
    CONSTRAINT PK_DocGia PRIMARY KEY (MaDG),
    CONSTRAINT CK_DG_Ten CHECK (LEN(TRIM(MaDG))>0 AND LEN(TRIM(HoTen))>0),
CONSTRAINT CK_DG_NS CHECK (NgaySinh <= CONVERT(date,GETDATE())),
CONSTRAINT CK_DG_GT CHECK (GioiTinh IN (N'Nam',N'Nữ',N'Khác')),
CONSTRAINT CK_DG_SDT CHECK (DienThoai IS NULL OR (LEN(DienThoai) BETWEEN 9 AND 15 AND DienThoai NOT LIKE '%[^0-9]%')),
CONSTRAINT CK_DG_Mail CHECK (Email IS NULL OR Email LIKE '_%@_%._%')
);

CREATE TABLE dbo.NhanVien (
    MaNV             VARCHAR(15)     NOT NULL,
    HoTen            NVARCHAR(100)   NOT NULL,
    DienThoai        VARCHAR(15)     NULL,
    Email            VARCHAR(150)    NULL,
    HoatDong         BIT             NOT NULL CONSTRAINT DF_NhanVien_HoatDong DEFAULT 1,
    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNV),
    CONSTRAINT CK_NV_Ten CHECK (LEN(TRIM(MaNV))>0 AND LEN(TRIM(HoTen))>0),
CONSTRAINT CK_NV_SDT CHECK (DienThoai IS NULL OR (LEN(DienThoai) BETWEEN 9 AND 15 AND DienThoai NOT LIKE '%[^0-9]%')),
CONSTRAINT CK_NV_Mail CHECK (Email IS NULL OR Email LIKE '_%@_%._%')
);

CREATE TABLE dbo.VaiTro (
    MaVT             VARCHAR(15)     NOT NULL,
    TenVT            NVARCHAR(60)    NOT NULL,
    CONSTRAINT PK_VaiTro PRIMARY KEY (MaVT),
    CONSTRAINT UQ_VaiTro_TenVT UNIQUE (TenVT)
);

CREATE TABLE dbo.TaiKhoan (
    TenUser          NVARCHAR(128)   NOT NULL,
    MaNV             VARCHAR(15)     NOT NULL,
    MuoiMatKhau      BINARY(16)      NOT NULL,
    BamMatKhau       BINARY(32)      NOT NULL,
    MaVT             VARCHAR(15)     NOT NULL,
    HoatDong         BIT             NOT NULL CONSTRAINT DF_TaiKhoan_HoatDong DEFAULT 1,
    CONSTRAINT PK_TaiKhoan PRIMARY KEY (TenUser),
    CONSTRAINT UQ_TaiKhoan_MaNV UNIQUE (MaNV),
    CONSTRAINT FK_TaiKhoan_MaNV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT FK_TaiKhoan_MaVT FOREIGN KEY (MaVT) REFERENCES dbo.VaiTro(MaVT),
    CONSTRAINT CK_TK CHECK (LEN(TRIM(TenUser))>0)
);

CREATE TABLE dbo.MucPhat (
    MaMuc            INT             IDENTITY(1,1) NOT NULL,
    NgayApDung       DATE            NOT NULL,
    TreMoiNgay       DECIMAL(12,0)   NOT NULL,
    PhiHong          DECIMAL(12,0)   NOT NULL,
    PhiMat           DECIMAL(12,0)   NOT NULL,
    HoatDong         BIT             NOT NULL CONSTRAINT DF_MucPhat_HoatDong DEFAULT 1,
    CONSTRAINT PK_MucPhat PRIMARY KEY (MaMuc),
    CONSTRAINT UQ_MucPhat_NgayApDung UNIQUE (NgayApDung),
    CONSTRAINT CK_MP CHECK (TreMoiNgay>0 AND PhiHong>0 AND PhiMat>0)
);

CREATE TABLE dbo.PhieuMuon (
    MaPM             INT             IDENTITY(1,1) NOT NULL,
    MaDG             VARCHAR(15)     NOT NULL,
    MaNV             VARCHAR(15)     NOT NULL,
    NgayMuon         DATE            NOT NULL,
    SoLanGiaHanToiDa SMALLINT        NOT NULL DEFAULT 2,
    SoNgayGiaHan     SMALLINT        NOT NULL DEFAULT 7,
    MaMuc            INT             NOT NULL,
    CONSTRAINT PK_PhieuMuon PRIMARY KEY (MaPM),
    CONSTRAINT FK_PhieuMuon_MaDG FOREIGN KEY (MaDG) REFERENCES dbo.DocGia(MaDG),
    CONSTRAINT FK_PhieuMuon_MaNV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT FK_PhieuMuon_MaMuc FOREIGN KEY (MaMuc) REFERENCES dbo.MucPhat(MaMuc),
    CONSTRAINT CK_PM CHECK (NgayMuon<=CONVERT(date,GETDATE()))
);

CREATE TABLE dbo.ChiTietMuon (
    MaCT             INT             IDENTITY(1,1) NOT NULL,
    MaPM             INT             NOT NULL,
    MaBanSao         VARCHAR(40)     NOT NULL,
    HanTra           DATE            NOT NULL,
    DaDong           BIT             NOT NULL CONSTRAINT DF_ChiTietMuon_DaDong DEFAULT 0,
    CONSTRAINT PK_ChiTietMuon PRIMARY KEY (MaCT),
    CONSTRAINT FK_ChiTietMuon_MaPM FOREIGN KEY (MaPM) REFERENCES dbo.PhieuMuon(MaPM),
    CONSTRAINT FK_ChiTietMuon_MaBanSao FOREIGN KEY (MaBanSao) REFERENCES dbo.BanSao(MaBanSao),
    CONSTRAINT UQ_CTM_PhieuBan UNIQUE(MaPM,MaBanSao),
CONSTRAINT UQ_CTM_Cap UNIQUE(MaCT,MaPM)
);

CREATE TABLE dbo.GiaHan (
    MaCT             INT             NOT NULL,
    LanThu           SMALLINT        NOT NULL,
    MaNV             VARCHAR(15)     NOT NULL,
    NgayGiaHan       DATE            NOT NULL,
    HanCu            DATE            NOT NULL,
    HanMoi           DATE            NOT NULL,
    CONSTRAINT PK_GiaHan PRIMARY KEY (MaCT, LanThu),
    CONSTRAINT FK_GiaHan_MaCT FOREIGN KEY (MaCT) REFERENCES dbo.ChiTietMuon(MaCT),
    CONSTRAINT FK_GiaHan_MaNV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT CK_GH CHECK (LanThu>=1 AND NgayGiaHan<=HanCu AND HanCu<HanMoi AND NgayGiaHan<=CONVERT(date,GETDATE()))
);

CREATE TABLE dbo.PhieuTra (
    MaPT             INT             IDENTITY(1,1) NOT NULL,
    MaPM             INT             NOT NULL,
    MaNV             VARCHAR(15)     NOT NULL,
    NgayTra          DATE            NOT NULL,
    CONSTRAINT PK_PhieuTra PRIMARY KEY (MaPT),
    CONSTRAINT FK_PhieuTra_MaPM FOREIGN KEY (MaPM) REFERENCES dbo.PhieuMuon(MaPM),
    CONSTRAINT FK_PhieuTra_MaNV FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT UQ_PT_Cap UNIQUE(MaPT,MaPM),
CONSTRAINT CK_PT CHECK (NgayTra<=CONVERT(date,GETDATE()))
);

CREATE TABLE dbo.ChiTietTra (
    MaCT             INT             NOT NULL,
    MaPT             INT             NOT NULL,
    MaPM             INT             NOT NULL,
    KetQua           VARCHAR(10)     NOT NULL,
    CONSTRAINT PK_ChiTietTra PRIMARY KEY (MaCT),
    CONSTRAINT FK_CTT_CTM FOREIGN KEY(MaCT,MaPM) REFERENCES dbo.ChiTietMuon(MaCT,MaPM),
CONSTRAINT FK_CTT_PT FOREIGN KEY(MaPT,MaPM) REFERENCES dbo.PhieuTra(MaPT,MaPM),
CONSTRAINT CK_CTT CHECK (KetQua IN ('TOT','HONG','MAT'))
);

CREATE TABLE dbo.TienPhat (
    MaCT             INT             NOT NULL,
    SoNgayTre        INT             NOT NULL,
    PhatTre          DECIMAL(19,0)   NOT NULL,
    PhatSuCo         DECIMAL(12,0)   NOT NULL,
    NgayThu          DATE            NULL,
    MaNVThu          VARCHAR(15)     NULL,
    CONSTRAINT PK_TienPhat PRIMARY KEY (MaCT),
    CONSTRAINT FK_TienPhat_MaCT FOREIGN KEY (MaCT) REFERENCES dbo.ChiTietTra(MaCT),
    CONSTRAINT FK_TienPhat_MaNVThu FOREIGN KEY (MaNVThu) REFERENCES dbo.NhanVien(MaNV),
    CONSTRAINT CK_TP CHECK (SoNgayTre>=0 AND PhatTre>=0 AND PhatSuCo>=0 AND PhatTre+PhatSuCo>0
 AND ((NgayThu IS NULL AND MaNVThu IS NULL) OR (NgayThu IS NOT NULL AND MaNVThu IS NOT NULL AND NgayThu<=CONVERT(date,GETDATE()))))
);
CREATE UNIQUE INDEX UX_MuonMo ON dbo.ChiTietMuon(MaBanSao) WHERE DaDong=0;
CREATE UNIQUE INDEX UX_MailDG ON dbo.DocGia(Email) WHERE Email IS NOT NULL;
CREATE UNIQUE INDEX UX_MailNV ON dbo.NhanVien(Email) WHERE Email IS NOT NULL;
CREATE INDEX IX_DocGia_HoTen ON dbo.DocGia(HoTen);
CREATE INDEX IX_Sach_Ten ON dbo.DauSach(TenSach);
CREATE INDEX IX_BanSao_Kho ON dbo.BanSao(MaDauSach,TrangThai);
CREATE INDEX IX_PM_The ON dbo.PhieuMuon(MaDG,NgayMuon);
CREATE INDEX IX_PM_Ngay ON dbo.PhieuMuon(NgayMuon);
CREATE INDEX IX_CT_Han ON dbo.ChiTietMuon(HanTra) WHERE DaDong=0;
EXEC sys.sp_executesql N'CREATE TYPE dbo.DSMuon AS TABLE (MaBanSao varchar(40) NOT NULL PRIMARY KEY);';
EXEC sys.sp_executesql N'CREATE TYPE dbo.DSTra AS TABLE (MaCT int NOT NULL PRIMARY KEY, KetQua varchar(10) NOT NULL);';
GO
CREATE VIEW dbo.v_TrangThaiPhieu AS
SELECT p.MaPM,p.MaDG,p.NgayMuon,COUNT(*) AS SoBan,
       SUM(CONVERT(int,c.DaDong)) AS SoDaDong,
       CASE WHEN MIN(CONVERT(int,c.DaDong))=1 THEN 'DA_DONG'
            WHEN MAX(CONVERT(int,c.DaDong))=1 THEN 'TRA_MOT_PHAN' ELSE 'DANG_MUON' END AS TrangThai,
       MAX(CASE WHEN c.DaDong=0 AND c.HanTra<CONVERT(date,GETDATE()) THEN 1 ELSE 0 END) AS CoQuaHan
FROM dbo.PhieuMuon p JOIN dbo.ChiTietMuon c ON c.MaPM=p.MaPM
GROUP BY p.MaPM,p.MaDG,p.NgayMuon;
GO

CREATE VIEW dbo.v_LuotMuon AS
SELECT p.MaPM,p.MaDG,d.HoTen,p.NgayMuon,c.MaCT,c.MaBanSao,b.MaDauSach,s.TenSach,
       c.HanTra,c.DaDong,t.MaPT,t.NgayTra,r.KetQua,
       ISNULL(g.SoLan,0) AS SoLanGiaHan,p.SoLanGiaHanToiDa AS SoLanToiDa,
       CASE WHEN k.NgayTinh>c.HanTra THEN DATEDIFF(day,c.HanTra,k.NgayTinh) ELSE 0 END AS SoNgayTre,
       m.TreMoiNgay,ISNULL(f.PhatTre+f.PhatSuCo,0) AS TongPhat,f.NgayThu,
       CASE WHEN f.MaCT IS NULL THEN 'KHONG_PHAT' WHEN f.NgayThu IS NULL THEN 'CHUA_THU' ELSE 'DA_THU' END AS ThuPhat
FROM dbo.PhieuMuon p JOIN dbo.DocGia d ON d.MaDG=p.MaDG
JOIN dbo.MucPhat m ON m.MaMuc=p.MaMuc
JOIN dbo.ChiTietMuon c ON c.MaPM=p.MaPM JOIN dbo.BanSao b ON b.MaBanSao=c.MaBanSao
JOIN dbo.DauSach s ON s.MaDauSach=b.MaDauSach
LEFT JOIN dbo.ChiTietTra r ON r.MaCT=c.MaCT LEFT JOIN dbo.PhieuTra t ON t.MaPT=r.MaPT
LEFT JOIN dbo.TienPhat f ON f.MaCT=c.MaCT
LEFT JOIN (SELECT MaCT,COUNT(*) AS SoLan FROM dbo.GiaHan GROUP BY MaCT) g ON g.MaCT=c.MaCT
CROSS APPLY (VALUES(COALESCE(t.NgayTra,CONVERT(date,GETDATE())))) k(NgayTinh);
GO

CREATE VIEW dbo.v_TonKho AS
SELECT s.MaDauSach,s.TenSach,COUNT(b.MaBanSao) AS TongDangKy,
       SUM(CASE WHEN b.TrangThai='SAN_SANG' THEN 1 ELSE 0 END) AS SanSang,
       SUM(CASE WHEN b.TrangThai='DANG_MUON' THEN 1 ELSE 0 END) AS DangMuon,
       SUM(CASE WHEN b.TrangThai='HONG' THEN 1 ELSE 0 END) AS Hong,
       SUM(CASE WHEN b.TrangThai='MAT' THEN 1 ELSE 0 END) AS Mat,
       SUM(CASE WHEN b.TrangThai='NGUNG' THEN 1 ELSE 0 END) AS Ngung
FROM dbo.DauSach s LEFT JOIN dbo.BanSao b ON b.MaDauSach=s.MaDauSach
GROUP BY s.MaDauSach,s.TenSach;
GO

CREATE VIEW dbo.v_QuaHan AS
SELECT MaDG,HoTen,MaPM,MaCT,MaDauSach,TenSach,MaBanSao,HanTra,SoNgayTre,SoNgayTre*TreMoiNgay AS TamTinh
FROM dbo.v_LuotMuon WHERE DaDong=0 AND SoNgayTre>0;
GO

CREATE TRIGGER dbo.tr_GiuGia ON dbo.MucPhat AFTER UPDATE
AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN deleted d ON i.MaMuc=d.MaMuc
  JOIN dbo.PhieuMuon p ON p.MaMuc=d.MaMuc WHERE i.NgayApDung<>d.NgayApDung OR i.TreMoiNgay<>d.TreMoiNgay
  OR i.PhiHong<>d.PhiHong OR i.PhiMat<>d.PhiMat)
  THROW 51001,N'Biểu phí đã dùng. Hãy thêm phiên bản mới.',1;
END;
GO

CREATE PROCEDURE dbo.usp_KiemTraQuyen @MaCN varchar(20), @NV varchar(15) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @NV = NULL;
    SELECT @NV = t.MaNV FROM dbo.TaiKhoan t JOIN dbo.NhanVien n ON n.MaNV = t.MaNV
    WHERE t.TenUser = CONVERT(nvarchar(128), SESSION_CONTEXT(N'TenUser'))
      AND t.HoatDong = 1 AND n.HoatDong = 1
      AND (t.MaVT = 'ADMIN' OR @MaCN = 'TRACUU'
        OR (t.MaVT = 'BOSUNG' AND @MaCN = 'BOSUNG')
        OR (t.MaVT = 'THUTHU' AND @MaCN IN ('DOCGIA','MUON','TRA','GIAHAN','THUPHAT','XEMPHI'))
        OR (t.MaVT = 'THONGKE' AND @MaCN IN ('BAOCAO','XEMPHI')));
    IF @NV IS NULL THROW 51003, N'Tài khoản bị khóa hoặc không có quyền thực hiện.', 1;
END;
GO

CREATE PROCEDURE dbo.usp_MuonSach @MaDG varchar(15),@DS dbo.DSMuon READONLY,@MaPM int OUTPUT
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 SET @MaPM=NULL;
 DECLARE @NV varchar(15),@D date=CONVERT(date,GETDATE()),@Het date,@Han date,@M int,
         @Max smallint=5,@SL int=(SELECT COUNT(*) FROM @DS);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'MUON',@NV OUTPUT;
  IF @SL=0 THROW 51004,N'Phải chọn ít nhất một bản sao.',1;
  SELECT @Het=HanThe FROM dbo.DocGia WITH (UPDLOCK,HOLDLOCK) WHERE MaDG=@MaDG AND HoatDong=1;
  IF @Het IS NULL OR @Het<@D THROW 51005,N'Thẻ không tồn tại, đã khóa hoặc hết hạn.',1;
  SET @Han=DATEADD(day,14,@D);
  SELECT TOP(1) @M=MaMuc FROM dbo.MucPhat WITH (HOLDLOCK)
  WHERE NgayApDung<=@D AND HoatDong=1 ORDER BY NgayApDung DESC;
  IF @M IS NULL THROW 51006,N'Thiếu biểu phí đang có hiệu lực.',1;
  IF @Han>@Het OR @Han<=@D THROW 51007,N'Hạn trả vượt thời hạn thẻ hoặc không hợp lệ.',1;
  IF EXISTS (SELECT 1 FROM dbo.v_LuotMuon WHERE MaDG=@MaDG AND
     ((DaDong=0 AND SoNgayTre>0) OR ThuPhat='CHUA_THU'))
     THROW 51008,N'Còn sách quá hạn hoặc khoản phạt chưa thu.',1;
  IF @SL+(SELECT COUNT(*) FROM dbo.PhieuMuon p JOIN dbo.ChiTietMuon c ON c.MaPM=p.MaPM
    WHERE p.MaDG=@MaDG AND c.DaDong=0)>@Max THROW 51009,N'Vượt hạn mức mượn.',1;
  -- Cập nhật có điều kiện giữ khóa ghi đến COMMIT. Nếu thiếu một cuốn, hoàn tác toàn bộ.
  UPDATE b SET TrangThai='DANG_MUON' FROM dbo.BanSao b
  JOIN @DS x ON x.MaBanSao=b.MaBanSao JOIN dbo.DauSach s ON s.MaDauSach=b.MaDauSach
  WHERE b.TrangThai='SAN_SANG' AND s.HoatDong=1;
  IF @@ROWCOUNT<>@SL THROW 51010,N'Có mã không hợp lệ hoặc bản sao không còn sẵn. Hãy chọn cuốn khác.',1;
  INSERT dbo.PhieuMuon(MaDG,MaNV,NgayMuon,MaMuc) VALUES(@MaDG,@NV,@D,@M);
  SET @MaPM=CONVERT(int,SCOPE_IDENTITY());
  INSERT dbo.ChiTietMuon(MaPM,MaBanSao,HanTra) SELECT @MaPM,MaBanSao,@Han FROM @DS;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  SET @MaPM=NULL;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_TraSach @MaPM int,@DS dbo.DSTra READONLY,@MaPT int OUTPUT
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 SET @MaPT=NULL;
 DECLARE @NV varchar(15),@D date=CONVERT(date,GETDATE()),@DG varchar(15),@M int,@SL int=(SELECT COUNT(*) FROM @DS);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'TRA',@NV OUTPUT;
  IF @SL=0 OR EXISTS (SELECT 1 FROM @DS WHERE KetQua NOT IN ('TOT','HONG','MAT'))
      THROW 51011,N'Chọn ít nhất một dòng và ghi đúng kết quả trả.',1;
  SELECT @DG=d.MaDG,@M=p.MaMuc FROM dbo.PhieuMuon p JOIN dbo.DocGia d WITH (UPDLOCK,HOLDLOCK) ON d.MaDG=p.MaDG
  WHERE p.MaPM=@MaPM AND p.NgayMuon<=@D;
  IF @DG IS NULL THROW 51012,N'Không có phiếu hợp lệ.',1;
  UPDATE c SET DaDong=1 FROM dbo.ChiTietMuon c JOIN @DS x ON x.MaCT=c.MaCT
  WHERE c.MaPM=@MaPM AND c.DaDong=0;
  IF @@ROWCOUNT<>@SL THROW 51013,N'Dòng đã trả, sai phiếu hoặc không tồn tại.',1;
  INSERT dbo.PhieuTra(MaPM,MaNV,NgayTra) VALUES(@MaPM,@NV,@D);
  SET @MaPT=CONVERT(int,SCOPE_IDENTITY());
  INSERT dbo.ChiTietTra(MaCT,MaPT,MaPM,KetQua) SELECT MaCT,@MaPT,@MaPM,KetQua FROM @DS;
  UPDATE b SET TrangThai=CASE x.KetQua WHEN 'TOT' THEN 'SAN_SANG' WHEN 'HONG' THEN 'HONG' ELSE 'MAT' END
  FROM dbo.BanSao b JOIN dbo.ChiTietMuon c ON c.MaBanSao=b.MaBanSao JOIN @DS x ON x.MaCT=c.MaCT
  WHERE b.TrangThai='DANG_MUON';
  IF @@ROWCOUNT<>@SL THROW 51014,N'Trạng thái bản sao không khớp phiếu.',1;
  INSERT dbo.TienPhat(MaCT,SoNgayTre,PhatTre,PhatSuCo)
  SELECT c.MaCT,z.SoNgay,z.SoNgay*m.TreMoiNgay,
         CASE x.KetQua WHEN 'HONG' THEN m.PhiHong WHEN 'MAT' THEN m.PhiMat ELSE 0 END
  FROM dbo.ChiTietMuon c JOIN @DS x ON x.MaCT=c.MaCT JOIN dbo.MucPhat m ON m.MaMuc=@M
  CROSS APPLY (VALUES(CASE WHEN c.HanTra<@D THEN DATEDIFF(day,c.HanTra,@D) ELSE 0 END)) z(SoNgay)
  WHERE z.SoNgay>0 OR x.KetQua IN ('HONG','MAT');
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  SET @MaPT=NULL;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_GiaHan @MaCT int
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15),@DG varchar(15),@D date=CONVERT(date,GETDATE()),@Cu date,@Moi date,@Het date,
         @ToiDa smallint,@Lan int;
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'GIAHAN',@NV OUTPUT;
  SELECT @DG=d.MaDG,@Het=d.HanThe,@Cu=c.HanTra,@Moi=DATEADD(day,p.SoNgayGiaHan,c.HanTra),@ToiDa=p.SoLanGiaHanToiDa
  FROM dbo.ChiTietMuon c WITH (UPDLOCK,HOLDLOCK) JOIN dbo.PhieuMuon p ON p.MaPM=c.MaPM
  JOIN dbo.DocGia d WITH (UPDLOCK,HOLDLOCK) ON d.MaDG=p.MaDG
  WHERE c.MaCT=@MaCT AND c.DaDong=0 AND d.HoatDong=1;
  IF @DG IS NULL OR @Cu<@D OR @Moi>@Het THROW 51015,N'Đã trả, quá hạn, thẻ bị khóa hoặc không đủ hạn.',1;
  IF EXISTS (SELECT 1 FROM dbo.v_LuotMuon WHERE MaDG=@DG AND (ThuPhat='CHUA_THU' OR (DaDong=0 AND SoNgayTre>0)))
      THROW 51016,N'Độc giả còn sách quá hạn hoặc chưa nộp phạt.',1;
  SELECT @Lan=COUNT(*)+1 FROM dbo.GiaHan WHERE MaCT=@MaCT;
  IF @Lan>@ToiDa THROW 51017,N'Đã hết số lần gia hạn.',1;
  INSERT dbo.GiaHan(MaCT,LanThu,MaNV,NgayGiaHan,HanCu,HanMoi) VALUES(@MaCT,@Lan,@NV,@D,@Cu,@Moi);
  UPDATE dbo.ChiTietMuon SET HanTra=@Moi WHERE MaCT=@MaCT AND DaDong=0 AND HanTra=@Cu;
  IF @@ROWCOUNT<>1 THROW 51018,N'Dòng mượn đã thay đổi.',1;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_ThuPhat @MaCT int
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'THUPHAT',@NV OUTPUT;
  UPDATE dbo.TienPhat SET MaNVThu=@NV,NgayThu=CONVERT(date,GETDATE()) WHERE MaCT=@MaCT AND NgayThu IS NULL;
  IF @@ROWCOUNT<>1 THROW 51019,N'Khoản phạt không tồn tại hoặc đã thu.',1;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_BaoCao @TuNgay date,@DenNgay date
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @NV varchar(15);
 EXEC dbo.usp_KiemTraQuyen 'BAOCAO',@NV OUTPUT;
 IF @TuNgay IS NULL OR @DenNgay IS NULL OR @TuNgay>@DenNgay OR @DenNgay>CONVERT(date,GETDATE())
   THROW 51020,N'Chọn khoảng ngày hợp lệ đến hết hôm nay.',1;
 -- 1. Thống kê tháng có phát sinh. Một phiếu có thể chứa nhiều lượt mượn.
 SELECT DATEFROMPARTS(YEAR(NgayMuon),MONTH(NgayMuon),1) AS Thang,
 COUNT(DISTINCT MaPM) AS SoPhieu,COUNT(*) AS LuotMuon,COUNT(DISTINCT MaDG) AS SoDocGia
 FROM dbo.v_LuotMuon WHERE NgayMuon BETWEEN @TuNgay AND @DenNgay
 GROUP BY YEAR(NgayMuon),MONTH(NgayMuon) ORDER BY Thang;
 -- 2. Xếp hạng theo số bản sao được mượn, giữ đồng hạng.
 SELECT MaDauSach,TenSach,COUNT(*) AS LuotMuon,DENSE_RANK() OVER(ORDER BY COUNT(*) DESC) AS XepHang
 FROM dbo.v_LuotMuon WHERE NgayMuon BETWEEN @TuNgay AND @DenNgay
 GROUP BY MaDauSach,TenSach ORDER BY XepHang,MaDauSach;
 -- 3. Nợ quá hạn cuối ngày chốt, kể cả phiếu từ kỳ trước. Hoàn nguyên hạn tại thời điểm xem.
 SELECT v.MaDG,v.HoTen,v.MaPM,v.MaCT,v.MaBanSao,v.TenSach,h.HanTaiMoc,
 DATEDIFF(day,h.HanTaiMoc,@DenNgay) AS NgayTre,DATEDIFF(day,h.HanTaiMoc,@DenNgay)*v.TreMoiNgay AS TamTinh
 FROM dbo.v_LuotMuon v OUTER APPLY
 (SELECT TOP(1) g.HanCu FROM dbo.GiaHan g WHERE g.MaCT=v.MaCT AND g.NgayGiaHan>@DenNgay ORDER BY g.LanThu) a
 CROSS APPLY (VALUES(COALESCE(a.HanCu,v.HanTra))) h(HanTaiMoc)
 WHERE v.NgayMuon<=@DenNgay AND (v.NgayTra IS NULL OR v.NgayTra>@DenNgay) AND h.HanTaiMoc<@DenNgay
 ORDER BY NgayTre DESC,v.MaDG,v.MaCT;
 -- 4. Tồn kho hiện tại.
 SELECT MaDauSach,TenSach,TongDangKy,SanSang,DangMuon FROM dbo.v_TonKho ORDER BY MaDauSach;
 -- 5. Những lượt trễ ít nhất một ngày trong kỳ, kể cả đã trả.
 SELECT MaDG,HoTen,MaBanSao,TenSach,HanTra,NgayTra FROM dbo.v_LuotMuon
 WHERE HanTra<@DenNgay AND (NgayTra IS NULL OR (NgayTra>HanTra AND NgayTra>=@TuNgay)) ORDER BY HanTra,MaCT;
END;
GO

CREATE PROCEDURE dbo.usp_TraCuuSach
    @TuKhoa nvarchar(200) = N'', @MaTL int = NULL, @TrangThai varchar(12) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NV varchar(15);
    EXEC dbo.usp_KiemTraQuyen 'TRACUU', @NV OUTPUT;
    SELECT s.MaDauSach, s.TenSach, s.NamXB, s.HoatDong, t.TenTL, s.TacGia, s.TenNXB, k.SanSang
    FROM dbo.DauSach s JOIN dbo.TheLoai t ON t.MaTL = s.MaTL
    JOIN dbo.v_TonKho k ON k.MaDauSach = s.MaDauSach
    WHERE (@MaTL IS NULL OR s.MaTL = @MaTL)
      AND (@TrangThai IS NULL OR EXISTS (
          SELECT 1 FROM dbo.BanSao b WHERE b.MaDauSach = s.MaDauSach AND b.TrangThai = @TrangThai))
      AND (@TuKhoa = N'' OR s.TenSach LIKE N'%' + @TuKhoa + N'%'
           OR s.TacGia LIKE N'%' + @TuKhoa + N'%' OR s.MaDauSach = @TuKhoa
           OR EXISTS (SELECT 1 FROM dbo.BanSao b
                      WHERE b.MaDauSach = s.MaDauSach AND b.MaBanSao = @TuKhoa))
    ORDER BY s.TenSach, s.MaDauSach;
    SELECT MaTL, TenTL, HoatDong FROM dbo.TheLoai ORDER BY TenTL;
END;
GO

CREATE PROCEDURE dbo.usp_TraCuuThe @TuKhoa nvarchar(100)=N'',@HoatDong bit=NULL
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @NV varchar(15);
 EXEC dbo.usp_KiemTraQuyen 'DOCGIA',@NV OUTPUT;
 SELECT * FROM dbo.DocGia WHERE (HoTen LIKE N'%'+@TuKhoa+N'%' OR MaDG=@TuKhoa)
 AND (@HoatDong IS NULL OR HoatDong=@HoatDong);
 SELECT * FROM dbo.v_LuotMuon WHERE MaDG=@TuKhoa ORDER BY MaPM,MaCT;
 SELECT * FROM dbo.v_TrangThaiPhieu WHERE MaDG=@TuKhoa;
END;
GO

CREATE PROCEDURE dbo.usp_XemChinhSach @TuNgay date='19000101',@DenNgay date='99991231',@HoatDong bit=NULL
AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @NV varchar(15);
 EXEC dbo.usp_KiemTraQuyen 'XEMPHI',@NV OUTPUT;
 SELECT * FROM dbo.MucPhat WHERE NgayApDung BETWEEN @TuNgay AND @DenNgay AND (@HoatDong IS NULL OR HoatDong=@HoatDong) ORDER BY NgayApDung DESC;
END;
GO

CREATE PROCEDURE dbo.usp_LuuTheLoai @MaTL int, @TenTL nvarchar(80), @HoatDong bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'BOSUNG',@NV OUTPUT;
  IF @MaTL IS NULL
  BEGIN
   INSERT dbo.TheLoai(TenTL,HoatDong) VALUES(@TenTL,@HoatDong);
   SET @MaTL=CONVERT(int,SCOPE_IDENTITY());
  END
  ELSE
  BEGIN
   UPDATE dbo.TheLoai SET TenTL=@TenTL,HoatDong=@HoatDong WHERE MaTL=@MaTL;
   IF @@ROWCOUNT<>1 THROW 51021,N'Không có mã cần sửa.',1;
  END
  SELECT @MaTL AS MaTL;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_LuuDauSach @MaDauSach varchar(15), @TenSach nvarchar(200), @MaTL int, @TenNXB nvarchar(150), @TacGia nvarchar(250), @NamXB smallint, @HoatDong bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'BOSUNG',@NV OUTPUT;
  IF @HoatDong=0 AND EXISTS(SELECT 1 FROM dbo.BanSao WITH(UPDLOCK,HOLDLOCK) WHERE MaDauSach=@MaDauSach AND TrangThai IN ('SAN_SANG','DANG_MUON'))
   THROW 51025,N'Phải thu hồi và ngừng các bản sao đang lưu hành trước.',1;
  IF @HoatDong=1 AND NOT EXISTS(SELECT 1 FROM dbo.TheLoai l WITH (HOLDLOCK) WHERE l.MaTL=@MaTL AND l.HoatDong=1)
   THROW 51026,N'Chọn thể loại đang dùng.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.DauSach WITH(UPDLOCK,HOLDLOCK) WHERE MaDauSach=@MaDauSach)
  BEGIN
   INSERT dbo.DauSach(MaDauSach,TenSach,MaTL,TenNXB,TacGia,NamXB,HoatDong) VALUES(@MaDauSach,@TenSach,@MaTL,@TenNXB,@TacGia,@NamXB,@HoatDong);
   
  END
  ELSE
  BEGIN
   UPDATE dbo.DauSach SET TenSach=@TenSach,MaTL=@MaTL,TenNXB=@TenNXB,TacGia=@TacGia,NamXB=@NamXB,HoatDong=@HoatDong WHERE MaDauSach=@MaDauSach;
   IF @@ROWCOUNT<>1 THROW 51021,N'Không có mã cần sửa.',1;
  END
  SELECT @MaDauSach AS MaDauSach;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_LuuBanSao @MaBanSao varchar(40), @MaDauSach varchar(15), @TrangThai varchar(12)
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'BOSUNG',@NV OUTPUT;
  IF @TrangThai='DANG_MUON' THROW 51022,N'Chỉ được mở lượt mượn qua thủ tục duyệt.',1;
  IF EXISTS(SELECT 1 FROM dbo.BanSao WITH(UPDLOCK,HOLDLOCK) WHERE MaBanSao=@MaBanSao AND (TrangThai='DANG_MUON' OR MaDauSach<>@MaDauSach))
   THROW 51023,N'Không đổi đầu sách hoặc chỉnh bản sao đang mượn.',1;
  IF @TrangThai='SAN_SANG' AND NOT EXISTS(SELECT 1 FROM dbo.DauSach WITH(HOLDLOCK) WHERE MaDauSach=@MaDauSach AND HoatDong=1)
   THROW 51024,N'Đầu sách đã ngừng sử dụng.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.BanSao WITH(UPDLOCK,HOLDLOCK) WHERE MaBanSao=@MaBanSao)
  BEGIN
   INSERT dbo.BanSao(MaBanSao,MaDauSach,TrangThai) VALUES(@MaBanSao,@MaDauSach,@TrangThai);
   
  END
  ELSE
  BEGIN
   UPDATE dbo.BanSao SET TrangThai=@TrangThai WHERE MaBanSao=@MaBanSao;
   IF @@ROWCOUNT<>1 THROW 51021,N'Không có mã cần sửa.',1;
  END
  SELECT @MaBanSao AS MaBanSao;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_LuuDocGia @MaDG varchar(15), @HanThe date, @HoTen nvarchar(100), @NgaySinh date, @GioiTinh nvarchar(10), @DiaChi nvarchar(250), @DienThoai varchar(15), @Email varchar(150), @HoatDong bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'DOCGIA',@NV OUTPUT;
  IF NOT EXISTS(SELECT 1 FROM dbo.DocGia WITH(UPDLOCK,HOLDLOCK) WHERE MaDG=@MaDG)
  BEGIN
   INSERT dbo.DocGia(MaDG,HanThe,HoTen,NgaySinh,GioiTinh,DiaChi,DienThoai,Email,HoatDong) VALUES(@MaDG,@HanThe,@HoTen,@NgaySinh,@GioiTinh,@DiaChi,@DienThoai,@Email,@HoatDong);
   
  END
  ELSE
  BEGIN
   UPDATE dbo.DocGia SET HanThe=@HanThe,HoTen=@HoTen,NgaySinh=@NgaySinh,GioiTinh=@GioiTinh,DiaChi=@DiaChi,DienThoai=@DienThoai,Email=@Email,HoatDong=@HoatDong WHERE MaDG=@MaDG;
   IF @@ROWCOUNT<>1 THROW 51021,N'Không có mã cần sửa.',1;
  END
  SELECT @MaDG AS MaDG;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_LuuNhanVien @MaNV varchar(15), @HoTen nvarchar(100), @DienThoai varchar(15), @Email varchar(150), @HoatDong bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'QUANTRI',@NV OUTPUT;
  IF @MaNV=@NV AND @HoatDong=0 THROW 51029,N'Không tự ngừng hồ sơ quản trị.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.NhanVien WITH(UPDLOCK,HOLDLOCK) WHERE MaNV=@MaNV)
  BEGIN
   INSERT dbo.NhanVien(MaNV,HoTen,DienThoai,Email,HoatDong) VALUES(@MaNV,@HoTen,@DienThoai,@Email,@HoatDong);
   
  END
  ELSE
  BEGIN
   UPDATE dbo.NhanVien SET HoTen=@HoTen,DienThoai=@DienThoai,Email=@Email,HoatDong=@HoatDong WHERE MaNV=@MaNV;
   IF @@ROWCOUNT<>1 THROW 51021,N'Không có mã cần sửa.',1;
  END
  SELECT @MaNV AS MaNV;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_LuuTaiKhoan @TenUser nvarchar(128), @MaNV varchar(15), @MaVT varchar(15), @HoatDong bit, @MuoiMatKhau binary(16)=NULL, @BamMatKhau binary(32)=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'QUANTRI',@NV OUTPUT;
  IF (@MuoiMatKhau IS NULL AND @BamMatKhau IS NOT NULL) OR (@MuoiMatKhau IS NOT NULL AND @BamMatKhau IS NULL) THROW 51027,N'Cần truyền đủ dữ liệu mật khẩu.',1;
  IF @TenUser=CONVERT(nvarchar(128), SESSION_CONTEXT(N'TenUser')) AND (@MaVT<>'ADMIN' OR @HoatDong=0 OR @MaNV<>@NV)
   THROW 51028,N'Không tự thu hồi hoặc đổi định danh quản trị.',1;
  IF NOT EXISTS(SELECT 1 FROM dbo.TaiKhoan WITH(UPDLOCK,HOLDLOCK) WHERE TenUser=@TenUser)
  BEGIN
   IF @MuoiMatKhau IS NULL OR @BamMatKhau IS NULL THROW 51027,N'Cần đặt mật khẩu cho tài khoản mới.',1;
   INSERT dbo.TaiKhoan(TenUser,MaNV,MaVT,HoatDong,MuoiMatKhau,BamMatKhau) VALUES(@TenUser,@MaNV,@MaVT,@HoatDong,@MuoiMatKhau,@BamMatKhau);
   
  END
  ELSE
  BEGIN
   UPDATE dbo.TaiKhoan SET MaNV=@MaNV,MaVT=@MaVT,HoatDong=@HoatDong, MuoiMatKhau=COALESCE(@MuoiMatKhau,MuoiMatKhau), BamMatKhau=COALESCE(@BamMatKhau,BamMatKhau) WHERE TenUser=@TenUser;
   IF @@ROWCOUNT<>1 THROW 51021,N'Không có mã cần sửa.',1;
  END
  SELECT @TenUser AS TenUser;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_LuuMucPhat @MaMuc int, @NgayApDung date, @TreMoiNgay decimal(12,0), @PhiHong decimal(12,0), @PhiMat decimal(12,0), @HoatDong bit
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'CHINHSACH',@NV OUTPUT;
  IF @MaMuc IS NULL
  BEGIN
   INSERT dbo.MucPhat(NgayApDung,TreMoiNgay,PhiHong,PhiMat,HoatDong) VALUES(@NgayApDung,@TreMoiNgay,@PhiHong,@PhiMat,@HoatDong);
   SET @MaMuc=CONVERT(int,SCOPE_IDENTITY());
  END
  ELSE
  BEGIN
   UPDATE dbo.MucPhat SET NgayApDung=@NgayApDung,TreMoiNgay=@TreMoiNgay,PhiHong=@PhiHong,PhiMat=@PhiMat,HoatDong=@HoatDong WHERE MaMuc=@MaMuc;
   IF @@ROWCOUNT<>1 THROW 51021,N'Không có mã cần sửa.',1;
  END
  SELECT @MaMuc AS MaMuc;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

CREATE PROCEDURE dbo.usp_XemQuanTri 
AS
BEGIN
 SET NOCOUNT ON;
 SET XACT_ABORT ON;
 DECLARE @NV varchar(15);
 BEGIN TRY
  BEGIN TRANSACTION;
  EXEC dbo.usp_KiemTraQuyen 'QUANTRI',@NV OUTPUT;
  SELECT * FROM dbo.NhanVien;
  SELECT TenUser, MaNV, MaVT, HoatDong FROM dbo.TaiKhoan;
  SELECT * FROM dbo.VaiTro;
  COMMIT TRANSACTION;
 END TRY
 BEGIN CATCH
  IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
  THROW;
 END CATCH;
END;
GO

-- Dữ liệu trang chủ dùng chung cho bốn vai trò có quyền tra cứu.
CREATE OR ALTER PROCEDURE dbo.usp_TrangChu
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nv varchar(15);
    EXEC dbo.usp_KiemTraQuyen 'TRACUU', @nv OUTPUT;
    SELECT MaDauSach, TenSach, TongDangKy, SanSang, DangMuon, Hong, Mat, Ngung
    FROM dbo.v_TonKho ORDER BY TenSach;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_ChiTietDauSach @MaDauSach varchar(15)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @nv varchar(15);
    EXEC dbo.usp_KiemTraQuyen 'TRACUU', @nv OUTPUT;
    SELECT MaDauSach, TenSach, MaTL, TenNXB, TacGia, NamXB, HoatDong
    FROM dbo.DauSach WHERE MaDauSach=@MaDauSach;
    SELECT MaBanSao, TrangThai FROM dbo.BanSao WHERE MaDauSach=@MaDauSach ORDER BY MaBanSao;
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_CapNhatBanSao
    @Them bit, @MaBanSao varchar(40), @MaDauSach varchar(15), @TrangThai varchar(12)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @nv varchar(15), @TonTai bit=0;
        EXEC dbo.usp_KiemTraQuyen 'BOSUNG', @nv OUTPUT;
        SELECT @TonTai=1 FROM dbo.BanSao WITH (UPDLOCK,HOLDLOCK) WHERE MaBanSao=@MaBanSao;
        IF @Them=@TonTai THROW 51302,N'Mã bản sao đã tồn tại hoặc bản sao cần sửa không còn tồn tại.',1;
        EXEC dbo.usp_LuuBanSao @MaBanSao,@MaDauSach,@TrangThai;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_CapNhatDauSach
    @Them bit, @MaDauSach varchar(15), @TenSach nvarchar(200), @MaTL int,
    @TenNXB nvarchar(150), @TacGia nvarchar(250), @NamXB smallint, @HoatDong bit
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @NV varchar(15), @TonTai bit=0;
        EXEC dbo.usp_KiemTraQuyen 'BOSUNG', @NV OUTPUT;
        SELECT @TonTai=1 FROM dbo.DauSach WITH (UPDLOCK,HOLDLOCK) WHERE MaDauSach=@MaDauSach;
        IF @Them=@TonTai THROW 51300,N'Mã sách đã tồn tại hoặc sách cần sửa không còn tồn tại.',1;
        EXEC dbo.usp_LuuDauSach @MaDauSach,@TenSach,@MaTL,@TenNXB,@TacGia,@NamXB,@HoatDong;
        COMMIT;
    END TRY
    BEGIN CATCH
        IF XACT_STATE()<>0 ROLLBACK;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_TheLoai
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NV varchar(15);
    EXEC dbo.usp_KiemTraQuyen 'TRACUU', @NV OUTPUT;
    SELECT MaTL, TenTL, HoatDong FROM dbo.TheLoai ORDER BY TenTL;
END;
GO
INSERT dbo.VaiTro(MaVT,TenVT) VALUES
('ADMIN',N'Quản trị viên'),('THUTHU',N'Thủ thư'),
('BOSUNG',N'Nhân viên bổ sung sách'),('THONGKE',N'Cán bộ thống kê');
INSERT dbo.NhanVien(MaNV,HoTen) VALUES
('NV01',N'Nguyễn Minh Châu'),('NV02',N'Trần Thu Trang'),
('NV03',N'Lê Hoàng Anh'),('NV04',N'Phạm Khánh Linh');
INSERT dbo.TheLoai(TenTL) VALUES (N'Văn học'),(N'Kinh tế'),(N'Công nghệ');
DECLARE @VanHoc int=(SELECT MaTL FROM dbo.TheLoai WHERE TenTL=N'Văn học');
DECLARE @KinhTe int=(SELECT MaTL FROM dbo.TheLoai WHERE TenTL=N'Kinh tế');
DECLARE @CongNghe int=(SELECT MaTL FROM dbo.TheLoai WHERE TenTL=N'Công nghệ');
INSERT dbo.DauSach(MaDauSach,TenSach,MaTL,TenNXB,TacGia,NamXB)
VALUES ('DS01',N'Nhà Giả Kim',@VanHoc,N'Nhà xuất bản Hội Nhà Văn',N'Paulo Coelho',2020),
       ('DS02',N'Kinh tế học cơ bản',@KinhTe,NULL,NULL,2023),
       ('DS03',N'Nhập môn lập trình C#',@CongNghe,NULL,NULL,2024);
INSERT dbo.BanSao(MaBanSao,MaDauSach)
VALUES ('SK_NhaGiaKim_01','DS01'),('SK_NhaGiaKim_02','DS01'),('SK_NhaGiaKim_03','DS01'),
       ('SK_KinhTe_01','DS02'),('SK_KinhTe_02','DS02'),
       ('SK_CSharp_01','DS03'),('SK_CSharp_02','DS03');
INSERT dbo.DocGia(MaDG,HanThe,HoTen,NgaySinh,GioiTinh)
VALUES ('DG01',DATEADD(year,1,CONVERT(date,GETDATE())),N'Nguyễn Minh An','20040110',N'Nam'),
       ('DG02',DATEADD(year,1,CONVERT(date,GETDATE())),N'Trần Thu Hà','20050512',N'Nữ');
INSERT dbo.MucPhat(NgayApDung,TreMoiNgay,PhiHong,PhiMat)
VALUES (CONVERT(date,GETDATE()), 3000, 30000, 100000);
INSERT dbo.TaiKhoan(TenUser,MaNV,MaVT,MuoiMatKhau,BamMatKhau) VALUES (N'admin','NV01','ADMIN',0xBC3BB2B921C061BAF769B05C855C6435,0xFEC3BE16F8A180DAE771DE9F7F1F1087C1FC733B0181971253805E288576F97F);
INSERT dbo.TaiKhoan(TenUser,MaNV,MaVT,MuoiMatKhau,BamMatKhau) VALUES (N'de05_thuthu','NV02','THUTHU',0xC8B06526E5CA031ADA5A79F04731B646,0xBCF62CA6339493E6210F6CB1D95BC89CFF7BA669C85802AFC189D1B73F2C0900);
INSERT dbo.TaiKhoan(TenUser,MaNV,MaVT,MuoiMatKhau,BamMatKhau) VALUES (N'de05_bosung','NV03','BOSUNG',0x6113AB7E4CB0AFB4AC3A4C00AD30DD7B,0x832803FA44489E53EC49DFC90FF292108883F19FD736F32510877F689A5DF9D3);
INSERT dbo.TaiKhoan(TenUser,MaNV,MaVT,MuoiMatKhau,BamMatKhau) VALUES (N'de05_thongke','NV04','THONGKE',0x3F61BA33F609D0CC42F080D3CA88D1FD,0xC838D664C9F3AC6BACEB84BC3088A521D90D9C5471FC0CDDA5FDDDFB34B36C11);
COMMIT TRANSACTION;
GO

Select * from dbo.DocGia