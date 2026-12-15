# Quản lý thư viện – Đề 05

## Cài đặt

Cần SQL Server 2022 và một tài khoản Windows có quyền cài cơ sở dữ liệu. App mặc định kết nối CSDL QuanLyThuVien_De05_Moi trên instance .\SQLEXPRESS01 bằng Windows Authentication.

- Chạy CaiDat.cmd một lần từ thư mục dự án để tạo CSDL và nạp dữ liệu mẫu. Có thể mở Database/De05_QuanLyThuVien_SQL2022.sql bằng SSMS và chạy file này thay thế.
- Nếu dùng instance khác, truyền tên server làm đối số thứ hai và chỉnh Data Source trong App.config.
- Mở QuanLyThuVien.sln trong Visual Studio với workload .NET desktop và .NET Framework 4.8, sau đó nhấn F5.

## Tài khoản demo

| Tài khoản | Vai trò |
|---|---|
| admin | Quản trị viên |
| de05_thuthu | Thủ thư |
| de05_bosung | Nhân viên bổ sung sách |
| de05_thongke | Cán bộ thống kê |

Tài khoản **admin** dùng mật khẩu **123456** để demo. Ba tài khoản còn lại dùng mật khẩu **ThuVien@2026**. Đây là tài khoản trong bảng TaiKhoan. Ứng dụng xác thực bằng PBKDF2 SHA-256 với salt riêng từng tài khoản.

## Menu và sách

- **Hệ thống → Tổng quan** hiển thị số đầu sách, bản sẵn sàng và bản đang mượn. Chọn **Đăng xuất** để đổi vai trò.
- **Sách → Đầu sách và bản sao** cho phép Admin và Nhân viên bổ sung tìm, lọc, thêm, sửa và cho ngừng sử dụng. Thủ thư và Cán bộ thống kê truy cập **Tra cứu sách**.
- **Sách → Thể loại** cho phép thêm, sửa, ngừng sử dụng, tìm theo tên và lọc theo trạng thái.
- Trong trang đầu sách, chọn **Bản sao** để xem từng cuốn theo mã cá biệt. Khi thêm bản sao, chọn trạng thái kho phù hợp. Phiếu mượn quản lý trạng thái đang mượn.
- Sau khi cài, tìm **Nhà Giả Kim** để kiểm tra đầu sách mẫu và ba bản sao. Dùng một tài khoản tra cứu để kiểm tra quyền đọc, sau đó đổi sang de05_bosung để kiểm tra quyền cập nhật.

## Hóa đơn và doanh thu

- **Phiếu mượn** và **Phiếu trả** cho phép Admin, Thủ thư và Cán bộ thống kê tra cứu, xem chi tiết và in phiếu 0 đ từ dữ liệu đã ghi nhận. Tìm theo mã phiếu, thẻ, tên độc giả, tên sách hoặc mã bản sao. Mỗi lần trả có một phiếu riêng, kể cả khi trả một phần.
- **Doanh thu và lượt mượn trả** có bảy tab. Mặc định kỳ báo cáo bắt đầu từ ngày 01/01 năm nay đến hôm nay. Tab Doanh thu chỉ tính tiền phạt thực thu. Hai tab Mượn trả theo ngày và theo tháng đếm số phiếu và số bản sao theo ngày mượn hoặc ngày trả tương ứng. Mỗi độc giả mượn được đếm một lần trong tháng, chỉ xét các ngày thuộc kỳ đã chọn.
- **Top 10 sách** xếp theo lượt mượn trong kỳ. **Quá hạn cuối kỳ** tính các bản chưa trả vào cuối ngày chốt, kể cả sách mượn từ kỳ trước. **Kho hiện tại** luôn phản ánh thời điểm xem. **Đã trả trễ** chỉ liệt kê sách trả sau hạn và có ngày trả nằm trong kỳ. Tiền phạt trên tab này có thể chưa thu.
- Ví dụ với thẻ DEMO_PHAT, tìm Nhà Giả Kim rồi bấm **In phiếu**. Phiếu vẫn có đủ hai bản sao. Phí mượn trả là 0 đ, các khoản phạt hỏng và mất sách có biên lai riêng.

