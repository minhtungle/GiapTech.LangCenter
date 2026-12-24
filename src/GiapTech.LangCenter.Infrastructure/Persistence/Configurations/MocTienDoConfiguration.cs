using GiapTech.LangCenter.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GiapTech.LangCenter.Infrastructure.Persistence.Configurations;

public class MocTienDoConfig : IEntityTypeConfiguration<MocTienDo>
{
    public void Configure(EntityTypeBuilder<MocTienDo> b)
    {
        b.ToTable("MOC_TIEN_DO");
        b.HasIndex(x => x.TenantId);

        // Mỗi mốc chỉ một lần cho một học viên trong một lớp (quy tắc #8).
        b.HasIndex(x => new { x.LopHocId, x.HocVienId, x.Moc })
            .IsUnique()
            .HasDatabaseName("ux_moc_tien_do_lop_hoc_vien_moc");

        // Hộp thông báo luôn lọc theo người nhận.
        b.HasIndex(x => x.NguoiNhanId);

        b.HasOne(x => x.LopHoc).WithMany()
            .HasForeignKey(x => x.LopHocId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.HocVien).WithMany()
            .HasForeignKey(x => x.HocVienId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.KhachHang).WithMany()
            .HasForeignKey(x => x.KhachHangId).OnDelete(DeleteBehavior.SetNull);
        b.HasOne(x => x.NguoiNhan).WithMany()
            .HasForeignKey(x => x.NguoiNhanId).OnDelete(DeleteBehavior.SetNull);
        // Xoá lần chăm sóc thì việc quay lại trạng thái chờ.
        b.HasOne(x => x.LichSuChamSoc).WithMany()
            .HasForeignKey(x => x.LichSuChamSocId).OnDelete(DeleteBehavior.SetNull);
    }
}
