using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Website_Giay.Models;
using Website_Giay.Services;
using Website_Giay.ViewModels;

namespace Website_Giay.Controllers
{
    public class AdminController : Controller
    {
        private ShoeStoreDBEntities db = new ShoeStoreDBEntities();

        // Dữ liệu mẫu lưu trữ trong bộ nhớ cho các chức năng mở rộng
        private static List<AdminReviewViewModel> staticReviews = null;
        private static List<AdminBannerViewModel> staticBanners = null;
        private static List<AdminContactViewModel> staticContacts = null;
        private static AdminWebsiteSettingsViewModel staticSettings = null;

        public AdminController()
        {
            // Khởi tạo dữ liệu mẫu lần đầu nếu chưa có
            if (staticReviews == null)
            {
                staticReviews = new List<AdminReviewViewModel>
                {
                    new AdminReviewViewModel { ReviewId = 1, CustomerName = "Nguyễn Văn An", ProductName = "Nike Air Force 1 '07", Rating = 5, Comment = "Giày đi rất êm, form đẹp chuẩn size, giao hàng cực nhanh!", CreatedDate = DateTime.Now.AddDays(-2), IsApproved = true },
                    new AdminReviewViewModel { ReviewId = 2, CustomerName = "Trần Thị Bình", ProductName = "Adidas Ultraboost Light", Rating = 5, Comment = "Đế boost êm ái thích hợp chạy bộ và tập gym.", CreatedDate = DateTime.Now.AddDays(-4), IsApproved = true },
                    new AdminReviewViewModel { ReviewId = 3, CustomerName = "Lê Hoàng Nam", ProductName = "Puma Suede Classic", Rating = 4, Comment = "Màu sắc đúng như hình chụp, chất da lộn đẹp.", CreatedDate = DateTime.Now.AddDays(-6), IsApproved = true },
                    new AdminReviewViewModel { ReviewId = 4, CustomerName = "Phạm Quốc Tuấn", ProductName = "New Balance 530", Rating = 3, Comment = "Hộp hơi móp khi vận chuyển nhưng giày bên trong vẫn ổn.", CreatedDate = DateTime.Now.AddDays(-8), IsApproved = false }
                };
            }

            if (staticBanners == null)
            {
                staticBanners = new List<AdminBannerViewModel>
                {
                    new AdminBannerViewModel { BannerId = 1, Title = "BST Nike Air Max Mới Nhất", SubTitle = "Đẳng cấp thể thao đỉnh cao", ImageUrl = "~/assets/img/nike-purple.png", LinkUrl = "/Product?brand=Nike", DisplayOrder = 1, IsActive = true },
                    new AdminBannerViewModel { BannerId = 2, Title = "Adidas Ultraboost Thế Hệ Mới", SubTitle = "Êm ái trên từng bước chạy", ImageUrl = "~/assets/img/adidas.png", LinkUrl = "/Product?brand=Adidas", DisplayOrder = 2, IsActive = true },
                    new AdminBannerViewModel { BannerId = 3, Title = "Converse Chuck Taylor Classic", SubTitle = "Phong cách đường phố bất hủ", ImageUrl = "~/assets/img/red-converse.png", LinkUrl = "/Product?brand=Converse", DisplayOrder = 3, IsActive = true }
                };
            }

            if (staticContacts == null)
            {
                staticContacts = new List<AdminContactViewModel>
                {
                    new AdminContactViewModel { ContactId = 1, FullName = "Võ Minh Khang", Email = "khang.vo@gmail.com", PhoneNumber = "0938111222", Subject = "Hỏi về chính sách đổi size giày", Message = "Cho em hỏi shop có hỗ trợ đổi size tận nơi không ạ?", CreatedDate = DateTime.Now.AddDays(-1), IsReplied = true },
                    new AdminContactViewModel { ContactId = 2, FullName = "Đặng Thị Thảo", Email = "thao.dang@gmail.com", PhoneNumber = "0977888999", Subject = "Tư vấn chọn giày chạy bộ", Message = "Mình muốn tìm đôi giày chạy êm, hỗ trợ tốt cho cổ chân.", CreatedDate = DateTime.Now.AddHours(-5), IsReplied = false }
                };
            }

            if (staticSettings == null)
            {
                staticSettings = new AdminWebsiteSettingsViewModel();
            }
        }

