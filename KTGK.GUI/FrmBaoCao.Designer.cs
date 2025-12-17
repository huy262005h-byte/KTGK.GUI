namespace KTGK.GUI
{
	partial class FrmBaoCao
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
			this.lblTitle = new System.Windows.Forms.Label();
			this.lblCongTy = new System.Windows.Forms.Label();
			this.cboCongTy = new System.Windows.Forms.ComboBox();
			this.btnXem = new System.Windows.Forms.Button();
			this.dgvBaoCao = new System.Windows.Forms.DataGridView();

			// ===== TITLE =====
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
			this.lblTitle.Location = new System.Drawing.Point(150, 15);
			this.lblTitle.Text = "PHIẾU KẾT QUẢ XÉT NGHIỆM";

			// ===== LABEL CÔNG TY =====
			this.lblCongTy.AutoSize = true;
			this.lblCongTy.Location = new System.Drawing.Point(30, 60);
			this.lblCongTy.Text = "Công Ty:";

			// ===== COMBOBOX =====
			this.cboCongTy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboCongTy.Location = new System.Drawing.Point(100, 57);
			this.cboCongTy.Size = new System.Drawing.Size(280, 24);

			// ===== BUTTON XEM =====
			this.btnXem.Location = new System.Drawing.Point(400, 55);
			this.btnXem.Size = new System.Drawing.Size(75, 26);
			this.btnXem.Text = "Xem";
			this.btnXem.UseVisualStyleBackColor = true;
			this.btnXem.Click += new System.EventHandler(this.btnXem_Click);

			// ===== DATAGRIDVIEW =====
			this.dgvBaoCao.Location = new System.Drawing.Point(30, 100);
			this.dgvBaoCao.Size = new System.Drawing.Size(500, 240);
			this.dgvBaoCao.ReadOnly = true;
			this.dgvBaoCao.AutoSizeColumnsMode =
				System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvBaoCao.SelectionMode =
				System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

			// ===== FORM =====
			this.ClientSize = new System.Drawing.Size(580, 360);
			this.Controls.Add(this.lblTitle);
			this.Controls.Add(this.lblCongTy);
			this.Controls.Add(this.cboCongTy);
			this.Controls.Add(this.btnXem);
			this.Controls.Add(this.dgvBaoCao);
			this.Text = "Báo cáo xét nghiệm";

			// 🔥 DÒNG QUAN TRỌNG NHẤT (LOAD FORM)
			this.Load += new System.EventHandler(this.FrmBaoCao_Load);
		}

		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Label lblCongTy;
		private System.Windows.Forms.ComboBox cboCongTy;
		private System.Windows.Forms.Button btnXem;
		private System.Windows.Forms.DataGridView dgvBaoCao;
	}
}
