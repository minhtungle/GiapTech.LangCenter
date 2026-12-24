using GiapTech.LangCenter.Application.Common.Interfaces;
using GiapTech.LangCenter.Domain.Entities;
using GiapTech.LangCenter.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GiapTech.LangCenter.Application.TienDo;

/// <summary>Tiến độ của một lớp: số buổi đã dạy, tổng số buổi, số buổi có mặt từng người.</summary>
public record TienDoLop(int DaDay, int Tong, Dictionary<Guid, int> CoMat);

public static class GhiNhanMocTienDo
{
    /// <summary>
    /// Tổng = mọi buổi không huỷ. Đã dạy = buổi đã chốt, hoặc đã tới giờ và có giáo viên /
    /// quản trị điểm danh (lưu điểm danh không tự chốt buổi). Học viên tự khai không tính.
    /// </summary>
    public static async Task<Dictionary<Guid, TienDoLop>> Tinh(
        IAppDbContext db, IReadOnlyCollection<Guid> lopIds, CancellationToken ct)
    {
        var bayGio = DateTimeOffset.UtcNow;

        var buoi = await db.BuoiHocs
            .Where(b => lopIds.Contains(b.LopHocId) && b.TrangThai != TrangThaiBuoiHoc.DaHuy)
            .Select(b => new
            {
                b.Id,
                b.LopHocId,
                DaDay = b.TrangThai == TrangThaiBuoiHoc.DaHoanThanh
                        || (b.BatDau <= bayGio
                            && b.DiemDanhs.Any(d => d.NguonGhiNhan != NguonDiemDanh.HocVienTuKhai))
            })
            .ToListAsync(ct);

        var idDaDay = buoi.Where(b => b.DaDay).Select(b => b.Id).ToList();

        var coMat = await db.DiemDanhs
            .Where(d => idDaDay.Contains(d.BuoiHocId)
                        && (d.TrangThaiChinhThuc == TrangThaiDiemDanh.CoMat
                            || d.TrangThaiChinhThuc == TrangThaiDiemDanh.DiMuon))
            .Select(d => new { d.BuoiHoc.LopHocId, d.HocVienId })
            .ToListAsync(ct);

        return lopIds.Distinct().ToDictionary(
            id => id,
            id => new TienDoLop(
                buoi.Count(b => b.LopHocId == id && b.DaDay),
                buoi.Count(b => b.LopHocId == id),
                coMat.Where(c => c.LopHocId == id)
                    .GroupBy(c => c.HocVienId)
                    .ToDictionary(g => g.Key, g => g.Count())));
    }

    /// <summary>
    /// Gọi SAU khi thay đổi buổi học / điểm danh đã được lưu. Ghi các mốc mới đạt; vượt nhiều
    /// mốc một lúc thì chỉ mốc cao nhất được báo.
    /// </summary>
    public static async Task ChoLop(IAppDbContext db, Guid lopHocId, CancellationToken ct)
    {
        var td = (await Tinh(db, [lopHocId], ct))[lopHocId];

        var cacMoc = MocTienDo.CacMoc.Where(m => MocTienDo.DaDat(td.DaDay, td.Tong, m)).ToList();
        if (cacMoc.Count == 0) return;

        var hocVien = await db.LopHocHocViens
            .Where(h => h.LopHocId == lopHocId && h.TrangThai == TrangThaiHocVienTrongLop.DangHoc)
            .Select(h => h.HocVienId)
            .ToListAsync(ct);

        var daCo = (await db.MocTienDos
                .Where(m => m.LopHocId == lopHocId)
                .Select(m => new { m.HocVienId, m.Moc })
                .ToListAsync(ct))
            .Select(m => (m.HocVienId, m.Moc))
            .ToHashSet();

        var khach = (await db.KhachHangs
                .Where(k => k.NguoiDungId != null && hocVien.Contains(k.NguoiDungId.Value))
                .OrderBy(k => k.CreatedAt)
                .Select(k => new { NguoiDungId = k.NguoiDungId!.Value, k.Id, k.CreatedById })
                .ToListAsync(ct))
            .GroupBy(k => k.NguoiDungId)
            .ToDictionary(g => g.Key, g => g.First());

        var moi = new List<MocTienDo>();
        foreach (var hv in hocVien)
        {
            var chuaCo = cacMoc.Where(m => !daCo.Contains((hv, m))).ToList();
            var k = khach.GetValueOrDefault(hv);

            foreach (var moc in chuaCo)
            {
                moi.Add(new MocTienDo
                {
                    LopHocId = lopHocId,
                    HocVienId = hv,
                    Moc = moc,
                    ThoiDiemDat = DateTimeOffset.UtcNow,
                    SoBuoiDaDay = td.DaDay,
                    TongSoBuoi = td.Tong,
                    SoBuoiCoMat = td.CoMat.GetValueOrDefault(hv),
                    KhachHangId = k?.Id,
                    NguoiNhanId = k?.CreatedById,
                    GuiThongBao = moc == cacMoc.Max()
                });
            }
        }

        if (moi.Count == 0) return;
        db.MocTienDos.AddRange(moi);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Hai người cùng lưu điểm danh một lớp: UNIQUE chặn bản thứ hai. Điểm danh đã lưu
            // xong nên không trả lỗi; gỡ khỏi context để lần lưu nhật ký sau không vấp lại.
            db.MocTienDos.RemoveRange(moi);
        }
    }
}
