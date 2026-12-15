# Quản Lí Thư Viện – Bài tập lớn Đề 05

Ứng dụng C# WinForms (.NET Framework 4.8) + ADO.NET + SQL Server. Cách tổ chức dựa trên giáo trình Lập trình .NET (lớp `Functions` dùng chung, mỗi chức năng một Form thiết kế bằng Designer) nhưng chỉnh cho chuẩn hơn: mọi câu SQL dùng tham số `SqlParameter`, nghiệp vụ mượn/trả dùng `SqlTransaction`, phân quyền kiểm tra ở từng thao tác.

## 1. Cài đặt

1. **Tạo CSDL**: mở `Database\QLThuVien.sql` bằng SQL Server Management Studio rồi bấm **Execute (F5)**. Script tạo CSDL `QLThuVien_De05` gồm 14 bảng và đầy đủ dữ liệu mẫu.
   Lưu ý: script sẽ xóa và tạo lại CSDL `QLThuVien_De05` nếu đã có.
2. **Sửa chuỗi kết nối** trong `App.config` nếu SQL Server của bạn không phải `.\SQLEXPRESS`.
3. Mở `QuanLyThuVien.sln` bằng Visual Studio, bấm **F5**.
4. (Tùy chọn) Chạy `Database\KiemThu.sql` trong SSMS để kiểm tra các ràng buộc. Script tự hoàn tác dữ liệu thử.

## 2. Tài khoản mẫu

Mật khẩu chung: **123456**

| Tên đăng nhập | Vai trò | Được dùng |
|---|---|---|
| admin | Quản trị viên | Tất cả chức năng, nhân viên, tài khoản, biểu phí |
| thuthu | Thủ thư | Độc giả, lập phiếu mượn, trả sách, gia hạn, thu phạt; xem sách và biểu phí |
| bosung | Nhân viên bổ sung sách | Thể loại, đầu sách, bản sao |
| thongke | Cán bộ thống kê | Thống kê báo cáo; xem sách và biểu phí |

Dữ liệu mẫu có sẵn:
- 6 thể loại, 13 đầu sách, 28 bản sao;
- 8 độc giả, gồm các trường hợp quá hạn, nợ phạt, thẻ hết hạn và thẻ bị khóa;
- 17 phiếu mượn trải đều 5 tháng gần nhất, nên báo cáo có số liệu ngay.

## 3. Cấu trúc dự án

```
Class\Functions.cs        Lớp dùng chung: kết nối, truy vấn, phân quyền, transaction
Forms\frmDangNhap         Đăng nhập (mật khẩu băm SHA-256)
Forms\frmMain             Form chính: menu và các nút chức năng
Forms\frmTheLoai          Danh mục thể loại
Forms\frmDauSach          Danh mục đầu sách (nút "Xem bản sao")
Forms\frmBanSao           Danh mục bản sao (mã cá biệt)
Forms\frmDocGia           Độc giả (thẻ thư viện)
Forms\frmMucPhat          Mức phạt
Forms\frmLapPhieuMuon     Lập phiếu mượn nhiều bản sao  (Transaction)
Forms\frmTraSach          Trả sách một phần, báo hỏng/mất, gia hạn  (Transaction)
Forms\frmTienPhat         Thu tiền phạt
Forms\frmBaoCao           5 báo cáo thống kê dạng bảng, lọc theo khoảng ngày
Forms\frmNhanVien         Nhân viên
Forms\frmTaiKhoan         Tài khoản và phân quyền
Database\QLThuVien.sql    Tạo 14 bảng + dữ liệu mẫu
Database\KiemThu.sql      Kiểm thử ràng buộc
Images\logo.png, logo.ico Logo
```

## 4. Lớp Functions

| Hàm | Tác dụng |
|---|---|
| `Connect()`, `Disconnect()` | Mở / đóng kết nối dùng chung `Conn` |
| `GetDataToTable(sql, thamSo...)` | Chạy SELECT, trả về `DataTable` để đổ vào DataGridView |
| `GetFieldValues(sql, thamSo...)` | Lấy một giá trị (ví dụ COUNT) |
| `CheckKey(sql, thamSo...)` | Kiểm tra trùng mã |
| `RunSql(sql, thamSo...)` | Chạy INSERT / UPDATE, trả về `true` nếu thành công |
| `RunSqlDel(sql, thamSo...)` | Chạy DELETE, báo dễ hiểu khi vướng khóa ngoại (lỗi 547) |
| `FillCombo(sql, cbo, ma, ten)` | Đổ dữ liệu vào ComboBox |
| `RunSqlTran(tran, sql, ...)`, `GetFieldValuesTran(tran, sql, ...)` | Chạy lệnh bên trong `SqlTransaction`, không tự bắt lỗi để form Rollback |
| `CoQuyen(cn)`, `KiemTraQuyen(cn)` | Phân quyền theo vai trò |
| `MaHoaMatKhau(mk)` | Băm mật khẩu SHA-256 |
| `DinhDangLuoi(dgv)`, `DatCot(...)` | Định dạng lưới thống nhất |

