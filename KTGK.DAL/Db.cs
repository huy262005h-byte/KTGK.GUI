public class Db : DbContext
{
	public Db() : base("name=QLXetNghiem") { }

	public DbSet<NHANVIEN> NHANVIENs { get; set; }
	public DbSet<CONGTY> CONGTYs { get; set; }
}
