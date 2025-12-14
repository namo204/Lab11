using System;
using System.Linq;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class NhaXuatBanController : Controller
    {
        SachOnlineEntities db = new SachOnlineEntities();

        public ActionResult Index()
        {
            return View();
        }

        // LẤY DANH SÁCH
        [HttpGet]
        public JsonResult DsNXB()
        {
            var ds = db.NHAXUATBANs.Select(x => new {
                x.MaNXB,
                TenNXB = x.TenNXB,
                DiaChi = x.DiaChi
            }).ToList();

            return Json(new { code = 200, ds = ds }, JsonRequestBehavior.AllowGet);
        }

        // LẤY CHI TIẾT
        [HttpGet]
        public JsonResult GetById(int id)
        {
            var nxb = db.NHAXUATBANs.Where(x => x.MaNXB == id)
                        .Select(x => new {
                            x.MaNXB,
                            x.TenNXB,
                            x.DiaChi
                        }).FirstOrDefault();

            return Json(new { code = 200, nxb = nxb }, JsonRequestBehavior.AllowGet);
        }

        // THÊM
        [HttpPost]
        public JsonResult Create(string ten, string diachi)
        {
            try
            {
                NHAXUATBAN nxb = new NHAXUATBAN();
                nxb.TenNXB = ten;
                nxb.DiaChi = diachi;

                db.NHAXUATBANs.Add(nxb);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Thêm thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // SỬA
        [HttpPost]
        public JsonResult Update(int id, string ten, string diachi)
        {
            try
            {
                var nxb = db.NHAXUATBANs.SingleOrDefault(x => x.MaNXB == id);
                if (nxb == null)
                    return Json(new { code = 404, msg = "Không tìm thấy!" });

                nxb.TenNXB = ten;
                nxb.DiaChi = diachi;
                db.SaveChanges();

                return Json(new { code = 200, msg = "Cập nhật thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // XÓA
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var nxb = db.NHAXUATBANs.SingleOrDefault(x => x.MaNXB == id);
                db.NHAXUATBANs.Remove(nxb);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }
    }
}
