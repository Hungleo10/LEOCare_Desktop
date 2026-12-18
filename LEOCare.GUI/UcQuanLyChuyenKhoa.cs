using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using LEOCare.BLL;
using LEOCare.Models;
using LoiChuyenKhoaException = LEOCare.BLL.ChuyenKhoaBLL.LoiChuyenKhoaException;

namespace LEOCare.GUI
{
    public partial class UcQuanLyChuyenKhoa : UserControl
    {
        private CancellationTokenSource yeuCauTai;
        private string tuKhoaDangDung = string.Empty;
        private bool dangBan;

        public UcQuanLyChuyenKhoa()
        {
            InitializeComponent();
            BackColor = UITheme.Background;
            ForeColor = UITheme.Text;
            theDem.BackColor = UITheme.Background;
            theDanhSach.BackColor = UITheme.Background;
            boCucDem.BackColor = UITheme.Surface;
            boCucDanhSach.BackColor = UITheme.Surface;
            iconDem.BackColor = UITheme.Surface;
            iconRong.BackColor = UITheme.Surface;
            lblLoaiSoLuong.ForeColor = UITheme.Muted;
            lblMoTaDanhSach.ForeColor = UITheme.Muted;
            lblGoiYRong.ForeColor = UITheme.Muted;
            dgvChuyenKhoa.BackgroundColor = UITheme.Surface;
            dgvChuyenKhoa.GridColor = UITheme.Line;
            dgvChuyenKhoa.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Background;
            dgvChuyenKhoa.ColumnHeadersDefaultCellStyle.ForeColor = UITheme.Navy;
            dgvChuyenKhoa.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.Background;
            dgvChuyenKhoa.ColumnHeadersDefaultCellStyle.SelectionForeColor = UITheme.Navy;
            dgvChuyenKhoa.DefaultCellStyle.BackColor = UITheme.Surface;
            dgvChuyenKhoa.DefaultCellStyle.ForeColor = UITheme.Text;
            dgvChuyenKhoa.DefaultCellStyle.SelectionBackColor = UITheme.TealLight;
            dgvChuyenKhoa.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            dgvChuyenKhoa.AlternatingRowsDefaultCellStyle.BackColor = UITheme.Background;
            lblTrangThai.ForeColor = UITheme.Muted;
            Disposed += (sender, e) => yeuCauTai?.Cancel();
            CapNhatNut();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            CapNhatKhoangDemBang();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            CapNhatKhoangDemBang();
        }

        private void CapNhatKhoangDemBang()
        {
            if (dgvChuyenKhoa == null)
            {
                return;
            }

            var khoangDem = new Padding(UITheme.Scale(12, DeviceDpi), 0, UITheme.Scale(8, DeviceDpi), 0);
            dgvChuyenKhoa.ColumnHeadersDefaultCellStyle.Padding = khoangDem;
            dgvChuyenKhoa.DefaultCellStyle.Padding = khoangDem;
        }

        internal Task TaiLanDauAsync()
        {
            return TaiDanhSachAsync(string.Empty);
        }

        private ChuyenKhoaDTO ChuyenKhoaDangChon => dgvChuyenKhoa.SelectedRows.Count == 1
            ? dgvChuyenKhoa.SelectedRows[0].DataBoundItem as ChuyenKhoaDTO
            : null;

        private bool ConHienThi => !IsDisposed && !Disposing;

        private async Task TaiDanhSachAsync(string tuKhoa, bool sauKhiGhi = false)
        {
            if (!ConHienThi || yeuCauTai != null)
            {
                return;
            }

            var yeuCau = new CancellationTokenSource();
            yeuCauTai = yeuCau;
            DatDangBan(true);
            lblTrangThai.Text = "Đang tải danh sách chuyên khoa…";
            try
            {
                List<ChuyenKhoaDTO> danhSach = await ChuyenKhoaBLL.TaiDanhSachAsync(tuKhoa, yeuCau.Token);
                if (!ConHienThi || yeuCau.IsCancellationRequested)
                {
                    return;
                }

                tuKhoaDangDung = tuKhoa;
                dgvChuyenKhoa.DataSource = danhSach;
                dgvChuyenKhoa.ClearSelection();
                CapNhatTrangThaiDanhSach(danhSach.Count);
                lblTrangThai.Text = danhSach.Count > 0 ? "Chọn một dòng để sửa hoặc xóa." : string.Empty;
            }
            catch (OperationCanceledException) when (yeuCau.IsCancellationRequested)
            {
                // Đã rời trang.
            }
            catch (Exception ex) when (ex is LoiChuyenKhoaException || ex is UnauthorizedAccessException)
            {
                if (ConHienThi)
                {
                    if (sauKhiGhi)
                    {
                        lblTrangThai.Text = "Thay đổi đã được lưu. " + ex.Message + " Hãy bấm Làm mới.";
                    }
                    else
                    {
                        lblTrangThai.Text = dgvChuyenKhoa.DataSource == null
                            ? ex.Message : ex.Message + " Đang hiển thị kết quả lần tải trước.";
                    }
                }
            }
            finally
            {
                yeuCauTai = null;
                yeuCau.Dispose();
                if (ConHienThi)
                {
                    DatDangBan(false);
                }
            }
        }

