using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class PhieuKhamChoKeDonBacSiDTO
    {
        public int MaPhieuKham { get; set; }
        public int MaLichHen { get; set; }
        public int MaBenhNhan { get; set; }
        public string TenBenhNhan { get; set; }
        public string SoDienThoaiBenhNhan { get; set; }
        public DateTime NgayLapPhieuKham { get; set; }
        public string LyDoKham { get; set; }
        public string TrieuChung { get; set; }
        public string ChanDoan { get; set; }
    }

    public sealed class DieuHuongKeDonBacSiDTO
    {
        public PhieuKhamChoKeDonBacSiDTO PhieuKham { get; set; }
        public int? MaDonThuoc { get; set; }
        public string TrangThaiDon { get; set; }

        public bool CoDon => MaDonThuoc.HasValue;
    }

    public sealed class DanhSachDonThuocBacSiDTO
    {
        public BacSiLichKhamDTO BacSi { get; set; }
        public long TongSo { get; set; }
        public long BanNhap { get; set; }
        public long HoanTat { get; set; }
        public List<DonThuocDTO> DanhSach { get; } = new List<DonThuocDTO>();
    }

    public sealed class DonThuocBacSiChiTietDTO
    {
        public DonThuocDTO DonThuoc { get; set; }
        public int MaLichHen { get; set; }
        public DateTime NgayLapPhieuKham { get; set; }
        public string LyDoKham { get; set; }
        public string TrieuChung { get; set; }
        public string ChanDoan { get; set; }
        public List<ChiTietDonThuocDTO> ChiTiet { get; } = new List<ChiTietDonThuocDTO>();

        public bool CoDuDonGia
        {
            get
            {
                foreach (ChiTietDonThuocDTO dong in ChiTiet)
                {
                    if (!dong.DonGia.HasValue)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public decimal? TongTien
        {
            get
            {
                decimal tong = 0;
                foreach (ChiTietDonThuocDTO dong in ChiTiet)
                {
                    if (!dong.ThanhTien.HasValue)
                    {
                        return null;
                    }

                    tong += dong.ThanhTien.Value;
                }

                return tong;
            }
        }
    }

    public sealed class LoiKeDonThuocBacSiException : Exception
    {
        public LoiKeDonThuocBacSiException(string thongBao)
            : base(thongBao)
        {
        }

        public LoiKeDonThuocBacSiException(string thongBao, Exception innerException)
            : base(thongBao, innerException)
        {
        }
    }
}
