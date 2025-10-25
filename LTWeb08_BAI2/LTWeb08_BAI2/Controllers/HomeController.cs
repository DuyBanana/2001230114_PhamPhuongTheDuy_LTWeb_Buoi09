using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTWeb08_BAI2.Models;

namespace LTWeb08_BAI2.Controllers
{
    public class HomeController : Controller
    {
        // Khai báo DataContext (giả sử QL_TIEMSACH là DataContext hoặc DbContext)
        QL_TIEMSACH data = new QL_TIEMSACH();

        // ------------------------------------------------------------------------
        // CÁC ACTIONS CƠ BẢN
        // ------------------------------------------------------------------------
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult DMSach() // Danh sách Sách
        {
            List<SACH> dsSach = data.SACHes.ToList();
            return View(dsSach);
        }

        public ActionResult Chitietsach(string id)
        {
            // Lấy ra đối tượng sách theo mã
            SACH sach = data.SACHes.SingleOrDefault(n => n.MASACH == id);

            if (sach == null)
            {
                Response.StatusCode = 404;
                return View("Error"); // Trả về trang lỗi 404
            }

            return View(sach);
        }

        // ------------------------------------------------------------------------
        // THÊM SÁCH (CREATE)
        // ------------------------------------------------------------------------

        [HttpGet]
        public ActionResult ThemMoiSach()
        {
            // Chuẩn bị DropdownList cho Chủ đề và Nhà Xuất bản
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n => n.TENCHUDE), "MACD", "TENCHUDE");
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXB), "MANXB", "TENNXB");
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemMoiSach(SACH sach, HttpPostedFileBase fileupload)
        {
            // Chuẩn bị DropdownList để trả lại View nếu có lỗi
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n => n.TENCHUDE), "MACD", "TENCHUDE", sach.MACD);
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXB), "MANXB", "TENNXB", sach.MANXB);

            // 1. Kiểm tra file upload
            if (fileupload == null)
            {
                ViewBag.ThongBao = "Vui lòng chọn ảnh bìa!";
                // Thêm lỗi vào ModelState để hiển thị trong View (nếu dùng Html.ValidationMessageFor)
                ModelState.AddModelError("ANHBIA", "Ảnh bìa là bắt buộc.");
                return View(sach);
            }

            // 2. Kiểm tra Model State (Validate)
            if (ModelState.IsValid)
            {
                // Lưu tên file và đường dẫn
                var filename = Path.GetFileName(fileupload.FileName);
                var path = Path.Combine(Server.MapPath("~/Hinhsanpham/"), filename);

                // Kiểm tra hình ảnh có tồn tại chưa (tránh ghi đè)
                if (System.IO.File.Exists(path))
                {
                    ViewBag.ThongBao = "Hình ảnh đã tồn tại, vui lòng đổi tên file!";
                    return View(sach);
                }

                // Lưu hình ảnh vào đường dẫn
                fileupload.SaveAs(path);

                // Gán tên ảnh vào đối tượng sách
                sach.ANHBIA = filename;

                // Lưu vào CSDL
                data.InsertOnSubmit(sach);
                data.SubmitChanges();

                // Chuyển hướng về trang danh sách sách
                return RedirectToAction("DMSach");
            }
            // Nếu ModelState không hợp lệ, trả lại View với dữ liệu đã nhập
            return View(sach);
        }

        [HttpGet]
        public ActionResult Suasach(string id)
        {
            SACH sach = data.SACHes.SingleOrDefault(m => m.MASACH == id);

            if (sach == null)
            {
                Response.StatusCode = 404;
                return View("Error");
            }

            // Chuẩn bị DropdownList và chọn giá trị hiện tại
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n => n.TENCHUDE), "MACD", "TENCHUDE", sach.MACD);
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXB), "MANXB", "TENNXB", sach.MANXB);

            return View(sach);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Suasach(SACH sachDaSua, HttpPostedFileBase fileupload)
        {
            SACH sachGoc = data.SACHes.SingleOrDefault(n => n.MASACH == sachDaSua.MASACH);

            if (sachGoc == null)
            {
                Response.StatusCode = 404;
                return View("Error");
            }

            // Chuẩn bị DropdownList để trả lại View nếu có lỗi
            ViewBag.MACD = new SelectList(data.CHUDEs.ToList().OrderBy(n => n.TENCHUDE), "MACD", "TENCHUDE", sachDaSua.MACD);
            ViewBag.MANXB = new SelectList(data.NHAXUATBANs.ToList().OrderBy(n => n.TENNXB), "MANXB", "TENNXB", sachDaSua.MANXB);

            if (ModelState.IsValid)
            {
                // Xử lý file upload
                if (fileupload != null)
                {
                    var filename = Path.GetFileName(fileupload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Hinhsanpham/"), filename);

                    if (System.IO.File.Exists(path))
                    {
                        ViewBag.ThongBao = "Hình ảnh đã tồn tại, vui lòng chọn tên khác!";
                        return View(sachDaSua);
                    }
                    else
                    {
                        fileupload.SaveAs(path);
                        sachGoc.ANHBIA = filename; // Cập nhật tên ảnh mới
                    }
                }
                // Nếu fileupload == null, sachGoc.ANHBIA giữ nguyên giá trị cũ (chính là giá trị đã lưu trong CSDL)

                // Cập nhật các trường dữ liệu
                sachGoc.TENSACH = sachDaSua.TENSACH;
                sachGoc.GIABAN = sachDaSua.GIABAN;
                sachGoc.MOTA = sachDaSua.MOTA;
                sachGoc.NGAYCAPNHAT = sachDaSua.NGAYCAPNHAT;
                sachGoc.SOLUONGTON = sachDaSua.SOLUONGTON;
                sachGoc.MACD = sachDaSua.MACD;
                sachGoc.MANXB = sachDaSua.MANXB;

                data.SubmitChanges();

                return RedirectToAction("DMSach");
            }
            // Nếu ModelState không hợp lệ
            return View(sachDaSua);
        }

        // ------------------------------------------------------------------------
        // XÓA SÁCH (DELETE)
        // ------------------------------------------------------------------------

        [HttpGet]
        public ActionResult Xoasach(string id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n => n.MASACH == id);

            if (sach == null)
            {
                Response.StatusCode = 404;
                return View("Error");
            }

            return View(sach); // View này hiển thị thông tin để người dùng xác nhận xóa
        }

        [HttpPost, ActionName("XoaSach")]
        public ActionResult Xacnhanxoa(string id)
        {
            SACH sach = data.SACHes.SingleOrDefault(n => n.MASACH == id);

            if (sach == null)
            {
                Response.StatusCode = 404;
                return View("Error");
            }

            // Xóa sách khỏi DataContext
            data.DeleteOnSubmit(sach);
            data.SubmitChanges();

            // Chuyển hướng về trang danh sách
            return RedirectToAction("DMSach");
        }
    }
}