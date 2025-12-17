using System.Collections.Generic;

public List<CONGTY> GetAll()
{
	using (Db db = new Db())
	{
		return db.CONGTYs.ToList();
	}
}
