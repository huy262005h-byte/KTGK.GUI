namespace KTGK.GUI
{
	partial class FormMain
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
				components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.menuStrip1 = new System.Windows.Forms.MenuStrip();
			this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuDuongTinh = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuCongTyYC = new System.Windows.Forms.ToolStripMenuItem();
			this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
			this.lblTitle = new System.Windows.Forms.Label();
			this.grpThongTinNV = new System.Windows.Forms.GroupBox();
			this.lblCCCD = new System.Windows.Forms.Label();
			this.txtCCCD = new System.Windows.Forms.TextBox();
			this.btnTim = new System.Windows.Forms.Button();
			this.grpThongTinXN = new System.Windows.Forms.GroupBox();
			this.lblHoTen = new System.Windows.Forms.Label();
			this.txtHoTen = new System.Windows.Forms.TextBox();
			this.lblSLXN = new System.Windows.Forms.Label();
			this.txtSLXN = new System.Windows.Forms.TextBox();
			this.lblKQ = new System.Windows.Forms.Label();
			this.radAmTinh = new System.Windows.Forms.RadioButton();
			this.radDuongTinh = new System.Windows.Forms.RadioButton();
			this.lblCongTy = new System.Windows.Forms.Label();
			this.cboCongTy = new System.Windows.Forms.ComboBox();
			this.btnCapNhat = new System.Windows.Forms.Button();
			this.dgvNhanVien = new System.Windows.Forms.DataGridView();
			this.menuStrip1.SuspendLayout();
			this.grpThongTinNV.SuspendLayout();
			this.grpThongTinXN.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
			this.SuspendLayout();
			// 
			// menuStrip1
			// 
			this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuChucNang});
			this.menuStrip1.Location = new System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new System.Drawing.Size(1109, 28);
			this.menuStrip1.TabIndex = 0;
			// 
			// mnuChucNang
			// 
			this.mnuChucNang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDuongTinh,
            this.mnuCongTyYC,
            this.mnuBaoCao});
			this.mnuChucNang.Name = "mnuChucNang";
			this.mnuChucNang.Size = new System.Drawing.Size(93, 24);
			this.mnuChucNang.Text = "Chức năng";
			// 
			// mnuDuongTinh
			// 
			this.mnuDuongTinh.Name = "mnuDuongTinh";
			this.mnuDuongTinh.ShortcutKeys = System.Windows.Forms.Keys.F1;
			this.mnuDuongTinh.Size = new System.Drawing.Size(323, 26);
			this.mnuDuongTinh.Text = "Danh Sách NV Dương Tính";
			this.mnuDuongTinh.Click += new System.EventHandler(this.mnuDuongTinh_Click);
			// 
			// mnuCongTyYC
			// 
			this.mnuCongTyYC.Name = "mnuCongTyYC";
			this.mnuCongTyYC.ShortcutKeys = System.Windows.Forms.Keys.F2;
			this.mnuCongTyYC.Size = new System.Drawing.Size(323, 26);
			this.mnuCongTyYC.Text = "Danh Sách Cty đã Test theo Y/C";
			this.mnuCongTyYC.Click += new System.EventHandler(this.mnuCongTyYC_Click);
			// 
			// mnuBaoCao
			// 
			this.mnuBaoCao.Name = "mnuBaoCao";
			this.mnuBaoCao.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
			this.mnuBaoCao.Size = new System.Drawing.Size(323, 26);
			this.mnuBaoCao.Text = "Xuất Báo cáo";
			// 
			// lblTitle
			// 
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
			this.lblTitle.ForeColor = System.Drawing.Color.Blue;
			this.lblTitle.Location = new System.Drawing.Point(389, 28);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(356, 40);
			this.lblTitle.TabIndex = 1;
			this.lblTitle.Text = "Thông tin xét nghiệm";
			// 
			// grpThongTinNV
			// 
			this.grpThongTinNV.Controls.Add(this.lblCCCD);
			this.grpThongTinNV.Controls.Add(this.txtCCCD);
			this.grpThongTinNV.Controls.Add(this.btnTim);
			this.grpThongTinNV.Location = new System.Drawing.Point(20, 90);
			this.grpThongTinNV.Name = "grpThongTinNV";
			this.grpThongTinNV.Size = new System.Drawing.Size(422, 94);
			this.grpThongTinNV.TabIndex = 2;
			this.grpThongTinNV.TabStop = false;
			this.grpThongTinNV.Text = "Thông tin nhân viên";
			// 
			// lblCCCD
			// 
			this.lblCCCD.Location = new System.Drawing.Point(6, 32);
			this.lblCCCD.Name = "lblCCCD";
			this.lblCCCD.Size = new System.Drawing.Size(88, 23);
			this.lblCCCD.TabIndex = 0;
			this.lblCCCD.Text = "CCCD/CMND";
			// 
			// txtCCCD
			// 
			this.txtCCCD.Location = new System.Drawing.Point(100, 32);
			this.txtCCCD.Name = "txtCCCD";
			this.txtCCCD.Size = new System.Drawing.Size(196, 22);
			this.txtCCCD.TabIndex = 1;
			// 
			// btnTim
			// 
			this.btnTim.Location = new System.Drawing.Point(327, 32);
			this.btnTim.Name = "btnTim";
			this.btnTim.Size = new System.Drawing.Size(75, 23);
			this.btnTim.TabIndex = 2;
			this.btnTim.Text = "Tìm";
			this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
			// 
			// grpThongTinXN
			// 
			this.grpThongTinXN.Controls.Add(this.lblHoTen);
			this.grpThongTinXN.Controls.Add(this.txtHoTen);
			this.grpThongTinXN.Controls.Add(this.lblSLXN);
			this.grpThongTinXN.Controls.Add(this.txtSLXN);
			this.grpThongTinXN.Controls.Add(this.lblKQ);
			this.grpThongTinXN.Controls.Add(this.radAmTinh);
			this.grpThongTinXN.Controls.Add(this.radDuongTinh);
			this.grpThongTinXN.Controls.Add(this.lblCongTy);
			this.grpThongTinXN.Controls.Add(this.cboCongTy);
			this.grpThongTinXN.Controls.Add(this.btnCapNhat);
			this.grpThongTinXN.Enabled = false;
			this.grpThongTinXN.Location = new System.Drawing.Point(20, 190);
			this.grpThongTinXN.Name = "grpThongTinXN";
			this.grpThongTinXN.Size = new System.Drawing.Size(422, 230);
			this.grpThongTinXN.TabIndex = 3;
			this.grpThongTinXN.TabStop = false;
			this.grpThongTinXN.Text = "Thông tin xét nghiệm";
			// 
			// lblHoTen
			// 
			this.lblHoTen.Location = new System.Drawing.Point(10, 30);
			this.lblHoTen.Name = "lblHoTen";
			this.lblHoTen.Size = new System.Drawing.Size(64, 23);
			this.lblHoTen.TabIndex = 0;
			this.lblHoTen.Text = "Họ tên";
			// 
			// txtHoTen
			// 
			this.txtHoTen.Location = new System.Drawing.Point(80, 27);
			this.txtHoTen.Name = "txtHoTen";
			this.txtHoTen.Size = new System.Drawing.Size(200, 22);
			this.txtHoTen.TabIndex = 1;
			// 
			// lblSLXN
			// 
			this.lblSLXN.Location = new System.Drawing.Point(10, 65);
			this.lblSLXN.Name = "lblSLXN";
			this.lblSLXN.Size = new System.Drawing.Size(64, 23);
			this.lblSLXN.TabIndex = 2;
			this.lblSLXN.Text = "SLXN";
			// 
			// txtSLXN
			// 
			this.txtSLXN.Location = new System.Drawing.Point(80, 62);
			this.txtSLXN.Name = "txtSLXN";
			this.txtSLXN.ReadOnly = true;
			this.txtSLXN.Size = new System.Drawing.Size(200, 22);
			this.txtSLXN.TabIndex = 3;
			// 
			// lblKQ
			// 
			this.lblKQ.Location = new System.Drawing.Point(10, 95);
			this.lblKQ.Name = "lblKQ";
			this.lblKQ.Size = new System.Drawing.Size(64, 23);
			this.lblKQ.TabIndex = 4;
			this.lblKQ.Text = "KQ";
			// 
			// radAmTinh
			// 
			this.radAmTinh.Location = new System.Drawing.Point(80, 95);
			this.radAmTinh.Name = "radAmTinh";
			this.radAmTinh.Size = new System.Drawing.Size(95, 24);
			this.radAmTinh.TabIndex = 5;
			this.radAmTinh.Text = "Âm Tính";
			// 
			// radDuongTinh
			// 
			this.radDuongTinh.Location = new System.Drawing.Point(176, 97);
			this.radDuongTinh.Name = "radDuongTinh";
			this.radDuongTinh.Size = new System.Drawing.Size(104, 24);
			this.radDuongTinh.TabIndex = 6;
			this.radDuongTinh.Text = "Dương Tính";
			// 
			// lblCongTy
			// 
			this.lblCongTy.Location = new System.Drawing.Point(10, 130);
			this.lblCongTy.Name = "lblCongTy";
			this.lblCongTy.Size = new System.Drawing.Size(64, 23);
			this.lblCongTy.TabIndex = 7;
			this.lblCongTy.Text = "Công Ty";
			// 
			// cboCongTy
			// 
			this.cboCongTy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboCongTy.Location = new System.Drawing.Point(80, 127);
			this.cboCongTy.Name = "cboCongTy";
			this.cboCongTy.Size = new System.Drawing.Size(200, 24);
			this.cboCongTy.TabIndex = 8;
			// 
			// btnCapNhat
			// 
			this.btnCapNhat.Location = new System.Drawing.Point(80, 170);
			this.btnCapNhat.Name = "btnCapNhat";
			this.btnCapNhat.Size = new System.Drawing.Size(75, 23);
			this.btnCapNhat.TabIndex = 9;
			this.btnCapNhat.Text = "Cập Nhật";
			this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
			// 
			// dgvNhanVien
			// 
			this.dgvNhanVien.ColumnHeadersHeight = 29;
			this.dgvNhanVien.Location = new System.Drawing.Point(461, 90);
			this.dgvNhanVien.Name = "dgvNhanVien";
			this.dgvNhanVien.ReadOnly = true;
			this.dgvNhanVien.RowHeadersWidth = 51;
			this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvNhanVien.Size = new System.Drawing.Size(620, 330);
			this.dgvNhanVien.TabIndex = 4;
			// 
			// FormMain
			// 
			this.ClientSize = new System.Drawing.Size(1109, 482);
			this.Controls.Add(this.menuStrip1);
			this.Controls.Add(this.lblTitle);
			this.Controls.Add(this.grpThongTinNV);
			this.Controls.Add(this.grpThongTinXN);
			this.Controls.Add(this.dgvNhanVien);
			this.MainMenuStrip = this.menuStrip1;
			this.Name = "FormMain";
			this.Text = "Quản lý xét nghiệm";
			this.Load += new System.EventHandler(this.FormMain_Load);
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			this.grpThongTinNV.ResumeLayout(false);
			this.grpThongTinNV.PerformLayout();
			this.grpThongTinXN.ResumeLayout(false);
			this.grpThongTinXN.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		private System.Windows.Forms.MenuStrip menuStrip1;
		private System.Windows.Forms.ToolStripMenuItem mnuChucNang;
		private System.Windows.Forms.ToolStripMenuItem mnuDuongTinh;
		private System.Windows.Forms.ToolStripMenuItem mnuCongTyYC;
		private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;

		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.GroupBox grpThongTinNV;
		private System.Windows.Forms.TextBox txtCCCD;
		private System.Windows.Forms.Button btnTim;
		private System.Windows.Forms.Label lblCCCD;

		private System.Windows.Forms.GroupBox grpThongTinXN;
		private System.Windows.Forms.TextBox txtHoTen;
		private System.Windows.Forms.TextBox txtSLXN;
		private System.Windows.Forms.RadioButton radAmTinh;
		private System.Windows.Forms.RadioButton radDuongTinh;
		private System.Windows.Forms.ComboBox cboCongTy;
		private System.Windows.Forms.Button btnCapNhat;
		private System.Windows.Forms.Label lblHoTen;
		private System.Windows.Forms.Label lblSLXN;
		private System.Windows.Forms.Label lblKQ;
		private System.Windows.Forms.Label lblCongTy;

		private System.Windows.Forms.DataGridView dgvNhanVien;
	}
}
