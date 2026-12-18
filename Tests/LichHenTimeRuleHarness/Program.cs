using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using LEOCare.BLL;
using LEOCare.DAL;
using LEOCare.Models;

namespace LichHenTimeRuleHarness
{
    internal static class Program
    {
        private static int soDat;
        private static int soLoi;

        private static int Main()
        {
            Console.WriteLine("LEOCare Desktop - Lịch hẹn time-rule harness");
            Console.WriteLine("Lưu ý: các kiểm tra DAL là kiểm tra bất biến SQL ở mức mã nguồn, không ghi dữ liệu vào database.");
            Console.WriteLine();

            KiemTraQuyTacKhungGio();
            KiemTraKiemTraNhapBll();
            KiemTraBatBienSqlDal();
            KiemTraGiaiPhongKhungGioDaHuy();
            KiemTraF01F02F03();
            KiemTraF04BaoVeQuyenAdmin();

            Console.WriteLine();
            Console.WriteLine("Kết quả: " + soDat + " đạt, " + soLoi + " lỗi.");
            return soLoi == 0 ? 0 : 1;
        }

        private static void KiemTraQuyTacKhungGio()
        {
            DateTime ngay = new DateTime(2026, 12, 16);
            TimeSpan gio = new TimeSpan(8, 30, 0);

            KiemTra("1. 08:32 đặt 08:30-09:00", !LichHenBLL.KhungGioDaKetThuc(ngay, gio, ngay.AddHours(8).AddMinutes(32)));
            KiemTra("2. 08:40 đặt 08:30-09:00", !LichHenBLL.KhungGioDaKetThuc(ngay, gio, ngay.AddHours(8).AddMinutes(40)));
            KiemTra("  08:30 đặt 08:30-09:00 (đúng lúc bắt đầu)", !LichHenBLL.KhungGioDaKetThuc(ngay, gio, ngay.AddHours(8).AddMinutes(30)));
            KiemTra("  08:59:59 đặt 08:30-09:00", !LichHenBLL.KhungGioDaKetThuc(ngay, gio,
                ngay.AddHours(8).AddMinutes(59).AddSeconds(59)));
            KiemTra("3. 09:00 đặt 08:30-09:00 (kết thúc đúng hiện tại)",
                LichHenBLL.KhungGioDaKetThuc(ngay, gio, ngay.AddHours(9)));
            KiemTra("4. 09:05 đặt 08:30-09:00", LichHenBLL.KhungGioDaKetThuc(ngay, gio, ngay.AddHours(9).AddMinutes(5)));
            KiemTra("5. Khung giờ đã kết thúc (08:15-08:45 lúc 09:00)",
                LichHenBLL.KhungGioDaKetThuc(ngay, new TimeSpan(8, 15, 0), ngay.AddHours(9)));
            KiemTra("6. Khung giờ tương lai (08:30-09:00 lúc 08:00)",
                !LichHenBLL.KhungGioDaKetThuc(ngay, gio, ngay.AddHours(8)));
            KiemTra("6b. Ngày tương lai luôn chưa kết thúc",
                !LichHenBLL.KhungGioDaKetThuc(ngay.AddDays(1), gio, ngay.AddHours(23).AddMinutes(59)));
            KiemTra("9. Ngày quá khứ đã kết thúc",
                LichHenBLL.KhungGioDaKetThuc(ngay.AddDays(-1), gio, ngay.AddHours(7)));
            KiemTra("Thời lượng khung giữ nguyên 30 phút",
                LichHenDAL.ThoiLuongKham == TimeSpan.FromMinutes(30) &&
                LichHenBLL.ThoiLuongKham == TimeSpan.FromMinutes(30));
        }