        // Hiển thị trang tổng quan và dữ liệu các tab quản trị.
        public ActionResult Index()
        {
            var model = new AdminDashboardViewModel();

            try
            {
                var users = db.Users.OrderByDescending(u => u.CreatedDate).ToList();
                var products = db.Products.Include(p => p.Brand).Include(p => p.Category).OrderByDescending(p => p.ProductId).ToList();
                var orders = db.Orders.Include(o => o.OrderDetails.Select(d => d.Product)).OrderByDescending(o => o.OrderDate).ToList();
                var spaBookings = db.ServiceBookings.AsNoTracking().OrderByDescending(b => b.CreatedDate).ToList();

                // Thống kê nhanh
                decimal doanhThuDonHang = orders.Where(o => o.OrderStatus != "Đã hủy").Sum(o => (decimal?)o.TotalAmount) ?? 0m;
                decimal doanhThuSpa = spaBookings.Where(b => b.Status == "Hoàn thành").Sum(b => (decimal?)b.TotalPrice) ?? 0m;

                model.TotalProducts = products.Count;
                model.TotalUsers = users.Count;
                model.TotalOrders = orders.Count;
                model.OrderRevenue = doanhThuDonHang;
                model.SpaRevenue = doanhThuSpa;
                model.TotalRevenue = doanhThuDonHang + doanhThuSpa;
                model.LowStockCount = products.Count(p => (p.Stock ?? 0) <= 10);
                model.PendingOrdersCount = orders.Count(o => o.OrderStatus == "Đang xử lý");
                model.PendingSpaCount = spaBookings.Count(b => b.Status == "Chờ liên hệ");
                model.CompletedSpaCount = spaBookings.Count(b => b.Status == "Hoàn thành");

                // Danh sách người dùng
                model.Users = users.Select(u => new UserViewModel
                {
                    UserId = u.UserId,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    Address = u.Address,
                    Role = u.Role,
                    CreatedDate = u.CreatedDate ?? DateTime.Now
                }).ToList();

                // Danh sách sản phẩm
                model.Products = products.Select(p => new ProductItemViewModel
                {
                    Id = p.ProductId,
                    Name = p.ProductName,
                    BrandName = p.Brand != null ? p.Brand.BrandName : "",
                    CategoryName = p.Category != null ? p.Category.CategoryName : "",
                    TargetAudience = p.TargetAudience,
                    ProductType = p.ProductType,
                    Price = p.Price,
                    OldPrice = p.OldPrice,
                    Rating = p.Rating ?? 0,
                    ReviewCount = p.ReviewCount ?? 0,
                    Stock = p.Stock ?? 0,
                    Badge = p.Badge,
                    ImageUrl = p.ImageUrl
                }).ToList();

                // Danh sách đơn hàng chi tiết
                model.Orders = orders.Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate ?? DateTime.Now,
                    CustomerName = o.CustomerName,
                    CustomerPhone = o.CustomerPhone,
                    ShippingAddress = o.ShippingAddress,
                    PaymentMethod = o.PaymentMethod,
                    OrderStatus = o.OrderStatus,
                    CancellationReason = OrderCancellationNote.GetReason(o.Note),
                    TotalAmount = o.TotalAmount,
                    Details = o.OrderDetails.Select(d => new OrderDetailItemViewModel
                    {
                        ProductId = d.ProductId,
                        ProductName = d.Product != null ? d.Product.ProductName : ("Sản phẩm #" + d.ProductId),
                        ImageUrl = d.Product != null ? d.Product.ImageUrl : "~/assets/img/default.png",
                        SelectedColor = d.SelectedColor,
                        SelectedSize = d.SelectedSize,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice
                    }).ToList()
                }).ToList();

