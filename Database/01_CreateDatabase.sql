-- =====================================================================
-- LEOCare_Desktop - 01: Tạo database
-- Cách dùng: chạy file này trước, sau đó chạy 02_Schema.sql và 03_SeedDemo.sql.
-- Yêu cầu: tài khoản chạy script có quyền tạo database (nếu database chưa tồn tại).
-- Không xóa database; không chỉ định đường dẫn MDF/LDF cố định.
-- =====================================================================

SET NOCOUNT ON;
GO

IF DB_ID(N'LEOCare_Desktop') IS NULL
BEGIN
    CREATE DATABASE [LEOCare_Desktop]
        COLLATE SQL_Latin1_General_CP1_CI_AS;

    PRINT N'Đã tạo database LEOCare_Desktop (collation SQL_Latin1_General_CP1_CI_AS).';
END
ELSE
BEGIN
    PRINT N'Database LEOCare_Desktop đã tồn tại; bỏ qua bước tạo database.';
END;
GO
