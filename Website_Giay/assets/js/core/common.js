let danhSachSanPham = defaultProducts.slice();

const khoaLuuTru = {
    gioHang: "soleStyleGioHang",
    taiKhoan: "soleStyleTaiKhoan",
    nguoiDung: "soleStyleNguoiDung",
    donHang: "soleStyleDonHang"
};

const luoiSanPham = document.querySelector("#luoi-san-pham");
const soKetQua = document.querySelector("#so-ket-qua");
const tieuDeDanhSachSanPham = document.querySelector("#tieu-de-danh-sach-san-pham");
const oTimKiem = document.querySelector("#o-tim-kiem");
const bieuMauTimKiemDauTrang = document.querySelector("#bieu-mau-tim-kiem-dau-trang");
const sapXepSanPham = document.querySelector("#sap-xep-san-pham");
const locKhoangGia = document.querySelector("#loc-khoang-gia");
const nutXoaBoLoc = document.querySelector("#nut-xoa-bo-loc");
const nutXemThem = document.querySelector("#nut-xem-them");
const bangBoLoc = document.querySelector("#bang-bo-loc");
const nutMoBoLoc = document.querySelector("#nut-mo-bo-loc");
const nutDongBoLoc = document.querySelector("#nut-dong-bo-loc");
const nenBoLoc = document.querySelector("#nen-bo-loc");
const cacLocThuongHieu = document.querySelectorAll(".loc-thuong-hieu");
const cacLocDanhMuc = document.querySelectorAll(".loc-danh-muc");
const cacLocDoiTuong = document.querySelectorAll(".loc-doi-tuong");
const cacNutLocThuongHieu = document.querySelectorAll("[data-loc-thuong-hieu]");
const cacNutLocDanhMuc = document.querySelectorAll("[data-loc-danh-muc]");
const hopChiTiet = document.querySelector("#hop-chi-tiet-san-pham");
const anhChiTiet = document.querySelector("#anh-chi-tiet");
const nhanChiTiet = document.querySelector("#nhan-chi-tiet");
const tenChiTiet = document.querySelector("#ten-chi-tiet");
const nhanGiamGiaChiTiet = document.querySelector("#nhan-giam-gia-chi-tiet");
const danhGiaChiTiet = document.querySelector("#danh-gia-chi-tiet");
const giaChiTiet = document.querySelector("#gia-chi-tiet");
const giaCuChiTiet = document.querySelector("#gia-cu-chi-tiet");
const moTaChiTiet = document.querySelector("#mo-ta-chi-tiet");
const nhomMauSac = document.querySelector("#nhom-mau-sac");
const nhomKichThuoc = document.querySelector("#nhom-kich-thuoc");
const mauDangChon = document.querySelector("#mau-dang-chon");
const sizeDangChon = document.querySelector("#size-dang-chon");
const soLuongMua = document.querySelector("#so-luong-mua");
const nutGiamSoLuong = document.querySelector("#nut-giam-so-luong");
const nutTangSoLuong = document.querySelector("#nut-tang-so-luong");
const nutThemVaoGio = document.querySelector("#nut-them-vao-gio");
const nutMuaNgay = document.querySelector("#nut-mua-ngay");
const loiLuaChon = document.querySelector("#loi-lua-chon");
const thuongHieuChiTiet = document.querySelector("#thuong-hieu-chi-tiet");
const danhMucChiTiet = document.querySelector("#danh-muc-chi-tiet");
const doiTuongChiTiet = document.querySelector("#doi-tuong-chi-tiet");
const loaiChiTiet = document.querySelector("#loai-chi-tiet");
const tonKhoChiTiet = document.querySelector("#ton-kho-chi-tiet");
const breadcrumbName = document.querySelector("#breadcrumb-name");
const soLuongGioHang = document.querySelector("#so-luong-gio-hang");
const danhSachGioHang = document.querySelector("#danh-sach-gio-hang");
const tongTienGioHang = document.querySelector("#tong-tien-gio-hang");
const nutThanhToan = document.querySelector("#nut-thanh-toan");
const khungGioHang = document.querySelector("#khung-gio-hang");
const hopTaiKhoan = document.querySelector("#hop-tai-khoan");
const hanhDongKhach = document.querySelector("#hanh-dong-khach");
const hanhDongNguoiDung = document.querySelector("#hanh-dong-nguoi-dung");
const tenNguoiDung = document.querySelector("#ten-nguoi-dung");
const emailNguoiDung = document.querySelector("#email-nguoi-dung");
const nutDangXuat = document.querySelector("#nut-dang-xuat");
const nutMoTaiKhoan = document.querySelectorAll("[data-mo-tai-khoan]");
const tabDangNhap = document.querySelector("#tab-dang-nhap");
const tabDangKy = document.querySelector("#tab-dang-ky");
const bieuMauDangNhap = document.querySelector("#bieu-mau-dang-nhap");
const bieuMauDangKy = document.querySelector("#bieu-mau-dang-ky");
const thongBaoDangNhap = document.querySelector("#thong-bao-dang-nhap");
const thongBaoDangKy = document.querySelector("#thong-bao-dang-ky");
const thongBaoNhanh = document.querySelector("#thong-bao-nhanh");
const noiDungThongBao = document.querySelector("#noi-dung-thong-bao");
const danhSachGioHangTrang = document.querySelector("#danh-sach-gio-hang-trang");
const tongTienGioHangTrang = document.querySelector("#tong-tien-gio-hang-trang");
const tamTinhTrang = document.querySelector("#tam-tinh-trang");
const phiVanChuyenTrang = document.querySelector("#phi-van-chuyen-trang");
const tongThanhToanTrang = document.querySelector("#tong-thanh-toan-trang");
const nutThanhToanTrang = document.querySelector("#nut-thanh-toan-trang");
const thongBaoTrang = document.querySelector("#thong-bao-trang");
const trangHienTai = document.body.dataset.page || "";
const dinhDangSo = new Intl.NumberFormat("vi-VN");
const nguoiDungDangXacThuc = soLuongGioHang?.dataset.authenticated === "true";

let gioHang = nguoiDungDangXacThuc ? docLuuTru(khoaLuuTru.gioHang, []) : [];
if (!nguoiDungDangXacThuc) {
    try {
        localStorage.removeItem(khoaLuuTru.gioHang);
    } catch (error) {
        console.error("Không thể xóa giỏ hàng cũ của khách chưa đăng nhập:", error);
    }
}
let taiKhoan = docLuuTru(khoaLuuTru.taiKhoan, []);
let nguoiDungHienTai = docLuuTru(khoaLuuTru.nguoiDung, null);
let donHang = docLuuTru(khoaLuuTru.donHang, []);
let sanPhamDangXem = null;
let luaChonMau = null;
let luaChonSize = null;
let gioiHanSanPham = 6;

// LIVE SEARCH - Tìm kiếm sản phẩm tự động
let thoiGianTimKiem;
let yeuCauTimKiem;

