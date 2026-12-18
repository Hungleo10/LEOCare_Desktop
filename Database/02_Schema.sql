-- =====================================================================
-- LEOCare_Desktop - 02: Schema
-- Chạy sau 01_CreateDatabase.sql trên database LEOCare_Desktop trống.
-- Gồm 12 bảng, Primary Key, Foreign Key, Check, Default và các unique index.
-- LichHen dùng filtered unique index cho lịch đang hiệu lực
-- (Chờ xác nhận / Đã xác nhận).
-- =====================================================================

USE [LEOCare_Desktop];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-- 1. ChuyenKhoa
CREATE TABLE [dbo].[ChuyenKhoa](
    [MaChuyenKhoa] [int] IDENTITY(1,1) NOT NULL,
    [TenChuyenKhoa] [nvarchar](100) NOT NULL,
    [MoTa] [nvarchar](max) NULL,
    PRIMARY KEY CLUSTERED ([MaChuyenKhoa] ASC),
    UNIQUE NONCLUSTERED ([TenChuyenKhoa] ASC)
);
GO

-- 2. TaiKhoan
CREATE TABLE [dbo].[TaiKhoan](
    [MaTaiKhoan] [int] IDENTITY(1,1) NOT NULL,
    [TenDangNhap] [varchar](50) NOT NULL,
    [MatKhau] [varchar](255) NOT NULL,
    [VaiTro] [varchar](20) NOT NULL,
    [TrangThai] [bit] NOT NULL,
    [Salt] [varchar](64) NULL,
    [DaXoa] [bit] NOT NULL,
    PRIMARY KEY CLUSTERED ([MaTaiKhoan] ASC),
    UNIQUE NONCLUSTERED ([TenDangNhap] ASC)
);
GO

-- 3. BacSi
CREATE TABLE [dbo].[BacSi](
    [MaBacSi] [int] IDENTITY(1,1) NOT NULL,
    [MaTaiKhoan] [int] NULL,
    [HoTen] [nvarchar](100) NOT NULL,
    [NgaySinh] [date] NULL,
    [GioiTinh] [nvarchar](10) NULL,
    [SoDienThoai] [varchar](15) NULL,
    [Email] [varchar](100) NULL,
    [MaChuyenKhoa] [int] NOT NULL,
    [AnhDaiDien] [nvarchar](255) NULL,
    [HocVi] [nvarchar](100) NULL,
    [SoNamKinhNghiem] [int] NULL,
    [GioiThieu] [nvarchar](max) NULL,
    [QuaTrinhCongTac] [nvarchar](max) NULL,
    [DiaChi] [nvarchar](200) NULL,
    [SoGiayPhepHanhNghe] [varchar](50) NULL,
    [TrangThaiLamViec] [bit] NOT NULL,
    PRIMARY KEY CLUSTERED ([MaBacSi] ASC)
);
GO

-- 4. BenhNhan
CREATE TABLE [dbo].[BenhNhan](
    [MaBenhNhan] [int] IDENTITY(1,1) NOT NULL,
    [MaTaiKhoan] [int] NULL,
    [HoTen] [nvarchar](100) NOT NULL,
    [NgaySinh] [date] NULL,
    [GioiTinh] [nvarchar](10) NULL,
    [SoDienThoai] [varchar](15) NULL,
    [Email] [varchar](100) NULL,
    [DiaChi] [nvarchar](200) NULL,
    PRIMARY KEY CLUSTERED ([MaBenhNhan] ASC)
);
GO

-- 5. Thuoc
CREATE TABLE [dbo].[Thuoc](
    [MaThuoc] [int] IDENTITY(1,1) NOT NULL,
    [TenThuoc] [nvarchar](200) NOT NULL,
    [DonViTinh] [nvarchar](50) NOT NULL,
    [Gia] [decimal](18, 2) NOT NULL,
    [SoLuongTon] [int] NOT NULL,
    [MoTa] [nvarchar](500) NULL,
    [HoatChat] [nvarchar](200) NULL,
    [HamLuong] [nvarchar](100) NULL,
    [DangBaoChe] [nvarchar](100) NULL,
    [NhaSanXuat] [nvarchar](200) NULL,
    [TrangThai] [bit] NOT NULL,
    PRIMARY KEY CLUSTERED ([MaThuoc] ASC)
);
GO

