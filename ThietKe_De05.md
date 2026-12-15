# Đề 05 — Hệ thống Quản Lí Thư Viện

## 1. Đặc tả chức năng và nghiệp vụ

Hệ thống viết bằng C# WinForms, ADO.NET và SQL Server. Các form kiểm tra dữ liệu người dùng nhập. Lớp `Functions` kết nối CSDL và thực thi câu lệnh SQL. Mỗi thao tác gọi `Functions.KiemTraQuyen()` để kiểm tra quyền trước khi ghi dữ liệu. Admin có toàn bộ quyền của các vai trò khác.

| Vai trò | Chức năng | Đầu vào | Đầu ra |
|---|---|---|---|
| Admin | Quản lí nhân viên, tài khoản, gán vai trò, biểu phí | Hồ sơ nhân viên; tên đăng nhập, mật khẩu, vai trò; biểu phí theo ngày áp dụng | Nhân viên, tài khoản được tạo/cập nhật; biểu phí áp dụng cho phiếu mới |
| Thủ thư | Quản lí độc giả (thẻ thư viện) | Mã thẻ, họ tên, ngày sinh, hạn thẻ, liên hệ | Hồ sơ và trạng thái thẻ |
| Thủ thư | Lập phiếu mượn, trả sách, gia hạn, ghi nhận hỏng/mất, thu phạt | Mã thẻ, các bản sao, hạn trả; các cuốn trả và tình trạng | Phiếu mượn, phiếu trả, hạn trả mới, khoản phạt |
| Nhân viên bổ sung sách | Quản lí thể loại, đầu sách, bản sao | Mã/tên thể loại; mã sách, tên sách, tác giả; mã cá biệt, tình trạng | Danh mục và số bản sao sẵn sàng |
| Cán bộ thống kê | Xem báo cáo theo kỳ | Từ ngày, đến ngày | Lượt mượn theo tháng, sách mượn nhiều, sách quá hạn, tồn kho, lượt trả trễ |

### Quy tắc nghiệp vụ

1. **Đầu sách và bản sao.** Một đầu sách có nhiều bản sao. Mỗi bản sao có mã cá biệt duy nhất. Chỉ bản sao *Sẵn sàng* của đầu sách đang sử dụng mới được đưa vào phiếu mượn. Bản sao *Đang mượn* tuyệt đối không được cho mượn lại. Nếu mọi bản sao của một đầu sách đều đang mượn, hệ thống báo hết sách sẵn có.
2. **Điều kiện mượn.**
   - Mỗi độc giả giữ tối đa 5 cuốn cùng lúc.
   - Hạn trả mặc định là 14 ngày. Hạn trả phải lớn hơn ngày mượn, không quá 30 ngày và không vượt hạn thẻ.
   - Thẻ bị khóa, hết hạn, đang có sách quá hạn hoặc còn nợ phạt thì không được mượn.
3. **Trả sách.**
   - Một phiếu mượn có thể trả nhiều đợt (trả một phần).
   - Mỗi lượt mượn chỉ được ghi nhận trả một lần.
   - Sách trả *Nguyên vẹn* trở về *Sẵn sàng*. Sách *Hỏng* hoặc *Mất* bị loại khỏi nguồn cho mượn.
4. **Gia hạn.**
   - Mỗi lượt mượn được gia hạn tối đa 2 lần, mỗi lần 7 ngày.
   - Chỉ gia hạn cuốn chưa trả, chưa quá hạn, hạn mới không vượt hạn thẻ, và độc giả không nợ phạt.
   - Mỗi lần gia hạn ghi lịch sử: hạn cũ, hạn mới, ngày gia hạn, người gia hạn.
5. **Tiền phạt.**
   - Tiền phạt = số ngày trễ × mức phạt/ngày, cộng phí hỏng hoặc phí mất nếu có.
   - Mức tiền lấy theo biểu phí gắn với phiếu lúc lập. Biểu phí đã dùng không được sửa số tiền.
   - Mỗi khoản phạt chỉ thu một lần.

## 2. Luồng màn hình

**Form chính** gồm thanh menu (Hệ thống, Danh mục, Mượn trả, Báo cáo, Quản trị), logo, tên chương trình và các nút mở nhanh chức năng. Menu và nút chỉ hiện những mục mà vai trò được dùng.

