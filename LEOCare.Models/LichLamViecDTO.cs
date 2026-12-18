using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class LichLamViecDTO
    {
        public int MaLichLamViec { get; set; }
        public int MaBacSi { get; set; }
        public DateTime NgayLam { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
    }

    public sealed class LichLamViecHienThiDTO
    {
        public LichLamViecDTO Ca { get; set; }
        public string TenBacSi { get; set; }
        public string TenChuyenKhoa { get; set; }
        public bool BacSiDangLamViec { get; set; }

        public int MaLichLamViec => Ca.MaLichLamViec;
        public DateTime NgayLam => Ca.NgayLam;
        public TimeSpan GioBatDau => Ca.GioBatDau;
        public TimeSpan GioKetThuc => Ca.GioKetThuc;
    }

    public sealed class BacSiChonLichDTO
    {
        public int MaBacSi { get; set; }
        public int MaChuyenKhoa { get; set; }
        public string HoTen { get; set; }
        public bool DangLamViec { get; set; }
        public bool KhopBoLoc { get; set; }
    }

    public sealed class DanhSachLichLamViecDTO
    {
        public long SoBacSiTrongTuan { get; set; }
        public long SoCaTrongTuan { get; set; }
        public long SoCaHomNay { get; set; }
        public List<LichLamViecHienThiDTO> DanhSach { get; } = new List<LichLamViecHienThiDTO>();
        public List<BacSiChonLichDTO> BacSi { get; } = new List<BacSiChonLichDTO>();
        public List<ChuyenKhoaDTO> ChuyenKhoa { get; } = new List<ChuyenKhoaDTO>();
    }
}
