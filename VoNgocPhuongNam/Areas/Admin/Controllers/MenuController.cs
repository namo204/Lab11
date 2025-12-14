using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class MenuController : Controller
    {
        // GET: Admin/Memu
        SachOnlineEntities data = new SachOnlineEntities();
        public ActionResult Index()
        {
            var listMenu = data.MENUs.Where(m => m.ParentId == null)
                                     .OrderBy(m => m.OrderNumber)
                                     .ToList();

            int[] a = new int[listMenu.Count()];
            for (int i = 0; i < listMenu.Count; i++)
            {
                int id = listMenu[i].Id;
                var l = data.MENUs.Where(m => m.ParentId == id);
                int k = l.Count();
                a[i] = k;
            }

            ViewBag.lst = a;

            List<CHUDE> cd = data.CHUDEs.ToList();
            ViewBag.Chude = cd;

            List<TRANGTIN> tt = data.TRANGTINs.ToList();
            ViewBag.TrangTin = tt;

            return View(listMenu);
        }

        [ChildActionOnly]
        public ActionResult ChildMenu(int parentId)
        {
            List<MENU> lst = new List<MENU>();
            lst = data.MENUs.Where(m => m.ParentId == parentId)
                             .OrderBy(m => m.OrderNumber)
                             .ToList();

            ViewBag.Count = lst.Count();
            int[] a = new int[lst.Count()];

            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                var l = data.MENUs.Where(m => m.ParentId == id);
                int k = l.Count();
                a[i] = k;
            }

            ViewBag.lst = a;
            return View("ChildMenu", lst);
        }

        [ChildActionOnly]
        public ActionResult ChildMenu1(int parentId)
        {
            List<MENU> lst = new List<MENU>();
            lst = data.MENUs.Where(m => m.ParentId == parentId)
                            .OrderBy(m => m.OrderNumber)
                            .ToList();

            ViewBag.Count = lst.Count();
            int[] a = new int[lst.Count()];

            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                var t = data.MENUs.Where(m => m.ParentId == id);
                int k = t.Count();
                a[i] = k;
            }

            ViewBag.lst = a;
            return PartialView("ChildMenu1", lst);
        }
        //[HttpGet]
        //public ActionResult AddMenu()
        //{
        //    return View();
        //}

        [HttpPost]
        public ActionResult AddMenu(FormCollection f)
        {
            if (!String.IsNullOrEmpty(f["ThemChuDe"]))
            {
                MENU m = new MENU();
                int maCD = int.Parse(f["MaCD"].ToString());
                var cd = data.CHUDEs.Where(c => c.MaCD == maCD).SingleOrDefault();
                m.MenuName = cd.TenChuDe;
                m.MenuLink = "sach-theo-chu-de/" + cd.MaCD;
                if (!String.IsNullOrEmpty(f["ParentID"]))
                {
                    m.ParentId = int.Parse(f["ParentID"]);
                }
                else
                {
                    m.ParentId = null;
                }

                m.OrderNumber = int.Parse(f["Number"]);
                List<MENU> l = null;
                if (m.ParentId == null)
                {
                    l = data.MENUs.Where(k => k.ParentId == m.ParentId && k.OrderNumber >= m.OrderNumber).ToList();
                }
                else
                {
                    l = data.MENUs.Where(k => k.ParentId == m.ParentId && k.OrderNumber >= m.OrderNumber).ToList();
                }
                for (int i = 0; i < l.Count; i++)
                {
                    l[i].OrderNumber++;
                }

                data.MENUs.Add(m);
                data.SaveChanges();
            }
            else if (!String.IsNullOrEmpty(f["ThemTrang"]))
            {
                MENU m = new MENU();
                int maTT = int.Parse(f["MaTT"].ToString());
                var tt = data.TRANGTINs.Where(t => t.MaTT == maTT).SingleOrDefault();
                m.MenuName = tt.TenTrang;
                m.MenuLink = tt.TenTrang;

                if (!String.IsNullOrEmpty(f["ParentID"]))
                {
                    m.ParentId = int.Parse(f["ParentID"]);
                }
                else
                {
                    m.ParentId = null;
                }

                m.OrderNumber = int.Parse(f["Number1"]);
                List<MENU> l = null;
                if (m.ParentId == null)
                {
                    l = data.MENUs.Where(k => k.ParentId == null && k.OrderNumber >= m.OrderNumber).ToList();
                }
                else
                {
                    l = data.MENUs.Where(k => k.ParentId == m.ParentId && k.OrderNumber >= m.OrderNumber).ToList();
                }
                for (int i = 0; i < l.Count; i++)
                {
                    l[i].OrderNumber++;
                }

                data.MENUs.Add(m);
                data.SaveChanges();
            }
            else if (!String.IsNullOrEmpty(f["ThemLink"]))
            {
                MENU m = new MENU();
                m.MenuName = f["TenMenu"];
                m.MenuLink = f["Link"];
                if (!String.IsNullOrEmpty(f["ParentID"]))
                {
                    m.ParentId = int.Parse(f["ParentID"]);
                }
                else
                {
                    m.ParentId = null;
                }

                m.OrderNumber = int.Parse(f["Number2"]);
                List<MENU> l = null;
                if (m.ParentId == null)
                {
                    l = data.MENUs.Where(k => k.ParentId == null && k.OrderNumber >= m.OrderNumber).ToList();
                }
                else
                {
                    l = data.MENUs.Where(k => k.ParentId == m.ParentId && k.OrderNumber >= m.OrderNumber).ToList();
                }
                for (int i = 0; i < l.Count; i++)
                {
                    l[i].OrderNumber++;
                }

                data.MENUs.Add(m);
                data.SaveChanges();
            }

            return Redirect("/Admin/Menu/Index");
        }

        // ======================
        // LẤY THÔNG TIN MENU (GET)
        // ======================
        [HttpGet]
        public JsonResult Update(int id)
        {
            try
            {
                var mn = data.MENUs
                    .Where(m => m.Id == id)
                    .Select(m => new
                    {
                        m.Id,
                        MenuName = m.MenuName,
                        MenuLink = m.MenuLink,
                        OrderNumber = m.OrderNumber
                    })
                    .SingleOrDefault();

                return Json(new { code = 200, mn = mn }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ======================
        // SỬA MENU (POST)
        // ======================
        [HttpPost]
        public JsonResult Update(int id, string MenuName, string MenuLink, int OrderNumber)
        {
            try
            {
                var menu = data.MENUs.SingleOrDefault(m => m.Id == id);
                if (menu == null)
                    return Json(new { code = 404, msg = "Không tìm thấy menu." });

                // Cập nhật thứ tự
                if (OrderNumber != menu.OrderNumber)
                {
                    var lst = data.MENUs
                        .Where(m => m.ParentId == menu.ParentId && m.Id != id)
                        .ToList();

                    foreach (var m in lst)
                    {
                        if (OrderNumber < menu.OrderNumber &&
                            m.OrderNumber >= OrderNumber && m.OrderNumber < menu.OrderNumber)
                            m.OrderNumber++;

                        if (OrderNumber > menu.OrderNumber &&
                            m.OrderNumber <= OrderNumber && m.OrderNumber > menu.OrderNumber)
                            m.OrderNumber--;
                    }
                }

                menu.MenuName = MenuName;
                menu.MenuLink = MenuLink;
                menu.OrderNumber = OrderNumber;

                data.SaveChanges();
                return Json(new { code = 200, msg = "Cập nhật menu thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ======================
        // XÓA MENU
        // ======================
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var menu = data.MENUs.SingleOrDefault(m => m.Id == id);
                if (menu == null)
                    return Json(new { code = 404, msg = "Menu không tồn tại." });

                bool hasChild = data.MENUs.Any(m => m.ParentId == id);
                if (hasChild)
                    return Json(new { code = 500, msg = "Còn menu con, không thể xóa." });

                var lst = data.MENUs
                    .Where(m => m.ParentId == menu.ParentId && m.OrderNumber > menu.OrderNumber)
                    .ToList();

                foreach (var m in lst)
                    m.OrderNumber--;

                data.MENUs.Remove(menu);
                data.SaveChanges();

                return Json(new { code = 200, msg = "Xóa menu thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }


    }




}