using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WEB_GYM_CHINH.Models;

namespace WEB_GYM_CHINH.Controllers
{
    public class AdminController : Controller
    {
        DBWebGymEntities db = new DBWebGymEntities();
        // GET: Admin
        public ActionResult TrangAdmin()
        {
            
                ViewBag.Title = "Trang Admin";
                var danhGiaList = db.DanhGias.ToList();
                ViewBag.DanhGiaList = danhGiaList;
                return View();
            
           
        }
    }
}