-- 6. LichLamViec
CREATE TABLE [dbo].[LichLamViec](
    [MaLichLamViec] [int] IDENTITY(1,1) NOT NULL,
    [MaBacSi] [int] NOT NULL,
    [NgayLam] [date] NOT NULL,
    [GioBatDau] [time](7) NOT NULL,
    [GioKetThuc] [time](7) NOT NULL,
    PRIMARY KEY CLUSTERED ([MaLichLamViec] ASC)
);
GO

-- 7. LichHen
CREATE TABLE [dbo].[LichHen](
    [MaLichHen] [int] IDENTITY(1,1) NOT NULL,
    [MaBenhNhan] [int] NOT NULL,
    [MaBacSi] [int] NOT NULL,
    [NgayKham] [date] NOT NULL,
    [GioKham] [time](7) NOT NULL,
    [LyDoKham] [nvarchar](500) NULL,
    [TrangThai] [nvarchar](30) NOT NULL,
    [GhiChu] [nvarchar](1000) NULL,
    [NgayTao] [datetime2](0) NULL,
    PRIMARY KEY CLUSTERED ([MaLichHen] ASC)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_LichHen_BacSi_Ngay_Gio_HieuLuc]
    ON [dbo].[LichHen] ([MaBacSi] ASC, [NgayKham] ASC, [GioKham] ASC)
    WHERE [TrangThai] IN (N'Chờ xác nhận', N'Đã xác nhận');
GO

