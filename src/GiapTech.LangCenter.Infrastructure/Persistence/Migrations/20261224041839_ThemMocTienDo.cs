using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiapTech.LangCenter.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ThemMocTienDo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MOC_TIEN_DO",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    lop_hoc_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hoc_vien_id = table.Column<Guid>(type: "uuid", nullable: false),
                    moc = table.Column<int>(type: "integer", nullable: false),
                    thoi_diem_dat = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    so_buoi_da_day = table.Column<int>(type: "integer", nullable: false),
                    tong_so_buoi = table.Column<int>(type: "integer", nullable: false),
                    so_buoi_co_mat = table.Column<int>(type: "integer", nullable: false),
                    khach_hang_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nguoi_nhan_id = table.Column<Guid>(type: "uuid", nullable: true),
                    gui_thong_bao = table.Column<bool>(type: "boolean", nullable: false),
                    da_doc_luc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    lich_su_cham_soc_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    created_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by_id = table.Column<Guid>(type: "uuid", nullable: true),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_moc_tien_do", x => x.id);
                    table.ForeignKey(
                        name: "fk_moc_tien_do_khach_hang_khach_hang_id",
                        column: x => x.khach_hang_id,
                        principalTable: "KHACH_HANG",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_moc_tien_do_lich_su_cham_soc_lich_su_cham_soc_id",
                        column: x => x.lich_su_cham_soc_id,
                        principalTable: "LICH_SU_CHAM_SOC",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_moc_tien_do_lop_hoc_lop_hoc_id",
                        column: x => x.lop_hoc_id,
                        principalTable: "LOP_HOC",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_moc_tien_do_nguoi_dungs_created_by_id",
                        column: x => x.created_by_id,
                        principalTable: "NGUOI_DUNG",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_moc_tien_do_nguoi_dungs_hoc_vien_id",
                        column: x => x.hoc_vien_id,
                        principalTable: "NGUOI_DUNG",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_moc_tien_do_nguoi_dungs_nguoi_nhan_id",
                        column: x => x.nguoi_nhan_id,
                        principalTable: "NGUOI_DUNG",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_moc_tien_do_nguoi_dungs_updated_by_id",
                        column: x => x.updated_by_id,
                        principalTable: "NGUOI_DUNG",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "ix_moc_tien_do_created_by_id",
                table: "MOC_TIEN_DO",
                column: "created_by_id");

            migrationBuilder.CreateIndex(
                name: "ix_moc_tien_do_hoc_vien_id",
                table: "MOC_TIEN_DO",
                column: "hoc_vien_id");

            migrationBuilder.CreateIndex(
                name: "ix_moc_tien_do_khach_hang_id",
                table: "MOC_TIEN_DO",
                column: "khach_hang_id");

            migrationBuilder.CreateIndex(
                name: "ix_moc_tien_do_lich_su_cham_soc_id",
                table: "MOC_TIEN_DO",
                column: "lich_su_cham_soc_id");

            migrationBuilder.CreateIndex(
                name: "ix_moc_tien_do_nguoi_nhan_id",
                table: "MOC_TIEN_DO",
                column: "nguoi_nhan_id");

            migrationBuilder.CreateIndex(
                name: "ix_moc_tien_do_tenant_id",
                table: "MOC_TIEN_DO",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "ix_moc_tien_do_updated_by_id",
                table: "MOC_TIEN_DO",
                column: "updated_by_id");

            migrationBuilder.CreateIndex(
                name: "ux_moc_tien_do_lop_hoc_vien_moc",
                table: "MOC_TIEN_DO",
                columns: new[] { "lop_hoc_id", "hoc_vien_id", "moc" },
                unique: true);

            // Lớp đang chạy: ghi nhận IM LẶNG các mốc đã qua, để lần điểm danh kế tiếp không
            // bắn một loạt thông báo cũ. Chỉ INSERT vào bảng vừa tạo, không sửa dữ liệu nào.
            // Giá trị enum: buổi DaHoanThanh=1, DaHuy=2; học viên DangHoc=0; tự khai=0.
            migrationBuilder.Sql("""
                WITH buoi AS (
                    SELECT b.id, b.tenant_id, b.lop_hoc_id,
                           (b.trang_thai = 1 OR (b.bat_dau <= now() AND EXISTS (
                               SELECT 1 FROM "DIEM_DANH" d
                               WHERE d.buoi_hoc_id = b.id AND d.nguon_ghi_nhan <> 0))) AS da_day
                    FROM "BUOI_HOC" b
                    WHERE b.trang_thai <> 2
                ), lop AS (
                    SELECT tenant_id, lop_hoc_id, count(*) AS tong,
                           count(*) FILTER (WHERE da_day) AS da_day
                    FROM buoi GROUP BY tenant_id, lop_hoc_id
                )
                INSERT INTO "MOC_TIEN_DO" (
                    id, tenant_id, lop_hoc_id, hoc_vien_id, moc, thoi_diem_dat,
                    so_buoi_da_day, tong_so_buoi, so_buoi_co_mat, gui_thong_bao, created_at)
                SELECT gen_random_uuid(), l.tenant_id, l.lop_hoc_id, h.hoc_vien_id, m.moc, now(),
                       l.da_day, l.tong,
                       (SELECT count(*) FROM "DIEM_DANH" d JOIN buoi b ON b.id = d.buoi_hoc_id
                         WHERE b.da_day AND b.lop_hoc_id = l.lop_hoc_id
                           AND d.hoc_vien_id = h.hoc_vien_id
                           AND d.trang_thai_chinh_thuc IN (0, 2)),
                       false, now()
                FROM lop l
                JOIN "LOP_HOC_HOC_VIEN" h
                  ON h.lop_hoc_id = l.lop_hoc_id AND h.trang_thai = 0
                CROSS JOIN (VALUES (25), (50), (75), (100)) AS m(moc)
                WHERE l.da_day * 100 >= m.moc * l.tong;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MOC_TIEN_DO");
        }
    }
}
