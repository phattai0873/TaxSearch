# Hướng Dẫn Cài Đặt và Sử Dụng Dự Án

Dự án tra cứu hành chính và thuế sử dụng công nghệ .NET Core 9.0, Angular, AI local với Ollama, và **Playwright** để scrape dữ liệu.

## 1. Yêu Cầu Hệ Thống
- **RAM**: Tối thiểu 10GB (Ollama: ~1.1GB, Model AI: ~5GB, Project: ~2-3GB).
- **Phần mềm**:
  - .NET SDK 9.0 (Bắt buộc phiên bản 9.0).
  - Node.js & npm.
  - SQL Server.
  - [Ollama](https://ollama.com/).

## 2. Cấu Hình AI (Ollama)
Model chạy local nên cần thực hiện đúng các bước sau:
1. **Tắt Ollama** ở khay hệ thống (hidden icons) nếu đang chạy.
2. Mở **Command Prompt (cmd)** và tải model AI:
   ```cmd
   ollama pull qwen2:1.5b
   hoặc 
   ollama run qwen2:1.5b
   ```
3. Mở một cửa sổ cmd khác và chạy lệnh để khởi động server:
   ```cmd
   ollama serve
   ```
   *Lưu ý: Giữ cửa sổ này mở trong suốt quá trình sử dụng để AI hoạt động.*

## 3. Cấu Hình Database (SQL Server)
1. **Cấu hình Server Name**: Quan trọng nhất là cần kiểm tra và chỉnh sửa tên **SQL Server** trong chuỗi kết nối (file `appsettings.json` của Backend) cho đúng với tên server máy bạn (ví dụ: `Server=YOUR_PC_NAME` hoặc `Server=.\SQLEXPRESS`).
2. Mở SQL Server Management Studio (SSMS) và **Xóa database** tên `search_hanhchinh_thue` nếu đã tồn tại (để tránh lỗi trùng lặp khi migration).
3. Sau khi chạy migration (ở bước Backend), hãy chạy file script `script_tracuu2.sql` (trong thư mục gốc).
   - **Mục đích**: Insert dữ liệu `WardMapping` để chuyển đổi hành chính từ 63 tỉnh thành (3 cấp: Xã/Phường, Quận/Huyện, Tỉnh/Thành phố) sang 34 tỉnh thành (2 cấp: Xã/Phường, Tỉnh/Thành phố).
4. **Lưu ý quan trọng**: Sau khi có dữ liệu, bạn cần vào database chỉnh sửa thủ công Role của tài khoản thành Admin để có quyền truy cập đầy đủ.

## 4. Cài Đặt Backend (.NET Core 9.0)
1. Truy cập thư mục backend: `AdminTaxSearch-/AdminTaxSearch`.
2. Mở file `appsettings.json` và kiểm tra `ConnectionStrings`. Đảm bảo `Server` trỏ đúng đến SQL Server của bạn.
3. Chạy các lệnh sau để khởi tạo database:
   ```bash
   dotnet ef migrations add new
   dotnet ef database update
   ```
4. Chạy dự án và ghi lại địa chỉ cổng (Port) (ví dụ: `https://localhost:7215`).

## 5. Cài Đặt Frontend (Angular)
1. Truy cập thư mục frontend: `AdminTaxSearchFE1`.
2. Cấu hình kết nối Backend:
   - Mở file `src/app/environments/environment.ts`.
   - Chỉnh sửa đường dẫn API (`apiUrl`) đúng với cổng Backend đang chạy.
3. Cài đặt các thư viện và dependencies:
   ```bash
   npm install
   ng update @angular/core @angular/cli
   npm install leaflet @types/leaflet --save
   npm install xlsx@0.18.5
   npm audit fix
   ```
4. Chạy dự án:
   ```bash
   ng serve --open
   ```
5. Truy cập trình duyệt (thường là `http://localhost:4200`).

## 6. Các Lưu Ý Khác
- **Bản đồ**: Dự án có sử dụng Leaflet map, cần kết nối mạng để tải bản đồ nền.
- **Bộ nhớ**: Đảm bảo máy đủ RAM như khuyến nghị để tránh giật lag khi chạy model AI.
