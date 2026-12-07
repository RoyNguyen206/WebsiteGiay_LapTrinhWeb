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
            // Lấy toàn bộ phiếu đặt lịch để thống kê và lọc
            List<ServiceBooking> tatCaPhieu = db.ServiceBookings.AsNoTracking().ToList();
            List<ServiceBooking> ketQuaLoc = new List<ServiceBooking>();

            string tuKhoa = string.IsNullOrWhiteSpace(search) ? "" : search.Trim().ToLower();
            string locTrangThai = string.IsNullOrWhiteSpace(status) ? "" : status.Trim().ToLower();
            string locHinhThuc = string.IsNullOrWhiteSpace(pickup) ? "" : pickup.Trim().ToLower();
            string kieuSapXep = string.IsNullOrWhiteSpace(sort) ? "newest" : sort.Trim().ToLower();

            int choLienHe = 0;
            int dangXuLy = 0;
            int hoanThanh = 0;
            int daHuy = 0;
            decimal tongDoanhThu = 0m;

            foreach (ServiceBooking b in tatCaPhieu)
            {
                // Tính các số thống kê
                if (b.Status == "Chờ liên hệ") choLienHe++;
                else if (b.Status == "Đã tiếp nhận" || b.Status == "Đang xử lý") dangXuLy++;
                else if (b.Status == "Hoàn thành")
                {
                    hoanThanh++;
                    tongDoanhThu += b.TotalPrice;
                }
                else if (b.Status == "Đã hủy") daHuy++;

                // Kiểm tra điều kiện tìm kiếm từ khóa
                bool khopTuKhoa = true;
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    string ma = (b.BookingCode ?? "").ToLower();
                    string ten = (b.CustomerName ?? "").ToLower();
                    string sdt = (b.Phone ?? "").ToLower();
                    string dv = (b.ServiceName ?? "").ToLower();
                    khopTuKhoa = ma.Contains(tuKhoa) || ten.Contains(tuKhoa) || sdt.Contains(tuKhoa) || dv.Contains(tuKhoa);
                }

                // Kiểm tra điều kiện lọc trạng thái
                bool khopTrangThai = true;
                if (!string.IsNullOrEmpty(locTrangThai) && locTrangThai != "all")
                {
                    khopTrangThai = (b.Status ?? "").Trim().ToLower() == locTrangThai;
                }

                // Kiểm tra điều kiện lọc hình thức nhận giày
                bool khopHinhThuc = true;
                if (!string.IsNullOrEmpty(locHinhThuc) && locHinhThuc != "all")
                {
                    string hinhThuc = (b.PickupMethod ?? "").ToLower();
                    khopHinhThuc = hinhThuc.Contains(locHinhThuc);
                }

                if (khopTuKhoa && khopTrangThai && khopHinhThuc)
                {
                    ketQuaLoc.Add(b);
                }
            }

            // Sắp xếp danh sách kết quả
            List<ServiceBooking> ketQuaSapXep;
            if (kieuSapXep == "oldest")
            {
                ketQuaSapXep = ketQuaLoc.OrderBy(b => b.CreatedDate).ToList();
            }
            else if (kieuSapXep == "price-desc")
            {
                ketQuaSapXep = ketQuaLoc.OrderByDescending(b => b.TotalPrice).ToList();
            }
            else if (kieuSapXep == "price-asc")
            {
                ketQuaSapXep = ketQuaLoc.OrderBy(b => b.TotalPrice).ToList();
            }
            else
            {
                ketQuaSapXep = ketQuaLoc.OrderByDescending(b => b.CreatedDate).ToList();
            }

            AdminSpaIndexViewModel model = new AdminSpaIndexViewModel();
            model.Bookings = ketQuaSapXep;
            model.Services = db.SpaServices.AsNoTracking().Where(s => s.IsActive).OrderBy(s => s.DisplayOrder).ToList();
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
            phieu.StaffNotes = string.IsNullOrWhiteSpace(staffNotes) ? null : staffNotes.Trim();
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

            int soLuongHopLe = quantity < 1 ? 1 : Math.Min(quantity, 20);
            decimal tongTien = dichVu.Price * soLuongHopLe;
            if (totalPrice.HasValue && totalPrice.Value >= 0m)
            {
                tongTien = totalPrice.Value;
            }

            string trangThai = KiemTraTrangThaiHopLe(status) ? status.Trim() : "Đã tiếp nhận";
            string maPhieu = "SPA-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(1000, 9999);

            ServiceBooking phieu = new ServiceBooking();
            phieu.BookingCode = maPhieu;
            phieu.ServiceId = dichVu.ServiceId;
            phieu.CustomerName = tenKhach;
            phieu.Phone = soDienThoai;
            phieu.Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim();
            phieu.ServiceName = dichVu.ServiceName;
            phieu.ShoeMaterial = string.IsNullOrWhiteSpace(shoeMaterial) ? "Vải / Canvas (chuẩn)" : shoeMaterial.Trim();
            phieu.Quantity = soLuongHopLe;
            phieu.PickupMethod = string.IsNullOrWhiteSpace(pickupMethod) ? "Khách gửi tại cửa hàng" : pickupMethod.Trim();
            phieu.DiscountAmount = 0m;
            phieu.TotalPrice = tongTien;
            phieu.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            phieu.Status = trangThai;
            phieu.StaffNotes = string.IsNullOrWhiteSpace(staffNotes) ? null : staffNotes.Trim();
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
