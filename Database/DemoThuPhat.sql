-- Tùy chọn khi demo. Thêm một thẻ, hai bản sao riêng và một lượt mượn/trả.
-- Chạy trong cửa sổ truy vấn mới. Chạy lại không phát sinh thêm hóa đơn.
USE QuanLyThuVien_De05_Moi;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF EXISTS (SELECT 1 FROM dbo.DocGia WHERE MaDG='DEMO_PHAT')
BEGIN
    PRINT N'Đã có thẻ DEMO_PHAT. Giữ nguyên dữ liệu.';
    RETURN;
END;

BEGIN TRY
    BEGIN TRANSACTION;
    EXEC sys.sp_set_session_context @key=N'TenUser', @value=N'de05_thuthu';

    INSERT dbo.DocGia(MaDG, HanThe, HoTen, NgaySinh, GioiTinh)
    VALUES ('DEMO_PHAT', DATEADD(year,1,GETDATE()), N'Lê Minh Anh (demo)', '20040312', N'Nữ');
    INSERT dbo.BanSao(MaBanSao, MaDauSach)
    VALUES ('DEMO_HONG','DS01'), ('DEMO_MAT','DS03');

    DECLARE @muon dbo.DSMuon, @tra dbo.DSTra, @pm int, @pt int, @maThu int;
    INSERT @muon VALUES ('DEMO_HONG'), ('DEMO_MAT');
    EXEC dbo.usp_MuonSach 'DEMO_PHAT', @muon, @pm OUTPUT;

    INSERT @tra(MaCT, KetQua)
    SELECT MaCT, CASE MaBanSao WHEN 'DEMO_HONG' THEN 'HONG' ELSE 'MAT' END
    FROM dbo.ChiTietMuon WHERE MaPM=@pm;
    EXEC dbo.usp_TraSach @pm, @tra, @pt OUTPUT;

    SELECT @maThu=MaCT FROM @tra WHERE KetQua='HONG';
    EXEC dbo.usp_ThuPhat @maThu;
    EXEC sys.sp_set_session_context @key=N'TenUser', @value=NULL;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    EXEC sys.sp_set_session_context @key=N'TenUser', @value=NULL;
    THROW;
END CATCH;

SELECT MaCT, MaDG, TenSach, KetQua, TongPhat, ThuPhat, NgayThu
FROM dbo.v_LuotMuon WHERE MaPM=@pm;
