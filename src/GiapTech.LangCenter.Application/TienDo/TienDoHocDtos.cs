using GiapTech.LangCenter.Application.Common.Exceptions;
using GiapTech.LangCenter.Application.Common.Interfaces;
using GiapTech.LangCenter.Domain.Entities;
using GiapTech.LangCenter.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GiapTech.LangCenter.Application.TienDo;

// ---------- Hộp thông báo của chính người đang gọi ----------

public record ThongBaoTienDoDto(
    Guid Id, int Moc, DateTimeOffset ThoiDiemDat, string TenHocVien, string TenLop,
    int SoBuoiDaDay, int TongSoBuoi, int SoBuoiCoMat,
    Guid? KhachHangId, bool DaDoc, bool DaCham,
    /// <summary>Còn là việc chờ: chưa chăm và chưa bị mốc cao hơn vượt qua.</summary>
    bool CanCham);

public record HopThongBaoDto(int ChuaDoc, List<ThongBaoTienDoDto> Muc);

public record LayThongBaoCuaToiQuery : IRequest<HopThongBaoDto>;

public class LayThongBaoCuaToiHandler(IAppDbContext db, ICurrentUser currentUser)
    : IRequestHandler<LayThongBaoCuaToiQuery, HopThongBaoDto>
{
    public async Task<HopThongBaoDto> Handle(LayThongBaoCuaToiQuery request, CancellationToken ct)
    {
        if (currentUser.UserId is not { } uid) return new HopThongBaoDto(0, []);

        var cuaToi = db.MocTienDos.Where(m => m.NguoiNhanId == uid && m.GuiThongBao);

        var muc = await cuaToi
            // Chỉ mốc cao nhất đã báo mới là việc chờ — cùng quy tắc với tab thống kê.
            .Select(m => new
            {
                Moc = m,
                CanCham = m.LichSuChamSocId == null && !db.MocTienDos.Any(c =>
                    c.LopHocId == m.LopHocId && c.HocVienId == m.HocVienId
                    && c.GuiThongBao && c.Moc > m.Moc)
            })
            // Việc chờ lên trước — nếu không, việc cũ trôi khỏi 50 dòng đầu.
            .OrderByDescending(x => x.CanCham)
            .ThenByDescending(x => x.Moc.ThoiDiemDat)
            .Take(50)
            .Select(x => new ThongBaoTienDoDto(
                x.Moc.Id, x.Moc.Moc, x.Moc.ThoiDiemDat, x.Moc.HocVien.HoTen, x.Moc.LopHoc.Ten,
                x.Moc.SoBuoiDaDay, x.Moc.TongSoBuoi, x.Moc.SoBuoiCoMat,
                x.Moc.KhachHangId, x.Moc.DaDocLuc != null, x.Moc.LichSuChamSocId != null,
                x.CanCham))
            .ToListAsync(ct);

        return new HopThongBaoDto(await cuaToi.CountAsync(m => m.DaDocLuc == null, ct), muc);
    }
}

/// <summary>`Id = null` = đánh dấu tất cả. Chỉ đụng được thông báo của chính mình.</summary>
public record DanhDauDaDocCommand(Guid? Id) : IRequest;

public class DanhDauDaDocHandler(IAppDbContext db, ICurrentUser currentUser)
    : IRequestHandler<DanhDauDaDocCommand>
{
    public async Task Handle(DanhDauDaDocCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is not { } uid) throw new AppException(MaLoi.ChuaXacThuc);

        var ds = await db.MocTienDos
            .Where(m => m.NguoiNhanId == uid && m.DaDocLuc == null
                        && (request.Id == null || m.Id == request.Id))
            .ToListAsync(ct);

        foreach (var m in ds) m.DaDocLuc = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}

// ---------- Thống kê tiến độ học (trong Thống kê CRM) ----------

public record DongTienDoDto(
    Guid LopHocId, string TenLop, Guid HocVienId, string TenHocVien,
    Guid? KhachHangId, Guid? NguoiPhuTrachId, string? TenNguoiPhuTrach,
    int DaDay, int Tong, int CoMat, int PhanTram,
    /// <summary>Mốc cao nhất đã báo mà chưa chăm; null = không còn việc chờ.</summary>
    Guid? MocChoChamId, int? MocChoCham);

public record NhomTienDoDto(int Tu, int SoHocVien);
public record ChamSocTheoMocDto(int Moc, int DaBao, int DaCham);
public record MucChonDto(Guid Id, string Ten);

public record ThongKeTienDoDto(
    List<NhomTienDoDto> Nhom, List<ChamSocTheoMocDto> TheoMoc, List<DongTienDoDto> Dong,
    List<MucChonDto> DanhSachNguoiPhuTrach, List<MucChonDto> DanhSachLop,
    List<MucChonDto> DanhSachKhoa);

public record LayThongKeTienDoQuery(Guid? NguoiPhuTrachId, Guid? LopHocId, Guid? KhoaHocId)
    : IRequest<ThongKeTienDoDto>;

