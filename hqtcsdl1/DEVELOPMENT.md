# Hướng Dẫn Phát Triển

## Tổng Quan Dự Án

Hệ Thống Quản Lý Đăng Ký Học Phần sử dụng kiến trúc 3 lớp với DAO Pattern.

## Cấu Trúc Mã

### 1. Models (`Models/Models.cs`)

9 entity classes đại diện cho bảng database:

```csharp
public class Khoa { }           // Faculty
public class Lop { }            // Student Class
public class SinhVien { }       // Student
public class GiangVien { }      // Lecturer
public class TaiKhoan { }       // User Account
public class HocPhan { }        // Course
public class LopHocPhan { }     // Course Section
public class DangKyHocPhan { }  // Course Registration
public class CurrentUser { }    // Logged-in User
```

### 2. Data Access Layer

#### DatabaseHelper.cs
Core class xử lý tất cả SQL operations:

```csharp
public class DatabaseHelper
{
    public DataTable ExecuteStoredProcedure(string name, params SqlParameter[] parameters)
    public void ExecuteStoredProcedureWithOutput(string name, List<SqlParameter> parameters)
    public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
    public int ExecuteNonQuery(string query, params SqlParameter[] parameters)
    public object? ExecuteScalar(string query, params SqlParameter[] parameters)
    public bool TestConnection()
}
```

#### TaiKhoanDAO.cs
Quản lý đăng nhập và tài khoản:

```csharp
public class TaiKhoanDAO
{
    public CurrentUser? CheckLogin(string username, string password)
    public void UpdateLastLogin(string maTK)
    public List<TaiKhoan> GetAllTaiKhoan()
    // ... CRUD methods
}
```

#### DangKyHocPhanDAO.cs
Quản lý đăng ký học phần:

```csharp
public class DangKyHocPhanDAO
{
    public string DangKyHocPhan(string maSV, string maLHP)
    public void DuyetDangKy(string maDK)
    public void HuyDangKy(string maDK)
    public List<DangKyHocPhan> GetAllDangKy()
    // ... other methods
}
```

#### OtherDAO.cs
Quản lý các entity khác (Khoa, Lop, SinhVien, GiangVien, HocPhan, LopHocPhan):

```csharp
public class OtherDAO
{
    // KHOA methods
    public List<Khoa> GetAllKhoa()
    public Khoa? GetKhoaByMa(string maKhoa)
    
    // SINHVIEN methods
    public List<SinhVien> GetAllSinhVien()
    public SinhVien? GetSinhVienByMa(string maSV)
    public void CreateSinhVien(SinhVien sv)
    public void UpdateSinhVien(SinhVien sv)
    public void DeleteSinhVien(string maSV)
    
    // ... more methods
}
```

### 3. Presentation Layer

#### LoginForm.cs
Form đăng nhập:

```csharp
public partial class LoginForm : Form
{
    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        // 1. Validate input
        // 2. Call TaiKhoanDAO.CheckLogin()
        // 3. Show error or MainForm
    }
}
```

#### MainForm.cs
Form chính (menu chính):

```csharp
public partial class MainForm : Form
{
    private void ConfigureMenuByRole()
    {
        // Hiển thị menu dựa vào vai trò (Admin/Student/Lecturer)
    }
}
```

### 4. Utilities

#### PasswordHelper.cs
Mã hóa SHA256:

```csharp
public static class PasswordHelper
{
    public static string HashPassword(string password)
    public static bool VerifyPassword(string password, string hash)
}
```

## Patterns & Best Practices

### DAO Pattern

Mỗi DAO class đại diện cho một bảng:

```csharp
public class ExampleDAO
{
    private readonly DatabaseHelper _dbHelper;
    
    public ExampleDAO(DatabaseHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }
    
    // Standard CRUD methods
    public List<Example> GetAll() { }
    public Example? GetById(string id) { }
    public void Create(Example obj) { }
    public void Update(Example obj) { }
    public void Delete(string id) { }
}
```

### Dependency Injection

DAOs nhận DatabaseHelper qua constructor:

```csharp
public MainForm(DatabaseHelper dbHelper, CurrentUser user)
{
    _dbHelper = dbHelper;
    _taiKhoanDAO = new TaiKhoanDAO(_dbHelper);
    _dkDAO = new DangKyHocPhanDAO(_dbHelper);
}
```

### Parameterized Queries

Tất cả queries sử dụng SqlParameter để tránh SQL injection:

```csharp
SqlParameter[] parameters = new SqlParameter[]
{
    new SqlParameter("@MaSV", maSV),
    new SqlParameter("@Email", email)
};

DataTable dt = _dbHelper.ExecuteQuery(
    "SELECT * FROM SINHVIEN WHERE MaSV = @MaSV AND Email = @Email",
    parameters);
```

