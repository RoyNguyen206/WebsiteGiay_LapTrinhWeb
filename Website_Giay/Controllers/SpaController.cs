using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using Website_Giay.Models;
using Website_Giay.Services;
using Website_Giay.ViewModels;

namespace Website_Giay.Controllers
{
    public class SpaController : Controller
    {
        ShoeStoreDBEntities db = new ShoeStoreDBEntities();

        // Lấy tên chất liệu giày theo mã chọn ở form
        private string LayTenChatLieu(string materialKey)
        {
            string key = string.IsNullOrWhiteSpace(materialKey) ? "canvas" : materialKey.Trim().ToLower();
            if (key == "leather") return "Da trơn / Da PU (+10%)";
            if (key == "suede") return "Da lộn / Nubuck (+15%)";
            if (key == "premium-leather") return "Da thật cao cấp (+20%)";
            return "Vải / Canvas (chuẩn)";
        }

        // Lấy hệ số giá theo chất liệu giày
        private decimal LayHeSoChatLieu(string materialKey)
        {
            string key = string.IsNullOrWhiteSpace(materialKey) ? "canvas" : materialKey.Trim().ToLower();
            if (key == "leather") return 1.10m;
            if (key == "suede") return 1.15m;
            if (key == "premium-leather") return 1.20m;
            return 1.0m;
        }

        // Lấy tên hình thức nhận giày
        private string LayTenHinhThucNhan(string pickupKey)
        {
            string key = string.IsNullOrWhiteSpace(pickupKey) ? "pickup-free" : pickupKey.Trim().ToLower();
            if (key == "pickup-paid") return "Hỏa tốc nội thành (+40.000đ)";
            if (key == "dropoff") return "Khách gửi tại cửa hàng (-30.000đ)";
            return "Shipper tận nhà (Miễn phí)";
        }

        // Lấy phí hoặc mức giảm của hình thức nhận giày
        private decimal LayPhiHinhThucNhan(string pickupKey)
        {
            string key = string.IsNullOrWhiteSpace(pickupKey) ? "pickup-free" : pickupKey.Trim().ToLower();
            if (key == "pickup-paid") return 40000m;
            if (key == "dropoff") return -30000m;
            return 0m;
        }

        // Trang giới thiệu & đặt lịch Spa giày
        [HttpGet]
        public ActionResult Index()
        {
            // Lấy danh sách dịch vụ Spa đang hoạt động từ CSDL
            List<SpaService> dsDichVu = db.SpaServices
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.ServiceId)
                .ToList();

            // Thống kê tình hình đặt lịch từ bảng ServiceBookings
            List<ServiceBooking> dsDatLich = db.ServiceBookings.AsNoTracking().ToList();
            int tongPhieu = dsDatLich.Count;
            int dangXuLy = 0;
            int donHomNay = 0;
            int soDoiHoanThanh = 0;
            int soVeSinh = 0;
            int soPhucHoiDa = 0;
            int soSuaChua = 0;

            DateTime homNay = DateTime.Today;
            foreach (ServiceBooking b in dsDatLich)
            {
                if (b.Status == "Đã tiếp nhận" || b.Status == "Đang xử lý")
                {
                    dangXuLy++;
                }
                if (b.CreatedDate >= homNay)
                {
                    donHomNay++;
                }
                if (b.Status == "Hoàn thành")
                {
                    soDoiHoanThanh += b.Quantity;
                }

                string tenDV = (b.ServiceName ?? "").ToLower();
                if (tenDV.Contains("vệ sinh")) soVeSinh++;
                if (tenDV.Contains("phục hồi") || tenDV.Contains("da")) soPhucHoiDa++;
                if (tenDV.Contains("sửa") || tenDV.Contains("vá")) soSuaChua++;
            }

            int tyLeVeSinh = tongPhieu > 0 ? Math.Max(12, (int)Math.Round(soVeSinh * 100.0 / tongPhieu)) : 92;
            int tyLePhucHoi = tongPhieu > 0 ? Math.Max(12, (int)Math.Round(soPhucHoiDa * 100.0 / tongPhieu)) : 78;
            int tyLeSuaChua = tongPhieu > 0 ? Math.Max(12, (int)Math.Round(soSuaChua * 100.0 / tongPhieu)) : 65;

