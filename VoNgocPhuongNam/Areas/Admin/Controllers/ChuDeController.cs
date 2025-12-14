using System;
using System.Linq;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class ChuDeController : Controller
    {
        SachOnlineEntities db = new SachOnlineEntities();

        // --------------------------------------------
        // VIEW INDEX
        // --------------------------------------------
        public ActionResult Index()
        {
            return View();
        }

        // --------------------------------------------
        // LẤY DANH SÁCH CHỦ ĐỀ (JSON)
        // --------------------------------------------
        [HttpGet]
        public JsonResult DsChuDe()
        {
            try
            {
                var dsCD = db.CHUDEs.Select(x => new
                {
                    x.MaCD,
                    TenCD = x.TenChuDe
                }).ToList();

                return Json(new { code = 200, dsCD = dsCD }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // --------------------------------------------
        // LẤY CHI TIẾT 1 CHỦ ĐỀ
        // --------------------------------------------
        [HttpGet]
        public JsonResult GetById(int id)
        {
            try
            {
                var cd = db.CHUDEs.Where(x => x.MaCD == id)
                                  .Select(x => new
                                  {
                                      x.MaCD,
                                      TenCD = x.TenChuDe
                                  }).FirstOrDefault();

                return Json(new { code = 200, cd = cd }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // --------------------------------------------
        // TẠO MỚI
        // --------------------------------------------
        [HttpPost]
        public JsonResult Create(string tenChuDe)
        {
            try
            {
                var cd = new CHUDE();
                cd.TenChuDe = tenChuDe;

                db.CHUDEs.Add(cd);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Thêm thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // --------------------------------------------
        // CẬP NHẬT
        // --------------------------------------------
        [HttpPost]
        public JsonResult Update(int id, string tenChuDe)
        {
            try
            {
                var cd = db.CHUDEs.SingleOrDefault(x => x.MaCD == id);
                if (cd == null)
                    return Json(new { code = 404, msg = "Không tìm thấy chủ đề!" });

                cd.TenChuDe = tenChuDe;
                db.SaveChanges();

                return Json(new { code = 200, msg = "Cập nhật thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // --------------------------------------------
        // XÓA
        // --------------------------------------------
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var cd = db.CHUDEs.SingleOrDefault(x => x.MaCD == id);
                if (cd == null)
                    return Json(new { code = 404, msg = "Không tìm thấy chủ đề!" });

                db.CHUDEs.Remove(cd);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Xóa thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }
    }
}
