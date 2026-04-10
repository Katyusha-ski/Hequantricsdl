using System.Data;
using System.Data.SqlClient;
using hqtcsdl1.Models;

namespace hqtcsdl1.DataAccess;

/// <summary>
/// Data Access Object for course registrations (DANGKYHOCPHAN table)
/// Handles registration operations and queries
/// </summary>
public class DangKyHocPhanDAO
{
    private readonly DatabaseHelper _dbHelper;

    public DangKyHocPhanDAO(DatabaseHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    /// <summary>
    /// Register a student for a course
    /// </summary>
    public string DangKyHocPhan(string maSV, string maLHP)
    {
        try
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@MaSV", maSV),
                new SqlParameter("@MaLHP", maLHP),
                new SqlParameter("@MaDK", SqlDbType.VarChar, 20) { Direction = ParameterDirection.Output }
            };

            _dbHelper.ExecuteStoredProcedureWithOutput("sp_DangKyHocPhan", parameters);

            return parameters.Find(p => p.ParameterName == "@MaDK")?.Value?.ToString() ?? "";
        }
        catch (Exception ex)
        {
            throw new Exception($"Error registering course: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Approve registration and update enrollment
    /// </summary>
    public void DuyetDangKy(string maDK)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaDK", maDK)
            };

            _dbHelper.ExecuteStoredProcedure("sp_DuyetDangKy", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error approving registration: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Cancel registration
    /// </summary>
    public void HuyDangKy(string maDK)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaDK", maDK)
            };

            _dbHelper.ExecuteStoredProcedure("sp_HuyDangKy", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error cancelling registration: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get student's registrations
    /// </summary>
    public DataTable GetDangKyBySinhVien(string maSV)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaSV", maSV)
            };

            return _dbHelper.ExecuteStoredProcedure("sp_GetDangKyBySinhVien", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting student registrations: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get all registrations
    /// </summary>
    public List<DangKyHocPhan> GetAllDangKy()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery(@"
                SELECT MaDK, MaSV, MaLHP, NgayDK, TrangThai, DiemQua, NgayHuy 
                FROM DANGKYHOCPHAN 
                ORDER BY NgayDK DESC");

            List<DangKyHocPhan> danhSach = new List<DangKyHocPhan>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(MapDangKyHocPhan(row));
            }

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all registrations: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get registrations by status
    /// </summary>
    public List<DangKyHocPhan> GetDangKyByTrangThai(string trangThai)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TrangThai", trangThai)
            };

            DataTable dt = _dbHelper.ExecuteQuery(
                @"SELECT MaDK, MaSV, MaLHP, NgayDK, TrangThai, DiemQua, NgayHuy 
                  FROM DANGKYHOCPHAN 
                  WHERE TrangThai = @TrangThai 
                  ORDER BY NgayDK DESC", parameters);

            List<DangKyHocPhan> danhSach = new List<DangKyHocPhan>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(MapDangKyHocPhan(row));
            }

            return danhSach;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting registrations by status: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get specific registration
    /// </summary>
    public DangKyHocPhan? GetDangKyByMaDK(string maDK)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaDK", maDK)
            };

            DataTable dt = _dbHelper.ExecuteQuery(
                @"SELECT MaDK, MaSV, MaLHP, NgayDK, TrangThai, DiemQua, NgayHuy 
                  FROM DANGKYHOCPHAN 
                  WHERE MaDK = @MaDK", parameters);

            if (dt.Rows.Count > 0)
            {
                return MapDangKyHocPhan(dt.Rows[0]);
            }

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting registration: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Update grade for registration
    /// </summary>
    public void UpdateDiem(string maDK, float diem)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaDK", maDK),
                new SqlParameter("@DiemQua", diem)
            };

            _dbHelper.ExecuteNonQuery(
                @"UPDATE DANGKYHOCPHAN SET DiemQua = @DiemQua WHERE MaDK = @MaDK", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error updating grade: {ex.Message}", ex);
        }
    }

    private DangKyHocPhan MapDangKyHocPhan(DataRow row)
    {
        return new DangKyHocPhan
        {
            MaDK = row["MaDK"].ToString() ?? "",
            MaSV = row["MaSV"].ToString() ?? "",
            MaLHP = row["MaLHP"].ToString() ?? "",
            NgayDK = (DateTime)row["NgayDK"],
            TrangThai = row["TrangThai"].ToString() ?? "",
            DiemQua = row["DiemQua"] != DBNull.Value ? (float)row["DiemQua"] : null,
            NgayHuy = row["NgayHuy"] != DBNull.Value ? (DateTime)row["NgayHuy"] : null
        };
    }
}
