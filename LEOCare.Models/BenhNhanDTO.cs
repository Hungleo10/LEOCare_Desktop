using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class BenhNhanDTO
    {
        public int MaBenhNhan { get; set; }
        public int? MaTaiKhoan { get; set; }
        public string HoTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string TenDangNhap { get; set; }
        public TrangThaiTaiKhoanBenhNhan TrangThaiLienKet { get; set; }
    }

    public enum TrangThaiTaiKhoanBenhNhan
    {
        ChuaLienKet,
        HoatDong,
        BiKhoa,
        DaXoa,
        SaiVaiTro,
        KhongTonTai
    }

    public sealed class TaiKhoanLienKetBenhNhanDTO
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; }
    }

    public sealed class DanhSachBenhNhanDTO
    {
        public long TongSo { get; set; }
        public long DaLienKet { get; set; }
        public long ChuaLienKet => TongSo - DaLienKet;
        public List<BenhNhanDTO> DanhSach { get; } = new List<BenhNhanDTO>();
    }
}
