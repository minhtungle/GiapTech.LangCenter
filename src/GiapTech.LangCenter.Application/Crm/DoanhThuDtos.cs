using FluentValidation;
using GiapTech.LangCenter.Application.Common.Exceptions;
using GiapTech.LangCenter.Application.Common.Interfaces;
using GiapTech.LangCenter.Application.Common.Models;
using GiapTech.LangCenter.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GiapTech.LangCenter.Application.Crm;

/// <summary>Một đăng ký khoá học — dòng doanh thu (FR-18).</summary>
public record DangKyDto(
    Guid Id,
    Guid KhachHangId,
    string TenKhachHang,
    string? SoDienThoai,
    string? LinkFacebook,
    /// <summary>Loại đơn: mua khoá học hay mua sản phẩm.</summary>
    LoaiDonHang Loai,
    /// <summary>
    /// Id mặt hàng — **đúng một trong hai có giá trị**, theo <see cref="Loai"/>.
    ///
    /// Thêm 17/09/2026: trước đó DTO chỉ trả `TenMatHang` (chuỗi), nên form sửa ở màn Doanh thu
    /// không điền lại được mặt hàng đã chọn — sửa đơn SẢN PHẨM thì gửi lên `KhoaHocId = null`
    /// và không có `SanPhamId`, nhận 400 `PHAI_CHON_DUNG_MOT_MAT_HANG`. Trên dữ liệu thật có
    /// 10/85 đơn sản phẩm không sửa nổi.
    /// </summary>
    Guid? KhoaHocId,
    Guid? SanPhamId,
    /// <summary>Tên thứ đã mua — khoá học hoặc sản phẩm, tuỳ `Loai`.</summary>
    string TenMatHang,
    /// <summary>Số buổi (chỉ khoá học) — null với sản phẩm.</summary>
    int? SoBuoi,
    /// <summary>Số lượng: khoá học luôn 1, sản phẩm có thể nhiều.</summary>
    int SoLuong,
    decimal GiaGoc,
    decimal SoTien,
    DonViTien DonViTien,
    decimal TyGiaVeVnd,
    /// <summary>`SoTien × TyGiaVeVnd` — tính từ hai cột đã chụp nên bất biến theo thời gian.</summary>
    decimal QuyDoiVnd,
    /// <summary>`SoTien / GiaGoc × 100`. null khi giá gốc = 0 — UI hiện dấu gạch, không chia 0.</summary>
    decimal? PhanTramTrenGiaGoc,
    DateTimeOffset NgayDangKy,
    PhuongThucThanhToan PhuongThuc,
    string? GhiChu,
    /// <summary>
    /// Tổng **đã thu thật** của đơn (10/10/2026) — `SUM(THU_TIEN_DANG_KY.so_tien)`.
    ///
    /// Doanh thu của màn này tính trên **cam kết** (`SoTien`), không trên tiền đã thu — xem
    /// "Đăng ký là CAM KẾT" ở `docs/06-nghiep-vu/crm.md`. Nhưng trước 10/10/2026 màn này
    /// **không hiện số đã thu ở đâu cả**, nên bổ sung một lần thu xong quay lại đây thì không
    /// có gì đổi, và người dùng tưởng hệ thống không ghi nhận.
    ///
    /// Cùng đơn vị tiền với `SoTien` — thu tiền bắt buộc cùng đơn vị với đăng ký.
    /// </summary>
    decimal DaThu,
    /// <summary>
    /// Người **mang khách về** (`KhachHang.CreatedById`) và đội nhóm của họ (10/10/2026).
    ///
    /// Cùng mốc với bộ lọc `PhongBanId`/`NhanVienId` của chính query này và với màn Thống kê
    /// CRM. Lấy theo người NHẬP ĐƠN sẽ lệch khỏi bộ lọc ngay bên cạnh.
    /// </summary>
    string? TenNguoiPhuTrach,
    /// <summary>Đội nhóm của người phụ trách. `null` khi họ chưa được xếp phòng ban.</summary>
    string? TenDoiNhom);

