
document.addEventListener("DOMContentLoaded", function () {
    const container = document.getElementById("container");
    const loginForm = document.getElementById("bieu-mau-dang-nhap");
    const registerForm = document.getElementById("bieu-mau-dang-ky");
    if (!container) return;

    function setActiveForm(isRegister) {
        container.classList.toggle("right-panel-active", isRegister);
        if (loginForm) loginForm.inert = isRegister;
        if (registerForm) registerForm.inert = !isRegister;
    }

    const registerButton = document.getElementById("register");
    const loginButton = document.getElementById("login");

    if (registerButton) {
        registerButton.addEventListener("click", function () {
            setActiveForm(true);
        });
    }

    if (loginButton) {
        loginButton.addEventListener("click", function () {
            setActiveForm(false);
        });
    }

    document.querySelectorAll("[data-auth-switch]").forEach(function (link) {
        link.addEventListener("click", function (event) {
            event.preventDefault();
            setActiveForm(link.dataset.authSwitch === "register");
        });
    });

    setActiveForm(container.classList.contains("right-panel-active"));

    document.querySelectorAll(".toggle-password").forEach(function (button) {
        button.addEventListener("click", function () {
            const input = document.getElementById(button.dataset.target);
            if (!input) return;
            const show = input.type === "password";
            input.type = show ? "text" : "password";
            button.innerHTML = show
                ? '<i class="bi bi-eye-slash"></i>'
                : '<i class="bi bi-eye"></i>';
            button.setAttribute("aria-label", show ? "Ẩn mật khẩu" : "Hiện mật khẩu");
        });
    });

    function validate(inputId, feedbackId, valid) {
        const input = document.getElementById(inputId);
        const feedback = document.getElementById(feedbackId);
        if (!input) return valid;
        input.classList.toggle("is-invalid", !valid);
        if (feedback) feedback.classList.toggle("show", !valid);
        return valid;
    }

    if (loginForm) {
        loginForm.addEventListener("submit", function (event) {
            const email = document.getElementById("email-dang-nhap");
            const password = document.getElementById("mat-khau-dang-nhap");
            const emailOk = email.value.trim() !== "" && email.checkValidity();
            const passwordOk = password.value.length >= 5;
            validate("email-dang-nhap", "email-login-feedback", emailOk);
            validate("mat-khau-dang-nhap", "password-login-feedback", passwordOk);
            if (!emailOk || !passwordOk) {
                event.preventDefault();
                return;
            }
            document.getElementById("btnDangNhap").classList.add("loading");
        });
    }

    if (registerForm) {
        registerForm.addEventListener("submit", function (event) {
            const name = document.getElementById("ho-ten-dang-ky");
            const email = document.getElementById("email-dang-ky");
            const phone = document.getElementById("dien-thoai-dang-ky");
            const password = document.getElementById("mat-khau-dang-ky");
            const confirm = document.getElementById("nhap-lai-mat-khau");

            const checks = [
                validate("ho-ten-dang-ky", "ho-ten-feedback", name.value.trim().length >= 2),
                validate("email-dang-ky", "email-register-feedback", email.value.trim() !== "" && email.checkValidity()),
                validate("dien-thoai-dang-ky", "dien-thoai-feedback", /^[0-9]{9,11}$/.test(phone.value.trim())),
                validate("mat-khau-dang-ky", "password-register-feedback", password.value.length >= 6),
                validate("nhap-lai-mat-khau", "confirm-feedback", confirm.value !== "" && confirm.value === password.value)
            ];

            if (!checks.every(Boolean)) {
                event.preventDefault();
                return;
            }
            document.getElementById("btnDangKy").classList.add("loading");
        });
    }

    document.querySelectorAll(".social-btn").forEach(function (link) {
        link.addEventListener("click", function (event) {
            event.preventDefault();
        });
    });
});
