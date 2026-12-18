namespace LEOCare.Models
{
    public sealed class TaiKhoanDTO
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }
        public string Salt { get; set; }
        public bool DaXoa { get; set; }
    }
}
