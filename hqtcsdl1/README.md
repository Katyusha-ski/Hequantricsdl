# Hệ Thống Quản Lý Đăng Ký Học Phần

Ứng dụng Windows Forms (.NET 8) quản lý đăng ký học phần với 3 vai trò: Quản Trị Viên, Sinh Viên, Giảng Viên.

## ⚡ Quick Start (8 phút)

### 1. Cài Database
```bash
# Mở SQL Server Management Studio (SSMS)
# File → Open → hqtcsdl1/DB/SQLQuery1.sql
# Nhấn Execute (F5) → Chờ "Command(s) completed successfully"
```

### 2. Cấu Hình Connection
Cập nhật `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=QuanLyDKHP;Trusted_Connection=True;Encrypt=false;"
  }
}
```

### 3. Build & Run
```bash
dotnet build
dotnet run
```

### 4. Đăng Nhập
```
Username: admin      Password: 123456  (Quản Trị Viên)
Username: sv001      Password: 123456  (Sinh Viên)
Username: sv002      Password: 123456  (Sinh Viên)
Username: gv001      Password: 123456  (Giảng Viên)
```

## 📋 Yêu Cầu Hệ Thống

- **OS**: Windows 10/11+
- **.NET SDK**: 8.0+
- **SQL Server**: 2019+ (hoặc Express)

## 📁 Cấu Trúc Thư Mục

```
hqtcsdl1/
├── Forms/                      # Giao diện (LoginForm, MainForm)
├── DataAccess/                 # DAO Pattern (DatabaseHelper, *DAO.cs)
├── Models/                     # 9 Entity classes
├── Utilities/                  # PasswordHelper (SHA256)
├── DB/SQLQuery1.sql            # Database schema + SP + sample data
├── appsettings.json            # Configuration
├── Program.cs                  # Entry point
└── README.md
```

## 🎯 Kiến Trúc 3 Lớp

```
Forms (UI) 
  ↓ gọi
DAO (Business Logic)
  ↓ gọi
DatabaseHelper (SQL Execution)
  ↓ kết nối
SQL Server (Database)
```

- **3-Tier Architecture**: Presentation → Business Logic → Data Access
- **DAO Pattern**: Dedicated DAO cho mỗi entity (TaiKhoanDAO, DangKyHocPhanDAO, OtherDAO)
- **Parameterized Queries**: Tránh SQL injection
- **SHA256 Hashing**: Bảo mật mật khẩu

## 👥 Vai Trò & Chức Năng

### Admin
- ✅ Quản lý Sinh Viên (CRUD)
- ✅ Quản lý Học Phần (CRUD)
- ✅ Quản lý Giảng Viên (CRUD)
- ✅ Quản lý Tài Khoản (CRUD)

### Sinh Viên
- ✅ Xem danh sách học phần
- ✅ Đăng ký học phần
- ✅ Xem đơn đăng ký cá nhân
- ✅ Hủy đơn đăng ký

### Giảng Viên
- ✅ Xem lớp được giao
- ✅ Xem đơn chờ duyệt
- ✅ Duyệt đơn đăng ký

## 📦 Công Nghệ

| Thành Phần | Version |
|-----------|---------|
| .NET Framework | 8.0 (net8.0-windows) |
| UI | Windows Forms |
| Database | SQL Server 2019+ |
| Data Access | ADO.NET (SqlClient 4.8.6) |
| Config | Microsoft.Extensions.Configuration 8.0.0 |

## 🗄️ Cơ Sở Dữ Liệu

### 8 Bảng
- **KHOA** - Khoa/Department
- **LOP** - Lớp học
- **SINHVIEN** - Sinh viên
- **GIANGVIEN** - Giảng viên
- **TAIKHOAN** - Tài khoản login
- **HOCPHAN** - Học phần
- **LOPHOCPHAN** - Lớp học phần
- **DANGKYHOCPHAN** - Đơn đăng ký

### 8 Stored Procedures
- `sp_DangKyHocPhan` - Đăng ký học phần
- `sp_DuyetDangKy` - Duyệt đơn
- `sp_HuyDangKy` - Hủy đơn
- `sp_GetSinhVienByLop` - Lấy SV theo lớp
- `sp_GetLopHocPhanByHocKy` - Lấy lớp HP theo học kỳ
- `sp_GetDangKyBySinhVien` - Lấy đơn của SV
- `sp_CheckLogin` - Kiểm tra đăng nhập
- `sp_UpdateLastLogin` - Cập nhật lần đăng nhập cuối

## 📄 Data Access Layer

### DatabaseHelper.cs (Core)
```csharp
public DataTable ExecuteStoredProcedure(string name, params SqlParameter[] parameters)
public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
public object? ExecuteScalar(string query, params SqlParameter[] parameters)
public bool TestConnection()
```

### TaiKhoanDAO.cs
```csharp
public CurrentUser? CheckLogin(string username, string password)
public void UpdateLastLogin(string maTK)
public List<TaiKhoan> GetAllTaiKhoan()
// + CRUD methods
```

### DangKyHocPhanDAO.cs
```csharp
public string DangKyHocPhan(string maSV, string maLHP)
public void DuyetDangKy(string maDK)
public void HuyDangKy(string maDK)
public List<DangKyHocPhan> GetAllDangKy()
// + other methods
```

### OtherDAO.cs
Quản lý 6 entity: Khoa, Lop, SinhVien, GiangVien, HocPhan, LopHocPhan

## 🔍 Troubleshooting

### Lỗi kết nối database
- Kiểm tra SQL Server đang chạy
- Kiểm tra `appsettings.json` server name
- Kiểm tra database `QuanLyDKHP` tồn tại

### Lỗi đăng nhập
- Kiểm tra username/password (case-sensitive)
- Mật khẩu mặc định: `123456`
- Kiểm tra tài khoản không bị khóa

### Build thất bại
- Đảm bảo .NET 8 SDK cài: `dotnet --version`
- Chạy: `dotnet restore`
- Xóa cache: `rm -r obj bin`

## 📚 Hướng Dẫn Phát Triển

Xem **DEVELOPMENT.md** để hiểu cấu trúc code và thêm tính năng mới.

## ✅ Tính Năng Hiện Tại

- ✅ Xác thực người dùng (SHA256)
- ✅ Role-based access control
- ✅ Database connectivity & management
- ✅ 3-tier architecture
- ✅ DAO pattern
- ✅ Parameterized queries (bảo mật)
- ✅ Transaction management
- ✅ Error handling

---

**Version**: 1.0  
**Status**: ✅ Production Ready  
**Technology**: .NET 8, Windows Forms, SQL Server 2019+
