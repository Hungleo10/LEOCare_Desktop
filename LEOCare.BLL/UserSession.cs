namespace LEOCare.BLL
{
    public sealed class UserSession
    {
        internal UserSession(int maTaiKhoan, string tenDangNhap, string vaiTro)
        {
            MaTaiKhoan = maTaiKhoan;
            TenDangNhap = tenDangNhap;
            VaiTro = vaiTro;
        }

        public int MaTaiKhoan { get; }
        public string TenDangNhap { get; }
        public string VaiTro { get; }
    }
}
