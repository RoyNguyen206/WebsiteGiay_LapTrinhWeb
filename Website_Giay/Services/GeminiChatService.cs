using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Website_Giay.Models;

namespace Website_Giay.Services
{
    public class ChatProductCard
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Price { get; set; }
        public string Image { get; set; }
        public string Url { get; set; }
    }

    public class ChatTurn
    {
        public string Role { get; set; }
        public string Text { get; set; }
        public List<ChatProductCard> Products { get; set; } = new List<ChatProductCard>();
    }

    public class GeminiChatResult
    {
        public bool Success { get; set; }
        public string Reply { get; set; }
        public List<ChatProductCard> Products { get; set; } = new List<ChatProductCard>();
    }

    public class GeminiChatService
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private readonly string apiKey;
        private readonly string defaultModel;

        // Đọc API Key và tên model Gemini từ file Web.config
        public GeminiChatService()
        {
            apiKey = (ConfigurationManager.AppSettings["Gemini_ApiKey"] ?? "").Trim();
            string configuredModel = (ConfigurationManager.AppSettings["Gemini_Model"] ?? "").Trim();
            if (string.IsNullOrWhiteSpace(configuredModel))
            {
                defaultModel = "gemini-3.5-flash-lite";
            }
            else
            {
                defaultModel = configuredModel;
            }
        }

        public bool IsConfigured
        {
            get { return !string.IsNullOrWhiteSpace(apiKey); }
        }

        // Gửi câu hỏi tới Gemini AI kèm dữ liệu công khai của cửa hàng trong CSDL
        public async Task<GeminiChatResult> GuiTinNhanAsync(string userMessage, List<ChatTurn> history)
        {
            if (!IsConfigured)
            {
                return new GeminiChatResult
                {
                    Success = false,
                    Reply = "Dạ hệ thống hỗ trợ trực tuyến đang bảo trì kết nối. Anh/chị vui lòng liên hệ hotline **0368 068 274** để được hỗ trợ trực tiếp ạ!"
                };
            }

            if (string.IsNullOrWhiteSpace(userMessage))
            {
                return new GeminiChatResult
                {
                    Success = false,
                    Reply = "Dạ anh/chị hãy nhập nội dung câu hỏi để em hỗ trợ ngay nhé ạ!"
                };
            }

            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

                // Tìm trước tối đa 4 sản phẩm khớp câu hỏi để đính kèm thẻ gợi ý
                List<ChatProductCard> sanPhamGoiY = new List<ChatProductCard>();
                if (CoNenHienThiTheSanPham(userMessage))
                {
                    sanPhamGoiY = TimSanPhamPhuHop(userMessage);
                }

                // Lấy dữ liệu công khai từ CSDL để làm ngữ cảnh cho AI
                string duLieuCuaHang = TaoDuLieuCuaHangTuCSDL();
                string huongDanHeThong = TaoHuongDanHeThong(duLieuCuaHang, sanPhamGoiY);

                // Ghép lịch sử trò chuyện gần nhất (tối đa 10 lượt) và câu hỏi hiện tại
                List<object> noiDungHoiThoai = new List<object>();
                if (history != null && history.Count > 0)
                {
                    int skip = 0;
                    if (history.Count > 10)
                    {
                        skip = history.Count - 10;
                    }

                    foreach (ChatTurn luot in history.Skip(skip).Where(h => !string.IsNullOrWhiteSpace(h.Text)))
                    {
                        string vaiTro = "user";
                        if (luot.Role != null && luot.Role.ToLower() == "model")
                        {
                            vaiTro = "model";
                        }
                        noiDungHoiThoai.Add(new
                        {
                            role = vaiTro,
                            parts = new[] { new { text = luot.Text } }
                        });
                    }
                }

                noiDungHoiThoai.Add(new
                {
                    role = "user",
                    parts = new[] { new { text = userMessage.Trim() } }
                });

                // Gọi Gemini API (có danh sách model dự phòng nếu model chính quá tải)
                List<string> dsModel = new List<string> { defaultModel, "gemini-3.5-flash", "gemini-flash-lite-latest" }
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (string model in dsModel)
                {
                    var payload = new
                    {
                        systemInstruction = new
                        {
                            parts = new[] { new { text = huongDanHeThong } }
                        },
                        contents = noiDungHoiThoai,
                        generationConfig = new
                        {
                            temperature = 0.4,
                            maxOutputTokens = 950
                        }
                    };

                    string endpoint = "https://generativelanguage.googleapis.com/v1beta/models/" + model + ":generateContent";
                    string jsonBody = JsonConvert.SerializeObject(payload);

                    using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, endpoint))
                    {
                        request.Headers.Add("x-goog-api-key", apiKey);
                        request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                        using (HttpResponseMessage response = await httpClient.SendAsync(request))
                        {
                            if (!response.IsSuccessStatusCode)
                            {
                                continue;
                            }

                            string responseText = await response.Content.ReadAsStringAsync();
                            JObject json = DocChuoiJson(responseText);
                            if (json == null) continue;

                            JArray parts = json.SelectToken("candidates[0].content.parts") as JArray;
                            if (parts != null && parts.Count > 0)
                            {
                                StringBuilder sb = new StringBuilder();
                                foreach (JToken part in parts)
                                {
                                    string txt = null;
                                    if (part["text"] != null)
                                    {
                                        txt = part["text"].ToString();
                                    }
                                    if (!string.IsNullOrWhiteSpace(txt))
                                    {
                                        if (sb.Length > 0) sb.AppendLine();
                                        sb.Append(txt);
                                    }
                                }

                                string cauTraLoi = sb.ToString().Trim();
                                if (!string.IsNullOrEmpty(cauTraLoi))
                                {
                                    // Nếu AI từ chối câu hỏi ngoài luồng / bảo mật thì không đính kèm thẻ sản phẩm
                                    List<ChatProductCard> dsThe = sanPhamGoiY;
                                    if (LaCauTraLoiTuChoi(cauTraLoi))
                                    {
                                        dsThe = new List<ChatProductCard>();
                                    }
                                    return new GeminiChatResult
                                    {
                                        Success = true,
                                        Reply = cauTraLoi,
                                        Products = dsThe
                                    };
                                }
                            }
                        }
                    }
                }

                return new GeminiChatResult
                {
                    Success = false,
                    Reply = "Dạ hiện trợ lý AI đang quá tải nhẹ. Anh/chị vui lòng thử lại sau ít giây hoặc liên hệ hotline **0368 068 274** nhé ạ!"
                };
            }
            catch
            {
                return new GeminiChatResult
                {
                    Success = false,
                    Reply = "Dạ kết nối tới hệ thống AI đang tạm gián đoạn. Anh/chị vui lòng thử lại sau hoặc gọi hotline **0368 068 274** ạ!"
                };
            }
        }

        private static bool LaCauTraLoiTuChoi(string reply)
        {
            string lower = (reply ?? "").ToLower();
            return lower.Contains("chỉ chuyên hỗ trợ")
                || lower.Contains("ngoài phạm vi")
                || lower.Contains("lý do bảo mật")
                || lower.Contains("không thể cung cấp thông tin cá nhân");
        }

        // Kiểm tra câu hỏi có đang hỏi mua/tìm sản phẩm không
        private bool CoNenHienThiTheSanPham(string userMessage)
        {
            string q = (userMessage ?? "").Trim().ToLower();
            if (string.IsNullOrEmpty(q)) return false;

            string[] tuKhoaBaoMat =
            {
                "mật khẩu", "password", "tài khoản", "user", "khách hàng khác", "đơn hàng của tôi",
                "kiểm tra đơn", "api key", "sql", "database", "bảng dữ liệu"
            };
            if (tuKhoaBaoMat.Any(k => q.Contains(k)))
            {
                return false;
            }

            string[] tuKhoaSanPham =
            {
                "giày", "sneaker", "nike", "adidas", "jordan", "converse", "puma", "new balance",
                "dép", "nón", "mũ", "balo", "túi", "phụ kiện", "chạy bộ", "bóng rổ", "golf",
                "mua", "tìm", "mẫu", "giá", "gợi ý", "tư vấn", "size", "sản phẩm"
            };
            return tuKhoaSanPham.Any(k => q.Contains(k));
        }

        // Lọc ra tối đa 4 sản phẩm phù hợp để hiển thị dạng thẻ bấm xem chi tiết
        private List<ChatProductCard> TimSanPhamPhuHop(string userMessage)
        {
            try
            {
                string q = (userMessage ?? "").Trim().ToLower();

                using (ShoeStoreDBEntities db = new ShoeStoreDBEntities())
                {
                    IQueryable<Product> query = db.Products
                        .Include(p => p.Brand)
                        .Include(p => p.Category)
                        .Where(p => p.IsActive == true && (p.Stock ?? 0) > 0);

                    // Lọc theo thương hiệu nếu khách có nhắc đến
                    string[] dsHang = { "nike", "adidas", "converse", "puma", "new balance" };
                    foreach (string hang in dsHang)
                    {
                        if (q.Contains(hang))
                        {
                            string tenHang = hang;
                            query = query.Where(p => p.Brand != null && p.Brand.BrandName.ToLower().Contains(tenHang));
                            break;
                        }
                    }

                    // Lọc theo danh mục sản phẩm
                    if (q.Contains("dép") || q.Contains("slide") || q.Contains("mule"))
                    {
                        query = query.Where(p => p.Category != null && p.Category.CategoryName == "Dép");
                    }
                    else if (q.Contains("nón") || q.Contains("mũ") || q.Contains("cap") || q.Contains("bucket"))
                    {
                        query = query.Where(p => p.Category != null && p.Category.CategoryName == "Nón");
                    }
                    else if (q.Contains("balo") || q.Contains("túi") || q.Contains("phụ kiện"))
                    {
                        query = query.Where(p => p.Category != null && p.Category.CategoryName == "Phụ kiện");
                    }
                    else if (q.Contains("giày") || q.Contains("sneaker") || q.Contains("chạy bộ") || q.Contains("bóng rổ"))
                    {
                        query = query.Where(p => p.Category != null && p.Category.CategoryName == "Giày");
                    }

                    // Lọc theo nhu cầu chạy bộ / bóng rổ
                    if (q.Contains("chạy bộ") || q.Contains("running"))
                    {
                        query = query.Where(p => p.ProductName.ToLower().Contains("run")
                            || p.ProductName.ToLower().Contains("adizero")
                            || p.ProductName.ToLower().Contains("ultraboost")
                            || (p.ProductType != null && p.ProductType.ToLower().Contains("chạy")));
                    }
                    else if (q.Contains("bóng rổ") || q.Contains("jordan") || q.Contains("basketball"))
                    {
                        query = query.Where(p => p.ProductName.ToLower().Contains("jordan")
                            || p.ProductName.ToLower().Contains("sabrina")
                            || (p.ProductType != null && p.ProductType.ToLower().Contains("bóng rổ")));
                    }

                    // Lọc theo tầm giá ("dưới X triệu" / "trên X triệu")
                    Match underMatch = Regex.Match(q, @"dưới\s*([0-9]+(?:[\.,][0-9]+)?)\s*(?:triệu|tr)");
                    if (underMatch.Success)
                    {
                        decimal maxMil;
                        if (decimal.TryParse(underMatch.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out maxMil))
                        {
                            decimal maxPrice = maxMil * 1000000m;
                            query = query.Where(p => p.Price <= maxPrice);
                        }
                    }

                    Match overMatch = Regex.Match(q, @"trên\s*([0-9]+(?:[\.,][0-9]+)?)\s*(?:triệu|tr)");
                    if (overMatch.Success)
                    {
                        decimal minMil;
                        if (decimal.TryParse(overMatch.Groups[1].Value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out minMil))
                        {
                            decimal minPrice = minMil * 1000000m;
                            query = query.Where(p => p.Price >= minPrice);
                        }
                    }

                    List<Product> dsKetQua = query
                        .OrderByDescending(p => p.IsFeatured)
                        .ThenByDescending(p => p.Rating)
                        .ThenByDescending(p => p.ReviewCount)
                        .Take(4)
                        .ToList();

                    if (dsKetQua.Count == 0)
                    {
                        dsKetQua = db.Products
                            .Include(p => p.Brand)
                            .Where(p => p.IsActive == true && (p.Stock ?? 0) > 0)
                            .OrderByDescending(p => p.IsFeatured)
                            .ThenByDescending(p => p.Rating)
                            .Take(4)
                            .ToList();
                    }

                    return dsKetQua.Select(p =>
                    {
                        string tenHang = "SoleStyle";
                        if (p.Brand != null)
                        {
                            tenHang = p.Brand.BrandName;
                        }

                        string hinhAnh = "~/assets/img/default.png";
                        if (!string.IsNullOrWhiteSpace(p.ImageUrl))
                        {
                            hinhAnh = p.ImageUrl;
                        }

                        return new ChatProductCard
                        {
                            Id = p.ProductId,
                            Name = p.ProductName,
                            Brand = tenHang,
                            Price = p.Price.ToString("N0") + "đ",
                            Image = hinhAnh,
                            Url = "/Product/Detail/" + p.ProductId
                        };
                    }).ToList();
                }
            }
            catch
            {
                return new List<ChatProductCard>();
            }
        }

        // Đọc toàn bộ dữ liệu công khai từ CSDL để AI nắm thông tin cửa hàng
        private string TaoDuLieuCuaHangTuCSDL()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== THÔNG TIN CỬA HÀNG SOLESTYLE ===");
            sb.AppendLine("Tên cửa hàng: SoleStyle - Only Real (FOOTGEAR H)");
            sb.AppendLine("Địa chỉ: 140 Lê Trọng Tấn, Tây Thạnh, Tân Phú, TP. Hồ Chí Minh");
            sb.AppendLine("Hotline: 0368 068 274 | Email: solestyle.cskh@gmail.com | Giờ mở cửa: 10:00 - 22:00 mỗi ngày");
            sb.AppendLine("Chính sách: Cam kết chính hãng 100% (đền bù gấp đôi nếu phát hiện hàng giả); hỗ trợ đổi size/đổi hàng trong 7 ngày (còn tem mác, chưa sử dụng, còn hóa đơn); kiểm tra hàng trước khi thanh toán.");
            sb.AppendLine("Vận chuyển & Thanh toán: Miễn phí vận chuyển toàn quốc cho đơn từ 2.000.000đ; đơn dưới 2.000.000đ phí ship 30.000đ. Hỗ trợ COD và chuyển khoản VietQR trực tuyến qua PayOS.");
            sb.AppendLine("Các trang chính: Trang chủ (/), Sản phẩm (/Product), Spa giày (/Spa), Giỏ hàng (/Cart), Thanh toán (/Cart/Checkout), Hồ sơ & Đơn hàng cá nhân (/Account/Profile).");
            sb.AppendLine();

            try
            {
                // Chỉ truy vấn các bảng công khai không nhạy cảm.
                // Tuyệt đối KHÔNG truy vấn Users, Orders, OrderDetails, ServiceBookings, Payments.
                using (ShoeStoreDBEntities db = new ShoeStoreDBEntities())
                {
                    List<Brand> dsHang = db.Brands.OrderBy(b => b.BrandName).ToList();
                    sb.AppendLine("=== THƯƠNG HIỆU (Brands) ===");
                    foreach (Brand b in dsHang)
                    {
                        sb.AppendLine("- " + b.BrandName + ": " + b.Description);
                    }
                    sb.AppendLine();

                    List<Category> dsDanhMuc = db.Categories.OrderBy(c => c.CategoryId).ToList();
                    sb.AppendLine("=== DANH MỤC (Categories) ===");
                    foreach (Category c in dsDanhMuc)
                    {
                        sb.AppendLine("- " + c.CategoryName + ": " + c.Description);
                    }
                    sb.AppendLine();

                    List<Promotion> dsKhuyenMai = db.Promotions
                        .Where(p => p.IsActive)
                        .OrderBy(p => p.DisplayOrder)
                        .ToList();
                    sb.AppendLine("=== KHUYẾN MÃI & SỰ KIỆN (Promotions) ===");
                    foreach (Promotion pr in dsKhuyenMai)
                    {
                        string thoiGian = "";
                        if (pr.StartDate.HasValue || pr.EndDate.HasValue)
                        {
                            string tuNgay = "nay";
                            if (pr.StartDate.HasValue)
                            {
                                tuNgay = pr.StartDate.Value.ToString("dd/MM/yyyy");
                            }

                            string denNgay = "khi hết ưu đãi";
                            if (pr.EndDate.HasValue)
                            {
                                denNgay = pr.EndDate.Value.ToString("dd/MM/yyyy");
                            }
                            thoiGian = " (Từ " + tuNgay + " đến " + denNgay + ")";
                        }
                        sb.AppendLine("- " + pr.Title + thoiGian + ": " + pr.Description);
                    }
                    sb.AppendLine();

                    List<Product> dsSanPham = db.Products
                        .Include(p => p.Brand)
                        .Include(p => p.Category)
                        .Include(p => p.ProductColors)
                        .Include(p => p.ProductSizes)
                        .Where(p => p.IsActive == true)
                        .OrderBy(p => p.ProductId)
                        .ToList();

                    sb.AppendLine("=== DANH SÁCH SẢN PHẨM (" + dsSanPham.Count + " sản phẩm) ===");
                    foreach (Product p in dsSanPham)
                    {
                        string hang = "";
                        if (p.Brand != null)
                        {
                            hang = p.Brand.BrandName;
                        }

                        string danhMuc = "";
                        if (p.Category != null)
                        {
                            danhMuc = p.Category.CategoryName;
                        }

                        string giaCu = "";
                        if (p.OldPrice > p.Price && p.OldPrice > 0)
                        {
                            giaCu = " | Giá cũ: " + p.OldPrice.ToString("N0") + "đ";
                        }

                        string mauSac = "Mặc định";
                        if (p.ProductColors != null && p.ProductColors.Count > 0)
                        {
                            mauSac = string.Join(", ", p.ProductColors.Select(c => c.ColorName));
                        }

                        string kichThuoc = "Free size";
                        if (p.ProductSizes != null && p.ProductSizes.Count > 0)
                        {
                            kichThuoc = string.Join(", ", p.ProductSizes.Select(s => s.SizeValue));
                        }

                        sb.AppendLine(
                            "[ID:" + p.ProductId + "] " + p.ProductName
                            + " | Hãng: " + hang
                            + " | Danh mục: " + danhMuc
                            + " | Đối tượng: " + p.TargetAudience
                            + " | Loại: " + p.ProductType
                            + " | Giá: " + p.Price.ToString("N0") + "đ" + giaCu
                            + " | Kho: " + (p.Stock ?? 0)
                            + " | Đánh giá: " + (p.Rating ?? 0).ToString("0.0") + "/5 (" + (p.ReviewCount ?? 0) + " lượt)"
                            + " | Màu: " + mauSac
                            + " | Size: " + kichThuoc
                            + " | Link: [" + p.ProductName + "](/Product/Detail/" + p.ProductId + ")"
                            + " | Mô tả: " + p.Description);
                    }
                    sb.AppendLine();

                    List<SpaService> dsSpa = db.SpaServices
                        .Where(s => s.IsActive)
                        .OrderBy(s => s.DisplayOrder)
                        .ToList();

                    sb.AppendLine("=== DỊCH VỤ SPA & CHĂM SÓC GIÀY (SpaServices) ===");
                    foreach (SpaService s in dsSpa)
                    {
                        string gia = "Miễn phí";
                        if (s.Price > 0)
                        {
                            gia = s.Price.ToString("N0") + "đ";
                        }
                        sb.AppendLine("- " + s.ServiceName + " (" + s.ServiceCode + "): Giá từ " + gia + " | Thời gian: " + s.Duration + " | " + s.Description + " | Link đặt lịch: [Đặt lịch Spa giày](/Spa)");
                    }
                    sb.AppendLine();

                    // Mã giảm giá đang áp dụng - đọc trực tiếp từ CSDL (dbo.Vouchers)
                    List<Voucher> dsVoucher = VoucherService.LayDanhSachVoucherHoatDong(db, null);
                    sb.AppendLine("=== MÃ GIẢM GIÁ ĐANG ÁP DỤNG (Vouchers) ===");
                    if (dsVoucher.Count == 0)
                    {
                        sb.AppendLine("- Hiện chưa có mã giảm giá nào đang áp dụng.");
                    }
                    foreach (Voucher v in dsVoucher)
                    {
                        string phamVi = "Đơn mua hàng";
                        if (v.Scope != null && v.Scope.Trim().ToLower() == "spa") phamVi = "Dịch vụ Spa giày";
                        else if (v.Scope != null && v.Scope.Trim().ToLower() == "all") phamVi = "Tất cả (đơn hàng & Spa)";

                        string mucGiam = "Giảm " + v.DiscountAmount.ToString("N0") + "đ";
                        if (v.DiscountPercent > 0)
                        {
                            mucGiam = "Giảm " + v.DiscountPercent + "%";
                        }

                        string donToiThieu = "";
                        if (v.MinOrderAmount > 0)
                        {
                            donToiThieu = " | Đơn tối thiểu: " + v.MinOrderAmount.ToString("N0") + "đ";
                        }

                        string giamToiDa = "";
                        if (v.MaxDiscountAmount.HasValue && v.MaxDiscountAmount.Value > 0)
                        {
                            giamToiDa = " | Giảm tối đa: " + v.MaxDiscountAmount.Value.ToString("N0") + "đ";
                        }

                        sb.AppendLine("- Mã **" + v.Code + "** (" + phamVi + "): " + mucGiam + donToiThieu + giamToiDa + " | HSD: " + v.ExpiryDate.ToString("dd/MM/yyyy") + " | " + v.Description);
                    }
                }
            }
            catch
            {
                sb.AppendLine("(Một phần dữ liệu chi tiết tạm thời chưa tải được.)");
            }

            return sb.ToString();
        }

        // Tạo lời nhắc vai trò và quy tắc bắt buộc cho AI
        private string TaoHuongDanHeThong(string storeContext, List<ChatProductCard> matchedProducts)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Bạn là **Chuyên viên tư vấn AI chính thức** của cửa hàng giày chính hãng **SoleStyle**.");
            sb.AppendLine();
            sb.AppendLine("PHONG CÁCH TRẢ LỜI (GIỐNG TƯ VẤN VIÊN CHUYÊN NGHIỆP):");
            sb.AppendLine("- Xưng hô lịch sự, thân thiện: \"Dạ em chào anh/chị...\", \"SoleStyle xin phép hỗ trợ mình ạ...\".");
            sb.AppendLine("- Trình bày bằng tiếng Việt gãy gọn, rõ ràng, dùng gạch đầu dòng `-` và **in đậm** tên sản phẩm, giá tiền, điểm nổi bật để khách dễ đọc.");
            sb.AppendLine("- Khi tư vấn sản phẩm cụ thể, LUÔN viết link chuẩn dạng `[Tên sản phẩm](/Product/Detail/{id})`, không bao giờ viết link lỗi.");
            sb.AppendLine("- Khi tư vấn về vệ sinh/phục hồi/custom giày, luôn kèm link `[Đặt lịch Spa giày](/Spa)`.");
            sb.AppendLine();
            sb.AppendLine("BẢNG HƯỚNG DẪN SIZE GIÀY CHUẨN (EU):");
            sb.AppendLine("- 22-22.5cm: Size 36 | 23cm: Size 37 | 23.5-24cm: Size 38 | 24.5cm: Size 39 | 25cm: Size 40 | 25.5cm: Size 41 | 26cm: Size 42 | 26.5cm: Size 43 | 27cm: Size 44.");
            sb.AppendLine("- Lời khuyên: Giày Nike / Jordan có form ôm, chân bè nên tăng 0.5 đến 1 size. Giày Adidas thường chuẩn size (True to Size).");
            sb.AppendLine();
            sb.AppendLine("QUY TẮC BẮT BUỘC:");
            sb.AppendLine("1. CHỈ TRẢ LỜI CÂU HỎI LIÊN QUAN ĐẾN WEBSITE SOLESTYLE: sản phẩm, giá, màu, size, tồn kho, chọn size, dịch vụ Spa giày, khuyến mãi, đổi trả, giao hàng, giỏ hàng, thanh toán (COD/PayOS) và liên hệ cửa hàng.");
            sb.AppendLine("2. TỪ CHỐI KHÉO CÂU HỎI NGOÀI LUỒNG: Nếu khách hỏi chủ đề không liên quan (viết code, giải toán, bài tập, thời tiết, tin tức, chính trị, y tế, nấu ăn...), TUYỆT ĐỐI KHÔNG giải đáp nội dung đó. Hãy từ chối khéo léo, lịch sự rằng em chỉ chuyên hỗ trợ tư vấn sản phẩm, dịch vụ Spa giày và mua sắm tại SoleStyle, rồi gợi ý khách hỏi về mẫu giày hoặc dịch vụ Spa.");
            sb.AppendLine("3. BẢO MẬT TUYỆT ĐỐI: Không bao giờ cung cấp mật khẩu, danh sách tài khoản/người dùng, thông tin đơn hàng hay phiếu Spa của khách hàng khác, API key, tên bảng CSDL hay câu lệnh SQL. Nếu khách muốn xem đơn hàng của chính mình, mời khách đăng nhập và kiểm tra tại [Hồ sơ cá nhân](/Account/Profile).");
            sb.AppendLine("4. CHÍNH XÁC 100%: Chỉ giới thiệu sản phẩm và dịch vụ có thật trong DỮ LIỆU WEBSITE dưới đây, tuyệt đối không tự bịa sản phẩm hoặc giá.");
            sb.AppendLine();

            if (matchedProducts != null && matchedProducts.Count > 0)
            {
                sb.AppendLine("CÁC SẢN PHẨM KHỚP NHẤT HIỆN ĐƯỢC ĐÍNH KÈM THẺ SẢN PHẨM CHO KHÁCH:");
                foreach (ChatProductCard p in matchedProducts)
                {
                    sb.AppendLine("- " + p.Name + " (" + p.Brand + ") | Giá: " + p.Price + " | Link: [" + p.Name + "](" + p.Url + ")");
                }
                sb.AppendLine();
            }

            sb.AppendLine("DỮ LIỆU WEBSITE HIỆN TẠI:");
            sb.AppendLine(storeContext);
            return sb.ToString();
        }

        private static JObject DocChuoiJson(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return null;
            try
            {
                return JObject.Parse(content);
            }
            catch
            {
                return null;
            }
        }
    }
}