/// <summary>Tổng hợp doanh thu của tập đăng ký đang lọc.</summary>
public record TongHopDoanhThuDto(
    int SoDangKy,
    int SoKhachHang,
    /// <summary>Tổng quy về VND — con số duy nhất cộng được khi có nhiều đơn vị tiền.</summary>
    decimal TongVnd,
    /// <summary>
    /// Tổng **đã thu thật**, quy về VND (10/10/2026).
    ///
    /// Đi cạnh <see cref="TongVnd"/> để trả lời hai câu khác nhau: bán được bao nhiêu, và đã
    /// cầm về bao nhiêu. Thiếu nó thì màn Doanh thu không phản ánh gì khi người dùng bổ sung
    /// một lần thu, và họ tưởng hệ thống không ghi nhận.
    ///
    /// Quy đổi bằng `TyGiaVeVnd` của ĐĂNG KÝ chứ không tỷ giá hôm nay — cùng cơ sở với
    /// `TongVnd`, nếu không hai con số không trừ được cho nhau.
    /// </summary>
    decimal DaThuVnd,
    /// <summary>Tách theo đơn vị tiền, để người bán đối chiếu với sổ thực tế của họ.</summary>
    List<TongTheoDonViDto> TheoDonVi);

public record TongTheoDonViDto(DonViTien DonViTien, decimal Tong, decimal TongVnd);

// ---------- Queries ----------

public record LayDoanhThuQuery(
    string? TimKiem = null,
    Guid? KhachHangId = null,
    Guid? KhoaHocId = null,
    DateTimeOffset? TuNgay = null,
    DateTimeOffset? DenNgay = null,
    ThamSoTrang? Trang = null,
    Guid? SanPhamId = null,
    /// <summary>null = cả hai loại; dùng để xem riêng doanh thu khoá học hoặc bán sản phẩm.</summary>
    LoaiDonHang? Loai = null,
    /// <summary>
    /// Lọc theo **đội nhóm** của người mang khách về (`KhachHang.CreatedBy.PhongBanId`).
    ///
    /// Mốc doanh số = NGƯỜI MANG KHÁCH VỀ, không phải người nhập đơn — đúng mốc màn Thống kê
    /// CRM dùng (xem `ThongKeCrmDtos`). Chọn khác đi thì hai màn ra hai con số cho cùng một
    /// đội và không ai biết số nào đúng.
    /// </summary>
    Guid? PhongBanId = null,
    /// <summary>Lọc theo **nhân viên** mang khách về (`KhachHang.CreatedById`).</summary>
    Guid? NhanVienId = null,
    /// <summary>
    /// Lọc theo **ngôn ngữ** của mặt hàng trong đơn (11/10/2026).
    ///
    /// Đơn mua khoá học thì xét ngôn ngữ của khoá; đơn mua sản phẩm thì xét của sản phẩm.
    /// Mặt hàng chưa gắn ngôn ngữ sẽ rơi ra khỏi bộ lọc — đúng ý: lọc "tiếng Đức" không nên
    /// trả về thứ chưa ai phân loại.
    /// </summary>
    Guid? NgonNguId = null,
    /// <summary>Lọc theo hình thức thanh toán — để đối chiếu tiền mặt với sao kê.</summary>
    PhuongThucThanhToan? PhuongThuc = null) : IRequest<KetQuaTrang<DangKyDto>>;