const soSanPhamMoiLan = 6;
function docLuuTru(khoa, macDinh) {
    try {
        const duLieu = localStorage.getItem(khoa);
        return duLieu ? JSON.parse(duLieu) : macDinh;
    } catch (loi) {
        return macDinh;
    }
}
function ghiLuuTru(khoa, duLieu) {
    localStorage.setItem(khoa, JSON.stringify(duLieu));
}

function dinhDangTien(soTien) {
    return `${dinhDangSo.format(soTien)}đ`;
}

function chuanHoaSanPham(sanPham) {
    const mauSac = Array.isArray(sanPham.mauSac)
        ? sanPham.mauSac.map((mau) => (typeof mau === "string" ? { ten: mau, maMau: mau } : mau))
        : [{ ten: "Mặc định", maMau: "#000000" }];

    return {
        ma: sanPham.ma ?? sanPham.id ?? sanPham.account ?? sanPham.productId ?? sanPham.code ?? sanPham.slug ?? "",
        ten: sanPham.ten ?? sanPham.name ?? sanPham.productName ?? "Sản phẩm",
        thuongHieu: sanPham.thuongHieu ?? sanPham.brand ?? sanPham.categoryLabel ?? "",
        doiTuong: sanPham.doiTuong ?? "Unisex",
        danhMuc: sanPham.danhMuc ?? sanPham.categoryLabel ?? sanPham.category ?? "Sản phẩm",
        loai: sanPham.loai ?? sanPham.type ?? "",
        gia: Number(sanPham.gia ?? sanPham.price ?? 0) || 0,
        giaCu: Number(sanPham.giaCu ?? sanPham.oldPrice ?? 0) || 0,
        danhGia: Number(sanPham.danhGia ?? sanPham.rating ?? 0) || 0,
        soDanhGia: Number(sanPham.soDanhGia ?? 0) || 0,
        tonKho: Number(sanPham.tonKho ?? sanPham.stock ?? 0) || 0,
        nhan: sanPham.nhan ?? (sanPham.giaCu ? "-10%" : "new"),
        anh: (() => {
            let a = sanPham.anh ?? sanPham.image ?? "";
            if (a.startsWith("~/")) a = a.substring(1);
            if (a.startsWith("assets/")) a = "/" + a;
            return a;
        })(),
        moTa: sanPham.moTa ?? sanPham.description ?? "",
        mauSac,
        kichThuoc: Array.isArray(sanPham.kichThuoc)
            ? sanPham.kichThuoc
            : sanPham.kichThuoc
                ? [sanPham.kichThuoc]
                : ["Free size"]
    };
}

function layEmailChuan(email) {
    return email.trim().toLowerCase();
}

function layLienKetChiTietSanPham(maSanPham) {
    return `/Product/Detail/${encodeURIComponent(maSanPham)}`;
}

function moTrangChiTietSanPham(maSanPham) {
    window.location.href = layLienKetChiTietSanPham(maSanPham);
}

function laySanPhamTheoMa(maSanPham) {
    return danhSachSanPham.find((sanPham) => String(sanPham.ma) === String(maSanPham));
}

function layLuaChonMacDinh(sanPham) {
    return {
        mauSac: sanPham.mauSac?.[0]?.ten || "Mặc định",
        kichThuoc: sanPham.kichThuoc?.[0] || "Free size"
    };
}

function laySanPhamAdminTuLuuTru() {
    const sanPhamAdmin = docLuuTru("admin_products", null);
    return Array.isArray(sanPhamAdmin) ? sanPhamAdmin.map(chuanHoaSanPham) : [];
}

function layMaSanPhamAdminDaXoa() {
    const danhSachDaXoa = docLuuTru("admin_deleted_products", []);
    return new Set(Array.isArray(danhSachDaXoa) ? danhSachDaXoa.map((ma) => String(ma)) : []);
}

function loadProductData() {
    const adminProducts = laySanPhamAdminTuLuuTru();
    const deletedProductIds = layMaSanPhamAdminDaXoa();
    const mergedProducts = defaultProducts
        .filter((product) => !deletedProductIds.has(String(product.ma)))
        .slice();

    adminProducts.forEach((product) => {
        const key = String(product.ma);
        if (!key || deletedProductIds.has(key)) return;
        const existingIndex = mergedProducts.findIndex((item) => String(item.ma) === key);
        if (existingIndex > -1) {
            mergedProducts[existingIndex] = product;
        } else {
            mergedProducts.push(product);
        }
    });

    return mergedProducts;
}

function hienThongBaoTrang(noiDung) {
    if (!thongBaoTrang) return;
    thongBaoTrang.textContent = noiDung;
    thongBaoTrang.classList.remove("d-none");
}

function layDanhSachDaChon(danhSachOChon) {
    return Array.from(danhSachOChon)
        .filter((oChon) => oChon.checked && oChon.value !== "tat-ca")
        .map((oChon) => oChon.value);
}

function cuonDenDanhSachSanPham() {
    document.querySelector("#khu-san-pham")?.scrollIntoView({ behavior: "smooth", block: "start" });
}

function datTuKhoaTimKiem(giaTri) {
    if (oTimKiem) oTimKiem.value = giaTri;
}

function boChonTatCa(danhSachOChon) {
    danhSachOChon.forEach((oChon) => {
        oChon.checked = false;
    });
}

function capNhatTieuDeDanhSach() {
    if (!tieuDeDanhSachSanPham) return;

    const thuongHieuDaChon = layDanhSachDaChon(cacLocThuongHieu);
    const danhMucDaChon = layDanhSachDaChon(cacLocDanhMuc);
    const khongCoLocNhanh = thuongHieuDaChon.length === 0 && danhMucDaChon.length === 0;

    cacNutLocThuongHieu.forEach((nut) => {
        nut.classList.toggle("dang-chon", thuongHieuDaChon.length === 1 && nut.dataset.locThuongHieu === thuongHieuDaChon[0]);
    });
    cacNutLocDanhMuc.forEach((nut) => {
        const danhMuc = nut.dataset.locDanhMuc;
        const dangChonTatCa = danhMuc === "tat-ca" && khongCoLocNhanh;
        const dangChonDanhMuc = danhMucDaChon.length === 1 && danhMuc === danhMucDaChon[0];
        nut.classList.toggle("active", dangChonTatCa || dangChonDanhMuc);
    });

    if (thuongHieuDaChon.length === 1 && danhMucDaChon.length === 0) {
        tieuDeDanhSachSanPham.textContent = `Sản phẩm ${thuongHieuDaChon[0]}`;
    } else if (danhMucDaChon.length === 1 && thuongHieuDaChon.length === 0) {
        tieuDeDanhSachSanPham.textContent = danhMucDaChon[0];
    } else if (danhMucDaChon.length > 0 || thuongHieuDaChon.length > 0) {
        tieuDeDanhSachSanPham.textContent = "Sản phẩm đã lọc";
    } else {
        tieuDeDanhSachSanPham.textContent = "Tất cả sản phẩm";
    }
}

function veLaiTuDau() {
    gioiHanSanPham = soSanPhamMoiLan;
    veSanPham();
}

