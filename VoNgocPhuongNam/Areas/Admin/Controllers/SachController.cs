using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class SachController : Controller
    {
        SachOnlineEntities db = new SachOnlineEntities();

        public ActionResult Index()
        {
            return View();
        }

        // ==============================================
        // 1) Lấy danh sách sách
        // ==============================================
        [HttpGet]
        public JsonResult DsSach()
        {
            var ds = db.SACHes
                .Select(s => new
                {
                    s.MaSach,
                    s.TenSach,
                    s.AnhBia,
                    s.GiaBan,
                    s.SoLuongBan,
                    NgayCapNhat = s.NgayCapNhat.ToString(),
                    TenCD = s.CHUDE.TenChuDe,
                    TenNXB = s.NHAXUATBAN.TenNXB
                }).ToList();

            return Json(new { code = 200, ds = ds }, JsonRequestBehavior.AllowGet);
        }

        // ==============================================
        // 2) Lấy chi tiết sách
        // ==============================================
        [HttpGet]
        public JsonResult GetById(int id)
        {
            var s = db.SACHes
                .Where(x => x.MaSach == id)
                .AsEnumerable()
                .Select(x => new
                {
                    x.MaSach,
                    x.TenSach,
                    x.MoTa,
                    NgayCapNhat = x.NgayCapNhat.HasValue
                        ? x.NgayCapNhat.Value.ToString("yyyy-MM-dd")
                        : "",
                    x.SoLuongBan,
                    x.GiaBan,
                    x.MaCD,
                    x.MaNXB,
                    x.AnhBia
                })
                .FirstOrDefault();

            return Json(new { code = 200, sach = s }, JsonRequestBehavior.AllowGet);
        }

        // ==============================================
        // 3) Tạo mới sách
        // ==============================================
        [HttpPost]
        public JsonResult Create(
            string tenSach,
            string moTa,
            int maCD,
            int maNXB,
            int soLuong,
            decimal giaBan,
            HttpPostedFileBase anhBia)
        {
            try
            {
                string fileName = "default.jpg";

                if (anhBia != null)
                {
                    fileName = Path.GetFileName(anhBia.FileName);
                    anhBia.SaveAs(Server.MapPath("~/Images/" + fileName));
                }

                SACH s = new SACH
                {
                    TenSach = tenSach,
                    MoTa = moTa,
                    MaCD = maCD,
                    MaNXB = maNXB,
                    SoLuongBan = soLuong,
                    GiaBan = giaBan,
                    NgayCapNhat = DateTime.Now,
                    AnhBia = fileName
                };

                db.SACHes.Add(s);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Thêm thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ==============================================
        // 4) Cập nhật sách
        // ==============================================
        [HttpPost]
        public JsonResult Update(
            int maSach,
            string tenSach,
            string moTa,
            int maCD,
            int maNXB,
            int soLuong,
            decimal giaBan,
            HttpPostedFileBase anhBia)
        {
            try
            {
                var s = db.SACHes.SingleOrDefault(x => x.MaSach == maSach);
                if (s == null)
                    return Json(new { code = 404, msg = "Không tìm thấy sách!" });

                if (anhBia != null)
                {
                    string fileName = Path.GetFileName(anhBia.FileName);
                    anhBia.SaveAs(Server.MapPath("~/Images/" + fileName));
                    s.AnhBia = fileName;
                }

                s.TenSach = tenSach;
                s.MoTa = moTa;
                s.MaCD = maCD;
                s.MaNXB = maNXB;
                s.SoLuongBan = soLuong;
                s.GiaBan = giaBan;
                s.NgayCapNhat = DateTime.Now;

                db.SaveChanges();

                return Json(new { code = 200, msg = "Cập nhật thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ==============================================
        // 5) Xóa sách
        // ==============================================
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var s = db.SACHes.SingleOrDefault(x => x.MaSach == id);

                db.SACHes.Remove(s);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Xóa thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ==============================================
        // 6) Lấy danh sách Chủ đề + NXB
        // ==============================================
        [HttpGet]
        public JsonResult LoadDropdown()
        {
            var cd = db.CHUDEs.Select(x => new { x.MaCD, Ten = x.TenChuDe }).ToList();
            var nxb = db.NHAXUATBANs.Select(x => new { x.MaNXB, Ten = x.TenNXB }).ToList();

            return Json(new { cd = cd, nxb = nxb }, JsonRequestBehavior.AllowGet);
        }
    }
}
