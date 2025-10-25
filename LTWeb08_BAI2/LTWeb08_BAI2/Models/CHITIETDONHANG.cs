namespace LTWeb08_BAI2.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CHITIETDONHANG")]
    public partial class CHITIETDONHANG
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(10)]
        public string MADONHANG { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(10)]
        public string MASACH { get; set; }

        public int? SOLUONG { get; set; }

        public double? DONGIA { get; set; }

        public virtual DONDATHANG DONDATHANG { get; set; }

        public virtual SACH SACH { get; set; }
    }
}
