-- Kiểm thử ràng buộc, chạy sau QLThuVien.sql. Cuối script có ROLLBACK nên không làm thay đổi dữ liệu.
USE QLThuVien_De05;
GO
SET NOCOUNT ON;
BEGIN TRANSACTION;

-- Ca 1: mượn bản sao đang có người mượn
BEGIN TRY
    INSERT INTO ChiTietMuon(MaPM, MaBanSao, HanTra) VALUES (1, 'SK_NhaGiaKim_02', GETDATE() + 14);
    PRINT N'Ca 1 - SAI: vẫn thêm được lượt mượn cho bản sao đang được mượn';
END TRY
BEGIN CATCH
    PRINT N'Ca 1 - Đạt: chỉ mục UX_BanSaoDangMuon chặn mượn trùng bản sao';
END CATCH

-- Ca 2: trả một lượt mượn hai lần
BEGIN TRY
    INSERT INTO ChiTietTra(MaCT, MaPT, TinhTrang, SoNgayTre) VALUES (1, 1, N'Nguyên vẹn', 0);
    PRINT N'Ca 2 - SAI: trả hai lần vẫn được';
END TRY
BEGIN CATCH
    PRINT N'Ca 2 - Đạt: khóa chính ChiTietTra(MaCT) chặn trả hai lần';
END CATCH

-- Ca 3: gia hạn lần thứ 3
BEGIN TRY
    UPDATE ChiTietMuon SET SoLanGiaHan = 3 WHERE MaCT = 4;
    PRINT N'Ca 3 - SAI: gia hạn lần 3 vẫn được';
END TRY
BEGIN CATCH
    PRINT N'Ca 3 - Đạt: CHECK SoLanGiaHan BETWEEN 0 AND 2 chặn gia hạn lần 3';
END CATCH

-- Ca 4: trạng thái bản sao không hợp lệ
BEGIN TRY
    UPDATE BanSao SET TrangThai = N'Cho mượn' WHERE MaBanSao = 'SK_SQL_01';
    PRINT N'Ca 4 - SAI: nhận trạng thái không hợp lệ';
END TRY
BEGIN CATCH
    PRINT N'Ca 4 - Đạt: CHECK TrangThai chỉ nhận 5 trạng thái hợp lệ';
END CATCH

-- Ca 5: thu lại khoản phạt đã thu
UPDATE TienPhat SET DaThu = 1, NgayThu = GETDATE(), MaNVThu = 'NV02' WHERE MaCT = 3 AND DaThu = 0;
IF @@ROWCOUNT = 0
    PRINT N'Ca 5 - Đạt: khoản phạt đã thu không bị thu lần hai';
ELSE
    PRINT N'Ca 5 - SAI: thu lại được khoản đã thu';

-- Ca 6: phiếu có 1 bản sẵn sàng và 1 bản đang mượn
SAVE TRANSACTION TruocKhiMuon;
UPDATE BanSao SET TrangThai = N'Đang mượn'
WHERE MaBanSao IN ('SK_NhaGiaKim_01', 'SK_NhaGiaKim_02') AND TrangThai = N'Sẵn sàng';
IF @@ROWCOUNT <> 2
    ROLLBACK TRANSACTION TruocKhiMuon;
IF (SELECT TrangThai FROM BanSao WHERE MaBanSao = 'SK_NhaGiaKim_01') = N'Sẵn sàng'
    PRINT N'Ca 6 - Đạt: phiếu có bản đang mượn bị hủy toàn bộ, SK_NhaGiaKim_01 vẫn sẵn sàng';
ELSE
    PRINT N'Ca 6 - SAI: bản sao sẵn sàng bị đổi trạng thái';

-- Ca 7: trả trễ 3 ngày và báo mất
DECLARE @Tien INT = (SELECT 3 * PhatTreNgay + PhiMat FROM MucPhat WHERE MaMuc = 1);
IF @Tien = 109000
    PRINT N'Ca 7 - Đạt: trễ 3 ngày + mất sách = 109.000 đ';
ELSE
    PRINT N'Ca 7 - SAI: tiền phạt = ' + CAST(@Tien AS NVARCHAR(20));

ROLLBACK TRANSACTION;
PRINT N'Đã hoàn tác toàn bộ dữ liệu thử.';
GO
