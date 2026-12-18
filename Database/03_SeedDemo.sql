-- =====================================================================
-- LEOCare_Desktop - 03: Dữ liệu demo
-- Nguồn dữ liệu: database LEOCare_Desktop (37 bản ghi trên 10 bảng).
-- Yêu cầu: chạy sau 01_CreateDatabase.sql và 02_Schema.sql trên database trống.
-- Dữ liệu demo giả; có hash/salt PBKDF2 của tài khoản demo, không có mật khẩu plaintext.
-- LienHe và TinTuc để trống, không seed. AnhDaiDien của BacSi đặt NULL.
-- =====================================================================

USE [LEOCare_Desktop];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Guard: chỉ seed khi toàn bộ 12 bảng đang trống.
    IF EXISTS (SELECT 1 FROM [dbo].[ChuyenKhoa])
        OR EXISTS (SELECT 1 FROM [dbo].[TaiKhoan])
        OR EXISTS (SELECT 1 FROM [dbo].[BacSi])
        OR EXISTS (SELECT 1 FROM [dbo].[BenhNhan])
        OR EXISTS (SELECT 1 FROM [dbo].[Thuoc])
        OR EXISTS (SELECT 1 FROM [dbo].[LichLamViec])
        OR EXISTS (SELECT 1 FROM [dbo].[LichHen])
        OR EXISTS (SELECT 1 FROM [dbo].[PhieuKham])
        OR EXISTS (SELECT 1 FROM [dbo].[DonThuoc])
        OR EXISTS (SELECT 1 FROM [dbo].[ChiTietDonThuoc])
        OR EXISTS (SELECT 1 FROM [dbo].[LienHe])
        OR EXISTS (SELECT 1 FROM [dbo].[TinTuc])
    BEGIN
        THROW 51000, N'Database LEOCare_Desktop đã có dữ liệu. Dừng seed để tránh ghi đè hoặc trộn dữ liệu demo.', 1;
    END;

    -- 1. ChuyenKhoa (7 bản ghi)
    SET IDENTITY_INSERT [dbo].[ChuyenKhoa] ON;
    INSERT INTO [dbo].[ChuyenKhoa] ([MaChuyenKhoa], [TenChuyenKhoa], [MoTa])
    VALUES (1, N'Nội tổng quát', N'Khám và điều trị các bệnh nội khoa.');
    INSERT INTO [dbo].[ChuyenKhoa] ([MaChuyenKhoa], [TenChuyenKhoa], [MoTa])
    VALUES (2, N'Tim mạch', N'Khám và điều trị bệnh lý tim mạch.');
    INSERT INTO [dbo].[ChuyenKhoa] ([MaChuyenKhoa], [TenChuyenKhoa], [MoTa])
    VALUES (3, N'Nhi khoa', N'Khám và chăm sóc sức khỏe trẻ em.');
    INSERT INTO [dbo].[ChuyenKhoa] ([MaChuyenKhoa], [TenChuyenKhoa], [MoTa])
    VALUES (4, N'Da liễu', N'Khám và điều trị các bệnh về da.');
    INSERT INTO [dbo].[ChuyenKhoa] ([MaChuyenKhoa], [TenChuyenKhoa], [MoTa])
    VALUES (5, N'Tai mũi họng', N'Khám và điều trị bệnh tai mũi họng.');
    INSERT INTO [dbo].[ChuyenKhoa] ([MaChuyenKhoa], [TenChuyenKhoa], [MoTa])
    VALUES (6, N'Răng hàm mặt', N'Khám và điều trị các bệnh răng miệng.');
    INSERT INTO [dbo].[ChuyenKhoa] ([MaChuyenKhoa], [TenChuyenKhoa], [MoTa])
    VALUES (8, N'Cơ xương khớp', N'Khám và điều trị bệnh lý cơ xương khớp.');
    SET IDENTITY_INSERT [dbo].[ChuyenKhoa] OFF;

    -- 2. TaiKhoan (4 bản ghi)
    SET IDENTITY_INSERT [dbo].[TaiKhoan] ON;
    INSERT INTO [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [Salt], [DaXoa])
    VALUES (1, 'admin', 'pbkdf2-sha256$v1$600000$z1+OA2ZCDYx9hRxtGMuqxvf4JQJ0SzC9h+z+o5fE8Ng=', 'Admin', 1, 'VtchBHlYgzA70eh5C3a4dg==', 0);
    INSERT INTO [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [Salt], [DaXoa])
    VALUES (2, 'BSMinhAnh', 'pbkdf2-sha256$v1$600000$ETzEUm7Jb+c9JC7Qxtvz4XszRCME+ojR0+Wr8sYws0Y=', 'BacSi', 1, '68uGCKeNrmZTaraRb+p80A==', 0);
    INSERT INTO [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [Salt], [DaXoa])
    VALUES (3, 'benhnhan_test', 'pbkdf2-sha256$v1$600000$pKtuNCiaWBnmGneTWU1k02xq8iZrp8HgM3llMfaza7c=', 'BenhNhan', 1, 'lC0QgL/HfmUGsFbw71nnCQ==', 0);
    INSERT INTO [dbo].[TaiKhoan] ([MaTaiKhoan], [TenDangNhap], [MatKhau], [VaiTro], [TrangThai], [Salt], [DaXoa])
    VALUES (4, 'BSThuHa', 'pbkdf2-sha256$v1$600000$FWmmtwJUMfv4WM/9JTf7qslRh7m9S5cS7BH7BeLMg9w=', 'BacSi', 1, 'fgjKgbSNNyaBAldbyGw+3w==', 0);
    SET IDENTITY_INSERT [dbo].[TaiKhoan] OFF;

    -- 3. BacSi (2 bản ghi)
    SET IDENTITY_INSERT [dbo].[BacSi] ON;
    INSERT INTO [dbo].[BacSi] ([MaBacSi], [MaTaiKhoan], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [Email], [MaChuyenKhoa], [AnhDaiDien], [HocVi], [SoNamKinhNghiem], [GioiThieu], [QuaTrinhCongTac], [DiaChi], [SoGiayPhepHanhNghe], [TrangThaiLamViec])
    VALUES (1, 2, N'Nguyễn Minh Anh', CONVERT(date, '1985-11-12', 23), NULL, '0900000001', 'minhanh@gmail.com', 1, NULL, N'Bác sĩ chuyên khoa II', 15, N'Bác sĩ Nguyễn Minh Anh có 15 năm kinh nghiệm trong lĩnh vực nội khoa, chuyên thăm khám, tư vấn và điều trị các bệnh lý nội tổng quát, tăng huyết áp, đái tháo đường và rối loạn chuyển hóa. Luôn tận tâm với bệnh nhân, chú trọng nâng cao chất lượng khám chữa bệnh và chăm sóc sức khỏe toàn diện.', N'2011 – 2016: Bác sĩ điều trị tại khoa Nội, bệnh viện đa khoa.' + NCHAR(10) + NCHAR(10) + N'2016 – 2022: Bác sĩ chuyên khoa Nội tổng quát.' + NCHAR(10) + NCHAR(10) + N'2022 – Nay: Bác sĩ chuyên khoa Nội tổng quát tại phòng khám LEOCare.', N'Việt Trì, Phú Thọ', 'DEMO-BS-0001', 1);
    INSERT INTO [dbo].[BacSi] ([MaBacSi], [MaTaiKhoan], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [Email], [MaChuyenKhoa], [AnhDaiDien], [HocVi], [SoNamKinhNghiem], [GioiThieu], [QuaTrinhCongTac], [DiaChi], [SoGiayPhepHanhNghe], [TrangThaiLamViec])
    VALUES (3, 4, N'Lê Thu Hà', CONVERT(date, '1995-05-22', 23), N'Nữ', '0900000004', 'thuha@gmail.com', 3, NULL, N'Bác sĩ chuyên khoa I', 7, N'Bác sĩ Lê Thu Hà có 7 năm kinh nghiệm trong lĩnh vực nhi khoa, chuyên khám và điều trị các bệnh lý thường gặp ở trẻ em, tư vấn dinh dưỡng và theo dõi sự phát triển của trẻ. Với phong cách làm việc nhẹ nhàng, tận tâm và trách nhiệm, bác sĩ luôn hướng đến việc mang lại sự an tâm cho trẻ và gia đình.', N'2019 – 2022: Bác sĩ điều trị tại khoa Nhi, bệnh viện đa khoa.' + NCHAR(10) + NCHAR(10) + NCHAR(13) + NCHAR(10) + N'2022 – 2024: Bác sĩ chuyên khoa Nhi tại cơ sở y tế.' + NCHAR(13) + NCHAR(10) + NCHAR(10) + NCHAR(10) + N'2024 – Nay: Bác sĩ chuyên khoa Nhi tại phòng khám LEOCare.', N'Bắc Yên, Sơn La', 'DEMO-BS-0003', 1);
    SET IDENTITY_INSERT [dbo].[BacSi] OFF;

    -- 4. BenhNhan (3 bản ghi)
    SET IDENTITY_INSERT [dbo].[BenhNhan] ON;
    INSERT INTO [dbo].[BenhNhan] ([MaBenhNhan], [MaTaiKhoan], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [Email], [DiaChi])
    VALUES (1, 3, N'Nguyễn Đức Thành', CONVERT(date, '2005-01-12', 23), N'Nam', '0324567891', 'ducthanh@gmail.com', N'Việt Trì - Phú Thọ');
    INSERT INTO [dbo].[BenhNhan] ([MaBenhNhan], [MaTaiKhoan], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [Email], [DiaChi])
    VALUES (2, NULL, N'Nguyễn Văn A', CONVERT(date, '1999-12-16', 23), N'Nam', '0345678915', 'vana1999@gmail.com', N'Bắc Yên - Sơn La');
    INSERT INTO [dbo].[BenhNhan] ([MaBenhNhan], [MaTaiKhoan], [HoTen], [NgaySinh], [GioiTinh], [SoDienThoai], [Email], [DiaChi])
    VALUES (3, NULL, N'Nguyên Minh Anh', CONVERT(date, '2006-10-11', 23), N'Nữ', '0356784510', 'minhanh@gmail.com', N'Hà Nội');
    SET IDENTITY_INSERT [dbo].[BenhNhan] OFF;

    -- 5. Thuoc (4 bản ghi)
    SET IDENTITY_INSERT [dbo].[Thuoc] ON;
    INSERT INTO [dbo].[Thuoc] ([MaThuoc], [TenThuoc], [DonViTinh], [Gia], [SoLuongTon], [MoTa], [HoatChat], [HamLuong], [DangBaoChe], [NhaSanXuat], [TrangThai])
    VALUES (1, N'Paracetamol 500mg', N'Viên', 1500.00, 140, N'Thuốc giảm đau và hạ sốt.', N'Paracetamol', N'500 mg', N'Viên nén', N'DHG Pharma', 1);
    INSERT INTO [dbo].[Thuoc] ([MaThuoc], [TenThuoc], [DonViTinh], [Gia], [SoLuongTon], [MoTa], [HoatChat], [HamLuong], [DangBaoChe], [NhaSanXuat], [TrangThai])
    VALUES (2, N'Amoxicillin 500mg', N'Viên', 3500.00, 6, N'Kháng sinh nhóm penicillin, sử dụng theo chỉ định của bác sĩ.', N'Amoxicillin', N'500 mg', N'Viên nang cứng', N'Imexpharm', 1);
    INSERT INTO [dbo].[Thuoc] ([MaThuoc], [TenThuoc], [DonViTinh], [Gia], [SoLuongTon], [MoTa], [HoatChat], [HamLuong], [DangBaoChe], [NhaSanXuat], [TrangThai])
    VALUES (3, N'Vitamin C 500mg', N'Viên', 2000.00, 0, N'Bổ sung vitamin C.', N'Acid ascorbic', N'500 mg', N'Viên nén', N'Traphaco', 1);
    INSERT INTO [dbo].[Thuoc] ([MaThuoc], [TenThuoc], [DonViTinh], [Gia], [SoLuongTon], [MoTa], [HoatChat], [HamLuong], [DangBaoChe], [NhaSanXuat], [TrangThai])
    VALUES (4, N'Cetirizine 10mg', N'Viên', 2500.00, 0, N'Thuốc kháng histamin dùng trong điều trị triệu chứng dị ứng.', N'Cetirizine', N'10 mg', N'Viên nén', N'Domesco', 0);
    SET IDENTITY_INSERT [dbo].[Thuoc] OFF;

    -- 6. LichLamViec (10 bản ghi)
    SET IDENTITY_INSERT [dbo].[LichLamViec] ON;
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (1, 1, CONVERT(date, '2026-11-30', 23), CONVERT(time(7), '08:00:00'), CONVERT(time(7), '11:30:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (2, 1, CONVERT(date, '2026-11-30', 23), CONVERT(time(7), '13:30:00'), CONVERT(time(7), '17:00:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (3, 1, CONVERT(date, '2026-12-01', 23), CONVERT(time(7), '08:00:00'), CONVERT(time(7), '11:30:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (4, 1, CONVERT(date, '2026-12-02', 23), CONVERT(time(7), '08:00:00'), CONVERT(time(7), '11:30:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (5, 1, CONVERT(date, '2026-12-04', 23), CONVERT(time(7), '13:30:00'), CONVERT(time(7), '17:00:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (6, 1, CONVERT(date, '2026-12-05', 23), CONVERT(time(7), '13:30:00'), CONVERT(time(7), '17:00:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (7, 3, CONVERT(date, '2026-11-30', 23), CONVERT(time(7), '08:00:00'), CONVERT(time(7), '11:00:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (9, 3, CONVERT(date, '2026-12-18', 23), CONVERT(time(7), '07:30:00'), CONVERT(time(7), '11:30:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (20, 3, CONVERT(date, '2026-12-16', 23), CONVERT(time(7), '08:00:00'), CONVERT(time(7), '22:00:00'));
    INSERT INTO [dbo].[LichLamViec] ([MaLichLamViec], [MaBacSi], [NgayLam], [GioBatDau], [GioKetThuc])
    VALUES (21, 3, CONVERT(date, '2026-12-17', 23), CONVERT(time(7), '08:00:00'), CONVERT(time(7), '17:00:00'));
    SET IDENTITY_INSERT [dbo].[LichLamViec] OFF;

    -- 7. LichHen (3 bản ghi)
    SET IDENTITY_INSERT [dbo].[LichHen] ON;
    INSERT INTO [dbo].[LichHen] ([MaLichHen], [MaBenhNhan], [MaBacSi], [NgayKham], [GioKham], [LyDoKham], [TrangThai], [GhiChu], [NgayTao])
    VALUES (3, 1, 3, CONVERT(date, '2026-12-18', 23), CONVERT(time(7), '10:00:00'), NULL, N'Đã xác nhận', NULL, CONVERT(datetime2(0), '2026-12-15T15:05:40', 126));
    INSERT INTO [dbo].[LichHen] ([MaLichHen], [MaBenhNhan], [MaBacSi], [NgayKham], [GioKham], [LyDoKham], [TrangThai], [GhiChu], [NgayTao])
    VALUES (20, 2, 3, CONVERT(date, '2026-12-16', 23), CONVERT(time(7), '21:00:00'), NULL, N'Hoàn thành', NULL, CONVERT(datetime2(0), '2026-12-16T13:31:30', 126));
    INSERT INTO [dbo].[LichHen] ([MaLichHen], [MaBenhNhan], [MaBacSi], [NgayKham], [GioKham], [LyDoKham], [TrangThai], [GhiChu], [NgayTao])
    VALUES (21, 1, 3, CONVERT(date, '2026-12-17', 23), CONVERT(time(7), '09:00:00'), NULL, N'Đã hủy', NULL, CONVERT(datetime2(0), '2026-12-16T16:33:46', 126));
    SET IDENTITY_INSERT [dbo].[LichHen] OFF;

    -- 8. PhieuKham (1 bản ghi)
    SET IDENTITY_INSERT [dbo].[PhieuKham] ON;
    INSERT INTO [dbo].[PhieuKham] ([MaPhieuKham], [MaLichHen], [TrieuChung], [ChanDoan], [GhiChu], [NgayKham])
    VALUES (3, 20, N'Demo phiếu khám', N'Demo phiếu khám', N'Demo phiếu khám', CONVERT(datetime, '2026-12-16T21:01:50.787', 126));
    SET IDENTITY_INSERT [dbo].[PhieuKham] OFF;

    -- 9. DonThuoc (1 bản ghi)
    SET IDENTITY_INSERT [dbo].[DonThuoc] ON;
    INSERT INTO [dbo].[DonThuoc] ([MaDonThuoc], [MaPhieuKham], [NgayKeDon], [GhiChu], [TrangThai])
    VALUES (1, 3, CONVERT(datetime, '2026-12-16T21:02:09.933', 126), NULL, N'HoanTat');
    SET IDENTITY_INSERT [dbo].[DonThuoc] OFF;

    -- 10. ChiTietDonThuoc (2 bản ghi)
    SET IDENTITY_INSERT [dbo].[ChiTietDonThuoc] ON;
    INSERT INTO [dbo].[ChiTietDonThuoc] ([MaChiTiet], [MaDonThuoc], [MaThuoc], [SoLuong], [CachDung], [DonGia])
    VALUES (1, 1, 1, 10, NULL, 1500.00);
    INSERT INTO [dbo].[ChiTietDonThuoc] ([MaChiTiet], [MaDonThuoc], [MaThuoc], [SoLuong], [CachDung], [DonGia])
    VALUES (2, 1, 2, 2, NULL, 3500.00);
    SET IDENTITY_INSERT [dbo].[ChiTietDonThuoc] OFF;

    -- Đặt lại identity theo IDENT_CURRENT của database nguồn.
    DBCC CHECKIDENT (N'[dbo].[ChuyenKhoa]', RESEED, 8) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[TaiKhoan]', RESEED, 5) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[BacSi]', RESEED, 5) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[BenhNhan]', RESEED, 3) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[Thuoc]', RESEED, 4) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[LichLamViec]', RESEED, 21) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[LichHen]', RESEED, 21) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[PhieuKham]', RESEED, 3) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[DonThuoc]', RESEED, 1) WITH NO_INFOMSGS;
    DBCC CHECKIDENT (N'[dbo].[ChiTietDonThuoc]', RESEED, 2) WITH NO_INFOMSGS;

    -- Kiểm tra số lượng bản ghi sau khi seed.
    IF (SELECT COUNT_BIG(*) FROM [dbo].[ChuyenKhoa]) <> 7
        OR (SELECT COUNT_BIG(*) FROM [dbo].[TaiKhoan]) <> 4
        OR (SELECT COUNT_BIG(*) FROM [dbo].[BacSi]) <> 2
        OR (SELECT COUNT_BIG(*) FROM [dbo].[BenhNhan]) <> 3
        OR (SELECT COUNT_BIG(*) FROM [dbo].[Thuoc]) <> 4
        OR (SELECT COUNT_BIG(*) FROM [dbo].[LichLamViec]) <> 10
        OR (SELECT COUNT_BIG(*) FROM [dbo].[LichHen]) <> 3
        OR (SELECT COUNT_BIG(*) FROM [dbo].[PhieuKham]) <> 1
        OR (SELECT COUNT_BIG(*) FROM [dbo].[DonThuoc]) <> 1
        OR (SELECT COUNT_BIG(*) FROM [dbo].[ChiTietDonThuoc]) <> 2
        OR (SELECT COUNT_BIG(*) FROM [dbo].[LienHe]) <> 0
        OR (SELECT COUNT_BIG(*) FROM [dbo].[TinTuc]) <> 0
    BEGIN
        THROW 51001, N'Kiểm tra số lượng bản ghi demo không đạt. Giao dịch sẽ được hoàn tác.', 1;
    END;

    COMMIT TRANSACTION;
    PRINT N'Đã seed 37 bản ghi demo thành công.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    -- SET IDENTITY_INSERT không được rollback theo transaction; luôn tắt tường minh.
    SET IDENTITY_INSERT [dbo].[ChuyenKhoa] OFF;
    SET IDENTITY_INSERT [dbo].[TaiKhoan] OFF;
    SET IDENTITY_INSERT [dbo].[BacSi] OFF;
    SET IDENTITY_INSERT [dbo].[BenhNhan] OFF;
    SET IDENTITY_INSERT [dbo].[Thuoc] OFF;
    SET IDENTITY_INSERT [dbo].[LichLamViec] OFF;
    SET IDENTITY_INSERT [dbo].[LichHen] OFF;
    SET IDENTITY_INSERT [dbo].[PhieuKham] OFF;
    SET IDENTITY_INSERT [dbo].[DonThuoc] OFF;
    SET IDENTITY_INSERT [dbo].[ChiTietDonThuoc] OFF;
    THROW;
END CATCH;
GO