public class LayDoanhThuHandler(IAppDbContext db)
    : IRequestHandler<LayDoanhThuQuery, KetQuaTrang<DangKyDto>>
{
    public async Task<KetQuaTrang<DangKyDto>> Handle(
        LayDoanhThuQuery request, CancellationToken ct)
    {
        var trang = request.Trang ?? new ThamSoTrang();
        var q = DoanhThuChung.Loc(db, request);

        var tong = await q.CountAsync(ct);

        var duLieu = await q
            .OrderByDescending(d => d.NgayDangKy)
            .Skip(trang.BoQua)
            .Take(trang.SoDongHopLe)
            .Select(d => new DangKyDto(
                d.Id,
                d.KhachHangId, d.KhachHang.HoTen, d.KhachHang.SoDienThoai,
                d.KhachHang.LinkFacebook,
                d.KhoaHocId != null ? LoaiDonHang.KhoaHoc : LoaiDonHang.SanPham,
                d.KhoaHocId,
                d.SanPhamId,
                // Tên lấy từ bên nào có giá trị. `??` chứ không `!`: đơn cũ đã có `CHECK` bảo
                // đảm đúng một bên khác null, nhưng để chuỗi rỗng vẫn an toàn hơn là nổ.
                d.KhoaHoc != null ? d.KhoaHoc.Ten : (d.SanPham != null ? d.SanPham.Ten : ""),
                d.KhoaHoc != null ? d.KhoaHoc.SoBuoi : (int?)null,
                d.SoLuong,
                d.GiaGoc, d.SoTien, d.DonViTien, d.TyGiaVeVnd,
                d.SoTien * d.TyGiaVeVnd,
                d.GiaGoc == 0 ? null : d.SoTien / d.GiaGoc * 100m,
                d.NgayDangKy, d.PhuongThuc, d.GhiChu,
                d.CacLanThu.Sum(t => t.SoTien),
                d.KhachHang.CreatedBy == null ? null : d.KhachHang.CreatedBy.HoTen,
                d.KhachHang.CreatedBy == null || d.KhachHang.CreatedBy.PhongBan == null
                    ? null
                    : d.KhachHang.CreatedBy.PhongBan.Ten))
            .ToListAsync(ct);

        return new KetQuaTrang<DangKyDto>(duLieu, tong, trang.TrangHopLe, trang.SoDongHopLe);
    }
}

/// <summary>
/// Tổng hợp trên **toàn bộ tập đã lọc**, không chỉ trang đang xem.
///
/// Endpoint riêng chứ không nhét vào `KetQuaTrang`: cộng trên trang hiện tại là số vô nghĩa
/// (20 dòng đầu của 500 đơn), mà người dùng lại rất dễ tin đó là tổng thật.
/// </summary>
public record LayTongHopDoanhThuQuery(
    string? TimKiem = null,
    Guid? KhachHangId = null,
    Guid? KhoaHocId = null,
    DateTimeOffset? TuNgay = null,
    DateTimeOffset? DenNgay = null,
    Guid? SanPhamId = null,
    LoaiDonHang? Loai = null,
    Guid? PhongBanId = null,
    Guid? NhanVienId = null,
    Guid? NgonNguId = null,
    PhuongThucThanhToan? PhuongThuc = null) : IRequest<TongHopDoanhThuDto>;

public class LayTongHopDoanhThuHandler(IAppDbContext db)
    : IRequestHandler<LayTongHopDoanhThuQuery, TongHopDoanhThuDto>
{
    public async Task<TongHopDoanhThuDto> Handle(
        LayTongHopDoanhThuQuery request, CancellationToken ct)
    {
        // Truyền ĐỦ mọi bộ lọc xuống: thiếu một cái là con số tổng không khớp danh sách bên
        // dưới nó — người dùng thấy "12 đơn" mà bảng chỉ có 3 dòng, và tin con số 12.
        // Dùng tham số CÓ TÊN để thêm bộ lọc sau này không lệch thứ tự một cách im lặng.
        var q = DoanhThuChung.Loc(db, new LayDoanhThuQuery(
            TimKiem: request.TimKiem,
            KhachHangId: request.KhachHangId,
            KhoaHocId: request.KhoaHocId,
            TuNgay: request.TuNgay,
            DenNgay: request.DenNgay,
            Trang: null,
            SanPhamId: request.SanPhamId,
            Loai: request.Loai,
            PhongBanId: request.PhongBanId,
            NhanVienId: request.NhanVienId,
            NgonNguId: request.NgonNguId,
            PhuongThuc: request.PhuongThuc));

        var theoDonVi = await q
            .GroupBy(d => d.DonViTien)
            .Select(g => new TongTheoDonViDto(
                g.Key,
                g.Sum(d => d.SoTien),
                g.Sum(d => d.SoTien * d.TyGiaVeVnd)))
            .ToListAsync(ct);

        // Quy đổi theo tỷ giá CỦA ĐĂNG KÝ, cùng cơ sở với `TongVnd`.
        var daThuVnd = await q
            .SelectMany(d => d.CacLanThu.Select(t => t.SoTien * d.TyGiaVeVnd))
            .SumAsync(ct);

        return new TongHopDoanhThuDto(
            await q.CountAsync(ct),
            await q.Select(d => d.KhachHangId).Distinct().CountAsync(ct),
            theoDonVi.Sum(x => x.TongVnd),
            daThuVnd,
            theoDonVi.OrderBy(x => x.DonViTien).ToList());
    }
}

