using System;
using System.Collections.Generic;

namespace LEOCare.Models
{
    public sealed class BaoCaoAdminDTO
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public bool NhomTheoThang { get; set; }
        public List<DiemBaoCaoThoiGianDTO> BieuDoThoiGian { get; } = new List<DiemBaoCaoThoiGianDTO>();
        public List<TrangThaiBaoCaoDTO> TrangThaiLichHen { get; } = new List<TrangThaiBaoCaoDTO>();
        public List<TrangThaiBaoCaoDTO> TrangThaiKhongHopLe { get; } = new List<TrangThaiBaoCaoDTO>();
        public List<BacSiLocBaoCaoDTO> BacSi { get; } = new List<BacSiLocBaoCaoDTO>();
        public List<ChuyenKhoaBaoCaoDTO> ChuyenKhoa { get; } = new List<ChuyenKhoaBaoCaoDTO>();
    }

    public sealed class DiemBaoCaoThoiGianDTO
    {
        public DateTime Moc { get; set; }
        public string Nhan { get; set; }
        public long LichHen { get; set; }
        public long LuotKham { get; set; }
    }

    public sealed class TrangThaiBaoCaoDTO
    {
        public string TrangThai { get; set; }
        public long SoLuong { get; set; }
    }

    public sealed class BacSiLocBaoCaoDTO
    {
        public int MaBacSi { get; set; }
        public string HoTen { get; set; }
        public string TenChuyenKhoa { get; set; }
        public bool DangLamViec { get; set; }
    }

    public sealed class ChuyenKhoaBaoCaoDTO
    {
        public int MaChuyenKhoa { get; set; }
        public string TenChuyenKhoa { get; set; }
    }

    public sealed class BaoCaoAdminRawDTO
    {
        public List<DiemDemBaoCaoDTO> LichHenTheoMoc { get; } = new List<DiemDemBaoCaoDTO>();
        public List<DiemDemBaoCaoDTO> PhieuKhamTheoMoc { get; } = new List<DiemDemBaoCaoDTO>();
        public List<TrangThaiBaoCaoDTO> TrangThaiLichHen { get; } = new List<TrangThaiBaoCaoDTO>();
        public List<BacSiLocBaoCaoDTO> BacSi { get; } = new List<BacSiLocBaoCaoDTO>();
        public List<ChuyenKhoaBaoCaoDTO> ChuyenKhoa { get; } = new List<ChuyenKhoaBaoCaoDTO>();
    }

    public sealed class DiemDemBaoCaoDTO
    {
        public DateTime Moc { get; set; }
        public long SoLuong { get; set; }
    }
}
