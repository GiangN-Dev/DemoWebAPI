HỖ TRỢ CÀI ĐẶT ASP.NET CORE TRONG VISUAL STUDIO 2022

=== BƯỚC 1: MỞ PROJECT ===
1. Mở Visual Studio 2022
2. File → Open → Folder
3. Chọn thư mục StudentManagementAPI

=== BƯỚC 2: TẢI DEPENDENCIES ===
Visual Studio sẽ tự động nhận diện và tải các NuGet packages từ StudentManagementAPI.csproj

=== BƯỚC 3: BUILD ===
1. Nhấn Ctrl+Shift+B để Build Solution
2. Chờ build hoàn thành (thấy "Build successful")

=== BƯỚC 4: CHẠY ===
1. Nhấn F5 để chạy Debug
2. Trình duyệt sẽ mở trang Swagger UI
3. API URL: https://localhost:7001 hoặc http://localhost:5000

=== KIỂM KIỂM ĐỊNH ===
- Swagger UI: https://localhost:7001/swagger/index.html
- Danh sách sinh viên: https://localhost:7001/api/students
- Tìm kiếm: https://localhost:7001/api/students/search?query=Nguyễn

=== DOCKER ===
Để chạy bằng Docker:
1. docker build -t student-api:latest .
2. docker run -p 5000:5000 student-api:latest
