using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class DashboardAdminDTO
    {
        public DateTime HomNay { get; set; }
        public int TongBacSi { get; set; }
        public int TongBenhNhan { get; set; }
        public long LuotKhamHomNay { get; set; }
        public int SoLichHenHomNay => LichHenHomNay.Count;
        public List<LuotKhamTheoNgayDTO> LuotKhamBayNgay { get; } = new List<LuotKhamTheoNgayDTO>();
        public List<LichHenDashboardDTO> LichHenHomNay { get; } = new List<LichHenDashboardDTO>();
    }

    public sealed class LuotKhamTheoNgayDTO
    {
        public DateTime Ngay { get; set; }
        public long SoLuot { get; set; }
    }

    public sealed class LichHenDashboardDTO
    {
        public TimeSpan GioKham { get; set; }
        public string HoTenBenhNhan { get; set; }
        public string HoTenBacSi { get; set; }
        public string TrangThai { get; set; }
    }
}