| Kịch bản | Thao tác trên WinForms | Kiểm tra và cập nhật CSDL |
|---|---|---|
| Mượn nhiều bản sao | Mượn trả → Lập phiếu mượn → nhập mã thẻ → **Kiểm tra thẻ** → chọn hạn trả → tìm sách → **Chọn >>** nhiều bản sao → **Lập phiếu mượn** | Kiểm tra thẻ, số cuốn, ngày. Trong **một Transaction**: thêm `PhieuMuon`, với từng cuốn `UPDATE BanSao … WHERE TrangThai = N'Sẵn sàng'` rồi thêm `ChiTietMuon`. Một cuốn không còn sẵn sàng thì **Rollback cả phiếu**. |
| Trả một phần | Mượn trả → Trả sách và gia hạn → chọn phiếu → tích các cuốn mang trả → chọn tình trạng → **Trả sách đã chọn** | Trong một Transaction: thêm `PhieuTra`; với từng cuốn `UPDATE ChiTietMuon SET DaTra = 1 WHERE … AND DaTra = 0`, thêm `ChiTietTra`, cập nhật `BanSao`, thêm `TienPhat` nếu có. Cuốn không tích vẫn *Đang mượn*. |
| Gia hạn | Chọn một cuốn chưa trả → **Gia hạn** → xác nhận | Kiểm tra số lần, quá hạn, hạn thẻ, nợ phạt. Trong một Transaction: cập nhật `HanTra`, `SoLanGiaHan` và thêm `GiaHan`. |
| Quá hạn, hỏng, mất | Cột Trạng thái hiện "Quá hạn" kèm số ngày trễ → trả với tình trạng phù hợp → Thu tiền phạt → **Xác nhận đã thu** | Tiền phạt tạo khi trả. Khi thu: `UPDATE TienPhat SET DaThu = 1 … WHERE DaThu = 0`. |

### Trạng thái dữ liệu

| Hồ sơ | Trạng thái hợp lệ | Thời điểm thay đổi |
|---|---|---|
| Bản sao | Sẵn sàng, Đang mượn, Hỏng, Mất, Ngừng lưu hành | Lập phiếu → Đang mượn. Trả → theo tình trạng trả. Nhân viên bổ sung chỉ đổi các trạng thái khác *Đang mượn*. |
| Lượt mượn (`ChiTietMuon`) | Đang mượn (DaTra = 0), Quá hạn (DaTra = 0 và HanTra < hôm nay), Đã trả (DaTra = 1) | DaTra = 1 khi Transaction trả sách Commit. |
| Phiếu mượn | Đang mượn, Trả một phần, Đã trả hết | Tính từ số dòng đã trả của phiếu. |
| Phiếu trả | Đã ghi nhận | Có hiệu lực khi Transaction trả Commit. Một phiếu trả gồm các cuốn trả cùng đợt. |
| Khoản phạt | Chưa thu, Đã thu | Tạo khi trả có phát sinh phí. Chuyển *Đã thu* khi thủ thư xác nhận. |

## 3. Thiết kế CSDL (14 bảng)

```mermaid
erDiagram
    TheLoai ||--o{ DauSach : phan_loai
    DauSach ||--o{ BanSao : co
    NhanVien ||--o| TaiKhoan : su_dung
    VaiTro ||--o{ TaiKhoan : phan_quyen
    DocGia ||--o{ PhieuMuon : muon
    NhanVien ||--o{ PhieuMuon : lap
    MucPhat ||--o{ PhieuMuon : ap_dung
    PhieuMuon ||--|{ ChiTietMuon : gom
    BanSao ||--o{ ChiTietMuon : duoc_muon
    ChiTietMuon ||--o{ GiaHan : gia_han
    PhieuMuon ||--o{ PhieuTra : tra_nhieu_dot
    PhieuTra ||--|{ ChiTietTra : gom
    ChiTietMuon ||--o| ChiTietTra : ket_thuc
    ChiTietTra ||--o| TienPhat : phat_sinh
```