        private static void KiemTraKiemTraNhapBll()
        {
            MethodInfo kiemTra = typeof(LichHenBLL).GetMethod("KiemTraLichHen",
                BindingFlags.Static | BindingFlags.NonPublic);
            if (kiemTra == null)
            {
                KiemTra("Không tìm thấy LichHenBLL.KiemTraLichHen để kiểm tra", false);
                return;
            }

            DateTime homNay = LichHenBLL.HomNay;

            var quaKhu = new LichHenDTO
            {
                MaBacSi = 1, MaBenhNhan = 1, NgayKham = homNay.AddDays(-1), GioKham = new TimeSpan(8, 30, 0)
            };
            var loiQuaKhu = (IReadOnlyDictionary<string, string>)kiemTra.Invoke(null, new object[] { quaKhu });
            KiemTra("9. BLL từ chối ngày quá khứ", loiQuaKhu.ContainsKey(nameof(LichHenDTO.NgayKham)));

            var tuongLai = new LichHenDTO
            {
                MaBacSi = 1, MaBenhNhan = 1, NgayKham = homNay.AddDays(1), GioKham = new TimeSpan(8, 30, 0)
            };
            var loiTuongLai = (IReadOnlyDictionary<string, string>)kiemTra.Invoke(null, new object[] { tuongLai });
            KiemTra("6. BLL chấp nhận khung giờ ngày tương lai",
                !loiTuongLai.ContainsKey(nameof(LichHenDTO.NgayKham)) &&
                !loiTuongLai.ContainsKey(nameof(LichHenDTO.GioKham)));

            // Kiểm tra trực tiếp BLL theo đồng hồ hiện tại cho khung đang diễn ra/đã kết thúc.
            DateTime bayGio = LichHenBLL.BayGio;
            DateTime batDauDangDienRa = bayGio.AddMinutes(-10);
            if (batDauDangDienRa.Date == bayGio.Date &&
                batDauDangDienRa.Add(LichHenBLL.ThoiLuongKham) > bayGio)
            {
                var dangDienRa = new LichHenDTO
                {
                    MaBacSi = 1, MaBenhNhan = 1, NgayKham = batDauDangDienRa.Date, GioKham = batDauDangDienRa.TimeOfDay
                };
                var loiDangDienRa = (IReadOnlyDictionary<string, string>)kiemTra.Invoke(null, new object[] { dangDienRa });
                KiemTra("BLL (đồng hồ thực) chấp nhận khung đang diễn ra",
                    !loiDangDienRa.ContainsKey(nameof(LichHenDTO.GioKham)));
            }
            else
            {
                Console.WriteLine("[BỎ QUA] BLL đồng hồ thực: đang sát nửa đêm, không dựng được khung trong ngày.");
            }

            DateTime batDauDaKetThuc = bayGio.AddMinutes(-40);
            if (batDauDaKetThuc.Date == bayGio.Date)
            {
                var daKetThuc = new LichHenDTO
                {
                    MaBacSi = 1, MaBenhNhan = 1, NgayKham = batDauDaKetThuc.Date, GioKham = batDauDaKetThuc.TimeOfDay
                };
                var loiDaKetThuc = (IReadOnlyDictionary<string, string>)kiemTra.Invoke(null, new object[] { daKetThuc });
                KiemTra("BLL (đồng hồ thực) từ chối khung đã kết thúc",
                    loiDaKetThuc.ContainsKey(nameof(LichHenDTO.GioKham)));
            }
            else
            {
                Console.WriteLine("[BỎ QUA] BLL đồng hồ thực: đang sát nửa đêm, không dựng được khung trong ngày.");
            }
        }

