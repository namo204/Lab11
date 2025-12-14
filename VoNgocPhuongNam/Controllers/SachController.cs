using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;
using PagedList;
using PagedList.Mvc;
namespace VoNgocPhuongNam.Controllers
{
    public class SachController : Controller
    {
        SachOnlineEntities data = new SachOnlineEntities();
        private List<SACH> LaySachMoi(int count)
        {
            return data.SACHes
                       .OrderByDescending(a => a.NgayCapNhat)   // Sắp xếp theo ngày cập nhật mới nhất
                       .Take(count)                            // Lấy số lượng quyển theo tham số
                       .ToList();                              // Convert sang List
        }
        // GET: Sach
        public ActionResult Index()
        {
            
            return View();
        }
        public ActionResult Sach()
        {
            var listSachMoi = LaySachMoi(6);
            ViewBag.Layout = "~/Views/Shared/_LayoutUser.cshtml";
            return View(listSachMoi);
        }
        public ActionResult ChuDePartial()
        {
            var listChuDe = from cd in data.CHUDEs select cd;
            return PartialView(listChuDe);
        }
        public ActionResult NXBPartial()
        {

            var listNXB = from nxb in data.NHAXUATBANs select nxb;
            return PartialView(listNXB);
        }

        public ActionResult SachTheoNXB(int id)
        {
            var kqNXB = (from s in data.SACHes
                         where s.MaNXB == id
                         select s).ToList();
            return View(kqNXB);
        }

        public ActionResult SachTheoChuDe(int id, int page = 1)
        {
            int size = 2;
            ViewBag.TenCD = data.CHUDEs.Where(cd => cd.MaCD == id).SingleOrDefault().TenChuDe;
            ViewBag.MaCD = id;
            var kq = data.SACHes.Where(s => s.MaCD == id).ToList();
            return View(kq.ToPagedList(page,size));
        }
        public ActionResult ChiTietSach(int id)
        {
            var sach = from s in data.SACHes
                       where s.MaSach == id
                       select s;
            return View(sach.Single());
        }


        [ChildActionOnly]
        public ActionResult NavPartial()
        {
            List<MENU> lst = data.MENUs.Where(m => m.ParentId == null)
                                       .OrderBy(m => m.OrderNumber).ToList();

            int[] a = new int[lst.Count];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                List<MENU> l = data.MENUs.Where(m => m.ParentId == id).ToList();
                int k = l.Count;
                a[i] = k;
            }

            ViewBag.lst = a;
            return PartialView(lst);
        }

        [ChildActionOnly]
        public ActionResult LoadChildMenu(int parentId)
        {
            List<MENU> lst = data.MENUs.Where(m => m.ParentId == parentId)
                                       .OrderBy(m => m.OrderNumber).ToList();

            int[] a = new int[lst.Count];
            for (int i = 0; i < lst.Count; i++)
            {
                int id = lst[i].Id;
                List<MENU> l = data.MENUs.Where(m => m.ParentId == id).ToList();
                int k = l.Count;
                a[i] = k;
            }

            ViewBag.lst = a;
            return PartialView("LoadChildMenu", lst);
        }


        public ActionResult SliderPartial()
        {
            return PartialView();
        }
        private List<SACH> LaySachBanNhieu(int count)
        {
            return data.SACHes
                       .OrderByDescending(s => s.SoLuongBan) // sắp xếp theo số lượng bán
                       .Take(count)
                       .ToList();
        }

        public ActionResult SachBanNhieuPartial()
        {
            var listSachBanNhieu = LaySachBanNhieu(6);
            return PartialView(listSachBanNhieu);
        }

        public ActionResult FooterPartial()
        {
            return PartialView();
        }

        public ActionResult TrangTin(string metatile)
        {
            var tt = (from t in data.TRANGTINs
                      where t.MetaTitle == metatile
                      select t).Single();
            return View(tt);
        }

    }
}