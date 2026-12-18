using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class DashboardBacSiDTO
    {
        public DateTime HomNay { get; set; }
        public BacSiLichKhamDTO BacSi { get; set; }
        public long LichHenHomNay { get; set; }
        public long DaKhamHomNay { get; set; }
        public long LichBayNgayToi { get; set; }
        public long PhieuKhamThangNay { get; set; }
        public List<LichKhamBacSiDTO> LichKhamHomNay { get; } = new List<LichKhamBacSiDTO>();
        public List<LuotKhamBacSiTheoNgayDTO> LuotKhamBayNgay { get; } = new List<LuotKhamBacSiTheoNgayDTO>();
    }

    public sealed class LuotKhamBacSiTheoNgayDTO
    {
        public DateTime Ngay { get; set; }
        public long SoLuot { get; set; }
    }
}