        private static void KiemTraBatBienSqlDal()
        {
            string goc = TimThuMucGoc();
            string dal = File.ReadAllText(Path.Combine(goc, "LEOCare.DAL", "LichHenDAL.cs"));
            string bll = File.ReadAllText(Path.Combine(goc, "LEOCare.BLL", "LichHenBLL.cs"));
            string guiLichHen = File.ReadAllText(Path.Combine(goc, "LEOCare.GUI", "UcQuanLyLichHen.cs"));
            string guiLichHenDesigner = File.ReadAllText(Path.Combine(goc, "LEOCare.GUI", "UcQuanLyLichHen.Designer.cs"));
            string xacNhanLichHen = File.ReadAllText(Path.Combine(goc, "LEOCare.GUI", "FrmXacNhanLichHen.cs"));

            KiemTra("DAL.10 không còn so sánh thời điểm bắt đầu <= @BayGio",
                !dal.Contains("IF CAST(@Ngay AS datetime) + CAST(@Gio AS datetime) <= @BayGio"));
            KiemTra("DAL.10 so sánh thời điểm kết thúc (30 phút) <= @BayGio",
                dal.Contains("IF DATEADD(MINUTE, 30, CAST(@Ngay AS datetime) + CAST(@Gio AS datetime)) <= @BayGio"));
            KiemTra("DAL.10 kiểm tra lại bản gốc khi sửa theo thời điểm kết thúc (dùng dữ liệu gốc đọc trong transaction)",
                dal.Contains("DATEADD(MINUTE, 30, CAST(@NgayCu AS datetime) + CAST(@GioCu AS datetime)) <= @BayGio"));
            KiemTra("DAL dùng giờ Việt Nam UTC+7 khi kiểm tra ghi",
                dal.Contains("DECLARE @BayGio datetime = DATEADD(hour, 7, CAST(SYSUTCDATETIME() AS datetime));"));
            KiemTra("DAL khung giờ khả dụng chỉ loại khung đã kết thúc",
                dal.Contains("ngayKham.Date.Add(gio + ThoiLuongKham) <= bayGio"));
            KiemTra("DAL.8 giữ kiểm tra lưới 30 phút và ca làm việc",
                dal.Contains("DATEDIFF(MINUTE, GioBatDau, @Gio) % 30 = 0") &&
                dal.Contains("SELECT 7; RETURN;"));
            KiemTra("DAL.8 giữ kiểm tra bác sĩ không có ca (SELECT 6)",
                dal.Contains("SELECT 6; RETURN;"));
            KiemTra("DAL.7 giữ kiểm tra trùng lịch bác sĩ (SELECT 9)",
                dal.Contains("SELECT 9; RETURN;"));
            KiemTra("DAL.7 giữ kiểm tra trùng lịch bệnh nhân (SELECT 10)",
                dal.Contains("SELECT 10; RETURN;"));
            KiemTra("DAL đã bỏ nhánh chặn khung giờ đã hủy (SELECT 8 / KhungGioDaHuy)",
                !dal.Contains("SELECT 8; RETURN;") &&
                !dal.Contains("KhungGioDaHuy") &&
                !dal.Contains("gioDaHuy") &&
                !bll.Contains("KhungGioDaHuy"));
            KiemTra("DAL giữ kiểm tra lịch đã kết thúc trả QuaKhu (SELECT 11)",
                dal.Contains("SELECT 11; RETURN;"));

            int batDauKhungGio = dal.IndexOf("public static Task<KhungGioKhaDungDTO> TaiKhungGioKhaDungAsync",
                StringComparison.Ordinal);
            int ketThucKhungGio = dal.IndexOf("public static Task<KetQuaGhi> ThemAsync", batDauKhungGio,
                StringComparison.Ordinal);
            string khuVucKhungGio = batDauKhungGio >= 0 && ketThucKhungGio > batDauKhungGio
                ? dal.Substring(batDauKhungGio, ketThucKhungGio - batDauKhungGio) : string.Empty;
            KiemTra("DAL khung giờ khả dụng chỉ lấy lịch chưa hủy làm lịch chiếm chỗ",
                khuVucKhungGio.Contains("TrangThai COLLATE Latin1_General_100_BIN2 <> @DaHuy") &&
                !khuVucKhungGio.Contains("TrangThai COLLATE Latin1_General_100_BIN2 = @DaHuy"));

            int batDauGhi = dal.IndexOf("private static async Task<KetQuaGhi> GhiTrongGiaoDichAsync",
                StringComparison.Ordinal);
            int ketThucGhi = dal.IndexOf("using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))", batDauGhi,
                StringComparison.Ordinal);
            string khuVucGhi = batDauGhi >= 0 && ketThucGhi > batDauGhi
                ? dal.Substring(batDauGhi, ketThucGhi - batDauGhi) : string.Empty;
            KiemTra("DAL ghi cuối chỉ chặn trùng với lịch chưa hủy của bác sĩ và bệnh nhân",
                khuVucGhi.Contains("MaBacSi = @BacSi AND NgayKham = @Ngay") &&
                khuVucGhi.Contains("MaBenhNhan = @BenhNhan AND NgayKham = @Ngay") &&
                khuVucGhi.Contains("TrangThai COLLATE Latin1_General_100_BIN2 <> @DaHuy") &&
                khuVucGhi.Contains("@Ma IS NULL OR MaLichHen <> @Ma") &&
                khuVucGhi.Contains("GioKham < @GioKetThucKham") &&
                khuVucGhi.Contains("DATEADD(MINUTE, 30, CAST(GioKham AS datetime2)) > CAST(@Gio AS datetime2)"));
            KiemTra("DAL giữ khóa giao dịch và sp_getapplock khi ghi lịch",
                dal.Contains("KhoaLichBacSiDAL.LayAsync") &&
                dal.Contains("KhoaLichBenhNhanAsync") &&
                dal.Contains("sys.sp_getapplock") &&
                dal.Contains("INSERT INTO dbo.LichHen"));
            KiemTra("DAL không xóa cứng lịch khi hủy (nhánh đổi trạng thái chỉ UPDATE)",
                khuVucGhi.Contains("UPDATE dbo.LichHen SET TrangThai = @TrangThai WHERE MaLichHen = @Ma"));
            KiemTra("BLL dùng chung quy tắc KhungGioDaKetThuc",
                bll.Contains("KhungGioDaKetThuc(banGoc.NgayKham, banGoc.GioKham, BayGio)") &&
                bll.Contains("KhungGioDaKetThuc(lichHen.NgayKham, lichHen.GioKham, BayGio)"));
            KiemTra("F-01 DAL không còn nhánh DELETE lịch hẹn",
                !dal.Contains("DELETE FROM dbo.LichHen") && !dal.Contains("ThaoTac.Xoa") && !dal.Contains("Xoa = 3"));
            KiemTra("F-01 DAL/BLL không còn API xóa cứng lịch hẹn",
                !dal.Contains("XoaAsync") && !bll.Contains("XoaAsync") && !bll.Contains("ThaoTac.Xoa"));
            KiemTra("F-01 GUI không còn nút Xóa lịch hẹn và handler xóa",
                !guiLichHenDesigner.Contains("btnXoa") && !guiLichHen.Contains("Xoa_Click") &&
                !guiLichHen.Contains("LichHenBLL.XoaAsync") && !xacNhanLichHen.Contains("FrmXacNhanLichHen Xoa("));
            KiemTra("F-01 hủy lịch vẫn UPDATE trạng thái và không DELETE",
                khuVucGhi.Contains("UPDATE dbo.LichHen SET TrangThai = @TrangThai WHERE MaLichHen = @Ma") &&
                !khuVucGhi.Contains("DELETE FROM dbo.LichHen"));
            KiemTra("F-02/F-03 DAL đọc bản gốc trong transaction và kiểm tra PhieuKham khi sửa",
                khuVucGhi.Contains("SELECT @BacSiCu = MaBacSi, @NgayCu = NgayKham, @GioCu = GioKham, @TrangThaiCu = TrangThai") &&
                khuVucGhi.Contains("IF EXISTS (SELECT 1 FROM dbo.PhieuKham WITH (HOLDLOCK) WHERE MaLichHen = @Ma)") &&
                khuVucGhi.Contains("SELECT 13; RETURN;"));
            KiemTra("F-02 DAL reset trạng thái Chờ xác nhận khi đổi bác sĩ/ngày/giờ",
                khuVucGhi.Contains("WHEN (@TrangThaiCu COLLATE Latin1_General_100_BIN2 = @DaXacNhan)") &&
                khuVucGhi.Contains("AND (@BacSi <> @BacSiCu OR @Ngay <> @NgayCu OR @Gio <> @GioCu)") &&
                khuVucGhi.Contains("THEN @ChoXacNhan") && khuVucGhi.Contains("ELSE TrangThai"));
            Console.WriteLine("[SQL-INVARIANT] Đã kiểm tra bất biến mã nguồn DAL cho trùng lịch/ca làm việc/ghi cuối/F-01/F-02/F-03; chưa thực thi INSERT/UPDATE thật.");
        }

