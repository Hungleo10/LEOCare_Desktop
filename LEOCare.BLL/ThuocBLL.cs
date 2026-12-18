using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LEOCare.DAL;
using LEOCare.Models;

namespace LEOCare.BLL
{
    public static class ThuocBLL
    {
        private const string LoiDaKeDon = "Không thể xóa thuốc đã có trong đơn. Có thể chuyển thuốc sang Ngừng kinh doanh.";
        private const string LoiKhongTonTai = "Thuốc không còn tồn tại. Hãy làm mới danh sách.";

        public static Task<DanhSachThuocDTO> TaiAsync(string tuKhoa, bool? trangThai, TinhTrangTonKho? tonKho,
            CancellationToken token)
        {
            return ChayAsync((phien, kiemTra) =>
            {
                string tuKhoaTim = (tuKhoa ?? string.Empty).Trim();
                if (tuKhoaTim.Length > ThuocDAL.DoDaiTuKhoa || tuKhoaTim.Any(char.IsControl))
                {
                    throw new LoiThuocException($"Từ khóa không hợp lệ hoặc vượt quá {ThuocDAL.DoDaiTuKhoa} ký tự.");
                }

                if (tonKho.HasValue && !Enum.IsDefined(typeof(TinhTrangTonKho), tonKho.Value))
                {
                    throw new LoiThuocException("Bộ lọc tồn kho không hợp lệ.");
                }

                return ThuocDAL.TaiAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    tuKhoaTim, trangThai, tonKho, kiemTra, token);
            }, "Không thể tải danh sách thuốc.", token);
        }

