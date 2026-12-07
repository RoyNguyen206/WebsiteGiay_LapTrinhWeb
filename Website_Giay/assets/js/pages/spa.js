(function () {
    // Voucher được kiểm tra trực tiếp từ CSDL (dbo.Vouchers) qua /Spa/ValidateVoucher
    let activeVoucher = null;

    function formatVND(amount) {
        return new Intl.NumberFormat("vi-VN").format(Math.max(0, Math.round(amount))) + "đ";
    }

    function showSpaToast(msg, isError) {
        const toastEl = document.getElementById("thong-bao-nhanh");
        const msgEl = document.getElementById("noi-dung-thong-bao");
        if (toastEl && msgEl && window.bootstrap) {
            toastEl.classList.toggle("text-bg-danger", !!isError);
            toastEl.classList.toggle("text-bg-dark", !isError);
            msgEl.textContent = msg;
            bootstrap.Toast.getOrCreateInstance(toastEl).show();
        } else {
            alert(msg);
        }
    }

    window.copySpaCoupon = function (code) {
        if (navigator.clipboard && navigator.clipboard.writeText) {
            navigator.clipboard.writeText(code)
                .then(() => showSpaToast("Đã sao chép mã ưu đãi: " + code))
                .catch(() => showSpaToast("Mã ưu đãi của bạn: " + code));
        } else {
            showSpaToast("Mã ưu đãi của bạn: " + code);
        }
    };

    window.selectSpaService = function (serviceCode) {
        const select = document.getElementById("booking-service");
        const section = document.getElementById("booking-section");
        if (select) {
            select.value = serviceCode;
            updateSpaSummary();
        }
        if (section) {
            section.scrollIntoView({ behavior: "smooth", block: "start" });
        }
    };

    window.changeSpaQty = function (delta) {
        const input = document.getElementById("booking-qty");
        if (!input) return;
        let current = parseInt(input.value, 10) || 1;
        current = Math.max(1, Math.min(20, current + delta));
        input.value = current;
        updateSpaSummary();
    };

    function getSubtotal() {
        const serviceEl = document.getElementById("booking-service");
        const materialEl = document.getElementById("booking-material");
        const pickupEl = document.getElementById("booking-pickup");
        const qtyEl = document.getElementById("booking-qty");
        if (!serviceEl || !materialEl || !pickupEl || !qtyEl) return 0;

        const svcOpt = serviceEl.options[serviceEl.selectedIndex];
        const matOpt = materialEl.options[materialEl.selectedIndex];
        const qty = parseInt(qtyEl.value, 10) || 1;

        const basePrice = parseFloat(svcOpt?.dataset.price || "0") || 0;
        const mult = parseFloat(matOpt?.dataset.mult || "1") || 1;

        let pickupFee = 0;
        if (pickupEl.value === "pickup-paid") pickupFee = 40000;
        else if (pickupEl.value === "dropoff") pickupFee = -30000;

        const baseTotal = basePrice * qty;
        const materialExtra = Math.round(basePrice * (mult - 1) * qty);
        return Math.max(0, baseTotal + materialExtra + pickupFee);
    }

    function calculateDiscount(subtotal) {
        if (!activeVoucher) return 0;
        if (subtotal < (activeVoucher.minOrder || 0)) return 0;

        let discount = 0;
        if (activeVoucher.type === "fixed") {
            discount = Math.min(activeVoucher.value, subtotal);
        } else if (activeVoucher.type === "percent") {
            discount = Math.round(subtotal * (activeVoucher.value / 100));
            if (activeVoucher.maxDiscount) {
                discount = Math.min(discount, activeVoucher.maxDiscount);
            }
        }
        return discount;
    }

    window.updateSpaSummary = function () {
        const serviceEl = document.getElementById("booking-service");
        const materialEl = document.getElementById("booking-material");
        const pickupEl = document.getElementById("booking-pickup");
        const qtyEl = document.getElementById("booking-qty");
        if (!serviceEl || !materialEl || !pickupEl || !qtyEl) return;

        const svcOpt = serviceEl.options[serviceEl.selectedIndex];
        const matOpt = materialEl.options[materialEl.selectedIndex];
        const qty = parseInt(qtyEl.value, 10) || 1;

        const basePrice = parseFloat(svcOpt?.dataset.price || "0") || 0;
        const mult = parseFloat(matOpt?.dataset.mult || "1") || 1;

        const baseTotal = basePrice * qty;
        const materialExtra = Math.round(basePrice * (mult - 1) * qty);

        let pickupFee = 0;
        let pickupLabel = "Miễn phí";
        if (pickupEl.value === "pickup-paid") {
            pickupFee = 40000;
            pickupLabel = formatVND(40000);
        } else if (pickupEl.value === "dropoff") {
            pickupFee = -30000;
            pickupLabel = "-" + formatVND(30000);
        }

        const subtotal = Math.max(0, baseTotal + materialExtra + pickupFee);
        const discount = calculateDiscount(subtotal);
        const total = Math.max(0, subtotal - discount);

        const baseEl = document.getElementById("summary-base");
        const matOutEl = document.getElementById("summary-material");
        const pickOutEl = document.getElementById("summary-pickup");
        const totalEl = document.getElementById("summary-total");
        const voucherRow = document.getElementById("summary-voucher-row");
        const voucherCodeEl = document.getElementById("summary-voucher-code");
        const voucherAmtEl = document.getElementById("summary-voucher");

        if (baseEl) baseEl.textContent = baseTotal > 0 ? `${formatVND(baseTotal)} (${qty} đôi)` : "0đ";
        if (matOutEl) matOutEl.textContent = materialExtra > 0 ? "+" + formatVND(materialExtra) : "0đ";
        if (pickOutEl) pickOutEl.textContent = pickupLabel;
        if (totalEl) totalEl.textContent = formatVND(total);

        if (activeVoucher && discount > 0) {
            voucherRow?.classList.remove("d-none");
            voucherRow?.classList.add("d-flex");
            if (voucherCodeEl) voucherCodeEl.textContent = activeVoucher.code;
            if (voucherAmtEl) voucherAmtEl.textContent = "-" + formatVND(discount);
        } else {
            voucherRow?.classList.add("d-none");
            voucherRow?.classList.remove("d-flex");
        }
    };

    function showVoucherFeedback(msg, isSuccess) {
        const box = document.getElementById("voucher-feedback");
        if (!box) return;
        box.classList.remove("d-none", "alert-success", "alert-danger");
        box.classList.add(isSuccess ? "alert-success" : "alert-danger");
        box.textContent = msg;
    }

    window.applySpaVoucher = function (presetCode) {
        const input = document.getElementById("booking-voucher");
        if (presetCode && input) input.value = presetCode;
        const code = (input?.value || "").trim().toUpperCase();

        if (!code) {
            activeVoucher = null;
            showVoucherFeedback("Vui lòng nhập mã giảm giá.", false);
            updateSpaSummary();
            return;
        }

        const subtotal = getSubtotal();
        const form = document.getElementById("spa-booking-form");
        const url = form?.dataset.validateUrl || "/Spa/ValidateVoucher";
        const token = form?.querySelector('input[name="__RequestVerificationToken"]')?.value || "";

        fetch(url, {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8" },
            body: new URLSearchParams({ __RequestVerificationToken: token, code: code, subtotal: String(subtotal) }).toString()
        })
        .then(res => res.json())
        .then(data => {
            if (!data || !data.success) {
                activeVoucher = null;
                showVoucherFeedback((data && data.message) || `Mã "${code}" không hợp lệ.`, false);
                updateSpaSummary();
                return;
            }

            const isPercent = (data.discountPercent || 0) > 0;
            activeVoucher = {
                code: data.code,
                type: isPercent ? "percent" : "fixed",
                value: isPercent ? data.discountPercent : data.discountAmount,
                label: data.label,
                minOrder: data.minOrderAmount || 0,
                maxDiscount: data.maxDiscountAmount || 0
            };
            if (input) input.value = data.code;
            showVoucherFeedback(data.message, true);
            updateSpaSummary();
            showSpaToast(`Đã áp dụng mã ${data.code}: ${data.label}`);
        })
        .catch(() => {
            activeVoucher = null;
            showVoucherFeedback("Không thể kiểm tra mã giảm giá lúc này, vui lòng thử lại.", false);
            updateSpaSummary();
        });
    };

    document.addEventListener("DOMContentLoaded", function () {
        ["booking-service", "booking-material", "booking-pickup"].forEach(id => {
            document.getElementById(id)?.addEventListener("change", updateSpaSummary);
        });

        const form = document.getElementById("spa-booking-form");
        if (form) {
            form.addEventListener("submit", function (e) {
                e.preventDefault();

                const name = document.getElementById("booking-name")?.value.trim() || "";
                const phone = document.getElementById("booking-phone")?.value.trim() || "";
                const email = document.getElementById("booking-email")?.value.trim() || "";
                const serviceCode = document.getElementById("booking-service")?.value || "";
                const material = document.getElementById("booking-material")?.value || "canvas";
                const quantity = document.getElementById("booking-qty")?.value || "1";
                const pickup = document.getElementById("booking-pickup")?.value || "pickup-free";
                const voucher = activeVoucher ? activeVoucher.code : (document.getElementById("booking-voucher")?.value.trim() || "");
                const note = document.getElementById("booking-note")?.value.trim() || "";
                const token = form.querySelector('input[name="__RequestVerificationToken"]')?.value || "";

                if (!serviceCode) {
                    showSpaToast("Vui lòng chọn dịch vụ Spa giày!", true);
                    return;
                }

                const btn = document.getElementById("btn-submit-spa");
                const oldHtml = btn ? btn.innerHTML : "";
                if (btn) {
                    btn.disabled = true;
                    btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>ĐANG GỬI YÊU CẦU...';
                }

                const body = new URLSearchParams({
                    __RequestVerificationToken: token,
                    Name: name,
                    Phone: phone,
                    Email: email,
                    ServiceCode: serviceCode,
                    Material: material,
                    Quantity: quantity,
                    Pickup: pickup,
                    Voucher: voucher,
                    Note: note
                });

                fetch(form.action, {
                    method: "POST",
                    headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8" },
                    body: body.toString()
                })
                .then(res => res.json())
                .then(data => {
                    if (data && data.success) {
                        const resultBox = document.getElementById("spa-booking-success");
                        const codeOut = document.getElementById("spa-result-code");
                        const msgOut = document.getElementById("spa-result-message");
                        if (codeOut) codeOut.textContent = data.bookingCode || "";
                        if (msgOut) msgOut.textContent = data.message || "Đặt lịch thành công!";
                        resultBox?.classList.remove("d-none");

                        showSpaToast(data.message || "Đặt lịch Spa thành công!");
                        form.reset();
                        const qtyIn = document.getElementById("booking-qty");
                        if (qtyIn) qtyIn.value = "1";
                        activeVoucher = null;
                        document.getElementById("voucher-feedback")?.classList.add("d-none");
                        updateSpaSummary();
                    } else {
                        showSpaToast((data && data.message) ? data.message : "Không thể đặt lịch lúc này.", true);
                    }
                })
                .catch(() => {
                    showSpaToast("Lỗi kết nối khi gửi đặt lịch. Vui lòng thử lại!", true);
                })
                .finally(() => {
                    if (btn) {
                        btn.disabled = false;
                        btn.innerHTML = oldHtml;
                    }
                });
            });
        }

        // Before / After drag slider
        document.querySelectorAll(".ba-slider").forEach(slider => {
            const afterEl = slider.querySelector(".ba-after");
            const handleEl = slider.querySelector(".ba-handle");
            if (!afterEl || !handleEl) return;

            let isDragging = false;
            function updateSlider(clientX) {
                const rect = slider.getBoundingClientRect();
                let pct = ((clientX - rect.left) / rect.width) * 100;
                pct = Math.max(5, Math.min(95, pct));
                afterEl.style.clipPath = `inset(0 0 0 ${pct}%)`;
                handleEl.style.left = `${pct}%`;
            }

            slider.addEventListener("mousedown", e => { isDragging = true; updateSlider(e.clientX); });
            window.addEventListener("mousemove", e => { if (isDragging) updateSlider(e.clientX); });
            window.addEventListener("mouseup", () => { isDragging = false; });

            slider.addEventListener("touchstart", e => { isDragging = true; updateSlider(e.touches[0].clientX); }, { passive: true });
            slider.addEventListener("touchmove", e => { if (isDragging) { updateSlider(e.touches[0].clientX); e.preventDefault(); } }, { passive: false });
            slider.addEventListener("touchend", () => { isDragging = false; });
        });

        updateSpaSummary();
    });
})();
