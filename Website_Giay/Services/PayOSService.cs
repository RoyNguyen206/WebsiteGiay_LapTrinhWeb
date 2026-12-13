using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Website_Giay.Services
{
    public class PayOSItemData
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("price")]
        public int Price { get; set; }
    }

    public class PayOSPaymentRequest
    {
        public long OrderCode { get; set; }
        public int Amount { get; set; }
        public string Description { get; set; }
        public string BuyerName { get; set; }
        public string BuyerEmail { get; set; }
        public string BuyerPhone { get; set; }
        public string BuyerAddress { get; set; }
        public List<PayOSItemData> Items { get; set; } = new List<PayOSItemData>();
        public string ReturnUrl { get; set; }
        public string CancelUrl { get; set; }
    }

    public class PayOSCreatePaymentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Code { get; set; }
        public string CheckoutUrl { get; set; }
        public string QrCode { get; set; }
        public string PaymentLinkId { get; set; }
        public long OrderCode { get; set; }
    }

    public class PayOSPaymentInfoResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public int Amount { get; set; }
        public int AmountPaid { get; set; }
        public long OrderCode { get; set; }
    }

    public class PayOSService
    {
        private const string BaseApiUrl = "https://api-merchant.payos.vn/v2/payment-requests";
        private static readonly HttpClient httpClient = new HttpClient();

        private readonly string clientId;
        private readonly string apiKey;
        private readonly string checksumKey;

        // Đọc thông tin cấu hình PayOS từ file Web.config
        public PayOSService()
        {
            clientId = LayGiaTriCauHinh("PayOS_ClientId").Trim();
            apiKey = LayGiaTriCauHinh("PayOS_ApiKey").Trim();
            checksumKey = LayGiaTriCauHinh("PayOS_ChecksumKey").Trim();
        }

        private static string LayGiaTriCauHinh(string key)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value))
            {
                value = Environment.GetEnvironmentVariable(key);
            }
            return value ?? "";
        }

        // Kiểm tra đã điền đủ 3 khóa PayOS trong Web.config chưa
        public bool IsConfigured
        {
            get
            {
                return !string.IsNullOrWhiteSpace(clientId)
                    && !string.IsNullOrWhiteSpace(apiKey)
                    && !string.IsNullOrWhiteSpace(checksumKey);
            }
        }

        // Tạo mã giao dịch duy nhất gửi sang PayOS (ghép OrderId và 6 số thời gian)
        public static long TaoMaGiaoDich(int orderId)
        {
            long suffix = DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 1000000L;
            return (long)orderId * 1000000L + suffix;
        }

        // Tách lại OrderId gốc từ mã giao dịch PayOS
        public static int TachMaDonHang(long orderCode)
        {
            if (orderCode >= 1000000L)
            {
                return (int)(orderCode / 1000000L);
            }
            return (int)orderCode;
        }

        // Tạo link thanh toán QR trên PayOS
        public async Task<PayOSCreatePaymentResult> TaoLinkThanhToanAsync(PayOSPaymentRequest request)
        {
            if (!IsConfigured)
            {
                return new PayOSCreatePaymentResult
                {
                    Success = false,
                    Message = "Chưa cấu hình PayOS_ClientId, PayOS_ApiKey, PayOS_ChecksumKey trong Web.config."
                };
            }

            if (request == null || request.OrderCode <= 0 || request.Amount <= 0)
            {
                return new PayOSCreatePaymentResult
                {
                    Success = false,
                    Message = "Thông tin yêu cầu thanh toán PayOS không hợp lệ."
                };
            }

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            // Chuẩn hóa mô tả và tạo chữ ký HMAC-SHA256 theo đúng quy định của PayOS
            string moTaKhongDau = ChuanHoaMoTaKhongDau(request.Description, request.OrderCode);
            string chuoiKy = "amount=" + request.Amount
                + "&cancelUrl=" + request.CancelUrl
                + "&description=" + moTaKhongDau
                + "&orderCode=" + request.OrderCode
                + "&returnUrl=" + request.ReturnUrl;
            string signature = TinhMaBamHmacSha256(chuoiKy, checksumKey);

            var payload = new
            {
                orderCode = request.OrderCode,
                amount = request.Amount,
                description = moTaKhongDau,
                buyerName = request.BuyerName ?? "",
                buyerEmail = request.BuyerEmail ?? "",
                buyerPhone = request.BuyerPhone ?? "",
                buyerAddress = request.BuyerAddress ?? "",
                items = request.Items ?? new List<PayOSItemData>(),
                cancelUrl = request.CancelUrl,
                returnUrl = request.ReturnUrl,
                signature = signature
            };

            // Gửi request POST sang API PayOS
            string jsonBody = JsonConvert.SerializeObject(payload);
            using (HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Post, BaseApiUrl))
            {
                httpRequest.Headers.Add("x-client-id", clientId);
                httpRequest.Headers.Add("x-api-key", apiKey);
                httpRequest.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await httpClient.SendAsync(httpRequest))
                {
                    // Đọc kết quả JSON trả về từ PayOS
                    string responseText = await response.Content.ReadAsStringAsync();
                    JObject json = DocChuoiJson(responseText);

                    string code = "";
                    string desc = "";
                    JToken data = null;
                    if (json != null)
                    {
                        if (json["code"] != null) code = json["code"].ToString();
                        if (json["desc"] != null) desc = json["desc"].ToString();
                        data = json["data"];
                    }

                    if (response.IsSuccessStatusCode && code == "00" && data != null)
                    {
                        return new PayOSCreatePaymentResult
                        {
                            Success = true,
                            Code = code,
                            Message = string.IsNullOrWhiteSpace(desc) ? "Tạo link thanh toán PayOS thành công." : desc,
                            CheckoutUrl = data["checkoutUrl"] != null ? data["checkoutUrl"].ToString() : null,
                            QrCode = data["qrCode"] != null ? data["qrCode"].ToString() : null,
                            PaymentLinkId = data["paymentLinkId"] != null ? data["paymentLinkId"].ToString() : null,
                            OrderCode = request.OrderCode
                        };
                    }

                    string loi = !string.IsNullOrWhiteSpace(desc)
                        ? ("PayOS lỗi (" + code + "): " + desc)
                        : ("Không thể tạo link thanh toán PayOS (HTTP " + (int)response.StatusCode + ").");

                    return new PayOSCreatePaymentResult
                    {
                        Success = false,
                        Code = code,
                        Message = loi
                    };
                }
            }
        }

        // Kiểm tra lại trạng thái thanh toán của giao dịch trên PayOS
        public async Task<PayOSPaymentInfoResult> LayThongTinThanhToanAsync(long orderCode)
        {
            if (!IsConfigured)
            {
                return new PayOSPaymentInfoResult
                {
                    Success = false,
                    Message = "Chưa cấu hình PayOS trong Web.config."
                };
            }

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            string url = BaseApiUrl + "/" + orderCode;
            using (HttpRequestMessage httpRequest = new HttpRequestMessage(HttpMethod.Get, url))
            {
                httpRequest.Headers.Add("x-client-id", clientId);
                httpRequest.Headers.Add("x-api-key", apiKey);

                using (HttpResponseMessage response = await httpClient.SendAsync(httpRequest))
                {
                    string responseText = await response.Content.ReadAsStringAsync();
                    JObject json = DocChuoiJson(responseText);

                    string code = "";
                    string desc = "";
                    JToken data = null;
                    if (json != null)
                    {
                        if (json["code"] != null) code = json["code"].ToString();
                        if (json["desc"] != null) desc = json["desc"].ToString();
                        data = json["data"];
                    }

                    if (response.IsSuccessStatusCode && code == "00" && data != null)
                    {
                        int amount = data["amount"] != null ? (data["amount"].Value<int?>() ?? 0) : 0;
                        int amountPaid = data["amountPaid"] != null ? (data["amountPaid"].Value<int?>() ?? 0) : 0;

                        return new PayOSPaymentInfoResult
                        {
                            Success = true,
                            OrderCode = orderCode,
                            Status = data["status"] != null ? data["status"].ToString() : null,
                            Amount = amount,
                            AmountPaid = amountPaid,
                            Message = desc
                        };
                    }

                    string loi = !string.IsNullOrWhiteSpace(desc)
                        ? desc
                        : ("Không truy vấn được giao dịch PayOS (HTTP " + (int)response.StatusCode + ").");

                    return new PayOSPaymentInfoResult
                    {
                        Success = false,
                        OrderCode = orderCode,
                        Message = loi
                    };
                }
            }
        }

        // Kiểm tra chữ ký Webhook từ PayOS gửi về để tránh giả mạo
        public bool KiemTraChuKyWebhook(JObject dataObject, string receivedSignature)
        {
            if (!IsConfigured || dataObject == null || string.IsNullOrWhiteSpace(receivedSignature))
            {
                return false;
            }

            // Sắp xếp các thuộc tính theo thứ tự bảng chữ cái A-Z rồi ghép chuỗi key=value
            List<JProperty> danhSachThuocTinh = dataObject.Properties()
                .OrderBy(p => p.Name, StringComparer.Ordinal)
                .ToList();

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < danhSachThuocTinh.Count; i++)
            {
                if (i > 0) sb.Append("&");

                JProperty prop = danhSachThuocTinh[i];
                string value = "";
                if (prop.Value != null && prop.Value.Type != JTokenType.Null)
                {
                    if (prop.Value.Type == JTokenType.Object || prop.Value.Type == JTokenType.Array)
                    {
                        value = prop.Value.ToString(Formatting.None);
                    }
                    else
                    {
                        value = prop.Value.ToString();
                    }
                }

                sb.Append(prop.Name).Append("=").Append(value);
            }

            string chuKyTinhDuoc = TinhMaBamHmacSha256(sb.ToString(), checksumKey);
            return chuKyTinhDuoc.ToLower() == receivedSignature.Trim().ToLower();
        }

        // Hàm băm HMAC-SHA256 dùng chung
        private static string TinhMaBamHmacSha256(string data, string key)
        {
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);

            using (HMACSHA256 hmac = new HMACSHA256(keyBytes))
            {
                byte[] hash = hmac.ComputeHash(dataBytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        // Bỏ dấu tiếng Việt và cắt tối đa 25 ký tự cho nội dung chuyển khoản PayOS
        private static string ChuanHoaMoTaKhongDau(string description, long orderCode)
        {
            string input = string.IsNullOrWhiteSpace(description) ? ("DH " + orderCode) : description;
            string normalized = input.Normalize(NormalizationForm.FormD);

            StringBuilder sb = new StringBuilder();
            foreach (char ch in normalized)
            {
                UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (cat == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                char c = ch;
                if (ch == 'đ') c = 'd';
                else if (ch == 'Đ') c = 'D';

                bool laChuHoacSo = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ' ';
                if (laChuHoacSo)
                {
                    sb.Append(c);
                }
            }

            string result = sb.ToString().Trim();
            if (string.IsNullOrEmpty(result))
            {
                result = "DH " + orderCode;
            }

            if (result.Length > 25)
            {
                result = result.Substring(0, 25).Trim();
            }
            return result;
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
