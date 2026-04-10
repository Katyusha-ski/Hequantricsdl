using hqtcsdl1.DataAccess;
using hqtcsdl1.Models;

namespace hqtcsdl1.Forms;

public partial class MainForm : Form
{
    private readonly DatabaseHelper _dbHelper;
    private readonly CurrentUser _currentUser;

    public MainForm(DatabaseHelper dbHelper, CurrentUser currentUser)
    {
        InitializeComponent();
        _dbHelper = dbHelper;
        _currentUser = currentUser;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        DisplayUserInfo();
        ConfigureMenuByRole();
    }

    private void DisplayUserInfo()
    {
        string roleDisplay = _currentUser.LoaiTK switch
        {
            "Admin" => "Quản Trị Viên",
            "SinhVien" => "Sinh Viên",
            "GiaoVien" => "Giảng Viên",
            _ => _currentUser.LoaiTK
        };

        lblWelcome.Text = $"Chào mừng {_currentUser.TenDangNhap}!";
        lblUserInfo.Text = $"Vai trò: {roleDisplay}";
    }

    private void ConfigureMenuByRole()
    {
        // Hide all role-specific menus first
        mnuAdmin.Visible = false;
        mnuStudent.Visible = false;
        mnuLecturer.Visible = false;

        // Show menu based on role
        switch (_currentUser.LoaiTK)
        {
            case "Admin":
                mnuAdmin.Visible = true;
                break;
            case "SinhVien":
                mnuStudent.Visible = true;
                break;
            case "GiaoVien":
                mnuLecturer.Visible = true;
                break;
        }
    }

    private void MnuLogout_Click(object? sender, EventArgs e)
    {
        this.Close();
    }

    private void MnuExit_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }

    private void MnuAbout_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Hệ Thống Quản Lý Đăng Ký Học Phần\n" +
            "Phiên bản 1.0\n" +
            ".NET 8 - Windows Forms\n" +
            "SQL Server 2019+",
            "Về ứng dụng",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