-- 8. PhieuKham
CREATE TABLE [dbo].[PhieuKham](
    [MaPhieuKham] [int] IDENTITY(1,1) NOT NULL,
    [MaLichHen] [int] NOT NULL,
    [TrieuChung] [nvarchar](1000) NULL,
    [ChanDoan] [nvarchar](1000) NULL,
    [GhiChu] [nvarchar](1000) NULL,
    [NgayKham] [datetime] NOT NULL,
    PRIMARY KEY CLUSTERED ([MaPhieuKham] ASC)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [UX_PhieuKham_MaLichHen] ON [dbo].[PhieuKham]([MaLichHen] ASC);
GO

-- 9. DonThuoc
CREATE TABLE [dbo].[DonThuoc](
    [MaDonThuoc] [int] IDENTITY(1,1) NOT NULL,
    [MaPhieuKham] [int] NOT NULL,
    [NgayKeDon] [datetime] NOT NULL,
    [GhiChu] [nvarchar](500) NULL,
    [TrangThai] [nvarchar](20) NOT NULL,
    PRIMARY KEY CLUSTERED ([MaDonThuoc] ASC),
    CONSTRAINT [UQ_DonThuoc_MaPhieuKham] UNIQUE NONCLUSTERED ([MaPhieuKham] ASC)
);
GO

-- 10. ChiTietDonThuoc
CREATE TABLE [dbo].[ChiTietDonThuoc](
    [MaChiTiet] [int] IDENTITY(1,1) NOT NULL,
    [MaDonThuoc] [int] NOT NULL,
    [MaThuoc] [int] NOT NULL,
    [SoLuong] [int] NOT NULL,
    [CachDung] [nvarchar](500) NULL,
    [DonGia] [decimal](18, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([MaChiTiet] ASC)
);
GO

-- 11. LienHe
CREATE TABLE [dbo].[LienHe](
    [MaLienHe] [int] IDENTITY(1,1) NOT NULL,
    [HoTen] [nvarchar](100) NOT NULL,
    [Email] [nvarchar](150) NOT NULL,
    [SoDienThoai] [varchar](15) NULL,
    [ChuDe] [nvarchar](200) NOT NULL,
    [NoiDung] [nvarchar](max) NOT NULL,
    [NgayGui] [datetime] NOT NULL,
    [TrangThai] [bit] NOT NULL,
    PRIMARY KEY CLUSTERED ([MaLienHe] ASC)
);
GO

-- 12. TinTuc
CREATE TABLE [dbo].[TinTuc](
    [MaTinTuc] [int] IDENTITY(1,1) NOT NULL,
    [TieuDe] [nvarchar](250) NOT NULL,
    [TomTat] [nvarchar](500) NOT NULL,
    [NoiDung] [nvarchar](max) NOT NULL,
    [AnhDaiDien] [nvarchar](500) NULL,
    [DanhMuc] [nvarchar](100) NOT NULL,
    [NgayDang] [datetime] NOT NULL,
    [TrangThai] [bit] NOT NULL,
    PRIMARY KEY CLUSTERED ([MaTinTuc] ASC)
);
GO

-- =====================================================================
-- DEFAULT CONSTRAINTS
-- =====================================================================
ALTER TABLE [dbo].[BacSi] ADD CONSTRAINT [DF_BacSi_TrangThaiLamViec] DEFAULT ((1)) FOR [TrangThaiLamViec];
GO
ALTER TABLE [dbo].[DonThuoc] ADD CONSTRAINT [DF_DonThuoc_NgayKeDon] DEFAULT (getdate()) FOR [NgayKeDon];
GO
ALTER TABLE [dbo].[DonThuoc] ADD CONSTRAINT [DF_DonThuoc_TrangThai] DEFAULT (N'BanNhap') FOR [TrangThai];
GO
ALTER TABLE [dbo].[LichHen] ADD CONSTRAINT [DF_LichHen_TrangThai] DEFAULT (N'Chờ xác nhận') FOR [TrangThai];
GO
ALTER TABLE [dbo].[LienHe] ADD CONSTRAINT [DF_LienHe_NgayGui] DEFAULT (getdate()) FOR [NgayGui];
GO
ALTER TABLE [dbo].[LienHe] ADD CONSTRAINT [DF_LienHe_TrangThai] DEFAULT ((0)) FOR [TrangThai];
GO
ALTER TABLE [dbo].[PhieuKham] ADD CONSTRAINT [DF_PhieuKham_NgayKham] DEFAULT (getdate()) FOR [NgayKham];
GO
ALTER TABLE [dbo].[TaiKhoan] ADD CONSTRAINT [DF_TaiKhoan_TrangThai] DEFAULT ((1)) FOR [TrangThai];
GO
ALTER TABLE [dbo].[TaiKhoan] ADD CONSTRAINT [DF_TaiKhoan_DaXoa] DEFAULT ((0)) FOR [DaXoa];
GO
ALTER TABLE [dbo].[Thuoc] ADD CONSTRAINT [DF_Thuoc_SoLuongTon] DEFAULT ((0)) FOR [SoLuongTon];
GO
ALTER TABLE [dbo].[Thuoc] ADD CONSTRAINT [DF_Thuoc_TrangThai] DEFAULT ((1)) FOR [TrangThai];
GO
ALTER TABLE [dbo].[TinTuc] ADD CONSTRAINT [DF_TinTuc_NgayDang] DEFAULT (getdate()) FOR [NgayDang];
GO
ALTER TABLE [dbo].[TinTuc] ADD CONSTRAINT [DF_TinTuc_TrangThai] DEFAULT ((0)) FOR [TrangThai];
GO

-- =====================================================================
-- FOREIGN KEYS
-- =====================================================================
ALTER TABLE [dbo].[BacSi] WITH CHECK ADD CONSTRAINT [FK_BacSi_ChuyenKhoa] FOREIGN KEY([MaChuyenKhoa]) REFERENCES [dbo].[ChuyenKhoa] ([MaChuyenKhoa]);
GO
ALTER TABLE [dbo].[BacSi] CHECK CONSTRAINT [FK_BacSi_ChuyenKhoa];
GO
ALTER TABLE [dbo].[BacSi] WITH CHECK ADD CONSTRAINT [FK_BacSi_TaiKhoan] FOREIGN KEY([MaTaiKhoan]) REFERENCES [dbo].[TaiKhoan] ([MaTaiKhoan]);
GO
ALTER TABLE [dbo].[BacSi] CHECK CONSTRAINT [FK_BacSi_TaiKhoan];
GO
ALTER TABLE [dbo].[BenhNhan] WITH CHECK ADD CONSTRAINT [FK_BenhNhan_TaiKhoan] FOREIGN KEY([MaTaiKhoan]) REFERENCES [dbo].[TaiKhoan] ([MaTaiKhoan]);
GO
ALTER TABLE [dbo].[BenhNhan] CHECK CONSTRAINT [FK_BenhNhan_TaiKhoan];
GO
ALTER TABLE [dbo].[ChiTietDonThuoc] WITH CHECK ADD CONSTRAINT [FK_ChiTietDonThuoc_DonThuoc] FOREIGN KEY([MaDonThuoc]) REFERENCES [dbo].[DonThuoc] ([MaDonThuoc]);
GO
ALTER TABLE [dbo].[ChiTietDonThuoc] CHECK CONSTRAINT [FK_ChiTietDonThuoc_DonThuoc];
GO
ALTER TABLE [dbo].[ChiTietDonThuoc] WITH CHECK ADD CONSTRAINT [FK_ChiTietDonThuoc_Thuoc] FOREIGN KEY([MaThuoc]) REFERENCES [dbo].[Thuoc] ([MaThuoc]);
GO
ALTER TABLE [dbo].[ChiTietDonThuoc] CHECK CONSTRAINT [FK_ChiTietDonThuoc_Thuoc];
GO
ALTER TABLE [dbo].[DonThuoc] WITH CHECK ADD CONSTRAINT [FK_DonThuoc_PhieuKham] FOREIGN KEY([MaPhieuKham]) REFERENCES [dbo].[PhieuKham] ([MaPhieuKham]);
GO
ALTER TABLE [dbo].[DonThuoc] CHECK CONSTRAINT [FK_DonThuoc_PhieuKham];
GO
ALTER TABLE [dbo].[LichHen] WITH CHECK ADD CONSTRAINT [FK_LichHen_BacSi] FOREIGN KEY([MaBacSi]) REFERENCES [dbo].[BacSi] ([MaBacSi]);
GO
ALTER TABLE [dbo].[LichHen] CHECK CONSTRAINT [FK_LichHen_BacSi];
GO
ALTER TABLE [dbo].[LichHen] WITH CHECK ADD CONSTRAINT [FK_LichHen_BenhNhan] FOREIGN KEY([MaBenhNhan]) REFERENCES [dbo].[BenhNhan] ([MaBenhNhan]);
GO
ALTER TABLE [dbo].[LichHen] CHECK CONSTRAINT [FK_LichHen_BenhNhan];
GO
ALTER TABLE [dbo].[LichLamViec] WITH CHECK ADD CONSTRAINT [FK_LichLamViec_BacSi] FOREIGN KEY([MaBacSi]) REFERENCES [dbo].[BacSi] ([MaBacSi]);
GO
ALTER TABLE [dbo].[LichLamViec] CHECK CONSTRAINT [FK_LichLamViec_BacSi];
GO
ALTER TABLE [dbo].[PhieuKham] WITH CHECK ADD CONSTRAINT [FK_PhieuKham_LichHen] FOREIGN KEY([MaLichHen]) REFERENCES [dbo].[LichHen] ([MaLichHen]);
GO
ALTER TABLE [dbo].[PhieuKham] CHECK CONSTRAINT [FK_PhieuKham_LichHen];
GO

-- =====================================================================
-- CHECK CONSTRAINTS
-- =====================================================================
ALTER TABLE [dbo].[ChiTietDonThuoc] WITH CHECK ADD CONSTRAINT [CK_ChiTietDonThuoc_SoLuong] CHECK (([SoLuong]>(0)));
GO
ALTER TABLE [dbo].[ChiTietDonThuoc] CHECK CONSTRAINT [CK_ChiTietDonThuoc_SoLuong];
GO
ALTER TABLE [dbo].[DonThuoc] WITH CHECK ADD CONSTRAINT [CK_DonThuoc_TrangThai] CHECK (([TrangThai]=N'HoanTat' OR [TrangThai]=N'BanNhap'));
GO
ALTER TABLE [dbo].[DonThuoc] CHECK CONSTRAINT [CK_DonThuoc_TrangThai];
GO
ALTER TABLE [dbo].[LichLamViec] WITH CHECK ADD CONSTRAINT [CK_LichLamViec_Gio] CHECK (([GioKetThuc]>[GioBatDau]));
GO
ALTER TABLE [dbo].[LichLamViec] CHECK CONSTRAINT [CK_LichLamViec_Gio];
GO
ALTER TABLE [dbo].[TaiKhoan] WITH CHECK ADD CONSTRAINT [CK_TaiKhoan_VaiTro] CHECK ((([VaiTro]) collate Latin1_General_100_BIN2=N'BenhNhan' OR ([VaiTro]) collate Latin1_General_100_BIN2=N'BacSi' OR ([VaiTro]) collate Latin1_General_100_BIN2=N'Admin'));
GO
ALTER TABLE [dbo].[TaiKhoan] CHECK CONSTRAINT [CK_TaiKhoan_VaiTro];
GO
ALTER TABLE [dbo].[Thuoc] WITH CHECK ADD CONSTRAINT [CK_Thuoc_Gia] CHECK (([Gia]>=(0)));
GO
ALTER TABLE [dbo].[Thuoc] CHECK CONSTRAINT [CK_Thuoc_Gia];
GO
ALTER TABLE [dbo].[Thuoc] WITH CHECK ADD CONSTRAINT [CK_Thuoc_SoLuongTon] CHECK (([SoLuongTon]>=(0)));
GO
ALTER TABLE [dbo].[Thuoc] CHECK CONSTRAINT [CK_Thuoc_SoLuongTon];
GO
