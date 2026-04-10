namespace hqtcsdl1.Models;

/// <summary>
/// Khoa (Faculty/Department)
/// </summary>
public class Khoa
{
    public string MaKhoa { get; set; } = "";
    public string TenKhoa { get; set; } = "";
    public string? DiaChi { get; set; }
    public string? DienThoai { get; set; }
    public string? Email { get; set; }
    public DateTime NgayTao { get; set; }
}

/// <summary>
/// Lop (Student Class)
/// </summary>
public class Lop
{
    public string MaLop { get; set; } = "";
    public string TenLop { get; set; } = "";
    public string MaKhoa { get; set; } = "";
    public string NamHoc { get; set; } = "";
    public int SiSo { get; set; }
}

/// <summary>
/// SinhVien (Student)
/// </summary>
public class SinhVien
{
    public string MaSV { get; set; } = "";
    public string TenSV { get; set; } = "";
    public DateTime NgaySinh { get; set; }
    public bool GioiTinh { get; set; } // true: Nam, false: Nữ
    public string Email { get; set; } = "";
    public string? SDT { get; set; }
    public string MaLop { get; set; } = "";
    public bool TrangThai { get; set; } // true: Đang học, false: Thôi học
    public DateTime NgayTao { get; set; }
}

/// <summary>
/// GiangVien (Lecturer)
/// </summary>
public class GiangVien
{
    public string MaGV { get; set; } = "";
    public string TenGV { get; set; } = "";
    public string? HocHam { get; set; }
    public string? HocVi { get; set; }
    public string? Email { get; set; }
    public string? SDT { get; set; }
    public string MaKhoa { get; set; } = "";
    public bool TrangThai { get; set; } // true: Hoạt động, false: Nghỉ việc
    public DateTime NgayTao { get; set; }
}

/// <summary>
/// TaiKhoan (User Login Account)
/// </summary>
public class TaiKhoan
{
    public string MaTK { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string MatKhau { get; set; } = "";
    public string LoaiTK { get; set; } = ""; // 'Admin', 'SinhVien', 'GiaoVien'
    public string? MaSV { get; set; }
    public string? MaGV { get; set; }
    public bool TrangThai { get; set; } // true: Hoạt động, false: Khoá
    public DateTime NgayTao { get; set; }
    public DateTime? NgayDangNhapCuoi { get; set; }
}

/// <summary>
/// HocPhan (Course)
/// </summary>
public class HocPhan
{
    public string MaHP { get; set; } = "";
    public string TenHP { get; set; } = "";
    public byte SoTinChi { get; set; }
    public string? MoTa { get; set; }
    public string? HocKy { get; set; }
    public string MaKhoa { get; set; } = "";
    public string? MaHP_TienQuyet { get; set; }
}

/// <summary>
/// LopHocPhan (Course Section/Class)
/// </summary>
public class LopHocPhan
{
    public string MaLHP { get; set; } = "";
    public string MaHP { get; set; } = "";
    public string MaGV { get; set; } = "";
    public string HocKy { get; set; } = "";
    public string NamHoc { get; set; } = "";
    public int SiSoToiDa { get; set; }
    public int SiSoHienTai { get; set; }
    public string? PhongHoc { get; set; }
    public string? Thu { get; set; }
    public string? Tiet { get; set; }
    public DateTime NgayTao { get; set; }
}

/// <summary>
/// DangKyHocPhan (Course Registration)
/// </summary>
public class DangKyHocPhan
{
    public string MaDK { get; set; } = "";
    public string MaSV { get; set; } = "";
    public string MaLHP { get; set; } = "";
    public DateTime NgayDK { get; set; }
    public string TrangThai { get; set; } = ""; // 'Chờ duyệt', 'Đã duyệt', 'Hủy'
    public float? DiemQua { get; set; }
    public DateTime? NgayHuy { get; set; }
}

/// <summary>
/// CurrentUser (Current logged-in user)
/// </summary>
public class CurrentUser
{
    public string MaTK { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string LoaiTK { get; set; } = ""; // 'Admin', 'SinhVien', 'GiaoVien'
    public string? MaSV { get; set; }
    public string? MaGV { get; set; }
    public bool TrangThai { get; set; }
}
