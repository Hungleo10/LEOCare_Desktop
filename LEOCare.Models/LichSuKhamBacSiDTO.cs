using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class LichSuKhamBacSiDTO
    {
        public int MaPhieuKham { get; set; }
        public int MaLichHen { get; set; }
        public int MaBenhNhan { get; set; }
        public int MaBacSi { get; set; }
        public string TenBenhNhan { get; set; }
        public string SoDienThoaiBenhNhan { get; set; }
        public DateTime? NgaySinhBenhNhan { get; set; }
        public string GioiTinhBenhNhan { get; set; }
        public string DiaChiBenhNhan { get; set; }
        public string TenBacSi { get; set; }
        public string TenChuyenKhoa { get; set; }
        public DateTime NgayHenKham { get; set; }
        public TimeSpan GioHenKham { get; set; }
        public string LyDoKham { get; set; }
        public DateTime NgayLapPhieuKham { get; set; }
        public string TrieuChung { get; set; }
        public string ChanDoan { get; set; }
        public string GhiChu { get; set; }
    }

    public sealed class DanhSachLichSuKhamBacSiDTO
    {
        public BacSiLichKhamDTO BacSi { get; set; }
        public long TongLuotKham { get; set; }
        public long SoBenhNhan { get; set; }
        public long LuotKhamTrongThang { get; set; }
        public List<LichSuKhamBacSiDTO> DanhSach { get; } = new List<LichSuKhamBacSiDTO>();
    }
}
