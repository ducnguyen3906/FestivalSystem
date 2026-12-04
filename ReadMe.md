# Hướng dẫn chạy Festival System (Console + Windows Forms)

## 1. Chạy SQL Server bằng Docker (trên MacBook)

Mở **Terminal trên Mac** và chạy (1 dòng, đổi mật khẩu nếu muốn, phải có chữ hoa, chữ thường, số, ký tự đặc biệt):

```
docker run --platform linux/amd64 -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Fest!val2026" -p 1433:1433 --name festival-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

- Docker Desktop -> Settings -> General: bật **"Use Rosetta for x86_64/amd64 emulation on Apple Silicon"** (máy M1 cần cái này).
- Kiểm tra container đang chạy: `docker ps` (phải thấy `festival-sql`).
- Nếu container tự tắt: `docker logs festival-sql` để xem lỗi (thường do mật khẩu yếu).
- Lần sau mở lại máy: `docker start festival-sql`.

## 2. Lấy địa chỉ IP của Mac

Trên Mac, Terminal: `ipconfig getifaddr en0` (hoặc System Settings -> Wi-Fi -> Details).
Ví dụ ra `192.168.1.25`.

Kiểm tra từ máy ảo Windows (PowerShell):
`Test-NetConnection 192.168.1.25 -Port 1433`  -> phải thấy `TcpTestSucceeded : True`.

## 3. Tạo database bằng SSMS (trong máy ảo Windows)

1. Connect: Server name = `192.168.1.25,1433` (IP của bạn, dấu phẩy rồi port), Authentication = SQL Server Authentication, Login = `sa`, Password = mật khẩu ở bước 1, tick **Trust server certificate**.
2. File -> Open -> `databasescheme.sql` -> **Execute (F5)**.
3. File -> Open -> `sampledata.sql` -> **Execute (F5)**.
4. Kiểm tra: `USE FestivalDB; SELECT * FROM Person;` -> phải thấy 6 người.

(Muốn làm lại từ đầu: chạy lại 2 file theo đúng thứ tự, script tự xóa database cũ.)

## 4. Mở project

1. Copy cả thư mục `FestivalSystem` vào máy ảo, mở `FestivalSystem.slnx` bằng Visual Studio 2026.
2. Mở `FestivalSystem.Data/Common/DbConfig.cs`, sửa **IP** và **Password** cho đúng.
3. Visual Studio tự tải thư viện `Microsoft.Data.SqlClient` (cần có internet trong máy ảo).
4. Chọn project để chạy: chuột phải `FestivalSystem.Presentation` (Console) hoặc `FestivalSystem.WindowsForm` -> **Set as Startup Project** -> **Ctrl + F5**.

Nếu thiếu Windows Forms: Visual Studio Installer -> cài workload **".NET desktop development"**.

## 5. Cấu trúc (4 project)

| Project | Vai trò |
|---|---|
| `FestivalSystem.Data` | **Model** (`Entities`: Person cha; Performer, Crew, Vendor con) và **Data Access** (`Repositories`: toàn bộ SQL nằm ở `PersonRepository.cs`). `Common` có `DbConfig` (chuỗi kết nối) và `InputHelper` |
| `FestivalSystem.BusinessLogic` | **Business layer**: `PersonService` chứa luật email trùng, đúng 2 genres, đúng 3 categories, giờ làm FullTime/PartTime |
| `FestivalSystem.Presentation` | **Console**: `Views` (chỉ in và đọc chữ), `Controllers` (xử lý menu, gọi service) |
| `FestivalSystem.WindowsForm` | Giao diện Windows Forms |

Chức năng thêm (extension): **tìm kiếm theo tên/email** (menu 6 / ô Search) và **xuất CSV** (menu 7 / nút Export CSV).

Muốn đổi số genres / categories bắt buộc: sửa 2 hằng số đầu file `PersonService.cs`.

## 6. Sửa giao diện Windows Forms bằng kéo thả

Trong `FestivalSystem.WindowsForm`, **double-click** `MainForm.cs` hoặc `PersonForm.cs` để mở màn hình thiết kế. Bạn có thể kéo nút, đổi chữ, đổi kích thước bằng chuột và cửa sổ Properties. Visual Studio tự cập nhật file `.Designer.cs`. Code xử lý khi bấm nút nằm trong `MainForm.cs` / `PersonForm.cs`.

Lưu ý: trong `PersonForm`, 3 panel (Performer / Crew / Vendor) nằm chồng lên nhau ở cùng một chỗ. Khi chạy chương trình chỉ hiện panel đúng với role. Muốn chọn panel ở màn hình thiết kế, dùng **View -> Other Windows -> Document Outline**.

## 7. Nộp bài

File zip `FestivalSystem_source.zip` chứa toàn bộ project (`.cs`, `.csproj`, `.slnx`) và 2 file `.sql`.
