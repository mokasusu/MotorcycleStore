# Motorcycle Store

Ứng dụng desktop quản lý cửa hàng xe máy, hỗ trợ quản lý danh mục và thực hiện các nghiệp vụ bán hàng, nhập hàng, hóa đơn và thống kê. Giao diện được xây dựng bằng Windows Forms; dữ liệu được lưu trên Microsoft SQL Server.

## Mục lục

- [Chức năng](#chức-năng)
- [Công nghệ](#công-nghệ)
- [Cấu trúc dự án](#cấu-trúc-dự-án)
- [Yêu cầu](#yêu-cầu)
- [Cài đặt và chạy](#cài-đặt-và-chạy)
- [Cơ sở dữ liệu](#cơ-sở-dữ-liệu)
- [Ghi chú](#ghi-chú)

## Chức năng

- Đăng nhập, đăng ký và hỗ trợ quên mật khẩu.
- Quản lý hàng xe, khách hàng, nhà cung cấp và nhân viên.
- Lập hóa đơn bán hàng và phiếu nhập hàng.
- Tra cứu hóa đơn, thông tin hàng hóa và giao dịch.
- Xem tổng quan, doanh thu, chi phí và các thống kê theo dữ liệu cửa hàng.
- Hỗ trợ xuất báo cáo Excel và PDF.

## Công nghệ

- C# và .NET 8
- Windows Forms
- Microsoft SQL Server và ADO.NET (`System.Data.SqlClient`)
- EPPlus, iTextSharp và thư viện biểu đồ Windows Forms

## Cấu trúc dự án

```text
MotorcycleStore/
├── Application/       # Dịch vụ nghiệp vụ, helper và DTO
├── Domain/            # Các entity của hệ thống
├── Infrastructure/    # Kết nối SQL Server và repository
├── Presentation/      # Form, màn hình và UserControl WinForms
├── DB/                # Script khởi tạo cơ sở dữ liệu
├── ProductImages/     # Ảnh sản phẩm
├── Program.cs         # Điểm bắt đầu ứng dụng
├── Quan_ly_ban_xe_may_2025.csproj
└── Quan_ly_ban_xe_may_2025.sln
```

## Yêu cầu

- Windows (ứng dụng Windows Forms không chạy trên macOS/Linux).
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- Microsoft SQL Server; SQL Server 2022 được khuyến nghị vì script cơ sở dữ liệu đặt compatibility level 160.
- SQL Server Management Studio (SSMS) hoặc công cụ tương đương để chạy script cơ sở dữ liệu.

## Cài đặt và chạy

1. Clone repository và chuyển vào thư mục dự án:

   ```powershell
   git clone https://github.com/mokasusu/MotorcycleStore.git
   cd MotorcycleStore
   ```

2. Tạo cơ sở dữ liệu theo hướng dẫn tại [Cơ sở dữ liệu](#cơ-sở-dữ-liệu).

3. Tạo tệp `App.config` ở cùng thư mục với `Quan_ly_ban_xe_may_2025.csproj` và cấu hình kết nối SQL Server. Ví dụ cho SQL Server Express với Windows Authentication:

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <configuration>
     <connectionStrings>
       <add name="MyConnectionString"
            connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=Quan_ly_ban_xe_may_2025;Integrated Security=True;TrustServerCertificate=True"
            providerName="System.Data.SqlClient" />
     </connectionStrings>
   </configuration>
   ```

   Thay `.\SQLEXPRESS` bằng tên instance SQL Server trên máy của bạn nếu cần. Ứng dụng đọc connection string có tên `MyConnectionString`. `App.config` bị loại khỏi Git theo `.gitignore`; không đưa thông tin xác thực cá nhân lên repository.

4. Khôi phục package và chạy ứng dụng:

   ```powershell
   dotnet restore .\Quan_ly_ban_xe_may_2025.sln
   dotnet run --project .\Quan_ly_ban_xe_may_2025.csproj
   ```

   Hoặc mở `Quan_ly_ban_xe_may_2025.sln` bằng Visual Studio, chọn cấu hình phù hợp và chạy dự án.

## Cơ sở dữ liệu

Script khởi tạo nằm tại [`DB/Quan_ly_cua_hang_xe_may_2025.sql`](DB/Quan_ly_cua_hang_xe_may_2025.sql). Script tạo database `Quan_ly_ban_xe_may_2025`, các bảng và các view phục vụ thống kê.

1. Mở script trong SSMS và kết nối tới SQL Server instance của bạn.
2. Kiểm tra phần `CREATE DATABASE`: script được xuất với đường dẫn file dữ liệu của một máy/instance cụ thể. Nếu đường dẫn đó không tồn tại trên máy bạn, hãy sửa đường dẫn `.mdf` và `.ldf` sang vị trí hợp lệ trước khi chạy.
3. Chạy script, sau đó đảm bảo `Initial Catalog` trong `App.config` trùng với tên database vừa tạo.

## Ghi chú

- Ảnh trong `ProductImages/` được cấu hình để sao chép vào thư mục đầu ra khi build.
- Tệp `App.config` chứa cấu hình môi trường cục bộ và không được commit; mỗi máy cần tự tạo và cấu hình tệp này.
