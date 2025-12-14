using System.Linq;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        SachOnlineEntities db = new SachOnlineEntities();

        // TRANG CHÍNH
        public ActionResult Index()
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Login", "Home", new { area = "Admin" });

            return View();
        }

        // GET: /Admin/Home/Login
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Admin/Home/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(FormCollection f)
        {
            string sTenDN = f["UserName"];
            string sMatKhau = f["Password"];

            var ad = db.ADMINs.SingleOrDefault(n => n.TenDN == sTenDN && n.MatKhau == sMatKhau);
            if (ad != null)
            {
                Session["Admin"] = ad;
                return RedirectToAction("Index", "Home", new { area = "Admin" });
            }

            ViewBag.ThongBao = "❌ Tên đăng nhập hoặc mật khẩu không đúng";
            return View();
        }

        // ĐĂNG XUẤT
        public ActionResult LoginLogout()
        {
            Session["Admin"] = null;
            return RedirectToAction("Login", "Home", new { area = "Admin" });
        }
    }
}