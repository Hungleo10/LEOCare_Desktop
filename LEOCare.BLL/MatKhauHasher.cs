using System;
using System.Globalization;
using System.Security.Cryptography;

namespace LEOCare.BLL
{
    internal static class MatKhauHasher
    {
        private const string ThuatToan = "pbkdf2-sha256";
        private const string PhienBan = "v1";
        private const int SoVongToiThieu = 600000;
        private const int SoVongHienTai = SoVongToiThieu;
        private const int SoVongToiDa = 2000000;
        private const int KichThuocSalt = 16;
        private const int KichThuocHash = 32;

        internal static (string Hash, string Salt) TaoHash(string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau))
            {
                throw new ArgumentException("Mật khẩu không được để trống.", nameof(matKhau));
            }

            byte[] salt = new byte[KichThuocSalt];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = DanXuat(matKhau, salt, SoVongHienTai);
            try
            {
                string chuoiHash = string.Join("$", ThuatToan, PhienBan,
                    SoVongHienTai.ToString(CultureInfo.InvariantCulture), Convert.ToBase64String(hash));
                return (chuoiHash, Convert.ToBase64String(salt));
            }
            finally
            {
                Array.Clear(hash, 0, hash.Length);
            }
        }

        internal static bool XacMinh(string matKhau, string chuoiHash, string chuoiSalt)
        {
            if (string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(chuoiHash) ||
                string.IsNullOrEmpty(chuoiSalt))
            {
                return false;
            }

            string[] thanhPhan = chuoiHash.Split('$');
            if (thanhPhan.Length != 4 || thanhPhan[0] != ThuatToan || thanhPhan[1] != PhienBan ||
                !int.TryParse(thanhPhan[2], NumberStyles.None, CultureInfo.InvariantCulture, out int soVong) ||
                soVong < SoVongToiThieu || soVong > SoVongToiDa)
            {
                return false;
            }

            byte[] salt;
            byte[] hashDaLuu;
            try
            {
                salt = Convert.FromBase64String(chuoiSalt);
                hashDaLuu = Convert.FromBase64String(thanhPhan[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (salt.Length != KichThuocSalt || hashDaLuu.Length != KichThuocHash)
            {
                return false;
            }

            byte[] hashNhap = DanXuat(matKhau, salt, soVong);
            try
            {
                int khacNhau = 0;
                for (int i = 0; i < KichThuocHash; i++)
                {
                    khacNhau |= hashNhap[i] ^ hashDaLuu[i];
                }

                return khacNhau == 0;
            }
            finally
            {
                Array.Clear(hashNhap, 0, hashNhap.Length);
                Array.Clear(hashDaLuu, 0, hashDaLuu.Length);
            }
        }

        private static byte[] DanXuat(string matKhau, byte[] salt, int soVong)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, soVong, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(KichThuocHash);
            }
        }
    }
}
