using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class LichHenDTO
    {
        public int MaLichHen { get; set; }
        public int MaBacSi { get; set; }
        public int MaBenhNhan { get; set; }
        public DateTime NgayKham { get; set; }
        public TimeSpan GioKham { get; set; }
        public string LyDoKham { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; }
        public DateTime? NgayTao { get; set; }
    }

    public sealed class LichHenHienThiDTO
    {
        public LichHenDTO Ca { get; set; }
        public string TenBenhNhan { get; set; }
        public string SoDienThoaiBenhNhan { get; set; }
        public string TenBacSi { get; set; }
        public string TenChuyenKhoa { get; set; }
        public bool BacSiDangLamViec { get; set; }

        public int MaLichHen => Ca.MaLichHen;
        public int MaBacSi => Ca.MaBacSi;
        public int MaBenhNhan => Ca.MaBenhNhan;
        public DateTime NgayKham => Ca.NgayKham;
        public TimeSpan GioKham => Ca.GioKham;
        public string LyDoKham => Ca.LyDoKham;
        public string GhiChu => Ca.GhiChu;
        public string TrangThai => Ca.TrangThai;
    }

    public sealed class DanhSachLichHenDTO
    {
        public long TongSo { get; set; }
        public long ChoXacNhan { get; set; }
        public long DaXacNhan { get; set; }
        public long HoanThanh { get; set; }
        public long DaHuy { get; set; }
        public List<LichHenHienThiDTO> DanhSach { get; } = new List<LichHenHienThiDTO>();
        public List<BacSiChonLichHenDTO> BacSi { get; } = new List<BacSiChonLichHenDTO>();
        public List<BenhNhanChonLichHenDTO> BenhNhan { get; } = new List<BenhNhanChonLichHenDTO>();
    }

    public sealed class BacSiChonLichHenDTO
    {
        public int MaBacSi { get; set; }
        public int MaChuyenKhoa { get; set; }
        public string HoTen { get; set; }
        public string TenChuyenKhoa { get; set; }
        public bool DangLamViec { get; set; }
    }

    public sealed class BenhNhanChonLichHenDTO
    {
        public int MaBenhNhan { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
    }

    public sealed class KhungGioKhaDungDTO
    {
        public bool CoLichLamViec { get; set; }
        public List<TimeSpan> KhungGio { get; } = new List<TimeSpan>();
    }
}
