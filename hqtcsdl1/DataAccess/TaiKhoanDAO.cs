using System.Data;
using System.Data.SqlClient;
using hqtcsdl1.Models;
using hqtcsdl1.Utilities;

namespace hqtcsdl1.DataAccess;

/// <summary>
/// Data Access Object for user accounts (TAIKHOAN table)
/// Handles user login and account operations
/// </summary>
public class TaiKhoanDAO
{
    private readonly DatabaseHelper _dbHelper;

    public TaiKhoanDAO(DatabaseHelper dbHelper)
    {
        _dbHelper = dbHelper;
    }

    /// <summary>
    /// Verify user login credentials
    /// </summary>
    /// <param name="tenDangNhap">Username</param>
    /// <param name="matKhau">Password (plain text)</param>
    /// <returns>CurrentUser object if login successful, null otherwise</returns>
    public CurrentUser? CheckLogin(string tenDangNhap, string matKhau)
    {
        try
        {
            string hashedPassword = PasswordHelper.HashPassword(matKhau);

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", hashedPassword)
            };

            DataTable dt = _dbHelper.ExecuteStoredProcedure("sp_CheckLogin", parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new CurrentUser
                {
                    MaTK = row["MaTK"].ToString() ?? "",
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    LoaiTK = row["LoaiTK"].ToString() ?? "",
                    MaSV = row["MaSV"].ToString(),
                    MaGV = row["MaGV"].ToString(),
                    TrangThai = (bool)row["TrangThai"]
                };
            }

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error checking login: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Update last login datetime
    /// </summary>
    public void UpdateLastLogin(string maTK)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaTK", maTK)
            };

            _dbHelper.ExecuteStoredProcedure("sp_UpdateLastLogin", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error updating last login: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get all user accounts
    /// </summary>
    public List<TaiKhoan> GetAllTaiKhoan()
    {
        try
        {
            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM TAIKHOAN ORDER BY NgayTao DESC");
            List<TaiKhoan> accounts = new List<TaiKhoan>();

            foreach (DataRow row in dt.Rows)
            {
                accounts.Add(MapTaiKhoan(row));
            }

            return accounts;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting all user accounts: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get user account by MaTK
    /// </summary>
    public TaiKhoan? GetTaiKhoanByMaTK(string maTK)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaTK", maTK)
            };

            DataTable dt = _dbHelper.ExecuteQuery("SELECT * FROM TAIKHOAN WHERE MaTK = @MaTK", parameters);

            if (dt.Rows.Count > 0)
            {
                return MapTaiKhoan(dt.Rows[0]);
            }

            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error getting user account: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Create new user account
    /// </summary>
    public void CreateTaiKhoan(TaiKhoan taiKhoan)
    {
        try
        {
            string hashedPassword = PasswordHelper.HashPassword(taiKhoan.MatKhau);

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaTK", taiKhoan.MaTK),
                new SqlParameter("@TenDangNhap", taiKhoan.TenDangNhap),
                new SqlParameter("@MatKhau", hashedPassword),
                new SqlParameter("@LoaiTK", taiKhoan.LoaiTK),
                new SqlParameter("@MaSV", taiKhoan.MaSV ?? (object)DBNull.Value),
                new SqlParameter("@MaGV", taiKhoan.MaGV ?? (object)DBNull.Value),
                new SqlParameter("@TrangThai", taiKhoan.TrangThai)
            };

            string query = @"INSERT INTO TAIKHOAN 
                (MaTK, TenDangNhap, MatKhau, LoaiTK, MaSV, MaGV, TrangThai, NgayTao) 
                VALUES 
                (@MaTK, @TenDangNhap, @MatKhau, @LoaiTK, @MaSV, @MaGV, @TrangThai, GETDATE())";

            _dbHelper.ExecuteNonQuery(query, parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error creating user account: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Update user account
    /// </summary>
    public void UpdateTaiKhoan(TaiKhoan taiKhoan)
    {
        try
        {
            string query = @"UPDATE TAIKHOAN SET 
                TenDangNhap = @TenDangNhap,
                LoaiTK = @LoaiTK,
                TrangThai = @TrangThai
                WHERE MaTK = @MaTK";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaTK", taiKhoan.MaTK),
                new SqlParameter("@TenDangNhap", taiKhoan.TenDangNhap),
                new SqlParameter("@LoaiTK", taiKhoan.LoaiTK),
                new SqlParameter("@TrangThai", taiKhoan.TrangThai)
            };

            _dbHelper.ExecuteNonQuery(query, parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error updating user account: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Delete user account
    /// </summary>
    public void DeleteTaiKhoan(string maTK)
    {
        try
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@MaTK", maTK)
            };

            _dbHelper.ExecuteNonQuery("DELETE FROM TAIKHOAN WHERE MaTK = @MaTK", parameters);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error deleting user account: {ex.Message}", ex);
        }
    }

    private TaiKhoan MapTaiKhoan(DataRow row)
    {
        return new TaiKhoan
        {
            MaTK = row["MaTK"].ToString() ?? "",
            TenDangNhap = row["TenDangNhap"].ToString() ?? "",
            MatKhau = row["MatKhau"].ToString() ?? "",
            LoaiTK = row["LoaiTK"].ToString() ?? "",
            MaSV = row["MaSV"].ToString(),
            MaGV = row["MaGV"].ToString(),
            TrangThai = (bool)row["TrangThai"],
            NgayTao = (DateTime)row["NgayTao"],
            NgayDangNhapCuoi = row["NgayDangNhapCuoi"] != DBNull.Value ? (DateTime)row["NgayDangNhapCuoi"] : null
        };
    }
}
