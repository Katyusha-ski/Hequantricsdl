using hqtcsdl1.DataAccess;
using hqtcsdl1.Models;

namespace hqtcsdl1.Forms;

public partial class LoginForm : Form
{
    private readonly DatabaseHelper _dbHelper;
    private readonly TaiKhoanDAO _taiKhoanDAO;

    public LoginForm(DatabaseHelper dbHelper)
    {
        InitializeComponent();
        _dbHelper = dbHelper;
        _taiKhoanDAO = new TaiKhoanDAO(_dbHelper);
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            lblStatus.Text = "Vui lòng nhập tên đăng nhập và mật khẩu";
            return;
        }

        try
        {
            CurrentUser? user = _taiKhoanDAO.CheckLogin(username, password);

            if (user == null)
            {
                lblStatus.Text = "Tên đăng nhập hoặc mật khẩu không đúng";
                return;
            }

            if (!user.TrangThai)
            {
                lblStatus.Text = "Tài khoản của bạn đã bị khóa";
                return;
            }

            // Update last login
            _taiKhoanDAO.UpdateLastLogin(user.MaTK);

            // Hide login form and show main form
            this.Hide();
            MainForm mainForm = new MainForm(_dbHelper, user);
            mainForm.ShowDialog();
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi đăng nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnExit_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }
}
