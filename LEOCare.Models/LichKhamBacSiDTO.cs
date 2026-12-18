using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class LichKhamBacSiDTO
    {
        public int MaLichHen { get; set; }
        public int MaBenhNhan { get; set; }
        public int MaBacSi { get; set; }
        public string TenBenhNhan { get; set; }
        public string SoDienThoaiBenhNhan { get; set; }
        public DateTime NgayKham { get; set; }
        public TimeSpan GioKham { get; set; }
        public string LyDoKham { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; }
        public string TenBacSi { get; set; }
        public string TenChuyenKhoa { get; set; }
        public int? MaPhieuKham { get; set; }
        public bool DuDieuKienBatDau { get; set; }
    }

    public sealed class DanhSachLichKhamBacSiDTO
    {
        public BacSiLichKhamDTO BacSi { get; set; }
        public List<LichKhamBacSiDTO> DanhSach { get; } = new List<LichKhamBacSiDTO>();
    }

    public sealed class BacSiLichKhamDTO
    {
        public int MaBacSi { get; set; }
        public string HoTen { get; set; }
        public string TenChuyenKhoa { get; set; }
    }
}
