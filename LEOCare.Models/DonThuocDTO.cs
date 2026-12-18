using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public static class TrangThaiDonThuoc
    {
        public const string BanNhap = "BanNhap";
        public const string HoanTat = "HoanTat";

        public static IReadOnlyList<string> TatCa { get; } = Array.AsReadOnly(new[] { BanNhap, HoanTat });
    }

    public sealed class DonThuocDTO
    {
        public int MaDonThuoc { get; set; }
        public int MaPhieuKham { get; set; }
        public int MaBacSi { get; set; }
        public int MaBenhNhan { get; set; }
        public string TenBenhNhan { get; set; }
        public string SoDienThoaiBenhNhan { get; set; }
        public string TenBacSi { get; set; }
        public string TenChuyenKhoa { get; set; }
        public DateTime NgayKeDon { get; set; }
        public string GhiChu { get; set; }
        public string TrangThai { get; set; }
    }

    public sealed class DanhSachDonThuocDTO
    {
        public long TongSo { get; set; }
        public long BanNhap { get; set; }
        public long HoanTat { get; set; }
        public List<DonThuocDTO> DanhSach { get; } = new List<DonThuocDTO>();
    }

    public sealed class ChiTietDonThuocDTO
    {
        public int MaChiTiet { get; set; }
        public int MaDonThuoc { get; set; }
        public int MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string DonViTinh { get; set; }
        public decimal? DonGia { get; set; }
        public int SoLuong { get; set; }
        public string CachDung { get; set; }
        public decimal? ThanhTien => DonGia.HasValue ? DonGia.Value * SoLuong : (decimal?)null;
    }

    public sealed class DonThuocChiTietDTO
    {
        public DonThuocDTO DonThuoc { get; set; }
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
}