                // Gộp lịch sử doanh thu từ Đơn hàng và Spa giày
                var lichSuDoanhThu = new List<AdminRevenueItemViewModel>();
                foreach (var o in orders)
                {
                    lichSuDoanhThu.Add(new AdminRevenueItemViewModel
                    {
                        Code = "#" + o.OrderId,
                        SourceType = "Order",
                        CreatedDate = o.OrderDate ?? DateTime.Now,
                        CustomerName = o.CustomerName,
                        MethodOrService = string.IsNullOrEmpty(o.PaymentMethod) ? "COD" : o.PaymentMethod,
                        Status = o.OrderStatus,
                        Amount = o.TotalAmount
                    });
                }
                foreach (var b in spaBookings)
                {
                    lichSuDoanhThu.Add(new AdminRevenueItemViewModel
                    {
                        Code = b.BookingCode,
                        SourceType = "Spa",
                        CreatedDate = b.CreatedDate,
                        CustomerName = b.CustomerName,
                        MethodOrService = "Spa: " + b.ServiceName,
                        Status = b.Status,
                        Amount = b.TotalPrice
                    });
                }
                model.RevenueHistory = lichSuDoanhThu.OrderByDescending(x => x.CreatedDate).ToList();

                // Danh sách thương hiệu và danh mục
                model.Brands = db.Brands.Select(b => new BrandViewModel
                {
                    BrandId = b.BrandId,
                    BrandName = b.BrandName,
                    LogoUrl = b.LogoUrl,
                    Description = b.Description
                }).ToList();

                model.Categories = db.Categories.Select(c => new CategoryViewModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Slug = c.Slug,
                    Description = c.Description
                }).ToList();

