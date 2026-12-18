using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class PhieuKhamDTO
    {
        public int MaPhieuKham { get; set; }
        public int MaLichHen { get; set; }
        public int MaBacSi { get; set; }
        public int MaBenhNhan { get; set; }
        public string TenBenhNhan { get; set; }
        public string SoDienThoaiBenhNhan { get; set; }
        public string TenBacSi { get; set; }
        public string TenChuyenKhoa { get; set; }
        public string TrieuChung { get; set; }
        public string ChanDoan { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayKham { get; set; }
    }

    public sealed class DanhSachPhieuKhamDTO
    {
        public long TongSo { get; set; }
        public long HomNay { get; set; }
        public long TrongThang { get; set; }
        public List<PhieuKhamDTO> DanhSach { get; } = new List<PhieuKhamDTO>();
        public List<BacSiLocPhieuKhamDTO> BacSi { get; } = new List<BacSiLocPhieuKhamDTO>();
    }

    public sealed class BacSiLocPhieuKhamDTO
    {
        public int MaBacSi { get; set; }
        public string HoTen { get; set; }
        public string TenChuyenKhoa { get; set; }
        public bool DangLamViec { get; set; }
    }
}
