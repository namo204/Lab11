using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace VoNgocPhuongNam
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // ================= TRANG CHỦ =================
            routes.MapRoute(
                name: "TrangChu",
                url: "",
                defaults: new { controller = "Sach", action = "Sach" },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );

            // ================= SÁCH THEO NXB =================
            routes.MapRoute(
                name: "SachTheoNXB",
                url: "sach-theo-nxb-{MaNXB}",
                defaults: new { controller = "Sach", action = "SachTheoNXB" },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );

            // ================= SÁCH THEO CHỦ ĐỀ =================
            routes.MapRoute(
                name: "SachTheoChuDe",
                url: "sach-theo-chu-de-{MaCD}",
                defaults: new { controller = "Sach", action = "SachTheoChuDe" },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );

            // ================= CHI TIẾT SÁCH =================
            routes.MapRoute(
                name: "ChiTietSach",
                url: "chi-tiet-sach-{MaSach}",
                defaults: new { controller = "Sach", action = "ChiTietSach" },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );

            // ================= ĐĂNG KÝ =================
            routes.MapRoute(
                name: "DangKy",
                url: "dang-ky",
                defaults: new { controller = "User", action = "DangKy" },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );

            // ================= ĐĂNG NHẬP =================
            routes.MapRoute(
                name: "DangNhap",
                url: "dang-nhap",
                defaults: new { controller = "User", action = "DangNhap" },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );

            // ================= ROUTE MẶC ĐỊNH =================
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Sach", action = "Sach", id = UrlParameter.Optional },
                namespaces: new[] { "VoNgocPhuongNam.Controllers" }
            );
        }

    }
}
