using System;

namespace LEOCare.Models
{
    public enum LyDoXacMinhBacSi
    {
        TaiKhoanKhongTonTai,
        TaiKhoanDaXoa,
        TaiKhoanKhongHoatDong,
        SaiVaiTro,
        ThieuHoSoBacSi,
        TrungHoSoBacSi
    }

    public sealed class LoiXacMinhBacSiException : Exception
    {
        public LoiXacMinhBacSiException(LyDoXacMinhBacSi lyDo, string thongBao)
            : base(thongBao)
        {
            LyDo = lyDo;
        }

        public LyDoXacMinhBacSi LyDo { get; }
    }
}
