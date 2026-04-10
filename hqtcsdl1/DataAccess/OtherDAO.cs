using System.Data;
using System.Data.SqlClient;
using hqtcsdl1.Models;

namespace hqtcsdl1.DataAccess;

/// <summary>
/// Data Access Objects for other entities (Khoa, Lop, SinhVien, GiangVien, HocPhan, LopHocPhan)
/// </summary>
public class OtherDAO
{
    private readonly DatabaseHelper _dbHelper;

    public OtherDAO(DatabaseHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    #region Khoa (Faculty/Department)

    public List<Khoa> GetAllKhoa()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM KHOA ORDER BY TenKhoa");
            List<Khoa> danhSach = new List<Khoa>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(MapKhoa(row));
            }

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all departments: {ex.Message}", ex);
        }
    }

    public Khoa? GetKhoaByMa(string maKhoa)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaKhoa", maKhoa) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM KHOA WHERE MaKhoa = @MaKhoa", parameters);

            if (dt.Rows.Count > 0)
                return MapKhoa(dt.Rows[0]);

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting department: {ex.Message}", ex);
        }
    }

    private Khoa MapKhoa(DataRow row)
    {
        return new Khoa
        {
            MaKhoa = row["MaKhoa"].ToString() ?? "",
            TenKhoa = row["TenKhoa"].ToString() ?? "",
            DiaChi = row["DiaChi"].ToString(),
            DienThoai = row["DienThoai"].ToString(),
            Email = row["Email"].ToString(),
            NgayTao = (DateTime)row["NgayTao"]
        };
    }

    #endregion

    #region Lop (Student Class)

    public List<Lop> GetAllLop()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM LOP ORDER BY TenLop");
            List<Lop> danhSach = new List<Lop>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(MapLop(row));
            }

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all classes: {ex.Message}", ex);
        }
    }

    public Lop? GetLopByMa(string maLop)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaLop", maLop) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM LOP WHERE MaLop = @MaLop", parameters);

            if (dt.Rows.Count > 0)
                return MapLop(dt.Rows[0]);

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting class: {ex.Message}", ex);
        }
    }

    public List<Lop> GetLopByKhoa(string maKhoa)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaKhoa", maKhoa) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM LOP WHERE MaKhoa = @MaKhoa ORDER BY TenLop", parameters);
            List<Lop> danhSach = new List<Lop>();

            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapLop(row));

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting classes by department: {ex.Message}", ex);
        }
    }

    private Lop MapLop(DataRow row)
    {
        return new Lop
        {
            MaLop = row["MaLop"].ToString() ?? "",
            TenLop = row["TenLop"].ToString() ?? "",
            MaKhoa = row["MaKhoa"].ToString() ?? "",
            NamHoc = row["NamHoc"].ToString() ?? "",
            SiSo = (int)row["SiSo"]
        };
    }

    #endregion

    #region SinhVien (Student)

    public List<SinhVien> GetAllSinhVien()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM SINHVIEN ORDER BY TenSV");
            List<SinhVien> danhSach = new List<SinhVien>();

            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapSinhVien(row));

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all students: {ex.Message}", ex);
        }
    }

    public SinhVien? GetSinhVienByMa(string maSV)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaSV", maSV) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM SINHVIEN WHERE MaSV = @MaSV", parameters);

            if (dt.Rows.Count > 0)
                return MapSinhVien(dt.Rows[0]);

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting student: {ex.Message}", ex);
        }
    }

    public DataTable GetSinhVienByLop(string maLop)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaLop", maLop) };
            return _dbHelper.ExecuteStoredProcedure("sp_GetSinhVienByLop", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting students by class: {ex.Message}", ex);
        }
    }

    public void CreateSinhVien(SinhVien sv)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSV", sv.MaSV),
                new SqlParameter("@TenSV", sv.TenSV),
                new SqlParameter("@NgaySinh", sv.NgaySinh),
                new SqlParameter("@GioiTinh", sv.GioiTinh),
                new SqlParameter("@Email", sv.Email),
                new SqlParameter("@SDT", sv.SDT ?? (object)DBNull.Value),
                new SqlParameter("@MaLop", sv.MaLop),
                new SqlParameter("@TrangThai", sv.TrangThai)
            };

            string query = @"INSERT INTO SINHVIEN 
                (MaSV, TenSV, NgaySinh, GioiTinh, Email, SDT, MaLop, TrangThai, NgayTao) 
                VALUES 
                (@MaSV, @TenSV, @NgaySinh, @GioiTinh, @Email, @SDT, @MaLop, @TrangThai, GETDATE())";

            _dbHelper.ExecuteNonQuery(query, parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error creating student: {ex.Message}", ex);
        }
    }

    public void UpdateSinhVien(SinhVien sv)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSV", sv.MaSV),
                new SqlParameter("@TenSV", sv.TenSV),
                new SqlParameter("@NgaySinh", sv.NgaySinh),
                new SqlParameter("@GioiTinh", sv.GioiTinh),
                new SqlParameter("@Email", sv.Email),
                new SqlParameter("@SDT", sv.SDT ?? (object)DBNull.Value),
                new SqlParameter("@MaLop", sv.MaLop),
                new SqlParameter("@TrangThai", sv.TrangThai)
            };

            string query = @"UPDATE SINHVIEN SET 
                TenSV = @TenSV, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, 
                Email = @Email, SDT = @SDT, MaLop = @MaLop, TrangThai = @TrangThai 
                WHERE MaSV = @MaSV";

            _dbHelper.ExecuteNonQuery(query, parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error updating student: {ex.Message}", ex);
        }
    }

    public void DeleteSinhVien(string maSV)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaSV", maSV) };
            _dbHelper.ExecuteNonQuery("DELETE FROM SINHVIEN WHERE MaSV = @MaSV", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error deleting student: {ex.Message}", ex);
        }
    }

    private SinhVien MapSinhVien(DataRow row)
    {
        return new SinhVien
        {
            MaSV = row["MaSV"].ToString() ?? "",
            TenSV = row["TenSV"].ToString() ?? "",
            NgaySinh = (DateTime)row["NgaySinh"],
            GioiTinh = (bool)row["GioiTinh"],
            Email = row["Email"].ToString() ?? "",
            SDT = row["SDT"].ToString(),
            MaLop = row["MaLop"].ToString() ?? "",
            TrangThai = (bool)row["TrangThai"],
            NgayTao = (DateTime)row["NgayTao"]
        };
    }

    #endregion

    #region GiangVien (Lecturer)

    public List<GiangVien> GetAllGiangVien()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM GIANGVIEN ORDER BY TenGV");
            List<GiangVien> danhSach = new List<GiangVien>();

            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapGiangVien(row));

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all lecturers: {ex.Message}", ex);
        }
    }

    public GiangVien? GetGiangVienByMa(string maGV)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaGV", maGV) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM GIANGVIEN WHERE MaGV = @MaGV", parameters);

            if (dt.Rows.Count > 0)
                return MapGiangVien(dt.Rows[0]);

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting lecturer: {ex.Message}", ex);
        }
    }

    private GiangVien MapGiangVien(DataRow row)
    {
        return new GiangVien
        {
            MaGV = row["MaGV"].ToString() ?? "",
            TenGV = row["TenGV"].ToString() ?? "",
            HocHam = row["HocHam"].ToString(),
            HocVi = row["HocVi"].ToString(),
            Email = row["Email"].ToString(),
            SDT = row["SDT"].ToString(),
            MaKhoa = row["MaKhoa"].ToString() ?? "",
            TrangThai = (bool)row["TrangThai"],
            NgayTao = (DateTime)row["NgayTao"]
        };
    }

    #endregion

    #region HocPhan (Course)

    public List<HocPhan> GetAllHocPhan()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM HOCPHAN ORDER BY TenHP");
            List<HocPhan> danhSach = new List<HocPhan>();

            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapHocPhan(row));

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all courses: {ex.Message}", ex);
        }
    }

    public HocPhan? GetHocPhanByMa(string maHP)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaHP", maHP) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM HOCPHAN WHERE MaHP = @MaHP", parameters);

            if (dt.Rows.Count > 0)
                return MapHocPhan(dt.Rows[0]);

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting course: {ex.Message}", ex);
        }
    }

    public List<HocPhan> GetHocPhanByKhoa(string maKhoa)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaKhoa", maKhoa) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM HOCPHAN WHERE MaKhoa = @MaKhoa ORDER BY TenHP", parameters);
            List<HocPhan> danhSach = new List<HocPhan>();

            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapHocPhan(row));

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting courses by department: {ex.Message}", ex);
        }
    }

    private HocPhan MapHocPhan(DataRow row)
    {
        return new HocPhan
        {
            MaHP = row["MaHP"].ToString() ?? "",
            TenHP = row["TenHP"].ToString() ?? "",
            SoTinChi = (byte)row["SoTinChi"],
            MoTa = row["MoTa"].ToString(),
            HocKy = row["HocKy"].ToString(),
            MaKhoa = row["MaKhoa"].ToString() ?? "",
            MaHP_TienQuyet = row["MaHP_TienQuyet"].ToString()
        };
    }

    #endregion

    #region LopHocPhan (Course Section)

    public List<LopHocPhan> GetAllLopHocPhan()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM LOPHOCPHAN ORDER BY HocKy, MaHP");
            List<LopHocPhan> danhSach = new List<LopHocPhan>();

            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapLopHocPhan(row));

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all course sections: {ex.Message}", ex);
        }
    }

    public LopHocPhan? GetLopHocPhanByMa(string maLHP)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaLHP", maLHP) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM LOPHOCPHAN WHERE MaLHP = @MaLHP", parameters);

            if (dt.Rows.Count > 0)
                return MapLopHocPhan(dt.Rows[0]);

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting course section: {ex.Message}", ex);
        }
    }

    public DataTable GetLopHocPhanByHocKy(string hocKy, string namHoc)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@HocKy", hocKy),
                new SqlParameter("@NamHoc", namHoc)
            };

            return _dbHelper.ExecuteStoredProcedure("sp_GetLopHocPhanByHocKy", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting course sections by semester: {ex.Message}", ex);
        }
    }

    public List<LopHocPhan> GetLopHocPhanByGiangVien(string maGV)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@MaGV", maGV) };
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM LOPHOCPHAN WHERE MaGV = @MaGV ORDER BY HocKy, MaHP", parameters);
            List<LopHocPhan> danhSach = new List<LopHocPhan>();

            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapLopHocPhan(row));

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting course sections by lecturer: {ex.Message}", ex);
        }
    }

    private LopHocPhan MapLopHocPhan(DataRow row)
    {
        return new LopHocPhan
        {
            MaLHP = row["MaLHP"].ToString() ?? "",
            MaHP = row["MaHP"].ToString() ?? "",
            MaGV = row["MaGV"].ToString() ?? "",
            HocKy = row["HocKy"].ToString() ?? "",
            NamHoc = row["NamHoc"].ToString() ?? "",
            SiSoToiDa = (int)row["SiSoToiDa"],
            SiSoHienTai = (int)row["SiSoHienTai"],
            PhongHoc = row["PhongHoc"].ToString(),
            Thu = row["Thu"].ToString(),
            Tiet = row["Tiet"].ToString(),
            NgayTao = (DateTime)row["NgayTao"]
        };
    }

    #endregion
}