function moBoLoc() {
    if (!bangBoLoc || !nenBoLoc || !nutMoBoLoc) return;
    bangBoLoc.classList.add("dang-mo");
    nenBoLoc.hidden = false;
    document.body.classList.add("bo-loc-dang-mo");
    nutMoBoLoc.setAttribute("aria-expanded", "true");
}

function dongBoLoc() {
    if (!bangBoLoc || !nenBoLoc || !nutMoBoLoc) return;
    bangBoLoc.classList.remove("dang-mo");
    nenBoLoc.hidden = true;
    document.body.classList.remove("bo-loc-dang-mo");
    nutMoBoLoc.setAttribute("aria-expanded", "false");
}

function tinhTamTinh() {
    return gioHang.reduce((tong, monHang) => tong + monHang.gia * monHang.soLuong, 0);
}

function tinhPhiVanChuyen() {
    const tamTinh = tinhTamTinh();
    return tamTinh === 0 || tamTinh >= 799000 ? 0 : 30000;
}

function tinhTongThanhToan() {
    return tinhTamTinh() + tinhPhiVanChuyen();
}

function hienThongBaoNhanh(noiDung) {
    if (!thongBaoNhanh || !noiDungThongBao) {
        hienThongBaoTrang(noiDung);
        return;
    }
    noiDungThongBao.textContent = noiDung;
    if (window.bootstrap) {
        bootstrap.Toast.getOrCreateInstance(thongBaoNhanh).show();
    }
}

function hienThongBaoBieuMau(phanTu, kieu, noiDung) {
    if (!phanTu) {
        hienThongBaoTrang(noiDung);
        return;
    }
    phanTu.textContent = noiDung;
    phanTu.className = `thong-bao-bieu-mau ${kieu}`;
    phanTu.classList.remove("d-none");
}

function xoaThongBaoBieuMau(phanTu) {
    if (!phanTu) return;
    phanTu.textContent = "";
    phanTu.className = "thong-bao-bieu-mau d-none";
}

function moHop(phanTu) {
    if (window.bootstrap && phanTu) {
        bootstrap.Modal.getOrCreateInstance(phanTu).show();
    }
}

function dongHop(phanTu) {
    if (window.bootstrap && phanTu) {
        bootstrap.Modal.getOrCreateInstance(phanTu).hide();
    }
}

function dongGioHang() {
    if (!window.bootstrap || !khungGioHang) return;
    const bangGioHang = bootstrap.Offcanvas.getInstance(khungGioHang);
    if (bangGioHang) bangGioHang.hide();
}

function moGioHang() {
    if (!window.bootstrap || !khungGioHang) {
        window.location.href = "/Cart";
        return;
    }
    bootstrap.Offcanvas.getOrCreateInstance(khungGioHang).show();
}

function chonTabTaiKhoan(kieu) {
    const tabCanMo = kieu === "dang-ky" ? tabDangKy : tabDangNhap;
    if (window.bootstrap && tabCanMo) {
        bootstrap.Tab.getOrCreateInstance(tabCanMo).show();
    }
}

function moHopTaiKhoan(kieu = "dang-nhap") {
    if (!hopTaiKhoan) {
        window.location.href = kieu === "dang-ky" ? "/Account/Register" : "/Account/Login";
        return;
    }
    xoaThongBaoBieuMau(thongBaoDangNhap);
    xoaThongBaoBieuMau(thongBaoDangKy);
    chonTabTaiKhoan(kieu);
    moHop(hopTaiKhoan);
}

function tinhPhanTramGiam(sanPham) {
    if (!sanPham.giaCu) return 0;
    return Math.round((1 - sanPham.gia / sanPham.giaCu) * 100);
}

function taoNhanSanPham(sanPham) {
    if (sanPham.tonKho === 0) {
        return '<span class="nhan-het-hang">Hết hàng</span>';
    }
    const phanTramGiam = tinhPhanTramGiam(sanPham);
    if (phanTramGiam > 0) {
        return `<span class="nhan-giam-gia">-${phanTramGiam}%</span>`;
    }
    return '<span class="nhan-moi">new</span>';
}

function locSanPhamTheoGia(sanPham, khoangGia) {
    if (khoangGia === "duoi-2-trieu") return sanPham.gia < 2000000;
    if (khoangGia === "tu-2-den-3-trieu") return sanPham.gia >= 2000000 && sanPham.gia <= 3000000;
    if (khoangGia === "tren-3-trieu") return sanPham.gia > 3000000;
    return true;
}

function laySanPhamHienThi() {
    const tuKhoa = oTimKiem ? oTimKiem.value.trim().toLowerCase() : "";
    const thuongHieuDaChon = layDanhSachDaChon(cacLocThuongHieu);
    const danhMucDaChon = layDanhSachDaChon(cacLocDanhMuc);
    const doiTuongDaChon = layDanhSachDaChon(cacLocDoiTuong);
    const khoangGia = locKhoangGia ? locKhoangGia.value : "tat-ca";

    let sanPhamHienThi = danhSachSanPham.filter((sanPham) => {
        const hopThuongHieu = thuongHieuDaChon.length === 0 || thuongHieuDaChon.includes(sanPham.thuongHieu);
        const hopDanhMuc = danhMucDaChon.length === 0 || danhMucDaChon.includes(sanPham.danhMuc);
        const hopDoiTuong = doiTuongDaChon.length === 0 || doiTuongDaChon.includes(sanPham.doiTuong);
        const hopGia = locSanPhamTheoGia(sanPham, khoangGia);
        const mauSacTimKiem = Array.isArray(sanPham.mauSac) ? sanPham.mauSac.map((mau) => mau.ten).join(" ") : "";
        const chuoiTimKiem = `${sanPham.ten} ${sanPham.thuongHieu} ${sanPham.danhMuc} ${sanPham.loai} ${sanPham.doiTuong} ${mauSacTimKiem}`.toLowerCase();
        const hopTimKiem = chuoiTimKiem.includes(tuKhoa);
        return hopThuongHieu && hopDanhMuc && hopDoiTuong && hopGia && hopTimKiem;
    });

    if (sapXepSanPham?.value === "gia-tang") {
        sanPhamHienThi = sanPhamHienThi.sort((a, b) => a.gia - b.gia);
    } else if (sapXepSanPham?.value === "gia-giam") {
        sanPhamHienThi = sanPhamHienThi.sort((a, b) => b.gia - a.gia);
    } else if (sapXepSanPham?.value === "giam-gia") {
        sanPhamHienThi = sanPhamHienThi
            .filter((sanPham) => sanPham.giaCu > sanPham.gia)
            .sort((a, b) => tinhPhanTramGiam(b) - tinhPhanTramGiam(a));
    }

    return sanPhamHienThi;
}

