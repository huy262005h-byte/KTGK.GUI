namespace KTGK.DAL
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CONGTY")]
    public partial class DAL_CongTy
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public DAL_CongTy()
        {
            NHANVIENs = new HashSet<DAL_NhanVien>();
        }

        [Key]
        [StringLength(6)]
        public string MaCty { get; set; }

        [Required]
        [StringLength(100)]
        public string TenCty { get; set; }

        public int SLNV { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<DAL_NhanVien> NHANVIENs { get; set; }
    }
}