        private void CapNhatTrangThaiDanhSach(int? soLuong)
        {
            bool dangLoc = tuKhoaDangDung.Length > 0;
            lblLoaiSoLuong.Text = dangLoc ? "Kết quả tìm kiếm" : "Tổng số chuyên khoa";
            lblSoLuong.Text = soLuong?.ToString("N0") ?? "—";

            bool danhSachRong = soLuong == 0;
            lblTieuDeRong.Text = dangLoc ? "Không tìm thấy chuyên khoa" : "Chưa có chuyên khoa";
            lblGoiYRong.Text = dangLoc
                ? "Thử từ khóa khác hoặc xóa từ khóa rồi bấm Tìm."
                : "Chọn Thêm để tạo chuyên khoa đầu tiên.";
            iconRong.Icon = dangLoc ? UIIcon.Search : UIIcon.Specialty;
            dgvChuyenKhoa.Visible = !danhSachRong;
            pnlRong.Visible = danhSachRong;
        }

        private async void btnTim_Click(object sender, EventArgs e)
        {
            await TaiDanhSachAsync(txtTuKhoa.Text.Trim());
        }

        private async void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !dangBan)
            {
                e.SuppressKeyPress = true;
                await TaiDanhSachAsync(txtTuKhoa.Text.Trim());
            }
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Text = tuKhoaDangDung;
            await TaiDanhSachAsync(tuKhoaDangDung);
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            await MoHopThoaiAsync(null);
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            ChuyenKhoaDTO muc = ChuyenKhoaDangChon;
            if (muc != null)
            {
                await MoHopThoaiAsync(muc);
            }
        }

        private async Task MoHopThoaiAsync(ChuyenKhoaDTO muc)
        {
            using (var dialog = new FrmChuyenKhoa(muc))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK || !ConHienThi)
                {
                    return;
                }
            }

            await TaiLaiSauKhiGhiAsync();
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            ChuyenKhoaDTO muc = ChuyenKhoaDangChon;
            if (muc == null || MessageBox.Show(this, $"Bạn có muốn xóa chuyên khoa “{muc.TenChuyenKhoa}”?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            DatDangBan(true);
            lblTrangThai.Text = "Đang xóa chuyên khoa…";
            try
            {
                await ChuyenKhoaBLL.XoaAsync(muc.MaChuyenKhoa, CancellationToken.None);
                if (ConHienThi)
                {
                    await TaiLaiSauKhiGhiAsync();
                }
            }
            catch (Exception ex) when (ex is LoiChuyenKhoaException || ex is UnauthorizedAccessException)
            {
                if (ConHienThi)
                {
                    lblTrangThai.Text = ex.Message;
                }
            }
            finally
            {
                if (ConHienThi)
                {
                    DatDangBan(false);
                }
            }
        }

        private Task TaiLaiSauKhiGhiAsync()
        {
            // Sau khi ghi thành công, không giữ dữ liệu cũ nếu lần đọc lại thất bại.
            dgvChuyenKhoa.DataSource = null;
            CapNhatTrangThaiDanhSach(null);
            return TaiDanhSachAsync(tuKhoaDangDung, sauKhiGhi: true);
        }

        private void dgvChuyenKhoa_SelectionChanged(object sender, EventArgs e)
        {
            CapNhatNut();
        }

        private void DatDangBan(bool giaTri)
        {
            dangBan = giaTri;
            txtTuKhoa.Enabled = !giaTri;
            btnTim.Enabled = !giaTri;
            btnLamMoi.Enabled = !giaTri;
            btnThem.Enabled = !giaTri;
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            bool coMuc = ConHienThi && !dangBan && ChuyenKhoaDangChon != null;
            btnSua.Enabled = coMuc;
            btnXoa.Enabled = coMuc;
        }
    }
}