public class LayThongKeTienDoHandler(IAppDbContext db)
    : IRequestHandler<LayThongKeTienDoQuery, ThongKeTienDoDto>
{
    public async Task<ThongKeTienDoDto> Handle(LayThongKeTienDoQuery r, CancellationToken ct)
    {
        var ghiDanh = await db.LopHocHocViens
            .Where(h => h.TrangThai == TrangThaiHocVienTrongLop.DangHoc
                        && h.LopHoc.TrangThai != TrangThaiLopHoc.DaHuy)
            .Select(h => new
            {
                h.LopHocId, TenLop = h.LopHoc.Ten, h.HocVienId, TenHocVien = h.HocVien.HoTen
            })
            .ToListAsync(ct);

        var lopIds = ghiDanh.Select(g => g.LopHocId).Distinct().ToList();
        var hvIds = ghiDanh.Select(g => g.HocVienId).Distinct().ToList();

        var khoa = await db.LopHocKhoaHocs
            .Where(k => lopIds.Contains(k.LopHocId))
            .Select(k => new { k.LopHocId, k.KhoaHocId, k.KhoaHoc.Ten })
            .ToListAsync(ct);

        var khach = (await db.KhachHangs
                .Where(k => k.NguoiDungId != null && hvIds.Contains(k.NguoiDungId.Value))
                .OrderBy(k => k.CreatedAt)
                .Select(k => new { NguoiDungId = k.NguoiDungId!.Value, k.Id, k.CreatedById })
                .ToListAsync(ct))
            .GroupBy(k => k.NguoiDungId)
            .ToDictionary(g => g.Key, g => g.First());

        var idSale = khach.Values.Where(k => k.CreatedById != null)
            .Select(k => k.CreatedById!.Value).Distinct().ToList();
        var tenSale = await db.NguoiDungs.Where(n => idSale.Contains(n.Id))
            .ToDictionaryAsync(n => n.Id, n => n.HoTen, ct);

        var tienDo = await GhiNhanMocTienDo.Tinh(db, lopIds, ct);

        var moc = await db.MocTienDos
            .Where(m => lopIds.Contains(m.LopHocId) && m.GuiThongBao)
            .Select(m => new
            {
                m.Id, m.LopHocId, m.HocVienId, m.Moc, DaCham = m.LichSuChamSocId != null
            })
            .ToListAsync(ct);

        var dong = ghiDanh
            // Lớp chưa có buổi nào thì không có tiến độ để thống kê.
            .Where(g => tienDo[g.LopHocId].Tong > 0)
            .Select(g =>
            {
                var td = tienDo[g.LopHocId];
                var k = khach.GetValueOrDefault(g.HocVienId);
                // Chỉ mốc cao nhất: đã chăm ở 50% thì việc 25% bỏ lỡ không còn ý nghĩa.
                var cuoi = moc.Where(m => m.LopHocId == g.LopHocId && m.HocVienId == g.HocVienId)
                    .MaxBy(m => m.Moc);
                var cho = cuoi is { DaCham: false } ? cuoi : null;
                return new DongTienDoDto(
                    g.LopHocId, g.TenLop, g.HocVienId, g.TenHocVien,
                    k?.Id, k?.CreatedById,
                    k?.CreatedById is { } s ? tenSale.GetValueOrDefault(s) : null,
                    td.DaDay, td.Tong, td.CoMat.GetValueOrDefault(g.HocVienId),
                    td.DaDay * 100 / td.Tong,
                    cho?.Id, cho?.Moc);
            })
            .Where(d => r.NguoiPhuTrachId == null || d.NguoiPhuTrachId == r.NguoiPhuTrachId)
            .Where(d => r.LopHocId == null || d.LopHocId == r.LopHocId)
            .Where(d => r.KhoaHocId == null
                        || khoa.Any(k => k.LopHocId == d.LopHocId && k.KhoaHocId == r.KhoaHocId))
            .OrderByDescending(d => d.PhanTram).ThenBy(d => d.TenHocVien)
            .ToList();

        var cap = dong.Select(d => (d.LopHocId, d.HocVienId)).ToHashSet();
        var mocLoc = moc.Where(m => cap.Contains((m.LopHocId, m.HocVienId))).ToList();

        // Nhóm theo số buổi thật (không theo phần trăm đã làm tròn) để khớp với mốc đã báo.
        int Nhom(DongTienDoDto d) =>
            MocTienDo.CacMoc.LastOrDefault(m => MocTienDo.DaDat(d.DaDay, d.Tong, m));

        return new ThongKeTienDoDto(
            new[] { 0 }.Concat(MocTienDo.CacMoc)
                .Select(tu => new NhomTienDoDto(tu, dong.Count(d => Nhom(d) == tu))).ToList(),
            MocTienDo.CacMoc.Select(m => new ChamSocTheoMocDto(
                m, mocLoc.Count(x => x.Moc == m), mocLoc.Count(x => x.Moc == m && x.DaCham)))
                .ToList(),
            dong,
            tenSale.Select(x => new MucChonDto(x.Key, x.Value)).OrderBy(x => x.Ten).ToList(),
            ghiDanh.Select(g => new MucChonDto(g.LopHocId, g.TenLop)).Distinct()
                .OrderBy(x => x.Ten).ToList(),
            khoa.Select(k => new MucChonDto(k.KhoaHocId, k.Ten)).Distinct()
                .OrderBy(x => x.Ten).ToList());
    }
}
