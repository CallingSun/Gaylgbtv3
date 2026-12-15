# Quản lý thư viện – Đề 05

## Cài đặt

Cần SQL Server 2022 và một tài khoản Windows có quyền cài cơ sở dữ liệu. App mặc định kết nối CSDL QuanLyThuVien_De05_Moi trên instance .\SQLEXPRESS bằng Windows Authentication.

- Chạy CaiDat.cmd một lần từ thư mục dự án để tạo CSDL và nạp dữ liệu mẫu. Có thể mở Database/De05_QuanLyThuVien_SQL2022.sql bằng SSMS và chạy file này thay thế.
- Nếu dùng instance khác, truyền tên server làm đối số thứ hai và chỉnh Data Source trong App.config.
- Mở QuanLyThuVien.sln trong Visual Studio với workload .NET desktop và .NET Framework 4.8, sau đó nhấn F5.

## Tài khoản demo

| Tài khoản | Vai trò |
|---|---|
| de05_admin | Quản trị viên |
| de05_thuthu | Thủ thư |
| de05_bosung | Nhân viên bổ sung sách |
| de05_thongke | Cán bộ thống kê |

Mật khẩu của bốn tài khoản demo là **ThuVien@2026**. Đây là tài khoản trong bảng TaiKhoan. Ứng dụng xác thực bằng PBKDF2 SHA-256 với salt riêng từng tài khoản.

## Menu và sách

- **Hệ thống → Tổng quan** hiển thị số đầu sách, bản sẵn sàng và bản đang mượn. Chọn **Đăng xuất** để đổi vai trò.
- **Sách → Đầu sách và bản sao** cho phép Admin và Nhân viên bổ sung tìm, lọc, thêm, sửa và cho ngừng sử dụng. Thủ thư và Cán bộ thống kê truy cập **Tra cứu sách**.
- **Sách → Thể loại** cho phép thêm, sửa, ngừng sử dụng, tìm theo tên và lọc theo trạng thái.
- Trong trang đầu sách, chọn **Bản sao** để xem từng cuốn theo mã cá biệt. Khi thêm bản sao, chọn trạng thái kho phù hợp. Phiếu mượn quản lý trạng thái đang mượn.
- Sau khi cài, tìm **Nhà Giả Kim** để kiểm tra đầu sách mẫu và ba bản sao. Dùng một tài khoản tra cứu để kiểm tra quyền đọc, sau đó đổi sang de05_bosung để kiểm tra quyền cập nhật.

## Tích hợp các phần của nhóm

Các lớp Form/UserControl xử lý sự kiện và nhập liệu. Lớp Functions dùng ADO.NET với SqlConnection, SqlCommand, SqlDataAdapter và tham số SQL. Các thủ tục SQL kiểm tra tài khoản hoạt động và quyền của vai trò trước khi thao tác. Khi tích hợp một mục menu, kiểm tra quyền trong hàm xử lý hoặc tầng nghiệp vụ trước khi gọi cơ sở dữ liệu.

Script cơ sở dữ liệu giữ 14 bảng cùng thủ tục mượn, trả, gia hạn, thu phạt, báo cáo và các danh mục cho nhóm tích hợp. Tồn kho báo cáo là tồn tại thời điểm xem. Luồng mượn, trả và gia hạn dùng transaction. SQL giữ chỉ mục duy nhất trên các lượt mượn chưa đóng để chặn việc mượn trùng bản sao.

Các màn hình quản trị tài khoản, độc giả, mượn/trả, gia hạn, tiền phạt và báo cáo chi tiết thuộc các phần tích hợp của nhóm.
