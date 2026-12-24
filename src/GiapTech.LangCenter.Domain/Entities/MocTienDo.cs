using GiapTech.LangCenter.Domain.Common;

namespace GiapTech.LangCenter.Domain.Entities;

/// <summary>
/// MOC_TIEN_DO — một học viên trong một lớp đã đạt một mốc tiến độ (FR-33).
///
/// Một dòng mang ba vai: **vết đã đạt mốc** (UNIQUE chặn báo trùng), **thông báo** trong hộp
/// thư của người phụ trách, và **việc cần chăm** (xong khi có <see cref="LichSuChamSocId"/>).
///
/// Các con số buổi là ảnh chụp lúc đạt mốc. Tiến độ HIỆN TẠI luôn tính lại từ buổi học.
/// </summary>
public class MocTienDo : TenantEntity
{
    public static readonly int[] CacMoc = [25, 50, 75, 100];

    public Guid LopHocId { get; set; }
    public LopHoc LopHoc { get; set; } = null!;

    public Guid HocVienId { get; set; }
    public NguoiDung HocVien { get; set; } = null!;

    public int Moc { get; set; }
    public DateTimeOffset ThoiDiemDat { get; set; }
    public int SoBuoiDaDay { get; set; }
    public int TongSoBuoi { get; set; }
    public int SoBuoiCoMat { get; set; }

    /// <summary>null = học viên không nối với khách hàng CRM nào.</summary>
    public Guid? KhachHangId { get; set; }
    public KhachHang? KhachHang { get; set; }

    /// <summary>Người mang khách về (`KHACH_HANG.CreatedById`) tại lúc đạt mốc.</summary>
    public Guid? NguoiNhanId { get; set; }
    public NguoiDung? NguoiNhan { get; set; }

    /// <summary>
    /// false = chỉ ghi nhận, không báo và không tạo việc: mốc đã qua trước khi có tính năng,
    /// hoặc bị vượt cùng lúc với một mốc cao hơn.
    /// </summary>
    public bool GuiThongBao { get; set; }

    public DateTimeOffset? DaDocLuc { get; set; }

    public Guid? LichSuChamSocId { get; set; }
    public LichSuChamSoc? LichSuChamSoc { get; set; }

    /// <summary>Đạt mốc khi `đã dạy / tổng >= mốc%` — tương đương làm tròn LÊN số buổi.</summary>
    public static bool DaDat(int daDay, int tong, int moc) => tong > 0 && daDay * 100 >= moc * tong;
}
