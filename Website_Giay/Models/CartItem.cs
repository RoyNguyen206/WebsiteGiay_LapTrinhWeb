using System;
using System.Data.Entity;
using System.Linq;
using System.Text;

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
                mauChon = KhoiPhucTenMau(mauChon, sp.ProductColors);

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

        internal static string KhoiPhucTenMau(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
            {
                return color;
            }

            string mauSac = color;
            Encoding windows1252 = Encoding.GetEncoding(1252);
            for (int attempt = 0; attempt < 6; attempt++)
            {
                bool coDauHieuLoiMaHoa =
                    mauSac.IndexOf("Ã", StringComparison.Ordinal) >= 0
                    || mauSac.IndexOf("Â", StringComparison.Ordinal) >= 0
                    || mauSac.IndexOf("áº", StringComparison.Ordinal) >= 0
                    || mauSac.IndexOf("á»", StringComparison.Ordinal) >= 0;
                if (!coDauHieuLoiMaHoa)
                {
                    break;
                }

                string decoded = Encoding.UTF8.GetString(windows1252.GetBytes(mauSac));
                if (decoded.IndexOf('\uFFFD') >= 0 || decoded == mauSac)
                {
                    break;
                }

                mauSac = decoded;
            }

            return mauSac;
        }

        private static string KhoiPhucTenMau(string color, System.Collections.Generic.ICollection<ProductColor> colors)
        {
            if (string.IsNullOrWhiteSpace(color))
            {
                return color;
            }

            string mauSac = color.Trim();
            Encoding windows1252 = Encoding.GetEncoding(1252);
            if (colors != null)
            {
                foreach (ProductColor option in colors)
                {
                    string tenMauChuan = option == null ? null : option.ColorName?.Trim();
                    if (string.IsNullOrWhiteSpace(tenMauChuan))
                    {
                        continue;
                    }

                    string tenMauMaHoa = tenMauChuan;
                    for (int attempt = 0; attempt < 6; attempt++)
                    {
                        if (string.Equals(mauSac, tenMauMaHoa, StringComparison.OrdinalIgnoreCase))
                        {
                            return tenMauChuan;
                        }

                        tenMauMaHoa = windows1252.GetString(Encoding.UTF8.GetBytes(tenMauMaHoa));
                    }
                }
            }

            return KhoiPhucTenMau(mauSac);
        }

        internal static bool CoDauHieuLoiMaHoaTenMau(string color)
        {
            return !string.IsNullOrEmpty(color)
                && (color.IndexOf("Ã", StringComparison.Ordinal) >= 0
                    || color.IndexOf("Â", StringComparison.Ordinal) >= 0
                    || color.IndexOf("áº", StringComparison.Ordinal) >= 0
                    || color.IndexOf("á»", StringComparison.Ordinal) >= 0
                    || color.IndexOf("¡", StringComparison.Ordinal) >= 0
                    || color.IndexOf("º", StringComparison.Ordinal) >= 0
                    || color.IndexOf("¯", StringComparison.Ordinal) >= 0);
        }
    }
}
