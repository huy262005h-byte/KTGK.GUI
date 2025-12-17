public List<object> GetBaoCaoTheoCongTy(string maCty)
{
	using (Db db = new Db())
	{
		return db.NHANVIENs
				 .Where(nv => nv.MaCty == maCty)
				 .Select(nv => new
				 {
					 CCCD = nv.ID,
					 HoTen = nv.HoTen,
					 KetQua = nv.AmTinh ? "Âm Tính" : "Dương Tính"
				 })
				 .ToList<object>();
	}
}
