using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Website_Giay.Models
{
    public class CartItem
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string AnhBia { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string MauSac { get; set; }
        public string KichThuoc { get; set; }
        public int TonKho { get; set; }

        public decimal ThanhTien
        {
            get { return Gia * SoLuong; }
        }

        public CartItem()
        {
        }

        // Khởi tạo 1 dòng sản phẩm trong giỏ từ mã sản phẩm trong CSDL
        public CartItem(int id, string color = null, string size = null, int quantity = 1)
        {
            using (ShoeStoreDBEntities db = new ShoeStoreDBEntities())
            {
                // Tìm sản phẩm đang bán theo ProductId
                Product sp = db.Products
                    .Include(p => p.ProductColors)
                    .Include(p => p.ProductSizes)
                    .FirstOrDefault(x => x.ProductId == id && x.IsActive == true);

                if (sp == null)
                {
                    return;
                }

                // Lấy màu đã chọn (nếu chưa chọn thì lấy màu đầu tiên)
                string mauChon = "";
                if (!string.IsNullOrWhiteSpace(color))
                {
                    mauChon = color.Trim();
                }
                else if (sp.ProductColors != null && sp.ProductColors.Count > 0)
                {
                    mauChon = sp.ProductColors.First().ColorName;
                }
                else
                {
                    mauChon = "Mặc định";
                }

                // Lấy size đã chọn (nếu chưa chọn thì lấy size đầu tiên)
                string sizeChon = "";
                if (!string.IsNullOrWhiteSpace(size))
                {
                    sizeChon = size.Trim();
                }
                else if (sp.ProductSizes != null && sp.ProductSizes.Count > 0)
                {
                    sizeChon = sp.ProductSizes.First().SizeValue;
                }
                else
                {
                    sizeChon = "Free size";
                }

                // Lấy ảnh theo màu nếu có, không thì dùng ảnh chính của sản phẩm
                string anh = sp.ImageUrl;
                if (sp.ProductColors != null)
                {
                    foreach (ProductColor c in sp.ProductColors)
                    {
                        if (string.Equals(c.ColorName?.Trim(), mauChon, StringComparison.OrdinalIgnoreCase))
                        {
                            if (!string.IsNullOrWhiteSpace(c.ImageUrl))
                            {
                                anh = c.ImageUrl;
                            }
                            break;
                        }
                    }
                }
                if (string.IsNullOrWhiteSpace(anh))
                {
                    anh = "~/assets/img/default.png";
                }

                // Kiểm tra số lượng không vượt quá tồn kho
                int tonKho = sp.Stock ?? 0;
                int soLuongHopLe = quantity > 0 ? quantity : 1;
                if (tonKho > 0 && soLuongHopLe > tonKho)
                {
                    soLuongHopLe = tonKho;
                }

                // Gán thông tin vào đối tượng CartItem
                MaSP = sp.ProductId;
                TenSP = sp.ProductName;
                AnhBia = anh;
                Gia = sp.Price;
                SoLuong = soLuongHopLe;
                MauSac = mauChon;
                KichThuoc = sizeChon;
                TonKho = tonKho;
            }
        }
    }
}
