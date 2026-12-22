# LEOCare Desktop

LEOCare Desktop là ứng dụng quản lý phòng khám tư nhân trên Windows.

## Công nghệ

- C# WinForms
- .NET Framework 4.7.2
- SQL Server
- ADO.NET

## Kiến trúc

Luồng xử lý chính:
`GUI → BLL → DAL → SQL Server`

Models:
Project chứa DTO được GUI, BLL và DAL sử dụng chung.

- **GUI:** giao diện WinForms và điều hướng chức năng.
- **BLL:** nghiệp vụ, kiểm tra dữ liệu và phân quyền.
- **DAL:** truy cập SQL Server bằng ADO.NET.
- **Models:** các đối tượng truyền dữ liệu dùng chung.
- **Database:** nơi lưu trữ dữ liệu của ứng dụng.

## Vai trò

- **Admin:** quản trị danh mục, tài khoản, lịch làm việc, lịch hẹn và theo dõi hoạt động khám bệnh.
- **Bác sĩ:** xem lịch khám, thực hiện buổi khám, xem lịch sử khám, kê đơn thuốc và xuất PDF phiếu khám.

## Chức năng chính

- **Admin:** Tổng quan; quản lý chuyên khoa, bác sĩ, bệnh nhân, tài khoản, thuốc; quản lý lịch làm việc, lịch hẹn; xem phiếu khám, đơn thuốc; thống kê và báo cáo.
- **Bác sĩ:** Tổng quan; lịch khám; quản lý buổi khám và bắt đầu khám; lịch sử khám; kê đơn thuốc; xem phiếu khám và xuất PDF phiếu khám.

## Cấu trúc solution

Solution `LEOCare.slnx` gồm 4 project:

- `LEOCare.GUI`: ứng dụng WinForms.
- `LEOCare.BLL`: xử lý nghiệp vụ.
- `LEOCare.DAL`: truy cập cơ sở dữ liệu.
- `LEOCare.Models`: các lớp DTO dùng chung.

## Mở và chạy

1. Mở `LEOCare.slnx` bằng Visual Studio (phiên bản hỗ trợ định dạng `.slnx`).
2. Nếu Visual Studio hiện hộp thoại cảnh báo *"This project was downloaded from the web"*, chọn **Trust and Continue** để mở solution.
3. Chọn cấu hình `Debug|AnyCPU` hoặc `Release|AnyCPU`.
4. Build solution và chạy project khởi động `LEOCare.GUI`.

## Kết nối SQL Server

- Chuỗi kết nối `LEOCareDb` trong `LEOCare.GUI\App.config` sử dụng Windows Integrated Security (`Integrated Security=True`), không lưu tài khoản hoặc mật khẩu SQL.
- Máy chạy ứng dụng cần có SQL Server và database `LEOCare_Desktop`; Windows login hiện tại phải có quyền truy cập database.
- Khi chạy từ source, cấu hình nằm trong `LEOCare.GUI\App.config`. Khi chạy bản build, cấu hình được đọc từ `LEOCare.GUI.exe.config` đặt cạnh file thực thi.
- Nếu máy không dùng instance mặc định `.\SQLEXPRESS`, sửa lại giá trị `Server=.\SQLEXPRESS` trong `App.config` (hoặc `LEOCare.GUI.exe.config` khi chạy file `.exe`) thành đúng tên SQL Server instance trên máy (ví dụ `.` hoặc `(local)`).

## Database

Database không được đóng gói cùng source code. Thư mục `Database\` chứa 3 script cài đặt; chạy lần lượt theo đúng thứ tự sau trên database mới:

| Thứ tự | File | Chức năng |
|---|---|---|
| 1 | `Database\01_CreateDatabase.sql` | Tạo database `LEOCare_Desktop` nếu chưa tồn tại; không xóa database đang có. |
| 2 | `Database\02_Schema.sql` | Tạo đầy đủ bảng, khóa chính, khóa ngoại, ràng buộc và chỉ mục, bao gồm filtered unique index cho lịch hẹn đang hiệu lực. |
| 3 | `Database\03_SeedDemo.sql` | Thêm 37 bản ghi demo trên 10 bảng; `LienHe` và `TinTuc` để trống. Chỉ chạy trên database vừa tạo schema và đang trống. |

### Tạo database và nạp dữ liệu demo bằng SSMS

1. Mở SQL Server Management Studio (SSMS), khuyến nghị chọn **Windows Authentication** và kết nối tới SQL Server instance dùng cho ứng dụng (mặc định trong `App.config` là `.\SQLEXPRESS`).
2. Mở và chạy `Database\01_CreateDatabase.sql` để tạo database `LEOCare_Desktop` (nếu database đã tồn tại, script bỏ qua bước tạo).
3. Trên thanh công cụ SSMS, chọn đúng database `LEOCare_Desktop` (có thể nhấn **Refresh** ở cửa sổ Object Explorer nếu chưa thấy database).
4. Mở và chạy lần lượt `Database\02_Schema.sql`, sau đó `Database\03_SeedDemo.sql`. Chạy từng file một, không chạy gộp cả ba file.
5. Script seed kiểm tra toàn bộ 12 bảng đang trống. Nếu database đã có dữ liệu, script sẽ dừng và báo lỗi; không chạy seed lần thứ hai trên database đã có dữ liệu. Nếu cần nạp lại dữ liệu demo, hãy dùng một database mới.

### Quyền truy cập & lưu ý khi chạy trên máy khác

- Ứng dụng kết nối SQL Server bằng Windows Authentication (`Integrated Security=True` trong `LEOCare.GUI\App.config`), không lưu tài khoản hoặc mật khẩu SQL.
- Windows login dùng để chạy SSMS cần có quyền tạo database (nếu database chưa tồn tại), tạo bảng và ghi dữ liệu.
- Trường hợp chạy 3 script SQL bằng tài khoản `sa` (SQL Server Authentication) trong SSMS, vẫn cần đảm bảo tài khoản Windows hiện tại có quyền truy cập đọc/ghi vào database `LEOCare_Desktop` để ứng dụng `LEOCare.GUI` kết nối được.
- Nếu SQL Server dùng instance khác `.\SQLEXPRESS`, cập nhật chuỗi kết nối `LEOCareDb` trong `LEOCare.GUI\App.config` (khi chạy từ source) hoặc `LEOCare.GUI.exe.config` (khi chạy bản build).

### Dữ liệu demo

- Seed chứa 37 bản ghi demo trên 10 bảng, giữ nguyên ID và quan hệ; `LienHe` và `TinTuc` để trống.
- Tài khoản demo được seed bằng hash/salt PBKDF2-SHA256 có sẵn; không có mật khẩu plaintext trong script.
- Mật khẩu plaintext của tài khoản demo chưa được xác nhận nên README không cung cấp mật khẩu demo (nếu cần tài khoản test khi chấm bài, vui lòng xem ghi chú đi kèm bài nộp).
- `AnhDaiDien` của bác sĩ trong seed được đặt `NULL` vì ảnh không đi kèm bộ SQL.
- Không đưa database thực tế hoặc dữ liệu người dùng lên repository.

### Tài khoản đăng nhập demo

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| **Admin** | `admin` | `admin123` |
| **Bác sĩ** | `BSThuHa` | `Thuha123` |