internal static class DoanhThuChung
{
    /// <summary>Một chỗ lọc duy nhất cho cả danh sách và tổng hợp — hai bản lọc sẽ trôi khỏi nhau.</summary>
    internal static IQueryable<Domain.Entities.DangKyKhoaHoc> Loc(
        IAppDbContext db, LayDoanhThuQuery r)
    {
        var q = db.DangKyKhoaHocs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(r.TimKiem))
        {
            var tu = r.TimKiem.Trim().ToLower();
            // Tìm cả tên KHOÁ và tên SẢN PHẨM: gõ "sách" phải ra đơn bán sách.
            q = q.Where(d => d.KhachHang.HoTen.ToLower().Contains(tu)
                             || (d.KhoaHoc != null && d.KhoaHoc.Ten.ToLower().Contains(tu))
                             || (d.SanPham != null && d.SanPham.Ten.ToLower().Contains(tu))
                             || (d.KhachHang.SoDienThoai != null
                                 && d.KhachHang.SoDienThoai.Contains(tu)));
        }

        if (r.KhachHangId is { } kh) q = q.Where(d => d.KhachHangId == kh);
        if (r.KhoaHocId is { } khoa) q = q.Where(d => d.KhoaHocId == khoa);
        if (r.SanPhamId is { } sp) q = q.Where(d => d.SanPhamId == sp);
        // Lọc theo LOẠI đơn: xem riêng doanh thu khoá học hay doanh thu bán sản phẩm.
        if (r.Loai is { } loai)
            q = loai == LoaiDonHang.KhoaHoc
                ? q.Where(d => d.KhoaHocId != null)
                : q.Where(d => d.SanPhamId != null);
        // Đội nhóm / nhân viên: theo NGƯỜI MANG KHÁCH VỀ (`KhachHang.CreatedById`), cùng mốc
        // với màn Thống kê CRM. Khách `TuDangKy` không có ai phụ trách nên tự nhiên rơi ra
        // khỏi mọi bộ lọc đội/nhân viên — đúng ý: không tính vào doanh số của ai.
        if (r.PhongBanId is { } pb)
            q = q.Where(d => d.KhachHang.CreatedBy != null
                             && d.KhachHang.CreatedBy.PhongBanId == pb);

        if (r.NhanVienId is { } nv) q = q.Where(d => d.KhachHang.CreatedById == nv);

        // Ngôn ngữ nằm ở MẶT HÀNG, không ở đơn — nên phải xét cả hai nhánh. Đơn khoá học
        // có `SanPham == null` và ngược lại, nên không có chuyện một đơn khớp cả hai.
        if (r.NgonNguId is { } nn)
            q = q.Where(d =>
                (d.KhoaHoc != null && d.KhoaHoc.NgonNguId == nn)
                || (d.SanPham != null && d.SanPham.NgonNguId == nn));

        if (r.PhuongThuc is { } pt) q = q.Where(d => d.PhuongThuc == pt);

        if (r.TuNgay is { } tuN) q = q.Where(d => d.NgayDangKy >= tuN);
        // `<=` chứ không `<`: người dùng chọn "đến 30/09" là có ý bao gồm ngày 30.
        if (r.DenNgay is { } denN) q = q.Where(d => d.NgayDangKy <= denN);

        return q;
    }
}

// ---------- Commands ----------

