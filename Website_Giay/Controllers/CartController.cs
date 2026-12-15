using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Website_Giay.Models;
using Website_Giay.Services;
using Website_Giay.ViewModels;

namespace Website_Giay.Controllers
{
    public class CartController : Controller
    {
        ShoeStoreDBEntities db = new ShoeStoreDBEntities();
        PayOSService payOS = new PayOSService();

        // Lấy giỏ hàng từ Session (nếu chưa có thì khôi phục từ Cookie theo tài khoản)
        private Cart LayGioHang()
        {
            Cart cart = (Cart)Session["cart"];
            if (cart == null)
            {
                cart = TaoGioHangTuCookie();
                Session["cart"] = cart;
            }
            return cart;
        }

        // Lưu lại giỏ hàng vào Session
        private void LuuGioHang(Cart cart)
        {
            Session["cart"] = cart;
            LuuCookieGioHang(cart);
        }

        private Cart TaoGioHangTuCookie()
        {
            Cart cart = new Cart();
            string cookieName = LayTenCookieGioHang();
            if (string.IsNullOrEmpty(cookieName))
            {
                return cart;
            }

            HttpCookie cookie = Request.Cookies[cookieName];
            if (cookie == null || string.IsNullOrWhiteSpace(cookie.Value))
            {
                return cart;
            }

            try
            {
                string json = HttpUtility.UrlDecode(cookie.Value, Encoding.UTF8);
                List<CartCookieItem> savedItems =
                    JsonConvert.DeserializeObject<List<CartCookieItem>>(json);

                if (savedItems != null)
                {
                    foreach (CartCookieItem item in savedItems)
                    {
                        if (item != null && item.ProductId > 0 && item.Quantity > 0)
                        {
                            cart.ThemVaoGioHang(
                                item.ProductId,
                                item.Color,
                                item.Size,
                                item.Quantity
                            );
                        }
                    }
                }

                LuuCookieGioHang(cart);
            }
            catch (JsonException)
            {
                XoaCookieGioHang(cookieName);
            }

            return cart;
        }

        private void LuuCookieGioHang(Cart cart)
        {
            string cookieName = LayTenCookieGioHang();
            if (string.IsNullOrEmpty(cookieName))
            {
                return;
            }

            if (cart == null || cart.List == null || cart.List.Count == 0)
            {
                XoaCookieGioHang(cookieName);
                return;
            }

            List<CartCookieItem> savedItems = cart.List.Select(item => new CartCookieItem
            {
                ProductId = item.MaSP,
                Color = item.MauSac,
                Size = item.KichThuoc,
                Quantity = item.SoLuong
            }).ToList();

            HttpCookie cookie = new HttpCookie(
                cookieName,
                HttpUtility.UrlEncode(JsonConvert.SerializeObject(savedItems), Encoding.UTF8)
            )
            {
                Path = "/",
                HttpOnly = true,
                Secure = Request.IsSecureConnection,
                Expires = DateTime.Now.AddDays(365)
            };

            Response.Cookies.Set(cookie);
        }

        private string LayTenCookieGioHang(int? userId = null)
        {
            if (userId.HasValue && userId.Value > 0)
            {
                return "SoleStyleCart_" + userId.Value;
            }

            int currentUserId;
            if (Session["UserId"] == null ||
                !int.TryParse(Session["UserId"].ToString(), out currentUserId))
            {
                return null;
            }

            return "SoleStyleCart_" + currentUserId;
        }

        private void XoaCookieGioHang(string cookieName)
        {
            Response.Cookies.Set(new HttpCookie(cookieName, "")
            {
                Path = "/",
                Expires = DateTime.Now.AddDays(-1)
            });
        }

        private void XoaGioHangSauDatHang(int? userId = null)
        {
            Session["cart"] = null;
            string cookieName = LayTenCookieGioHang(userId);
            if (!string.IsNullOrEmpty(cookieName))
            {
                XoaCookieGioHang(cookieName);
            }
        }

        private class CartCookieItem
        {
            [JsonProperty("p")]
            public int ProductId { get; set; }

            [JsonProperty("c")]
            public string Color { get; set; }

            [JsonProperty("s")]
            public string Size { get; set; }

            [JsonProperty("q")]
            public int Quantity { get; set; }
        }

        private bool DaDangNhap()
        {
            return Session["UserId"] != null;
        }