        public static Task<ThuocDTO> TaiChiTietAsync(int ma, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                ThuocDTO thuoc = await ThuocDAL.TaiChiTietAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin,
                    ma, kiemTra, token).ConfigureAwait(false);
                return thuoc ?? throw new LoiThuocException(LoiKhongTonTai);
            }, "Không thể tải chi tiết thuốc.", token);
        }

        public static IReadOnlyDictionary<string, string> KiemTraNhap(ThuocDTO thuoc)
        {
            TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            return KiemTraThuoc(ChuanHoa(thuoc));
        }

        public static Task ThemAsync(ThuocDTO thuoc, CancellationToken token)
        {
            return LuuAsync(null, thuoc, token);
        }

        public static Task SuaAsync(ThuocDTO banDau, ThuocDTO thuoc, CancellationToken token)
        {
            if (banDau == null)
            {
                throw new ArgumentNullException(nameof(banDau));
            }

            return LuuAsync(banDau, thuoc, token);
        }

        private static Task LuuAsync(ThuocDTO banDau, ThuocDTO thuoc, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                ThuocDTO duLieu = ChuanHoa(thuoc);
                var loi = KiemTraThuoc(duLieu);
                if (loi.Count > 0)
                {
                    throw new LoiThuocException("Kiểm tra lại các trường được đánh dấu.", loi);
                }

                var ketQua = await ThuocDAL.LuuAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, banDau, duLieu,
                    kiemTra, token).ConfigureAwait(false);
                KiemTraKetQua(ketQua);
                return ketQua;
            }, "Không thể lưu thuốc.", token);
        }

        public static Task XoaAsync(int ma, CancellationToken token)
        {
            return ChayAsync(async (phien, kiemTra) =>
            {
                var ketQua = await ThuocDAL.XoaAsync(phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin, ma,
                    kiemTra, token).ConfigureAwait(false);
                KiemTraKetQua(ketQua);
                return ketQua;
            }, "Không thể xóa thuốc.", token, dangXoa: true);
        }

        private static async Task<T> ChayAsync<T>(Func<UserSession, Action, Task<T>> thaoTac, string loiChung,
            CancellationToken token, bool dangXoa = false)
        {
            UserSession phien = TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin);
            Action kiemTra = () =>
            {
                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(phien, TaiKhoanBLL.PhienHienTai))
                {
                    throw new UnauthorizedAccessException("Phiên quản trị đã thay đổi.");
                }
            };

            try
            {
                kiemTra();
                return await thaoTac(phien, kiemTra).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is SqlException || ex is ConfigurationErrorsException ||
                ex is InvalidOperationException || ex is ArgumentException)
            {
                kiemTra();
                switch ((ex as SqlException)?.Number)
                {
                    case 547 when dangXoa &&
                        ex.Message.IndexOf("FK_ChiTietDonThuoc_Thuoc", StringComparison.OrdinalIgnoreCase) >= 0:
                        throw new LoiThuocException(LoiDaKeDon);
                    case 1205:
                    case 1222:
                        throw new LoiThuocException("Đang có thao tác dữ liệu khác. Hãy làm mới và thử lại.");
                    default: throw new LoiThuocException(loiChung);
                }
            }
        }

        private static void KiemTraKetQua(ThuocDAL.KetQuaGhi ketQua)
        {
            switch (ketQua)
            {
                case ThuocDAL.KetQuaGhi.ThanhCong: return;
                case ThuocDAL.KetQuaGhi.KhongTonTai: throw new LoiThuocException(LoiKhongTonTai);
                case ThuocDAL.KetQuaGhi.DaThayDoi:
                    throw new LoiThuocException("Thông tin thuốc hoặc tồn kho đã thay đổi. Hãy mở lại hồ sơ trước khi lưu.");
                case ThuocDAL.KetQuaGhi.DaKeDon: throw new LoiThuocException(LoiDaKeDon);
                default: throw new LoiThuocException("Không thể cập nhật thuốc.");
            }
        }

        private static ThuocDTO ChuanHoa(ThuocDTO thuoc)
        {
            return new ThuocDTO
            {
                TenThuoc = ValidationHelper.CatKhoangTrangHoacNull(thuoc?.TenThuoc),
                DonViTinh = ValidationHelper.CatKhoangTrangHoacNull(thuoc?.DonViTinh),
                Gia = thuoc?.Gia ?? 0,
                SoLuongTon = thuoc?.SoLuongTon ?? 0,
                MoTa = ValidationHelper.CatKhoangTrangHoacNull(thuoc?.MoTa),
                HoatChat = ValidationHelper.CatKhoangTrangHoacNull(thuoc?.HoatChat),
                HamLuong = ValidationHelper.CatKhoangTrangHoacNull(thuoc?.HamLuong),
                DangBaoChe = ValidationHelper.CatKhoangTrangHoacNull(thuoc?.DangBaoChe),
                NhaSanXuat = ValidationHelper.CatKhoangTrangHoacNull(thuoc?.NhaSanXuat),
                TrangThai = thuoc?.TrangThai ?? true
            };
        }

        private static IReadOnlyDictionary<string, string> KiemTraThuoc(ThuocDTO thuoc)
        {
            var loi = new Dictionary<string, string>();
            KiemTraChuoi(loi, nameof(thuoc.TenThuoc), "Tên thuốc", thuoc.TenThuoc, ThuocDAL.DoDaiTenThuoc, batBuoc: true);
            KiemTraChuoi(loi, nameof(thuoc.DonViTinh), "Đơn vị tính", thuoc.DonViTinh, ThuocDAL.DoDaiDonViTinh, batBuoc: true);
            KiemTraChuoi(loi, nameof(thuoc.HoatChat), "Hoạt chất", thuoc.HoatChat, ThuocDAL.DoDaiHoatChat);
            KiemTraChuoi(loi, nameof(thuoc.HamLuong), "Hàm lượng", thuoc.HamLuong, ThuocDAL.DoDaiHamLuong);
            KiemTraChuoi(loi, nameof(thuoc.DangBaoChe), "Dạng bào chế", thuoc.DangBaoChe, ThuocDAL.DoDaiDangBaoChe);
            KiemTraChuoi(loi, nameof(thuoc.NhaSanXuat), "Nhà sản xuất", thuoc.NhaSanXuat, ThuocDAL.DoDaiNhaSanXuat);
            KiemTraChuoi(loi, nameof(thuoc.MoTa), "Mô tả", thuoc.MoTa, ThuocDAL.DoDaiMoTa, nhieuDong: true);
            if (thuoc.Gia < 0 || thuoc.Gia > ThuocDAL.GiaToiDa)
            {
                loi.Add(nameof(thuoc.Gia), "Giá phải từ 0 đến 9.999.999.999.999.999,99 VNĐ.");
            }
            else if (thuoc.Gia != decimal.Round(thuoc.Gia, 2))
            {
                loi.Add(nameof(thuoc.Gia), "Giá chỉ được có tối đa hai chữ số thập phân.");
            }

            if (thuoc.SoLuongTon < 0)
            {
                loi.Add(nameof(thuoc.SoLuongTon), "Số lượng tồn không được âm.");
            }

            return loi;
        }

        private static void KiemTraChuoi(Dictionary<string, string> loi, string truong, string nhan,
            string giaTri, int gioiHan, bool batBuoc = false, bool nhieuDong = false)
        {
            if (giaTri == null)
            {
                if (batBuoc)
                {
                    loi.Add(truong, $"{nhan} không được để trống.");
                }
            }
            else if (giaTri.Length > gioiHan)
            {
                loi.Add(truong, $"{nhan} không được vượt quá {gioiHan} ký tự.");
            }
            else if (giaTri.Any(c => char.IsControl(c) && (!nhieuDong || (c != '\r' && c != '\n' && c != '\t'))))
            {
                loi.Add(truong, $"{nhan} chứa ký tự không hợp lệ.");
            }
        }

        public sealed class LoiThuocException : Exception
        {
            internal LoiThuocException(string thongBao, IReadOnlyDictionary<string, string> loiTheoTruong = null)
                : base(thongBao)
            {
                LoiTheoTruong = loiTheoTruong;
            }

            public IReadOnlyDictionary<string, string> LoiTheoTruong { get; }
        }
    }
}
