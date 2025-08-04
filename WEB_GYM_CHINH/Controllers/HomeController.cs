using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using WEB_GYM_CHINH.Models;

namespace WEB_GYM_CHINH.Controllers
{
    public class HomeController : Controller
    {
        DBWebGymEntities db = new DBWebGymEntities();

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

        public ActionResult TrangChu()
        {
            return View();
        }

        public ActionResult VeChungToi()
        {
            return View();
        }

        public ActionResult DkyGoiTap()
        {
            var goiTapList = db.GOITAPs.ToList();
            return View(goiTapList);
        }

        public ActionResult HTPhongTap()
        {
            return View();
        }
        /*
        public ActionResult LienHe()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LienHe(DanhGia model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.DanhGias.Add(model);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Cảm ơn bạn đã gửi thông tin liên hệ!";
                    return RedirectToAction("LienHe");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi gửi thông tin. Vui lòng thử lại.");
                }
            }
            return View(model);
        }
        */
        public ActionResult LienHe()
        {
            var danhGiaList = db.DanhGias.ToList();
            ViewBag.DanhGiaList = danhGiaList; // Truyền danh sách phản hồi sang view
            return View(new DanhGia());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LienHe(DanhGia model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.DanhGias.Add(model);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Cảm ơn bạn đã gửi thông tin liên hệ!";
                    return RedirectToAction("LienHe");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Có lỗi xảy ra khi gửi thông tin: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Lỗi khi lưu dữ liệu: {ex.Message}");
                }
            }
            var danhGiaList = db.DanhGias.ToList();
            ViewBag.DanhGiaList = danhGiaList; // Truyền lại danh sách nếu có lỗi
            return View(model);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}