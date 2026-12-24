using GiapTech.LangCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GiapTech.LangCenter.Application.Common.Interfaces;

/// <summary>
/// Cổng truy cập dữ liệu cho tầng Application.
///
/// Khai báo ở đây, cài đặt ở Infrastructure — handler không phụ thuộc DbContext cụ thể
/// nên unit test thay được bằng in-memory provider.
///
/// Lưu ý: <see cref="DbSet{TEntity}"/> đến từ package EF Core, nhưng Application chỉ dùng
/// nó như một abstraction truy vấn (IQueryable) — không tham chiếu Npgsql hay bất kỳ
/// provider nào. Test luật phụ thuộc canh đúng ranh giới này.
/// </summary>
public interface IAppDbContext
{
    DbSet<Tenant> Tenants { get; }

    /// <summary>Tài khoản chủ hệ thống — KHÔNG thuộc tenant nào (ADR-0009).</summary>
    DbSet<QuanTriHeThong> QuanTriHeThongs { get; }

    // FR-30 — trang đích công khai.
    DbSet<TrangDich> TrangDiches { get; }
    DbSet<KhoiLdp> KhoiLdps { get; }
    DbSet<MucLdp> MucLdps { get; }
    DbSet<LienHeLanding> LienHeLandings { get; }

    /// <summary>Mẫu email soạn sẵn của trung tâm (FR-31).</summary>
    DbSet<MauEmail> MauEmails { get; }
    DbSet<LichSuEmail> LichSuEmails { get; }
    DbSet<MocTienDo> MocTienDos { get; }
    DbSet<PhoiTaiLieu> PhoiTaiLieus { get; }
    DbSet<BanXuatPhoi> BanXuatPhois { get; }
    DbSet<NguoiDung> NguoiDungs { get; }
    DbSet<TaiKhoan> TaiKhoans { get; }
    DbSet<HoSoGiaoVien> HoSoGiaoViens { get; }
    DbSet<HoSoHocVien> HoSoHocViens { get; }
    DbSet<HoSoNhanVien> HoSoNhanViens { get; }
    DbSet<PhongBan> PhongBans { get; }
    DbSet<ChucVu> ChucVus { get; }
    DbSet<LienKetMxh> LienKetMxhs { get; }

    DbSet<Quyen> Quyens { get; }
    DbSet<QuyenChucNang> QuyenChucNangs { get; }
    DbSet<NguoiDungQuyen> NguoiDungQuyens { get; }

    DbSet<LopHoc> LopHocs { get; }
    DbSet<LopHocHocVien> LopHocHocViens { get; }
    DbSet<LopHocTroGiang> LopHocTroGiangs { get; }
    DbSet<LopHocKhoaHoc> LopHocKhoaHocs { get; }

    DbSet<BuoiHoc> BuoiHocs { get; }
    DbSet<DiemDanh> DiemDanhs { get; }
    DbSet<NhanXetBuoiHoc> NhanXetBuoiHocs { get; }

    // ---------- FR-29: đánh giá chất lượng (16/09/2026) ----------
    DbSet<TieuChiDanhGia> TieuChiDanhGias { get; }
    DbSet<DiemTieuChi> DiemTieuChis { get; }
    DbSet<PhieuDanhGiaNhanVien> PhieuDanhGiaNhanViens { get; }

    DbSet<TepDinhKem> TepDinhKems { get; }
    DbSet<BaiTap> BaiTaps { get; }
    DbSet<BaiNop> BaiNops { get; }
    // ---------- FR-26: học tập trực tuyến ----------
    DbSet<KhoaOnline> KhoaOnlines { get; }
    DbSet<BaiHocOnline> BaiHocOnlines { get; }
    DbSet<GhiDanhKhoaOnline> GhiDanhKhoaOnlines { get; }
    DbSet<TienDoBaiHoc> TienDoBaiHocs { get; }

    DbSet<BaiKiemTra> BaiKiemTras { get; }
    DbSet<BaiLam> BaiLams { get; }
    DbSet<TaiLieu> TaiLieus { get; }
    DbSet<TaiLieuLopHoc> TaiLieuLopHocs { get; }

    DbSet<KhoanThuHocPhi> KhoanThuHocPhis { get; }

    // CRM (FR-17 → FR-19)
    DbSet<KhachHang> KhachHangs { get; }
    DbSet<NgonNgu> NgonNgus { get; }
    DbSet<KhoaHoc> KhoaHocs { get; }
    DbSet<SanPham> SanPhams { get; }
    DbSet<DangKyKhoaHoc> DangKyKhoaHocs { get; }
    DbSet<LichSuChamSoc> LichSuChamSocs { get; }
    DbSet<ThuTienDangKy> ThuTienDangKys { get; }
    DbSet<YeuCauXepLop> YeuCauXepLops { get; }

    DbSet<NhatKyHeThong> NhatKyHeThongs { get; }

    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<TokenDatLaiMatKhau> TokenDatLaiMatKhaus { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
