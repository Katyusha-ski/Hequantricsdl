using Microsoft.Extensions.Configuration;
using hqtcsdl1.DataAccess;
using hqtcsdl1.Forms;

namespace hqtcsdl1
{
    internal static class Program
    {
        private static IConfiguration? _configuration;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Load configuration from appsettings.json
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            _configuration = builder.Build();

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Test database connection
            var dbHelper = new DatabaseHelper(_configuration);
            if (!dbHelper.TestConnection())
            {
                MessageBox.Show(
                    "Không thể kết nối đến cơ sở dữ liệu. Vui lòng kiểm tra appsettings.json",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Show login form
            Application.Run(new LoginForm(dbHelper));
        }

        public static IConfiguration? Configuration => _configuration;
    }
}