function veSanPham() {
    if (!luoiSanPham) return;

    if (luoiSanPham.dataset.serverRendered === "true") return;

    const sanPhamHienThi = laySanPhamHienThi();
    const tongSanPham = sanPhamHienThi.length;
    const sanPhamDangVe = sanPhamHienThi.slice(0, gioiHanSanPham);

    capNhatTieuDeDanhSach();
    soKetQua.textContent = tongSanPham > 0
        ? `Đang hiển thị ${sanPhamDangVe.length} / ${tongSanPham} sản phẩm`
        : "0 sản phẩm";

    const soSanPhamConLai = Math.max(tongSanPham - gioiHanSanPham, 0);
    nutXemThem.classList.toggle("d-none", gioiHanSanPham >= tongSanPham);
    nutXemThem.textContent = soSanPhamConLai > 0
        ? `Xem thêm ${Math.min(soSanPhamMoiLan, soSanPhamConLai)} sản phẩm`
        : "Xem thêm sản phẩm";

    if (tongSanPham === 0) {
        luoiSanPham.innerHTML = `
      <div class="col-12">
        <div class="khong-co-san-pham">Không tìm thấy sản phẩm phù hợp.</div>
      </div>
    `;
        return;
    }

    luoiSanPham.innerHTML = sanPhamDangVe.map((sanPham) => `
    <div class="col-12 col-sm-6 col-xl-4">
      <article class="the-san-pham" data-ma-san-pham="${sanPham.ma}" tabindex="0" aria-label="Xem ${sanPham.ten}">
        <div class="khung-anh-san-pham">
          ${taoNhanSanPham(sanPham)}
          <button class="nut-yeu-thich" type="button" aria-label="Yêu thích">
            <i class="bi bi-heart"></i>
          </button>
          <img src="${sanPham.anh}" alt="${sanPham.ten}">
        </div>
        <div class="than-the-san-pham">
          <p class="thuong-hieu-san-pham">${sanPham.thuongHieu}</p>
          <span class="danh-muc-san-pham">${sanPham.danhMuc}</span>
          <h3 class="ten-san-pham">${sanPham.ten}</h3>
          <div class="danh-gia-san-pham">
            <span><i class="bi bi-star-fill"></i> ${sanPham.danhGia}</span>
            <span>${sanPham.soDanhGia} đánh giá</span>
          </div>
          <p class="ton-kho-san-pham">${sanPham.tonKho > 0 ? `${sanPham.tonKho} sản phẩm còn hàng` : "Tạm hết hàng"}</p>
          <div class="dong-gia-san-pham">
            <span class="gia-moi">${dinhDangTien(sanPham.gia)}</span>
            ${sanPham.giaCu ? `<del class="gia-cu">${dinhDangTien(sanPham.giaCu)}</del>` : ""}
          </div>
          <div class="hanh-dong-card-san-pham">
            <button class="nut-gio-card" type="button" data-ma-san-pham="${sanPham.ma}" ${sanPham.tonKho === 0 ? "disabled" : ""} aria-label="Thêm vào giỏ hàng">
              <i class="bi bi-bag-plus"></i>
            </button>
            <a class="nut-mua-ngay-card${sanPham.tonKho === 0 ? " disabled" : ""}" href="${sanPham.tonKho === 0 ? "#" : layLienKetChiTietSanPham(sanPham.ma)}">
              Mua ngay
            </a>
          </div>
        </div>
      </article>
    </div>
  `).join("");
}
function luuGioHang() {
    ghiLuuTru(khoaLuuTru.gioHang, gioHang);
}


function veGioHang() {
    const tongTienText = document.querySelector("#tong-tien-gio-hang");
    if (tongTienText) {
        tongTienText.textContent = dinhDangTien(tinhTamTinh());
    }
    if (!danhSachGioHang) return;

    if (!nguoiDungDangXacThuc) {
        danhSachGioHang.innerHTML = '<div class="gio-hang-trong p-3 text-center text-muted">Giỏ hàng đang trống. Vui lòng đăng nhập để mua sản phẩm.</div>';
        return;
    }

    if (gioHang.length === 0) {
        danhSachGioHang.innerHTML = '<div class="gio-hang-trong p-3 text-center text-muted">Giỏ hàng đang trống.</div>';
        return;
    }

    danhSachGioHang.innerHTML = gioHang.map((monHang) => {
        const linkChiTiet = `/Product/Detail/${monHang.maSanPham}`;
        return `
      <div class="dong-gio-hang d-flex align-items-center mb-3">
        <img src="${monHang.anh}" alt="${monHang.ten}" style="width: 80px;">
        <div class="ms-3 flex-grow-1">
          <h3 class="fs-6 mb-1">
            <a href="${linkChiTiet}" class="text-dark text-decoration-none">${monHang.ten}</a>
          </h3>
          <p class="small text-secondary mb-1">Size ${monHang.kichThuoc} - ${monHang.mauSac} • ${dinhDangTien(monHang.gia)}</p>
          <div class="nut-so-luong-gio d-flex align-items-center gap-2">
            <button type="button" class="btn btn-sm btn-outline-secondary giam-gio" data-ma-dong="${monHang.maDong}">
              <i class="bi bi-dash"></i>
            </button>
            <strong>${monHang.soLuong}</strong>
            <button type="button" class="btn btn-sm btn-outline-secondary tang-gio" data-ma-dong="${monHang.maDong}">
              <i class="bi bi-plus"></i>
            </button>
            <button type="button" class="btn btn-sm btn-link text-danger xoa-gio" data-ma-dong="${monHang.maDong}">
              Xóa
            </button>
          </div>
        </div>
      </div>
    `;
    }).join("");
}
function moChiTietSanPham(maSanPham) {
    const sanPham = danhSachSanPham.find((mon) => String(mon.ma) === String(maSanPham));
    if (!sanPham) return;

    sanPhamDangXem = sanPham;
    luaChonMau = null;
    luaChonSize = null;
    soLuongMua.value = "1";
    loiLuaChon.classList.add("d-none");
    const mauSacList = Array.isArray(sanPham.mauSac) ? sanPham.mauSac : [{ ten: "Mặc định", maMau: "#000000" }];
    const kichThuocList = Array.isArray(sanPham.kichThuoc) ? sanPham.kichThuoc : [sanPham.kichThuoc || "Free size"];
    anhChiTiet.src = sanPham.anh;
    anhChiTiet.alt = sanPham.ten;
    nhanChiTiet.textContent = `${sanPham.thuongHieu} • ${sanPham.loai}`;
    tenChiTiet.textContent = sanPham.ten;
    danhGiaChiTiet.innerHTML = `<i class="bi bi-star-fill"></i> ${sanPham.danhGia} / 5 • ${sanPham.soDanhGia} đánh giá • ${sanPham.tonKho > 0 ? `${sanPham.tonKho} còn hàng` : "Tạm hết hàng"}`;
    giaChiTiet.textContent = dinhDangTien(sanPham.gia);
    giaCuChiTiet.textContent = sanPham.giaCu ? dinhDangTien(sanPham.giaCu) : "";
    giaCuChiTiet.classList.toggle("d-none", !sanPham.giaCu);
    moTaChiTiet.textContent = sanPham.moTa;
    mauDangChon.textContent = "Chưa chọn";
    sizeDangChon.textContent = "Chưa chọn";
    if (thuongHieuChiTiet) thuongHieuChiTiet.textContent = sanPham.thuongHieu;
    if (danhMucChiTiet) danhMucChiTiet.textContent = sanPham.danhMuc;
    if (doiTuongChiTiet) doiTuongChiTiet.textContent = sanPham.doiTuong;
    if (loaiChiTiet) loaiChiTiet.textContent = sanPham.loai;
    if (tonKhoChiTiet) tonKhoChiTiet.textContent = sanPham.tonKho > 0 ? `${sanPham.tonKho} sản phẩm còn hàng` : "Tạm hết hàng";
    if (breadcrumbName) breadcrumbName.textContent = sanPham.ten;

    const phanTramGiam = tinhPhanTramGiam(sanPham);
    nhanGiamGiaChiTiet.textContent = phanTramGiam > 0 ? `-${phanTramGiam}%` : "new";
    nhanGiamGiaChiTiet.classList.toggle("d-none", sanPham.tonKho === 0);

    nhomMauSac.innerHTML = mauSacList
        .map((mau) => `
      <button class="nut-mau-sac" type="button" data-mau="${mau.ten}">
        <span class="o-mau" style="background: ${mau.maMau}"></span>
        <span>${mau.ten}</span>
      </button>
    `)
        .join("");

    nhomKichThuoc.innerHTML = kichThuocList
        .map((kichThuoc) => `
      <button class="nut-kich-thuoc" type="button" data-size="${kichThuoc}">${kichThuoc}</button>
    `)
        .join("");

    const hetHang = sanPham.tonKho === 0;
    nutThemVaoGio.disabled = hetHang;
    nutMuaNgay.disabled = hetHang;
    if (hetHang) {
        loiLuaChon.textContent = "Sản phẩm này đang tạm hết hàng.";
        loiLuaChon.classList.remove("d-none");
    }

    moHop(hopChiTiet);
}

