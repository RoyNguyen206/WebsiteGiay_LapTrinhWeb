
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Website_Giay.Models;
using Website_Giay.Services;
using Website_Giay.ViewModels;

namespace Website_Giay.Controllers
{
    public class AccountController : Controller
    {
        private static readonly HttpClient FirebaseHttpClient =
            new HttpClient();

        private readonly ShoeStoreDBEntities db =
            new ShoeStoreDBEntities();

        // Lấy thông tin tài khoản đang đăng nhập.
        private User LayNguoiDungHienTai()
        {
            if (Session["UserId"] == null)
            {
                return null;
            }

            int userId;

            if (!int.TryParse(
                Session["UserId"].ToString(),
                out userId
            ))
            {
                return null;
            }

            // Luon xac minh tai khoan tu SQL Server

            User user = db.Users
                .FirstOrDefault(u => u.UserId == userId);

            if (user == null)
            {
                Session.Clear();
                return null;
            }

            return user;
        }

        // Lưu thông tin người dùng vào session.
        private void LuuSession(User user, string authProvider = "local")
        {
            Session["User"] = new User
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                CreatedDate = user.CreatedDate
            };

            Session["UserId"] = user.UserId;
            Session["UserName"] = user.FullName;
            Session["UserEmail"] = user.Email;
            Session["UserRole"] = user.Role;
            Session["AuthProvider"] = authProvider;
        }

        private bool CoMatKhauUngDung(int userId)
        {
            try
            {
                db.Database.ExecuteSqlCommand(
                    "IF OBJECT_ID('dbo.UserAuthProviders', 'U') IS NULL "
                    + "BEGIN "
                    + "CREATE TABLE dbo.UserAuthProviders ("
                    + "UserAuthProviderId INT IDENTITY(1,1) PRIMARY KEY, "
                    + "UserId INT NOT NULL, "
                    + "ProviderName NVARCHAR(20) NOT NULL, "
                    + "HasPassword BIT NOT NULL DEFAULT 0, "
                    + "CONSTRAINT UQ_UserAuthProviders_User_Provider "
                    + "UNIQUE (UserId, ProviderName), "
                    + "CONSTRAINT FK_UserAuthProviders_Users "
                    + "FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)"
                    + "); "
                    + "END"
                );

                int count = db.Database.SqlQuery<int>(
                    "SELECT COUNT(*) FROM dbo.UserAuthProviders "
                    + "WHERE UserId = @p0 "
                    + "AND ProviderName = @p1 "
                    + "AND HasPassword = 1",
                    userId,
                    "local"
                ).FirstOrDefault();

                return count > 0;
            }
            catch
            {
                return false;
            }
        }

        private void LuuTrangThaiMatKhauUngDung(int userId)
        {
            db.Database.ExecuteSqlCommand(
                "IF EXISTS ("
                + "SELECT 1 FROM dbo.UserAuthProviders "
                + "WHERE UserId = @p0 AND ProviderName = @p1"
                + ") "
                + "UPDATE dbo.UserAuthProviders "
                + "SET HasPassword = 1 "
                + "WHERE UserId = @p0 AND ProviderName = @p1 "
                + "ELSE "
                + "INSERT INTO dbo.UserAuthProviders "
                + "(UserId, ProviderName, HasPassword) "
                + "VALUES (@p0, @p1, 1)",
                userId,
                "local"
            );
        }

        // Đăng nhập bằng biểu mẫu GET (đoạn mã hiện đã vô hiệu hóa).

        //[HttpGet]
        //public ActionResult Login(string returnUrl)
        //{
        //    if (Session["UserId"] != null)
        //    {
        //        User user = LayNguoiDungHienTai();

        //        if (user != null)
        //        {
        //            if (user.Role == "Admin")
        //            {
        //                return RedirectToAction(
        //                    "Index",
        //                    "Admin"
        //                );
        //            }

        //            return RedirectToAction(
        //                "Index",
        //                "Home"
        //            );
        //        }
        //    }

        //    return View(
        //        new LoginViewModel
        //        {
        //            ReturnUrl = returnUrl
        //        }
        //    );
        //}

        // Xử lý đăng nhập bằng biểu mẫu POST (đoạn mã hiện đã vô hiệu hóa).

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Login(LoginViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }

        //    try
        //    {
        //        string email = model.Email
        //            .Trim()
        //            .ToLowerInvariant();

        //        User user = db.Users
        //            .FirstOrDefault(u => u.Email == email);

        //        bool hopLe = user != null
        //            && user.Password == model.Password;

        //        if (!hopLe)
        //        {
        //            ModelState.AddModelError(
        //                "",
        //                "Email hoặc mật khẩu không chính xác."
        //            );

        //            return View(model);
        //        }

        //        Session.Clear();

        //        LuuSession(user);

        //        if (user.Role == "Admin")
        //        {
        //            return RedirectToAction(
        //                "Index",
        //                "Admin"
        //            );
        //        }

        //        if (
        //            !string.IsNullOrWhiteSpace(model.ReturnUrl)
        //            && Url.IsLocalUrl(model.ReturnUrl)
        //        )
        //        {
        //            return Redirect(model.ReturnUrl);
        //        }

        //        return RedirectToAction(
        //            "Index",
        //            "Home"
        //        );
        //    }
        //    catch (Exception)
        //    {
        //        ModelState.AddModelError(
        //            "",
        //            "Không thể xác thực tài khoản lúc này. "
        //            + "Vui lòng thử lại sau."
        //        );

        //        return View(model);
        //    }
        //}

        // Đăng ký bằng biểu mẫu GET (đoạn mã hiện đã vô hiệu hóa).

        //[HttpGet]
        //public ActionResult Register()
        //{
        //    if (Session["UserId"] != null)
        //    {
        //        User user = LayNguoiDungHienTai();

        //        if (user != null)
        //        {
        //            return RedirectToAction(
        //                "Index",
        //                "Home"
        //            );
        //        }
        //    }

        //    return View(new RegisterViewModel());
        //}

        // Xử lý đăng ký bằng biểu mẫu POST (đoạn mã hiện đã vô hiệu hóa).

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Register(RegisterViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }

        //    try
        //    {
        //        string email = model.Email
        //            .Trim()
        //            .ToLowerInvariant();

        //        bool trungEmail = db.Users
        //            .Any(u => u.Email == email);

        //        if (trungEmail)
        //        {
        //            ModelState.AddModelError(
        //                "Email",
        //                "Email này đã được sử dụng."
        //            );

        //            return View(model);
        //        }

        //        User newUser = new User
        //        {
        //            FullName = model.FullName.Trim(),
        //            Email = email,
        //            Password = PasswordService.HashPassword(
        //                model.Password
        //            ),
        //            PhoneNumber = model.PhoneNumber.Trim(),
        //            Address = model.Address,
        //            Role = "Customer",
        //            CreatedDate = DateTime.Now
        //        };

        //        db.Users.Add(newUser);
        //        db.SaveChanges();

        //        Session.Clear();
        //        LuuSession(newUser);

        //        return RedirectToAction(
        //            "Index",
        //            "Home"
        //        );
        //    }
        //    catch (DbUpdateException)
        //    {
        //        ModelState.AddModelError(
        //            "",
        //            "Không thể tạo tài khoản. "
        //            + "Email có thể đã được sử dụng."
        //        );
        //    }
        //    catch (Exception)
        //    {
        //        ModelState.AddModelError(
        //            "",
        //            "Không thể đăng ký tài khoản lúc này."
        //        );
        //    }

        //    return View(model);
        //}