        private sealed class LichHenMau
        {
            public int Ma;
            public int MaBacSi;
            public int MaBenhNhan;
            public DateTime NgayKham;
            public TimeSpan GioKham;
            public string TrangThai;
            public string GhiChu;
            public string LyDo;
            public bool CoPhieuKham;

            public LichHenMau SaoChep()
            {
                return new LichHenMau
                {
                    Ma = Ma, MaBacSi = MaBacSi, MaBenhNhan = MaBenhNhan, NgayKham = NgayKham,
                    GioKham = GioKham, TrangThai = TrangThai, GhiChu = GhiChu, LyDo = LyDo,
                    CoPhieuKham = CoPhieuKham
                };
            }
        }

        // Mô phỏng in-memory đúng các điều kiện đang dùng ở DAL/BLL; không kết nối hay ghi database.
        private sealed class MoPhongLichHen
        {
            public readonly List<LichHenMau> DanhSach = new List<LichHenMau>();
            private int maTiepTheo;

            public LichHenMau Them(int maBacSi, int maBenhNhan, DateTime ngay, TimeSpan gio, string ghiChu)
            {
                if (!CoTheDat(maBacSi, maBenhNhan, ngay, gio, null))
                {
                    return null;
                }

                var moi = new LichHenMau
                {
                    Ma = ++maTiepTheo, MaBacSi = maBacSi, MaBenhNhan = maBenhNhan, NgayKham = ngay.Date,
                    GioKham = gio, TrangThai = TrangThaiLichHen.ChoXacNhan, GhiChu = ghiChu
                };
                DanhSach.Add(moi);
                return moi;
            }

            public bool Huy(int ma)
            {
                LichHenMau muc = DanhSach.Find(x => x.Ma == ma);
                if (muc == null || muc.TrangThai == TrangThaiLichHen.DaHuy)
                {
                    return false;
                }

                muc.TrangThai = TrangThaiLichHen.DaHuy;
                return true;
            }

            public bool Sua(int ma, int maBacSiMoi, int maBenhNhanMoi, DateTime ngayMoi, TimeSpan gioMoi)
            {
                return SuaChiTiet(ma, maBacSiMoi, maBenhNhanMoi, ngayMoi, gioMoi, null, null) == "ThanhCong";
            }

            public string SuaChiTiet(int ma, int maBacSiMoi, int maBenhNhanMoi, DateTime ngayMoi, TimeSpan gioMoi,
                string lyDoMoi, string ghiChuMoi)
            {
                LichHenMau muc = DanhSach.Find(x => x.Ma == ma);
                if (muc == null)
                {
                    return "KhongTonTai";
                }

                if (muc.CoPhieuKham)
                {
                    return "CoPhieuKham";
                }

                if (muc.TrangThai == TrangThaiLichHen.HoanThanh || muc.TrangThai == TrangThaiLichHen.DaHuy)
                {
                    return "KhongDungTrangThai";
                }

                if (!CoTheDat(maBacSiMoi, maBenhNhanMoi, ngayMoi, gioMoi, ma))
                {
                    return "TrungLich";
                }

                bool doiBacSi = maBacSiMoi != muc.MaBacSi;
                bool doiNgay = ngayMoi.Date != muc.NgayKham.Date;
                bool doiGio = gioMoi != muc.GioKham;
                muc.MaBacSi = maBacSiMoi;
                muc.MaBenhNhan = maBenhNhanMoi;
                muc.NgayKham = ngayMoi.Date;
                muc.GioKham = gioMoi;
                if (lyDoMoi != null)
                {
                    muc.LyDo = lyDoMoi;
                }

                if (ghiChuMoi != null)
                {
                    muc.GhiChu = ghiChuMoi;
                }

                if (muc.TrangThai == TrangThaiLichHen.DaXacNhan && (doiBacSi || doiNgay || doiGio))
                {
                    muc.TrangThai = TrangThaiLichHen.ChoXacNhan;
                }

                return "ThanhCong";
            }