Ví dụ một câu lệnh có tham số:

```csharp
Functions.RunSql("UPDATE TheLoai SET TenTL = @Ten WHERE MaTL = @Ma",
    new SqlParameter("@Ten", txtTenTL.Text.Trim()),
    new SqlParameter("@Ma", txtMaTL.Text));
```

Các form danh mục chạy theo một luồng chung:
- **Chỉ xem**: ô nhập bị khóa. Chọn dòng nào trên lưới thì thông tin dòng đó hiện lên.
- **Thêm** hoặc **Sửa**: mở ô nhập và khóa lưới.
- **Lưu**: ghi vào CSDL. **Bỏ qua**: hủy, quay lại chế độ xem.
- **Xóa**: hỏi xác nhận trước khi xóa.

## 5. Phân quyền ở tầng xử lý

Menu được ẩn theo vai trò, nhưng **mỗi thao tác vẫn kiểm tra quyền trước khi chạy SQL**:

```csharp
private void btnLapPhieu_Click(object sender, EventArgs e)
{
    if (!Functions.KiemTraQuyen("MUONTRA")) return;   // Nhân viên bổ sung sách bị chặn tại đây
    ...
}
```

## 6. Transaction trong nghiệp vụ mượn

```csharp
SqlTransaction tran = Functions.Conn.BeginTransaction();
try
{
    // Thêm PhieuMuon, lấy MaPM
    foreach (bản sao đã chọn)
    {
        // Chỉ đổi sang "Đang mượn" nếu bản sao còn "Sẵn sàng"
        if (Functions.RunSqlTran(tran, "UPDATE BanSao ... AND TrangThai = N'Sẵn sàng'", ...) == 0)
            throw new Exception("Bản sao không còn sẵn sàng");
        // Thêm ChiTietMuon
    }
    tran.Commit();
}
catch (Exception ex)
{
    tran.Rollback();   // Một cuốn lỗi thì hủy cả phiếu
}
```

Trả sách và gia hạn làm theo cùng cách. Ngoài ra CSDL còn hai lớp chặn:

- Chỉ mục `UX_BanSaoDangMuon` không cho một bản sao có hai lượt mượn chưa trả.
- Khóa chính `ChiTietTra(MaCT)` không cho trả một lượt mượn hai lần.

## 7. Kịch bản demo nhanh

1. Đăng nhập **bosung**: mở *Danh mục → Đầu sách*, chọn "Nhà Giả Kim" → **Xem bản sao**. Có 3 bản: 01 sẵn sàng, 02 đang mượn, 03 sẵn sàng. Menu Mượn trả bị ẩn.
2. Đăng nhập **thuthu** → *Mượn trả → Lập phiếu mượn*:
   - Thẻ `DG02` (hoặc `DG08`) bị từ chối vì đang có sách quá hạn.
   - Thẻ `DG05` bị từ chối vì còn tiền phạt chưa nộp.
   - Thẻ `DG03` bị từ chối vì thẻ hết hạn, `DG07` vì thẻ bị khóa.
   - Thẻ `DG04` hợp lệ. Tìm "Nhà Giả Kim": chỉ còn 01 và 03 (bản 02 đang được DG01 mượn nên không hiện). Chọn cả hai, lập phiếu.
   - Tìm lại "Nhà Giả Kim": hệ thống báo hết bản sao sẵn sàng.
3. *Trả sách và gia hạn*: mở phiếu của DG04, tích **một** cuốn → Trả (trả một phần). Chọn cuốn còn lại → **Gia hạn** (bấm 3 lần: lần 3 bị từ chối).
4. Mở phiếu của DG02 (quá hạn 6 ngày), tích cuốn → chọn tình trạng **Mất** → Trả. Tiền phạt = 6 × 3.000 + 100.000 = 118.000 đ. Sang *Thu tiền phạt* để xác nhận thu (thu lần hai bị chặn). Khoản 9.000 đ của DG05 cũng đang chờ thu.
5. Đăng nhập **thongke** → *Báo cáo*: xem lượt mượn theo tháng, sách mượn nhiều, quá hạn, tồn kho, trả trễ.