function kiemTraLuaChon() {
    if (!sanPhamDangXem) return false;
    if (sanPhamDangXem.tonKho === 0) {
        loiLuaChon.textContent = "Sản phẩm này đang tạm hết hàng.";
        loiLuaChon.classList.remove("d-none");
        return false;
    }
    if (!luaChonMau || !luaChonSize) {
        loiLuaChon.textContent = "Vui lòng chọn màu sắc và kích thước trước khi mua.";
        loiLuaChon.classList.remove("d-none");
        return false;
    }
    loiLuaChon.classList.add("d-none");
    return true;
}

function themVaoGioHang(sanPham, soLuong, mauSac = luaChonMau, kichThuoc = luaChonSize) {
    if (!nguoiDungDangXacThuc) {
        const nutGioHang = document.querySelector("#nut-mo-gio-hang");
        const url = nutGioHang?.dataset.loginUrl;
        if (window.hienHopThoaiDangNhap) {
            window.hienHopThoaiDangNhap("Vui lòng đăng nhập để mua sản phẩm.", url);
        } else if (url) {
            window.location.href = url;
        }
        return;
    }

    const maDong = `${sanPham.ma}-${mauSac}-${kichThuoc}`;
    const monTrongGio = gioHang.find((monHang) => monHang.maDong === maDong);

    if (monTrongGio) {
        monTrongGio.soLuong += soLuong;
    } else {
        gioHang.push({
            maDong,
            maSanPham: sanPham.ma,
            ten: sanPham.ten,
            thuongHieu: sanPham.thuongHieu,
            anh: sanPham.anh,
            gia: sanPham.gia,
            mauSac,
            kichThuoc,
            soLuong
        });
    }

    luuGioHang();
    veGioHang();
}

function themNhanhVaoGio(maSanPham) {
    fetch(document.body.dataset.cartAddUrl, {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body: `productId=${encodeURIComponent(maSanPham)}&quantity=1`
    })
        .then((response) => response.json())
        .then((data) => {
            if (data.requiresLogin) {
                if (window.hienHopThoaiDangNhap) {
                    window.hienHopThoaiDangNhap(data.message, data.loginUrl);
                } else {
                    window.location.href = data.loginUrl;
                }
                return;
            }
            if (!data.success) {
                hienThongBaoNhanh(data.message || "Không thể thêm sản phẩm vào giỏ hàng.");
                return;
            }

            const badge = document.querySelector("#so-luong-gio-hang");
            if (badge) {
                badge.textContent = data.totalQuantity;
                badge.hidden = badge.dataset.authenticated !== "true" || data.totalQuantity <= 0;
            }
            hienThongBaoNhanh(data.message);
            moGioHang();
        })
        .catch(() => hienThongBaoNhanh("Không thể kết nối để cập nhật giỏ hàng."));
}

function xuLyThemGio() {
    if (!kiemTraLuaChon()) return;
    themVaoGioHang(sanPhamDangXem, Number(soLuongMua.value));
    hienThongBaoNhanh("Đã thêm sản phẩm vào giỏ hàng.");
    moGioHang();
}

function xuLyMuaNgay() {
    if (!kiemTraLuaChon()) return;
    themVaoGioHang(sanPhamDangXem, Number(soLuongMua.value));
    dongHop(hopChiTiet);
    batDauThanhToan();
}

function capNhatSoLuongGioHang(maDong, hanhDong) {
    const monHang = gioHang.find((mon) => mon.maDong === maDong);
    if (!monHang) return;
    if (hanhDong === "tang") monHang.soLuong += 1;
    if (hanhDong === "giam") monHang.soLuong -= 1;
    gioHang = gioHang.filter((mon) => mon.soLuong > 0);
    luuGioHang();
    veGioHang();
}

function batDauThanhToan() {
    if (gioHang.length === 0) {
        hienThongBaoNhanh("Giỏ hàng đang trống. Hãy thêm sản phẩm trước.");
        return;
    }
    window.location.href = "/Cart/Checkout";
}

function dangKyTaiKhoan(suKien) {
    suKien.preventDefault();
    xoaThongBaoBieuMau(thongBaoDangKy);
    bieuMauDangKy.classList.add("was-validated");

    if (!bieuMauDangKy.checkValidity()) {
        hienThongBaoBieuMau(thongBaoDangKy, "loi", "Vui lòng nhập đầy đủ thông tin hợp lệ.");
        return;
    }

    const hoTen = document.querySelector("#ho-ten-dang-ky").value.trim();
    const email = layEmailChuan(document.querySelector("#email-dang-ky").value);
    const dienThoai = document.querySelector("#dien-thoai-dang-ky").value.trim();
    const matKhau = document.querySelector("#mat-khau-dang-ky").value;
    const nhapLaiMatKhau = document.querySelector("#nhap-lai-mat-khau").value;

    if (matKhau !== nhapLaiMatKhau) {
        hienThongBaoBieuMau(thongBaoDangKy, "loi", "Mật khẩu nhập lại không khớp.");
        return;
    }
    if (taiKhoan.some((taiKhoanCu) => taiKhoanCu.email === email)) {
        hienThongBaoBieuMau(thongBaoDangKy, "loi", "Email này đã được đăng ký.");
        return;
    }

    const taiKhoanMoi = {
        ma: Date.now(),
        hoTen,
        email,
        dienThoai,
        matKhau,
        ngayTao: new Date().toISOString()
    };

    taiKhoan.push(taiKhoanMoi);
    nguoiDungHienTai = {
        ma: taiKhoanMoi.ma,
        hoTen: taiKhoanMoi.hoTen,
        email: taiKhoanMoi.email,
        dienThoai: taiKhoanMoi.dienThoai
    };

    ghiLuuTru(khoaLuuTru.taiKhoan, taiKhoan);
    ghiLuuTru(khoaLuuTru.nguoiDung, nguoiDungHienTai);
    veTrangThaiNguoiDung();
    bieuMauDangKy.reset();
    bieuMauDangKy.classList.remove("was-validated");
    hienThongBaoBieuMau(thongBaoDangKy, "thanh-cong", "Đăng ký thành công. Bạn đã được đăng nhập.");
    hienThongBaoNhanh("Đăng ký tài khoản thành công.");

    if (trangHienTai === "create-account") {
        const trangTiepTheo = new URLSearchParams(window.location.search).get("next") || "/";
        window.setTimeout(() => { window.location.href = trangTiepTheo; }, 500);
        return;
    }
    window.setTimeout(() => { dongHop(hopTaiKhoan); }, 800);
}

