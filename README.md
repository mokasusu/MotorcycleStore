# Quan_ly_ban_xe_may_2025
Solution
│
├── Domain
│   ├── Entities
│   │   ├── HoaDon.cs
│   │   ├── KhachHang.cs
│   │   ├── NhanVien.cs
│
├── Application
│   ├── Interfaces
│   │   ├── IHoaDonRepository.cs
│   │
│   ├── Services
│   │   ├── HoaDonService.cs
│   │
│   ├── Features
│   │   ├── HoaDon
│   │   │   ├── TaoHoaDon.cs
│   │   │   ├── GetHoaDon.cs
│
├── Infrastructure
│   ├── Database
│   │   ├── DBConnection.cs
│   │
│   ├── Repositories
│   │   ├── HoaDonRepository.cs
│
├── Presentation (WinForms)
│   ├── Forms
│   │   ├── frmHoaDon.cs
│   │   ├── frmKhachHang.cs