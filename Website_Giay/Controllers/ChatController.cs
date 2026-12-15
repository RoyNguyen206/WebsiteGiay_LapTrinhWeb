using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;
using Website_Giay.Services;

namespace Website_Giay.Controllers
{
    public class ChatController : Controller
    {
        GeminiChatService chatService = new GeminiChatService();

        // Lấy lịch sử trò chuyện từ Session (nếu chưa có thì tạo danh sách mới)
        private List<ChatTurn> LayLichSuChat()
        {
            List<ChatTurn> history = Session["GeminiChatHistory"] as List<ChatTurn>;
            if (history == null)
            {
                history = new List<ChatTurn>();
                Session["GeminiChatHistory"] = history;
            }
            return history;
        }

        // Gửi tin nhắn người dùng tới Gemini AI và lưu lịch sử vào Session
        [HttpPost]
        [ActionName("Send")]
        public async Task<ActionResult> GuiTinNhan(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return Json(new
                {
                    success = false,
                    reply = "Dạ anh/chị vui lòng nhập nội dung câu hỏi trước khi gửi nhé ạ!"
                });
            }

            // Cắt gọn tin nhắn nếu quá dài (tối đa 500 ký tự)
            string noiDung = message.Trim();
            if (noiDung.Length > 500)
            {
                noiDung = noiDung.Substring(0, 500);
            }

            // Gửi câu hỏi kèm lịch sử chat sang GeminiChatService
            List<ChatTurn> history = LayLichSuChat();
            GeminiChatResult ketQua = await chatService.GuiTinNhanAsync(noiDung, history);

            // Chuyển đường dẫn ảnh sản phẩm từ "~/" sang đường dẫn web hợp lệ
            if (ketQua.Products != null)
            {
                foreach (ChatProductCard p in ketQua.Products)
                {
                    if (!string.IsNullOrWhiteSpace(p.Image) && p.Image.StartsWith("~"))
                    {
                        p.Image = Url.Content(p.Image);
                    }
                }
            }

            List<ChatProductCard> dsSanPham = new List<ChatProductCard>();
            if (ketQua.Products != null)
            {
                dsSanPham = ketQua.Products;
            }

            // Lưu lại lượt hỏi và đáp vào Session (giữ tối đa 16 lượt gần nhất)
            if (ketQua.Success)
            {
                ChatTurn luotHoi = new ChatTurn();
                luotHoi.Role = "user";
                luotHoi.Text = noiDung;
                history.Add(luotHoi);

                ChatTurn luotTraLoi = new ChatTurn();
                luotTraLoi.Role = "model";
                luotTraLoi.Text = ketQua.Reply;
                luotTraLoi.Products = dsSanPham;
                history.Add(luotTraLoi);

                if (history.Count > 16)
                {
                    history.RemoveRange(0, history.Count - 16);
                }

                Session["GeminiChatHistory"] = history;
            }

            return Json(new
            {
                success = ketQua.Success,
                reply = ketQua.Reply,
                products = dsSanPham
            });
        }

        // Lấy lại lịch sử chat khi tải lại trang
        [HttpGet]
        [ActionName("History")]
        public ActionResult LayLichSu()
        {
            List<ChatTurn> history = LayLichSuChat();
            return Json(new
            {
                success = true,
                messages = history
            }, JsonRequestBehavior.AllowGet);
        }

        // Xóa lịch sử cuộc trò chuyện hiện tại
        [HttpPost]
        [ActionName("Clear")]
        public ActionResult XoaLichSu()
        {
            Session["GeminiChatHistory"] = null;
            return Json(new { success = true });
        }
    }
}