        // Đăng nhập - GET
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            if (Session["UserId"] != null)
            {
                User user = LayNguoiDungHienTai();
                if (user != null)
                {
                    if (user.Role == "Admin")
                        return RedirectToAction("Index", "Admin");
                    return RedirectToAction("Index", "Home");
                }
            }
            var model = new AuthViewModels
            {
                Login = new LoginViewModel
                {
                    ReturnUrl = returnUrl
                },
                ActiveForm = "login"
            };
            return View("Auth", model);
        }

        // Đăng nhập - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(
            [Bind(Prefix = "Login")] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Auth", new AuthViewModels
                {
                    Login = model,
                    ActiveForm = "login"
                });
            }
            try
            {
                string email = model.Email.Trim().ToLowerInvariant();
                User user = db.Users.FirstOrDefault(
                    u => u.Email == email
                );
                bool hopLe = user != null
                    && PasswordService.VerifyPassword(
                        model.Password,
                        user.Password
                    );
                if (!hopLe)
                {
                    ModelState.AddModelError(
                        "",
                        "Email hoặc mật khẩu không chính xác."
                    );
                    return View("Auth", new AuthViewModels
                    {
                        Login = model,
                        ActiveForm = "login"
                    });
                }
                Session.Clear();
                LuuSession(user, "local");
                if (user.Role == "Admin")
                    return RedirectToAction("Index", "Admin");
                if (!string.IsNullOrWhiteSpace(model.ReturnUrl)
                    && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể xác thực tài khoản lúc này."
                );
                return View("Auth", new AuthViewModels
                {
                    Login = model,
                    ActiveForm = "login"
                });
            }
        }

        // Đăng ký - GET
        [HttpGet]
        public ActionResult Register()
        {
            if (Session["UserId"] != null)
            {
                User user = LayNguoiDungHienTai();
                if (user != null)
                    return RedirectToAction("Index", "Home");
            }
            var model = new AuthViewModels
            {
                ActiveForm = "register"
            };
            return View("Auth", model);
        }

        // Đăng ký - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(
            [Bind(Prefix = "Register")] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Auth", new AuthViewModels
                {
                    Register = model,
                    ActiveForm = "register"
                });
            }
            try
            {
                string email = model.Email.Trim().ToLowerInvariant();
                bool trungEmail = db.Users.Any(
                    u => u.Email == email
                );
                if (trungEmail)
                {
                    ModelState.AddModelError(
                        "Register.Email",
                        "Email này đã được sử dụng."
                    );
                    return View("Auth", new AuthViewModels
                    {
                        Register = model,
                        ActiveForm = "register"
                    });
                }
                User newUser = new User
                {
                    FullName = model.FullName.Trim(),
                    Email = email,
                    Password = PasswordService.HashPassword(
                        model.Password
                    ),
                    PhoneNumber = model.PhoneNumber.Trim(),
                    Address = model.Address,
                    Role = "Customer",
                    CreatedDate = DateTime.Now
                };
                db.Users.Add(newUser);
                db.SaveChanges();
                Session.Clear();
                LuuSession(newUser);
                return RedirectToAction("Index", "Home");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể tạo tài khoản. Email có thể đã được sử dụng."
                );
            }
            catch (Exception)
            {
                ModelState.AddModelError(
                    "",
                    "Không thể đăng ký tài khoản lúc này."
                );
            }
            return View("Auth", new AuthViewModels
            {
                Register = model,
                ActiveForm = "register"
            });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> GoogleLogin(
            string idToken,
            string returnUrl)
        {
            return await FirebaseProviderLogin(
                "google.com",
                "Google",
                "google",
                idToken,
                returnUrl
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> FacebookLogin(
            string idToken,
            string returnUrl)
        {
            return await FirebaseProviderLogin(
                "facebook.com",
                "Facebook",
                "facebook",
                idToken,
                returnUrl
            );
        }

        private async Task<ActionResult> FirebaseProviderLogin(
            string providerId,
            string providerName,
            string sessionProvider,
            string idToken,
            string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(idToken)
                || idToken.Length > 8192)
            {
                Response.StatusCode = 400;
                Response.TrySkipIisCustomErrors = true;
                return Json(new
                {
                    success = false,
                    message = "Không nhận được thông tin đăng nhập "
                        + providerName
                        + "."
                });
            }

            string apiKey = ConfigurationManager.AppSettings["FirebaseApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                Response.StatusCode = 500;
                Response.TrySkipIisCustomErrors = true;
                return Json(new
                {
                    success = false,
                    message = "Website chưa được cấu hình Firebase."
                });
            }

            string lookupUrl =
                "https://identitytoolkit.googleapis.com/v1/accounts:lookup?key="
                + Uri.EscapeDataString(apiKey);

            string requestJson = JsonConvert.SerializeObject(new
            {
                idToken = idToken
            });

            JObject lookupResult;
            try
            {
                using (var content = new StringContent(
                    requestJson,
                    Encoding.UTF8,
                    "application/json"))
                using (HttpResponseMessage response =
                    await FirebaseHttpClient.PostAsync(lookupUrl, content))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        Response.StatusCode = (int)response.StatusCode >= 500
                            ? 503
                            : 401;
                        Response.TrySkipIisCustomErrors = true;
                        return Json(new
                        {
                            success = false,
                            message = (int)response.StatusCode >= 500
                                ? "Dịch vụ xác thực "
                                    + providerName
                                    + " đang gặp sự cố. Vui lòng thử lại."
                                : "Thông tin đăng nhập "
                                    + providerName
                                    + " không hợp lệ."
                        });
                    }

                    string responseJson =
                        await response.Content.ReadAsStringAsync();
                    lookupResult = JObject.Parse(responseJson);
                }
            }
            catch (HttpRequestException ex)
            {
                Trace.TraceError("Firebase token lookup failed: {0}", ex);
                Response.StatusCode = 503;
                Response.TrySkipIisCustomErrors = true;
                return Json(new
                {
                    success = false,
                    message = "Không thể kết nối dịch vụ xác thực. Vui lòng thử lại."
                });
            }
            catch (TaskCanceledException ex)
            {
                Trace.TraceError("Firebase token lookup timed out: {0}", ex);
                Response.StatusCode = 503;
                Response.TrySkipIisCustomErrors = true;
                return Json(new
                {
                    success = false,
                    message = "Dịch vụ xác thực phản hồi quá lâu. Vui lòng thử lại."
                });
            }
            catch (JsonReaderException ex)
            {
                Trace.TraceError("Firebase returned an invalid response: {0}", ex);
                Response.StatusCode = 502;
                Response.TrySkipIisCustomErrors = true;
                return Json(new
                {
                    success = false,
                    message = "Không đọc được phản hồi xác thực. Vui lòng thử lại."
                });
            }

            JArray firebaseUsers = lookupResult["users"] as JArray;
            JObject firebaseUser = firebaseUsers != null
                ? firebaseUsers.FirstOrDefault() as JObject
                : null;

            JArray providers = firebaseUser != null
                ? firebaseUser["providerUserInfo"] as JArray
                : null;
            bool signedInWithProvider = providers != null
                && providers.Any(provider =>
                    string.Equals(
                        (string)provider["providerId"],
                        providerId,
                        StringComparison.Ordinal));

            string email = firebaseUser != null
                ? (string)firebaseUser["email"]
                : null;
            string firebaseUid = firebaseUser != null
                ? (string)firebaseUser["localId"]
                : null;
            bool emailVerified = firebaseUser != null
                && (bool?)firebaseUser["emailVerified"] == true;
            bool hasVerifiedEmail = emailVerified
                && !string.IsNullOrWhiteSpace(email)
                && email.Length <= 150;

            if (!signedInWithProvider
                || string.IsNullOrWhiteSpace(firebaseUid)
                || firebaseUid.Length > 120
                || (providerId != "facebook.com" && !hasVerifiedEmail))
            {
                Response.StatusCode = 401;
                Response.TrySkipIisCustomErrors = true;
                return Json(new
                {
                    success = false,
                    message = "Tài khoản " + providerName + " không hợp lệ."
                });
            }

            if (!hasVerifiedEmail)
            {
                email = "facebook."
                    + firebaseUid
                    + "@facebook.invalid";
            }
            else
            {
                email = email.Trim().ToLowerInvariant();
            }
            User user = db.Users.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                string fullName = (string)firebaseUser["displayName"];
                if (string.IsNullOrWhiteSpace(fullName))
                {
                    fullName = providerId == "facebook.com"
                        ? "Khách hàng Facebook"
                        : email.Split('@')[0];
                }

                fullName = fullName.Trim();
                if (fullName.Length > 100)
                {
                    fullName = fullName.Substring(0, 100);
                }

                user = new User
                {
                    FullName = fullName,
                    Email = email,
                    Password = PasswordService.HashPassword(
                        Guid.NewGuid().ToString("N")),
                    Role = "Customer",
                    CreatedDate = DateTime.Now
                };

                db.Users.Add(user);
                try
                {
                    db.SaveChanges();
                }
                catch (DbUpdateException ex)
                {
                    Trace.TraceError("Could not create Firebase user: {0}", ex);
                    Response.StatusCode = 500;
                    Response.TrySkipIisCustomErrors = true;
                    return Json(new
                    {
                        success = false,
                        message = "Không thể tạo tài khoản. Vui lòng thử lại."
                    });
                }
            }

            Session.Clear();
            LuuSession(user, sessionProvider);

            string redirectUrl = user.Role == "Admin"
                ? Url.Action("Index", "Admin")
                : (!string.IsNullOrWhiteSpace(returnUrl)
                    && Url.IsLocalUrl(returnUrl)
                    ? returnUrl
                    : Url.Action("Index", "Home"));

            return Json(new
            {
                success = true,
                redirectUrl = redirectUrl
            });
        }


        // Đăng xuất người dùng.
        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction(
                "Index",
                "Home"
            );
        }

        // Dang xuat va mo lai man hinh de chon tai khoan Google khac.
        [HttpGet]
        public ActionResult SwitchGoogleAccount()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }

            Session.Clear();
            Session.Abandon();

            return RedirectToAction(
                "Login",
                new { switchAccount = "1" }
            );
        }

        // Dang xuat va mo lai man hinh de chon tai khoan Facebook khac.
        [HttpGet]
        public ActionResult SwitchFacebookAccount()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }

            Session.Clear();
            Session.Abandon();

            return RedirectToAction(
                "Login",
                new { switchAccount = "1" }
            );
        }

        // Hiển thị hồ sơ và lịch sử mua hàng.
        [HttpGet]
        public new ActionResult Profile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            User user = LayNguoiDungHienTai();

            if (user == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            ProfileViewModel model =
                new ProfileViewModel();

            model.User = new UserViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                Role = user.Role,
                CreatedDate = user.CreatedDate ?? DateTime.Now
            };

            var orders = db.Orders
                .Include(
                    o => o.OrderDetails.Select(
                        d => d.Product
                    )
                )
                .Include(o => o.Payments)
                .Where(o => o.UserId == user.UserId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            model.OrderHistory = orders
                .Select(o => new OrderViewModel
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

                    Details = o.OrderDetails
                        .Select(d => new OrderDetailItemViewModel
                        {
                            ProductId = d.ProductId,

                            ProductName = d.Product != null
                                ? d.Product.ProductName
                                : "Sản phẩm",

                            ImageUrl = d.Product != null
                                ? d.Product.ImageUrl
                                : "",

                            SelectedColor = d.SelectedColor,
                            SelectedSize = d.SelectedSize,
                            Quantity = d.Quantity,
                            UnitPrice = d.UnitPrice,
                            HasReviewed = db.ProductReviews.Any(r =>
                                r.ProductId == d.ProductId &&
                                r.UserId == user.UserId),
                            CanReview = o.OrderStatus == "Đã giao" &&
                                (o.PaymentMethod == "COD" ||
                                 o.Payments.Any(p => p.Status == "Đã thanh toán" || p.Status == "PAID")) &&
                                !db.ProductReviews.Any(r =>
                                    r.ProductId == d.ProductId &&
                                    r.UserId == user.UserId)
                        })
                        .ToList()
                })
                .ToList();

            return View(model);
        }

        // Hiển thị biểu mẫu chỉnh sửa hồ sơ.
        [HttpGet]
        public ActionResult EditProfile()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            User user = LayNguoiDungHienTai();

            if (user == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            EditProfileViewModel model =
                new EditProfileViewModel
                {
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address
                };

            return View(model);
        }

        // Lưu thay đổi hồ sơ người dùng.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(
            EditProfileViewModel model
        )
        {
            if (Session["UserId"] == null)
            {
                return new HttpStatusCodeResult(401);
            }

            User user = LayNguoiDungHienTai();

            if (user == null)
            {
                return new HttpStatusCodeResult(401);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            user.FullName = model.FullName.Trim();
            user.PhoneNumber = model.PhoneNumber.Trim();
            user.Address = model.Address;

            db.SaveChanges();

            LuuSession(user);

            TempData["Success"] =
                "Cập nhật hồ sơ thành công!";

            return RedirectToAction("Profile");
        }

        // Tao mat khau local cho tai khoan dang nhap bang Google.
        [HttpGet]
        public ActionResult SetLocalPassword()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }

            int userId = (int)Session["UserId"];
            ViewBag.HasLocalPassword = CoMatKhauUngDung(userId);

            return View(new SetLocalPasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetLocalPassword(
            SetLocalPasswordViewModel model)
        {
            if (Session["UserId"] == null)
            {
                return new HttpStatusCodeResult(401);
            }

            if (!ModelState.IsValid)
            {
                int userId = (int)Session["UserId"];
                ViewBag.HasLocalPassword = CoMatKhauUngDung(userId);
                return View(model);
            }

            User user = LayNguoiDungHienTai();
            if (user == null)
            {
                return new HttpStatusCodeResult(401);
            }

            bool daCoMatKhau =
                CoMatKhauUngDung(user.UserId);

            if (daCoMatKhau)
            {
                bool matKhauCuDung =
                    PasswordService.VerifyPassword(
                        model.OldPassword,
                        user.Password);

                if (!matKhauCuDung)
                {
                    ModelState.AddModelError(
                        "OldPassword",
                        "Mật khẩu hiện tại không chính xác.");

                    ViewBag.HasLocalPassword = true;
                    return View(model);
                }
            }

            user.Password = PasswordService.HashPassword(model.NewPassword);
            db.SaveChanges();
            LuuTrangThaiMatKhauUngDung(user.UserId);
            LuuSession(user, "google");

            TempData["Success"] =
                "Tạo mật khẩu ứng dụng thành công. "
                + "Bạn có thể đăng nhập bằng email và mật khẩu.";

            return RedirectToAction("Profile");
        }

        // Hiển thị biểu mẫu đổi mật khẩu.
        [HttpGet]
        public ActionResult ChangePassword()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }

            if (string.Equals(
                Session["AuthProvider"] as string,
                "google",
                StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("SetLocalPassword");
            }

            User user = LayNguoiDungHienTai();

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View(new ChangePasswordViewModel());
        }

        // Cập nhật mật khẩu người dùng.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(
            ChangePasswordViewModel model
        )
        {
            if (Session["UserId"] == null)
            {
                return new HttpStatusCodeResult(401);
            }

            User user = LayNguoiDungHienTai();

            if (user == null)
            {
                return new HttpStatusCodeResult(401);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool matKhauCuDung =
                PasswordService.VerifyPassword(
                    model.OldPassword,
                    user.Password
                );

            if (!matKhauCuDung)
            {
                ModelState.AddModelError(
                    "OldPassword",
                    "Mật khẩu hiện tại không chính xác."
                );

                return View(model);
            }

            if (model.OldPassword == model.NewPassword)
            {
                ModelState.AddModelError(
                    "NewPassword",
                    "Mật khẩu mới phải khác mật khẩu cũ."
                );

                return View(model);
            }

            user.Password = PasswordService.HashPassword(
                model.NewPassword
            );

            db.SaveChanges();

            Session.Clear();
            Session.Abandon();

            TempData["Success"] =
                "Đổi mật khẩu thành công. "
                + "Vui lòng đăng nhập lại.";

            return RedirectToAction("Login");
        }

        // Gửi đánh giá sản phẩm từ đơn hàng đã giao.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitProductReview(int orderId, int productId, int rating, string comment)
        {
            if (Session["UserId"] == null)
                return Json(new { success = false, message = "Vui lòng đăng nhập để đánh giá." });

            User user = LayNguoiDungHienTai();
            if (user == null)
                return Json(new { success = false, message = "Phiên đăng nhập không hợp lệ." });

            if (rating < 1 || rating > 5)
                return Json(new { success = false, message = "Số sao phải từ 1 đến 5." });
            if (string.IsNullOrWhiteSpace(comment))
                return Json(new { success = false, message = "Vui lòng nhập nội dung đánh giá." });

            var order = db.Orders
                .Include(o => o.Payments)
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == orderId && o.UserId == user.UserId);

            if (order == null || order.OrderStatus != "Đã giao")
                return Json(new { success = false, message = "Chỉ có thể đánh giá đơn hàng đã giao." });

            bool paid = order.PaymentMethod == "COD" ||
                        order.Payments.Any(p => p.Status == "Đã thanh toán" || p.Status == "PAID");
            if (!paid)
                return Json(new { success = false, message = "Đơn hàng chưa được thanh toán." });

            if (!order.OrderDetails.Any(d => d.ProductId == productId))
                return Json(new { success = false, message = "Sản phẩm không thuộc đơn hàng này." });

            if (db.ProductReviews.Any(r => r.UserId == user.UserId && r.ProductId == productId))
                return Json(new { success = false, message = "Bạn đã đánh giá sản phẩm này." });

            db.ProductReviews.Add(new ProductReview
            {
                ProductId = productId,
                UserId = user.UserId,
                CustomerName = user.FullName,
                Rating = rating,
                Comment = comment.Trim(),
                IsApproved = false,
                CreatedDate = DateTime.Now
            });
            db.SaveChanges();

            return Json(new { success = true, message = "Đã gửi đánh giá sản phẩm thành công." });
        }

        // Chuyển đến trang hồ sơ để xem lịch sử mua hàng.
        [HttpGet]
        public ActionResult OrderHistory()
        {
            // Profile da co san danh sach OrderHistory.
            // Su dung lai Profile de tranh trung logic.

            return RedirectToAction("Profile");
        }

        // Hiển thị chi tiết đơn hàng của người dùng.
        [HttpGet]
        public ActionResult OrderDetails(int id)
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login");
            }

            User user = LayNguoiDungHienTai();

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            Order order = db.Orders
                .Include(
                    o => o.OrderDetails.Select(
                        d => d.Product
                    )
                )
                .FirstOrDefault(
                    o => o.OrderId == id
                    && o.UserId == user.UserId
                );

            if (order == null)
            {
                return HttpNotFound();
            }

            OrderViewModel model = new OrderViewModel
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate ?? DateTime.Now,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                ShippingAddress = order.ShippingAddress,
                PaymentMethod = order.PaymentMethod,
                OrderStatus = order.OrderStatus,
                CancellationReason = OrderCancellationNote.GetReason(order.Note),
                TotalAmount = order.TotalAmount,

                Details = order.OrderDetails
                    .Select(d => new OrderDetailItemViewModel
                    {
                        ProductId = d.ProductId,

                        ProductName = d.Product != null
                            ? d.Product.ProductName
                            : "Sản phẩm",

                        ImageUrl = d.Product != null
                            ? d.Product.ImageUrl
                            : "",

                        SelectedColor = d.SelectedColor,
                        SelectedSize = d.SelectedSize,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice
                    })
                    .ToList()
            };

            return View(model);
        }

        // Hủy đơn hàng và hoàn lại số lượng tồn kho.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelOrder(int orderId, string reason)
        {
            if (Session["UserId"] == null)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để hủy đơn hàng." });
            }

            User user = LayNguoiDungHienTai();
            if (user == null)
            {
                return Json(new { success = false, message = "Phiên đăng nhập không hợp lệ." });
            }

            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 1000)
            {
                return Json(new { success = false, message = "Vui lòng nhập lý do hủy (tối đa 1000 ký tự)." });
            }

            Order order = db.Orders
                .Include(o => o.OrderDetails)
                .FirstOrDefault(o => o.OrderId == orderId && o.UserId == user.UserId);

            if (order == null)
            {
                return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
            }

            if (!string.Equals(order.PaymentMethod, "COD", StringComparison.OrdinalIgnoreCase))
            {
                return Json(new { success = false, message = "Chỉ có thể hủy đơn thanh toán khi nhận hàng (COD)." });
            }

            if (order.OrderStatus != "Đang xử lý" && order.OrderStatus != "Chờ xác nhận")
            {
                return Json(new { success = false, message = "Đơn hàng không còn ở trạng thái có thể hủy." });
            }

            int maxReasonLength = OrderCancellationNote.GetMaxReasonLength(order.Note);
            if (maxReasonLength == 0 || reason.Trim().Length > maxReasonLength)
            {
                return Json(new
                {
                    success = false,
                    message = "Lý do hủy vượt quá dung lượng ghi chú còn lại của đơn hàng (tối đa "
                        + maxReasonLength + " ký tự)."
                });
            }

            order.OrderStatus = "Đã hủy";
            order.Note = OrderCancellationNote.Append(order.Note, reason);
            foreach (OrderDetail detail in order.OrderDetails)
            {
                Product product = db.Products.Find(detail.ProductId);
                if (product != null)
                {
                    product.Stock = (product.Stock ?? 0) + detail.Quantity;
                }
            }

            db.SaveChanges();
            return Json(new { success = true, message = "Đã hủy đơn hàng và ghi nhận lý do." });
        }

        // Giải phóng tài nguyên cơ sở dữ liệu.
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