            public void DanhDauCoPhieuKham(int ma)
            {
                LichHenMau muc = DanhSach.Find(x => x.Ma == ma);
                if (muc != null)
                {
                    muc.CoPhieuKham = true;
                }
            }

            public bool CoTheDat(int maBacSi, int maBenhNhan, DateTime ngay, TimeSpan gio, int? boQuaMa)
            {
                return !Trung(maBacSi, maBenhNhan, ngay, gio, boQuaMa, true) &&
                    !Trung(maBacSi, maBenhNhan, ngay, gio, boQuaMa, false);
            }

            public List<TimeSpan> KhungTrong(DateTime ngay, int maBacSi, int maBenhNhan, TimeSpan caBatDau,
                TimeSpan caKetThuc, DateTime bayGio)
            {
                var ketQua = new List<TimeSpan>();
                TimeSpan thoiLuong = LichHenBLL.ThoiLuongKham;
                for (TimeSpan gio = caBatDau; gio + thoiLuong <= caKetThuc; gio += thoiLuong)
                {
                    if (LichHenBLL.KhungGioDaKetThuc(ngay, gio, bayGio))
                    {
                        continue;
                    }

                    if (CoTheDat(maBacSi, maBenhNhan, ngay, gio, null))
                    {
                        ketQua.Add(gio);
                    }
                }

                return ketQua;
            }

