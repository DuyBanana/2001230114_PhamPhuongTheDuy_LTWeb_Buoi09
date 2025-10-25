namespace LTWEB08_BAI3.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TBL_EMPLOYEE
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        [StringLength(30)]
        public string NAMEEM { get; set; }

        [StringLength(10)]
        public string GENDER { get; set; }

        [StringLength(30)]
        public string CITY { get; set; }

        public int? DEPID { get; set; }

        public virtual TBL_DEPARMENT TBL_DEPARMENT { get; set; }
    }
}
