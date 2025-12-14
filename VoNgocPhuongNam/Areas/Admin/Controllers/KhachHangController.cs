using System;
using System.Linq;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class KhachHangController : Controller
    {
        SachOnlineEntities db = new SachOnlineEntities();

        // ===============================
        // 1) TRANG CHÍNH
        // ===============================
        public ActionResult Index()
        {
            return View();
        }

        // ===============================
        // 2) LẤY DANH SÁCH KHÁCH HÀNG (JSON)
        // ===============================
        [HttpGet]
        public JsonResult DsKhachHang()
        {
            try
            {
                var ds = db.KHACHHANGs
                    .ToList()
                    .Select(x => new
                    {
                        x.MaKH,
                        x.HoTen,
                        x.TaiKhoan,
                        x.MatKhau,
                        x.Email,
                        x.DiaChi,
                        x.DienThoai,
                        NgaySinh = x.NgaySinh?.ToString("yyyy-MM-dd")
                    });

                return Json(new { code = 200, ds = ds }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // 3) LẤY THEO ID (JSON)
        // ===============================
        [HttpGet]
        public JsonResult GetById(int id)
        {
            try
            {
                var kh = db.KHACHHANGs.Where(x => x.MaKH == id)
                    .AsEnumerable()
                    .Select(x => new
                    {
                        x.MaKH,
                        x.HoTen,
                        x.TaiKhoan,
                        x.MatKhau,
                        x.Email,
                        x.DiaChi,
                        x.DienThoai,
                        NgaySinh = x.NgaySinh?.ToString("yyyy-MM-dd")
                    }).FirstOrDefault();

                return Json(new { code = 200, kh = kh }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ===============================
        // 4) THÊM MỚI KHÁCH HÀNG
        // ===============================
        [HttpPost]
        public JsonResult Create(KHACHHANG kh)
        {
            try
            {
                db.KHACHHANGs.Add(kh);
                db.SaveChanges();
                return Json(new { code = 200, msg = "Thêm thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ===============================
        // 5) CẬP NHẬT
        // ===============================
        [HttpPost]
        public JsonResult Update(KHACHHANG kh)
        {
            try
            {
                var old = db.KHACHHANGs.SingleOrDefault(x => x.MaKH == kh.MaKH);
                if (old == null)
                    return Json(new { code = 404, msg = "Không tìm thấy khách hàng" });

                old.HoTen = kh.HoTen;
                old.TaiKhoan = kh.TaiKhoan;
                old.MatKhau = kh.MatKhau;
                old.Email = kh.Email;
                old.DiaChi = kh.DiaChi;
                old.DienThoai = kh.DienThoai;
                old.NgaySinh = kh.NgaySinh;

                db.SaveChanges();

                return Json(new { code = 200, msg = "Cập nhật thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }

        // ===============================
        // 6) XÓA
        // ===============================
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var kh = db.KHACHHANGs.SingleOrDefault(x => x.MaKH == id);
                if (kh == null)
                    return Json(new { code = 404, msg = "Không tìm thấy khách hàng" });

                db.KHACHHANGs.Remove(kh);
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
