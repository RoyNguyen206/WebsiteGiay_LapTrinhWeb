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

        // Chuẩn hóa chuỗi khóa chọn từ form sang chữ thường
        private string ChuanHoaKhoa(string giaTri, string macDinh)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
            {
                return macDinh;
            }
            return giaTri.Trim().ToLower();
        }

        // Lấy tên chất liệu giày theo mã chọn ở form
        private string LayTenChatLieu(string materialKey)
        {
            string key = ChuanHoaKhoa(materialKey, "canvas");
            if (key == "leather") return "Da trơn / Da PU (+10%)";
            if (key == "suede") return "Da lộn / Nubuck (+15%)";
            if (key == "premium-leather") return "Da thật cao cấp (+20%)";
            return "Vải / Canvas (chuẩn)";
        }

        // Lấy hệ số giá theo chất liệu giày
        private decimal LayHeSoChatLieu(string materialKey)
        {
            string key = ChuanHoaKhoa(materialKey, "canvas");
            if (key == "leather") return 1.10m;
            if (key == "suede") return 1.15m;
            if (key == "premium-leather") return 1.20m;
            return 1.0m;
        }

        // Lấy tên hình thức nhận giày
        private string LayTenHinhThucNhan(string pickupKey)
        {
            string key = ChuanHoaKhoa(pickupKey, "pickup-free");
            if (key == "pickup-paid") return "Hỏa tốc nội thành (+40.000đ)";
            if (key == "dropoff") return "Khách gửi tại cửa hàng (-30.000đ)";
            return "Shipper tận nhà (Miễn phí)";
        }

        // Lấy phí hoặc mức giảm của hình thức nhận giày
        private decimal LayPhiHinhThucNhan(string pickupKey)
        {
            string key = ChuanHoaKhoa(pickupKey, "pickup-free");
            if (key == "pickup-paid") return 40000m;
            if (key == "dropoff") return -30000m;
            return 0m;
        }

        // Khởi tạo dữ liệu nền cho trang Spa từ CSDL
        private SpaIndexViewModel KhoiTaoSpaViewModel()
        {
            List<SpaService> dsDichVu = db.SpaServices
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.ServiceId)
                .ToList();

            List<ServiceBooking> dsDatLich = db.ServiceBookings.ToList();
            DateTime homNay = DateTime.Today;
            int tongPhieu = dsDatLich.Count;
            int dangXuLy = dsDatLich.Count(b => b.Status == "Đã tiếp nhận" || b.Status == "Đang xử lý");
            int donHomNay = dsDatLich.Count(b => b.CreatedDate >= homNay);
            int soVeSinh = dsDatLich.Count(b => (b.ServiceName ?? "").ToLower().Contains("vệ sinh"));
            int soPhucHoiDa = dsDatLich.Count(b =>
            {
                string ten = (b.ServiceName ?? "").ToLower();
                return ten.Contains("phục hồi") || ten.Contains("da");
            });
            int soSuaChua = dsDatLich.Count(b =>
            {
                string ten = (b.ServiceName ?? "").ToLower();
                return ten.Contains("sửa") || ten.Contains("vá");
            });

            int tyLeVeSinh = 92;
            int tyLePhucHoi = 78;
            int tyLeSuaChua = 65;
            if (tongPhieu > 0)
            {
                tyLeVeSinh = Math.Max(12, (int)Math.Round(soVeSinh * 100.0 / tongPhieu));
                tyLePhucHoi = Math.Max(12, (int)Math.Round(soPhucHoiDa * 100.0 / tongPhieu));
                tyLeSuaChua = Math.Max(12, (int)Math.Round(soSuaChua * 100.0 / tongPhieu));
            }

            List<Product> dsSanPham = db.Products
                .Where(p => p.IsActive == true && !string.IsNullOrEmpty(p.ImageUrl))
                .OrderByDescending(p => p.IsFeatured)
                .ThenBy(p => p.ProductId)
                .Take(3)
                .ToList();

            string[] nhanDichVu = { "Gói Premium", "Spa Phục Hồi Da", "Vệ Sinh Chuyên Sâu" };
            string[] thoiGian = { "48 giờ", "36 giờ", "24 giờ" };
            List<SpaBeforeAfterItem> gallery = dsSanPham
                .Select((p, i) => new SpaBeforeAfterItem
                {
                    Title = p.ProductName,
                    ImageUrl = p.ImageUrl,
                    ServiceLabel = nhanDichVu[i % nhanDichVu.Length],
                    Duration = thoiGian[i % thoiGian.Length]
                })
                .ToList();

            List<double> dsDiem = db.Products
                .Where(p => p.IsActive == true && (p.Rating ?? 0) > 0)
                .Select(p => p.Rating ?? 0)
                .ToList();
            double diemTrungBinh = 4.9;
            if (dsDiem.Count > 0)
            {
                diemTrungBinh = Math.Round(dsDiem.Average(), 1);
            }

            SpaIndexViewModel model = new SpaIndexViewModel();
            model.Services = dsDichVu;
            model.GalleryItems = gallery;
            model.TotalBookings = tongPhieu;
            model.ProcessingCount = dangXuLy;
            model.TodayCount = donHomNay;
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

            return model;
        }

        // Tính chi phí dự kiến và kiểm tra mã giảm giá Spa hoàn toàn trên server
        private void TinhToanChiPhiSpa(SpaIndexViewModel model, bool hienThiThongBaoVoucher)
        {
            if (model.Quantity < 1)
            {
                model.Quantity = 1;
            }
            else if (model.Quantity > 20)
            {
                model.Quantity = 20;
            }

            model.SelectedMaterial = ChuanHoaKhoa(model.SelectedMaterial, "canvas");
            model.SelectedPickup = ChuanHoaKhoa(model.SelectedPickup, "pickup-free");

            decimal phiNhan = LayPhiHinhThucNhan(model.SelectedPickup);
            model.EstimatedPickupFee = phiNhan;
            if (phiNhan == 0m)
            {
                model.EstimatedPickupLabel = "Miễn phí";
            }
            else if (phiNhan > 0m)
            {
                model.EstimatedPickupLabel = "+" + phiNhan.ToString("N0") + "đ";
            }
            else
            {
                model.EstimatedPickupLabel = phiNhan.ToString("N0") + "đ";
            }

            string maDichVu = (model.SelectedServiceCode ?? "").Trim();
            SpaService dichVu = model.Services.FirstOrDefault(s => string.Equals(s.ServiceCode, maDichVu, StringComparison.OrdinalIgnoreCase) && s.IsActive);

            if (dichVu == null)
            {
                model.EstimatedBase = 0m;
                model.EstimatedMaterialExtra = 0m;
                model.AppliedVoucherCode = null;
                model.EstimatedDiscount = 0m;
                model.EstimatedTotal = 0m;

                if (hienThiThongBaoVoucher && !string.IsNullOrWhiteSpace(model.VoucherCode))
                {
                    model.VoucherSuccess = false;
                    model.VoucherMessage = "Vui lòng chọn dịch vụ Spa trước khi áp dụng mã giảm giá.";
                }
                return;
            }

            model.SelectedServiceCode = dichVu.ServiceCode;
            model.EstimatedBase = dichVu.Price * model.Quantity;
            decimal heSo = LayHeSoChatLieu(model.SelectedMaterial);
            model.EstimatedMaterialExtra = Math.Round(dichVu.Price * (heSo - 1.0m) * model.Quantity, 0);

            decimal tamTinh = model.EstimatedBase + model.EstimatedMaterialExtra + model.EstimatedPickupFee;
            if (tamTinh < 0m)
            {
                tamTinh = 0m;
            }

            model.AppliedVoucherCode = null;
            model.EstimatedDiscount = 0m;

            if (!string.IsNullOrWhiteSpace(model.VoucherCode))
            {
                VoucherValidationResult kq = VoucherService.KiemTraVaTinhGiamGia(db, model.VoucherCode, "Spa", tamTinh);
                if (kq.Success)
                {
                    model.AppliedVoucherCode = kq.Voucher.Code;
                    model.VoucherCode = kq.Voucher.Code;
                    model.EstimatedDiscount = kq.DiscountAmount;
                    model.VoucherSuccess = true;
                    if (hienThiThongBaoVoucher)
                    {
                        model.VoucherMessage = kq.Message;
                    }
                }
                else
                {
                    model.VoucherSuccess = false;
                    if (hienThiThongBaoVoucher)
                    {
                        model.VoucherMessage = kq.Message;
                    }
                }
            }

            model.EstimatedTotal = tamTinh - model.EstimatedDiscount;
            if (model.EstimatedTotal < 0m)
            {
                model.EstimatedTotal = 0m;
            }
        }

        // Trang giới thiệu & đặt lịch Spa giày
        [HttpGet]
        public ActionResult Index(string service = null, string voucher = null)
        {
            SpaIndexViewModel model = KhoiTaoSpaViewModel();

            if (!string.IsNullOrWhiteSpace(service))
            {
                model.SelectedServiceCode = service.Trim();
            }

            if (!string.IsNullOrWhiteSpace(voucher))
            {
                model.VoucherCode = voucher.Trim().ToUpper();
            }

            TinhToanChiPhiSpa(model, !string.IsNullOrWhiteSpace(voucher));
            return View(model);
        }

        // Xử lý tính giá, áp dụng mã giảm giá và đặt lịch Spa bằng POST thuần MVC
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Book")]
        public ActionResult DatLichSpa(SpaBookingRequest req, string hanhDong = null)
        {
            SpaIndexViewModel model = KhoiTaoSpaViewModel();

            if (req != null)
            {
                model.PrefillName = req.Name;
                model.PrefillPhone = req.Phone;
                model.PrefillEmail = req.Email;
                model.SelectedServiceCode = req.ServiceCode;
                model.SelectedMaterial = req.Material;
                model.Quantity = req.Quantity;
                model.SelectedPickup = req.Pickup;
                model.Note = req.Note;
                model.VoucherCode = req.Voucher;
            }

            string action = (hanhDong ?? "").Trim();

            if (action == "bo-voucher")
            {
                model.VoucherCode = "";
                TinhToanChiPhiSpa(model, false);
                return TraKetQuaTinhToan(model);
            }

            if (action.StartsWith("chon-voucher:"))
            {
                model.VoucherCode = action.Substring("chon-voucher:".Length).Trim().ToUpper();
                TinhToanChiPhiSpa(model, true);
                return TraKetQuaTinhToan(model);
            }

            if (action == "ap-voucher")
            {
                if (string.IsNullOrWhiteSpace(model.VoucherCode))
                {
                    TinhToanChiPhiSpa(model, false);
                    model.VoucherSuccess = false;
                    model.VoucherMessage = "Vui lòng nhập mã ưu đãi dịch vụ Spa.";
                }
                else
                {
                    TinhToanChiPhiSpa(model, true);
                }
                return TraKetQuaTinhToan(model);
            }

            if (action == "tinh-gia")
            {
                TinhToanChiPhiSpa(model, !string.IsNullOrWhiteSpace(model.VoucherCode));
                return TraKetQuaTinhToan(model);
            }

            TinhToanChiPhiSpa(model, false);

            if (req == null)
            {
                model.BookingError = "Dữ liệu đặt lịch không hợp lệ.";
                return View("Index", model);
            }

            // Kiểm tra thông tin khách hàng
            string hoTen = (req.Name ?? "").Trim();
            string soDienThoai = Regex.Replace((req.Phone ?? "").Trim(), @"[\s.\-]+", "");
            string email = null;
            if (!string.IsNullOrWhiteSpace(req.Email))
            {
                email = req.Email.Trim().ToLower();
            }
            string maDichVu = (req.ServiceCode ?? "").Trim();
            int soLuong = req.Quantity;
            if (soLuong < 1)
            {
                soLuong = 1;
            }
            else if (soLuong > 20)
            {
                soLuong = 20;
            }

            if (hoTen.Length < 2 || hoTen.Length > 100)
            {
                model.BookingError = "Vui lòng nhập họ tên hợp lệ (từ 2 ký tự).";
                return View("Index", model);
            }

            if (!Regex.IsMatch(soDienThoai, @"^(0|\+84)[0-9]{8,10}$"))
            {
                model.BookingError = "Số điện thoại không đúng định dạng Việt Nam.";
                return View("Index", model);
            }

            if (email != null && !Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$"))
            {
                model.BookingError = "Địa chỉ email không đúng định dạng.";
                return View("Index", model);
            }

            SpaService dichVu = db.SpaServices.FirstOrDefault(s => s.ServiceCode == maDichVu && s.IsActive);
            if (dichVu == null)
            {
                model.BookingError = "Vui lòng chọn dịch vụ Spa giày hợp lệ.";
                return View("Index", model);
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

            // Kiểm tra và áp dụng mã giảm giá từ CSDL
            string maVoucher = null;
            decimal tienGiam = 0m;
            Voucher voucherApDung = null;

            if (!string.IsNullOrWhiteSpace(req.Voucher))
            {
                VoucherValidationResult kqVoucher = VoucherService.KiemTraVaTinhGiamGia(db, req.Voucher, "Spa", tamTinh);
                if (!kqVoucher.Success)
                {
                    model.BookingError = kqVoucher.Message;
                    return View("Index", model);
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
            string ghiChuKhach = null;
            if (!string.IsNullOrWhiteSpace(req.Note))
            {
                ghiChuKhach = req.Note.Trim();
            }
            phieuDat.Note = ghiChuKhach;
            phieuDat.Status = "Chờ liên hệ";
            phieuDat.CreatedDate = DateTime.Now;

            db.ServiceBookings.Add(phieuDat);
            if (voucherApDung != null)
            {
                voucherApDung.UsedCount = voucherApDung.UsedCount + 1;
            }
            db.SaveChanges();

            TempData["SpaSuccessCode"] = maPhieu;
            TempData["SpaSuccessMessage"] = "Đặt lịch thành công! Mã phiếu của bạn là " + maPhieu + ". SoleStyle sẽ liên hệ xác nhận trong 15 phút.";
            return Redirect(Url.Action("Index", "Spa") + "#booking-section");
        }

        private ActionResult TraKetQuaTinhToan(SpaIndexViewModel model)
        {
            if (!Request.IsAjaxRequest())
            {
                return View("Index", model);
            }

            return Json(new
            {
                voucherCode = model.VoucherCode ?? "",
                appliedVoucherCode = model.AppliedVoucherCode ?? "",
                voucherMessage = model.VoucherMessage ?? "",
                voucherSuccess = model.VoucherSuccess,
                estimatedBase = model.EstimatedBase,
                estimatedMaterialExtra = model.EstimatedMaterialExtra,
                estimatedPickupLabel = model.EstimatedPickupLabel,
                estimatedDiscount = model.EstimatedDiscount,
                estimatedTotal = model.EstimatedTotal,
                quantity = model.Quantity,
                selectedMaterial = model.SelectedMaterial,
                selectedPickup = model.SelectedPickup,
                hasVoucher = !string.IsNullOrWhiteSpace(model.VoucherCode)
            }, JsonRequestBehavior.DenyGet);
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
