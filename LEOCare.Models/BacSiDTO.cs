using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class BacSiDTO
    {
        public int MaBacSi { get; set; }
        public int? MaTaiKhoan { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public int MaChuyenKhoa { get; set; }
        public string TenChuyenKhoa { get; set; }
        public string TenDangNhap { get; set; }
        public string AnhDaiDien { get; set; }
        public string HocVi { get; set; }
        public int? SoNamKinhNghiem { get; set; }
        public string GioiThieu { get; set; }
        public string QuaTrinhCongTac { get; set; }
        public string DiaChi { get; set; }
        public string SoGiayPhepHanhNghe { get; set; }
        public bool TrangThaiLamViec { get; set; } = true;
        public TrangThaiLienKetBacSi TrangThaiLienKet { get; set; }
    }

    public enum TrangThaiLienKetBacSi
    {
        ChuaLienKet,
        HoatDong,
        BiKhoa,
        DaXoa,
        SaiVaiTro,
        KhongTonTai
    }

    public sealed class TaiKhoanLienKetBacSiDTO
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; }
    }

    public sealed class DanhSachBacSiDTO
    {
        public long TongSoBacSi { get; set; }
        public long SoBacSiDaLienKet { get; set; }
        public long SoBacSiChuaLienKet { get; set; }
        public List<BacSiDTO> BacSi { get; } = new List<BacSiDTO>();
    }
}
