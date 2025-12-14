using System;
using System.Linq;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Areas.Admin.Controllers
{
    public class DonHangController : Controller
    {
        SachOnlineEntities db = new SachOnlineEntities();

        // =====================================
        // VIEW INDEX
        // =====================================
        public ActionResult Index()
        {
            return View();
        }

        // =====================================
        // LẤY DANH SÁCH ĐƠN HÀNG
        // =====================================
        [HttpGet]
        public JsonResult DsDonHang()
        {
            try
            {
                var ds = (from dh in db.DONDATHANGs
                          join kh in db.KHACHHANGs
                          on dh.MaKH equals kh.MaKH
                          select new
                          {
                              dh.MaDonHang,
                              TenKH = kh.HoTen,
                              dh.NgayDat,
                              dh.NgayGiao,
                              dh.TinhTrangGiaoHang
                          })
                          .AsEnumerable()   // 🔥 QUAN TRỌNG NHẤT
                          .Select(x => new
                          {
                              x.MaDonHang,
                              x.TenKH,
                              NgayDat = x.NgayDat.HasValue
                                  ? x.NgayDat.Value.ToString("dd/MM/yyyy")
                                  : "",
                              NgayGiao = x.NgayGiao.HasValue
                                  ? x.NgayGiao.Value.ToString("dd/MM/yyyy")
                                  : "",
                              x.TinhTrangGiaoHang
                          })
                          .ToList();

                return Json(new { code = 200, ds = ds }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        // =====================================
        // CHI TIẾT ĐƠN HÀNG
        // =====================================
        [HttpGet]
        public JsonResult ChiTiet(int id)
        {
            try
            {
                var ct = db.CHITIETDATHANGs
                    .Where(x => x.MaDonHang == id)
                    .Select(x => new
                    {
                        TenSach = x.SACH.TenSach,
                        x.SoLuong,
                        DonGia = x.DonGia,
                        ThanhTien = x.SoLuong * x.DonGia
                    })
                    .ToList();

                return Json(new { code = 200, ct = ct }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // =====================================
        // XÓA ĐƠN HÀNG
        // =====================================
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var dh = db.DONDATHANGs.SingleOrDefault(x => x.MaDonHang == id);
                if (dh == null)
                    return Json(new { code = 404, msg = "Không tìm thấy đơn hàng!" });

                // ❗ XÓA CHI TIẾT TRƯỚC
                var ct = db.CHITIETDATHANGs.Where(x => x.MaDonHang == id).ToList();
                db.CHITIETDATHANGs.RemoveRange(ct);

                db.DONDATHANGs.Remove(dh);
                db.SaveChanges();

                return Json(new { code = 200, msg = "Xóa đơn hàng thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 500, msg = ex.Message });
            }
        }
    }
}
