using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GiapTech.LangCenter.Domain.Common;

namespace GiapTech.LangCenter.API.IntegrationTests;

/// <summary>
/// CRM — khách hàng (FR-17) · doanh thu (FR-18) · khoá học (FR-19).
///
/// Trọng tâm là **tiền**: snapshot giá gốc, tỷ giá chụp tại thời điểm, % tính động. Sai một
/// trong ba thì báo cáo doanh thu quá khứ tự đổi số — thứ kế toán không bao giờ chấp nhận.
/// </summary>
public class CrmTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<HttpClient> Client(string user = "manager", string mk = "manager123456")
    {
        var c = factory.CreateClient();
        var res = await c.PostAsJsonAsync("/api/v1/auth/dang-nhap",
            new { MaTrungTam = factory.MaTrungTamA, Username = user, MatKhau = mk });
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        return client;
    }

    private static async Task<Guid> TaoKhoa(
        HttpClient c, string ten, decimal gia, string donVi = "VND", int soBuoi = 40)
    {
        var res = await c.PostAsJsonAsync("/api/v1/khoa-hoc", new
        {
            Ten = ten, GhiChu = "test", GiaTien = gia, DonViTien = donVi, SoBuoi = soBuoi
        });
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Guid>();
    }

    private static async Task<Guid> TaoKhach(HttpClient c, string hoTen, string? sdt = null)
    {
        var res = await c.PostAsJsonAsync("/api/v1/khach-hang", new
        {
            HoTen = hoTen, SoDienThoai = sdt, LinkFacebook = "https://fb.com/x",
            GhiChu = "quan tâm IELTS"
        });
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Guid>();
    }

    private static async Task<Guid> TaoDangKy(
        HttpClient c, Guid khach, Guid khoa, decimal soTien,
        string donVi = "VND", decimal tyGia = 1m)
    {
        var res = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SoTien = soTien,
            DonViTien = donVi, TyGiaVeVnd = tyGia,
            NgayDangKy = new DateTimeOffset(2026, 9, 8, 10, 0, 0, TimeSpan.Zero)
        });
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Guid>();
    }

    // ---------- Lần thu gốc khi tạo đơn ở màn Doanh thu (10/10/2026) ----------

    /// <summary>
    /// Tích "đã nhận đủ tiền" khi tạo đơn ở màn Doanh thu ⇒ đơn có **lần thu gốc**.
    ///
    /// Chủ sản phẩm báo 10/10/2026: mở lịch sử một đơn đã mua thì không thấy lần thanh toán
    /// đầu tiên. Nguyên nhân: `LuuDangKyCommand` không có cờ này, nên MỌI đơn tạo ở màn Doanh
    /// thu đều "chưa thu" dù tiền đã nhận — và nằm mãi trong danh sách công nợ.
    /// `MuaHangCommand` (màn Chi tiết khách hàng) đã có cờ này từ đầu; hai đường tạo đơn hành
    /// xử khác nhau là lý do lỗi tồn tại lâu mà không ai thấy.
    /// </summary>
    [Fact]
    public async Task Tao_don_tich_da_thu_du_thi_co_lan_thu_goc()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Có Lần Thu Gốc");
        var khoa = await TaoKhoa(c, "Khoá có lần thu gốc", 10_000_000m);

        var res = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SoTien = 10_000_000m,
            DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayDangKy = new DateTimeOffset(2026, 10, 10, 9, 0, 0, TimeSpan.Zero),
            DaThuDu = true
        });
        res.EnsureSuccessStatusCode();

        var don = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();

        var lanThu = don.GetProperty("cacLanThu").EnumerateArray().ToList();
        Assert.Single(lanThu);
        Assert.Equal(10_000_000m, lanThu[0].GetProperty("soTien").GetDecimal());

        // Và đơn hết nợ — đây là hệ quả người dùng thấy: không còn bị nhắc đòi tiền.
        Assert.Equal(10_000_000m, don.GetProperty("daThu").GetDecimal());
        Assert.Equal(0m, don.GetProperty("conThieu").GetDecimal());
    }

    /// <summary>
    /// **Không** tích ⇒ không có lần thu nào. Đây là ca "khách đóng nhiều đợt", ghi từng đợt
    /// riêng sau — hành vi cũ phải giữ nguyên.
    /// </summary>
    [Fact]
    public async Task Tao_don_khong_tich_thi_khong_co_lan_thu()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Chưa Thu Đồng Nào");
        var khoa = await TaoKhoa(c, "Khoá chưa thu đồng nào", 8_000_000m);
        await TaoDangKy(c, khach, khoa, 8_000_000m);

        var don = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();

        Assert.Empty(don.GetProperty("cacLanThu").EnumerateArray());
        Assert.Equal(8_000_000m, don.GetProperty("conThieu").GetDecimal());
    }

    /// <summary>
    /// **SỬA đơn KHÔNG được đẻ thêm lần thu** — kể cả khi client gửi `DaThuDu = true`.
    ///
    /// Quy tắc #1: các lần thu đã có là dữ liệu người dùng nhập tay. Sửa tổng tiền đơn mà
    /// thêm một lần thu bằng cả tổng thì vừa sai số liệu vừa phá lịch sử thanh toán.
    /// </summary>
    [Fact]
    public async Task Sua_don_khong_tao_them_lan_thu()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Sửa Đơn");
        var khoa = await TaoKhoa(c, "Khoá sửa đơn", 5_000_000m);

        var tao = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SoTien = 5_000_000m,
            DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayDangKy = new DateTimeOffset(2026, 10, 10, 9, 0, 0, TimeSpan.Zero),
            DaThuDu = true
        });
        tao.EnsureSuccessStatusCode();
        var donId = await tao.Content.ReadFromJsonAsync<Guid>();

        var sua = await c.PutAsJsonAsync($"/api/v1/doanh-thu/{donId}", new
        {
            Id = donId,
            KhachHangId = khach, KhoaHocId = khoa, SoTien = 6_000_000m,
            DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayDangKy = new DateTimeOffset(2026, 10, 10, 9, 0, 0, TimeSpan.Zero),
            DaThuDu = true
        });
        sua.EnsureSuccessStatusCode();

        var don = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();

        // VẪN đúng MỘT lần thu, giá trị gốc không đổi.
        var lanThu = don.GetProperty("cacLanThu").EnumerateArray().ToList();
        Assert.Single(lanThu);
        Assert.Equal(5_000_000m, lanThu[0].GetProperty("soTien").GetDecimal());
    }

    // ---------- Khối thanh toán khi ghi đơn (25/12/2026) ----------

    /// <summary>
    /// Khách đóng một phần ngay khi ghi đơn ⇒ đơn còn thiếu đúng phần còn lại, ở **cả hai**
    /// đường tạo đơn. Đóng vượt giá chốt thì không tạo gì cả.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Ghi_don_dong_mot_phan_thi_con_thieu_phan_con_lai(bool tuManKhachHang)
    {
        var c = await Client();
        var khach = await TaoKhach(c, $"Khách Đóng Một Phần {tuManKhachHang}");
        var khoa = await TaoKhoa(c, $"Khoá đóng một phần {tuManKhachHang}", 20_000_000m);
        var ngay = new DateTimeOffset(2026, 12, 25, 0, 0, 0, TimeSpan.Zero);

        Task<HttpResponseMessage> Ghi(decimal daDong) => tuManKhachHang
            ? c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/mua-hang", new
            {
                KhachHangId = khach, KhoaHocId = khoa, SoLuong = 1, SoTien = 20_000_000m,
                DonViTien = "VND", TyGiaVeVnd = 1m, NgayMua = ngay, PhuongThuc = "TienMat",
                HinhThucChamSoc = "GapTrucTiep", SoTienDaDong = daDong, GhiChuThu = "đợt 1"
            })
            : c.PostAsJsonAsync("/api/v1/doanh-thu", new
            {
                KhachHangId = khach, KhoaHocId = khoa, SoTien = 20_000_000m, DonViTien = "VND",
                TyGiaVeVnd = 1m, NgayDangKy = ngay, PhuongThuc = "TienMat",
                SoTienDaDong = daDong, GhiChuThu = "đợt 1"
            });

        var vuot = await Ghi(21_000_000m);
        Assert.Contains("THU_VUOT_CAM_KET", await vuot.Content.ReadAsStringAsync());

        (await Ghi(8_000_000m)).EnsureSuccessStatusCode();

        var don = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();
        Assert.Equal(12_000_000m, don.GetProperty("conThieu").GetDecimal());
        Assert.False(don.GetProperty("daXacNhanDuTien").GetBoolean());
        var thu = Assert.Single(don.GetProperty("cacLanThu").EnumerateArray().ToList());
        Assert.Equal(8_000_000m, thu.GetProperty("soTien").GetDecimal());
        Assert.Equal("đợt 1", thu.GetProperty("ghiChu").GetString());
    }

    // ---------- Sửa số cam kết ở tab Lịch sử đơn hàng (24/12/2026) ----------

    /// <summary>
    /// Sửa cam kết ⇒ còn thiếu tự tính lại, các trường khác của đơn và sổ thu giữ nguyên
    /// (quy tắc #1). Hạ xuống dưới số đã thu thì bị chặn.
    /// </summary>
    [Fact]
    public async Task Sua_cam_ket_doi_con_thieu_va_giu_nguyen_truong_khac()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Sửa Cam Kết");
        var khoa = await TaoKhoa(c, "Khoá sửa cam kết", 20_000_000m);

        var tao = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SoTien = 10_000_000m,
            DonViTien = "VND", TyGiaVeVnd = 1m, GhiChu = "ghi chú gốc",
            NgayDangKy = new DateTimeOffset(2026, 10, 10, 9, 0, 0, TimeSpan.Zero),
            DaThuDu = true
        });
        tao.EnsureSuccessStatusCode();
        var donId = await tao.Content.ReadFromJsonAsync<Guid>();

        var sua = await c.PutAsJsonAsync($"/api/v1/doanh-thu/{donId}/cam-ket",
            new { Id = donId, SoTien = 20_000_000m });
        sua.EnsureSuccessStatusCode();

        var thap = await c.PutAsJsonAsync($"/api/v1/doanh-thu/{donId}/cam-ket",
            new { Id = donId, SoTien = 9_000_000m });
        Assert.False(thap.IsSuccessStatusCode);
        Assert.Contains("THU_VUOT_CAM_KET", await thap.Content.ReadAsStringAsync());

        var don = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();
        Assert.Equal(20_000_000m, don.GetProperty("soTien").GetDecimal());
        Assert.Equal(10_000_000m, don.GetProperty("conThieu").GetDecimal());
        Assert.Equal("ghi chú gốc", don.GetProperty("ghiChu").GetString());
        Assert.Equal(20_000_000m, don.GetProperty("giaGoc").GetDecimal());
        Assert.Single(don.GetProperty("cacLanThu").EnumerateArray());
    }

    // ---------- Cột "đã thu" và "phụ trách" ở màn Doanh thu (10/10/2026) ----------

    /// <summary>
    /// Bổ sung một lần thu ⇒ **`DaThu` của đơn và tổng hợp đổi theo**.
    ///
    /// Chủ sản phẩm báo 10/10/2026: "bổ sung thanh toán thì chưa ghi nhận ở module Doanh thu".
    /// Doanh thu vẫn tính trên CAM KẾT (`SoTien`) — đó là chủ ý, xem `docs/06-nghiep-vu/crm.md`
    /// — nhưng màn này trước đó **không hiện số đã thu ở đâu cả**, nên thêm tiền xong quay lại
    /// không thấy gì đổi và người dùng tưởng hệ thống không ghi nhận.
    /// </summary>
    [Fact]
    public async Task Bo_sung_thanh_toan_thi_da_thu_o_man_doanh_thu_doi_theo()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Theo Dõi Đã Thu");
        var khoa = await TaoKhoa(c, "Khoá theo dõi đã thu", 10_000_000m);
        var don = await TaoDangKy(c, khach, khoa, 10_000_000m);

        // Chưa thu đồng nào.
        var truoc = (await c.GetFromJsonAsync<JsonElement>(
            $"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();
        Assert.Equal(0m, truoc.GetProperty("daThu").GetDecimal());

        // Bổ sung 4 triệu.
        var thu = await c.PostAsJsonAsync($"/api/v1/doanh-thu/{don}/thu-tien", new
        {
            DangKyId = don, SoTien = 4_000_000m,
            NgayThu = new DateTimeOffset(2026, 10, 10, 9, 0, 0, TimeSpan.Zero),
            PhuongThuc = "ChuyenKhoan"
        });
        thu.EnsureSuccessStatusCode();

        var sau = (await c.GetFromJsonAsync<JsonElement>(
            $"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();
        Assert.Equal(4_000_000m, sau.GetProperty("daThu").GetDecimal());

        // Cam kết KHÔNG đổi — doanh thu tính trên cam kết, đây là chiều ngược của test.
        Assert.Equal(10_000_000m, sau.GetProperty("soTien").GetDecimal());

        // Ô tổng hợp cũng đổi, nếu không thì con số to nhất trên màn vẫn đứng im.
        var th = await c.GetFromJsonAsync<JsonElement>(
            $"/api/v1/doanh-thu/tong-hop?khachHangId={khach}");
        Assert.Equal(4_000_000m, th.GetProperty("daThuVnd").GetDecimal());
        Assert.Equal(10_000_000m, th.GetProperty("tongVnd").GetDecimal());
    }

    /// <summary>
    /// Cột "phụ trách" = **người mang khách về**, kèm đội nhóm — ở cả màn Doanh thu lẫn
    /// màn Khách hàng.
    ///
    /// Cùng mốc với bộ lọc `PhongBanId`/`NhanVienId` đã có. Lấy theo người NHẬP ĐƠN sẽ làm
    /// cột hiện một tên còn bộ lọc ngay cạnh lọc theo tên khác.
    /// </summary>
    [Fact]
    public async Task Cot_phu_trach_lay_theo_nguoi_mang_khach_ve()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Có Người Phụ Trách");
        var khoa = await TaoKhoa(c, "Khoá có người phụ trách", 5_000_000m);
        await TaoDangKy(c, khach, khoa, 5_000_000m);

        var don = (await c.GetFromJsonAsync<JsonElement>(
            $"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();

        // `manager` là người gọi API nên cũng là người mang khách về.
        Assert.False(string.IsNullOrWhiteSpace(
            don.GetProperty("tenNguoiPhuTrach").GetString()));

        var kh = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/khach-hang?soDong=200"))
            .GetProperty("duLieu").EnumerateArray()
            .Single(x => x.GetProperty("id").GetGuid() == khach);

        // Hai màn phải ra CÙNG một người — lệch nhau thì người dùng không biết tin màn nào.
        Assert.Equal(
            don.GetProperty("tenNguoiPhuTrach").GetString(),
            kh.GetProperty("tenNguoiPhuTrach").GetString());
    }

    // ---------- Xoá đơn hàng (11/10/2026) ----------

    /// <summary>
    /// Đơn **đã có lần thu** ⇒ chặn bằng mã lỗi đọc được, KHÔNG để nổ 500.
    ///
    /// Chủ sản phẩm báo 11/10/2026 "xoá doanh thu đang gặp lỗi". Nguyên nhân: FK
    /// `THU_TIEN_DANG_KY → DANG_KY_KHOA_HOC` là `Restrict` có chủ ý (tiền không biến mất theo
    /// đơn), nhưng handler không kiểm gì nên lệnh rơi xuống DB và nổ `23503` — client nhận
    /// 500 `LOI_HE_THONG`, người dùng không biết phải làm gì.
    ///
    /// Trên dữ liệu thật: 1029/1056 đơn có lần thu, tức gần như MỌI lệnh xoá đều 500.
    /// </summary>
    [Fact]
    public async Task Xoa_don_da_co_lan_thu_thi_bao_loi_ro_rang()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Đơn Có Lần Thu");
        var khoa = await TaoKhoa(c, "Khoá đơn có lần thu", 4_000_000m);

        var tao = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SoTien = 4_000_000m,
            DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayDangKy = new DateTimeOffset(2026, 10, 11, 9, 0, 0, TimeSpan.Zero),
            DaThuDu = true
        });
        tao.EnsureSuccessStatusCode();
        var donId = await tao.Content.ReadFromJsonAsync<Guid>();

        var xoa = await c.DeleteAsync($"/api/v1/doanh-thu/{donId}");

        // 400 kèm mã lỗi, KHÔNG phải 500.
        Assert.Equal(HttpStatusCode.BadRequest, xoa.StatusCode);
        Assert.Contains("DON_HANG_DA_CO_LAN_THU", await xoa.Content.ReadAsStringAsync());

        // Và đơn VẪN CÒN — lệnh bị chặn thì không được xoá nửa vời.
        var ds = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().ToList();
        Assert.Single(ds);
    }

    /// <summary>
    /// Đơn **chưa thu đồng nào** ⇒ xoá được bình thường.
    ///
    /// Chiều ngược của test trên: chặn quá tay thì người dùng không xoá nổi đơn nhập nhầm.
    /// </summary>
    [Fact]
    public async Task Xoa_don_chua_thu_thi_van_xoa_duoc()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách Đơn Chưa Thu");
        var khoa = await TaoKhoa(c, "Khoá đơn chưa thu", 3_000_000m);
        var donId = await TaoDangKy(c, khach, khoa, 3_000_000m);

        var xoa = await c.DeleteAsync($"/api/v1/doanh-thu/{donId}");
        xoa.EnsureSuccessStatusCode();

        var ds = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().ToList();
        Assert.Empty(ds);
    }

    // ---------- Lọc theo ngôn ngữ (11/10/2026) ----------

    /// <summary>
    /// Lọc doanh thu và khách hàng theo **ngôn ngữ của mặt hàng**.
    ///
    /// Ngôn ngữ nằm ở khoá học / sản phẩm, không ở đơn — nên bộ lọc phải đi qua một cấp nữa.
    /// Canh cả hai chiều: đơn thuộc ngôn ngữ được lọc thì PHẢI ra, đơn của khoá chưa gắn
    /// ngôn ngữ thì KHÔNG được lọt vào (lọc "tiếng Đức" không nên trả về thứ chưa ai phân loại).
    /// </summary>
    [Fact]
    public async Task Loc_doanh_thu_va_khach_theo_ngon_ngu()
    {
        var c = await Client();

        var nn = await c.PostAsJsonAsync("/api/v1/ngon-ngu",
            new { Ten = "Tiếng Đức lọc", ThuTu = 1 });
        nn.EnsureSuccessStatusCode();
        var nnId = await nn.Content.ReadFromJsonAsync<Guid>();

        // Khoá CÓ gắn ngôn ngữ + khách mua nó.
        var khoaCo = await c.PostAsJsonAsync("/api/v1/khoa-hoc", new
        {
            Ten = "Khoá tiếng Đức", GiaTien = 9_000_000m, DonViTien = "VND",
            SoBuoi = 30, DangBan = true, NgonNguId = nnId
        });
        khoaCo.EnsureSuccessStatusCode();
        var khoaCoId = await khoaCo.Content.ReadFromJsonAsync<Guid>();
        var khachCo = await TaoKhach(c, "Khách Học Đức");
        await TaoDangKy(c, khachCo, khoaCoId, 9_000_000m);

        // Khoá CHƯA gắn ngôn ngữ + khách mua nó — phải nằm ngoài bộ lọc.
        var khoaKhong = await TaoKhoa(c, "Khoá chưa gắn ngôn ngữ", 5_000_000m);
        var khachKhong = await TaoKhach(c, "Khách Khoá Chưa Gắn");
        await TaoDangKy(c, khachKhong, khoaKhong, 5_000_000m);

        var don = (await c.GetFromJsonAsync<JsonElement>(
                $"/api/v1/doanh-thu?ngonNguId={nnId}&soDong=100"))
            .GetProperty("duLieu").EnumerateArray().ToList();

        Assert.Single(don);
        Assert.Equal("Khoá tiếng Đức", don[0].GetProperty("tenMatHang").GetString());

        var khach = (await c.GetFromJsonAsync<JsonElement>(
                $"/api/v1/khach-hang?ngonNguId={nnId}&soDong=200"))
            .GetProperty("duLieu").EnumerateArray().ToList();

        Assert.Single(khach);
        Assert.Equal("Khách Học Đức", khach[0].GetProperty("hoTen").GetString());
    }

    /// <summary>
    /// Xoá ngôn ngữ **đang được khoá học dùng** ⇒ chặn kèm mã lỗi.
    ///
    /// FK là `SetNull` nên xoá sẽ KHÔNG nổ ở tầng DB — nó âm thầm gỡ nhãn của mọi khoá đang
    /// gắn. Không có lỗi nào, chỉ là hôm sau bộ lọc trống và không ai biết vì sao.
    /// </summary>
    [Fact]
    public async Task Xoa_ngon_ngu_dang_duoc_dung_thi_bi_chan()
    {
        var c = await Client();

        var nn = await c.PostAsJsonAsync("/api/v1/ngon-ngu",
            new { Ten = "Tiếng Nhật chặn xoá", ThuTu = 2 });
        nn.EnsureSuccessStatusCode();
        var nnId = await nn.Content.ReadFromJsonAsync<Guid>();

        var khoa = await c.PostAsJsonAsync("/api/v1/khoa-hoc", new
        {
            Ten = "Khoá tiếng Nhật", GiaTien = 7_000_000m, DonViTien = "VND",
            SoBuoi = 20, DangBan = true, NgonNguId = nnId
        });
        khoa.EnsureSuccessStatusCode();

        var xoa = await c.DeleteAsync($"/api/v1/ngon-ngu/{nnId}");
        Assert.Equal(HttpStatusCode.BadRequest, xoa.StatusCode);
        Assert.Contains("NGON_NGU_DANG_DUOC_DUNG", await xoa.Content.ReadAsStringAsync());

        // Và khoá học VẪN giữ nhãn — lệnh bị chặn thì không được gỡ nửa vời.
        var ds = (await c.GetFromJsonAsync<JsonElement>("/api/v1/khoa-hoc?soDong=100"))
            .GetProperty("duLieu").EnumerateArray()
            .Single(k => k.GetProperty("ten").GetString() == "Khoá tiếng Nhật");
        Assert.Equal("Tiếng Nhật chặn xoá", ds.GetProperty("tenNgonNgu").GetString());
    }

    // ---------- FR-19 Khoá học ----------

    [Fact]
    public async Task Khong_tao_duoc_hai_khoa_trung_ten()
    {
        var c = await Client();
        await TaoKhoa(c, "IELTS trùng tên", 12_000_000m);

        var res = await c.PostAsJsonAsync("/api/v1/khoa-hoc", new
        {
            Ten = "IELTS trùng tên", GiaTien = 9_000_000m, DonViTien = "VND", SoBuoi = 30
        });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal("KHOA_HOC_TRUNG_TEN",
            (await res.Content.ReadFromJsonAsync<JsonElement>())
                .GetProperty("errorCode").GetString());
    }

    /// <summary>
    /// Xoá khoá đã bán bị chặn bằng MÃ LỖI, không phải 500.
    ///
    /// FK là Restrict; thiếu kiểm ở handler thì nổ ở tầng DB và người dùng không biết rằng việc
    /// cần làm là **ngừng bán** thay vì xoá. Đúng bẫy đã gặp với xoá buổi học có nhận xét.
    /// </summary>
    [Fact]
    public async Task Khong_xoa_duoc_khoa_da_co_dang_ky()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá đã bán", 5_000_000m);
        var khach = await TaoKhach(c, "Khách mua khoá đã bán");
        await TaoDangKy(c, khach, khoa, 5_000_000m);

        var res = await c.DeleteAsync($"/api/v1/khoa-hoc/{khoa}");

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal("KHOA_HOC_DA_CO_DANG_KY",
            (await res.Content.ReadFromJsonAsync<JsonElement>())
                .GetProperty("errorCode").GetString());
    }

    // ---------- FR-17 Khách hàng ----------

    /// <summary>
    /// `UNIQUE(tenant_id, so_dien_thoai)` chặn hai người bán nhập cùng một khách — nhưng
    /// **không** chặn nhiều khách CÙNG KHÔNG có số điện thoại (partial index).
    /// </summary>
    [Fact]
    public async Task Chan_trung_so_dien_thoai_nhung_cho_phep_nhieu_khach_khong_co_so()
    {
        var c = await Client();
        await TaoKhach(c, "Khách A", "0901234567");

        var res = await c.PostAsJsonAsync("/api/v1/khach-hang",
            new { HoTen = "Khách B", SoDienThoai = "0901234567" });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal("KHACH_HANG_TRUNG_SO_DIEN_THOAI",
            (await res.Content.ReadFromJsonAsync<JsonElement>())
                .GetProperty("errorCode").GetString());

        // Hai khách chỉ để lại Facebook, không có số — phải cho qua cả hai.
        await TaoKhach(c, "Khách chỉ có FB 1");
        await TaoKhach(c, "Khách chỉ có FB 2");
    }

    /// <summary>Quy tắc #1: sửa một trường không làm mất trường khác.</summary>
    [Fact]
    public async Task Sua_ho_ten_khach_khong_lam_mat_link_fb_va_ghi_chu()
    {
        var c = await Client();
        var id = await TaoKhach(c, "Khách giữ dữ liệu", "0911111111");

        (await c.PutAsJsonAsync($"/api/v1/khach-hang/{id}", new
        {
            Id = id, HoTen = "Khách ĐÃ ĐỔI TÊN", SoDienThoai = "0911111111",
            LinkFacebook = "https://fb.com/x", GhiChu = "quan tâm IELTS"
        })).EnsureSuccessStatusCode();

        var kh = (await c.GetFromJsonAsync<JsonElement>("/api/v1/khach-hang?soDong=200"))
            .GetProperty("duLieu").EnumerateArray()
            .Single(x => x.GetProperty("id").GetGuid() == id);

        Assert.Equal("Khách ĐÃ ĐỔI TÊN", kh.GetProperty("hoTen").GetString());
        Assert.Equal("https://fb.com/x", kh.GetProperty("linkFacebook").GetString());
        Assert.Equal("quan tâm IELTS", kh.GetProperty("ghiChu").GetString());
    }

    /// <summary>
    /// "Ai mua hàng thì chuyển qua doanh thu" = khách có đăng ký mới xuất hiện ở màn Doanh thu.
    /// Đây là định nghĩa nghiệp vụ, không phải một nút bấm.
    /// </summary>
    [Fact]
    public async Task Khach_chua_mua_khong_xuat_hien_o_doanh_thu()
    {
        var c = await Client();
        var chuaMua = await TaoKhach(c, "Khách CHƯA mua");
        var daMua = await TaoKhach(c, "Khách ĐÃ mua");
        var khoa = await TaoKhoa(c, "Khoá lọc đã mua", 3_000_000m);
        await TaoDangKy(c, daMua, khoa, 3_000_000m);

        var dt = await c.GetFromJsonAsync<JsonElement>("/api/v1/doanh-thu?soDong=200");
        var tenTrongDoanhThu = dt.GetProperty("duLieu").EnumerateArray()
            .Select(x => x.GetProperty("tenKhachHang").GetString()).ToList();

        Assert.Contains("Khách ĐÃ mua", tenTrongDoanhThu);
        Assert.DoesNotContain("Khách CHƯA mua", tenTrongDoanhThu);

        // Bộ lọc daMua ở màn Khách hàng cũng phải phân biệt đúng.
        var chua = await c.GetFromJsonAsync<JsonElement>("/api/v1/khach-hang?daMua=false&soDong=200");
        Assert.Contains(chuaMua,
            chua.GetProperty("duLieu").EnumerateArray().Select(x => x.GetProperty("id").GetGuid()));
        Assert.DoesNotContain(daMua,
            chua.GetProperty("duLieu").EnumerateArray().Select(x => x.GetProperty("id").GetGuid()));
    }

    // ---------- FR-18 Doanh thu: TIỀN ----------

    /// <summary>
    /// **Giá gốc là SNAPSHOT.** Trung tâm tăng giá khoá thì đơn hàng cũ không được đổi theo —
    /// nếu đổi thì % giảm giá của đơn tháng trước sai, và báo cáo quá khứ tự viết lại.
    /// </summary>
    [Fact]
    public async Task Tang_gia_khoa_khong_lam_doi_don_hang_cu()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá sẽ tăng giá", 10_000_000m);
        var khach = await TaoKhach(c, "Khách mua giá cũ");
        await TaoDangKy(c, khach, khoa, 8_000_000m);   // giảm 20%

        // Trung tâm tăng giá niêm yết lên 20tr.
        (await c.PutAsJsonAsync($"/api/v1/khoa-hoc/{khoa}", new
        {
            Id = khoa, Ten = "Khoá sẽ tăng giá", GiaTien = 20_000_000m,
            DonViTien = "VND", SoBuoi = 40
        })).EnsureSuccessStatusCode();

        var d = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();

        Assert.Equal(10_000_000m, d.GetProperty("giaGoc").GetDecimal());
        Assert.Equal(80m, d.GetProperty("phanTramTrenGiaGoc").GetDecimal());
    }

    /// <summary>
    /// Tỷ giá **chụp tại thời điểm**: đơn EUR quy ra VND bằng tỷ giá đã lưu, không tra động.
    /// Doanh thu tháng trước xem hôm nay và tuần sau phải ra cùng một số.
    /// </summary>
    [Fact]
    public async Task Quy_doi_tien_dung_ty_gia_da_chup()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá bán EUR", 1_200m, "EUR");
        var khach = await TaoKhach(c, "Khách châu Âu");
        await TaoDangKy(c, khach, khoa, 1_200m, "EUR", 27_500m);

        var d = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();

        Assert.Equal("EUR", d.GetProperty("donViTien").GetString());
        Assert.Equal(33_000_000m, d.GetProperty("quyDoiVnd").GetDecimal());
    }

    /// <summary>Đơn vị VND thì tỷ giá LUÔN là 1, kể cả khi client gửi số khác.</summary>
    [Fact]
    public async Task Vnd_thi_ty_gia_luon_bang_mot()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá VND tỷ giá", 5_000_000m);
        var khach = await TaoKhach(c, "Khách VND tỷ giá");

        // Client gửi 25000 — nếu handler tin thì doanh thu phồng 25 000 lần.
        await TaoDangKy(c, khach, khoa, 5_000_000m, "VND", 25_000m);

        var d = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();

        Assert.Equal(1m, d.GetProperty("tyGiaVeVnd").GetDecimal());
        Assert.Equal(5_000_000m, d.GetProperty("quyDoiVnd").GetDecimal());
    }

    [Fact]
    public async Task Chan_ty_gia_khong_duong()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá tỷ giá 0", 100m, "USD");
        var khach = await TaoKhach(c, "Khách tỷ giá 0");

        var res = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SoTien = 100m,
            DonViTien = "USD", TyGiaVeVnd = 0m,
            NgayDangKy = new DateTimeOffset(2026, 9, 8, 10, 0, 0, TimeSpan.Zero)
        });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    /// <summary>Một khách đăng ký NHIỀU khoá, kể cả cùng một khoá hai lần (học lại).</summary>
    [Fact]
    public async Task Mot_khach_dang_ky_nhieu_khoa()
    {
        var c = await Client();
        var k1 = await TaoKhoa(c, "Khoá nhiều 1", 5_000_000m);
        var k2 = await TaoKhoa(c, "Khoá nhiều 2", 7_000_000m);
        var khach = await TaoKhach(c, "Khách mua nhiều");

        await TaoDangKy(c, khach, k1, 5_000_000m);
        await TaoDangKy(c, khach, k2, 6_000_000m);
        await TaoDangKy(c, khach, k1, 4_000_000m);   // học lại cùng khoá — phải cho phép

        var ds = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().ToList();
        Assert.Equal(3, ds.Count);

        var kh = (await c.GetFromJsonAsync<JsonElement>("/api/v1/khach-hang?soDong=200"))
            .GetProperty("duLieu").EnumerateArray()
            .Single(x => x.GetProperty("id").GetGuid() == khach);
        Assert.Equal(3, kh.GetProperty("soDangKy").GetInt32());
        Assert.Equal(15_000_000m, kh.GetProperty("tongMuaVnd").GetDecimal());
    }

    /// <summary>
    /// Tổng hợp tính trên TOÀN BỘ tập lọc, không chỉ trang đang xem — và cộng đúng khi có
    /// nhiều đơn vị tiền.
    /// </summary>
    [Fact]
    public async Task Tong_hop_cong_dung_nhieu_don_vi_tien()
    {
        var c = await Client();
        var kVnd = await TaoKhoa(c, "Tổng hợp VND", 1_000_000m);
        var kUsd = await TaoKhoa(c, "Tổng hợp USD", 100m, "USD");
        var khach = await TaoKhach(c, "Khách tổng hợp");

        await TaoDangKy(c, khach, kVnd, 1_000_000m);
        await TaoDangKy(c, khach, kUsd, 100m, "USD", 25_000m);

        // soDong=1 để chắc tổng hợp KHÔNG cộng theo trang.
        var t = await c.GetFromJsonAsync<JsonElement>(
            $"/api/v1/doanh-thu/tong-hop?khachHangId={khach}");

        Assert.Equal(2, t.GetProperty("soDangKy").GetInt32());
        Assert.Equal(1, t.GetProperty("soKhachHang").GetInt32());
        Assert.Equal(3_500_000m, t.GetProperty("tongVnd").GetDecimal());   // 1tr + 2.5tr
        Assert.Equal(2, t.GetProperty("theoDonVi").EnumerateArray().Count());
    }

    /// <summary>Giá gốc 0 → % là null, KHÔNG chia cho 0.</summary>
    [Fact]
    public async Task Gia_goc_bang_khong_thi_phan_tram_la_null()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá tặng", 0m);
        var khach = await TaoKhach(c, "Khách được tặng");
        await TaoDangKy(c, khach, khoa, 0m);

        var d = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();
        Assert.Equal(JsonValueKind.Null, d.GetProperty("phanTramTrenGiaGoc").ValueKind);
    }

    // ---------- FR-20 Sản phẩm + mua hàng ----------

    private static async Task<Guid> TaoSanPham(
        HttpClient c, string ten, decimal gia, string donVi = "VND")
    {
        var res = await c.PostAsJsonAsync("/api/v1/san-pham", new
        {
            Ten = ten, GhiChu = "test", GiaTien = gia, DonViTien = donVi, DonViTinh = "quyển"
        });
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Guid>();
    }

    /// <summary>
    /// **Mua hàng từ màn chăm sóc ghi CẢ HAI**: đơn hàng (vào doanh thu) và một dòng lịch sử
    /// chăm sóc — trong cùng một transaction.
    ///
    /// Để frontend gọi hai API thì API thứ hai lỗi sẽ để lại đơn hàng **không có dấu vết chăm
    /// sóc**: người bán sau không biết ai chốt đơn và bằng cách nào.
    /// </summary>
    [Fact]
    public async Task Mua_hang_ghi_ca_don_hang_va_lich_su_cham_soc()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách mua từ chăm sóc");
        var sach = await TaoSanPham(c, "Sách IELTS Cambridge", 250_000m);

        (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/mua-hang", new
        {
            SanPhamId = sach, SoLuong = 3, SoTien = 750_000m,
            DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayMua = new DateTimeOffset(2026, 9, 8, 0, 0, 0, TimeSpan.Zero),
            PhuongThuc = "TienMat", HinhThucChamSoc = "GapTrucTiep",
            NoiDungChamSoc = (string?)null, DaThuDu = true
        })).EnsureSuccessStatusCode();

        // 1. Đơn hàng vào doanh thu.
        var dt = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().Single();
        Assert.Equal("SanPham", dt.GetProperty("loai").GetString());
        Assert.Equal("Sách IELTS Cambridge", dt.GetProperty("tenMatHang").GetString());
        Assert.Equal(3, dt.GetProperty("soLuong").GetInt32());
        Assert.Equal(750_000m, dt.GetProperty("giaGoc").GetDecimal());   // 250k × 3
        Assert.Equal(JsonValueKind.Null, dt.GetProperty("soBuoi").ValueKind);

        // 2. Lịch sử chăm sóc — nội dung TỰ SINH phải nói đủ, không chỉ "đã mua hàng".
        var ls = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/cham-soc"))!.Single();
        Assert.Contains("Sách IELTS Cambridge", ls.GetProperty("noiDung").GetString()!);
        Assert.Contains("3", ls.GetProperty("noiDung").GetString()!);
        Assert.Equal("DaMua", ls.GetProperty("trangThaiSau").GetString());

        // 3. Trạng thái phễu tự thành ĐÃ MUA, người bán không phải nhớ chọn.
        Assert.Equal("DaMua",
            (await c.GetFromJsonAsync<JsonElement>($"/api/v1/khach-hang/{khach}"))
                .GetProperty("trangThai").GetString());

        // 4. `DaThuDu = true` → đã ghi luôn một lần thu đủ.
        var dk = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();
        Assert.Equal(750_000m, dk.GetProperty("daThu").GetDecimal());
        Assert.Equal(0m, dk.GetProperty("conThieu").GetDecimal());
    }

    /// <summary>
    /// **KHÔNG gộp dòng doanh thu của cùng một khách** — chốt của chủ sản phẩm. Mỗi lần mua là
    /// một sự kiện riêng, có ngày và mức giá riêng.
    /// </summary>
    [Fact]
    public async Task Mua_nhieu_lan_thi_moi_lan_mot_dong_khong_gop()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách mua nhiều lần");
        var khoa = await TaoKhoa(c, "Khoá mua kèm sách", 5_000_000m);
        var sach = await TaoSanPham(c, "Sách mua kèm", 200_000m);

        async Task Mua(object than) =>
            (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/mua-hang", than))
                .EnsureSuccessStatusCode();

        await Mua(new
        {
            KhoaHocId = khoa, SoLuong = 1, SoTien = 5_000_000m, DonViTien = "VND",
            TyGiaVeVnd = 1m, NgayMua = new DateTimeOffset(2026, 9, 5, 0, 0, 0, TimeSpan.Zero),
            PhuongThuc = "ChuyenKhoan", HinhThucChamSoc = "GoiDien",
            NoiDungChamSoc = "Chốt khoá học", DaThuDu = false
        });
        await Mua(new
        {
            SanPhamId = sach, SoLuong = 2, SoTien = 400_000m, DonViTien = "VND",
            TyGiaVeVnd = 1m, NgayMua = new DateTimeOffset(2026, 9, 8, 0, 0, 0, TimeSpan.Zero),
            PhuongThuc = "TienMat", HinhThucChamSoc = "GapTrucTiep",
            NoiDungChamSoc = (string?)null, DaThuDu = true
        });
        await Mua(new
        {
            SanPhamId = sach, SoLuong = 1, SoTien = 200_000m, DonViTien = "VND",
            TyGiaVeVnd = 1m, NgayMua = new DateTimeOffset(2026, 9, 9, 0, 0, 0, TimeSpan.Zero),
            PhuongThuc = "TienMat", HinhThucChamSoc = "ZaloFacebook",
            NoiDungChamSoc = (string?)null, DaThuDu = true
        });

        // BA dòng doanh thu riêng, không gộp thành một.
        var ds = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/doanh-thu?khachHangId={khach}"))
            .GetProperty("duLieu").EnumerateArray().ToList();
        Assert.Equal(3, ds.Count);

        // Và ba dòng lịch sử chăm sóc tương ứng.
        Assert.Equal(3, (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/cham-soc"))!.Count);

        var t = await c.GetFromJsonAsync<JsonElement>(
            $"/api/v1/doanh-thu/tong-hop?khachHangId={khach}");
        Assert.Equal(5_600_000m, t.GetProperty("tongVnd").GetDecimal());
        Assert.Equal(3, t.GetProperty("soDangKy").GetInt32());
        Assert.Equal(1, t.GetProperty("soKhachHang").GetInt32());
    }

    /// <summary>
    /// Đơn phải có **ĐÚNG MỘT** loại mặt hàng. Không có cái nào = đơn rỗng; có cả hai = báo cáo
    /// không biết tính vào đâu. `CHECK` ở tầng DB là chốt cuối.
    /// </summary>
    [Theory]
    [InlineData(false, false)]   // không chọn gì
    [InlineData(true, true)]     // chọn cả hai
    public async Task Chan_don_hang_khong_dung_mot_mat_hang(bool coKhoa, bool coSanPham)
    {
        var c = await Client();
        var khach = await TaoKhach(c, $"Khách sai mặt hàng {coKhoa}-{coSanPham}");
        var khoa = coKhoa ? await TaoKhoa(c, $"Khoá sai {coSanPham}", 1_000_000m) : (Guid?)null;
        var sp = coSanPham ? await TaoSanPham(c, $"SP sai {coKhoa}", 100_000m) : (Guid?)null;

        var res = await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/mua-hang", new
        {
            KhoaHocId = khoa, SanPhamId = sp, SoLuong = 1, SoTien = 100_000m,
            DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayMua = new DateTimeOffset(2026, 9, 8, 0, 0, 0, TimeSpan.Zero),
            PhuongThuc = "TienMat", HinhThucChamSoc = "GoiDien",
            NoiDungChamSoc = (string?)null, DaThuDu = true
        });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);

        // Và KHÔNG để lại dòng chăm sóc mồ côi — cả lệnh phải hỏng cùng nhau.
        Assert.Empty((await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/cham-soc"))!);
    }

    /// <summary>Lọc doanh thu theo LOẠI: xem riêng khoá học hay bán sản phẩm.</summary>
    [Fact]
    public async Task Loc_doanh_thu_theo_loai_don_hang()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách lọc theo loại");
        var khoa = await TaoKhoa(c, "Khoá lọc loại", 3_000_000m);
        var sach = await TaoSanPham(c, "Sách lọc loại", 150_000m);
        await TaoDangKy(c, khach, khoa, 3_000_000m);
        (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/mua-hang", new
        {
            SanPhamId = sach, SoLuong = 1, SoTien = 150_000m, DonViTien = "VND",
            TyGiaVeVnd = 1m, NgayMua = new DateTimeOffset(2026, 9, 8, 0, 0, 0, TimeSpan.Zero),
            PhuongThuc = "TienMat", HinhThucChamSoc = "GoiDien",
            NoiDungChamSoc = (string?)null, DaThuDu = true
        })).EnsureSuccessStatusCode();

        async Task<List<string?>> Loai(string? loai)
            => (await c.GetFromJsonAsync<JsonElement>(
                    $"/api/v1/doanh-thu?khachHangId={khach}"
                    + (loai is null ? "" : $"&loai={loai}")))
                .GetProperty("duLieu").EnumerateArray()
                .Select(x => x.GetProperty("loai").GetString()).ToList();

        Assert.Equal(2, (await Loai(null)).Count);
        Assert.Equal(["KhoaHoc"], await Loai("KhoaHoc"));
        Assert.Equal(["SanPham"], await Loai("SanPham"));
    }

    /// <summary>Xoá sản phẩm đã bán bị chặn bằng mã lỗi rõ ràng, không phải 500.</summary>
    [Fact]
    public async Task Khong_xoa_duoc_san_pham_da_ban()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách giữ sản phẩm");
        var sach = await TaoSanPham(c, "Sách đã bán", 100_000m);
        (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/mua-hang", new
        {
            SanPhamId = sach, SoLuong = 1, SoTien = 100_000m, DonViTien = "VND",
            TyGiaVeVnd = 1m, NgayMua = new DateTimeOffset(2026, 9, 8, 0, 0, 0, TimeSpan.Zero),
            PhuongThuc = "TienMat", HinhThucChamSoc = "GoiDien",
            NoiDungChamSoc = (string?)null, DaThuDu = true
        })).EnsureSuccessStatusCode();

        var res = await c.DeleteAsync($"/api/v1/san-pham/{sach}");
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal("SAN_PHAM_DA_CO_DON_HANG",
            (await res.Content.ReadFromJsonAsync<JsonElement>())
                .GetProperty("errorCode").GetString());
    }

    // ---------- View chi tiết khách: 4 tab ----------

    /// <summary>
    /// **Trạng thái phễu suy từ lần chăm sóc MỚI NHẤT**, không lưu cột.
    ///
    /// Đây là khẳng định cốt lõi của thiết kế: thêm cột `trang_thai` vào `KHACH_HANG` thì hai
    /// chỗ lưu cùng một thông tin và chúng lệch nhau ngay lần đầu ai đó sửa lịch sử mà quên cột.
    /// </summary>
    [Fact]
    public async Task Trang_thai_khach_suy_tu_lan_cham_soc_moi_nhat()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách theo phễu");

        // Chưa chăm sóc lần nào → Mới.
        var d0 = await c.GetFromJsonAsync<JsonElement>($"/api/v1/khach-hang/{khach}");
        Assert.Equal("Moi", d0.GetProperty("trangThai").GetString());

        (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/cham-soc", new
        {
            ThoiDiem = new DateTimeOffset(2026, 9, 5, 0, 0, 0, TimeSpan.Zero),
            HinhThuc = "GoiDien", NoiDung = "Khách hỏi học phí",
            TrangThaiSau = "DangTuVan"
        })).EnsureSuccessStatusCode();

        Assert.Equal("DangTuVan",
            (await c.GetFromJsonAsync<JsonElement>($"/api/v1/khach-hang/{khach}"))
                .GetProperty("trangThai").GetString());

        // Lần MỚI HƠN thắng.
        (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/cham-soc", new
        {
            ThoiDiem = new DateTimeOffset(2026, 9, 8, 0, 0, 0, TimeSpan.Zero),
            HinhThuc = "GapTrucTiep", NoiDung = "Đã đóng tiền",
            TrangThaiSau = "DaMua"
        })).EnsureSuccessStatusCode();

        Assert.Equal("DaMua",
            (await c.GetFromJsonAsync<JsonElement>($"/api/v1/khach-hang/{khach}"))
                .GetProperty("trangThai").GetString());

        // Ghi thêm một lần CŨ HƠN — không được đổi trạng thái hiện tại.
        (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/cham-soc", new
        {
            ThoiDiem = new DateTimeOffset(2026, 9, 1, 0, 0, 0, TimeSpan.Zero),
            HinhThuc = "Email", NoiDung = "Gửi bảng giá lần đầu",
            TrangThaiSau = "Moi"
        })).EnsureSuccessStatusCode();

        var d = await c.GetFromJsonAsync<JsonElement>($"/api/v1/khach-hang/{khach}");
        Assert.Equal("DaMua", d.GetProperty("trangThai").GetString());
        Assert.Equal(3, d.GetProperty("soLanChamSoc").GetInt32());
    }

    /// <summary>Người phụ trách lấy từ TOKEN — không có tham số để ghi hộ người khác.</summary>
    [Fact]
    public async Task Nguoi_phu_trach_cham_soc_lay_tu_token()
    {
        var c = await Client();
        var khach = await TaoKhach(c, "Khách kiểm người phụ trách");

        (await c.PostAsJsonAsync($"/api/v1/khach-hang/{khach}/cham-soc", new
        {
            ThoiDiem = new DateTimeOffset(2026, 9, 8, 0, 0, 0, TimeSpan.Zero),
            HinhThuc = "GoiDien", NoiDung = "test", TrangThaiSau = "DangTuVan",
            // Cố tình gửi thêm — lệnh không có trường này nên phải bị bỏ qua.
            NguoiPhuTrachId = Guid.NewGuid()
        })).EnsureSuccessStatusCode();

        var ls = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/cham-soc"))!.Single();
        Assert.Equal("Quản lý A", ls.GetProperty("tenNguoiPhuTrach").GetString());
    }

    /// <summary>
    /// Người thu đánh dấu "đã nhận đủ" ⇒ đơn hết nợ, DÙ số tiền chưa khớp cam kết.
    ///
    /// Ca thật: miễn phần lẻ, giảm giá sau khi đã chốt đơn, hoặc quản lý xoá nợ. Phép trừ
    /// `soTien − đã thu` trả lời "còn thiếu bao nhiêu TIỀN", không trả lời "trung tâm còn đòi
    /// nữa không" — hai câu đó lệch nhau ở đúng những ca này.
    ///
    /// `conThieu` VẪN giữ số tiền thật còn thiếu: người bán cần thấy mình đã miễn bao nhiêu.
    /// Cờ `daXacNhanDuTien` mới là thứ thống kê công nợ và danh sách nhắc nợ đọc.
    /// </summary>
    [Fact]
    public async Task Xac_nhan_du_tien_thi_don_het_no_du_so_tien_chua_khop()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá miễn phần lẻ", 10_000_000m);
        var khach = await TaoKhach(c, "Khách được miễn");
        var dk = await TaoDangKy(c, khach, khoa, 10_000_000m);

        async Task<JsonElement> Xem() =>
            (await c.GetFromJsonAsync<List<JsonElement>>(
                $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();

        // Đóng 9.5 triệu, miễn 500 nghìn còn lại.
        (await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 9_500_000m,
            NgayThu = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero),
            XacNhanDuTien = true
        })).EnsureSuccessStatusCode();

        var d = await Xem();

        // Số tiền thật vẫn còn thiếu — không bị làm tròn hay giấu đi.
        Assert.Equal(9_500_000m, d.GetProperty("daThu").GetDecimal());
        Assert.Equal(500_000m, d.GetProperty("conThieu").GetDecimal());

        // Nhưng đơn KHÔNG còn là nợ.
        Assert.True(d.GetProperty("daXacNhanDuTien").GetBoolean());
        Assert.True(d.GetProperty("cacLanThu").EnumerateArray()
            .Single().GetProperty("xacNhanDuTien").GetBoolean());
    }

    /// <summary>
    /// Không đánh dấu ⇒ đơn vẫn là nợ. Chiều ngược của test trên.
    ///
    /// Giữ mặc định `false` là điều kiện để mọi lần thu CŨ không đổi nghĩa khi thêm cột
    /// (quy tắc #1) — 85 bản ghi đang có vẫn tính nợ bằng phép trừ như trước.
    /// </summary>
    [Fact]
    public async Task Khong_danh_dau_thi_don_van_la_no()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá đóng thiếu", 10_000_000m);
        var khach = await TaoKhach(c, "Khách còn nợ");
        var dk = await TaoDangKy(c, khach, khoa, 10_000_000m);

        (await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 9_500_000m,
            NgayThu = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero)
        })).EnsureSuccessStatusCode();

        var d = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();

        Assert.Equal(500_000m, d.GetProperty("conThieu").GetDecimal());
        Assert.False(d.GetProperty("daXacNhanDuTien").GetBoolean());
    }

    /// <summary>
    /// Sửa một lần thu đã đánh dấu mà KHÔNG gửi lại cờ ⇒ cờ bị xoá.
    ///
    /// Đây là bẫy quy tắc #1 ở dạng khó thấy: lệnh cập nhật ghi đè mọi trường nó nhận. Form
    /// phải nạp lại giá trị đã lưu khi mở (đã làm ở `ChiTietKhachHang.tsx`, `onSuaThu`).
    ///
    /// Test này canh phía API: gửi lại cờ thì cờ còn, nên khi ai đó sửa form mà quên nạp lại,
    /// chiều ngược sẽ lộ ra.
    /// </summary>
    [Fact]
    public async Task Sua_lan_thu_gui_lai_co_thi_giu_nguyen_xac_nhan()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá giữ cờ xác nhận", 10_000_000m);
        var khach = await TaoKhach(c, "Khách giữ cờ xác nhận");
        var dk = await TaoDangKy(c, khach, khoa, 10_000_000m);

        var tao = await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 9_500_000m,
            NgayThu = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero),
            XacNhanDuTien = true
        });
        tao.EnsureSuccessStatusCode();
        var thuId = await tao.Content.ReadFromJsonAsync<Guid>();

        // Sửa ghi chú, GỬI LẠI cờ như form thật đang làm.
        (await c.PutAsJsonAsync($"/api/v1/doanh-thu/thu-tien/{thuId}", new
        {
            Id = thuId,
            DangKyId = dk,
            SoTien = 9_500_000m,
            NgayThu = new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero),
            GhiChu = "Đã sửa ghi chú",
            XacNhanDuTien = true
        })).EnsureSuccessStatusCode();

        var d = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();

        Assert.True(d.GetProperty("daXacNhanDuTien").GetBoolean());
    }

    /// <summary>
    /// **Đăng ký là CAM KẾT, không phải đã thu.** Khách đóng nhiều đợt; "còn thiếu" tính động.
    /// </summary>
    [Fact]
    public async Task Thu_tien_nhieu_dot_va_con_thieu_tinh_dong()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá đóng nhiều đợt", 10_000_000m);
        var khach = await TaoKhach(c, "Khách đóng góp đợt");
        var dk = await TaoDangKy(c, khach, khoa, 10_000_000m);

        async Task<JsonElement> Xem() =>
            (await c.GetFromJsonAsync<List<JsonElement>>(
                $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();

        // Chưa thu gì: đã thu 0, còn thiếu đủ.
        var d = await Xem();
        Assert.Equal(0m, d.GetProperty("daThu").GetDecimal());
        Assert.Equal(10_000_000m, d.GetProperty("conThieu").GetDecimal());

        (await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 4_000_000m,
            NgayThu = new DateTimeOffset(2026, 9, 5, 0, 0, 0, TimeSpan.Zero)
        })).EnsureSuccessStatusCode();
        (await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 3_000_000m,
            NgayThu = new DateTimeOffset(2026, 9, 20, 0, 0, 0, TimeSpan.Zero)
        })).EnsureSuccessStatusCode();

        d = await Xem();
        Assert.Equal(7_000_000m, d.GetProperty("daThu").GetDecimal());
        Assert.Equal(3_000_000m, d.GetProperty("conThieu").GetDecimal());
        Assert.Equal(2, d.GetProperty("cacLanThu").EnumerateArray().Count());

        // Doanh thu vẫn tính trên CAM KẾT, không trên tiền đã thu.
        var t = await c.GetFromJsonAsync<JsonElement>(
            $"/api/v1/doanh-thu/tong-hop?khachHangId={khach}");
        Assert.Equal(10_000_000m, t.GetProperty("tongVnd").GetDecimal());
    }

    /// <summary>
    /// Thu vượt cam kết bị chặn — thường là gõ thêm một số 0. "Còn thiếu" âm là con số không
    /// ai giải thích được.
    /// </summary>
    [Fact]
    public async Task Chan_thu_vuot_cam_ket()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá thu vượt", 5_000_000m);
        var khach = await TaoKhach(c, "Khách thu vượt");
        var dk = await TaoDangKy(c, khach, khoa, 5_000_000m);

        (await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 3_000_000m,
            NgayThu = new DateTimeOffset(2026, 9, 5, 0, 0, 0, TimeSpan.Zero)
        })).EnsureSuccessStatusCode();

        var res = await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 30_000_000m,   // gõ thêm một số 0
            NgayThu = new DateTimeOffset(2026, 9, 6, 0, 0, 0, TimeSpan.Zero)
        });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Equal("THU_VUOT_CAM_KET",
            (await res.Content.ReadFromJsonAsync<JsonElement>())
                .GetProperty("errorCode").GetString());
    }

    /// <summary>
    /// SỬA một lần thu không bị chặn oan: phải trừ chính dòng đang sửa ra khỏi tổng đã thu.
    ///
    /// Không trừ thì sửa 3tr → 2tr vẫn bị `THU_VUOT_CAM_KET` vì hệ thống cộng cả 3tr cũ.
    /// </summary>
    [Fact]
    public async Task Sua_lan_thu_khong_bi_chan_oan()
    {
        var c = await Client();
        var khoa = await TaoKhoa(c, "Khoá sửa lần thu", 5_000_000m);
        var khach = await TaoKhach(c, "Khách sửa lần thu");
        var dk = await TaoDangKy(c, khach, khoa, 5_000_000m);

        var res = await c.PostAsJsonAsync($"/api/v1/doanh-thu/{dk}/thu-tien", new
        {
            SoTien = 5_000_000m,
            NgayThu = new DateTimeOffset(2026, 9, 5, 0, 0, 0, TimeSpan.Zero)
        });
        res.EnsureSuccessStatusCode();
        var thuId = await res.Content.ReadFromJsonAsync<Guid>();

        // Sửa xuống 4tr — tổng mới là 4tr, KHÔNG vượt 5tr.
        (await c.PutAsJsonAsync($"/api/v1/doanh-thu/thu-tien/{thuId}", new
        {
            Id = thuId, DangKyId = dk, SoTien = 4_000_000m,
            NgayThu = new DateTimeOffset(2026, 9, 5, 0, 0, 0, TimeSpan.Zero)
        })).EnsureSuccessStatusCode();

        var d = (await c.GetFromJsonAsync<List<JsonElement>>(
            $"/api/v1/khach-hang/{khach}/dang-ky"))!.Single();
        Assert.Equal(4_000_000m, d.GetProperty("daThu").GetDecimal());
        Assert.Equal(1_000_000m, d.GetProperty("conThieu").GetDecimal());
    }

    /// <summary>
    /// Tab tiền gác bằng `DoanhThu`: người chỉ có `KhachHang` xem được hồ sơ và lịch sử chăm
    /// sóc nhưng **không** thấy khách đã trả bao nhiêu.
    /// </summary>
    [Fact]
    public async Task Quyen_khach_hang_khong_xem_duoc_tab_tien()
    {
        var admin = await Client();
        var res = await admin.PostAsJsonAsync("/api/v1/quyen", new
        {
            TenQuyen = "Chỉ khách hàng (tab tiền)", MoTa = "test",
            ChucNangs = new[]
            {
                new { TenChucNang = ChucNang.KhachHang, HanhDongs = new[] { "Xem", "Them" } },
                // `ChamSocKhachHang` tách khỏi `KhachHang` 14/09/2026 — người trực tổng đài
                // vẫn cần đọc lịch sử chăm sóc, nên nhóm test phải có cả hai.
                new { TenChucNang = ChucNang.ChamSocKhachHang, HanhDongs = new[] { "Xem" } }
            }
        });
        res.EnsureSuccessStatusCode();
        var quyen = (await res.Content.ReadFromJsonAsync<Guid>()).ToString();

        (await admin.PostAsJsonAsync("/api/v1/nguoi-dung", new
        {
            HoTen = "Trực tổng đài 2", LoaiNguoiDung = "NhanVien",
            TaiKhoan = new
            {
                Username = "truc-2", MatKhau = "matkhau123456",
                QuyenIds = new[] { quyen }, PhaiDoiMatKhau = false
            }
        })).EnsureSuccessStatusCode();

        var khach = await TaoKhach(admin, "Khách của trực tổng đài");
        var c = await Client("truc-2", "matkhau123456");

        (await c.GetAsync($"/api/v1/khach-hang/{khach}")).EnsureSuccessStatusCode();
        (await c.GetAsync($"/api/v1/khach-hang/{khach}/cham-soc")).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Forbidden,
            (await c.GetAsync($"/api/v1/khach-hang/{khach}/dang-ky")).StatusCode);
    }

    // ---------- Phân quyền & cách ly tenant ----------

    /// <summary>
    /// Ba chức năng CRM gác ba màn khác nhau: người chỉ có `KhachHang` **không** đọc được
    /// doanh thu — nhập khách mới không đồng nghĩa được xem tiền của mọi đơn hàng.
    /// </summary>
    [Fact]
    public async Task Quyen_khach_hang_khong_mo_duong_xem_doanh_thu()
    {
        var admin = await Client();
        var res = await admin.PostAsJsonAsync("/api/v1/quyen", new
        {
            TenQuyen = "Chỉ khách hàng", MoTa = "test",
            ChucNangs = new[]
            {
                new { TenChucNang = ChucNang.KhachHang, HanhDongs = new[] { "Xem", "Them" } }
            }
        });
        res.EnsureSuccessStatusCode();
        var quyen = (await res.Content.ReadFromJsonAsync<Guid>()).ToString();

        (await admin.PostAsJsonAsync("/api/v1/nguoi-dung", new
        {
            HoTen = "Người trực tổng đài", LoaiNguoiDung = "NhanVien",
            TaiKhoan = new
            {
                Username = "truc-tong-dai", MatKhau = "matkhau123456",
                QuyenIds = new[] { quyen }, PhaiDoiMatKhau = false
            }
        })).EnsureSuccessStatusCode();

        var c = await Client("truc-tong-dai", "matkhau123456");

        (await c.GetAsync("/api/v1/khach-hang")).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("/api/v1/doanh-thu")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("/api/v1/khoa-hoc")).StatusCode);

        // Có quyền CRM → vào được hệ thống Crm.
        var ht = (await c.GetFromJsonAsync<JsonElement>("/api/v1/toi/he-thong"))
            .GetProperty("ma").EnumerateArray().Select(x => x.GetString()).ToList();
        Assert.Contains("Crm", ht);
        Assert.DoesNotContain("Lms", ht);
    }

    /// <summary>Cách ly tenant: khách hàng và khoá học của tenant A không lọt sang tenant B.</summary>
    [Fact]
    public async Task Khong_ro_ri_du_lieu_crm_qua_tenant()
    {
        var cA = await Client();
        await TaoKhach(cA, "Khách RIÊNG tenant A", "0999888777");
        await TaoKhoa(cA, "Khoá RIÊNG tenant A", 1_000_000m);

        var cB = factory.CreateClient();
        var dn = await cB.PostAsJsonAsync("/api/v1/auth/dang-nhap",
            new { MaTrungTam = factory.MaTrungTamB, Username = "manager", MatKhau = "manager123456" });
        dn.EnsureSuccessStatusCode();
        cB.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer", (await dn.Content.ReadFromJsonAsync<JsonElement>())
                .GetProperty("accessToken").GetString());

        var khachB = (await cB.GetFromJsonAsync<JsonElement>("/api/v1/khach-hang?soDong=200"))
            .GetProperty("duLieu").EnumerateArray()
            .Select(x => x.GetProperty("hoTen").GetString()).ToList();
        Assert.DoesNotContain("Khách RIÊNG tenant A", khachB);

        var khoaB = (await cB.GetFromJsonAsync<JsonElement>("/api/v1/khoa-hoc?soDong=200"))
            .GetProperty("duLieu").EnumerateArray()
            .Select(x => x.GetProperty("ten").GetString()).ToList();
        Assert.DoesNotContain("Khoá RIÊNG tenant A", khoaB);

        // Tenant B tạo được khách CÙNG số điện thoại — UNIQUE phải kèm tenant_id.
        (await cB.PostAsJsonAsync("/api/v1/khach-hang",
            new { HoTen = "Khách tenant B", SoDienThoai = "0999888777" }))
            .EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Tra ĐÚNG số điện thoại — cho form thêm khách cảnh báo trùng ngay khi gõ (14/09/2026).
    ///
    /// Khác `timKiem` ở chỗ khớp **chính xác**: `timKiem=0901` khớp một phần sẽ trả về cả chục
    /// khách và không trả lời được câu "số này đã có ai chưa".
    /// </summary>
    [Fact]
    public async Task Tra_dung_so_dien_thoai_chi_tra_ve_dung_nguoi_do()
    {
        var c = await Client();

        // Số thứ hai CHỨA số thứ nhất làm tiền tố. Không có cặp như vậy thì `Contains` và `==`
        // cho cùng kết quả, và đột biến đổi sang khớp-một-phần vẫn xanh (kiểm 14/09/2026).
        await TaoKhach(c, "Khách số ngắn", "0988111");
        await TaoKhach(c, "Khách số dài hơn", "09881112222");

        var dung = await c.GetFromJsonAsync<JsonElement>(
            "/api/v1/khach-hang?soDienThoaiChinhXac=0988111");

        Assert.Equal(1, dung.GetProperty("tongSoDong").GetInt32());
        Assert.Equal("Khách số ngắn",
            dung.GetProperty("duLieu")[0].GetProperty("hoTen").GetString());

        // CHIỀU NGƯỢC — `timKiem` khớp một phần vẫn trả về CẢ HAI. Không có ca này thì test
        // xanh cả khi `soDienThoaiChinhXac` chỉ là bí danh của `timKiem`.
        var motPhan = await c.GetFromJsonAsync<JsonElement>(
            "/api/v1/khach-hang?timKiem=0988111");
        Assert.True(motPhan.GetProperty("tongSoDong").GetInt32() >= 2,
            "`timKiem` phải khớp một phần — nếu nó cũng khớp chính xác thì hai tham số trùng "
            + "chức năng và tham số mới là thừa.");

        // Số chưa ai dùng → rỗng, không phải lỗi.
        var chuaCo = await c.GetFromJsonAsync<JsonElement>(
            "/api/v1/khach-hang?soDienThoaiChinhXac=0988999888");
        Assert.Equal(0, chuaCo.GetProperty("tongSoDong").GetInt32());
    }

    // ---------- Ghi đơn từ MÀN DOANH THU: khoá học và sản phẩm như nhau (17/09/2026) ----------

    /// <summary>
    /// `DangKyDto` phải trả **id mặt hàng**, không chỉ tên.
    ///
    /// Chủ sản phẩm báo hai màn ghi đơn "chưa đồng nhất". Gốc rễ ở đây: DTO chỉ có `TenMatHang`
    /// (chuỗi), nên form sửa ở màn Doanh thu **không điền lại được** mặt hàng đã chọn — nó gửi
    /// `KhoaHocId = null` và không có `SanPhamId`, nhận 400 `PHAI_CHON_DUNG_MOT_MAT_HANG`.
    /// Trên dữ liệu thật W686AE9 có 10/85 đơn sản phẩm **không sửa nổi một lỗi gõ**.
    /// </summary>
    [Fact]
    public async Task Dto_don_hang_tra_id_mat_hang_de_form_sua_dien_lai_duoc()
    {
        var c = await Client();
        var moc = Guid.NewGuid().ToString("N")[..6];

        var khach = await TaoKhach(c, $"Khách {moc}");
        var khoa = await TaoKhoa(c, $"Khoá {moc}", 5_000_000m);
        var sach = await TaoSanPham(c, $"Sách {moc}", 120_000m);

        await GhiDon(c, khach, khoaHocId: khoa, soTien: 5_000_000m);
        await GhiDon(c, khach, sanPhamId: sach, soLuong: 2, soTien: 240_000m);

        var ds = (await c.GetFromJsonAsync<JsonElement>("/api/v1/doanh-thu?soDong=200"))
            .GetProperty("duLieu").EnumerateArray()
            .Where(x => x.GetProperty("tenKhachHang").GetString() == $"Khách {moc}")
            .ToList();

        var donKhoa = ds.Single(x => x.GetProperty("loai").GetString() == "KhoaHoc");
        var donSach = ds.Single(x => x.GetProperty("loai").GetString() == "SanPham");

        Assert.Equal(khoa, donKhoa.GetProperty("khoaHocId").GetGuid());
        Assert.Equal(JsonValueKind.Null, donKhoa.GetProperty("sanPhamId").ValueKind);

        Assert.Equal(sach, donSach.GetProperty("sanPhamId").GetGuid());
        Assert.Equal(JsonValueKind.Null, donSach.GetProperty("khoaHocId").ValueKind);
    }

    /// <summary>
    /// Sửa đơn SẢN PHẨM bằng đúng payload màn Doanh thu gửi — trước 17/09/2026 luôn 400.
    ///
    /// Đây là ca hồi quy của chính lỗi chủ sản phẩm báo: hai màn "chưa đồng nhất về thao tác".
    /// </summary>
    [Fact]
    public async Task Sua_don_san_pham_tu_man_doanh_thu()
    {
        var c = await Client();
        var moc = Guid.NewGuid().ToString("N")[..6];

        var khach = await TaoKhach(c, $"Khách {moc}");
        var sach = await TaoSanPham(c, $"Sách {moc}", 120_000m);
        var don = await GhiDon(c, khach, sanPhamId: sach, soLuong: 2, soTien: 240_000m);

        var sua = await c.PutAsJsonAsync($"/api/v1/doanh-thu/{don}", new
        {
            Id = don, KhachHangId = khach, KhoaHocId = (Guid?)null, SanPhamId = sach,
            SoLuong = 3, SoTien = 360_000m, DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayDangKy = DateTimeOffset.UtcNow, PhuongThuc = "TienMat"
        });
        sua.EnsureSuccessStatusCode();

        var d = (await c.GetFromJsonAsync<JsonElement>("/api/v1/doanh-thu?soDong=200"))
            .GetProperty("duLieu").EnumerateArray()
            .Single(x => x.GetProperty("id").GetGuid() == don);

        // Vẫn là đơn SẢN PHẨM sau khi sửa — không âm thầm biến thành đơn khoá học.
        Assert.Equal("SanPham", d.GetProperty("loai").GetString());
        Assert.Equal(sach, d.GetProperty("sanPhamId").GetGuid());
        Assert.Equal(3, d.GetProperty("soLuong").GetInt32());
        Assert.Equal(360_000m, d.GetProperty("soTien").GetDecimal());
    }

    /// <summary>
    /// Hai màn ghi đơn dùng **cùng một quy tắc**: đúng một loại mặt hàng.
    ///
    /// Kiểm cả hai chiều sai — không có mặt hàng nào, và có cả hai — để "nới cho dễ" ở một bên
    /// không lọt qua.
    /// </summary>
    [Theory]
    [InlineData(false, false)]   // không chọn gì
    [InlineData(true, true)]     // chọn cả hai
    public async Task Don_hang_phai_co_dung_mot_mat_hang(bool coKhoa, bool coSanPham)
    {
        var c = await Client();
        var moc = Guid.NewGuid().ToString("N")[..6];

        var khach = await TaoKhach(c, $"Khách {moc}");
        var khoa = coKhoa ? await TaoKhoa(c, $"Khoá {moc}", 1_000_000m) : (Guid?)null;
        var sach = coSanPham ? await TaoSanPham(c, $"Sách {moc}", 100_000m) : (Guid?)null;

        var res = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SanPhamId = sach,
            SoLuong = 1, SoTien = 100_000m, DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayDangKy = DateTimeOffset.UtcNow, PhuongThuc = "TienMat"
        });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        Assert.Contains("PHAI_CHON_DUNG_MOT_MAT_HANG", await res.Content.ReadAsStringAsync());
    }

    /// <summary>Ghi một đơn qua endpoint doanh thu — dùng chung cho các test ở trên.</summary>
    private static async Task<Guid> GhiDon(
        HttpClient c, Guid khachHangId, Guid? khoaHocId = null, Guid? sanPhamId = null,
        int soLuong = 1, decimal soTien = 100_000m)
    {
        var res = await c.PostAsJsonAsync("/api/v1/doanh-thu", new
        {
            KhachHangId = khachHangId, KhoaHocId = khoaHocId, SanPhamId = sanPhamId,
            SoLuong = soLuong, SoTien = soTien, DonViTien = "VND", TyGiaVeVnd = 1m,
            NgayDangKy = DateTimeOffset.UtcNow, PhuongThuc = "TienMat"
        });
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Guid>();
    }
}