function dangNhapTaiKhoan(suKien) {
    suKien.preventDefault();
    xoaThongBaoBieuMau(thongBaoDangNhap);
    bieuMauDangNhap.classList.add("was-validated");

    if (!bieuMauDangNhap.checkValidity()) {
        hienThongBaoBieuMau(thongBaoDangNhap, "loi", "Vui lòng nhập email và mật khẩu.");
        return;
    }

    const email = layEmailChuan(document.querySelector("#email-dang-nhap").value);
    const matKhau = document.querySelector("#mat-khau-dang-nhap").value;
    const taiKhoanTimThay = taiKhoan.find((muc) => muc.email === email && muc.matKhau === matKhau);
    const isAdminLogin = !taiKhoanTimThay && email === "admin@admin.com" && matKhau === "admin";

    if (!taiKhoanTimThay && !isAdminLogin) {
        hienThongBaoBieuMau(thongBaoDangNhap, "loi", "Email hoặc mật khẩu không đúng.");
        return;
    }

    nguoiDungHienTai = isAdminLogin
        ? { ma: "admin", hoTen: "Administrator", email, dienThoai: "" }
        : {
            ma: taiKhoanTimThay.ma,
            hoTen: taiKhoanTimThay.hoTen,
            email: taiKhoanTimThay.email,
            dienThoai: taiKhoanTimThay.dienThoai
        };

    if (isAdminLogin) {
        sessionStorage.setItem("is_admin", "true");
        sessionStorage.setItem("user_name", nguoiDungHienTai.hoTen);
        sessionStorage.setItem("user_email", nguoiDungHienTai.email);
    }

    ghiLuuTru(khoaLuuTru.nguoiDung, nguoiDungHienTai);
    veTrangThaiNguoiDung();
    bieuMauDangNhap.reset();
    bieuMauDangNhap.classList.remove("was-validated");
    hienThongBaoNhanh(`Xin chào, ${nguoiDungHienTai.hoTen}.`);

    if (trangHienTai === "login") {
        const trangTiepTheo = new URLSearchParams(window.location.search).get("next") || "/";
        window.location.href = trangTiepTheo;
        return;
    }
    dongHop(hopTaiKhoan);
}

function dangXuatTaiKhoan() {
    nguoiDungHienTai = null;
    localStorage.removeItem(khoaLuuTru.nguoiDung);
    sessionStorage.removeItem("is_admin");
    sessionStorage.removeItem("user_name");
    sessionStorage.removeItem("user_email");
    veTrangThaiNguoiDung();
    hienThongBaoNhanh("Bạn đã đăng xuất.");
}

function xoaTatCaBoLoc() {
    boChonTatCa(cacLocThuongHieu);
    boChonTatCa(cacLocDanhMuc);
    boChonTatCa(cacLocDoiTuong);
    locKhoangGia.value = "tat-ca";
    datTuKhoaTimKiem("");
    sapXepSanPham.value = "noi-bat";
    veLaiTuDau();
}

function apDungLocThuongHieu(thuongHieu) {
    boChonTatCa(cacLocThuongHieu);
    if (thuongHieu !== "tat-ca") {
        cacLocThuongHieu.forEach((oChon) => {
            oChon.checked = oChon.value === thuongHieu;
        });
    }
    veLaiTuDau();
    cuonDenDanhSachSanPham();
}

function apDungLocDanhMuc(danhMuc) {
    boChonTatCa(cacLocDanhMuc);
    if (danhMuc !== "tat-ca") {
        cacLocDanhMuc.forEach((oChon) => {
            oChon.checked = oChon.value === danhMuc;
        });
    }
    veLaiTuDau();
    cuonDenDanhSachSanPham();
}

if (luoiSanPham) {
    document.addEventListener("click", (suKien) => {

        if (!suKien.target.closest("#luoi-san-pham")) {
            return;
        }
        const nutGioCard = suKien.target.closest(".nut-gio-card");
        if (nutGioCard) {
            suKien.preventDefault();
            suKien.stopPropagation();
            themNhanhVaoGio(nutGioCard.dataset.maSanPham);
            return;
        }
        const nutMuaNgayCard = suKien.target.closest(".nut-mua-ngay-card");
        if (nutMuaNgayCard) {
            suKien.stopPropagation();
            if (nutMuaNgayCard.classList.contains("disabled")) {
                suKien.preventDefault();
                hienThongBaoNhanh("Sản phẩm đang tạm hết hàng.");
                return;
            }
            suKien.preventDefault();
            moTrangChiTietSanPham(nutMuaNgayCard.closest(".the-san-pham")?.dataset.maSanPham || nutMuaNgayCard.dataset.maSanPham);
            return;
        }

        const theSanPham = suKien.target.closest(".the-san-pham");
        if (theSanPham) {
            moTrangChiTietSanPham(theSanPham.dataset.maSanPham);
        }
    });
    document.addEventListener("keydown", (suKien) => {

        if (!suKien.target.closest("#luoi-san-pham")) {
            return;
        }
        if (suKien.key !== "Enter") return;
        const theSanPham = suKien.target.closest(".the-san-pham");
        if (theSanPham) moTrangChiTietSanPham(theSanPham.dataset.maSanPham);
    });
}

nhomMauSac?.addEventListener("click", (suKien) => {
    const nutMau = suKien.target.closest(".nut-mau-sac");
    if (!nutMau) return;
    luaChonMau = nutMau.dataset.mau;
    mauDangChon.textContent = luaChonMau;
    nhomMauSac.querySelectorAll(".nut-mau-sac").forEach((nut) => nut.classList.remove("dang-chon"));
    nutMau.classList.add("dang-chon");
    loiLuaChon.classList.add("d-none");
});

