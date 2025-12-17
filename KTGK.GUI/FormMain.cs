using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using KTGK.BUS;

namespace KTGK.GUI
{
	public partial class FormMain : Form
	{
		BUS_NhanVien busNV = new BUS_NhanVien();
		BUS_CongTy busCT = new BUS_CongTy();

		public FormMain()
		{
			InitializeComponent();
		}

		// 1. LOAD FORM
		private void FormMain_Load(object sender, EventArgs e)
		{
			grpThongTinXN.Enabled = false;

			DataTable dt = busNV.GetAll();

			// Tạo cột KẾT QUẢ
			dt.Columns.Add("KetQua", typeof(string));

			foreach (DataRow r in dt.Rows)
			{
				bool amTinh = (bool)r["AmTinh"];
				r["KetQua"] = amTinh ? "Âm Tính" : "+";
			}

			dgvNhanVien.DataSource = dt;

			// Đặt tiêu đề cột
			dgvNhanVien.Columns["ID"].HeaderText = "CMND/CCCD";
			dgvNhanVien.Columns["HoTen"].HeaderText = "Họ và Tên";
			dgvNhanVien.Columns["SoLanXN"].HeaderText = "Số lần XN";
			dgvNhanVien.Columns["KetQua"].HeaderText = "Kết quả";


			dgvNhanVien.Columns["AmTinh"].Visible = false;

			cboCongTy.DataSource = busCT.GetAll();
			cboCongTy.DisplayMember = "TenCty";
			cboCongTy.ValueMember = "MaCty";
		}


		// 2. NÚT TÌM
		private void btnTim_Click(object sender, EventArgs e)
		{
			string id = txtCCCD.Text.Trim();

			// 2.0: Chưa nhập gì
			if (string.IsNullOrEmpty(id))
			{
				MessageBox.Show("Vui lòng nhập CCCD hoặc CMND");
				return;
			}

			// 2.2: Phải là ký tự số [0-9]
			foreach (char c in id)
			{
				if (!char.IsDigit(c))
				{
					MessageBox.Show("ID chỉ là các kí tự số");
					return;
				}
			}

			// 2.1: Độ dài phải là 9 hoặc 12
			if (id.Length != 9 && id.Length != 12)
			{
				MessageBox.Show("Vui lòng nhập CCCD hoặc CMND");
				return;
			}

			DataRow r = busNV.GetByID(id);
			grpThongTinXN.Enabled = true;

			if (r == null)
			{
				txtHoTen.Clear();
				txtSLXN.Text = "1";
				radAmTinh.Checked = true;
				cboCongTy.SelectedIndex = 0;
			}
			else
			{
				txtHoTen.Text = r["HoTen"].ToString();
				txtSLXN.Text = (Convert.ToInt32(r["SoLanXN"]) + 1).ToString();
				radAmTinh.Checked = (bool)r["AmTinh"];
				radDuongTinh.Checked = !(bool)r["AmTinh"];
				cboCongTy.SelectedValue = r["MaCty"];
			}
		}


		// 3. CẬP NHẬT
		private void btnCapNhat_Click(object sender, EventArgs e)
		{
			string id = txtCCCD.Text.Trim();
			bool amTinh = radAmTinh.Checked;

			DataRow r = busNV.GetByID(id);

			if (r == null)
			{
				busNV.Insert(id, txtHoTen.Text, 1, amTinh, cboCongTy.SelectedValue.ToString());
				MessageBox.Show("Thêm mới thành công!");
			}
			else
			{
				busNV.Update(id, txtHoTen.Text, int.Parse(txtSLXN.Text),
							 amTinh, cboCongTy.SelectedValue.ToString());
				MessageBox.Show("Cập nhật thành công!");
			}

			// Reload grid
			dgvNhanVien.DataSource = busNV.GetAll();

			ResetForm();
		}

		private void ResetForm()
		{
			grpThongTinXN.Enabled = false;

			txtCCCD.Clear();
			txtHoTen.Clear();
			txtSLXN.Clear();

			radAmTinh.Checked = false;
			radDuongTinh.Checked = false;

			if (cboCongTy.Items.Count > 0)
				cboCongTy.SelectedIndex = 0;
		}



		// 4. MENU F1
		private void mnuDuongTinh_Click(object sender, EventArgs e)
		{
			dgvNhanVien.DataSource = busNV.GetDuongTinh();
		}

		// 5. MENU F2
		private void mnuCongTyYC_Click(object sender, EventArgs e)
		{
			DataTable dt = busCT.GetCongTyTestDuYC();
			string msg = "Các Công Ty đã test đủ Y/C:\n";
			int i = 1;

			foreach (DataRow r in dt.Rows)
				msg += i++ + ". " + r["TenCty"] + "\n";

			MessageBox.Show(msg);
		}

		private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dgvNhanVien.Columns[e.ColumnIndex].Name == "AmTinh")
			{
				bool amTinh = (bool)e.Value;
				e.Value = amTinh ? "Âm Tính" : "+";
			}
		}

		private void mnuBaoCao_Click(object sender, EventArgs e)
		{
			FrmBaoCao f = new FrmBaoCao();
			f.ShowDialog();
		}



	}
}