| Bảng | Khóa chính | Khóa ngoại | Ghi chú |
|---|---|---|---|
| TheLoai | MaTL | — | HoatDong: đang sử dụng |
| DauSach | MaDauSach | MaTL → TheLoai | |
| BanSao | MaBanSao | MaDauSach → DauSach | CHECK 5 trạng thái |
| DocGia | MaDG | — | HanThe, HoatDong |
| MucPhat | MaMuc | — | PhatTreNgay, PhiHong, PhiMat |
| NhanVien | MaNV | — | |
| VaiTro | MaVT | — | ADMIN, THUTHU, BOSUNG, THONGKE |
| TaiKhoan | TenDangNhap | MaNV → NhanVien, MaVT → VaiTro | MatKhau băm SHA-256 |
| PhieuMuon | MaPM | MaDG, MaNV, MaMuc | |
| ChiTietMuon | MaCT | MaPM → PhieuMuon, MaBanSao → BanSao | HanTra, SoLanGiaHan (0–2), DaTra |
| GiaHan | MaGH | MaCT → ChiTietMuon, MaNV | HanCu, HanMoi |
| PhieuTra | MaPT | MaPM → PhieuMuon, MaNV | NgayTra |
| ChiTietTra | MaCT | MaCT → ChiTietMuon, MaPT → PhieuTra | TinhTrang, SoNgayTre |
| TienPhat | MaCT | MaCT → ChiTietTra, MaNVThu → NhanVien | TienTre, TienBoiThuong, DaThu |

Ràng buộc bảo vệ nghiệp vụ ngay trong CSDL:
- `UX_BanSaoDangMuon`: chỉ mục duy nhất trên `ChiTietMuon(MaBanSao) WHERE DaTra = 0`. Một bản sao chỉ có tối đa một lượt mượn chưa trả.
- Khóa chính `ChiTietTra(MaCT)`: một lượt mượn chỉ trả một lần.
- Khóa chính `TienPhat(MaCT)`: một lượt trả có tối đa một khoản phạt.
- `CHECK SoLanGiaHan BETWEEN 0 AND 2`: không gia hạn quá 2 lần.

## 4. Kiểm thử và hướng phát triển

| Ca kiểm thử | Cách thử | Kết quả mong đợi |
|---|---|---|
| Mã thẻ để trống | Bấm Lập phiếu khi chưa nhập mã | Báo "Mã thẻ độc giả không được để trống" |
| Hạn trả ≤ ngày mượn | Chọn hạn trả bằng hôm nay | Báo "Ngày hẹn trả phải lớn hơn ngày mượn" |
| Thẻ hết hạn / có sách quá hạn | Thẻ DG03 / DG02 | Từ chối lập phiếu |
| Mượn 2 bản sao sẵn sàng | DG04 mượn SK_NhaGiaKim_01 và 03 | Một phiếu 2 dòng, 2 bản chuyển *Đang mượn* |
| Hết bản sao | Sau ca trên, tìm "Nhà Giả Kim" | Báo đầu sách có nhưng hết bản sẵn sàng |
| Phiếu có bản đang mượn | `KiemThu.sql` ca 6 | Cả phiếu bị hủy, bản sẵn sàng giữ nguyên |
| Hai thủ thư chọn cùng một cuốn | Mở 2 cửa sổ ứng dụng, cùng chọn một cuốn rồi lập phiếu | Phiếu thứ hai báo bản sao không còn sẵn sàng và Rollback |
| Trả một trong hai cuốn | Tích 1 cuốn và trả | Phiếu *Trả một phần*, cuốn còn lại vẫn *Đang mượn* |
| Trả lại cuốn đã trả | Dòng đã trả không tích được; `KiemThu.sql` ca 2 | Bị chặn |
| Trả trễ nhiều ngày và báo mất | DG02 trễ 6 ngày, trả với *Mất* | Phạt 6 × 3.000 + 100.000 = 118.000 đ |
| Gia hạn lần 3 / khi đã quá hạn | Bấm Gia hạn lần 3; gia hạn cuốn của DG02 | Bị từ chối, hạn giữ nguyên |
| Thu phạt lần hai | Thu lại khoản đã thu; `KiemThu.sql` ca 5 | Bị chặn |
| Sai quyền | Đăng nhập *bosung* | Không thấy menu Mượn trả. Mọi nút xử lý đều gọi `KiemTraQuyen()` nên vẫn bị chặn nếu được gọi |
| Báo cáo theo kỳ | Từ ngày > Đến ngày | Báo lỗi khoảng ngày |

**Hướng phát triển:**
- Quét mã vạch bản sao bằng máy quét.
- Gửi email nhắc hạn trả cho độc giả.
- Xuất báo cáo ra Excel/PDF.
- Đặt trước sách khi hết bản sao.
- Tách tầng truy cập dữ liệu riêng hoặc dùng Entity Framework khi hệ thống lớn hơn, nhiều máy trạm.