nhomKichThuoc?.addEventListener("click", (suKien) => {
    const nutSize = suKien.target.closest(".nut-kich-thuoc");
    if (!nutSize) return;
    luaChonSize = nutSize.dataset.size;
    sizeDangChon.textContent = luaChonSize;
    nhomKichThuoc.querySelectorAll(".nut-kich-thuoc").forEach((nut) => nut.classList.remove("dang-chon"));
    nutSize.classList.add("dang-chon");
    loiLuaChon.classList.add("d-none");
});

nutGiamSoLuong?.addEventListener("click", () => {
    soLuongMua.value = Math.max(1, Number(soLuongMua.value) - 1);
});
nutTangSoLuong?.addEventListener("click", () => {
    const soLuongToiDa = Number(soLuongMua.max) || Number.MAX_SAFE_INTEGER;
    soLuongMua.value = Math.min(soLuongToiDa, Number(soLuongMua.value) + 1);
});

danhSachGioHang?.addEventListener("click", (suKien) => {
    const nut = suKien.target.closest("button");
    if (!nut) return;
    const maDong = nut.dataset.maDong;
    if (nut.classList.contains("tang-gio")) capNhatSoLuongGioHang(maDong, "tang");
    if (nut.classList.contains("giam-gio")) capNhatSoLuongGioHang(maDong, "giam");
    if (nut.classList.contains("xoa-gio")) {
        gioHang = gioHang.filter((mon) => mon.maDong !== maDong);
        luuGioHang();
        veGioHang();
    }
});

nutMoTaiKhoan.forEach((nut) => {
    nut.addEventListener("click", () => moHopTaiKhoan(nut.dataset.moTaiKhoan));
});

[...cacLocThuongHieu, ...cacLocDanhMuc, ...cacLocDoiTuong].forEach((oChon) => {
    oChon.addEventListener("change", veLaiTuDau);
});


// Hàm tìm kiếm bằng AJAX
async function timKiemTrucTiep() {
    const tuKhoa = oTimKiem.value.trim();

    const url = new URL(
        bieuMauTimKiemDauTrang.action,
        window.location.origin
    );

    // Lấy những điều kiện bộ lọc đang chọn
    const formBoLoc = document.getElementById("form-bo-loc-trai");

    if (formBoLoc) {
        const formData = new FormData(formBoLoc);

        for (const [key, value] of formData.entries()) {
            if (value && key !== "search") {
                url.searchParams.set(key, value);
            }
        }
    }

    // Cập nhật từ khóa mới
    if (tuKhoa) {
        url.searchParams.set("search", tuKhoa);
    } else {
        url.searchParams.delete("search");
    }

    // Trở về trang đầu tiên
    url.searchParams.delete("page");

    // Hủy yêu cầu tìm kiếm trước đó
    if (yeuCauTimKiem) {
        yeuCauTimKiem.abort();
    }

    yeuCauTimKiem = new AbortController();
    const request = yeuCauTimKiem;

    // Nếu không ở trang danh sách sản phẩm
    if (!document.getElementById("khu-san-pham")) {
        if (tuKhoa) {
            window.location.href = url.href;
        }
        return;
    }

    try {
        const response = await fetch(url.href, {
            signal: request.signal
        });

        if (!response.ok) {
            throw new Error("Không thể tìm kiếm");
        }

        const html = await response.text();

        const doc = new DOMParser()
            .parseFromString(html, "text/html");

        const khuMoi = doc.getElementById("khu-san-pham");
        const khuCu = document.getElementById("khu-san-pham");

        if (request.signal.aborted ||
            request !== yeuCauTimKiem) {
            return;
        }

        if (khuMoi && khuCu) {
            khuCu.innerHTML = khuMoi.innerHTML;

            document.title = doc.title;

            window.history.replaceState(
                null, "", url.href
            );
        }

    } catch (error) {
        if (error.name !== "AbortError") {
            console.error("Lỗi tìm kiếm:", error);
        }
    }
}

// Tự động tìm kiếm sau khi ngừng nhập 350ms
oTimKiem?.addEventListener("input", (event) => {
    clearTimeout(thoiGianTimKiem);

    if (yeuCauTimKiem) {
        yeuCauTimKiem.abort();
    }

    if (event.isComposing) return;

    thoiGianTimKiem = setTimeout(
        timKiemTrucTiep, 350
    );
});

// Hỗ trợ bộ gõ tiếng Việt
oTimKiem?.addEventListener("compositionend", () => {
    clearTimeout(thoiGianTimKiem);

    thoiGianTimKiem = setTimeout(
        timKiemTrucTiep, 350
    );
});

// Vẫn hỗ trợ nhấn Enter hoặc nút tìm kiếm
bieuMauTimKiemDauTrang?.addEventListener(
    "submit", (event) => {
        event.preventDefault();
        clearTimeout(thoiGianTimKiem);
        timKiemTrucTiep();
    }
);

// Tự động áp dụng khi thay đổi điều kiện lọc
document.addEventListener("change", function (event) {

    const form = event.target.closest("#form-bo-loc-trai");

    if (!form) return;

    clearTimeout(thoiGianTimKiem);

    timKiemTrucTiep();
});

// Áp dụng bộ lọc bằng AJAX
document.addEventListener("submit", function (event) {

    if (event.target.id !== "form-bo-loc-trai") {
        return;
    }

    event.preventDefault();

    clearTimeout(thoiGianTimKiem);

    timKiemTrucTiep();
});

cacNutLocThuongHieu.forEach((nut) => {
    nut.addEventListener("click", () => apDungLocThuongHieu(nut.dataset.locThuongHieu));
});
cacNutLocDanhMuc.forEach((nut) => {
    nut.addEventListener("click", () => apDungLocDanhMuc(nut.dataset.locDanhMuc));
});

sapXepSanPham?.addEventListener("change", veLaiTuDau);
locKhoangGia?.addEventListener("change", veLaiTuDau);
nutXoaBoLoc?.addEventListener("click", xoaTatCaBoLoc);
nutMoBoLoc?.addEventListener("click", moBoLoc);
nutDongBoLoc?.addEventListener("click", dongBoLoc);
nenBoLoc?.addEventListener("click", dongBoLoc);
document.addEventListener("keydown", (suKien) => {
    if (suKien.key === "Escape" && bangBoLoc?.classList.contains("dang-mo")) dongBoLoc();
});
nutXemThem?.addEventListener("click", () => {
    gioiHanSanPham += soSanPhamMoiLan;
    veSanPham();
});

if (trangHienTai !== "product-detail") {
    nutThemVaoGio?.addEventListener("click", xuLyThemGio);
    nutMuaNgay?.addEventListener("click", xuLyMuaNgay);
}
nutThanhToan?.addEventListener("click", batDauThanhToan);
nutThanhToanTrang?.addEventListener("click", batDauThanhToan);
nutDangXuat?.addEventListener("click", dangXuatTaiKhoan);

function apDungThamSoTrangSanPham() {
    if (!luoiSanPham) return;
    const thamSo = new URLSearchParams(window.location.search);
    const tuKhoa = thamSo.get("q");
    const thuongHieu = thamSo.get("brand");
    if (tuKhoa && oTimKiem) oTimKiem.value = tuKhoa;
    if (thuongHieu) {
        cacLocThuongHieu.forEach((oChon) => {
            oChon.checked = oChon.value.toLowerCase() === thuongHieu.toLowerCase();
        });
    }
}