        private ActionResult ChuyenDenDangNhap(string returnUrl)
        {
            TempData["AuthNotice"] = "Vui lòng đăng nhập để mua sản phẩm.";
            return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
        }

        private ActionResult YeuCauDangNhapJson(string returnUrl)
        {
            return Json(new
            {
                success = false,
                requiresLogin = true,
                message = "Vui lòng đăng nhập để mua sản phẩm.",
                loginUrl = Url.Action("Login", "Account", new { returnUrl = returnUrl })
            });
        }

        // Hiển thị giỏ hàng và xử lý các thao tác cơ bản.
        public ActionResult Index()
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Index", "Cart"));

            Cart cart = LayGioHang();
            return View(cart);
        }

        public ActionResult ThemVaoGioHang(int masp, string color = null, string size = null, int quantity = 1)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Detail", "Product", new { id = masp }));

            Cart cart = LayGioHang();
            int kq = cart.ThemVaoGioHang(masp, color, size, quantity);
            if (kq == 1)
            {
                LuuGioHang(cart);
                TempData["CartMessage"] = "Đã thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Index");
            }

            if (kq == 0)
            {
                TempData["CartError"] = "Số lượng sản phẩm trong giỏ đã đạt tối đa tồn kho.";
                return RedirectToAction("Index");
            }

            TempData["CartError"] = "Sản phẩm hiện không tồn tại hoặc đã tạm hết hàng.";
            return RedirectToAction("Detail", "Product", new { id = masp });
        }

        public ActionResult Tang(int masp, string color = null, string size = null)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Index", "Cart"));

            Cart cart = LayGioHang();
            int kq = cart.Tang(masp, color, size);
            if (kq == 1)
            {
                LuuGioHang(cart);
            }
            else if (kq == 0)
            {
                TempData["CartError"] = "Số lượng đã đạt tối đa tồn kho hiện có.";
            }
            return RedirectToAction("Index");
        }

        public ActionResult Giam(int masp, string color = null, string size = null)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Index", "Cart"));

            Cart cart = LayGioHang();
            int kq = cart.Giam(masp, color, size);
            if (kq == 1)
            {
                LuuGioHang(cart);
            }
            return RedirectToAction("Index");
        }

        public ActionResult Xoa(int masp, string color = null, string size = null)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Index", "Cart"));

            Cart cart = LayGioHang();
            int kq = cart.Xoa(masp, color, size);
            if (kq == 1)
            {
                LuuGioHang(cart);
                TempData["CartMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            }
            return RedirectToAction("Index");
        }

        public ActionResult XoaTatCa()
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Index", "Cart"));

            Cart cart = LayGioHang();
            cart.XoaTatCa();
            LuuGioHang(cart);
            TempData["CartMessage"] = "Đã làm trống giỏ hàng.";
            return RedirectToAction("Index");
        }

        [ActionName("Payment")]
        public ActionResult ChuyenTrangThanhToan()
        {
            return RedirectToAction("Checkout");
        }

        // Các action thêm/sửa/xóa giỏ hàng từ trang chi tiết và giỏ hàng nổi

        [HttpPost]
        [ActionName("AddToCart")]
        public ActionResult ThemGioHangAjax(int productId, string color = null, string size = null, int quantity = 1)
        {
            if (!DaDangNhap())
                return YeuCauDangNhapJson(Url.Action("Detail", "Product", new { id = productId }));

            Cart cart = LayGioHang();
            int kq = cart.ThemVaoGioHang(productId, color, size, quantity);

            if (kq == -1)
            {
                return Json(new
                {
                    success = false,
                    message = "Sản phẩm không khả dụng hoặc đã hết hàng.",
                    totalQuantity = cart.TongSoLuong(),
                    subTotal = cart.TongThanhTien(),
                    shippingFee = cart.PhiVanChuyen(),
                    totalAmount = cart.TongThanhToan()
                });
            }

            if (kq == 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Số lượng trong giỏ đã đạt tối đa tồn kho.",
                    totalQuantity = cart.TongSoLuong(),
                    subTotal = cart.TongThanhTien(),
                    shippingFee = cart.PhiVanChuyen(),
                    totalAmount = cart.TongThanhToan()
                });
            }

            LuuGioHang(cart);
            return Json(new
            {
                success = true,
                message = "Đã thêm vào giỏ hàng thành công!",
                totalQuantity = cart.TongSoLuong(),
                subTotal = cart.TongThanhTien(),
                shippingFee = cart.PhiVanChuyen(),
                totalAmount = cart.TongThanhToan()
            });
        }

        [HttpPost]
        [ActionName("UpdateQuantity")]
        public ActionResult CapNhatSoLuongAjax(int productId, string color, string size, int quantity)
        {
            if (!DaDangNhap())
                return YeuCauDangNhapJson(Url.Action("Index", "Cart"));

            Cart cart = LayGioHang();
            int kq = cart.CapNhatSoLuong(productId, color, size, quantity);
            LuuGioHang(cart);

            return Json(new
            {
                success = (kq == 1),
                totalQuantity = cart.TongSoLuong(),
                subTotal = cart.TongThanhTien(),
                shippingFee = cart.PhiVanChuyen(),
                totalAmount = cart.TongThanhToan()
            });
        }

        [HttpPost]
        [ActionName("RemoveItem")]
        public ActionResult XoaSanPhamAjax(int productId, string color, string size)
        {
            if (!DaDangNhap())
                return YeuCauDangNhapJson(Url.Action("Index", "Cart"));

            Cart cart = LayGioHang();
            int kq = cart.Xoa(productId, color, size);
            LuuGioHang(cart);

            return Json(new
            {
                success = (kq == 1),
                totalQuantity = cart.TongSoLuong(),
                subTotal = cart.TongThanhTien(),
                shippingFee = cart.PhiVanChuyen(),
                totalAmount = cart.TongThanhToan()
            });
        }

        [ActionName("GetCartJson")]
        public ActionResult LayGioHangJson()
        {
            if (!DaDangNhap())
            {
                return Json(new
                {
                    success = false,
                    requiresLogin = true,
                    message = "Vui lòng đăng nhập để mua sản phẩm.",
                    loginUrl = Url.Action("Login", "Account", new { returnUrl = Url.Action("Index", "Cart") })
                }, JsonRequestBehavior.AllowGet);
            }

            Cart cart = LayGioHang();
            var danhSach = cart.List.Select(item =>
            {
                string anh = "~/assets/img/default.png";
                if (!string.IsNullOrWhiteSpace(item.AnhBia))
                {
                    anh = item.AnhBia;
                }
                return new
                {
                    productId = item.MaSP,
                    productName = item.TenSP,
                    imageUrl = Url.Content(anh),
                    price = item.Gia,
                    quantity = item.SoLuong,
                    selectedColor = item.MauSac,
                    selectedSize = item.KichThuoc,
                    stock = item.TonKho,
                    total = item.ThanhTien
                };
            }).ToList();

            return Json(new
            {
                totalQuantity = cart.TongSoLuong(),
                subTotal = cart.TongThanhTien(),
                shippingFee = cart.PhiVanChuyen(),
                totalAmount = cart.TongThanhToan(),
                items = danhSach
            }, JsonRequestBehavior.AllowGet);
        }

        // Tính lại giảm giá trên server từ mã ưu đãi người dùng nhập ở trang Checkout
        private void CapNhatGiamGiaCheckout(CheckoutViewModel model, Cart cart, string maNhap, bool hienThiThongBao)
        {
            if (string.IsNullOrWhiteSpace(maNhap))
            {
                model.VoucherCode = "";
                model.DiscountAmount = 0m;
                if (hienThiThongBao)
                {
                    ViewBag.VoucherSuccess = false;
                    ViewBag.VoucherMessage = "Vui lòng nhập mã giảm giá.";
                }
                return;
            }

            VoucherValidationResult ketQua = VoucherService.KiemTraVaTinhGiamGia(db, maNhap, "Order", cart.TongThanhTien());
            if (!ketQua.Success)
            {
                model.VoucherCode = "";
                model.DiscountAmount = 0m;
                if (hienThiThongBao)
                {
                    ViewBag.VoucherSuccess = false;
                    ViewBag.VoucherMessage = ketQua.Message;
                }
                return;
            }

            model.VoucherCode = ketQua.Voucher.Code;
            model.DiscountAmount = ketQua.DiscountAmount;
            if (hienThiThongBao)
            {
                ViewBag.VoucherSuccess = true;
                ViewBag.VoucherMessage = ketQua.Message;
            }
        }

        // Trang hiển thị thông tin thanh toán (COD hoặc PayOS)
        [HttpGet]
        [ActionName("Checkout")]
        public ActionResult ThanhToan()
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Checkout", "Cart"));

            Cart cart = LayGioHang();
            if (cart.List.Count == 0)
            {
                TempData["CartError"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index");
            }

            CheckoutViewModel model = new CheckoutViewModel();
            model.Cart = cart;
            model.PaymentMethod = "COD";
            model.AvailableVouchers = VoucherService.LayDanhSachVoucherHoatDong(db, "Order");

            // Nếu đã đăng nhập thì tự điền sẵn thông tin người nhận
            User user = (User)Session["User"];
            if (user == null && Session["UserId"] != null)
            {
                int uid;
                if (int.TryParse(Session["UserId"].ToString(), out uid))
                {
                    user = db.Users.FirstOrDefault(u => u.UserId == uid);
                }
            }

            if (user != null)
            {
                model.FullName = user.FullName;
                model.Email = user.Email;
                model.PhoneNumber = user.PhoneNumber;
                model.Address = user.Address;
            }

            ViewBag.IsPayOSConfigured = payOS.IsConfigured;
            return View("Checkout", model);
        }

        private Dictionary<int, Product> KiemTraTonKho(Cart cart, out string thongBaoLoi)
        {
            thongBaoLoi = null;
            Dictionary<int, Product> dsSanPhamDB = new Dictionary<int, Product>();
            foreach (CartItem item in cart.List)
            {
                if (!dsSanPhamDB.ContainsKey(item.MaSP))
                {
                    Product sp = db.Products.FirstOrDefault(p => p.ProductId == item.MaSP);
                    dsSanPhamDB[item.MaSP] = sp;
                }

                Product spTrongKho = dsSanPhamDB[item.MaSP];
                if (spTrongKho == null || spTrongKho.IsActive != true)
                {
                    thongBaoLoi = "Sản phẩm \"" + item.TenSP + "\" hiện không còn kinh doanh.";
                    return null;
                }

                int tonKho = spTrongKho.Stock ?? 0;
                if (tonKho < item.SoLuong)
                {
                    thongBaoLoi = "Sản phẩm \"" + item.TenSP + "\" chỉ còn " + tonKho + " sản phẩm trong kho.";
                    return null;
                }
            }
            return dsSanPhamDB;
        }

        private Order LuuDonHangVaTruKho(CheckoutViewModel model, Cart cart, Dictionary<int, Product> dsSanPhamDB, string phuongThucTT, Voucher voucherApDung, decimal tienGiam, decimal tongThanhToanCuoi)
        {
            int? userId = null;
            if (Session["UserId"] != null)
            {
                int uid;
                if (int.TryParse(Session["UserId"].ToString(), out uid))
                {
                    userId = uid;
                }
            }

            Order donHang = new Order();
            donHang.UserId = userId;
            donHang.CustomerName = model.FullName.Trim();
            donHang.CustomerPhone = model.PhoneNumber.Trim();
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                donHang.CustomerEmail = model.Email.Trim();
            }
            donHang.ShippingAddress = model.Address.Trim();
            if (!string.IsNullOrWhiteSpace(model.Note))
            {
                donHang.Note = model.Note.Trim();
            }
            donHang.PaymentMethod = phuongThucTT;
            donHang.TotalAmount = tongThanhToanCuoi;
            donHang.DiscountAmount = tienGiam;
            donHang.OrderDate = DateTime.Now;

            if (voucherApDung != null)
            {
                donHang.VoucherId = voucherApDung.VoucherId;
                donHang.VoucherCode = voucherApDung.Code;
                voucherApDung.UsedCount = voucherApDung.UsedCount + 1;
            }

            if (phuongThucTT == "PayOS")
            {
                donHang.OrderStatus = "Chờ thanh toán PayOS";
            }
            else
            {
                donHang.OrderStatus = "Đang xử lý";
            }

            db.Orders.Add(donHang);
            db.SaveChanges();

            // Lưu từng dòng chi tiết và trừ tồn kho
            foreach (CartItem item in cart.List)
            {
                OrderDetail chiTiet = new OrderDetail();
                chiTiet.OrderId = donHang.OrderId;
                chiTiet.ProductId = item.MaSP;
                chiTiet.SelectedColor = item.MauSac;
                chiTiet.SelectedSize = item.KichThuoc;
                chiTiet.Quantity = item.SoLuong;
                chiTiet.UnitPrice = item.Gia;
                db.OrderDetails.Add(chiTiet);

                Product sp = dsSanPhamDB[item.MaSP];
                int tonHienTai = sp.Stock ?? 0;
                int tonConLai = tonHienTai - item.SoLuong;
                if (tonConLai < 0)
                {
                    tonConLai = 0;
                }
                sp.Stock = tonConLai;
            }
            db.SaveChanges();

            return donHang;
        }

        private PayOSPaymentRequest TaoYeuCauPayOS(Order donHang, Cart cart, decimal tienGiam, long payOSOrderCode)
        {
            string returnUrl = Url.Action("PayOSReturn", "Cart", null, Request.Url.Scheme);
            string cancelUrl = Url.Action("PayOSCancel", "Cart", null, Request.Url.Scheme);

            List<PayOSItemData> payItems = new List<PayOSItemData>();
            if (tienGiam > 0m)
            {
                // Khi có mã giảm giá thì gửi 1 dòng tổng để khớp đúng số tiền thanh toán
                payItems.Add(new PayOSItemData
                {
                    Name = "Don hang " + donHang.OrderId + " (ma " + donHang.VoucherCode + ")",
                    Quantity = 1,
                    Price = (int)Math.Round(donHang.TotalAmount)
                });
            }
            else
            {
                payItems = cart.List.Select(item => new PayOSItemData
                {
                    Name = item.TenSP,
                    Quantity = item.SoLuong,
                    Price = (int)Math.Round(item.Gia)
                }).ToList();

                decimal phiShip = cart.PhiVanChuyen();
                if (phiShip > 0m)
                {
                    payItems.Add(new PayOSItemData
                    {
                        Name = "Phi van chuyen",
                        Quantity = 1,
                        Price = (int)Math.Round(phiShip)
                    });
                }
            }

            PayOSPaymentRequest yeuCauPayOS = new PayOSPaymentRequest();
            yeuCauPayOS.OrderCode = payOSOrderCode;
            yeuCauPayOS.Amount = (int)Math.Round(donHang.TotalAmount);
            yeuCauPayOS.Description = "Thanh toan DH " + donHang.OrderId;
            yeuCauPayOS.BuyerName = donHang.CustomerName;
            yeuCauPayOS.BuyerEmail = donHang.CustomerEmail;
            yeuCauPayOS.BuyerPhone = donHang.CustomerPhone;
            yeuCauPayOS.BuyerAddress = donHang.ShippingAddress;
            yeuCauPayOS.Items = payItems;
            yeuCauPayOS.ReturnUrl = returnUrl;
            yeuCauPayOS.CancelUrl = cancelUrl;
            return yeuCauPayOS;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Checkout")]
        public async Task<ActionResult> ThanhToan(CheckoutViewModel model, string hanhDong = null)
        {
            if (!DaDangNhap())
                return ChuyenDenDangNhap(Url.Action("Checkout", "Cart"));

            Cart cart = LayGioHang();
            model.Cart = cart;
            model.AvailableVouchers = VoucherService.LayDanhSachVoucherHoatDong(db, "Order");
            ViewBag.IsPayOSConfigured = payOS.IsConfigured;

            if (cart.List.Count == 0)
            {
                ModelState.AddModelError("", "Giỏ hàng của bạn đang trống!");
                return View("Checkout", model);
            }

            string action = (hanhDong ?? "").Trim();
            if (action == "bo-voucher" || action == "ap-voucher" || action.StartsWith("chon-voucher:"))
            {
                ModelState.Clear();
                if (action == "bo-voucher")
                {
                    model.VoucherCode = "";
                    model.DiscountAmount = 0m;
                    return View("Checkout", model);
                }

                string maNhap = "";
                if (action.StartsWith("chon-voucher:"))
                {
                    maNhap = action.Substring("chon-voucher:".Length).Trim();
                }
                else if (model.VoucherCode != null)
                {
                    maNhap = model.VoucherCode.Trim();
                }
                CapNhatGiamGiaCheckout(model, cart, maNhap, true);
                return View("Checkout", model);
            }

            CapNhatGiamGiaCheckout(model, cart, model.VoucherCode, false);
            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            string phuongThucTT = "COD";
            if (!string.IsNullOrWhiteSpace(model.PaymentMethod) && model.PaymentMethod.Trim().ToUpper() == "PAYOS")
            {
                phuongThucTT = "PayOS";
            }

            if (phuongThucTT == "PayOS" && !payOS.IsConfigured)
            {
                ModelState.AddModelError("", "Chưa cấu hình PayOS_ClientId, PayOS_ApiKey, PayOS_ChecksumKey trong Web.config.");
                return View("Checkout", model);
            }

            // Kiểm tra tồn kho và mã giảm giá
            string thongBaoTonKho;
            Dictionary<int, Product> dsSanPhamDB = KiemTraTonKho(cart, out thongBaoTonKho);
            if (dsSanPhamDB == null)
            {
                ModelState.AddModelError("", thongBaoTonKho);
                return View("Checkout", model);
            }

            Voucher voucherApDung = null;
            decimal tienGiam = 0m;
            if (!string.IsNullOrWhiteSpace(model.VoucherCode))
            {
                VoucherValidationResult kqVoucher = VoucherService.KiemTraVaTinhGiamGia(db, model.VoucherCode, "Order", cart.TongThanhTien());
                if (!kqVoucher.Success)
                {
                    ModelState.AddModelError("", kqVoucher.Message);
                    return View("Checkout", model);
                }
                voucherApDung = kqVoucher.Voucher;
                tienGiam = kqVoucher.DiscountAmount;
                model.VoucherCode = voucherApDung.Code;
                model.DiscountAmount = tienGiam;
            }

            decimal tongThanhToanCuoi = cart.TongThanhTien() + cart.PhiVanChuyen() - tienGiam;
            if (tongThanhToanCuoi < 0m)
            {
                tongThanhToanCuoi = 0m;
            }

            if (phuongThucTT == "PayOS" && tongThanhToanCuoi > 0m && tongThanhToanCuoi < 2000m)
            {
                ModelState.AddModelError("", "PayOS yêu cầu số tiền thanh toán tối thiểu 2.000đ. Vui lòng chọn thanh toán COD.");
                return View("Checkout", model);
            }

            // Mở transaction để lưu đơn hàng, trừ tồn kho và chuyển hướng thanh toán
            using (var tran = db.Database.BeginTransaction())
            {
                try
                {
                    Order donHang = LuuDonHangVaTruKho(model, cart, dsSanPhamDB, phuongThucTT, voucherApDung, tienGiam, tongThanhToanCuoi);

                    if (phuongThucTT == "PayOS" && tongThanhToanCuoi <= 0m)
                    {
                        donHang.OrderStatus = "Đã thanh toán";
                        db.SaveChanges();
                        tran.Commit();
                        XoaGioHangSauDatHang();
                        return RedirectToAction("OrderSuccess", new { id = donHang.OrderId });
                    }

                    if (phuongThucTT == "PayOS")
                    {
                        long payOSOrderCode = PayOSService.TaoMaGiaoDich(donHang.OrderId);
                        PayOSPaymentRequest yeuCauPayOS = TaoYeuCauPayOS(donHang, cart, tienGiam, payOSOrderCode);
                        PayOSCreatePaymentResult kqPayOS = await payOS.TaoLinkThanhToanAsync(yeuCauPayOS);
                        if (!kqPayOS.Success || string.IsNullOrWhiteSpace(kqPayOS.CheckoutUrl))
                        {
                            tran.Rollback();
                            ModelState.AddModelError("", kqPayOS.Message ?? "Không thể tạo liên kết thanh toán PayOS.");
                            return View("Checkout", model);
                        }

                        tran.Commit();
                        Session["PendingPayOSOrderId"] = donHang.OrderId;
                        Session["PendingPayOSOrderCode"] = payOSOrderCode;
                        return Redirect(kqPayOS.CheckoutUrl);
                    }

                    tran.Commit();
                    XoaGioHangSauDatHang();
                    return RedirectToAction("OrderSuccess", new { id = donHang.OrderId });
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    ModelState.AddModelError("", "Có lỗi xảy ra khi đặt hàng: " + ex.Message);
                    return View("Checkout", model);
                }
            }
        }

        // Tách mã giao dịch PayOS và mã đơn hàng gốc từ URL hoặc Session
        private void LayThongTinDonPayOS(long? orderCode, out long maGiaoDich, out int orderId)
        {
            maGiaoDich = 0;
            if (orderCode.HasValue)
            {
                maGiaoDich = orderCode.Value;
            }
            else if (Session["PendingPayOSOrderCode"] != null)
            {
                maGiaoDich = Convert.ToInt64(Session["PendingPayOSOrderCode"]);
            }

            orderId = 0;
            if (maGiaoDich > 0)
            {
                orderId = PayOSService.TachMaDonHang(maGiaoDich);
            }
            else if (Session["PendingPayOSOrderId"] != null)
            {
                orderId = Convert.ToInt32(Session["PendingPayOSOrderId"]);
            }
        }

        // Xử lý khi khách thanh toán PayOS xong quay về website
        [HttpGet]
        [ActionName("PayOSReturn")]
        public async Task<ActionResult> KetQuaThanhToanPayOS(string code, string id, bool? cancel, string status, long? orderCode)
        {
            long maGiaoDich;
            int orderId;
            LayThongTinDonPayOS(orderCode, out maGiaoDich, out orderId);

            if (orderId <= 0)
            {
                TempData["CartError"] = "Không tìm thấy thông tin đơn hàng thanh toán PayOS.";
                return RedirectToAction("Checkout");
            }

            PayOSPaymentInfoResult thongTin = null;
            if (maGiaoDich > 0 && payOS.IsConfigured)
            {
                thongTin = await payOS.LayThongTinThanhToanAsync(maGiaoDich);
            }

            bool daThanhToan = false;
            if (thongTin != null && thongTin.Success && thongTin.Status != null)
            {
                if (thongTin.Status.Trim().ToUpper() == "PAID")
                {
                    daThanhToan = true;
                }
            }

            bool daHuy = (cancel == true);
            if (!daHuy && !string.IsNullOrWhiteSpace(status) && status.Trim().ToUpper() == "CANCELLED")
            {
                daHuy = true;
            }
            if (!daHuy && thongTin != null && thongTin.Success && thongTin.Status != null)
            {
                string st = thongTin.Status.Trim().ToUpper();
                if (st == "CANCELLED" || st == "EXPIRED")
                {
                    daHuy = true;
                }
            }

            if (daThanhToan)
            {
                Order donHang = db.Orders.FirstOrDefault(o => o.OrderId == orderId);
                if (donHang != null && donHang.OrderStatus != "Đã thanh toán")
                {
                    donHang.OrderStatus = "Đã thanh toán";
                    db.SaveChanges();
                }

                XoaGioHangSauDatHang(donHang?.UserId);
                Session["PendingPayOSOrderId"] = null;
                Session["PendingPayOSOrderCode"] = null;
                TempData["PaymentNotice"] = "Thanh toán qua PayOS đã được xác nhận thành công!";
                return RedirectToAction("OrderSuccess", new { id = orderId });
            }

            if (daHuy)
            {
                HuyDonHangChoPayOS(orderId);
                Session["PendingPayOSOrderId"] = null;
                Session["PendingPayOSOrderCode"] = null;
                TempData["CartError"] = "Giao dịch PayOS đã bị hủy. Giỏ hàng của bạn vẫn được giữ nguyên.";
                return RedirectToAction("Checkout");
            }

            TempData["PaymentNotice"] = "Đơn hàng đang chờ hệ thống PayOS xác nhận thanh toán.";
            return RedirectToAction("OrderSuccess", new { id = orderId });
        }

        // Xử lý khi khách bấm nút Hủy trên trang PayOS
        [HttpGet]
        [ActionName("PayOSCancel")]
        public ActionResult HuyThanhToanPayOS(string code, string id, bool? cancel, string status, long? orderCode)
        {
            long maGiaoDich;
            int orderId;
            LayThongTinDonPayOS(orderCode, out maGiaoDich, out orderId);

            if (orderId > 0)
            {
                HuyDonHangChoPayOS(orderId);
            }

            Session["PendingPayOSOrderId"] = null;
            Session["PendingPayOSOrderCode"] = null;
            TempData["CartError"] = "Bạn đã hủy thanh toán PayOS. Giỏ hàng vẫn được giữ nguyên để bạn chọn phương thức khác hoặc thử lại.";
            return RedirectToAction("Checkout");
        }

        // Nhận thông báo tự động (Webhook) từ PayOS khi khách chuyển khoản thành công
        [HttpPost]
        [ActionName("PayOSWebhook")]
        public ActionResult NhanThongBaoPayOS()
        {
            try
            {
                Request.InputStream.Position = 0;
                string rawBody = "";
                using (StreamReader reader = new StreamReader(Request.InputStream, Encoding.UTF8))
                {
                    rawBody = reader.ReadToEnd();
                }

                if (string.IsNullOrWhiteSpace(rawBody))
                {
                    return new HttpStatusCodeResult(400);
                }

                JObject payload = JObject.Parse(rawBody);
                JObject dataObj = payload["data"] as JObject;
                string signature = null;
                if (payload["signature"] != null)
                {
                    signature = payload["signature"].ToString();
                }
                string code = null;
                if (payload["code"] != null)
                {
                    code = payload["code"].ToString();
                }

                if (!payOS.KiemTraChuKyWebhook(dataObj, signature))
                {
                    return new HttpStatusCodeResult(400, "Invalid signature");
                }

                if (code == "00" && dataObj != null && dataObj["orderCode"] != null)
                {
                    long maGiaoDich;
                    if (long.TryParse(dataObj["orderCode"].ToString(), out maGiaoDich))
                    {
                        int orderId = PayOSService.TachMaDonHang(maGiaoDich);
                        Order donHang = db.Orders.FirstOrDefault(o => o.OrderId == orderId);
                        if (donHang != null && donHang.OrderStatus != "Đã hủy" && donHang.OrderStatus != "Đã thanh toán")
                        {
                            donHang.OrderStatus = "Đã thanh toán";
                            db.SaveChanges();
                        }
                    }
                }

                return Json(new { success = true });
            }
            catch
            {
                return new HttpStatusCodeResult(400);
            }
        }

        // Hủy đơn hàng đang chờ PayOS, đồng thời hoàn lại tồn kho và lượt dùng voucher
        private void HuyDonHangChoPayOS(int orderId)
        {
            Order donHang = db.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == orderId);

            if (donHang == null || donHang.OrderStatus != "Chờ thanh toán PayOS")
            {
                return;
            }

            foreach (OrderDetail chiTiet in donHang.OrderDetails)
            {
                Product sp = db.Products.Find(chiTiet.ProductId);
                if (sp != null)
                {
                    sp.Stock = (sp.Stock ?? 0) + chiTiet.Quantity;
                }
            }

            donHang.OrderStatus = "Đã hủy";

            if (donHang.VoucherId.HasValue)
            {
                Voucher voucher = db.Vouchers.Find(donHang.VoucherId.Value);
                if (voucher != null && voucher.UsedCount > 0)
                {
                    voucher.UsedCount = voucher.UsedCount - 1;
                }
            }

            db.SaveChanges();
        }

        // Trang hiển thị thông tin sau khi đặt hàng thành công
        [ActionName("OrderSuccess")]
        public ActionResult DatHangThanhCong(int id)
        {
            Order donHang = db.Orders
                .Include(o => o.OrderDetails.Select(d => d.Product))
                .FirstOrDefault(o => o.OrderId == id);

            if (donHang == null)
            {
                return HttpNotFound();
            }

            List<CartItem> danhSach = donHang.OrderDetails.Select(d =>
            {
                string tenSp = "Sản phẩm #" + d.ProductId;
                if (d.Product != null)
                {
                    tenSp = d.Product.ProductName;
                }

                string anh = "~/assets/img/default.png";
                if (d.Product != null && !string.IsNullOrWhiteSpace(d.Product.ImageUrl))
                {
                    anh = d.Product.ImageUrl;
                }

                return new CartItem
                {
                    MaSP = d.ProductId,
                    TenSP = tenSp,
                    AnhBia = anh,
                    Gia = d.UnitPrice,
                    SoLuong = d.Quantity,
                    MauSac = d.SelectedColor,
                    KichThuoc = d.SelectedSize
                };
            }).ToList();

            decimal tienHang = danhSach.Sum(x => x.ThanhTien);

            decimal phiShip = donHang.TotalAmount + donHang.DiscountAmount - tienHang;
            if (phiShip < 0m)
            {
                phiShip = 0m;
            }

            OrderSuccessViewModel model = new OrderSuccessViewModel();
            model.OrderId = donHang.OrderId;
            model.OrderDate = donHang.OrderDate ?? DateTime.Now;
            model.OrderStatus = donHang.OrderStatus;
            model.CustomerName = donHang.CustomerName;
            model.CustomerPhone = donHang.CustomerPhone;
            model.CustomerEmail = donHang.CustomerEmail;
            model.ShippingAddress = donHang.ShippingAddress;
            model.Note = donHang.Note;
            model.PaymentMethod = donHang.PaymentMethod;
            model.SubTotal = tienHang;
            model.ShippingFee = phiShip;
            model.VoucherCode = donHang.VoucherCode;
            model.DiscountAmount = donHang.DiscountAmount;
            model.TotalAmount = donHang.TotalAmount;
            model.Items = danhSach;

            return View("OrderSuccess", model);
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