            private bool Trung(int maBacSi, int maBenhNhan, DateTime ngay, TimeSpan gio, int? boQuaMa, bool theoBacSi)
            {
                TimeSpan thoiLuong = LichHenBLL.ThoiLuongKham;
                foreach (LichHenMau muc in DanhSach)
                {
                    if (muc.TrangThai == TrangThaiLichHen.DaHuy || muc.NgayKham.Date != ngay.Date)
                    {
                        continue;
                    }

                    if (boQuaMa.HasValue && muc.Ma == boQuaMa.Value)
                    {
                        continue;
                    }

                    if (theoBacSi ? muc.MaBacSi != maBacSi : muc.MaBenhNhan != maBenhNhan)
                    {
                        continue;
                    }

                    if (muc.GioKham < gio + thoiLuong && muc.GioKham + thoiLuong > gio)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        private static void KiemTraGiaiPhongKhungGioDaHuy()
        {
            DateTime ngay = new DateTime(2026, 12, 16);
            TimeSpan tam = new TimeSpan(8, 0, 0);
            DateTime bayGio = ngay.AddHours(7);

            var mp = new MoPhongLichHen();
            LichHenMau a = mp.Them(1, 1, ngay, tam, "Lịch A");
            LichHenMau aTruocHuy = a.SaoChep();
            KiemTra("Mô phỏng: trước khi hủy, 08:00 bị chặn", a != null && !mp.CoTheDat(1, 2, ngay, tam, null));
            KiemTra("Mô phỏng: hủy lịch A thành công", mp.Huy(a.Ma));
            KiemTra("1. Sau khi hủy A, khung 08:00 được giải phóng",
                mp.KhungTrong(ngay, 1, 2, new TimeSpan(8, 0, 0), new TimeSpan(11, 0, 0), bayGio).Contains(tam) &&
                mp.CoTheDat(1, 2, ngay, tam, null));

            LichHenMau b = mp.Them(1, 2, ngay, tam, "Lịch B");
            KiemTra("2. Bệnh nhân B đặt lại 08:00 được phép",
                b != null && b.MaBenhNhan == 2 && b.GioKham == tam && b.TrangThai == TrangThaiLichHen.ChoXacNhan);
            LichHenMau aSauKhiCoB = mp.DanhSach.Find(x => x.Ma == a.Ma);
            KiemTra("3. Lịch A vẫn tồn tại, vẫn Đã hủy và không bị sửa nội dung",
                aSauKhiCoB != null && aSauKhiCoB.TrangThai == TrangThaiLichHen.DaHuy &&
                aSauKhiCoB.MaBacSi == aTruocHuy.MaBacSi && aSauKhiCoB.MaBenhNhan == aTruocHuy.MaBenhNhan &&
                aSauKhiCoB.NgayKham == aTruocHuy.NgayKham && aSauKhiCoB.GioKham == aTruocHuy.GioKham &&
                aSauKhiCoB.GhiChu == aTruocHuy.GhiChu);
            KiemTra("4. Lịch B có MaLichHen riêng, không ghi đè lịch A",
                b != null && b.Ma != a.Ma && mp.DanhSach.Count == 2 &&
                mp.DanhSach.FindAll(x => x.Ma == b.Ma).Count == 1);

            var mp5 = new MoPhongLichHen();
            mp5.Them(1, 1, ngay, tam, "Đang hoạt động");
            KiemTra("5. Có lịch đang hoạt động 08:00: bác sĩ trùng vẫn bị từ chối",
                mp5.Them(1, 2, ngay, tam, "B") == null);
            KiemTra("5b. Có lịch đang hoạt động 08:00: bệnh nhân trùng (bác sĩ khác) vẫn bị từ chối",
                mp5.Them(2, 1, ngay, tam, "B") == null);
            KiemTra("5c. Khung 08:00 vẫn bị chặn khi còn lịch đang hoạt động",
                !mp5.KhungTrong(ngay, 1, 2, new TimeSpan(8, 0, 0), new TimeSpan(11, 0, 0), bayGio).Contains(tam));

            var mp6 = new MoPhongLichHen();
            LichHenMau a1 = mp6.Them(1, 1, ngay, tam, "Hủy 1");
            mp6.Huy(a1.Ma);
            LichHenMau a2 = mp6.Them(1, 2, ngay, tam, "Hủy 2");
            mp6.Huy(a2.Ma);
            LichHenMau b6 = mp6.Them(1, 3, ngay, tam, "Mới");
            KiemTra("6. Nhiều lịch cũ đã hủy cùng khung 08:00: vẫn cho phép đặt mới",
                b6 != null && mp6.DanhSach.FindAll(x => x.TrangThai == TrangThaiLichHen.DaHuy &&
                    x.GioKham == tam).Count == 2 && mp6.DanhSach.Count == 3);

            var mp7 = new MoPhongLichHen();
            LichHenMau a7 = mp7.Them(1, 1, ngay, tam, "A7");
            LichHenMau c7 = mp7.Them(1, 2, ngay, new TimeSpan(9, 0, 0), "C7");
            KiemTra("7a. Sửa lịch tự bỏ qua chính nó cùng khung giờ",
                mp7.Sua(a7.Ma, 1, 1, ngay, tam));
            KiemTra("7b. Sửa lịch sang khung đang có lịch hoạt động khác bị từ chối",
                !mp7.Sua(a7.Ma, 1, 1, ngay, new TimeSpan(9, 0, 0)));
            KiemTra("7c. Sửa lịch sang khung trống được phép",
                mp7.Sua(c7.Ma, 1, 2, ngay, new TimeSpan(10, 0, 0)));
            LichHenMau d9 = mp7.Them(1, 3, ngay, new TimeSpan(9, 0, 0), "Hủy 09:00");
            mp7.Huy(d9.Ma);
            KiemTra("7d. Sửa lịch bỏ qua lịch đã hủy tại khung đích",
                mp7.Sua(a7.Ma, 1, 1, ngay, new TimeSpan(9, 0, 0)));

            var mp8 = new MoPhongLichHen();
            mp8.Them(1, 1, ngay, tam, "Ca 08:00");
            mp8.Them(2, 3, ngay, tam, "Ca khác");
            mp8.Them(1, 4, ngay, new TimeSpan(8, 30, 0), "Ca 08:30");
            KiemTra("8a. Bác sĩ khác/bệnh nhân khác không làm mất hiệu lực chặn trùng bác sĩ",
                mp8.Them(1, 2, ngay, tam, "X") == null);
            KiemTra("8b. Bệnh nhân trùng với bác sĩ khác vẫn bị chặn",
                mp8.Them(2, 1, ngay, tam, "X") == null);
            KiemTra("8c. Khung 09:00 của bác sĩ 1/bệnh nhân 2 không bị ảnh hưởng",
                mp8.Them(1, 2, ngay, new TimeSpan(9, 0, 0), "Y") != null);
            KiemTra("8d. Ngày khác của cùng bác sĩ/bệnh nhân không bị ảnh hưởng",
                mp8.Them(1, 1, ngay.AddDays(1), tam, "Z") != null);
            Console.WriteLine("[MÔ PHỎNG] Các ca 1-8 dùng mô hình in-memory, không kết nối/ghi database thật.");
        }

        private static void KiemTraF01F02F03()
        {
            DateTime ngay = new DateTime(2026, 12, 16);
            TimeSpan gio8 = new TimeSpan(8, 0, 0);
            var mpHuy = new MoPhongLichHen();
            LichHenMau aHuy = mpHuy.Them(1, 1, ngay, gio8, "Lịch hủy");
            KiemTra("F-01 hủy lịch vẫn giữ bản ghi và chuyển Đã hủy",
                mpHuy.Huy(aHuy.Ma) && mpHuy.DanhSach.Count == 1 && aHuy.TrangThai == TrangThaiLichHen.DaHuy);

            var mp = new MoPhongLichHen();
            LichHenMau a = mp.Them(1, 1, ngay, gio8, "Ghi chú gốc");
            a.TrangThai = TrangThaiLichHen.DaXacNhan;
            string kq = mp.SuaChiTiet(a.Ma, 2, 1, ngay, gio8, "Lý do A", "Ghi chú A");
            KiemTra("F-02 sửa lịch Đã xác nhận, đổi bác sĩ → Chờ xác nhận",
                kq == "ThanhCong" && a.TrangThai == TrangThaiLichHen.ChoXacNhan && a.MaBacSi == 2);

            a.TrangThai = TrangThaiLichHen.DaXacNhan;
            kq = mp.SuaChiTiet(a.Ma, 2, 1, ngay.AddDays(1), gio8, null, null);
            KiemTra("F-02 sửa lịch Đã xác nhận, đổi ngày → Chờ xác nhận",
                kq == "ThanhCong" && a.TrangThai == TrangThaiLichHen.ChoXacNhan && a.NgayKham == ngay.AddDays(1));

            a.TrangThai = TrangThaiLichHen.DaXacNhan;
            kq = mp.SuaChiTiet(a.Ma, 2, 1, ngay.AddDays(1), new TimeSpan(9, 0, 0), null, null);
            KiemTra("F-02 sửa lịch Đã xác nhận, đổi giờ → Chờ xác nhận",
                kq == "ThanhCong" && a.TrangThai == TrangThaiLichHen.ChoXacNhan &&
                a.GioKham == new TimeSpan(9, 0, 0));

            a.TrangThai = TrangThaiLichHen.DaXacNhan;
            kq = mp.SuaChiTiet(a.Ma, 2, 1, ngay.AddDays(1), new TimeSpan(9, 0, 0), "Lý do B", "Ghi chú B");
            KiemTra("F-02 chỉ sửa lý do/ghi chú giữ nguyên Đã xác nhận",
                kq == "ThanhCong" && a.TrangThai == TrangThaiLichHen.DaXacNhan &&
                a.LyDo == "Lý do B" && a.GhiChu == "Ghi chú B");

            mp.DanhDauCoPhieuKham(a.Ma);
            kq = mp.SuaChiTiet(a.Ma, 3, 1, ngay.AddDays(2), new TimeSpan(10, 0, 0), "Lý do C", "Ghi chú C");
            KiemTra("F-03 sửa lịch đã có phiếu khám bị từ chối",
                kq == "CoPhieuKham" && a.MaBacSi == 2 && a.NgayKham == ngay.AddDays(1) &&
                a.GioKham == new TimeSpan(9, 0, 0) && a.LyDo == "Lý do B" && a.GhiChu == "Ghi chú B");
            Console.WriteLine("[MÔ PHỎNG] Các ca F-01/F-02/F-03 dùng mô hình in-memory, không kết nối/ghi database thật.");
        }

        private static void KiemTraF04BaoVeQuyenAdmin()
        {
            string goc = TimThuMucGoc();
            string dashboard = File.ReadAllText(Path.Combine(goc, "LEOCare.DAL", "DashboardAdminDAL.cs"));
            string chuyenKhoa = File.ReadAllText(Path.Combine(goc, "LEOCare.DAL", "ChuyenKhoaDAL.cs"));
            string bacSi = File.ReadAllText(Path.Combine(goc, "LEOCare.DAL", "BacSiDAL.cs"));
            string benhNhan = File.ReadAllText(Path.Combine(goc, "LEOCare.DAL", "BenhNhanDAL.cs"));
            string dashboardBll = File.ReadAllText(Path.Combine(goc, "LEOCare.BLL", "DashboardAdminBLL.cs"));
            string chuyenKhoaBll = File.ReadAllText(Path.Combine(goc, "LEOCare.BLL", "ChuyenKhoaBLL.cs"));
            string bacSiBll = File.ReadAllText(Path.Combine(goc, "LEOCare.BLL", "BacSiBLL.cs"));
            string benhNhanBll = File.ReadAllText(Path.Combine(goc, "LEOCare.BLL", "BenhNhanBLL.cs"));

            KiemTra("F-04 4 DAL có điều kiện xác minh Admin đúng quy ước",
                dashboard.Contains("MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0") &&
                dashboard.Contains("VaiTro COLLATE Latin1_General_100_BIN2 = @Admin") &&
                dashboard.Contains("DATALENGTH(VaiTro) = DATALENGTH(@Admin)") &&
                chuyenKhoa.Contains("MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0") &&
                chuyenKhoa.Contains("VaiTro COLLATE Latin1_General_100_BIN2 = @Admin") &&
                chuyenKhoa.Contains("DATALENGTH(VaiTro) = DATALENGTH(@Admin)") &&
                bacSi.Contains("MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0") &&
                bacSi.Contains("VaiTro COLLATE Latin1_General_100_BIN2 = @Admin") &&
                bacSi.Contains("DATALENGTH(VaiTro) = DATALENGTH(@Admin)") &&
                benhNhan.Contains("MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0") &&
                benhNhan.Contains("VaiTro COLLATE Latin1_General_100_BIN2 = @Admin") &&
                benhNhan.Contains("DATALENGTH(VaiTro) = DATALENGTH(@Admin)"));
            KiemTra("F-04 4 DAL từ chối bằng UnauthorizedAccessException khi tài khoản không hợp lệ",
                dashboard.Contains("throw new UnauthorizedAccessException(\"Tài khoản hiện tại không còn quyền quản trị.\")") &&
                chuyenKhoa.Contains("throw new UnauthorizedAccessException(\"Tài khoản hiện tại không còn quyền quản trị.\")") &&
                bacSi.Contains("throw new UnauthorizedAccessException(\"Tài khoản hiện tại không còn quyền quản trị.\")") &&
                benhNhan.Contains("throw new UnauthorizedAccessException(\"Tài khoản hiện tại không còn quyền quản trị.\")"));
            KiemTra("F-04 DashboardAdminDAL xác minh và truy vấn cùng transaction/kết nối",
                dashboard.Contains("TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien") &&
                dashboard.Contains("await lenh.ExecuteScalarAsync(token).ConfigureAwait(false) == null") &&
                dashboard.Contains("using (var lenh = new SqlCommand(sql, ketNoi, giaoDich))"));
            KiemTra("F-04 ChuyenKhoaDAL xác minh trong transaction cho đọc và ghi",
                chuyenKhoa.Contains("TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien") &&
                chuyenKhoa.Contains("DocSoAsync(maAdmin, vaiTroAdmin") &&
                chuyenKhoa.Contains("SqlXacMinhAdmin"));
            KiemTra("F-04 BacSiDAL xác minh trong transaction cho đọc, ghi và ảnh",
                bacSi.Contains("TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien") &&
                bacSi.Contains("XacMinhQuyenAdminAsync(ketNoi, giaoDich, maAdmin, vaiTroAdmin, cancellationToken)") &&
                bacSi.Contains("int maAdmin, string vaiTroAdmin, int? maBacSi") &&
                bacSi.Contains("XoaAsync(int maAdmin, string vaiTroAdmin, int maBacSi") &&
                bacSi.Contains("AnhConDuocThamChieuAsync(int maAdmin, string vaiTroAdmin, string anh"));
            KiemTra("F-04 BenhNhanDAL xác minh trong transaction cho đọc và ghi",
                benhNhan.Contains("TrongGiaoDichAsync(maAdmin, vaiTroAdmin, kiemTraPhien") &&
                benhNhan.Contains("XacMinhQuyenAdminAsync(ketNoi, giaoDich, maAdmin, vaiTroAdmin, token)") &&
                benhNhan.Contains("LuuAsync(int maAdmin, string vaiTroAdmin") &&
                benhNhan.Contains("XoaAsync(int maAdmin, string vaiTroAdmin, int ma"));
            KiemTra("F-04 BLL giữ kiểm tra vai trò/session và truyền MaTaiKhoan từ phiên",
                dashboardBll.Contains("TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin)") &&
                dashboardBll.Contains("phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin") &&
                chuyenKhoaBll.Contains("TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin)") &&
                chuyenKhoaBll.Contains("phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin") &&
                bacSiBll.Contains("TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin)") &&
                bacSiBll.Contains("phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin") &&
                benhNhanBll.Contains("TaiKhoanBLL.YeuCauVaiTro(TaiKhoanBLL.VaiTroAdmin)") &&
                benhNhanBll.Contains("phien.MaTaiKhoan, TaiKhoanBLL.VaiTroAdmin"));
            KiemTra("F-04 giữ liên kết tài khoản Bác sĩ và bảo toàn MaTaiKhoan cũ của bệnh nhân",
                bacSi.Contains("VaiTro COLLATE Latin1_General_100_BIN2 = @VaiTro") &&
                bacSiBll.Contains("TaiKhoanBLL.VaiTroBacSi") &&
                benhNhanBll.Contains("MaTaiKhoan = hoSoBanDau?.MaTaiKhoan") &&
                benhNhan.Contains("VALUES (NULL, @HoTen") &&
                !benhNhan.Contains("UPDATE dbo.BenhNhan SET MaTaiKhoan"));
            Console.WriteLine("[SQL-INVARIANT] Đã kiểm tra bất biến mã nguồn F-04; chưa thực thi xác minh/lock trên SQL Server thật.");
        }

        private static string TimThuMucGoc()
        {
            string thuMuc = AppDomain.CurrentDomain.BaseDirectory;
            while (!string.IsNullOrEmpty(thuMuc))
            {
                if (File.Exists(Path.Combine(thuMuc, "LEOCare.DAL", "LichHenDAL.cs")))
                {
                    return thuMuc;
                }

                DirectoryInfo cha = Directory.GetParent(thuMuc);
                thuMuc = cha == null ? null : cha.FullName;
            }

            throw new DirectoryNotFoundException("Không tìm thấy thư mục gốc chứa LEOCare.DAL.");
        }

        private static void KiemTra(string ten, bool dat)
        {
            if (dat)
            {
                soDat++;
                Console.WriteLine("[ĐẠT] " + ten);
            }
            else
            {
                soLoi++;
                Console.WriteLine("[LỖI] " + ten);
            }
        }
    }
}