            // Lấy 3 sản phẩm nổi bật làm ảnh mẫu Before/After
            List<Product> dsSanPham = db.Products
                .Where(p => p.IsActive == true && !string.IsNullOrEmpty(p.ImageUrl))
                .OrderByDescending(p => p.IsFeatured)
                .ThenBy(p => p.ProductId)
                .Take(3)
                .ToList();

            List<SpaBeforeAfterItem> gallery = new List<SpaBeforeAfterItem>();
            string[] nhanDichVu = { "Gói Premium", "Spa Phục Hồi Da", "Vệ Sinh Chuyên Sâu" };
            string[] thoiGian = { "48 giờ", "36 giờ", "24 giờ" };
            for (int i = 0; i < dsSanPham.Count; i++)
            {
                SpaBeforeAfterItem item = new SpaBeforeAfterItem();
                item.Title = dsSanPham[i].ProductName;
                item.ImageUrl = dsSanPham[i].ImageUrl;
                item.ServiceLabel = nhanDichVu[i % nhanDichVu.Length];
                item.Duration = thoiGian[i % thoiGian.Length];
                gallery.Add(item);
            }

            // Tính điểm đánh giá trung bình từ bảng Products
            List<double> dsDiem = db.Products
                .Where(p => p.IsActive == true && (p.Rating ?? 0) > 0)
                .Select(p => p.Rating ?? 0)
                .ToList();
            double diemTrungBinh = dsDiem.Count > 0 ? Math.Round(dsDiem.Average(), 1) : 4.9;

            // Đóng gói dữ liệu truyền ra View
            SpaIndexViewModel model = new SpaIndexViewModel();
            model.Services = dsDichVu;
            model.GalleryItems = gallery;
            model.TotalBookings = tongPhieu;
            model.ProcessingCount = dangXuLy;
            model.TodayCount = donHomNay;
            model.CompletedShoes = soDoiHoanThanh;
            model.AvgRating = diemTrungBinh;
            model.SatisfactionRate = 99;
            model.CleanPercent = tyLeVeSinh;
            model.LeatherPercent = tyLePhucHoi;
            model.RepairPercent = tyLeSuaChua;
            model.AvailableVouchers = VoucherService.LayDanhSachVoucherHoatDong(db, "Spa");

            User user = Session["User"] as User;
            if (user != null)
            {
                model.PrefillName = user.FullName;
                model.PrefillPhone = user.PhoneNumber;
                model.PrefillEmail = user.Email;
            }

            return View(model);
        }

