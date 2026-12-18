using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiBuoiKham = LEOCare.BLL.QuanLyBuoiKhamBLL.LoiQuanLyBuoiKhamException;

namespace LEOCare.GUI
{
    public partial class FrmBatDauKham : Form
    {
        private readonly BuoiKhamBacSiDTO buoiKham;
        private readonly CancellationTokenSource vongDoi = new CancellationTokenSource();
        private bool dangLuu;
        private bool khoaNhap;

        internal PhieuKhamDTO KetQua { get; private set; }
        internal string LoiQuyen { get; private set; }
        internal LoiXacMinhBacSiException LoiXacMinh { get; private set; }
        internal bool CanTaiLai { get; private set; }
        internal string ThongBaoLoi { get; private set; }

        public FrmBatDauKham()
            : this(null)
        {
        }

        internal FrmBatDauKham(BuoiKhamBacSiDTO buoiKham)
        {
            this.buoiKham = buoiKham;
            InitializeComponent();
            txtTrieuChung.MaxLength = QuanLyBuoiKhamBLL.DoDaiTrieuChung;
            txtChanDoan.MaxLength = QuanLyBuoiKhamBLL.DoDaiChanDoan;
            txtGhiChu.MaxLength = QuanLyBuoiKhamBLL.DoDaiGhiChu;
            DatThongTin();
            CapNhatNut();
            Load += FrmBatDauKham_Load;
            DpiChanged += (sender, e) => DatKichThuoc();
            btnLuu.Click += btnLuu_Click;
            DatKichThuoc();
        }

        private void FrmBatDauKham_Load(object sender, EventArgs e)
        {
            DatKichThuoc();
            Rectangle vungLamViec = Screen.FromControl(Owner ?? this).WorkingArea;
            if (Height > vungLamViec.Height)
            {
                Height = vungLamViec.Height;
                Top = vungLamViec.Top;
            }
        }

        private void DatKichThuoc()
        {
            if (btnHuy == null || btnLuu == null)
            {
                return;
            }

            GiaoDienLichLamViec.DatRongNut(btnHuy, DeviceDpi);
            GiaoDienLichLamViec.DatRongNut(btnLuu, DeviceDpi);
        }

        private void DatThongTin()
        {
            if (buoiKham == null)
            {
                lblBenhNhan.Text = lblSoDienThoai.Text = lblThoiGian.Text = lblLyDo.Text = lblTrangThai.Text =
                    "Không có thông tin";
                khoaNhap = true;
                lblThongBao.ForeColor = UITheme.Danger;
                lblThongBao.Text = "Không có thông tin buổi khám. Vui lòng mở lại buổi khám.";
                return;
            }

            lblBenhNhan.Text = string.IsNullOrWhiteSpace(buoiKham.TenBenhNhan) ? "Chưa cập nhật" : buoiKham.TenBenhNhan.Trim();
            lblSoDienThoai.Text = string.IsNullOrWhiteSpace(buoiKham.SoDienThoaiBenhNhan)
                ? "Chưa cập nhật"
                : buoiKham.SoDienThoaiBenhNhan.Trim();
            lblThoiGian.Text = GiaoDienLichLamViec.Ngay(buoiKham.NgayKham) + " lúc " +
                GiaoDienLichLamViec.Gio(buoiKham.GioKham);
            lblLyDo.Text = string.IsNullOrWhiteSpace(buoiKham.LyDoKham) ? "Không có thông tin" : buoiKham.LyDoKham.Trim();
            lblTrangThai.Text = GiaoDienLichKham.NhanTrangThai(buoiKham.TrangThai).Chu;
        }

        private void CapNhatNut()
        {
            bool choPhepNhap = !dangLuu && !khoaNhap;
            txtTrieuChung.Enabled = txtChanDoan.Enabled = txtGhiChu.Enabled = choPhepNhap;
            btnLuu.Enabled = choPhepNhap;
            btnHuy.Enabled = !dangLuu;
        }

