namespace LTWeb08_BAI2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("VIETSACH")]
    public partial class VIETSACH
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(10)]
        public string MATG { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string MASACH { get; set; }

        [StringLength(30)]
        public string VAITRO { get; set; }

        [StringLength(30)]
        public string VITRI { get; set; }

        public virtual SACH SACH { get; set; }

        public virtual TACGIA TACGIA { get; set; }
    }
}