public record LuuDangKyCommand(
    Guid? Id,
    Guid KhachHangId,
    /// <summary>Mua khoá học — để null nếu mua sản phẩm. ĐÚNG MỘT trong hai phải có giá trị.</summary>
    Guid? KhoaHocId,
    decimal SoTien,
    DonViTien DonViTien,
    decimal TyGiaVeVnd,
    DateTimeOffset NgayDangKy,
    PhuongThucThanhToan PhuongThuc = PhuongThucThanhToan.ChuyenKhoan,
    string? GhiChu = null,
    /// <summary>Mua sản phẩm — để null nếu mua khoá học.</summary>
    Guid? SanPhamId = null,
    /// <summary>Số lượng; khoá học luôn 1.</summary>
    int SoLuong = 1,
    /// <summary>
    /// Ghi luôn một lần thu đủ số tiền khi **TẠO MỚI** đơn (10/10/2026).
    ///
    /// Trước đây màn Doanh thu không có cờ này, nên đơn tạo ở đây **không bao giờ có lần thu
    /// gốc**: mở lịch sử đơn ra chỉ thấy "chưa thu" dù tiền đã nhận, và đơn nằm mãi trong
    /// danh sách công nợ. Màn Chi tiết khách hàng (`MuaHangCommand`) đã có cờ này từ đầu —
    /// hai đường tạo đơn hành xử khác nhau là lý do lỗi này tồn tại mà không ai thấy.
    ///
    /// **Chỉ áp dụng khi tạo mới.** Khi SỬA đơn, cờ bị bỏ qua: các lần thu đã có là dữ liệu
    /// riêng, sửa tổng tiền đơn không được đụng vào chúng (quy tắc #1).
    /// </summary>
    bool DaThuDu = false,
    /// <summary>
    /// Số tiền khách đóng ngay khi ghi đơn — có thể nhỏ hơn số cam kết. Có giá trị thì thắng
    /// `DaThuDu`; 0 = chưa đóng.
    /// </summary>
    decimal? SoTienDaDong = null,
    string? GhiChuThu = null,
    /// <summary>Miễn phần còn thiếu — xem `ThuTienDangKy.XacNhanDuTien`.</summary>
    bool XacNhanDuTien = false) : IRequest<Guid>;

public class LuuDangKyValidator : AbstractValidator<LuuDangKyCommand>
{
    public LuuDangKyValidator()
    {
        RuleFor(x => x.KhachHangId).NotEmpty();
        RuleFor(x => x.SoLuong).GreaterThan(0);

        // ĐÚNG MỘT loại mặt hàng. Không có cái nào = đơn rỗng; có cả hai = báo cáo không biết
        // tính vào đâu. `CHECK` ở tầng DB là chốt cuối, đây là chỗ trả mã lỗi đọc được.
        RuleFor(x => x)
            .Must(x => (x.KhoaHocId is null) != (x.SanPhamId is null))
            .WithErrorCode("PHAI_CHON_DUNG_MOT_MAT_HANG")
            .OverridePropertyName(nameof(LuuDangKyCommand.KhoaHocId));
        RuleFor(x => x.SoTien).GreaterThanOrEqualTo(0).WithErrorCode("SO_TIEN_KHONG_HOP_LE");
        // Tỷ giá 0 làm doanh thu quy đổi thành 0 một cách âm thầm — tệ hơn báo lỗi.
        RuleFor(x => x.TyGiaVeVnd).GreaterThan(0).WithErrorCode("TY_GIA_KHONG_HOP_LE");
        RuleFor(x => x.GhiChu).MaximumLength(1000);
        RuleFor(x => x.GhiChuThu).MaximumLength(500);
        RuleFor(x => x.SoTienDaDong).GreaterThanOrEqualTo(0).WithErrorCode("SO_TIEN_KHONG_HOP_LE");
        RuleFor(x => x.SoTienDaDong)
            // Sửa đơn thì trường này bị bỏ qua.
            .Must((x, so) => so is null || so <= x.SoTien)
            .WithErrorCode("THU_VUOT_CAM_KET");
        // Ngày mặc định (01/01/0001) đi vào cột ngày là bẫy đã gặp thật với sinh lịch
        // (08/09/2026): PostgreSQL lưu -infinity, UI hiện "1/1/1", không lỗi nào ở giữa.
        RuleFor(x => x.NgayDangKy)
            .GreaterThan(new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero))
            .WithErrorCode("NGAY_KHONG_HOP_LE");
    }
}

