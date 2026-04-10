namespace hqtcsdl1.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            mnuExit = new ToolStripMenuItem();
            mnuAdmin = new ToolStripMenuItem();
            mnuManageStudents = new ToolStripMenuItem();
            mnuManageCourses = new ToolStripMenuItem();
            mnuManageLecturers = new ToolStripMenuItem();
            mnuManageAccounts = new ToolStripMenuItem();
            mnuStudent = new ToolStripMenuItem();
            mnuViewCourses = new ToolStripMenuItem();
            mnuRegisterCourse = new ToolStripMenuItem();
            mnuViewRegistrations = new ToolStripMenuItem();
            mnuCancelCourse = new ToolStripMenuItem();
            mnuLecturer = new ToolStripMenuItem();
            mnuViewAssignments = new ToolStripMenuItem();
            mnuViewPendingRegistrations = new ToolStripMenuItem();
            mnuApproveCourse = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            mnuAbout = new ToolStripMenuItem();
            lblWelcome = new Label();
            lblUserInfo = new Label();
            pnlContent = new Panel();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuAdmin, mnuStudent, mnuLecturer, mnuHelp });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuFile
            // 
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuLogout, mnuExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Size = new Size(37, 20);
            mnuFile.Text = "&File";
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(127, 22);
            mnuLogout.Text = "Đăng &xuất";
            mnuLogout.Click += MnuLogout_Click;
            // 
            // mnuExit
            // 
            mnuExit.Name = "mnuExit";
            mnuExit.Size = new Size(127, 22);
            mnuExit.Text = "Thoát(&X)";
            mnuExit.Click += MnuExit_Click;
            // 
            // mnuAdmin
            // 
            mnuAdmin.DropDownItems.AddRange(new ToolStripItem[] { mnuManageStudents, mnuManageCourses, mnuManageLecturers, mnuManageAccounts });
            mnuAdmin.Name = "mnuAdmin";
            mnuAdmin.Size = new Size(81, 20);
            mnuAdmin.Text = "&Quản Trị Viên";
            // 
            // mnuManageStudents
            // 
            mnuManageStudents.Name = "mnuManageStudents";
            mnuManageStudents.Size = new Size(168, 22);
            mnuManageStudents.Text = "Quản lý Sinh Viên";
            // 
            // mnuManageCourses
            // 
            mnuManageCourses.Name = "mnuManageCourses";
            mnuManageCourses.Size = new Size(168, 22);
            mnuManageCourses.Text = "Quản lý Học Phần";
            // 
            // mnuManageLecturers
            // 
            mnuManageLecturers.Name = "mnuManageLecturers";
            mnuManageLecturers.Size = new Size(168, 22);
            mnuManageLecturers.Text = "Quản lý Giảng Viên";
            // 
            // mnuManageAccounts
            // 
            mnuManageAccounts.Name = "mnuManageAccounts";
            mnuManageAccounts.Size = new Size(168, 22);
            mnuManageAccounts.Text = "Quản lý Tài Khoản";
            // 
            // mnuStudent
            // 
            mnuStudent.DropDownItems.AddRange(new ToolStripItem[] { mnuViewCourses, mnuRegisterCourse, mnuViewRegistrations, mnuCancelCourse });
            mnuStudent.Name = "mnuStudent";
            mnuStudent.Size = new Size(66, 20);
            mnuStudent.Text = "&Sinh Viên";
            // 
            // mnuViewCourses
            // 
            mnuViewCourses.Name = "mnuViewCourses";
            mnuViewCourses.Size = new Size(180, 22);
            mnuViewCourses.Text = "Xem Danh Sách Học Phần";
            // 
            // mnuRegisterCourse
            // 
            mnuRegisterCourse.Name = "mnuRegisterCourse";
            mnuRegisterCourse.Size = new Size(180, 22);
            mnuRegisterCourse.Text = "Đăng Ký Học Phần";
            // 
            // mnuViewRegistrations
            // 
            mnuViewRegistrations.Name = "mnuViewRegistrations";
            mnuViewRegistrations.Size = new Size(180, 22);
            mnuViewRegistrations.Text = "Xem Đơn Đăng Ký";
            // 
            // mnuCancelCourse
            // 
            mnuCancelCourse.Name = "mnuCancelCourse";
            mnuCancelCourse.Size = new Size(180, 22);
            mnuCancelCourse.Text = "Hủy Đăng Ký";
            // 
            // mnuLecturer
            // 
            mnuLecturer.DropDownItems.AddRange(new ToolStripItem[] { mnuViewAssignments, mnuViewPendingRegistrations, mnuApproveCourse });
            mnuLecturer.Name = "mnuLecturer";
            mnuLecturer.Size = new Size(65, 20);
            mnuLecturer.Text = "&Giảng Viên";
            // 
            // mnuViewAssignments
            // 
            mnuViewAssignments.Name = "mnuViewAssignments";
            mnuViewAssignments.Size = new Size(226, 22);
            mnuViewAssignments.Text = "Xem Lớp Học Phần Được Giao";
            // 
            // mnuViewPendingRegistrations
            // 
            mnuViewPendingRegistrations.Name = "mnuViewPendingRegistrations";
            mnuViewPendingRegistrations.Size = new Size(226, 22);
            mnuViewPendingRegistrations.Text = "Xem Đơn Chờ Duyệt";
            // 
            // mnuApproveCourse
            // 
            mnuApproveCourse.Name = "mnuApproveCourse";
            mnuApproveCourse.Size = new Size(226, 22);
            mnuApproveCourse.Text = "Duyệt Đơn Đăng Ký";
            // 
            // mnuHelp
            // 
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuAbout });
            mnuHelp.Name = "mnuHelp";
            mnuHelp.Size = new Size(47, 20);
            mnuHelp.Text = "&Trợ Giúp";
            // 
            // mnuAbout
            // 
            mnuAbout.Name = "mnuAbout";
            mnuAbout.Size = new Size(131, 22);
            mnuAbout.Text = "Về Ứng Dụng";
            mnuAbout.Click += MnuAbout_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.Location = new Point(350, 45);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(200, 30);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Chào mừng bạn!";
            // 
            // lblUserInfo
            // 
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(350, 85);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(60, 15);
            lblUserInfo.TabIndex = 2;
            lblUserInfo.Text = "User Info";
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Bottom;
            pnlContent.Location = new Point(0, 130);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(900, 420);
            pnlContent.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(900, 550);
            Controls.Add(pnlContent);
            Controls.Add(lblUserInfo);
            Controls.Add(lblWelcome);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý Đăng Ký Học Phần";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuLogout;
        private ToolStripMenuItem mnuExit;
        private ToolStripMenuItem mnuAdmin;
        private ToolStripMenuItem mnuManageStudents;
        private ToolStripMenuItem mnuManageCourses;
        private ToolStripMenuItem mnuManageLecturers;
        private ToolStripMenuItem mnuManageAccounts;
        private ToolStripMenuItem mnuStudent;
        private ToolStripMenuItem mnuViewCourses;
        private ToolStripMenuItem mnuRegisterCourse;
        private ToolStripMenuItem mnuViewRegistrations;
        private ToolStripMenuItem mnuCancelCourse;
        private ToolStripMenuItem mnuLecturer;
        private ToolStripMenuItem mnuViewAssignments;
        private ToolStripMenuItem mnuViewPendingRegistrations;
        private ToolStripMenuItem mnuApproveCourse;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuAbout;
        private Label lblWelcome;
        private Label lblUserInfo;
        private Panel pnlContent;
    }
}
