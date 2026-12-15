using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Website_Giay.Models;

namespace Website_Giay.Services
{
    // Kết quả sau khi kiểm tra mã giảm giá
    public class VoucherValidationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Voucher Voucher { get; set; }
        public decimal DiscountAmount { get; set; }
        public string ShortLabel { get; set; }
    }

    public static class VoucherService
    {
        // Tạo nhãn ngắn gọn hiển thị lên nút gợi ý (VD: -10%, -50K)
        public static string DinhDangNhanNgan(Voucher v)
        {
            if (v == null)
            {
                return "";
            }

            if (v.DiscountPercent > 0)
            {
                return "-" + v.DiscountPercent + "%";
            }

            if (v.DiscountAmount >= 1000m && v.DiscountAmount % 1000m == 0m)
            {
                return "-" + (v.DiscountAmount / 1000m).ToString("0") + "K";
            }

            return "-" + v.DiscountAmount.ToString("N0") + "đ";
        }

        // Tạo mô tả ngắn về mức giảm
        public static string DinhDangMoTaGiamGia(Voucher v)
        {
            if (v == null)
            {
                return "";
            }

            if (v.DiscountPercent > 0)
            {
                string moTa = "Giảm " + v.DiscountPercent + "%";
                if (v.MaxDiscountAmount.HasValue && v.MaxDiscountAmount.Value > 0m)
                {
                    moTa += " (tối đa " + v.MaxDiscountAmount.Value.ToString("N0") + "đ)";
                }
                return moTa;
            }

            return "Giảm " + v.DiscountAmount.ToString("N0") + "đ";
        }

        // Lấy danh sách các voucher đang còn hiệu lực từ CSDL
        public static List<Voucher> LayDanhSachVoucherHoatDong(ShoeStoreDBEntities db, string scope = null)
        {
            if (db == null)
            {
                return new List<Voucher>();
            }

            DateTime hienTai = DateTime.Now;
            List<Voucher> danhSach = db.Vouchers
                .Where(v => v.IsActive == true
                    && v.StartDate <= hienTai
                    && v.ExpiryDate >= hienTai
                    && v.UsedCount < v.UsageLimit)
                .OrderBy(v => v.VoucherId)
                .ToList();

            if (string.IsNullOrWhiteSpace(scope))
            {
                return danhSach;
            }

            // Lọc theo phạm vi sử dụng (Order / Spa / All) bằng LINQ
            string phamViCanTim = scope.Trim().ToLower();
            return danhSach.Where(v =>
            {
                string phamVi = "order";
                if (!string.IsNullOrWhiteSpace(v.Scope))
                {
                    phamVi = v.Scope.Trim().ToLower();
                }
                return phamVi == phamViCanTim || phamVi == "all";
            }).ToList();
        }

        // Kiểm tra điều kiện mã giảm giá và tính số tiền được giảm
        public static VoucherValidationResult KiemTraVaTinhGiamGia(
            ShoeStoreDBEntities db,
            string rawCode,
            string scope,
            decimal subtotal)
        {
            // Chuẩn hóa mã nhập vào và tìm trong CSDL
            string ma = (rawCode ?? "").Trim().ToUpper();
            if (string.IsNullOrEmpty(ma))
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Vui lòng nhập mã giảm giá."
                };
            }

            if (db == null)
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Không thể kết nối dữ liệu mã giảm giá."
                };
            }

            Voucher voucher = db.Vouchers.FirstOrDefault(v => v.Code.ToUpper() == ma);
            if (voucher == null)
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Mã giảm giá \"" + ma + "\" không tồn tại."
                };
            }

            // Kiểm tra trạng thái kích hoạt (IsActive)
            if (voucher.IsActive == false)
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Mã giảm giá \"" + voucher.Code + "\" hiện đang bị khóa hoặc ngừng áp dụng."
                };
            }

            // Kiểm tra phạm vi áp dụng (Order / Spa / All)
            if (!string.IsNullOrWhiteSpace(scope))
            {
                string phamViVoucher = "order";
                if (!string.IsNullOrWhiteSpace(voucher.Scope))
                {
                    phamViVoucher = voucher.Scope.Trim().ToLower();
                }

                string phamViDich = scope.Trim().ToLower();
                if (phamViVoucher != "all" && phamViVoucher != phamViDich)
                {
                    string tenDichVu = "đơn hàng sản phẩm";
                    if (phamViDich == "spa")
                    {
                        tenDichVu = "dịch vụ Spa giày";
                    }
                    return new VoucherValidationResult
                    {
                        Success = false,
                        Message = "Mã \"" + voucher.Code + "\" không áp dụng cho " + tenDichVu + "."
                    };
                }
            }

            // Kiểm tra ngày áp dụng và số lượt sử dụng còn lại
            DateTime hienTai = DateTime.Now;
            if (voucher.StartDate > hienTai)
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Mã \"" + voucher.Code + "\" chỉ bắt đầu áp dụng từ " + voucher.StartDate.ToString("dd/MM/yyyy") + "."
                };
            }

            if (voucher.ExpiryDate < hienTai)
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Mã \"" + voucher.Code + "\" đã hết hạn sử dụng."
                };
            }

            if (voucher.UsedCount >= voucher.UsageLimit)
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Mã \"" + voucher.Code + "\" đã hết lượt sử dụng."
                };
            }

            // Kiểm tra giá trị đơn tối thiểu
            decimal tienHang = 0m;
            if (subtotal > 0m)
            {
                tienHang = subtotal;
            }
            if (tienHang < voucher.MinOrderAmount)
            {
                return new VoucherValidationResult
                {
                    Success = false,
                    Message = "Đơn tối thiểu " + voucher.MinOrderAmount.ToString("N0") + "đ để áp dụng mã \"" + voucher.Code + "\"."
                };
            }

            // Tính số tiền được giảm (theo % có giới hạn tối đa, hoặc giảm trực tiếp)
            decimal tienGiam = 0m;
            if (voucher.DiscountPercent > 0)
            {
                tienGiam = Math.Round(tienHang * voucher.DiscountPercent / 100m, 0, MidpointRounding.AwayFromZero);
                if (voucher.MaxDiscountAmount.HasValue && voucher.MaxDiscountAmount.Value > 0m)
                {
                    if (tienGiam > voucher.MaxDiscountAmount.Value)
                    {
                        tienGiam = voucher.MaxDiscountAmount.Value;
                    }
                }
                if (tienGiam > tienHang)
                {
                    tienGiam = tienHang;
                }
            }
            else if (voucher.DiscountAmount > 0)
            {
                tienGiam = voucher.DiscountAmount;
                if (tienGiam > tienHang)
                {
                    tienGiam = tienHang;
                }
            }

            string nhanNgan = DinhDangMoTaGiamGia(voucher);

            return new VoucherValidationResult
            {
                Success = true,
                Message = "Áp dụng thành công mã " + voucher.Code + " (" + nhanNgan + ", giảm " + tienGiam.ToString("N0") + "đ).",
                Voucher = voucher,
                DiscountAmount = tienGiam,
                ShortLabel = nhanNgan
            };
        }
    }
}
