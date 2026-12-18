using System.Collections.Generic;

namespace LEOCare.Models
{
    public enum TinhTrangTonKho
    {
        HetHang = 0,
        SapHetHang = 1,
        ConHang = 2
    }

    public sealed class ThuocDTO
    {
        public const int NguongSapHet = 10;

        public int MaThuoc { get; set; }
        public string TenThuoc { get; set; }
        public string DonViTinh { get; set; }
        public decimal Gia { get; set; }
        public int SoLuongTon { get; set; }
        public string MoTa { get; set; }
        public string HoatChat { get; set; }
        public string HamLuong { get; set; }
        public string DangBaoChe { get; set; }
        public string NhaSanXuat { get; set; }
        public bool TrangThai { get; set; }

        public TinhTrangTonKho TonKho => SoLuongTon == 0 ? TinhTrangTonKho.HetHang
            : SoLuongTon <= NguongSapHet ? TinhTrangTonKho.SapHetHang : TinhTrangTonKho.ConHang;
    }

    public sealed class DanhSachThuocDTO
    {
        public long TongSo { get; set; }
        public long DangKinhDoanh { get; set; }
        public long SapHetHang { get; set; }
        public long HetHang { get; set; }
        public List<ThuocDTO> DanhSach { get; } = new List<ThuocDTO>();
    }
}
