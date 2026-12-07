document.addEventListener("DOMContentLoaded", function () {
    const chatBox = document.getElementById("chat-box");
    const toggleBtn = document.getElementById("messenger-chat-toggle");
    const messagesEl = document.getElementById("chat-messages");
    const formEl = document.getElementById("chat-form");
    const inputEl = document.getElementById("chat-input");
    const sendBtn = document.getElementById("chat-send");
    const resetBtn = document.getElementById("chat-reset");
    const typingBar = document.getElementById("chat-typing");

    if (!chatBox || !messagesEl || !formEl || !inputEl || !sendBtn) return;

    const sendUrl = chatBox.dataset.sendUrl || "/Chat/Send";
    const historyUrl = chatBox.dataset.historyUrl || "/Chat/History";
    const clearUrl = chatBox.dataset.clearUrl || "/Chat/Clear";

    const QUICK_CHIPS = [
        { icon: "bi-rulers text-primary", label: "Tư vấn chọn size", prompt: "Tư vấn cho tôi cách chọn size giày chuẩn theo chiều dài bàn chân" },
        { icon: "bi-fire text-warning", label: "Giày chạy bộ hot", prompt: "Gợi ý cho tôi các mẫu giày chạy bộ Nike và Adidas nổi bật" },
        { icon: "bi-stars text-success", label: "Dịch vụ Spa giày", prompt: "Shop có những dịch vụ Spa vệ sinh phục hồi giày nào và giá bao nhiêu?" },
        { icon: "bi-ticket-perforated text-success", label: "Khuyến mãi hôm nay", prompt: "Shop đang có chương trình khuyến mãi và ưu đãi nào?" },
        { icon: "bi-shield-check text-primary", label: "Chính sách đổi trả", prompt: "Chính sách bảo hành và đổi size của shop như thế nào?" },
        { icon: "bi-bag text-danger", label: "Balo & Phụ kiện", prompt: "Shop có những mẫu balo, nón và phụ kiện nào đẹp không?" }
    ];

    let historyLoaded = false;
    let isSending = false;

    function escapeHtml(text) {
        return String(text ?? "")
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#39;");
    }

    function parseMarkdown(md) {
        if (!md) return "";
        let html = escapeHtml(md);

        // Internal Markdown links [text](/path)
        html = html.replace(/\[([^\]]+)\]\((\/[a-zA-Z0-9_\-\/\?\=\&\#\%]*)\)/g, '<a href="$2" class="chat-product-link">$1</a>');
        // Bare /Product/Detail/{id} fallback
        html = html.replace(/(^|[\s(])(\/Product\/Detail\/\d+)/g, '$1<a href="$2" class="chat-product-link">Xem chi tiết sản phẩm</a>');
        // Inline code, bold, italic
        html = html.replace(/`([^`\n]+)`/g, "<code>$1</code>");
        html = html.replace(/\*\*(.+?)\*\*/g, "<strong>$1</strong>");
        html = html.replace(/\*([^*\n]+?)\*/g, "<em>$1</em>");

        const lines = html.split("\n");
        let out = "";
        let listTag = null;

        lines.forEach(line => {
            const trimmed = line.trim();
            if (trimmed.startsWith("- ") || trimmed.startsWith("* ")) {
                if (listTag !== "ul") {
                    if (listTag) out += `</${listTag}>`;
                    out += "<ul>";
                    listTag = "ul";
                }
                out += `<li>${trimmed.substring(2)}</li>`;
            } else if (/^\d+\.\s/.test(trimmed)) {
                if (listTag !== "ol") {
                    if (listTag) out += `</${listTag}>`;
                    out += "<ol>";
                    listTag = "ol";
                }
                out += `<li>${trimmed.replace(/^\d+\.\s/, "")}</li>`;
            } else {
                if (listTag) {
                    out += `</${listTag}>`;
                    listTag = null;
                }
                if (trimmed === "") {
                    // skip empty spacing between blocks
                } else if (trimmed === "---") {
                    out += "<hr>";
                } else {
                    out += `<p>${trimmed}</p>`;
                }
            }
        });

        if (listTag) {
            out += `</${listTag}>`;
        }
        return out;
    }

    function scrollToBottom() {
        chatBox.scrollTop = 0;
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function renderProductCardsHtml(products) {
        if (!Array.isArray(products) || products.length === 0) return "";
        const cards = products.map(p => {
            const url = p.Url || p.url || "/Product";
            const img = p.Image || p.image || "/assets/img/default.png";
            const brand = escapeHtml(p.Brand || p.brand || "SoleStyle");
            const name = escapeHtml(p.Name || p.name || "Sản phẩm");
            const price = escapeHtml(p.Price || p.price || "");
            return `
                <a href="${escapeHtml(url)}" class="chat-product-card">
                    <img src="${escapeHtml(img)}" alt="${name}">
                    <div class="chat-product-card-info">
                        <div class="chat-product-card-brand">${brand}</div>
                        <div class="chat-product-card-name">${name}</div>
                        <div class="chat-product-card-price">${price}</div>
                    </div>
                </a>`;
        }).join("");

        return `
            <div class="chat-products-wrap">
                <div class="chat-products-title"><i class="bi bi-box-seam text-primary me-1"></i>Sản phẩm gợi ý tại cửa hàng:</div>
                <div class="chat-products-grid">${cards}</div>
            </div>`;
    }

    function appendWelcomeBlock() {
        const chipsHtml = QUICK_CHIPS.map(c => `
            <button type="button" class="chat-chip" data-prompt="${escapeHtml(c.prompt)}">
                <i class="bi ${c.icon}"></i>
                <span>${escapeHtml(c.label)}</span>
            </button>
        `).join("");

        const row = document.createElement("div");
        row.className = "chat-bot-row";
        row.innerHTML = `
            <div class="chat-bot-badge"><i class="bi bi-headset"></i></div>
            <div class="chat-bot-body">
                <div class="chat-msg chat-msg-ai">
                    <div class="chat-prose">
                        <p><strong>Xin chào anh/chị! 👋</strong></p>
                        <p>Em là trợ lý AI của <strong>SoleStyle</strong>. Em có thể hỗ trợ anh/chị chọn size chuẩn, tìm mẫu giày hot, tư vấn <strong>Spa giày</strong> hoặc xem khuyến mãi ạ!</p>
                    </div>
                </div>
                <div class="chat-chips-grid">${chipsHtml}</div>
            </div>`;
        messagesEl.appendChild(row);
        scrollToBottom();
    }

    function appendUserMessage(text) {
        const row = document.createElement("div");
        row.className = "chat-user-row";
        const bubble = document.createElement("div");
        bubble.className = "chat-msg chat-msg-user";
        bubble.textContent = text;
        row.appendChild(bubble);
        messagesEl.appendChild(row);
        scrollToBottom();
    }

    function appendBotMessage(markdownText, products) {
        const row = document.createElement("div");
        row.className = "chat-bot-row";
        row.innerHTML = `
            <div class="chat-bot-badge"><i class="bi bi-headset"></i></div>
            <div class="chat-bot-body">
                <div class="chat-msg chat-msg-ai">
                    <div class="chat-prose">${parseMarkdown(markdownText)}</div>
                    ${renderProductCardsHtml(products)}
                </div>
            </div>`;
        messagesEl.appendChild(row);
        scrollToBottom();
    }

    function showTyping(show) {
        if (!typingBar) return;
        typingBar.classList.toggle("d-none", !show);
        if (show) scrollToBottom();
    }

    function loadHistory() {
        if (historyLoaded) return;
        historyLoaded = true;

        fetch(historyUrl)
            .then(res => res.json())
            .then(data => {
                messagesEl.innerHTML = "";
                appendWelcomeBlock();
                if (data && data.success && Array.isArray(data.messages)) {
                    data.messages.forEach(m => {
                        const role = (m.Role || m.role || "").toLowerCase();
                        const text = m.Text || m.text || "";
                        const products = m.Products || m.products || [];
                        if (role === "user") {
                            appendUserMessage(text);
                        } else if (text) {
                            appendBotMessage(text, products);
                        }
                    });
                }
            })
            .catch(() => {
                messagesEl.innerHTML = "";
                appendWelcomeBlock();
            });
    }

    function sendUserMessage(text) {
        const msg = (text || "").trim();
        if (!msg || isSending) return;

        isSending = true;
        inputEl.value = "";
        inputEl.disabled = true;
        sendBtn.disabled = true;

        appendUserMessage(msg);
        showTyping(true);

        fetch(sendUrl, {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8" },
            body: "message=" + encodeURIComponent(msg)
        })
        .then(res => res.json())
        .then(data => {
            showTyping(false);
            const reply = (data && data.reply) ? data.reply : "Dạ hiện hệ thống đang bận, anh/chị vui lòng thử lại sau ít giây ạ.";
            const products = (data && Array.isArray(data.products)) ? data.products : [];
            appendBotMessage(reply, products);
        })
        .catch(() => {
            showTyping(false);
            appendBotMessage("Dạ kết nối mạng tạm thời gián đoạn. Anh/chị vui lòng thử lại sau nhé ạ!", []);
        })
        .finally(() => {
            isSending = false;
            inputEl.disabled = false;
            sendBtn.disabled = false;
            inputEl.focus();
        });
    }

    if (toggleBtn) {
        toggleBtn.addEventListener("click", function () {
            if (chatBox.classList.contains("open")) {
                loadHistory();
                setTimeout(() => inputEl.focus(), 150);
            }
        });
    }

    messagesEl.addEventListener("click", function (e) {
        const chip = e.target.closest(".chat-chip");
        if (!chip) return;
        const prompt = chip.dataset.prompt || chip.textContent;
        sendUserMessage(prompt);
    });

    formEl.addEventListener("submit", function (e) {
        e.preventDefault();
        sendUserMessage(inputEl.value);
    });

    if (resetBtn) {
        resetBtn.addEventListener("click", function () {
            if (isSending) return;
            fetch(clearUrl, { method: "POST" })
                .finally(() => {
                    messagesEl.innerHTML = "";
                    appendWelcomeBlock();
                    inputEl.focus();
                });
        });
    }
});