        private void KhoaNhapSauLoi()
        {
            khoaNhap = true;
            if (btnHuy != null && btnHuy.Text != "Đóng")
            {
                btnHuy.Text = "Đóng";
                DatKichThuoc();
            }
        }

        private void BaoLoi(string thongBao)
        {
            lblThongBao.ForeColor = UITheme.Danger;
            lblThongBao.Text = thongBao;
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            if (dangLuu || khoaNhap)
            {
                return;
            }

            string trieuChung = txtTrieuChung.Text.Trim();
            string chanDoan = txtChanDoan.Text.Trim();
            string ghiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim();
            if (trieuChung.Length == 0)
            {
                BaoLoi("Vui lòng nhập triệu chứng.");
                txtTrieuChung.FocusInput();
                return;
            }

            if (trieuChung.Length > QuanLyBuoiKhamBLL.DoDaiTrieuChung)
            {
                BaoLoi($"Triệu chứng tối đa {QuanLyBuoiKhamBLL.DoDaiTrieuChung} ký tự.");
                txtTrieuChung.FocusInput();
                return;
            }

            if (chanDoan.Length == 0)
            {
                BaoLoi("Vui lòng nhập chẩn đoán.");
                txtChanDoan.FocusInput();
                return;
            }

            if (chanDoan.Length > QuanLyBuoiKhamBLL.DoDaiChanDoan)
            {
                BaoLoi($"Chẩn đoán tối đa {QuanLyBuoiKhamBLL.DoDaiChanDoan} ký tự.");
                txtChanDoan.FocusInput();
                return;
            }

            if (ghiChu != null && ghiChu.Length > QuanLyBuoiKhamBLL.DoDaiGhiChu)
            {
                BaoLoi($"Ghi chú tối đa {QuanLyBuoiKhamBLL.DoDaiGhiChu} ký tự.");
                txtGhiChu.FocusInput();
                return;
            }

            dangLuu = true;
            ThongBaoLoi = null;
            CapNhatNut();
            lblThongBao.ForeColor = UITheme.Muted;
            lblThongBao.Text = "Đang lưu kết quả khám…";
            try
            {
                PhieuKhamDTO ketQua = await QuanLyBuoiKhamBLL.HoanThanhBuoiKhamAsync(buoiKham, trieuChung,
                    chanDoan, ghiChu, vongDoi.Token);
                if (IsDisposed || Disposing || vongDoi.IsCancellationRequested)
                {
                    return;
                }

                KetQua = ketQua;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (OperationCanceledException) when (vongDoi.IsCancellationRequested)
            {
                // Cửa sổ đã đóng hoặc thao tác bị hủy.
            }
            catch (UnauthorizedAccessException ex)
            {
                LoiQuyen = ex.Message;
                DialogResult = DialogResult.Abort;
                Close();
            }
            catch (LoiXacMinhBacSiException ex)
            {
                LoiXacMinh = ex;
                DialogResult = DialogResult.Abort;
                Close();
            }
            catch (QuanLyBuoiKhamBLL.LoiBuoiKhamDaThayDoiException ex)
            {
                CanTaiLai = true;
                ThongBaoLoi = ex.Message;
                KhoaNhapSauLoi();
                BaoLoi(ex.Message);
            }
            catch (LoiBuoiKham ex)
            {
                ThongBaoLoi = ex.Message;
                if (ex.CanTaiLai)
                {
                    CanTaiLai = true;
                    KhoaNhapSauLoi();
                }

                BaoLoi(ex.Message);
            }
            finally
            {
                dangLuu = false;
                if (!IsDisposed && !Disposing && DialogResult == DialogResult.None)
                {
                    CapNhatNut();
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel)
            {
                vongDoi.Cancel();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            vongDoi.Dispose();
            base.OnFormClosed(e);
        }
    }
}