### Error Handling

Tất cả methods bao trong try-catch:

```csharp
public List<Khoa> GetAllKhoa()
{
    try
    {
        DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM KHOA");
        // Process results
        return list;
    }
    catch (Exception ex)
    {
        throw new Exception($"Error getting departments: {ex.Message}", ex);
    }
}
```

## Thêm Tính Năng Mới

### Ví Dụ: Tạo Form Quản Lý Sinh Viên

#### 1. Tạo Designer (`Forms/ManageStudentForm.Designer.cs`)

```csharp
partial class ManageStudentForm
{
    private DataGridView dgvStudents;
    private Button btnAdd, btnEdit, btnDelete;
    
    private void InitializeComponent()
    {
        // Initialize controls
    }
}
```

#### 2. Tạo Code-Behind (`Forms/ManageStudentForm.cs`)

```csharp
public partial class ManageStudentForm : Form
{
    private readonly OtherDAO _dao;
    
    public ManageStudentForm(DatabaseHelper dbHelper)
    {
        InitializeComponent();
        _dao = new OtherDAO(dbHelper);
    }
    
    private void LoadData()
    {
        try
        {
            List<SinhVien> students = _dao.GetAllSinhVien();
            dgvStudents.DataSource = students;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    
    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        var sv = new SinhVien
        {
            MaSV = txtMaSV.Text,
            TenSV = txtTenSV.Text,
            // ... other properties
        };
        
        _dao.CreateSinhVien(sv);
        LoadData();
    }
}
```

#### 3. Thêm vào MainForm Menu

```csharp
private void MnuManageStudents_Click(object? sender, EventArgs e)
{
    ManageStudentForm form = new ManageStudentForm(_dbHelper);
    form.ShowDialog();
}
```

## Quản Lý Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=QuanLyDKHP;..."
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

Truy cập trong code:

```csharp
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json")
    .Build();

string connString = config.GetConnectionString("DefaultConnection");
```

## Naming Conventions

- **Classes**: PascalCase (e.g., `SinhVienDAO`, `LoginForm`)
- **Methods**: PascalCase (e.g., `GetAllStudents()`)
- **Properties**: PascalCase (e.g., `MaSV`, `TenSV`)
- **Local Variables**: camelCase (e.g., `maSV`, `tenSV`)
- **Constants**: UPPER_CASE (e.g., `MAX_STUDENTS`)
- **Database**: UPPER_SNAKE_CASE (e.g., `MA_SV`, `TEN_SV`)

## SQL Guidelines

### Sử Dụng Stored Procedures

```csharp
// Call stored procedure
SqlParameter[] parameters = new SqlParameter[]
{
    new SqlParameter("@MaSV", maSV),
    new SqlParameter("@MaLHP", maLHP)
};

DataTable dt = _dbHelper.ExecuteStoredProcedure("sp_GetDangKyBySinhVien", parameters);
```

### Sử Dụng Direct Query

```csharp
// For complex queries không có SP
string query = @"
    SELECT d.MaDK, h.TenHP, d.TrangThai
    FROM DANGKYHOCPHAN d
    INNER JOIN LOPHOCPHAN l ON d.MaLHP = l.MaLHP
    INNER JOIN HOCPHAN h ON l.MaHP = h.MaHP
    WHERE d.MaSV = @MaSV
";

DataTable dt = _dbHelper.ExecuteQuery(query, new SqlParameter("@MaSV", maSV));
```

## Debugging Tips

### 1. Database Connection
```csharp
if (!_dbHelper.TestConnection())
{
    MessageBox.Show("Database connection failed");
}
```

### 2. Parameter Values
```csharp
// Log parameter values
foreach (var param in parameters)
{
    Debug.WriteLine($"{param.ParameterName}: {param.Value}");
}
```

### 3. Exception Details
```csharp
try
{
    // code
}
catch (SqlException sqlEx)
{
    MessageBox.Show($"SQL Error: {sqlEx.Message}\nNumber: {sqlEx.Number}");
}
catch (Exception ex)
{
    MessageBox.Show($"Error: {ex.Message}\n{ex.InnerException?.Message}");
}
```

## Testing Checklist

- [ ] Database connection works
- [ ] Login with all 4 test accounts
- [ ] Admin menu appears for admin
- [ ] Student menu appears for students
- [ ] Lecturer menu appears for lecturers
- [ ] Logout functionality works
- [ ] Password hashing correct (SHA256)

## Deployment

### Build Release

```bash
dotnet publish -c Release -o ./publish
```

### Requirements cho End User

- Windows 10/11
- .NET Runtime 8.0
- SQL Server 2019+ (có thể cài trên máy chủ)

---

**Version**: 1.0  
**Last Updated**: 2024  
**Author**: Development Team
