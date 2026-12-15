using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using Website_Giay.Models;
using Website_Giay.ViewModels;

namespace Website_Giay.Controllers
{
    public class AdminSpaController : Controller
    {
        ShoeStoreDBEntities db = new ShoeStoreDBEntities();

        // Kiểm tra trạng thái phiếu Spa có thuộc danh sách cho phép không
        private bool KiemTraTrangThaiHopLe(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return false;
            string s = status.Trim();
            return s == "Chờ liên hệ"
                || s == "Đã tiếp nhận"
                || s == "Đang xử lý"
                || s == "Hoàn thành"
                || s == "Đã hủy";
        }

        // Trang quản lý danh sách phiếu đặt lịch Spa
        [HttpGet]
        public ActionResult Index(string search, string status, string pickup, string sort)
        {
            List<ServiceBooking> tatCaPhieu = db.ServiceBookings.ToList();

            string tuKhoa = "";
            if (!string.IsNullOrWhiteSpace(search))
            {
                tuKhoa = search.Trim().ToLower();
            }

            string locTrangThai = "";
            if (!string.IsNullOrWhiteSpace(status))
            {
                locTrangThai = status.Trim().ToLower();
            }

            string locHinhThuc = "";
            if (!string.IsNullOrWhiteSpace(pickup))
            {
                locHinhThuc = pickup.Trim().ToLower();
            }

            string kieuSapXep = "newest";
            if (!string.IsNullOrWhiteSpace(sort))
            {
                kieuSapXep = sort.Trim().ToLower();
            }

            int choLienHe = tatCaPhieu.Count(b => b.Status == "Chờ liên hệ");
            int dangXuLy = tatCaPhieu.Count(b => b.Status == "Đã tiếp nhận" || b.Status == "Đang xử lý");
            int hoanThanh = tatCaPhieu.Count(b => b.Status == "Hoàn thành");
            int daHuy = tatCaPhieu.Count(b => b.Status == "Đã hủy");
            decimal tongDoanhThu = tatCaPhieu
                .Where(b => b.Status == "Hoàn thành")
                .Sum(b => b.TotalPrice);

            IEnumerable<ServiceBooking> truyVan = tatCaPhieu;
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                truyVan = truyVan.Where(b =>
                    (b.BookingCode ?? "").ToLower().Contains(tuKhoa)
                    || (b.CustomerName ?? "").ToLower().Contains(tuKhoa)
                    || (b.Phone ?? "").ToLower().Contains(tuKhoa)
                    || (b.ServiceName ?? "").ToLower().Contains(tuKhoa));
            }
            if (!string.IsNullOrEmpty(locTrangThai) && locTrangThai != "all")
            {
                truyVan = truyVan.Where(b => (b.Status ?? "").Trim().ToLower() == locTrangThai);
            }
            if (!string.IsNullOrEmpty(locHinhThuc) && locHinhThuc != "all")
            {
                truyVan = truyVan.Where(b => (b.PickupMethod ?? "").ToLower().Contains(locHinhThuc));
            }

            // Sắp xếp danh sách kết quả
            List<ServiceBooking> ketQuaSapXep;
            if (kieuSapXep == "oldest")
            {
                ketQuaSapXep = truyVan.OrderBy(b => b.CreatedDate).ToList();
            }
            else if (kieuSapXep == "price-desc")
            {
                ketQuaSapXep = truyVan.OrderByDescending(b => b.TotalPrice).ToList();
            }
            else if (kieuSapXep == "price-asc")
            {
                ketQuaSapXep = truyVan.OrderBy(b => b.TotalPrice).ToList();
            }
            else
            {
                ketQuaSapXep = truyVan.OrderByDescending(b => b.CreatedDate).ToList();
            }

            AdminSpaIndexViewModel model = new AdminSpaIndexViewModel();
            model.Bookings = ketQuaSapXep;
            model.Services = db.SpaServices.Where(s => s.IsActive).OrderBy(s => s.DisplayOrder).ToList();
            model.Search = search;
            model.StatusFilter = status;
            model.PickupFilter = pickup;
            model.SortBy = sort;
            model.PendingOrdersCount = db.Orders.Count(o => o.OrderStatus == "Đang xử lý");
            model.LowStockCount = db.Products.Count(p => (p.Stock ?? 0) <= 10);
            model.TotalCount = tatCaPhieu.Count;
            model.PendingCount = choLienHe;
            model.ProcessingCount = dangXuLy;
            model.CompletedCount = hoanThanh;
            model.CancelledCount = daHuy;
            model.TotalRevenue = tongDoanhThu;

            return View(model);
        }

