using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTWEB08_BAI3.Models;
using System.Data.Entity;
namespace LTWEB08_BAI3.Controllers
{
    public class HomeController : Controller
    {
        QL_NHANVIEN DATA= new QL_NHANVIEN();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult DSNhanVien() 
        {
            
            var list = DATA.TBL_EMPLOYEEs
                           .Include(nv => nv.TBL_DEPARMENT)
                           .OrderBy(nv => nv.NAMEEM)
                           .ToList();

            ViewBag.TieuDeTrang = "Danh sách Toàn bộ Nhân viên";
            return View(list); 
        }
        [HttpGet]
        public ActionResult ThemMoiNhanVien()
        {
            ViewBag.IDDep = new SelectList(DATA.TBL_DEPARMENTs.ToList().OrderBy(n => n.NAMED), "Deptid", "NameDept");

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemMoiNhanVien(TBL_EMPLOYEE emp)
        {
            if (ModelState.IsValid)
            {
                DATA.TBL_EMPLOYEEs.Add(emp);
                DATA.SaveChanges();
                return RedirectToAction("DSNhanVien");
            }
            // Nếu lỗi thì render lại view
            ViewBag.IDDep = new SelectList(DATA.TBL_DEPARMENTs.ToList().OrderBy(n => n.NAMED), "Deptid", "NameDept", emp.DEPID);
            return View(emp);
        }


        [HttpPost]
        public ActionResult Create(TBL_EMPLOYEE ltin)
        {
            DATA.InsertOnSubmit(ltin);
            DATA.SubmitChanges();
            return RedirectToAction("Index");
        }
        public ActionResult ChitietNhanVien(int id)
        {
            // Lấy ra đối tượng sách theo mã
            TBL_EMPLOYEE nv = DATA.TBL_EMPLOYEEs.SingleOrDefault(n => n.ID == id);

            if (nv == null)
            {
                Response.StatusCode = 404;
                return View("Error"); // Trả về trang lỗi 404
            }

            return View(nv);
        }
        public ActionResult Edit(int id)
        {
            var EM = DATA.TBL_EMPLOYEEs.First(m => m.ID == id);
            return View(EM);
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            var NhanVien = DATA.TBL_EMPLOYEEs.First(m => m.ID == id);
            var TenNhanVien = collection["NAMEEM"];
            var GioiTinh = collection["GENDER"];
            var NoiO = collection["CITY"];
            var MaKhoa = int.Parse(collection["DEPID"]);

            NhanVien.ID = id;
            NhanVien.NAMEEM = TenNhanVien;
            NhanVien.GENDER = GioiTinh;
            NhanVien.CITY= NoiO;
            NhanVien.DEPID = MaKhoa;

            //UpdateModel(Ltin);
            DATA.UpdateOnSubmit(NhanVien);
            DATA.SubmitChanges();
            return RedirectToAction("Index");
        }

       
        public ActionResult Delete(int id)
        {
            var D_tin = DATA.TBL_EMPLOYEEs.First(m => m.ID == id);
            DATA.DeleteOnSubmit(D_tin);
            DATA.SubmitChanges();
            return RedirectToAction("Index");
        }

        [ChildActionOnly]
        public PartialViewResult DanhSachPhongBan()
        {
            var dsPhongBan = DATA.TBL_DEPARMENTs.ToList().OrderBy(n => n.NAMED);
            // Trả về Partial View chứa các thẻ <li>
            return PartialView("_DanhSachPhongBan", dsPhongBan);
        }

        // ACTION 2: Xử lý khi người dùng click vào tên khoa
        public ActionResult NhanVienTheoPhongBan(int id)
        {
            // Lấy tên khoa để hiển thị tiêu đề
            var khoa = DATA.TBL_DEPARMENTs.SingleOrDefault(k => k.DEPID == id);
            if (khoa != null)
            {
                ViewBag.TieuDeTrang = "Danh sách Nhân viên Khoa " + khoa.NAMED;
            }
            else
            {
                return HttpNotFound();
            }

            // Lọc danh sách nhân viên theo DEPID (id) và tải kèm TBL_DEPARMENT
            var dsNhanVien = DATA.TBL_EMPLOYEEs
                                 .Include(nv => nv.TBL_DEPARMENT)
                                 .Where(nv => nv.DEPID == id)
                                 .ToList();

            // Tái sử dụng View DSNhanVien.cshtml để hiển thị kết quả
            return View("DSNhanVien", dsNhanVien);
        }
    }
}