public class LuuDangKyHandler(IAppDbContext db, ICurrentUser currentUser)
    : IRequestHandler<LuuDangKyCommand, Guid>
{
    public async Task<Guid> Handle(LuuDangKyCommand request, CancellationToken ct)
    {
        // Kiểm TỒN TẠI cả hai khoá ngoại: Global Query Filter lo cách ly tenant, nhưng id của
        // tenant khác sẽ lọt qua filter thành "không tìm thấy" và nổ ở FK nếu không kiểm.
        var khach = await db.KhachHangs.FirstOrDefaultAsync(k => k.Id == request.KhachHangId, ct)
                    ?? throw new AppException("KHACH_HANG_KHONG_HOP_LE");

        // Giá niêm yết + đơn vị tiền lấy từ mặt hàng tương ứng.
        decimal giaNiemYet;
        if (request.KhoaHocId is { } khoaId)
        {
            var khoa = await db.KhoaHocs.FirstOrDefaultAsync(k => k.Id == khoaId, ct)
                       ?? throw new AppException("KHOA_HOC_KHONG_HOP_LE");
            giaNiemYet = khoa.GiaTien;
        }
        else
        {
            var sp = await db.SanPhams.FirstOrDefaultAsync(x => x.Id == request.SanPhamId, ct)
                     ?? throw new AppException("SAN_PHAM_KHONG_HOP_LE");
            // Giá gốc của cả DÒNG = đơn giá × số lượng, để mọi phép cộng doanh thu không phải
            // nhân thêm, và người bán sửa được tổng khi giảm giá theo lô.
            giaNiemYet = sp.GiaTien * request.SoLuong;
        }

        Domain.Entities.DangKyKhoaHoc dk;
        var taoMoi = request.Id is null;
        if (request.Id is { } id)
        {
            dk = await db.DangKyKhoaHocs.FirstOrDefaultAsync(d => d.Id == id, ct)
                 ?? throw new KhongTimThayException($"DangKyKhoaHoc {id}");
        }
        else
        {
            dk = new Domain.Entities.DangKyKhoaHoc
            {
                // CHỤP giá niêm yết, chỉ khi TẠO MỚI. Sửa đơn cũ không được lấy giá hôm nay —
                // trung tâm tăng giá thì % giảm giá của đơn tháng trước sẽ sai.
                GiaGoc = giaNiemYet
            };
            db.DangKyKhoaHocs.Add(dk);
        }

        dk.KhachHangId = khach.Id;
        dk.KhoaHocId = request.KhoaHocId;
        dk.SanPhamId = request.SanPhamId;
        dk.SoLuong = request.KhoaHocId is not null ? 1 : request.SoLuong;
        dk.SoTien = request.SoTien;
        dk.DonViTien = request.DonViTien;
        // VND thì tỷ giá luôn là 1 — không để người dùng nhập sai thành 25000 rồi doanh thu
        // phồng lên 25000 lần.
        dk.TyGiaVeVnd = request.DonViTien == DonViTien.VND ? 1m : request.TyGiaVeVnd;
        dk.NgayDangKy = request.NgayDangKy;
        dk.PhuongThuc = request.PhuongThuc;
        dk.GhiChu = string.IsNullOrWhiteSpace(request.GhiChu) ? null : request.GhiChu.Trim();

        /*
          Lần thu GỐC — chỉ khi TẠO MỚI. Lệnh sửa cũng đi qua đây, và sửa một đơn đã có 3 lần
          thu mà thêm lần thứ 4 thì vừa sai số liệu vừa phá dữ liệu người dùng đã nhập
          (quy tắc #1). Số 0 thì không ghi dòng nào.
        */
        var daDong = request.SoTienDaDong ?? (request.DaThuDu ? request.SoTien : 0);
        if (taoMoi && daDong > 0)
        {
            db.ThuTienDangKys.Add(new Domain.Entities.ThuTienDangKy
            {
                DangKy = dk,
                SoTien = daDong,
                NgayThu = request.NgayDangKy,
                PhuongThuc = request.PhuongThuc,
                GhiChu = string.IsNullOrWhiteSpace(request.GhiChuThu) ? null : request.GhiChuThu.Trim(),
                XacNhanDuTien = request.XacNhanDuTien,
                NguoiThuId = currentUser.UserId
            });
        }

        await db.SaveChangesAsync(ct);
        return dk.Id;
    }
}

