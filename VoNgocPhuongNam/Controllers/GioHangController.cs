using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Mvc;
using VoNgocPhuongNam.Models;

namespace VoNgocPhuongNam.Controllers
{
    public class GioHangController : Controller
    {
        SachOnlineEntities db = new SachOnlineEntities();

        // ✅ Lấy giỏ hàng hiện tại trong session
        public List<GioHang> LayGioHang()
        {
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang == null)
            {
                lstGioHang = new List<GioHang>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }

        // ✅ Thêm sản phẩm vào giỏ
        public ActionResult ThemGioHang(int id, string url)
        {
            List<GioHang> lstCart = LayGioHang();

            GioHang sp = lstCart.Find(n => n.iMaSach == id);
            if (sp == null)
            {
                sp = new GioHang(id);
                lstCart.Add(sp);
            }
            else
            {
                sp.iSoLuong++;
            }

            // 🔹 Cập nhật lại session để lưu giỏ hàng
            Session["GioHang"] = lstCart;

            return Redirect(url);
        }

        // ✅ Tính tổng số lượng
        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang != null)
            {
                iTongSoLuong = lstGioHang.Sum(n => n.iSoLuong);
            }
            return iTongSoLuong;
        }

        // ✅ Tính tổng tiền
        private double TongTien()
        {
            double dTongTien = 0;
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang != null)
            {
                dTongTien = lstGioHang.Sum(n => n.dThanhTien);
            }
            return dTongTien;
        }

        // ✅ Hiển thị giỏ hàng
        public ActionResult GioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();

            return View(lstGioHang);
        }

        //Tạo partial view để hiển thị thông tin giỏ hàng
        public ActionResult GioHangPartial()
        {
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return PartialView();
        }

        // Xóa sản phẩm khỏi giỏ hàng
        public ActionResult XoaSPKhoiGioHang(int iMaSach)
        {
            List<GioHang> lstGioHang = LayGioHang();
            // Kiểm tra sách đã có trong Session["GioHang"]
            GioHang sp = lstGioHang.SingleOrDefault(n => n.iMaSach == iMaSach);
            // Xóa sản phẩm khỏi giỏ hàng
            if (sp != null)
            {
                lstGioHang.RemoveAll(n => n.iMaSach == iMaSach);
                if (lstGioHang.Count == 0)
                {
                    return RedirectToAction("Sach", "Sach");
                }
            }
            return RedirectToAction("GioHang");
        }

        // Cập nhật giỏ hàng
        public ActionResult CapNhatGioHang(int iMaSach, FormCollection f)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sp = lstGioHang.SingleOrDefault(n => n.iMaSach == iMaSach);
            // Nếu tồn tại thì cho sửa số lượng
            if (sp != null)
            {
                sp.iSoLuong = int.Parse(f["txtSoLuong"].ToString());
            }
            return RedirectToAction("GioHang");
        }

        // Xóa giỏ hàng
        public ActionResult XoaGioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            lstGioHang.Clear();
            return RedirectToAction("Sach", "Sach");
        }
        [HttpGet]
        public ActionResult DatHang()
        {
            // Kiểm tra đăng nhập
            if (Session["TaiKhoan"] == null || Session["TaiKhoan"].ToString() == "")
            {
                return RedirectToAction("DangNhap", "User");
            }

            // Kiểm tra có hàng trong giỏ chưa
            if (Session["GioHang"] == null)
            {
                return RedirectToAction("Sach", "Sach");
            }

            // Lấy giỏ hàng từ Session
            List<GioHang> lstGioHang = LayGioHang();

            // Truyền dữ liệu sang ViewBag
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();

            // ✅ Truyền Model sang View (bắt buộc)
            return View(lstGioHang);
        }


        
        [HttpPost]
        public ActionResult DatHang(FormCollection f)
        {
            List<GioHang> lstCart = LayGioHang();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            string strThanhToan = f["thanhtoan"];
            switch (strThanhToan)
            {
                case "vivnpay":
                    // Xử lý thanh toán qua VNPay
                    return RedirectToAction("PaymentVNPay", "GioHang", new { ngayGiao = f["NgayGiao"] });
                case "momo":
                    // Xử lý thanh toán qua MoMo
                    return RedirectToAction("PaymentMomo", "GioHang");
                case "nhanhang":
                    // Xử lý thanh toán khi nhận hàng
                    LuuDonHang(f["NgayGiao"], false);
                    return RedirectToAction("XacNhanDonHang", "GioHang");
                default:
                    // Xử lý cho trường hợp không hợp lệ
                    break;
            }

            return View(lstCart);
        }
        private void LuuDonHang(string NgayGiao, Boolean daThanhToan)
        {
            // Kiểm tra nếu Session["TaiKhoan"] chưa được khởi tạo
            KHACHHANG kh = (KHACHHANG)Session["TaiKhoan"];
            if (kh == null)
            {
                throw new Exception("Người dùng chưa đăng nhập.");
            }

            // Lấy giỏ hàng
            List<GioHang> lstCart = LayGioHang();
            if (lstCart == null || !lstCart.Any())
            {
                throw new Exception("Giỏ hàng trống.");
            }

            // Tạo đối tượng đơn đặt hàng
            DONDATHANG ddh = new DONDATHANG
            {
                MaKH = kh.MaKH,
                NgayDat = DateTime.Now,
                TinhTrangGiaoHang = 1,
                DaThanhToan = daThanhToan
            };

            // Xử lý NgayGiao
            if (string.IsNullOrEmpty(NgayGiao))
            {
                throw new ArgumentException("Ngày giao không được để trống.");
            }

            // Sử dụng DateTime.TryParseExact để kiểm tra và chuyển đổi NgayGiao
            DateTime parsedNgayGiao;
            if (!DateTime.TryParseExact(NgayGiao, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedNgayGiao))
            {
                throw new FormatException("Ngày giao không đúng định dạng yyyy-MM-dd.");
            }

            ddh.NgayGiao = parsedNgayGiao;

            // Lưu đơn đặt hàng
            db.DONDATHANGs.Add(ddh);
            db.SaveChanges();

            // Thêm chi tiết đơn hàng
            foreach (var item in lstCart)
            {
                CHITIETDATHANG ctdh = new CHITIETDATHANG
                {
                    MaDonHang = ddh.MaDonHang,
                    MaSach = item.iMaSach,
                    SoLuong = item.iSoLuong,
                    DonGia = (decimal)item.dDonGia
                };
                db.CHITIETDATHANGs.Add(ctdh);
            }
            db.SaveChanges();

            // Gửi email xác nhận đơn hàng
            SendOrderConfirmationEmail(kh, ddh, lstCart);

            // Xóa giỏ hàng khỏi session
            Session["GioHang"] = null;
        }

        public void SendOrderConfirmationEmail(KHACHHANG kh, DONDATHANG ddh, List<GioHang> lstGioHang)
        {
            // Cấu hình thông tin gmail
            var mail = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential("trantrongmanhvpbq@gmail.com", "kebt gdlf zfef pxuh"),
                EnableSsl = true
            };

            // Tạo nội dung chi tiết đơn hàng
            var orderDetails = new StringBuilder();

            // Khung bao quanh toàn bộ nội dung email
            orderDetails.Append("<div style='font-family: Arial, sans-serif; padding: 20px; max-width: 600px; margin: 0 auto; border: 2px solid #ddd; box-shadow: 0px 0px 15px rgba(0,0,0,0.1);'>");

            // Header với logo và thông tin cửa hàng
            orderDetails.Append("<div style='background-color: #007bff; padding: 20px; border-bottom: 1px solid #ddd; text-align: center;'>");
            orderDetails.Append("<h1 style='color: white;'>Xác Nhận Đơn Hàng</h1>");
            orderDetails.Append("<p style='color: #f8f9fa;'>Cảm ơn bạn đã mua sắm tại <b>Hệ thống bán sách online của Trần Trọng Mạnh</b>!</p>");
            orderDetails.Append("</div>");

            // Thông tin đơn hàng
            orderDetails.AppendFormat("<h2 style='color: #333; margin-top: 20px;'>Thông tin đơn hàng #{0}</h2>", ddh.MaDonHang);
            orderDetails.AppendFormat("<p><b>Ngày đặt hàng:</b> {0:dd/MM/yyyy}</p>", ddh.NgayDat);
            orderDetails.AppendFormat("<p><b>Ngày giao hàng dự kiến:</b> {0:dd/MM/yyyy}</p>", ddh.NgayGiao);

            // Bảng chi tiết đơn hàng
            orderDetails.Append("<table style='width: 100%; border-collapse: collapse; margin-top: 20px;'>");
            orderDetails.Append("<thead><tr style='background-color: #f1f1f1; text-align: center;'><th style='padding: 10px; border: 1px solid #ddd;'>Tên sách</th><th style='padding: 10px; border: 1px solid #ddd;'>Số lượng</th><th style='padding: 10px; border: 1px solid #ddd;'>Đơn giá</th><th style='padding: 10px; border: 1px solid #ddd;'>Thành tiền</th></tr></thead>");
            orderDetails.Append("<tbody>");

            foreach (var item in lstGioHang)
            {
                orderDetails.AppendFormat(
                    "<tr style='text-align: center;'><td style='padding: 10px; border: 1px solid #ddd;'>{0}</td><td style='padding: 10px; border: 1px solid #ddd;'>{1}</td><td style='padding: 10px; border: 1px solid #ddd;'>{2:N0} VND</td><td style='padding: 10px; border: 1px solid #ddd;'>{3:N0} VND</td></tr>",
                    item.sTenSach, item.iSoLuong, item.dDonGia, item.iSoLuong * item.dDonGia);
            }

            orderDetails.Append("</tbody></table>");
            orderDetails.AppendFormat("<p style='text-align: right; margin-top: 20px; font-size: 18px; color: #e74c3c;'><b>Tổng tiền: {0:N0} VND</b></p>", lstGioHang.Sum(i => i.iSoLuong * i.dDonGia));

            // Thông điệp cảm ơn và thông tin liên hệ
            orderDetails.Append("<div style='margin-top: 30px; border-top: 1px solid #ddd; padding-top: 20px;'>");
            orderDetails.Append("<p>Chúng tôi sẽ liên hệ với bạn để xác nhận và giao hàng sớm nhất có thể.</p>");
            orderDetails.Append("<p style='font-weight: bold;'>Nếu bạn có bất kỳ câu hỏi nào, vui lòng liên hệ với chúng tôi qua email hoặc số điện thoại bên dưới.</p>");
            orderDetails.Append("<p>Email: 2224802010260@student.tdmu.edu.vn | Hotline: 1900 1234</p>");
            orderDetails.Append("</div>");

            // Đóng khung chứa email
            orderDetails.Append("</div>");

            // Tạo email
            var message = new MailMessage
            {
                From = new MailAddress("trantrongmanhvpbq@gmail.com", "Trần Trọng Mạnh"),
                Subject = "Xác nhận đơn hàng từ SáchOnLine",
                Body = $"<h1 style='color: #333;'>Xin chào {kh.HoTen},</h1><p>Cảm ơn bạn đã đặt hàng tại <b>SáchOnLine</b>. Đơn hàng của bạn đã được xác nhận thành công!</p>{orderDetails.ToString()}",
                IsBodyHtml = true
            };

            message.To.Add(new MailAddress(kh.Email));

            // Gửi email
            try
            {
                mail.Send(message);
            }
            catch (Exception ex)
            {
                // Log hoặc xử lý lỗi gửi email tại đây
                Console.WriteLine("Có lỗi khi gửi email: " + ex.Message);
            }
        }

        public ActionResult PaymentVNPay(int? id, string ngayGiao)
        {
            string url = ConfigurationManager.AppSettings["Url"];
            string returnUrl = ConfigurationManager.AppSettings["ReturnUrl"]; string tmnCode = ConfigurationManager.AppSettings["TmnCode"]; string hashSecret = ConfigurationManager.AppSettings["HashSecret"];

            PayLib pay = new PayLib();


            pay.AddRequestData("vnp_Version", "2.1.0"); //Phiên bản api mà merchant kết nối. Phiên bản hiện tại là 2.1.0
            pay.AddRequestData("vnp_Command", "pay"); //Mã API sử dụng, mã cho giao dịch thanh toán là 'pay'
            pay.AddRequestData("vnp_TmnCode", tmnCode); //Mã website của merchant trên hệ thống của VNPAY (khi đăng ký tài khoản sẽ có trong mail VNPAY gửi về)

            pay.AddRequestData("vnp_Amount", TongTien().ToString() + "00"); //số tiền cần thanh toán, công thức: số tiền * 100 - ví dụ 10.000 (mười nghìn đồng) --> 1000000
                                                                            //TotalAmount() là phương thức trả về tổng tiền của đơn hàng.
            pay.AddRequestData("vnp_BankCode", ""); //Mã Ngân hàng thanh toán (tham khảo: https://sandbox.vnpayment.vn/apis/danh-sach-ngan-hang/), có thể để trống, người dùng có thể chọn trên cổng thanh toán VNPAY
            pay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss")); //ngày thanh toán theo định dạng yyyyMMddHHmmss
            pay.AddRequestData("vnp_CurrCode", "VND"); //Đơn vị tiền tệ sử dụng thanh toán.Hiện tại chỉ hỗ trợ VND
            pay.AddRequestData("vnp_IpAddr", Util.GetIpAddress()); //Địa chỉ IP của khách hàng thực hiện giao dịch
            pay.AddRequestData("vnp_Locale", "vn"); //Ngôn ngữ giao diện hiển thị - Tiếng Việt (vn), Tiếng Anh (en)
            pay.AddRequestData("vnp_OrderInfo", "Thanh toan don hang"); //Thông tin mô tả nội dung thanh toán
            pay.AddRequestData("vnp_OrderType", "other"); //topup: Nạp tiền điện thoại - billpayment: Thanh toán hóa đơn - fashion: Thời trang - other: Thanh toán trực tuyến
            pay.AddRequestData("vnp_ReturnUrl", returnUrl); //URL thông báo kết quả giao dịch khi Khách hàng kết thúc thanh toán
            pay.AddRequestData("vnp_TxnRef", DateTime.Now.Ticks.ToString()); //mã hóa đơn

            string paymentUrl = pay.CreateRequestUrl(url, hashSecret);
            LuuDonHang(ngayGiao, true); //Lưu đơn hàng với trạng thái đã thanh toán là true
            return Redirect(paymentUrl);
        }

        public ActionResult PaymentConfirm()
        {
            if (Request.QueryString.Count > 0)
            {
                string hashSecret = ConfigurationManager.AppSettings["HashSecret"];
                var vnpayData = Request.QueryString;

                PayLib pay = new PayLib();//lấy toàn bộ dữ liệu được trả về
                foreach (string s in vnpayData)
                {
                    if (!string.IsNullOrEmpty(s) && s.StartsWith("vnp_"))
                    {
                        pay.AddResponseData(s, vnpayData[s]);
                    }
                }
                long orderId = Convert.ToInt64(pay.GetResponseData("vnp_TxnRef")); //mã hóa đơn
                long vnpayTranId = Convert.ToInt64(pay.GetResponseData("vnp_TransactionNo")); //mã giao dịch tại hệ thống VNPAY
                string vnp_ResponseCode = pay.GetResponseData("vnp_ResponseCode");
                //response code: 00 - thành công, khác 00 - xem thêm https://sandbox.vnpayment.vn/apis/docs/bang-ma-loi/
                string vnp_SecureHash = Request.QueryString["vnp_SecureHash"]; //hash của dữ liệu trả về
                bool checkSignature = pay.ValidateSignature(vnp_SecureHash, hashSecret);//check chữ ký đúng hay không?
                if (checkSignature)
                {
                    if (vnp_ResponseCode == "00")
                    {
                        //Thanh toán thành công
                        ViewBag.Message = "Thanh toán thành công hóa đơn " + orderId + " | Mã giao dịch: " + vnpayTranId;
                    }
                    else
                    {
                        //Thanh toán không thành công. Mã lỗi: vnp_ResponseCode
                        ViewBag.Message = "Có lỗi xảy ra trong quá trình xử lý hóa đơn " + orderId + " | Mã giao dịch: " + vnpayTranId + " | Mã lỗi: " + vnp_ResponseCode;
                    }
                }
                else
                {
                    ViewBag.Message = "Có lỗi xảy ra trong quá trình xử lý";
                }
            }
            return View();
        }


        public ActionResult XacNhanDonHang()
        {
            return View();
        }


    }
}
