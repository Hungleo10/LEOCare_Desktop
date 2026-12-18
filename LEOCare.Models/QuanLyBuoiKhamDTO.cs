using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class BuoiKhamBacSiDTO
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

        public bool TrungThongTinBuoiKham(BuoiKhamBacSiDTO lich)
        {
            return lich != null && MaLichHen == lich.MaLichHen &&
                MaBenhNhan == lich.MaBenhNhan && MaBacSi == lich.MaBacSi &&
                TenBenhNhan == lich.TenBenhNhan &&
                (SoDienThoaiBenhNhan ?? string.Empty) == (lich.SoDienThoaiBenhNhan ?? string.Empty) &&
                NgayKham.Date == lich.NgayKham.Date && GioKham == lich.GioKham &&
                (LyDoKham ?? string.Empty) == (lich.LyDoKham ?? string.Empty) &&
                (GhiChu ?? string.Empty) == (lich.GhiChu ?? string.Empty) &&
                TrangThai == lich.TrangThai && TenBacSi == lich.TenBacSi;
        }
    }

    public sealed class DieuHuongBuoiKhamBacSiDTO
    {
        public BuoiKhamBacSiDTO LichHen { get; set; }
        public bool DaDenGio { get; set; }
        public bool CoTheBatDau { get; set; }
        public string LyDoKhongTheBatDau { get; set; }

        public bool CoPhieuKham => LichHen != null && LichHen.MaPhieuKham.HasValue;
    }

    public sealed class DanhSachBuoiKhamBacSiDTO
    {
        public BacSiLichKhamDTO BacSi { get; set; }
        public long ChoKham { get; set; }
        public long DaHoanThanh { get; set; }
        public long TongLuotKham { get; set; }
        public List<BuoiKhamBacSiDTO> DanhSach { get; } = new List<BuoiKhamBacSiDTO>();
    }

    public enum KetQuaHoanThanhBuoiKham
    {
        ThanhCong,
        KhongTimThayLich,
        ThongTinDaThayDoi,
        DaCoPhieuKham,
        KhongDungTrangThai,
        ChuaDenGioKham
    }

    public sealed class KetQuaTaoPhieuKhamDTO
    {
        public KetQuaHoanThanhBuoiKham KetQua { get; set; }
        public PhieuKhamDTO PhieuKham { get; set; }
    }
}
