using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class QuanLyTaiKhoanDTO
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
    }

    public sealed class DanhSachTaiKhoanDTO
    {
        public long TongSo { get; set; }
        public long DangHoatDong { get; set; }
        public long BiKhoa => TongSo - DangHoatDong;
        public List<QuanLyTaiKhoanDTO> DanhSach { get; } = new List<QuanLyTaiKhoanDTO>();
    }

    public sealed class ChiTietTaiKhoanDTO
    {
        public QuanLyTaiKhoanDTO TaiKhoan { get; set; }
        public List<HoSoLienKetTaiKhoanDTO> HoSoLienKet { get; } = new List<HoSoLienKetTaiKhoanDTO>();
    }

    public sealed class HoSoLienKetTaiKhoanDTO
    {
        public bool LaBacSi { get; set; }
        public int MaHoSo { get; set; }
        public string HoTen { get; set; }
    }
}