        // Xử lý đặt lịch dịch vụ Spa (AJAX)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Book")]
        public ActionResult DatLichSpa(SpaBookingRequest req)
        {
            if (req == null)
            {
                return Json(new { success = false, message = "Dữ liệu đặt lịch không hợp lệ." });
            }

            // Kiểm tra thông tin khách hàng (họ tên, SĐT, email)
            string hoTen = (req.Name ?? "").Trim();
            string soDienThoai = Regex.Replace((req.Phone ?? "").Trim(), @"[\s.\-]+", "");
            string email = string.IsNullOrWhiteSpace(req.Email) ? null : req.Email.Trim().ToLower();
            string maDichVu = (req.ServiceCode ?? "").Trim();
            int soLuong = req.Quantity < 1 ? 1 : Math.Min(req.Quantity, 20);

            if (hoTen.Length < 2 || hoTen.Length > 100)
            {
                return Json(new { success = false, message = "Vui lòng nhập họ tên hợp lệ (từ 2 ký tự)." });
            }

            if (!Regex.IsMatch(soDienThoai, @"^(0|\+84)[0-9]{8,10}$"))
            {
                return Json(new { success = false, message = "Số điện thoại không đúng định dạng Việt Nam." });
            }

            if (email != null && !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$"))
            {
                return Json(new { success = false, message = "Địa chỉ email không đúng định dạng." });
            }

            // Tìm dịch vụ Spa trong CSDL
            SpaService dichVu = db.SpaServices.FirstOrDefault(s => s.ServiceCode == maDichVu && s.IsActive);
            if (dichVu == null)
            {
                return Json(new { success = false, message = "Vui lòng chọn dịch vụ Spa giày hợp lệ." });
            }

            // Tính tạm tính theo dịch vụ, chất liệu và hình thức nhận giày
            string tenChatLieu = LayTenChatLieu(req.Material);
            decimal heSoChatLieu = LayHeSoChatLieu(req.Material);
            string tenHinhThucNhan = LayTenHinhThucNhan(req.Pickup);
            decimal phiNhanGiay = LayPhiHinhThucNhan(req.Pickup);

            decimal tienCoBan = dichVu.Price * soLuong;
            decimal phuPhiChatLieu = Math.Round(dichVu.Price * (heSoChatLieu - 1.0m) * soLuong, 0);
            decimal tamTinh = tienCoBan + phuPhiChatLieu + phiNhanGiay;
            if (tamTinh < 0m)
            {
                tamTinh = 0m;
            }

            // Kiểm tra và áp dụng mã giảm giá từ CSDL (dbo.Vouchers)
            string maVoucher = null;
            decimal tienGiam = 0m;
            Voucher voucherApDung = null;

            if (!string.IsNullOrWhiteSpace(req.Voucher))
            {
                VoucherValidationResult kqVoucher = VoucherService.KiemTraVaTinhGiamGia(db, req.Voucher, "Spa", tamTinh);
                if (!kqVoucher.Success)
                {
                    return Json(new { success = false, message = kqVoucher.Message });
                }
                voucherApDung = kqVoucher.Voucher;
                maVoucher = kqVoucher.Voucher.Code;
                tienGiam = kqVoucher.DiscountAmount;
            }

            decimal tongTien = tamTinh - tienGiam;
            if (tongTien < 0m)
            {
                tongTien = 0m;
            }

            // Lưu phiếu đặt lịch vào bảng ServiceBookings
            int? userId = null;
            if (Session["UserId"] != null)
            {
                int uid;
                if (int.TryParse(Session["UserId"].ToString(), out uid))
                {
                    userId = uid;
                }
            }

            string maPhieu = TaoMaPhieuSpa();

            ServiceBooking phieuDat = new ServiceBooking();
            phieuDat.BookingCode = maPhieu;
            phieuDat.UserId = userId;
            phieuDat.ServiceId = dichVu.ServiceId;
            phieuDat.CustomerName = hoTen;
            phieuDat.Phone = soDienThoai;
            phieuDat.Email = email;
            phieuDat.ServiceName = dichVu.ServiceName;
            phieuDat.ShoeMaterial = tenChatLieu;
            phieuDat.Quantity = soLuong;
            phieuDat.PickupMethod = tenHinhThucNhan;
            phieuDat.VoucherCode = maVoucher;
            phieuDat.DiscountAmount = tienGiam;
            phieuDat.TotalPrice = tongTien;
            phieuDat.Note = string.IsNullOrWhiteSpace(req.Note) ? null : req.Note.Trim();
            phieuDat.Status = "Chờ liên hệ";
            phieuDat.CreatedDate = DateTime.Now;

            db.ServiceBookings.Add(phieuDat);
            if (voucherApDung != null)
            {
                voucherApDung.UsedCount = voucherApDung.UsedCount + 1;
            }
            db.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Đặt lịch thành công! Mã phiếu của bạn là " + maPhieu + ". SoleStyle sẽ liên hệ xác nhận trong 15 phút.",
                bookingCode = maPhieu,
                totalPrice = tongTien,
                discount = tienGiam
            });
        }

        // Kiểm tra mã giảm giá Spa bằng AJAX từ CSDL
        [HttpPost]
        [ActionName("ValidateVoucher")]
        public ActionResult KiemTraMaGiamGiaSpa(string code, decimal subtotal = 0)
        {
            VoucherValidationResult kq = VoucherService.KiemTraVaTinhGiamGia(db, code, "Spa", subtotal);
            if (!kq.Success)
            {
                return Json(new { success = false, message = kq.Message });
            }

            Voucher v = kq.Voucher;
            return Json(new
            {
                success = true,
                message = kq.Message,
                code = v.Code,
                discount = kq.DiscountAmount,
                label = kq.ShortLabel,
                discountPercent = v.DiscountPercent,
                discountAmount = v.DiscountAmount,
                minOrderAmount = v.MinOrderAmount,
                maxDiscountAmount = v.MaxDiscountAmount ?? 0m
            });
        }

        // Tạo mã phiếu Spa không bị trùng trong CSDL
        private string TaoMaPhieuSpa()
        {
            Random rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                string ma = "SPA-" + DateTime.Now.ToString("yyyyMMdd") + "-" + rnd.Next(1000, 9999);
                if (!db.ServiceBookings.Any(b => b.BookingCode == ma))
                {
                    return ma;
                }
            }
            return "SPA-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
