(() => {
    const form = document.getElementById("spa-booking-form");
    const voucherInput = document.getElementById("booking-voucher");
    const message = document.getElementById("booking-voucher-message");
    const clearButton = form?.querySelector('[name="hanhDong"][value="bo-voucher"]');
    const discountRow = document.getElementById("booking-voucher-discount");
    const discountCode = document.getElementById("booking-voucher-discount-code");
    const discountAmount = document.getElementById("booking-voucher-discount-amount");
    const estimatedBase = document.getElementById("booking-estimated-base");
    const estimatedMaterialExtra = document.getElementById("booking-estimated-material-extra");
    const estimatedPickup = document.getElementById("booking-estimated-pickup");
    const estimatedTotal = document.getElementById("booking-estimated-total");
    const estimateError = document.getElementById("booking-estimate-error");

    if (!form || !voucherInput || !message || !discountRow || !discountAmount
        || !estimatedBase || !estimatedMaterialExtra || !estimatedPickup || !estimatedTotal || !estimateError) {
        return;
    }

    const formatCurrency = (amount) => `${new Intl.NumberFormat("vi-VN").format(amount)}đ`;
    let latestRequest = 0;
    let estimateTimer;

    const showMessage = (text, success) => {
        message.textContent = text;
        message.classList.toggle("alert-success", success);
        message.classList.toggle("alert-danger", !success);
        message.classList.toggle("d-none", !text);
    };

    const updateEstimate = async (action, submitter) => {
        if (action.startsWith("chon-voucher:")) {
            voucherInput.value = action.substring("chon-voucher:".length);
        }

        const requestId = ++latestRequest;
        const formData = new FormData(form);
        formData.set("hanhDong", action);
        if (submitter) {
            submitter.disabled = true;
        }

        try {
            const response = await fetch(submitter?.formAction || form.action, {
                method: "POST",
                headers: {
                    "X-Requested-With": "XMLHttpRequest",
                    "Accept": "application/json"
                },
                body: formData
            });

            if (!response.ok) {
                throw new Error(`Yêu cầu áp dụng mã thất bại (${response.status}).`);
            }

            const result = await response.json();
            if (requestId !== latestRequest) {
                return;
            }

            voucherInput.value = result.voucherCode;
            showMessage(result.voucherMessage, result.voucherSuccess);

            estimatedBase.textContent = formatCurrency(result.estimatedBase);
            estimatedMaterialExtra.textContent = formatCurrency(result.estimatedMaterialExtra);
            estimatedPickup.textContent = result.estimatedPickupLabel;
            if (result.estimatedDiscount > 0) {
                if (discountCode) {
                    discountCode.textContent = result.appliedVoucherCode;
                }
                discountAmount.textContent = new Intl.NumberFormat("vi-VN").format(result.estimatedDiscount);
                discountRow.classList.remove("d-none");
            } else {
                discountRow.classList.add("d-none");
            }

            estimatedTotal.textContent = formatCurrency(result.estimatedTotal);
            form.querySelector("#booking-qty").value = result.quantity;
            form.querySelector("#booking-material").value = result.selectedMaterial;
            form.querySelector("#booking-pickup").value = result.selectedPickup;
            estimateError.classList.add("d-none");
            clearButton?.classList.toggle("d-none", !result.hasVoucher);
        } catch (error) {
            if (requestId === latestRequest) {
                estimateError.textContent = "Không thể cập nhật báo giá. Vui lòng thử lại.";
                estimateError.classList.remove("d-none");
            }
            console.error(error);
        } finally {
            if (submitter) {
                submitter.disabled = false;
            }
        }
    };

    form.addEventListener("submit", (event) => {
        const submitter = event.submitter;
        const action = submitter?.value;
        const isVoucherAction = action === "ap-voucher"
            || action === "bo-voucher"
            || action?.startsWith("chon-voucher:");

        if (!isVoucherAction) {
            return;
        }

        event.preventDefault();
        updateEstimate(action, submitter);
    });

    const recalculateAutomatically = () => {
        latestRequest++;
        clearTimeout(estimateTimer);
        estimateTimer = setTimeout(() => updateEstimate("tinh-gia"), 200);
    };

    ["booking-service", "booking-material", "booking-pickup"].forEach((id) => {
        document.getElementById(id)?.addEventListener("change", recalculateAutomatically);
    });
    document.getElementById("booking-qty")?.addEventListener("input", recalculateAutomatically);
    voucherInput.addEventListener("input", () => {
        latestRequest++;
    });
})();