        // Cập nhật trạng thái và ghi chú nhân viên cho phiếu Spa
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("UpdateStatus")]
        public ActionResult CapNhatTrangThai(int bookingId, string status, string staffNotes)
        {
            ServiceBooking phieu = db.ServiceBookings.Find(bookingId);
            if (phieu == null)
            {
                TempData["Error"] = "Không tìm thấy phiếu đặt lịch Spa.";
                return RedirectToAction("Index");
            }

            if (!KiemTraTrangThaiHopLe(status))
            {
                TempData["Error"] = "Trạng thái cập nhật không hợp lệ.";
                return RedirectToAction("Index");
            }

            phieu.Status = status.Trim();
            if (string.IsNullOrWhiteSpace(staffNotes))
            {
                phieu.StaffNotes = null;
            }
            else
            {
                phieu.StaffNotes = staffNotes.Trim();
            }
            db.SaveChanges();

            TempData["Success"] = "Đã cập nhật phiếu [" + phieu.BookingCode + "] thành '" + phieu.Status + "'.";
            return RedirectToAction("Index");
        }

        // Tạo mới phiếu đặt lịch Spa trực tiếp từ trang Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Create")]
        public ActionResult TaoPhieuSpa(
            string customerName,
            string phone,
            string email,
            string serviceCode,
            string shoeMaterial,
            int quantity,
            string pickupMethod,
            decimal? totalPrice,
            string status,
            string note,
            string staffNotes)
        {
            string tenKhach = (customerName ?? "").Trim();
            string soDienThoai = Regex.Replace((phone ?? "").Trim(), @"[\s.\-]+", "");

            if (tenKhach.Length < 2 || !Regex.IsMatch(soDienThoai, @"^(0|\+84)[0-9]{8,10}$"))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ tên khách hàng và số điện thoại hợp lệ.";
                return RedirectToAction("Index");
            }

            SpaService dichVu = db.SpaServices.FirstOrDefault(s => s.ServiceCode == serviceCode && s.IsActive);
            if (dichVu == null)
            {
                TempData["Error"] = "Dịch vụ Spa đã chọn không tồn tại.";
                return RedirectToAction("Index");
            }

            int soLuongHopLe = quantity;
            if (soLuongHopLe < 1)
            {
                soLuongHopLe = 1;
            }
            else if (soLuongHopLe > 20)
            {
                soLuongHopLe = 20;
            }

            decimal tongTien = dichVu.Price * soLuongHopLe;
            if (totalPrice.HasValue && totalPrice.Value >= 0m)
            {
                tongTien = totalPrice.Value;
            }

            string trangThai = "Đã tiếp nhận";
            if (KiemTraTrangThaiHopLe(status))
            {
                trangThai = status.Trim();
            }

            string maPhieu = "SPA-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

            ServiceBooking phieu = new ServiceBooking();
            phieu.BookingCode = maPhieu;
            phieu.ServiceId = dichVu.ServiceId;
            phieu.CustomerName = tenKhach;
            phieu.Phone = soDienThoai;
            if (!string.IsNullOrWhiteSpace(email))
            {
                phieu.Email = email.Trim();
            }
            phieu.ServiceName = dichVu.ServiceName;
            if (string.IsNullOrWhiteSpace(shoeMaterial))
            {
                phieu.ShoeMaterial = "Vải / Canvas (chuẩn)";
            }
            else
            {
                phieu.ShoeMaterial = shoeMaterial.Trim();
            }
            phieu.Quantity = soLuongHopLe;
            if (string.IsNullOrWhiteSpace(pickupMethod))
            {
                phieu.PickupMethod = "Khách gửi tại cửa hàng";
            }
            else
            {
                phieu.PickupMethod = pickupMethod.Trim();
            }
            phieu.DiscountAmount = 0m;
            phieu.TotalPrice = tongTien;
            if (!string.IsNullOrWhiteSpace(note))
            {
                phieu.Note = note.Trim();
            }
            phieu.Status = trangThai;
            if (!string.IsNullOrWhiteSpace(staffNotes))
            {
                phieu.StaffNotes = staffNotes.Trim();
            }
            phieu.CreatedDate = DateTime.Now;

            db.ServiceBookings.Add(phieu);
            db.SaveChanges();

            TempData["Success"] = "Đã tạo phiếu đặt lịch Spa [" + phieu.BookingCode + "] thành công!";
            return RedirectToAction("Index");
        }

        // Xóa phiếu đặt lịch Spa khỏi CSDL
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public ActionResult XoaPhieuSpa(int id)
        {
            ServiceBooking phieu = db.ServiceBookings.Find(id);
            if (phieu != null)
            {
                string maPhieu = phieu.BookingCode;
                db.ServiceBookings.Remove(phieu);
                db.SaveChanges();
                TempData["Success"] = "Đã xóa phiếu đặt lịch [" + maPhieu + "].";
            }
            return RedirectToAction("Index");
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