function khoiTaoTrangChiTietSanPham() {
    if (trangHienTai !== "product-detail") return;
    const maSanPham = new URLSearchParams(window.location.search).get("id");
    const sanPham = laySanPhamTheoMa(maSanPham);
    if (!sanPham) {
        hienThongBaoTrang("Không tìm thấy sản phẩm.");
        return;
    }
    document.title = `${sanPham.ten} - SoleStyle`;
    moChiTietSanPham(sanPham.ma);
}

danhSachSanPham = loadProductData();

function veTrangThaiNguoiDung() {
    const userData = docLuuTru(khoaLuuTru.nguoiDung, null);
    if (userData) nguoiDungHienTai = userData;

    const hanhDongKhach = document.querySelector("#hanh-dong-khach");
    const hanhDongNguoiDung = document.querySelector("#hanh-dong-nguoi-dung");
    const tenNguoiDung = document.querySelector("#ten-nguoi-dung");
    const emailNguoiDung = document.querySelector("#email-nguoi-dung");

    if (!hanhDongKhach || !hanhDongNguoiDung || !tenNguoiDung || !emailNguoiDung) return;

    if (nguoiDungHienTai) {
        hanhDongKhach.classList.add("d-none");
        hanhDongNguoiDung.classList.remove("d-none");
        tenNguoiDung.textContent = nguoiDungHienTai.hoTen;
        emailNguoiDung.textContent = nguoiDungHienTai.email;
        const dropdownMenu = hanhDongNguoiDung.querySelector(".dropdown-menu");
        if (dropdownMenu && !dropdownMenu.querySelector('a[href="/Account/Profile"]')) {
            dropdownMenu.insertAdjacentHTML(
                "afterbegin",
                `
          <li><a class="dropdown-item" href="/Account/Profile">Hồ sơ</a></li>
          <li><hr class="dropdown-divider"></li>
        `
            );
        }
        return;
    }

    hanhDongKhach.classList.remove("d-none");
    hanhDongNguoiDung.classList.add("d-none");
    tenNguoiDung.textContent = "Tài khoản";
    emailNguoiDung.textContent = "";
}

function initChatBox() {
    const toggleBtn = document.getElementById("messenger-chat-toggle");
    const chatBox = document.getElementById("chat-box");
    const closeBtn = document.getElementById("chat-close");
    if (!toggleBtn || !chatBox || !closeBtn) return;

    toggleBtn.addEventListener("click", function (e) {
        e.preventDefault();
        chatBox.classList.toggle("open");
    });
    closeBtn.addEventListener("click", function () {
        chatBox.classList.remove("open");
    });
}

document.addEventListener("DOMContentLoaded", function () {
    initChatBox();
    veTrangThaiNguoiDung();
    // khoiTaoTrangChiTietSanPham(); // Disabled client-side overwrite, let MVC render 
    veGioHang();
});

// Xử lý nút yêu thích trên toàn bộ website
(function () {
    const config = document.body.dataset;
    const favorites = new Set();
    const pending = new Set();

    let ready = config.favoriteAuth !== "true";

    // Lấy ID sản phẩm
    function productId(button) {
        return Number(
            button.closest("[data-ma-san-pham]")
                ?.dataset.maSanPham
        );
    }

    // Cập nhật trạng thái nút tim
    function paint() {
        document.querySelectorAll(".nut-yeu-thich")
            .forEach(button => {
                const id = productId(button);
                const active = favorites.has(id);

                button.classList.toggle("dang-yeu-thich", active);
                button.setAttribute("aria-pressed", String(active));
                button.disabled = pending.has(id);

                const icon = button.querySelector("i");

                if (icon) {
                    icon.classList.toggle("bi-heart", !active);
                    icon.classList.toggle("bi-heart-fill", active);
                    icon.classList.toggle("text-secondary", !active);
                    icon.classList.toggle("text-danger", active);
                }
            });
    }

    // Lấy danh sách yêu thích từ database
    async function load() {
        if (config.favoriteAuth !== "true") return;

        const response = await fetch(
            config.favoriteIdsUrl,
            { cache: "no-store" }
        );

        if (!response.ok)
            throw new Error("Không tải được danh sách yêu thích");

        const data = await response.json();

        favorites.clear();
        data.ids.forEach(id => favorites.add(id));

        ready = true;
        paint();
    }

    load().catch(() =>
        console.error("Không tải được danh sách yêu thích.")
    );

    // Cập nhật tim khi danh sách sản phẩm thay đổi
    new MutationObserver(records => {
        if (records.some(r => r.addedNodes.length))
            paint();
    }).observe(document.body, {
        childList: true,
        subtree: true
    });

    // Xử lý khi người dùng bấm tim
    document.addEventListener("click", async function (suKien) {

        const nutYeuThich = suKien.target.closest(".nut-yeu-thich");

        if (!nutYeuThich) return;

        suKien.preventDefault();
        suKien.stopPropagation();

        // Chưa đăng nhập thì yêu cầu đăng nhập
        if (config.favoriteAuth !== "true") {
            if (window.hienHopThoaiDangNhap) {
                window.hienHopThoaiDangNhap("Vui lòng đăng nhập để lưu sản phẩm yêu thích.", config.favoriteLoginUrl);
            } else {
                location.href = config.favoriteLoginUrl;
            }
            return;
        }

        const id = productId(nutYeuThich);

        if (!Number.isInteger(id) ||
            id <= 0 || pending.has(id)) return;

        pending.add(id);
        paint();

        try {
            if (!ready) await load();

            const token = document.querySelector(
                '#favorite-token input[name="__RequestVerificationToken"]'
            ).value;

            // Gửi yêu cầu lưu hoặc xóa yêu thích
            const response = await fetch(config.favoriteSetUrl, {
                method: "POST",
                body: new URLSearchParams({
                    id: String(id),
                    favorite: String(!favorites.has(id)),
                    __RequestVerificationToken: token
                })
            });

            if (!response.ok)
                throw new Error("Không lưu được sản phẩm yêu thích");

            const data = await response.json();

            if (data.requiresLogin) {
                location.href = config.favoriteLoginUrl;
                return;
            }

            if (!data.success)
                throw new Error(data.message);

            if (data.favorite)
                favorites.add(id);
            else
                favorites.delete(id);

            hienThongBaoNhanh(
                data.favorite
                    ? "Đã thêm vào danh sách yêu thích."
                    : "Đã bỏ khỏi danh sách yêu thích."
            );

            // Xóa sản phẩm khỏi giao diện trang yêu thích
            if (!data.favorite &&
                document.getElementById("favorite-products")) {
                location.reload();
            }

        } catch (error) {
            hienThongBaoNhanh(
                "Không cập nhật được sản phẩm yêu thích."
            );
        } finally {
            pending.delete(id);
            paint();
        }

    }, true);
})();