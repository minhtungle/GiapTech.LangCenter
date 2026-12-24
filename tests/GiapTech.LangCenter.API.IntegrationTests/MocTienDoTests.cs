using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace GiapTech.LangCenter.API.IntegrationTests;

/// <summary>FR-33 — mốc tiến độ học: báo cho người mang khách về, việc cần chăm, thống kê.</summary>
public class MocTienDoTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<HttpClient> Client(
        string user = "manager", string mk = "manager123456", bool tenantB = false)
    {
        var c = factory.CreateClient();
        var res = await c.PostAsJsonAsync("/api/v1/auth/dang-nhap", new
        {
            MaTrungTam = tenantB ? factory.MaTrungTamB : factory.MaTrungTamA,
            Username = user, MatKhau = mk
        });
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        return client;
    }

    private static async Task<Guid> Tao(HttpClient c, string url, object than)
    {
        var res = await c.PostAsJsonAsync(url, than);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<Guid>();
    }

    private static Task<Guid> TaoNguoi(HttpClient c, string username, string loai) =>
        Tao(c, "/api/v1/nguoi-dung", new
        {
            HoTen = $"Người {username}", LoaiNguoiDung = loai,
            TaiKhoan = new
            {
                Username = username, MatKhau = "matkhau123456",
                QuyenIds = Array.Empty<string>(), PhaiDoiMatKhau = false
            }
        });

    /// <summary>Khách đã mua khoá, có hồ sơ học viên, nằm trong lớp 4 buổi đã qua giờ.</summary>
    private static async Task<(Guid Khach, Guid HocVien, Guid Lop, List<Guid> Buoi)> Dung(
        HttpClient c, string nhan)
    {
        var khoa = await Tao(c, "/api/v1/khoa-hoc",
            new { Ten = $"Khoá {nhan}", GiaTien = 1000m, DonViTien = "VND", SoBuoi = 4 });
        var khach = await Tao(c, "/api/v1/khach-hang", new
        {
            HoTen = $"Khách {nhan}",
            SoDienThoai = $"09{Random.Shared.NextInt64(10_000_000, 99_999_999)}"
        });
        var don = await Tao(c, "/api/v1/doanh-thu", new
        {
            KhachHangId = khach, KhoaHocId = khoa, SoTien = 1000m, DonViTien = "VND",
            TyGiaVeVnd = 1m, NgayDangKy = new DateTimeOffset(2026, 9, 9, 0, 0, 0, TimeSpan.Zero)
        });
        await Tao(c, $"/api/v1/doanh-thu/{don}/yeu-cau-xep-lop", new { DangKyId = don });
        var hv = (await c.GetFromJsonAsync<JsonElement>($"/api/v1/khach-hang/{khach}"))
            .GetProperty("nguoiDungId").GetGuid();

        var gv = await TaoNguoi(c, $"gv-moc-{nhan}", "GiaoVien");
        var lop = await Tao(c, "/api/v1/lop-hoc", new
        {
            Ten = $"Lớp {nhan}", GiaoVienChinhId = gv, HinhThuc = "Offline", HocPhi = 1000m,
            TroGiangIds = Array.Empty<Guid>()
        });
        (await c.PostAsJsonAsync($"/api/v1/lop-hoc/{lop}/hoc-vien",
            new { HocVienIds = new[] { hv } })).EnsureSuccessStatusCode();

        var sinh = await c.PostAsJsonAsync($"/api/v1/lop-hoc/{lop}/sinh-lich", new
        {
            NgayKhaiGiang = new DateOnly(2026, 10, 6),
            ThuTrongTuan = new[] { DayOfWeek.Tuesday, DayOfWeek.Thursday },
            GioBatDau = new TimeOnly(18, 0), GioKetThuc = new TimeOnly(20, 0), SoBuoi = 4
        });
        sinh.EnsureSuccessStatusCode();
        var buoi = (await sinh.Content.ReadFromJsonAsync<List<JsonElement>>())!
            .Select(b => b.GetProperty("id").GetGuid()).ToList();
        return (khach, hv, lop, buoi);
    }

    private static async Task DiemDanh(HttpClient c, Guid buoi, Guid hv) =>
        (await c.PostAsJsonAsync($"/api/v1/buoi-hoc/{buoi}/diem-danh", new
        {
            BuoiHocId = buoi,
            DanhSach = new[] { new { HocVienId = hv, TrangThai = "CoMat" } }
        })).EnsureSuccessStatusCode();

    private static async Task<List<JsonElement>> ThongBao(HttpClient c, string lop) =>
        (await c.GetFromJsonAsync<JsonElement>("/api/v1/toi/thong-bao"))
        .GetProperty("muc").EnumerateArray()
        .Where(m => m.GetProperty("tenLop").GetString() == lop).ToList();

    [Fact]
    public async Task Diem_danh_dat_moc_thi_bao_mot_lan_cho_nguoi_mang_khach_ve()
    {
        var c = await Client();
        var (_, hv, _, buoi) = await Dung(c, "bao-mot-lan");

        await DiemDanh(c, buoi[0], hv);
        await DiemDanh(c, buoi[0], hv); // lưu lại cùng buổi không báo trùng

        var tb = Assert.Single(await ThongBao(c, "Lớp bao-mot-lan"));
        Assert.Equal(25, tb.GetProperty("moc").GetInt32());
        Assert.Equal(1, tb.GetProperty("soBuoiDaDay").GetInt32());
        Assert.Equal(4, tb.GetProperty("tongSoBuoi").GetInt32());
        Assert.Equal(1, tb.GetProperty("soBuoiCoMat").GetInt32());

        await DiemDanh(c, buoi[1], hv);
        Assert.Equal([25, 50], (await ThongBao(c, "Lớp bao-mot-lan"))
            .Select(m => m.GetProperty("moc").GetInt32()).Order());
        // Mốc 25% đã bị 50% vượt qua: không còn là việc chờ, cũng không tính là đã chăm.
        var tbSau = await ThongBao(c, "Lớp bao-mot-lan");
        var cu = tbSau.Single(m => m.GetProperty("moc").GetInt32() == 25);
        Assert.False(cu.GetProperty("canCham").GetBoolean());
        Assert.False(cu.GetProperty("daCham").GetBoolean());
        Assert.True(tbSau.Single(m => m.GetProperty("moc").GetInt32() == 50)
            .GetProperty("canCham").GetBoolean());

        // Trung tâm khác không thấy gì.
        var b = await Client(tenantB: true);
        Assert.Empty(await ThongBao(b, "Lớp bao-mot-lan"));
    }

    [Fact]
    public async Task Vuot_nhieu_moc_mot_luc_chi_bao_moc_cao_nhat()
    {
        var c = await Client();
        var (_, _, _, buoi) = await Dung(c, "vuot-moc");

        // Huỷ 3 trong 4 buổi rồi chốt buổi còn lại: 1/1 = 100%.
        foreach (var id in buoi.Skip(1))
            (await c.PostAsync($"/api/v1/buoi-hoc/{id}/huy", null)).EnsureSuccessStatusCode();
        (await c.PostAsync($"/api/v1/buoi-hoc/{buoi[0]}/chot", null)).EnsureSuccessStatusCode();

        var tb = Assert.Single(await ThongBao(c, "Lớp vuot-moc"));
        Assert.Equal(100, tb.GetProperty("moc").GetInt32());
    }

    [Fact]
    public async Task Ghi_cham_soc_thi_xong_viec_va_thong_ke_dem_dung()
    {
        var c = await Client();
        var (khach, hv, lop, buoi) = await Dung(c, "cham-soc");
        await DiemDanh(c, buoi[0], hv);
        var moc = (await ThongBao(c, "Lớp cham-soc"))[0].GetProperty("id").GetGuid();
        var url = $"/api/v1/thong-ke-crm/tien-do?lopHocId={lop}";

        var truoc = await c.GetFromJsonAsync<JsonElement>(url);
        var dong = Assert.Single(truoc.GetProperty("dong").EnumerateArray());
        Assert.Equal(25, dong.GetProperty("phanTram").GetInt32());
        Assert.Equal(25, dong.GetProperty("mocChoCham").GetInt32());

        await Tao(c, $"/api/v1/khach-hang/{khach}/cham-soc", new
        {
            KhachHangId = khach, ThoiDiem = DateTimeOffset.UtcNow, HinhThuc = "GoiDien",
            NoiDung = "Đã gọi hỏi thăm", TrangThaiSau = "DaMua", MocTienDoId = moc
        });

        var sau = await c.GetFromJsonAsync<JsonElement>(url);
        Assert.Equal(JsonValueKind.Null,
            sau.GetProperty("dong")[0].GetProperty("mocChoCham").ValueKind);
        var theoMoc = sau.GetProperty("theoMoc")[0];
        Assert.Equal(1, theoMoc.GetProperty("daBao").GetInt32());
        Assert.Equal(1, theoMoc.GetProperty("daCham").GetInt32());
        Assert.True((await ThongBao(c, "Lớp cham-soc"))[0].GetProperty("daCham").GetBoolean());
    }
}
