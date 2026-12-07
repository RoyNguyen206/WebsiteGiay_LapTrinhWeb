using System;
using System.Collections.Generic;
using System.Linq;

namespace Website_Giay.Models
{
    public class Cart
    {
        public List<CartItem> List { get; set; }

        public Cart()
        {
            List = new List<CartItem>();
        }

        // Đếm số dòng sản phẩm khác nhau trong giỏ
        public int SLDon()
        {
            return List.Count;
        }

        // Tính tổng số lượng đôi giày trong giỏ
        public int TongSoLuong()
        {
            return List.Sum(x => x.SoLuong);
        }

        // Tính tổng tiền hàng (chưa gồm phí ship)
        public decimal TongThanhTien()
        {
            return List.Sum(x => x.ThanhTien);
        }

        // Phí ship: miễn phí cho đơn từ 2.000.000đ, dưới 2.000.000đ tính 30.000đ
        public decimal PhiVanChuyen()
        {
            decimal tienHang = TongThanhTien();
            if (tienHang > 0 && tienHang < 2000000m)
            {
                return 30000m;
            }
            return 0m;
        }

        // Tổng tiền cần thanh toán = Tiền hàng + Phí ship
        public decimal TongThanhToan()
        {
            return TongThanhTien() + PhiVanChuyen();
        }

        // Tìm sản phẩm trong giỏ theo mã, màu sắc và kích thước
        private CartItem TimSanPham(int id, string color = null, string size = null)
        {
            string mauTim = string.IsNullOrWhiteSpace(color) ? "" : color.Trim().ToLower();
            string sizeTim = string.IsNullOrWhiteSpace(size) ? "" : size.Trim().ToLower();

            foreach (CartItem item in List)
            {
                if (item.MaSP != id)
                {
                    continue;
                }

                string mauItem = string.IsNullOrWhiteSpace(item.MauSac) ? "" : item.MauSac.Trim().ToLower();
                string sizeItem = string.IsNullOrWhiteSpace(item.KichThuoc) ? "" : item.KichThuoc.Trim().ToLower();

                bool khopMau = string.IsNullOrEmpty(mauTim) || mauItem == mauTim;
                bool khopSize = string.IsNullOrEmpty(sizeTim) || sizeItem == sizeTim;

                if (khopMau && khopSize)
                {
                    return item;
                }
            }

            return null;
        }

        // Thêm sản phẩm vào giỏ hàng
        // Trả về: 1 = thành công, 0 = vượt tồn kho, -1 = sản phẩm không hợp lệ / hết hàng
        public int ThemVaoGioHang(int id, string color = null, string size = null, int quantity = 1)
        {
            int soLuongThem = quantity > 0 ? quantity : 1;

            CartItem sp = TimSanPham(id, color, size);
            if (sp == null)
            {
                CartItem itemMoi = new CartItem(id, color, size, soLuongThem);
                if (itemMoi.MaSP <= 0 || itemMoi.TonKho <= 0)
                {
                    return -1;
                }

                // Kiểm tra lại xem màu/size mặc định vừa lấy có trùng sản phẩm đã có trong giỏ chưa
                CartItem spTrung = TimSanPham(itemMoi.MaSP, itemMoi.MauSac, itemMoi.KichThuoc);
                if (spTrung != null)
                {
                    int tongMoi = spTrung.SoLuong + soLuongThem;
                    spTrung.TonKho = itemMoi.TonKho;
                    spTrung.SoLuong = spTrung.TonKho > 0 ? Math.Min(tongMoi, spTrung.TonKho) : tongMoi;
                    return 1;
                }

                List.Add(itemMoi);
                return 1;
            }

            // Nếu đã đạt tồn kho tối đa thì báo 0
            if (sp.TonKho > 0 && sp.SoLuong >= sp.TonKho)
            {
                return 0;
            }

            int soLuongMoi = sp.SoLuong + soLuongThem;
            if (sp.TonKho > 0 && soLuongMoi > sp.TonKho)
            {
                soLuongMoi = sp.TonKho;
            }
            sp.SoLuong = soLuongMoi;
            return 1;
        }

        // Tăng số lượng thêm 1
        public int Tang(int id, string color = null, string size = null)
        {
            CartItem sp = TimSanPham(id, color, size);
            if (sp == null)
            {
                return -1;
            }

            if (sp.TonKho > 0 && sp.SoLuong >= sp.TonKho)
            {
                return 0;
            }

            sp.SoLuong++;
            return 1;
        }

        // Giảm số lượng đi 1 (về 0 thì xóa khỏi giỏ)
        public int Giam(int id, string color = null, string size = null)
        {
            CartItem sp = TimSanPham(id, color, size);
            if (sp == null)
            {
                return -1;
            }

            sp.SoLuong--;
            if (sp.SoLuong <= 0)
            {
                List.Remove(sp);
            }
            return 1;
        }

        // Cập nhật số lượng trực tiếp (dùng cho nút nhập/tăng/giảm AJAX)
        public int CapNhatSoLuong(int id, string color, string size, int quantity)
        {
            CartItem sp = TimSanPham(id, color, size);
            if (sp == null)
            {
                return -1;
            }

            if (quantity <= 0)
            {
                List.Remove(sp);
                return 1;
            }

            if (sp.TonKho > 0 && quantity > sp.TonKho)
            {
                sp.SoLuong = sp.TonKho;
            }
            else
            {
                sp.SoLuong = quantity;
            }
            return 1;
        }

        // Xóa 1 sản phẩm khỏi giỏ
        public int Xoa(int id, string color = null, string size = null)
        {
            CartItem sp = TimSanPham(id, color, size);
            if (sp == null)
            {
                return -1;
            }

            List.Remove(sp);
            return 1;
        }

        // Xóa toàn bộ giỏ hàng
        public void XoaTatCa()
        {
            List.Clear();
        }
    }
}
