using System;
using System.Data;
using System.Windows.Forms;
using KTGK.BUS;

namespace KTGK.GUI
{
	public partial class FrmBaoCao : Form
	{
		BUS_NhanVien busNV = new BUS_NhanVien();
		BUS_CongTy busCT = new BUS_CongTy();

		public FrmBaoCao()
		{
			InitializeComponent();
		}

		// ===== LOAD FORM =====
		private void FrmBaoCao_Load(object sender, EventArgs e)
		{
			cboCongTy.DataSource = busCT.GetAll();
			cboCongTy.DisplayMember = "TenCty";
			cboCongTy.ValueMember = "MaCty";
		}

		// ===== BUTTON XEM =====
		private void btnXem_Click(object sender, EventArgs e)
		{
			if (cboCongTy.SelectedValue == null)
			{
				MessageBox.Show("Vui lòng chọn công ty");
				return;
			}

			string maCty = cboCongTy.SelectedValue.ToString();

			DataTable dt = busNV.GetAll();

			DataView dv = dt.DefaultView;
			dv.RowFilter = $"MaCty = '{maCty}'";

			DataTable result = new DataTable();
			result.Columns.Add("CCCD/CMND");
			result.Columns.Add("Họ và Tên");
			result.Columns.Add("Kết Quả");

			foreach (DataRowView r in dv)
			{
				bool amTinh = (bool)r["AmTinh"];
				string kq = amTinh ? "Âm Tính" : "Dương Tính";

				result.Rows.Add(
					r["ID"].ToString(),
					r["HoTen"].ToString(),
					kq
				);
			}

			dgvBaoCao.DataSource = result;

			if (result.Rows.Count == 0)
				MessageBox.Show("Công ty này chưa có dữ liệu xét nghiệm");
		}
	}
}
