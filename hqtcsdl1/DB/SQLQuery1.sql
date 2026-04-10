-- Tạo database
CREATE DATABASE QuanLyDKHP;
GO

USE QuanLyDKHP;
GO

-- Bảng KHOA
CREATE TABLE KHOA (
    MaKhoa VARCHAR(10) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL UNIQUE,
    DiaChi NVARCHAR(200),
    DienThoai VARCHAR(20),
    Email VARCHAR(100),
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

CREATE INDEX IX_KHOA_TenKhoa ON KHOA(TenKhoa);
GO

-- Bảng LOP
CREATE TABLE LOP (
    MaLop VARCHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(50) NOT NULL,
    MaKhoa VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES KHOA(MaKhoa),
    NamHoc VARCHAR(10) NOT NULL,
    SiSo INT DEFAULT 0,
    UNIQUE(TenLop, NamHoc)
);
GO

CREATE INDEX IX_LOP_MaKhoa ON LOP(MaKhoa);
GO

-- Bảng SINHVIEN
CREATE TABLE SINHVIEN (
    MaSV VARCHAR(10) PRIMARY KEY,
    TenSV NVARCHAR(100) NOT NULL,
    NgaySinh DATE NOT NULL,
    GioiTinh BIT DEFAULT 1, -- 1: Nam, 0: Nữ
    Email VARCHAR(100) UNIQUE NOT NULL,
    SDT VARCHAR(20),
    MaLop VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LOP(MaLop),
    TrangThai BIT DEFAULT 1, -- 1: Đang học, 0: Thôi học
    NgayTao DATETIME DEFAULT GETDATE(),
    CONSTRAINT CK_GioiTinh CHECK (GioiTinh IN (0, 1))
);
GO

CREATE INDEX IX_SINHVIEN_MaLop ON SINHVIEN(MaLop);
GO

-- Bảng GIANGVIEN
CREATE TABLE GIANGVIEN (
    MaGV VARCHAR(10) PRIMARY KEY,
    TenGV NVARCHAR(100) NOT NULL,
    HocHam NVARCHAR(50),
    HocVi NVARCHAR(50),
    Email VARCHAR(100) UNIQUE,
    SDT VARCHAR(20),
    MaKhoa VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES KHOA(MaKhoa),
    TrangThai BIT DEFAULT 1, -- 1: Hoạt động, 0: Nghỉ việc
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

CREATE INDEX IX_GIANGVIEN_MaKhoa ON GIANGVIEN(MaKhoa);
GO

-- Bảng TAIKHOAN (Đăng nhập)
CREATE TABLE TAIKHOAN (
    MaTK VARCHAR(10) PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL, -- Hash password (SHA256)
    LoaiTK NVARCHAR(20) NOT NULL, -- 'Admin', 'SinhVien', 'GiaoVien'
    MaSV VARCHAR(10) FOREIGN KEY REFERENCES SINHVIEN(MaSV),
    MaGV VARCHAR(10) FOREIGN KEY REFERENCES GIANGVIEN(MaGV),
    TrangThai BIT DEFAULT 1, -- 1: Hoạt động, 0: Khoá
    NgayTao DATETIME DEFAULT GETDATE(),
    NgayDangNhapCuoi DATETIME,
    CONSTRAINT CK_LoaiTK CHECK (LoaiTK IN (N'Admin', N'SinhVien', N'GiaoVien')),
    CONSTRAINT CK_TaiKhoan_User CHECK (
        (LoaiTK = N'SinhVien' AND MaSV IS NOT NULL AND MaGV IS NULL) OR
        (LoaiTK = N'GiaoVien' AND MaGV IS NOT NULL AND MaSV IS NULL) OR
        (LoaiTK = N'Admin' AND MaSV IS NULL AND MaGV IS NULL)
    )
);
GO

CREATE INDEX IX_TAIKHOAN_TenDangNhap ON TAIKHOAN(TenDangNhap);
CREATE INDEX IX_TAIKHOAN_LoaiTK ON TAIKHOAN(LoaiTK);
GO

-- Bảng HOCPHAN
CREATE TABLE HOCPHAN (
    MaHP VARCHAR(10) PRIMARY KEY,
    TenHP NVARCHAR(100) NOT NULL,
    SoTinChi TINYINT NOT NULL DEFAULT 3, -- Thường 1-4 tín chỉ
    MoTa NVARCHAR(500),
    HocKy VARCHAR(10),
    MaKhoa VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES KHOA(MaKhoa),
    MaHP_TienQuyet VARCHAR(10) FOREIGN KEY REFERENCES HOCPHAN(MaHP),
    CONSTRAINT CK_TinChi CHECK (SoTinChi BETWEEN 1 AND 4)
);
GO

CREATE INDEX IX_HOCPHAN_MaKhoa ON HOCPHAN(MaKhoa);
GO

-- Bảng LOPHOCPHAN
CREATE TABLE LOPHOCPHAN (
    MaLHP VARCHAR(10) PRIMARY KEY,
    MaHP VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES HOCPHAN(MaHP),
    MaGV VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES GIANGVIEN(MaGV),
    HocKy VARCHAR(10) NOT NULL,
    NamHoc VARCHAR(10) NOT NULL,
    SiSoToiDa INT DEFAULT 60 NOT NULL,
    SiSoHienTai INT DEFAULT 0,
    PhongHoc NVARCHAR(20),
    Thu VARCHAR(10),
    Tiet VARCHAR(20),
    NgayTao DATETIME DEFAULT GETDATE(),
    CONSTRAINT CK_SiSo CHECK (SiSoHienTai >= 0 AND SiSoHienTai <= SiSoToiDa)
);
GO

CREATE INDEX IX_LOPHOCPHAN_MaHP ON LOPHOCPHAN(MaHP);
CREATE INDEX IX_LOPHOCPHAN_MaGV ON LOPHOCPHAN(MaGV);
GO

-- Bảng DANGKYHOCPHAN (Đăng ký học phần)
CREATE TABLE DANGKYHOCPHAN (
    MaDK VARCHAR(20) PRIMARY KEY,
    MaSV VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES SINHVIEN(MaSV),
    MaLHP VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LOPHOCPHAN(MaLHP),
    NgayDK DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ duyệt', -- 'Chờ duyệt', 'Đã duyệt', 'Hủy'
    DiemQua FLOAT,
    NgayHuy DATETIME,
    UNIQUE(MaSV, MaLHP), -- Sinh viên không đăng ký 2 lần cùng 1 lớp HP
    CONSTRAINT CK_DiemQua CHECK (DiemQua IS NULL OR (DiemQua >= 0 AND DiemQua <= 10)),
    CONSTRAINT CK_TrangThai CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Hủy'))
);
GO

CREATE INDEX IX_DANGKYHOCPHAN_MaSV ON DANGKYHOCPHAN(MaSV);
CREATE INDEX IX_DANGKYHOCPHAN_MaLHP ON DANGKYHOCPHAN(MaLHP);
CREATE INDEX IX_DANGKYHOCPHAN_TrangThai ON DANGKYHOCPHAN(TrangThai);
GO

-- ====== STORED PROCEDURES ======

-- SP1: Đăng ký học phần
CREATE PROCEDURE sp_DangKyHocPhan
    @MaSV VARCHAR(10),
    @MaLHP VARCHAR(10),
    @MaDK VARCHAR(20) OUTPUT
AS
BEGIN
    BEGIN TRANSACTION
    BEGIN TRY
        -- Kiểm tra sinh viên tồn tại
        IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MaSV = @MaSV AND TrangThai = 1)
        BEGIN
            RAISERROR(N'Sinh viên không tồn tại hoặc đã thôi học', 16, 1);
        END

        -- Kiểm tra lớp học phần tồn tại
        IF NOT EXISTS (SELECT 1 FROM LOPHOCPHAN WHERE MaLHP = @MaLHP)
        BEGIN
            RAISERROR(N'Lớp học phần không tồn tại', 16, 1);
        END

        -- Kiểm tra sĩ số
        IF (SELECT SiSoHienTai FROM LOPHOCPHAN WHERE MaLHP = @MaLHP) >= 
           (SELECT SiSoToiDa FROM LOPHOCPHAN WHERE MaLHP = @MaLHP)
        BEGIN
            RAISERROR(N'Lớp học phần đã đủ sĩ số', 16, 1);
        END

        -- Kiểm tra sinh viên đã đăng ký chưa
        IF EXISTS (SELECT 1 FROM DANGKYHOCPHAN WHERE MaSV = @MaSV AND MaLHP = @MaLHP)
        BEGIN
            RAISERROR(N'Sinh viên đã đăng ký học phần này rồi', 16, 1);
        END

        -- Thêm đăng ký
        SET @MaDK = CONVERT(VARCHAR(20), NEWID());
        INSERT INTO DANGKYHOCPHAN (MaDK, MaSV, MaLHP, NgayDK, TrangThai)
        VALUES (@MaDK, @MaSV, @MaLHP, GETDATE(), N'Chờ duyệt');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        RAISERROR('Lỗi đăng ký học phần', 16, 1);
    END CATCH
END;
GO

-- SP2: Duyệt đăng ký học phần và cập nhật sĩ số
CREATE PROCEDURE sp_DuyetDangKy
    @MaDK VARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION
    BEGIN TRY
        DECLARE @MaLHP VARCHAR(10), @MaSV VARCHAR(10);

        SELECT @MaLHP = MaLHP, @MaSV = MaSV FROM DANGKYHOCPHAN WHERE MaDK = @MaDK;

        -- Cập nhật trạng thái
        UPDATE DANGKYHOCPHAN SET TrangThai = N'Đã duyệt' WHERE MaDK = @MaDK;

        -- Cập nhật sĩ số
        UPDATE LOPHOCPHAN SET SiSoHienTai = SiSoHienTai + 1 WHERE MaLHP = @MaLHP;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        RAISERROR('Lỗi duyệt đăng ký', 16, 1);
    END CATCH
END;
GO

-- SP3: Hủy đăng ký học phần
CREATE PROCEDURE sp_HuyDangKy
    @MaDK VARCHAR(20)
AS
BEGIN
    BEGIN TRANSACTION
    BEGIN TRY
        DECLARE @MaLHP VARCHAR(10), @TrangThai NVARCHAR(50);

        SELECT @MaLHP = MaLHP, @TrangThai = TrangThai FROM DANGKYHOCPHAN WHERE MaDK = @MaDK;

        -- Chỉ hủy nếu chưa duyệt hoặc đã duyệt
        IF @TrangThai = N'Hủy'
        BEGIN
            RAISERROR(N'Đăng ký đã bị hủy rồi', 16, 1);
        END

        UPDATE DANGKYHOCPHAN SET TrangThai = N'Hủy', NgayHuy = GETDATE() WHERE MaDK = @MaDK;

        -- Cập nhật sĩ số nếu đã duyệt
        IF @TrangThai = N'Đã duyệt'
        BEGIN
            UPDATE LOPHOCPHAN SET SiSoHienTai = SiSoHienTai - 1 WHERE MaLHP = @MaLHP;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        RAISERROR('Lỗi hủy đăng ký', 16, 1);
    END CATCH
END;
GO

-- SP4: Lấy danh sách sinh viên theo lớp
CREATE PROCEDURE sp_GetSinhVienByLop
    @MaLop VARCHAR(10)
AS
BEGIN
    SELECT MaSV, TenSV, NgaySinh, Email, SDT, TrangThai
    FROM SINHVIEN
    WHERE MaLop = @MaLop
    ORDER BY TenSV;
END;
GO

-- SP5: Lấy danh sách lớp học phần theo học kỳ
CREATE PROCEDURE sp_GetLopHocPhanByHocKy
    @HocKy VARCHAR(10),
    @NamHoc VARCHAR(10)
AS
BEGIN
    SELECT l.MaLHP, h.MaHP, h.TenHP, g.TenGV, l.SiSoHienTai, l.SiSoToiDa, l.PhongHoc
    FROM LOPHOCPHAN l
    INNER JOIN HOCPHAN h ON l.MaHP = h.MaHP
    INNER JOIN GIANGVIEN g ON l.MaGV = g.MaGV
    WHERE l.HocKy = @HocKy AND l.NamHoc = @NamHoc
    ORDER BY h.TenHP;
END;
GO

-- SP6: Lấy danh sách đăng ký của sinh viên
CREATE PROCEDURE sp_GetDangKyBySinhVien
    @MaSV VARCHAR(10)
AS
BEGIN
    SELECT d.MaDK, h.TenHP, l.PhongHoc, l.Thu, l.Tiet, d.TrangThai, d.DiemQua
    FROM DANGKYHOCPHAN d
    INNER JOIN LOPHOCPHAN l ON d.MaLHP = l.MaLHP
    INNER JOIN HOCPHAN h ON l.MaHP = h.MaHP
    WHERE d.MaSV = @MaSV AND d.TrangThai != N'Hủy'
    ORDER BY l.Thu, l.Tiet;
END;
GO

-- SP7: Kiểm tra login
CREATE PROCEDURE sp_CheckLogin
    @TenDangNhap VARCHAR(50),
    @MatKhau VARCHAR(255)
AS
BEGIN
    SELECT MaTK, TenDangNhap, LoaiTK, MaSV, MaGV, TrangThai
    FROM TAIKHOAN
    WHERE TenDangNhap = @TenDangNhap 
      AND MatKhau = @MatKhau 
      AND TrangThai = 1;
END;
GO

-- SP8: Cập nhật ngày đăng nhập cuối
CREATE PROCEDURE sp_UpdateLastLogin
    @MaTK VARCHAR(10)
AS
BEGIN
    UPDATE TAIKHOAN 
    SET NgayDangNhapCuoi = GETDATE() 
    WHERE MaTK = @MaTK;
END;
GO

-- ====== SAMPLE DATA ======

-- Insert KHOA
INSERT INTO KHOA (MaKhoa, TenKhoa, DiaChi, DienThoai, Email)
VALUES 
    (N'K01', N'Khoa Công Nghệ Thông Tin', N'Tòa A, Lầu 2', N'0123456789', N'cntt@university.edu.vn'),
    (N'K02', N'Khoa Kinh Tế', N'Tòa B, Lầu 3', N'0123456788', N'kinh_te@university.edu.vn');

-- Insert LOP
INSERT INTO LOP (MaLop, TenLop, MaKhoa, NamHoc)
VALUES 
    (N'L01', N'Lớp 1 - K65', N'K01', N'2024'),
    (N'L02', N'Lớp 2 - K65', N'K01', N'2024');

-- Insert SINHVIEN
INSERT INTO SINHVIEN (MaSV, TenSV, NgaySinh, GioiTinh, Email, SDT, MaLop, TrangThai)
VALUES 
    (N'SV001', N'Nguyễn Văn A', N'2004-05-15', 1, N'sv001@student.com', N'0912345678', N'L01', 1),
    (N'SV002', N'Trần Thị B', N'2004-06-20', 0, N'sv002@student.com', N'0912345679', N'L01', 1),
    (N'SV003', N'Phạm Văn C', N'2004-07-10', 1, N'sv003@student.com', N'0912345680', N'L02', 1);

-- Insert GIANGVIEN
INSERT INTO GIANGVIEN (MaGV, TenGV, HocHam, HocVi, Email, SDT, MaKhoa, TrangThai)
VALUES 
    (N'GV001', N'TS. Lê Minh Đức', N'Tiến sĩ', N'TS', N'gv001@university.edu.vn', N'0987654321', N'K01', 1),
    (N'GV002', N'ThS. Hoàng Thị Linh', N'Thạc sĩ', N'ThS', N'gv002@university.edu.vn', N'0987654322', N'K01', 1);

-- Insert HOCPHAN
INSERT INTO HOCPHAN (MaHP, TenHP, SoTinChi, MoTa, HocKy, MaKhoa)
VALUES 
    (N'HP001', N'Lập Trình C', 3, N'Học lập trình cơ bản với C', N'1', N'K01'),
    (N'HP002', N'Cơ Sở Dữ Liệu', 4, N'Học CSDL với SQL Server', N'1', N'K01'),
    (N'HP003', N'Lập Trình Web', 3, N'Học web với ASP.NET', N'2', N'K01');

-- Insert LOPHOCPHAN
INSERT INTO LOPHOCPHAN (MaLHP, MaHP, MaGV, HocKy, NamHoc, SiSoToiDa, SiSoHienTai, PhongHoc, Thu, Tiet)
VALUES 
    (N'LHP001', N'HP001', N'GV001', N'1', N'2024', 30, 0, N'A101', N'Thứ 2', N'1-2'),
    (N'LHP002', N'HP002', N'GV002', N'1', N'2024', 25, 0, N'A102', N'Thứ 3', N'3-4'),
    (N'LHP003', N'HP003', N'GV001', N'2', N'2024', 30, 0, N'A101', N'Thứ 4', N'1-2');

-- Insert TAIKHOAN (Password: 123456 được hash SHA256)
INSERT INTO TAIKHOAN (MaTK, TenDangNhap, MatKhau, LoaiTK, MaSV, MaGV, TrangThai)
VALUES 
    (N'TK_ADMIN', N'admin', N'8D969EEF6ECAD3C29A3A873FBE485C6F3FA8C0E75E2AE2EEE84DC5C99BBDA19', N'Admin', NULL, NULL, 1),
    (N'TK_SV001', N'sv001', N'8D969EEF6ECAD3C29A3A873FBE485C6F3FA8C0E75E2AE2EEE84DC5C99BBDA19', N'SinhVien', N'SV001', NULL, 1),
    (N'TK_SV002', N'sv002', N'8D969EEF6ECAD3C29A3A873FBE485C6F3FA8C0E75E2AE2EEE84DC5C99BBDA19', N'SinhVien', N'SV002', NULL, 1),
    (N'TK_GV001', N'gv001', N'8D969EEF6ECAD3C29A3A873FBE485C6F3FA8C0E75E2AE2EEE84DC5C99BBDA19', N'GiaoVien', NULL, N'GV001', 1);

GO
