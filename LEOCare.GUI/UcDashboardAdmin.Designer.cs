namespace LEOCare.GUI
{
    partial class UcDashboardAdmin
    {
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle gioKhamStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle tieuDeBangStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dongChanStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dongBangStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlCuon = new System.Windows.Forms.Panel();
            this.boCucDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.thanhCongCu = new System.Windows.Forms.TableLayoutPanel();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.btnLamMoi = new LEOCare.GUI.ModernButton();
            this.boCucThe = new System.Windows.Forms.TableLayoutPanel();
            this.theBacSi = new LEOCare.GUI.ModernStatCard();
            this.theBenhNhan = new LEOCare.GUI.ModernStatCard();
            this.theLichHen = new LEOCare.GUI.ModernStatCard();
            this.theLuotKham = new LEOCare.GUI.ModernStatCard();
            this.grpBieuDo = new LEOCare.GUI.ModernSurface();
            this.lblTieuDeBieuDo = new System.Windows.Forms.Label();
            this.chartLuotKham = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlBieuDoTrong = new System.Windows.Forms.TableLayoutPanel();
            this.iconBieuDoTrong = new LEOCare.GUI.ModernIconBadge();
            this.lblTrangThaiBieuDo = new System.Windows.Forms.Label();
            this.grpLichHen = new LEOCare.GUI.ModernSurface();
            this.lblTieuDeLichHen = new System.Windows.Forms.Label();
            this.dgvLichHen = new LEOCare.GUI.ModernDataGridView();
            this.colGio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBenhNhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBacSi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTrangThaiLichHen = new System.Windows.Forms.Label();
            this.pnlCuon.SuspendLayout();
            this.boCucDashboard.SuspendLayout();
            this.thanhCongCu.SuspendLayout();
            this.boCucThe.SuspendLayout();
            this.grpBieuDo.SuspendLayout();
            this.pnlBieuDoTrong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartLuotKham)).BeginInit();
            this.grpLichHen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).BeginInit();
            this.SuspendLayout();
            //
            // pnlCuon
            //
            this.pnlCuon.AutoScroll = true;
            this.pnlCuon.Controls.Add(this.boCucDashboard);
            this.pnlCuon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuon.Name = "pnlCuon";
            //
            // boCucDashboard
            //
            this.boCucDashboard.AutoSize = true;
            this.boCucDashboard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.boCucDashboard.ColumnCount = 1;
            this.boCucDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.boCucDashboard.Controls.Add(this.thanhCongCu, 0, 0);
            this.boCucDashboard.Controls.Add(this.boCucThe, 0, 1);
            this.boCucDashboard.Controls.Add(this.grpBieuDo, 0, 2);
            this.boCucDashboard.Controls.Add(this.grpLichHen, 0, 3);
            this.boCucDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.boCucDashboard.Name = "boCucDashboard";
            this.boCucDashboard.Padding = new System.Windows.Forms.Padding(20, 12, 20, 16);
            this.boCucDashboard.RowCount = 4;
            //
            // thanhCongCu
            //
            this.thanhCongCu.ColumnCount = 2;
            this.thanhCongCu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.thanhCongCu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.thanhCongCu.Controls.Add(this.lblTrangThai, 0, 0);
            this.thanhCongCu.Controls.Add(this.btnLamMoi, 1, 0);
            this.thanhCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.thanhCongCu.Height = 48;
            this.thanhCongCu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 6);
            this.thanhCongCu.Name = "thanhCongCu";
            this.thanhCongCu.RowCount = 1;
            this.thanhCongCu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.thanhCongCu.TabIndex = 0;
            //
            // lblTrangThai
            //
            this.lblTrangThai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(77, 99, 122);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnLamMoi
            //
            this.btnLamMoi.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.Icon = LEOCare.GUI.UIIcon.Refresh;
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLamMoi.Size = new System.Drawing.Size(126, 40);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.PaintParentBackColor = true;
            this.btnLamMoi.TabIndex = 0;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // boCucThe
            //
            this.boCucThe.AutoSize = true;
            this.boCucThe.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.boCucThe.ColumnCount = 4;
            this.boCucThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.boCucThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.boCucThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.boCucThe.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.boCucThe.Controls.Add(this.theBacSi, 0, 0);
            this.boCucThe.Controls.Add(this.theBenhNhan, 1, 0);
            this.boCucThe.Controls.Add(this.theLichHen, 2, 0);
            this.boCucThe.Controls.Add(this.theLuotKham, 3, 0);
            this.boCucThe.Dock = System.Windows.Forms.DockStyle.Top;
            this.boCucThe.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.boCucThe.Name = "boCucThe";
            this.boCucThe.RowCount = 1;
            this.boCucThe.TabIndex = 1;
            //
            // theBacSi
            //
            this.theBacSi.Dock = System.Windows.Forms.DockStyle.Top;
            this.theBacSi.Height = 124;
            this.theBacSi.Icon = LEOCare.GUI.UIIcon.Doctor;
            this.theBacSi.Margin = new System.Windows.Forms.Padding(4, 0, 4, 10);
            this.theBacSi.Name = "theBacSi";
            this.theBacSi.TabStop = false;
            this.theBacSi.Title = "Tổng số bác sĩ";
            //
            // theBenhNhan
            //
            this.theBenhNhan.Dock = System.Windows.Forms.DockStyle.Top;
            this.theBenhNhan.Height = 124;
            this.theBenhNhan.Icon = LEOCare.GUI.UIIcon.Patients;
            this.theBenhNhan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 10);
            this.theBenhNhan.Name = "theBenhNhan";
            this.theBenhNhan.TabStop = false;
            this.theBenhNhan.Title = "Tổng số bệnh nhân";
            //
            // theLichHen
            //
            this.theLichHen.Dock = System.Windows.Forms.DockStyle.Top;
            this.theLichHen.Height = 124;
            this.theLichHen.Icon = LEOCare.GUI.UIIcon.Appointment;
            this.theLichHen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 10);
            this.theLichHen.Name = "theLichHen";
            this.theLichHen.TabStop = false;
            this.theLichHen.Title = "Lịch hẹn hôm nay";
            //
            // theLuotKham
            //
            this.theLuotKham.Dock = System.Windows.Forms.DockStyle.Top;
            this.theLuotKham.Height = 124;
            this.theLuotKham.Icon = LEOCare.GUI.UIIcon.MedicalRecord;
            this.theLuotKham.Margin = new System.Windows.Forms.Padding(4, 0, 4, 10);
            this.theLuotKham.Name = "theLuotKham";
            this.theLuotKham.TabStop = false;
            this.theLuotKham.Title = "Lượt khám hôm nay";
            //
            // grpBieuDo
            //
            this.grpBieuDo.Controls.Add(this.chartLuotKham);
            this.grpBieuDo.Controls.Add(this.pnlBieuDoTrong);
            this.grpBieuDo.Controls.Add(this.lblTieuDeBieuDo);
            this.grpBieuDo.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBieuDo.Height = 286;
            this.grpBieuDo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 14);
            this.grpBieuDo.Name = "grpBieuDo";
            this.grpBieuDo.Padding = new System.Windows.Forms.Padding(18, 12, 18, 14);
            this.grpBieuDo.TabIndex = 2;
            this.grpBieuDo.TabStop = false;
            //
            // lblTieuDeBieuDo
            //
            this.lblTieuDeBieuDo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeBieuDo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeBieuDo.Height = 34;
            this.lblTieuDeBieuDo.Name = "lblTieuDeBieuDo";
            this.lblTieuDeBieuDo.Text = "Lượt khám trong 7 ngày gần nhất";
            this.lblTieuDeBieuDo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chartLuotKham
            //
            chartArea.Name = "BieuDo";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.LineColor = System.Drawing.Color.FromArgb(224, 232, 241);
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisX.MajorTickMark.Enabled = false;
            chartArea.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            chartArea.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(77, 99, 122);
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.LineColor = System.Drawing.Color.FromArgb(224, 232, 241);
            chartArea.AxisY.MajorTickMark.Enabled = false;
            chartArea.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            chartArea.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(77, 99, 122);
            chartArea.AxisY.LabelStyle.Format = "0";
            chartArea.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(224, 232, 241);
            chartArea.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            this.chartLuotKham.BackColor = System.Drawing.Color.White;
            this.chartLuotKham.ChartAreas.Add(chartArea);
            this.chartLuotKham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLuotKham.Name = "chartLuotKham";
            series.ChartArea = "BieuDo";
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series.Color = System.Drawing.Color.FromArgb(23, 159, 146);
            series.CustomProperties = "PointWidth=0.51";
            series.Name = "LuotKham";
            this.chartLuotKham.Series.Add(series);
            this.chartLuotKham.TabStop = false;
            //
            // pnlBieuDoTrong
            //
            this.pnlBieuDoTrong.ColumnCount = 1;
            this.pnlBieuDoTrong.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlBieuDoTrong.Controls.Add(this.iconBieuDoTrong, 0, 1);
            this.pnlBieuDoTrong.Controls.Add(this.lblTrangThaiBieuDo, 0, 2);
            this.pnlBieuDoTrong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBieuDoTrong.Name = "pnlBieuDoTrong";
            this.pnlBieuDoTrong.RowCount = 4;
            this.pnlBieuDoTrong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlBieuDoTrong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.pnlBieuDoTrong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.pnlBieuDoTrong.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlBieuDoTrong.Visible = false;
            //
            // iconBieuDoTrong
            //
            this.iconBieuDoTrong.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.iconBieuDoTrong.Icon = LEOCare.GUI.UIIcon.Report;
            this.iconBieuDoTrong.Margin = new System.Windows.Forms.Padding(0);
            this.iconBieuDoTrong.Name = "iconBieuDoTrong";
            this.iconBieuDoTrong.Size = new System.Drawing.Size(44, 44);
            //
            // lblTrangThaiBieuDo
            //
            this.lblTrangThaiBieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTrangThaiBieuDo.ForeColor = System.Drawing.Color.FromArgb(77, 99, 122);
            this.lblTrangThaiBieuDo.Name = "lblTrangThaiBieuDo";
            this.lblTrangThaiBieuDo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpLichHen
            //
            this.grpLichHen.Controls.Add(this.dgvLichHen);
            this.grpLichHen.Controls.Add(this.lblTrangThaiLichHen);
            this.grpLichHen.Controls.Add(this.lblTieuDeLichHen);
            this.grpLichHen.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpLichHen.Height = 300;
            this.grpLichHen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.grpLichHen.Name = "grpLichHen";
            this.grpLichHen.Padding = new System.Windows.Forms.Padding(18, 12, 18, 14);
            this.grpLichHen.TabIndex = 3;
            this.grpLichHen.TabStop = false;
            //
            // lblTieuDeLichHen
            //
            this.lblTieuDeLichHen.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDeLichHen.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTieuDeLichHen.Height = 39;
            this.lblTieuDeLichHen.Name = "lblTieuDeLichHen";
            this.lblTieuDeLichHen.Text = "Lịch hẹn hôm nay";
            this.lblTieuDeLichHen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dgvLichHen
            //
            this.dgvLichHen.AllowUserToAddRows = false;
            this.dgvLichHen.AllowUserToDeleteRows = false;
            this.dgvLichHen.AllowUserToResizeRows = false;
            dongChanStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 253);
            this.dgvLichHen.AlternatingRowsDefaultCellStyle = dongChanStyle;
            this.dgvLichHen.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichHen.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichHen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLichHen.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLichHen.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            tieuDeBangStyle.BackColor = System.Drawing.Color.FromArgb(232, 240, 249);
            tieuDeBangStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            tieuDeBangStyle.ForeColor = System.Drawing.Color.FromArgb(21, 49, 77);
            tieuDeBangStyle.SelectionBackColor = System.Drawing.Color.FromArgb(232, 240, 249);
            tieuDeBangStyle.SelectionForeColor = System.Drawing.Color.FromArgb(21, 49, 77);
            tieuDeBangStyle.Padding = new System.Windows.Forms.Padding(9, 0, 9, 0);
            tieuDeBangStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLichHen.ColumnHeadersDefaultCellStyle = tieuDeBangStyle;
            this.dgvLichHen.ColumnHeadersHeight = 44;
            this.dgvLichHen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLichHen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colGio, this.colBenhNhan, this.colBacSi, this.colTrangThai });
            dongBangStyle.BackColor = System.Drawing.Color.White;
            dongBangStyle.ForeColor = System.Drawing.Color.FromArgb(21, 49, 77);
            dongBangStyle.SelectionBackColor = System.Drawing.Color.FromArgb(221, 247, 240);
            dongBangStyle.SelectionForeColor = System.Drawing.Color.FromArgb(21, 49, 77);
            dongBangStyle.Padding = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.dgvLichHen.DefaultCellStyle = dongBangStyle;
            this.dgvLichHen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichHen.EnableHeadersVisualStyles = false;
            this.dgvLichHen.GridColor = System.Drawing.Color.FromArgb(236, 241, 246);
            this.dgvLichHen.MultiSelect = false;
            this.dgvLichHen.Name = "dgvLichHen";
            this.dgvLichHen.ReadOnly = true;
            this.dgvLichHen.RowHeadersVisible = false;
            this.dgvLichHen.RowTemplate.Height = 46;
            this.dgvLichHen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichHen.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvLichHen_CellPainting);
            //
            // colGio
            //
            this.colGio.DataPropertyName = "GioKham";
            gioKhamStyle.Format = @"hh\:mm\:ss";
            this.colGio.DefaultCellStyle = gioKhamStyle;
            this.colGio.FillWeight = 64F;
            this.colGio.HeaderText = "Giờ khám";
            this.colGio.Name = "colGio";
            this.colGio.ReadOnly = true;
            this.colGio.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colBenhNhan
            //
            this.colBenhNhan.DataPropertyName = "HoTenBenhNhan";
            this.colBenhNhan.FillWeight = 119F;
            this.colBenhNhan.HeaderText = "Bệnh nhân";
            this.colBenhNhan.Name = "colBenhNhan";
            this.colBenhNhan.ReadOnly = true;
            this.colBenhNhan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colBacSi
            //
            this.colBacSi.DataPropertyName = "HoTenBacSi";
            this.colBacSi.FillWeight = 119F;
            this.colBacSi.HeaderText = "Bác sĩ";
            this.colBacSi.Name = "colBacSi";
            this.colBacSi.ReadOnly = true;
            this.colBacSi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colTrangThai
            //
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.FillWeight = 98F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            this.colTrangThai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // lblTrangThaiLichHen
            //
            this.lblTrangThaiLichHen.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTrangThaiLichHen.ForeColor = System.Drawing.Color.FromArgb(77, 99, 122);
            this.lblTrangThaiLichHen.Height = 42;
            this.lblTrangThaiLichHen.Name = "lblTrangThaiLichHen";
            this.lblTrangThaiLichHen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // UcDashboardAdmin
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.pnlCuon);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(21, 49, 77);
            this.Name = "UcDashboardAdmin";
            this.Size = new System.Drawing.Size(940, 720);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichHen)).EndInit();
            this.grpLichHen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartLuotKham)).EndInit();
            this.pnlBieuDoTrong.ResumeLayout(false);
            this.grpBieuDo.ResumeLayout(false);
            this.boCucThe.ResumeLayout(false);
            this.thanhCongCu.ResumeLayout(false);
            this.thanhCongCu.PerformLayout();
            this.boCucDashboard.ResumeLayout(false);
            this.boCucDashboard.PerformLayout();
            this.pnlCuon.ResumeLayout(false);
            this.pnlCuon.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlCuon;
        private System.Windows.Forms.TableLayoutPanel boCucDashboard;
        private System.Windows.Forms.TableLayoutPanel thanhCongCu;
        private System.Windows.Forms.Label lblTrangThai;
        private ModernButton btnLamMoi;
        private System.Windows.Forms.TableLayoutPanel boCucThe;
        private ModernStatCard theBacSi;
        private ModernStatCard theBenhNhan;
        private ModernStatCard theLichHen;
        private ModernStatCard theLuotKham;
        private ModernSurface grpBieuDo;
        private System.Windows.Forms.Label lblTieuDeBieuDo;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartLuotKham;
        private System.Windows.Forms.TableLayoutPanel pnlBieuDoTrong;
        private ModernIconBadge iconBieuDoTrong;
        private System.Windows.Forms.Label lblTrangThaiBieuDo;
        private ModernSurface grpLichHen;
        private System.Windows.Forms.Label lblTieuDeLichHen;
        private ModernDataGridView dgvLichHen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBenhNhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBacSi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Label lblTrangThaiLichHen;
    }
}