                // Quản lý kho hàng
                model.InventoryItems = products.Select(p => new AdminInventoryItemViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    BrandName = p.Brand != null ? p.Brand.BrandName : "",
                    CategoryName = p.Category != null ? p.Category.CategoryName : "",
                    ImageUrl = p.ImageUrl,
                    Price = p.Price,
                    Stock = p.Stock ?? 0,
                    IsLowStock = (p.Stock ?? 0) <= 10
                }).OrderBy(x => x.Stock).ToList();

                // Top sản phẩm bán chạy (dựa vào số lượng tồn kho thấp hoặc lượt mua)
                model.TopSellingProducts = products.Take(5).Select(p => new AdminTopProductViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ImageUrl = p.ImageUrl,
                    BrandName = p.Brand != null ? p.Brand.BrandName : "",
                    Price = p.Price,
                    TotalSold = Math.Max(5, 50 - (p.Stock ?? 0)),
                    TotalRevenue = Math.Max(5, 50 - (p.Stock ?? 0)) * p.Price
                }).OrderByDescending(x => x.TotalSold).ToList();

                // Danh sách mã giảm giá từ CSDL (Vouchers)
                model.Discounts = db.Vouchers
                    .OrderByDescending(v => v.VoucherId)
                    .Select(v => new AdminDiscountViewModel
                    {
                        DiscountId = v.VoucherId,
                        Code = v.Code,
                        Scope = v.Scope,
                        Description = v.Description,
                        DiscountPercent = v.DiscountPercent,
                        DiscountAmount = v.DiscountAmount,
                        MinOrderAmount = v.MinOrderAmount,
                        MaxDiscountAmount = v.MaxDiscountAmount,
                        UsageLimit = v.UsageLimit,
                        UsedCount = v.UsedCount,
                        ExpiryDate = v.ExpiryDate,
                        IsActive = v.IsActive
                    }).ToList();
            }
            catch (Exception)
            {
                // Fallback nếu có lỗi
                model.TotalProducts = 0;
                model.TotalUsers = 0;
                model.TotalOrders = 0;
                model.OrderRevenue = 0;
                model.SpaRevenue = 0;
                model.TotalRevenue = 0;
                model.CompletedSpaCount = 0;
            }

            // Gán dữ liệu đánh giá, banner, liên hệ, cài đặt
            var dbReviews = db.ProductReviews
                .Include(r => r.Product)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedDate)
                .ToList()
                .Select(r => new AdminReviewViewModel
                {
                    ReviewId = r.ReviewId,
                    ProductId = r.ProductId,
                    CustomerName = string.IsNullOrWhiteSpace(r.CustomerName)
                        ? (r.User != null ? r.User.FullName : "Khách hàng")
                        : r.CustomerName,
                    ProductName = r.Product != null ? r.Product.ProductName : ("Sản phẩm #" + r.ProductId),
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedDate = r.CreatedDate,
                    IsApproved = r.IsApproved
                })
                .ToList();
            model.Reviews = dbReviews.Concat(staticReviews).OrderByDescending(r => r.CreatedDate).ToList();
            model.Banners = staticBanners.OrderBy(b => b.DisplayOrder).ToList();
            model.Contacts = staticContacts.OrderByDescending(c => c.ContactId).ToList();
            model.WebsiteSettings = staticSettings;

            return View(model);
        }

        // Cập nhật trạng thái đơn hàng.
        [HttpPost]
        public ActionResult UpdateOrderStatus(int orderId, string status)
        {
            try
            {
                var order = db.Orders.Find(orderId);
                if (order != null)
                {
                    order.OrderStatus = status;
                    db.SaveChanges();
                    return Json(new { success = true, message = "Đã cập nhật trạng thái đơn hàng #" + orderId + " thành: " + status });
                }
                return Json(new { success = false, message = "Không tìm thấy đơn hàng #" + orderId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xóa đơn hàng và các chi tiết liên quan.
        [HttpPost]  
        public ActionResult DeleteOrder(int id)
        {
            try
            {
                var order = db.Orders.Find(id);
                if (order != null)
                {
                    // Xóa chi tiết đơn hàng trước
                    var details = db.OrderDetails.Where(d => d.OrderId == id).ToList();
                    db.OrderDetails.RemoveRange(details);

                    db.Orders.Remove(order);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Đã hủy và xóa đơn hàng #" + id + " thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Cập nhật số lượng tồn kho.
        [HttpPost]
        public ActionResult UpdateStock(int productId, int stock)
        {
            try
            {
                var product = db.Products.Find(productId);
                if (product != null)
                {
                    product.Stock = Math.Max(0, stock);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Cập nhật số lượng tồn kho thành công!", newStock = product.Stock, isLowStock = product.Stock <= 10 });
                }
                return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Thêm danh mục sản phẩm.
        [HttpPost]
        public ActionResult AddCategory(string categoryName, string description)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(categoryName))
                {
                    return Json(new { success = false, message = "Tên danh mục không được để trống." });
                }

                string slug = categoryName.ToLower().Trim().Replace(" ", "-");
                var cat = new Category
                {
                    CategoryName = categoryName.Trim(),
                    Slug = slug,
                    Description = description
                };
                db.Categories.Add(cat);
                db.SaveChanges();

                return Json(new { success = true, message = "Thêm danh mục mới thành công!", categoryId = cat.CategoryId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xóa danh mục nếu không còn sản phẩm sử dụng.
        [HttpPost]
        public ActionResult DeleteCategory(int id)
        {
            try
            {
                var cat = db.Categories.Find(id);
                if (cat != null)
                {
                    bool hasProducts = db.Products.Any(p => p.CategoryId == id);
                    if (hasProducts)
                    {
                        return Json(new { success = false, message = "Không thể xóa vì danh mục đang có sản phẩm!" });
                    }

                    db.Categories.Remove(cat);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Xóa danh mục thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy danh mục." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Thêm thương hiệu và tải ảnh logo.
        [HttpPost]
        public ActionResult AddBrand(
            string brandName,
            string description,
            HttpPostedFileBase logoFile)
        {
            string imagePath = null;
            try
            {
                if (string.IsNullOrWhiteSpace(brandName))
                {
                    return Json(new { success = false, message = "Tên thương hiệu không được để trống." });
                }

                string error;
                if (!LuuAnhQuanTri(
                    logoFile,
                    "brands",
                    out imagePath,
                    out error))
                {
                    return Json(new { success = false, message = error });
                }

                var brand = new Brand
                {
                    BrandName = brandName.Trim(),
                    LogoUrl = imagePath,
                    Description = description
                };
                db.Brands.Add(brand);
                db.SaveChanges();

                return Json(new { success = true, message = "Thêm thương hiệu mới thành công!", brandId = brand.BrandId });
            }
            catch (Exception ex)
            {
                XoaAnhQuanTri(imagePath);
                Trace.TraceError("Could not add brand: {0}", ex);
                return Json(new { success = false, message = "Không thể thêm thương hiệu lúc này." });
            }
        }

        // Xóa thương hiệu nếu không còn sản phẩm sử dụng.
        [HttpPost]
        public ActionResult DeleteBrand(int id)
        {
            try
            {
                var brand = db.Brands.Find(id);
                if (brand != null)
                {
                    bool hasProducts = db.Products.Any(p => p.BrandId == id);
                    if (hasProducts)
                    {
                        return Json(new { success = false, message = "Không thể xóa vì thương hiệu đang có sản phẩm!" });
                    }

                    db.Brands.Remove(brand);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Xóa thương hiệu thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy thương hiệu." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Thêm sản phẩm và tải ảnh sản phẩm.
        [HttpPost]
        public ActionResult AddProduct(
            string productName,
            int brandId,
            int categoryId,
            decimal price,
            int stock,
            string description,
            string targetAudience,
            string productType,
            HttpPostedFileBase imageFile)
        {
            string imagePath = null;
            try
            {
                if (string.IsNullOrWhiteSpace(productName))
                {
                    return Json(new { success = false, message = "Tên sản phẩm không được để trống." });
                }

                string error;
                if (!LuuAnhQuanTri(
                    imageFile,
                    "products",
                    out imagePath,
                    out error))
                {
                    return Json(new { success = false, message = error });
                }

                var p = new Product
                {
                    ProductName = productName.Trim(),
                    BrandId = brandId,
                    CategoryId = categoryId,
                    Price = price,
                    OldPrice = price,
                    Stock = stock,
                    Description = description,
                    TargetAudience = string.IsNullOrEmpty(targetAudience) ? "Unisex" : targetAudience,
                    ProductType = string.IsNullOrEmpty(productType) ? "Giày" : productType,
                    ImageUrl = imagePath,
                    IsActive = true,
                    IsFeatured = false,
                    Rating = 5.0,
                    ReviewCount = 0,
                    CreatedDate = DateTime.Now
                };

                db.Products.Add(p);
                db.SaveChanges();

                return Json(new { success = true, message = "Thêm sản phẩm mới thành công!", productId = p.ProductId });
            }
            catch (Exception ex)
            {
                XoaAnhQuanTri(imagePath);
                Trace.TraceError("Could not add product: {0}", ex);
                return Json(new { success = false, message = "Không thể thêm sản phẩm lúc này." });
            }
        }

        private bool LuuAnhQuanTri(
            HttpPostedFileBase file,
            string imageFolder,
            out string imagePath,
            out string error)
        {
            imagePath = null;
            error = null;

            if (file == null || file.ContentLength <= 0)
            {
                error = "Vui lòng chọn hình ảnh.";
                return false;
            }

            const int maxFileSize = 5 * 1024 * 1024;
            if (file.ContentLength > maxFileSize)
            {
                error = "Dung lượng ảnh tối đa là 5MB.";
                return false;
            }

            string extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();
            if (extension != ".jpg"
                && extension != ".jpeg"
                && extension != ".png"
                && extension != ".webp")
            {
                error = "Chỉ chấp nhận ảnh JPG, PNG hoặc WEBP.";
                return false;
            }

            byte[] header = new byte[12];
            int bytesRead = file.InputStream.Read(header, 0, header.Length);
            file.InputStream.Position = 0;

            bool isJpeg = bytesRead >= 3
                && header[0] == 0xFF
                && header[1] == 0xD8
                && header[2] == 0xFF;
            bool isPng = bytesRead >= 8
                && header[0] == 0x89
                && header[1] == 0x50
                && header[2] == 0x4E
                && header[3] == 0x47
                && header[4] == 0x0D
                && header[5] == 0x0A
                && header[6] == 0x1A
                && header[7] == 0x0A;
            bool isWebp = bytesRead >= 12
                && header[0] == 'R'
                && header[1] == 'I'
                && header[2] == 'F'
                && header[3] == 'F'
                && header[8] == 'W'
                && header[9] == 'E'
                && header[10] == 'B'
                && header[11] == 'P';

            bool validImage =
                ((extension == ".jpg" || extension == ".jpeg") && isJpeg)
                || (extension == ".png" && isPng)
                || (extension == ".webp" && isWebp);
            if (!validImage)
            {
                error = "Nội dung file không đúng định dạng ảnh.";
                return false;
            }

            string relativeFolder = "~/assets/img/uploads/" + imageFolder + "/";
            string physicalFolder = Server.MapPath(relativeFolder);
            if (!Directory.Exists(physicalFolder))
            {
                Directory.CreateDirectory(physicalFolder);
            }

            string fileName = Guid.NewGuid().ToString("N") + extension;
            file.SaveAs(Path.Combine(physicalFolder, fileName));
            imagePath = relativeFolder + fileName;
            return true;
        }

        private void XoaAnhQuanTri(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }

            try
            {
                string physicalPath = Server.MapPath(imagePath);
                if (System.IO.File.Exists(physicalPath))
                {
                    System.IO.File.Delete(physicalPath);
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Could not remove uploaded admin image: {0}", ex);
            }
        }

        // Xóa sản phẩm.
        [HttpPost]
        public ActionResult DeleteProduct(int id)
        {
            try
            {
                var p = db.Products.Find(id);
                if (p != null)
                {
                    db.Products.Remove(p);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Xóa sản phẩm thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Tạo tài khoản người dùng.
        [HttpPost]
        public ActionResult AddUser(string fullName, string email, string password, string phoneNumber, string address, string role)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    return Json(new { success = false, message = "Email và mật khẩu không được để trống." });
                }

                if (db.Users.Any(u => u.Email == email.Trim()))
                {
                    return Json(new { success = false, message = "Email này đã được sử dụng." });
                }

                var user = new User
                {
                    FullName = fullName,
                    Email = email.Trim(),
                    Password = PasswordService.HashPassword(password),
                    PhoneNumber = phoneNumber,
                    Address = address,
                    Role = string.IsNullOrEmpty(role) ? "Customer" : role,
                    CreatedDate = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();

                return Json(new { success = true, message = "Tạo tài khoản thành công!", userId = user.UserId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xóa tài khoản người dùng.
        [HttpPost]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                var u = db.Users.Find(id);
                if (u != null)
                {
                    if (db.Orders.Any(order => order.UserId == id))
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Không thể xóa khách hàng này vì đã có lịch sử mua hàng trên website. Vui lòng giữ lại tài khoản để bảo toàn lịch sử đơn hàng."
                        });
                    }

                    db.Users.Remove(u);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Xóa người dùng thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy người dùng." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Quản lý mã giảm giá đọc và lưu từ bảng Vouchers trong CSDL
        [HttpPost]
        [ActionName("AddDiscount")]
        public ActionResult ThemMaGiamGia(
            string code,
            int percent,
            decimal amount,
            int limit,
            string expiryDate,
            string scope = "Order",
            string description = null,
            decimal minOrderAmount = 0,
            decimal? maxDiscountAmount = null)
        {
            try
            {
                // Kiểm tra mã nhập vào và kiểm tra trùng trong CSDL
                string maVoucher = (code ?? "").Trim().ToUpper();
                if (string.IsNullOrWhiteSpace(maVoucher))
                {
                    return Json(new { success = false, message = "Vui lòng nhập mã giảm giá." });
                }

                if (db.Vouchers.Any(v => v.Code.ToUpper() == maVoucher))
                {
                    return Json(new { success = false, message = "Mã giảm giá \"" + maVoucher + "\" đã tồn tại trong CSDL." });
                }

                // Kiểm tra mức giảm theo phần trăm hoặc số tiền VNĐ
                if (percent <= 0 && amount <= 0)
                {
                    return Json(new { success = false, message = "Vui lòng nhập mức giảm theo % hoặc số tiền VNĐ lớn hơn 0." });
                }

                if (percent > 100)
                {
                    return Json(new { success = false, message = "Phần trăm giảm không được vượt quá 100%." });
                }

                // Xử lý ngày hết hạn và phạm vi áp dụng
                DateTime ngayHetHan = DateTime.Today.AddDays(31).AddSeconds(-1);
                if (!string.IsNullOrEmpty(expiryDate))
                {
                    DateTime parsedExp;
                    if (DateTime.TryParse(expiryDate, out parsedExp))
                    {
                        ngayHetHan = parsedExp.Date.AddDays(1).AddSeconds(-1);
                    }
                }

                string phamVi = "Order";
                if (!string.IsNullOrWhiteSpace(scope))
                {
                    string s = scope.Trim().ToLower();
                    if (s == "spa") phamVi = "Spa";
                    else if (s == "all") phamVi = "All";
                }

                int phanTramGiam = percent > 0 ? percent : 0;
                decimal soTienGiam = (phanTramGiam > 0 || amount <= 0m) ? 0m : amount;

                decimal? giamToiDa = null;
                if (phanTramGiam > 0 && maxDiscountAmount.HasValue && maxDiscountAmount.Value > 0m)
                {
                    giamToiDa = maxDiscountAmount.Value;
                }

                // Tạo đối tượng Voucher và lưu vào CSDL
                Voucher voucher = new Voucher();
                voucher.Code = maVoucher;
                voucher.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
                voucher.Scope = phamVi;
                voucher.DiscountPercent = phanTramGiam;
                voucher.DiscountAmount = soTienGiam;
                voucher.MinOrderAmount = minOrderAmount > 0m ? minOrderAmount : 0m;
                voucher.MaxDiscountAmount = giamToiDa;
                voucher.UsageLimit = limit > 0 ? limit : 100;
                voucher.UsedCount = 0;
                voucher.StartDate = DateTime.Now;
                voucher.ExpiryDate = ngayHetHan;
                voucher.IsActive = true;
                voucher.CreatedDate = DateTime.Now;

                db.Vouchers.Add(voucher);
                db.SaveChanges();
                return Json(new { success = true, message = "Đã tạo mã giảm giá " + voucher.Code + " vào CSDL thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Bật hoặc khóa nhanh mã giảm giá
        [HttpPost]
        [ActionName("ToggleDiscount")]
        public ActionResult DoiTrangThaiMaGiamGia(int id)
        {
            try
            {
                Voucher v = db.Vouchers.Find(id);
                if (v == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy mã giảm giá." });
                }

                v.IsActive = !v.IsActive;
                db.SaveChanges();

                string thongBao = v.IsActive
                    ? ("Đã kích hoạt lại mã " + v.Code + "!")
                    : ("Đã tạm khóa mã " + v.Code + "!");
                return Json(new { success = true, isActive = v.IsActive, message = thongBao });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xóa mã giảm giá (nếu đã dùng trong đơn hàng thì chỉ khóa lại để bảo toàn dữ liệu)
        [HttpPost]
        [ActionName("DeleteDiscount")]
        public ActionResult XoaMaGiamGia(int id)
        {
            try
            {
                Voucher v = db.Vouchers.Find(id);
                if (v == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy mã giảm giá." });
                }

                if (db.Orders.Any(o => o.VoucherId == id))
                {
                    v.IsActive = false;
                    db.SaveChanges();
                    return Json(new
                    {
                        success = true,
                        lockedOnly = true,
                        message = "Mã " + v.Code + " đã gắn với đơn hàng trước đó nên hệ thống đã chuyển sang trạng thái Ngừng kích hoạt thay vì xóa cứng."
                    });
                }

                db.Vouchers.Remove(v);
                db.SaveChanges();
                return Json(new { success = true, lockedOnly = false, message = "Đã xóa mã giảm giá khỏi CSDL thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Duyệt hoặc ẩn đánh giá.
        [HttpPost]
        public ActionResult ToggleReview(int reviewId, bool isApproved)
        {
            try
            {
                var dbReview = db.ProductReviews.Find(reviewId);
                if (dbReview != null)
                {
                    dbReview.IsApproved = isApproved;
                    db.SaveChanges();
                    RecalculateProductRating(dbReview.ProductId);
                    return Json(new { success = true, message = isApproved ? "Đã duyệt hiển thị đánh giá!" : "Đã ẩn đánh giá này!" });
                }
                var r = staticReviews.FirstOrDefault(x => x.ReviewId == reviewId);
                if (r != null)
                {
                    r.IsApproved = isApproved;
                    return Json(new { success = true, message = isApproved ? "Đã duyệt hiển thị đánh giá!" : "Đã ẩn đánh giá này!" });
                }
                return Json(new { success = false, message = "Không tìm thấy đánh giá." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xóa đánh giá.
        [HttpPost]
        public ActionResult DeleteReview(int id)
        {
            try
            {
                var dbReview = db.ProductReviews.Find(id);
                if (dbReview != null)
                {
                    int productId = dbReview.ProductId;
                    db.ProductReviews.Remove(dbReview);
                    db.SaveChanges();
                    RecalculateProductRating(productId);
                    return Json(new { success = true, message = "Đã xóa đánh giá thành công!" });
                }
                var r = staticReviews.FirstOrDefault(x => x.ReviewId == id);
                if (r != null)
                {
                    staticReviews.Remove(r);
                    return Json(new { success = true, message = "Đã xóa đánh giá thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy đánh giá." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Thêm đánh giá cho sản phẩm.
        [HttpPost]
        public ActionResult AddReview(int productId, string customerName, int rating, string comment)
        {
            try
            {
                var product = db.Products.Find(productId);
                if (product == null)
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
                if (rating < 1 || rating > 5)
                    return Json(new { success = false, message = "Số sao phải từ 1 đến 5." });
                if (string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(comment))
                    return Json(new { success = false, message = "Vui lòng nhập tên khách hàng và nội dung đánh giá." });

                db.ProductReviews.Add(new ProductReview
                {
                    ProductId = productId,
                    CustomerName = customerName.Trim(),
                    Rating = rating,
                    Comment = comment.Trim(),
                    IsApproved = true,
                    CreatedDate = DateTime.Now
                });
                db.SaveChanges();
                RecalculateProductRating(productId);
                return Json(new { success = true, message = "Đã thêm và hiển thị đánh giá!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        private void RecalculateProductRating(int productId)
        {
            var product = db.Products.Find(productId);
            if (product == null) return;

            var approved = db.ProductReviews
                .Where(r => r.ProductId == productId && r.IsApproved)
                .Select(r => (int?)r.Rating)
                .ToList();

            product.ReviewCount = approved.Count;
            product.Rating = approved.Count > 0 ? approved.Average() : 0;
            db.SaveChanges();
        }

        // Lưu cài đặt website.
        [HttpPost]
        public ActionResult SaveWebsiteSettings(AdminWebsiteSettingsViewModel settings)
        {
            try
            {
                if (settings != null)
                {
                    staticSettings = settings;
                    return Json(new { success = true, message = "Lưu cài đặt website thành công!" });
                }
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Đánh dấu trạng thái phản hồi liên hệ.
        [HttpPost]
        public ActionResult ToggleContactReply(int id)
        {
            try
            {
                var c = staticContacts.FirstOrDefault(x => x.ContactId == id);
                if (c != null)
                {
                    c.IsReplied = !c.IsReplied;
                    return Json(new { success = true, message = c.IsReplied ? "Đã đánh dấu là ĐÃ PHẢN HỒI" : "Đã đánh dấu là CHƯA PHẢN HỒI", isReplied = c.IsReplied });
                }
                return Json(new { success = false, message = "Không tìm thấy tin nhắn liên hệ." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xóa tin nhắn liên hệ.
        [HttpPost]
        public ActionResult DeleteContact(int id)
        {
            try
            {
                var c = staticContacts.FirstOrDefault(x => x.ContactId == id);
                if (c != null)
                {
                    staticContacts.Remove(c);
                    return Json(new { success = true, message = "Đã xóa tin nhắn liên hệ thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy liên hệ." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Bật hoặc tắt banner.
        [HttpPost]
        public ActionResult ToggleBanner(int id)
        {
            try
            {
                var b = staticBanners.FirstOrDefault(x => x.BannerId == id);
                if (b != null)
                {
                    b.IsActive = !b.IsActive;
                    return Json(new { success = true, message = b.IsActive ? "Đã bật hiển thị banner!" : "Đã tắt hiển thị banner!", isActive = b.IsActive });
                }
                return Json(new { success = false, message = "Không tìm thấy banner." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
