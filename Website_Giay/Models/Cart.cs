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

        public int SLDon()
        {
            return List.Count;
        }

        public int TongSoLuong()
        {
            return List.Sum(x => x.SoLuong);
        }

        public decimal TongThanhTien()
        {
            return List.Sum(x => x.ThanhTien);
        }

        public decimal PhiVanChuyen()
        {
            decimal tienHang = TongThanhTien();
            if (tienHang > 0 && tienHang < 2000000m)
            {
                return 30000m;
            }
            return 0m;
        }

        public decimal TongThanhToan()
        {
            return TongThanhTien() + PhiVanChuyen();
        }

        private CartItem TimSanPham(int id, string color = null, string size = null)
        {
            string mauTim = "";
            if (!string.IsNullOrWhiteSpace(color))
            {
                mauTim = color.Trim().ToLower();
            }

            string sizeTim = "";
            if (!string.IsNullOrWhiteSpace(size))
            {
                sizeTim = size.Trim().ToLower();
            }

            return List.FirstOrDefault(item =>
                item.MaSP == id
                && (string.IsNullOrEmpty(mauTim) || (item.MauSac ?? "").Trim().ToLower() == mauTim)
                && (string.IsNullOrEmpty(sizeTim) || (item.KichThuoc ?? "").Trim().ToLower() == sizeTim));
        }

        // Thêm sản phẩm vào giỏ hàng
        // Trả về: 1 = thành công, 0 = vượt tồn kho, -1 = sản phẩm không hợp lệ / hết hàng
        public int ThemVaoGioHang(int id, string color = null, string size = null, int quantity = 1)
        {
            int soLuongThem = 1;
            if (quantity > 0)
            {
                soLuongThem = quantity;
            }

            CartItem sp = TimSanPham(id, color, size);
            if (sp == null)
            {
                CartItem itemMoi = new CartItem(id, color, size, soLuongThem);
                if (itemMoi.MaSP <= 0 || itemMoi.TonKho <= 0)
                {
                    return -1;
                }

                CartItem spTrung = TimSanPham(itemMoi.MaSP, itemMoi.MauSac, itemMoi.KichThuoc);
                if (spTrung != null)
                {
                    int tongMoi = spTrung.SoLuong + soLuongThem;
                    spTrung.TonKho = itemMoi.TonKho;
                    if (spTrung.TonKho > 0 && tongMoi > spTrung.TonKho)
                    {
                        spTrung.SoLuong = spTrung.TonKho;
                    }
                    else
                    {
                        spTrung.SoLuong = tongMoi;
                    }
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

        public void XoaTatCa()
        {
            List.Clear();
        }
    }
}
