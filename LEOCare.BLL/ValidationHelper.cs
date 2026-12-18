using System;
using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace LEOCare.BLL
{
    public static class ValidationHelper
    {
        public static string CatKhoangTrangHoacNull(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri) ? null : giaTri.Trim();
        }

        public static bool DuDoDaiToiThieu(string giaTri, int toiThieu)
        {
            return giaTri != null && new StringInfo(giaTri).LengthInTextElements >= toiThieu;
        }

        public static bool PhuHopMau(string giaTri, string mau)
        {
            return giaTri != null && Regex.IsMatch(giaTri, mau, RegexOptions.CultureInvariant);
        }

        public static bool LaDiaChiEmailDon(string giaTri)
        {
            if (string.IsNullOrEmpty(giaTri))
            {
                return false;
            }

            try
            {
                var diaChi = new MailAddress(giaTri);
                string tenHopThu = diaChi.User;
                bool coNgoacKep = tenHopThu.StartsWith("\"", StringComparison.Ordinal)
                    && tenHopThu.EndsWith("\"", StringComparison.Ordinal);
                bool dauChamHopLe = coNgoacKep || (!tenHopThu.StartsWith(".", StringComparison.Ordinal)
                    && !tenHopThu.EndsWith(".", StringComparison.Ordinal) && !tenHopThu.Contains(".."));
                return string.Equals(diaChi.Address, giaTri, StringComparison.Ordinal)
                    && dauChamHopLe
                    && diaChi.Host.IndexOf('.') > 0 && !diaChi.Host.EndsWith(".", StringComparison.Ordinal)
                    && Uri.CheckHostName(diaChi.Host) == UriHostNameType.Dns;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static int TinhTuoi(DateTime ngaySinh, DateTime ngayThamChieu)
        {
            int tuoi = ngayThamChieu.Year - ngaySinh.Year;
            return ngaySinh.Date.AddYears(tuoi) > ngayThamChieu.Date ? tuoi - 1 : tuoi;
        }
    }
}
