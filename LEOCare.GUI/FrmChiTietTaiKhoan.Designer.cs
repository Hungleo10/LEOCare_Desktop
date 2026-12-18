using System.Drawing;
using System.Windows.Forms;

namespace LEOCare.GUI
{
    partial class FrmChiTietTaiKhoan
    {
        private Label lblMa;
        private Label lblTen;
        private Panel pnlVaiTro;
        private Panel pnlTrangThai;
        private Label lblChuaLienKet;
        private ModernDataGridView bangLienKet;

        private void InitializeComponent()
        {
            var noiDung = GiaoDienTaiKhoan.BangMotCot();
            noiDung.RowCount = 2;
            noiDung.RowStyles.Add(new RowStyle(SizeType.Absolute, 188F));
            noiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var theTaiKhoan = new ModernSurface
            {
                BackColor = UITheme.Surface, Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 10), Padding = new Padding(14)
            };
            var thongTin = new TableLayoutPanel
            {
                ColumnCount = 2, RowCount = 5, Dock = DockStyle.Fill, Margin = new Padding(0),
                BackColor = UITheme.Surface
            };
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            var nhomTaiKhoan = GiaoDienTaiKhoan.Nhan("Thông tin tài khoản", true);
            nhomTaiKhoan.ForeColor = UITheme.Navy;
            thongTin.Controls.Add(nhomTaiKhoan, 0, 0);
            thongTin.SetColumnSpan(nhomTaiKhoan, 2);
            lblMa = GiaoDienTaiKhoan.Nhan("—");
            lblMa.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblMa.ForeColor = UITheme.Text;
            lblTen = GiaoDienTaiKhoan.Nhan("—");
            lblTen.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblTen.ForeColor = UITheme.Text;
            pnlVaiTro = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            pnlTrangThai = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            var tenTruong = new[] { "Mã tài khoản", "Tên đăng nhập", "Vai trò", "Trạng thái" };
            var giaTri = new Control[] { lblMa, lblTen, pnlVaiTro, pnlTrangThai };
            for (int i = 0; i < tenTruong.Length; i++)
            {
                thongTin.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
                thongTin.Controls.Add(GiaoDienTaiKhoan.Nhan(tenTruong[i]), 0, i + 1);
                thongTin.Controls.Add(giaTri[i], 1, i + 1);
            }

            theTaiKhoan.Controls.Add(thongTin);
            var theLienKet = new ModernSurface
            {
                BackColor = UITheme.Surface, Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(14)
            };
            var lienKet = GiaoDienTaiKhoan.BangMotCot();
            lienKet.RowCount = 2;
            lienKet.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            lienKet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            var nhomLienKet = GiaoDienTaiKhoan.Nhan("Hồ sơ đang liên kết", true);
            nhomLienKet.ForeColor = UITheme.Navy;
            lienKet.Controls.Add(nhomLienKet, 0, 0);
            var vungLienKet = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
            lblChuaLienKet = GiaoDienTaiKhoan.Nhan("Tài khoản chưa liên kết hồ sơ bác sĩ.");
            lblChuaLienKet.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblChuaLienKet.TextAlign = ContentAlignment.MiddleCenter;
            bangLienKet = new ModernDataGridView
            {
                AccessibleName = "Hồ sơ đang liên kết", AutoGenerateColumns = false, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
                MultiSelect = false, RowHeadersVisible = false, Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None, BackgroundColor = UITheme.Surface, GridColor = UITheme.Line,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, EnableHeadersVisualStyles = false,
                Visible = false
            };
            bangLienKet.ColumnHeadersDefaultCellStyle.BackColor = UITheme.Background;
            bangLienKet.ColumnHeadersDefaultCellStyle.ForeColor = UITheme.Navy;
            bangLienKet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            bangLienKet.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            bangLienKet.DefaultCellStyle.ForeColor = UITheme.Text;
            bangLienKet.DefaultCellStyle.SelectionBackColor = UITheme.NeutralButtonHover;
            bangLienKet.DefaultCellStyle.SelectionForeColor = UITheme.Navy;
            bangLienKet.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Loại hồ sơ", DataPropertyName = "LoaiHoSo",
                    Width = 110, SortMode = DataGridViewColumnSortMode.NotSortable },
                new DataGridViewTextBoxColumn { HeaderText = "Mã hồ sơ", DataPropertyName = "MaHoSo",
                    Width = 82, SortMode = DataGridViewColumnSortMode.NotSortable },
                new DataGridViewTextBoxColumn { HeaderText = "Họ tên", DataPropertyName = "HoTen",
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, SortMode = DataGridViewColumnSortMode.NotSortable });
            vungLienKet.Controls.Add(bangLienKet);
            vungLienKet.Controls.Add(lblChuaLienKet);
            lienKet.Controls.Add(vungLienKet, 0, 1);
            theLienKet.Controls.Add(lienKet);
            noiDung.Controls.Add(theTaiKhoan, 0, 0);
            noiDung.Controls.Add(theLienKet, 0, 1);

            var btnDong = GiaoDienTaiKhoan.Nut("Đóng", UIIcon.None, ModernButtonTone.Neutral);
            GiaoDienTaiKhoan.TaoKhung(this, "Chi tiết tài khoản", "Thông tin tài khoản và hồ sơ đang được liên kết.",
                noiDung, null, null, btnDong, new Size(620, 520), tieuDeNavy: true);
            MinimumSize = new Size(480, 475);
        }
    }
}