/// <summary>
/// Sửa **riêng số cam kết** của một đơn, từ tab Lịch sử đơn hàng.
///
/// Tách khỏi <see cref="LuuDangKyCommand"/> vì lệnh đó ghi đè cả mặt hàng, ngày, phương thức,
/// ghi chú — tab này không có đủ các trường ấy để gửi lại (quy tắc #1).
///
/// Trạng thái "đã đóng đủ / còn thiếu" tính động từ số này nên tự đổi theo.
/// </summary>
public record SuaCamKetCommand(Guid Id, decimal SoTien) : IRequest;

public class SuaCamKetValidator : AbstractValidator<SuaCamKetCommand>
{
    public SuaCamKetValidator()
    {
        RuleFor(x => x.SoTien).GreaterThanOrEqualTo(0).WithErrorCode("SO_TIEN_KHONG_HOP_LE");
    }
}

public class SuaCamKetHandler(IAppDbContext db) : IRequestHandler<SuaCamKetCommand>
{
    public async Task Handle(SuaCamKetCommand request, CancellationToken ct)
    {
        var dk = await db.DangKyKhoaHocs.FirstOrDefaultAsync(d => d.Id == request.Id, ct)
                 ?? throw new KhongTimThayException($"DangKyKhoaHoc {request.Id}");

        // Cam kết thấp hơn tiền đã nhận làm "còn thiếu" âm — cùng chốt với lệnh ghi thu.
        var daThu = await db.ThuTienDangKys
            .Where(t => t.DangKyId == dk.Id)
            .SumAsync(t => t.SoTien, ct);
        if (daThu > request.SoTien)
            throw new AppException("THU_VUOT_CAM_KET");

        dk.SoTien = request.SoTien;
        await db.SaveChangesAsync(ct);
    }
}

public record XoaDangKyCommand(Guid Id) : IRequest;

public class XoaDangKyHandler(IAppDbContext db) : IRequestHandler<XoaDangKyCommand>
{
    public async Task Handle(XoaDangKyCommand request, CancellationToken ct)
    {
        var dk = await db.DangKyKhoaHocs.FirstOrDefaultAsync(d => d.Id == request.Id, ct)
                 ?? throw new KhongTimThayException($"DangKyKhoaHoc {request.Id}");

        /*
          Còn lần thu ⇒ CHẶN, và nói rõ phải làm gì (11/10/2026).

          FK `THU_TIEN_DANG_KY → DANG_KY_KHOA_HOC` là `Restrict` CÓ CHỦ Ý: dữ liệu tiền không
          được biến mất theo đơn. Nhưng handler này không kiểm gì cả, nên lệnh xoá rơi thẳng
          xuống DB và nổ `23503` — client nhận 500 `LOI_HE_THONG`, người dùng không hiểu vì
          sao và cũng không biết là phải xoá các lần thu trước.

          Trên dữ liệu thật: 1029/1056 đơn có lần thu, tức gần như MỌI lệnh xoá đều 500.

          KHÔNG đổi sang Cascade: xoá một đơn mà cuốn theo sổ thu tiền là mất dấu vết tiền đã
          nhận — đúng thứ `Restrict` dựng ra để chặn.

          Cùng khuôn với `XoaKhoaHocHandler`, nơi đã xử lý đúng bẫy này từ trước.
        */
        if (await db.ThuTienDangKys.AnyAsync(t => t.DangKyId == dk.Id, ct))
            throw new AppException("DON_HANG_DA_CO_LAN_THU");

        // FK thứ HAI cũng Restrict: yêu cầu xếp lớp là vết bàn giao CRM → LMS. Không kiểm thì
        // đơn đã gửi sang đào tạo cũng nổ 500 y hệt, chỉ là hiếm gặp hơn nên lâu mới lộ.
        if (await db.YeuCauXepLops.AnyAsync(y => y.DangKyId == dk.Id, ct))
            throw new AppException("DON_HANG_DA_GUI_XEP_LOP");

        db.DangKyKhoaHocs.Remove(dk);
        await db.SaveChangesAsync(ct);
    }
}
