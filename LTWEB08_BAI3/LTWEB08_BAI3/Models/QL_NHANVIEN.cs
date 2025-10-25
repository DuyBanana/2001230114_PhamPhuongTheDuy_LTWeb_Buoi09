using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web.Caching;

namespace LTWEB08_BAI3.Models
{
    public partial class QL_NHANVIEN : DbContext
    {
        public QL_NHANVIEN()
            : base("name=QL_NHANVIEN")
        {
        }

        public virtual DbSet<TBL_DEPARMENT> TBL_DEPARMENTs { get; set; }
        public virtual DbSet<TBL_EMPLOYEE> TBL_EMPLOYEEs { get; set; }
        public void InsertOnSubmit(TBL_EMPLOYEE NV)
        {
            TBL_EMPLOYEEs.Add(NV);
        }
        public void UpdateOnSubmit(TBL_EMPLOYEE NV)
        {
            TBL_EMPLOYEEs.AddOrUpdate(NV);
        }
        public void DeleteOnSubmit(TBL_EMPLOYEE NV)
        {
            TBL_EMPLOYEEs.Remove(NV);
        }
        public void SubmitChanges()
        {
            SaveChanges();
        }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