- **Hóa đơn và doanh thu → Hóa đơn tiền phạt** cho phép Admin, Thủ thư và Cán bộ thống kê tìm theo độc giả, sách hoặc mã hóa đơn, lọc trạng thái và xem chi tiết. Mặc định chỉ hiện khoản chưa thu. Nhấn **Hiện tất cả** để xóa bộ lọc. Gõ `PM1` để tìm theo phiếu mượn hoặc `HD1` để tìm theo mã hóa đơn. Tổng đã thu và chưa thu chỉ tính các dòng đang hiển thị. Admin và Thủ thư được xác nhận thu tiền. Chỉ hóa đơn đã thu mới in được biên lai.
- Mỗi khoản phạt có một mã hóa đơn chính là `TienPhat.MaCT`. Một phiếu trả có thể gồm nhiều quyển được thanh toán khác ngày. Tách theo từng khoản giúp ghi nhận đúng ngày và người thu qua `usp_ThuPhat`, đồng thời chặn thu trùng.
- **Hóa đơn và doanh thu → Doanh thu và lượt mượn trả** dành cho Admin và Cán bộ thống kê. Chọn khoảng ngày để xem tổng tiền đã thu theo ngày, gồm phạt trễ, hỏng và mất. Cả hai ngày đầu và cuối đều tính theo `NgayThu`. Khoản chưa thu và tiền tạm tính trước khi trả sách không tính vào doanh thu.
- Nhân viên bổ sung sách không có quyền vào các màn hình này. Ứng dụng kiểm tra quyền trong lớp `Functions` và kiểm tra lại tài khoản bằng `usp_KiemTraQuyen` trên SQL Server.

### Chạy thử

1. Nếu chưa có tiền phạt và cần dữ liệu minh họa, có thể chạy riêng `Database/DemoThuPhat.sql` trong cửa sổ mới của SSMS trên đúng máy chủ. Script ghi vào CSDL, thêm thẻ `DEMO_PHAT`, hai bản sao riêng và giao dịch mượn, trả, thu. Thống kê sẽ bao gồm dữ liệu này. Chạy lại khi đã có thẻ sẽ giữ nguyên dữ liệu.
2. Nhấn F5, đăng nhập bằng `admin`, mở **Hóa đơn và doanh thu → Hóa đơn tiền phạt**, nhấn **Hiện tất cả** và tìm `DEMO_PHAT`. Với mức phạt ban đầu, sách hỏng đã thu 30.000 đ, sách mất chưa thu 100.000 đ. Chọn dòng đã thu để xem trước biên lai. Có thể chọn Microsoft Print to PDF khi in.
3. Chọn dòng chưa thu và bấm **Thu tiền**. Sau khi xác nhận, nút thu bị khóa cho dòng đó. Mở **Hóa đơn và doanh thu → Doanh thu và lượt mượn trả → Hôm nay** để đối chiếu số tiền đã thu. Nếu thu cả hai khoản trong cùng ngày và không có giao dịch khác, tổng là 130.000 đ.

## Tích hợp các phần của nhóm

Các lớp Form/UserControl xử lý sự kiện và nhập liệu. Lớp Functions dùng ADO.NET với SqlConnection, SqlCommand, SqlDataAdapter và tham số SQL. Các thủ tục SQL kiểm tra tài khoản hoạt động và quyền của vai trò trước khi thao tác. Khi tích hợp một mục menu, kiểm tra quyền trong hàm xử lý hoặc tầng nghiệp vụ trước khi gọi cơ sở dữ liệu.

Script cơ sở dữ liệu giữ 14 bảng cùng thủ tục mượn, trả, gia hạn, thu phạt, báo cáo và các danh mục cho nhóm tích hợp. Tồn kho báo cáo là tồn tại thời điểm xem. Luồng mượn, trả và gia hạn dùng transaction. SQL giữ chỉ mục duy nhất trên các lượt mượn chưa đóng để chặn việc mượn trùng bản sao.

Các màn hình quản trị tài khoản, độc giả, lập giao dịch mượn/trả, gia hạn và mức phạt thuộc các phần tích hợp của nhóm.
