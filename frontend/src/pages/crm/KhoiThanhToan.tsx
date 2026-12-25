import { useTranslation } from 'react-i18next'
import { Button, Input, Label } from '@/components/ui'
import { SelectTimKiem } from '@/components/ui/SelectTimKiem'
import { CAC_PHUONG_THUC, tien, type DonViTien, type PhuongThucThanhToan } from './crmTypes'

/**
 * Khối "Thanh toán" dùng chung cho ghi đơn (hai màn) và bổ sung / sửa lần thu.
 *
 * Một component để nhãn, thứ tự và quy tắc không lệch nhau. Số tiền đóng **luôn để người nhập
 * gõ hoặc bấm "Đóng đủ"** — không điền sẵn, không tích sẵn: trước đây form ghi đơn tự coi là
 * đã thu đủ, nên gõ số khách vừa đóng vào ô giá thì đơn thành "đã đóng đủ".
 */
export function KhoiThanhToan({
  soTien,
  onSoTien,
  batBuoc = false,
  conPhaiDong,
  donVi,
  ngayThuMacDinh,
  phuongThuc,
  onPhuongThuc,
  ghiChu,
  onGhiChu,
  mien,
  onMien,
}: {
  soTien: string
  onSoTien: (v: string) => void
  /** Bổ sung thanh toán thì phải có số tiền; ghi đơn để trống được (khách chưa đóng). */
  batBuoc?: boolean
  /** Còn phải đóng TRƯỚC lần thu đang nhập. */
  conPhaiDong: number
  donVi: DonViTien
  /** Có giá trị thì hiện ô ngày thu (`name="ngayThu"`). Ghi đơn lấy ngày mua. */
  ngayThuMacDinh?: string
  phuongThuc: PhuongThucThanhToan
  onPhuongThuc: (v: PhuongThucThanhToan) => void
  ghiChu: string
  onGhiChu: (v: string) => void
  mien: boolean
  onMien: (v: boolean) => void
}) {
  const { t } = useTranslation()
  const so = Number(soTien) || 0
  // Làm tròn 2 số lẻ: ngoại tệ có xu, phép trừ dấu phẩy động ra 0.0000001.
  const con = Math.round((conPhaiDong - so) * 100) / 100

  return (
    <fieldset className="grid gap-3 rounded-md border border-border p-3">
      <legend className="px-1 text-sm font-semibold">{t('thanhToan.tieuDe')}</legend>

      <div>
        <Label htmlFor="soTienDong">
          {t('thanhToan.soTienLanNay')}
          {batBuoc && ' *'}
        </Label>
        <div className="flex gap-2">
          <Input
            id="soTienDong"
            type="number"
            min={batBuoc ? 0.01 : 0}
            max={Math.max(0, conPhaiDong)}
            step="0.01"
            required={batBuoc}
            value={soTien}
            onChange={(e) => onSoTien(e.target.value)}
          />
          <Button
            type="button"
            variant="outline"
            className="shrink-0"
            disabled={conPhaiDong <= 0}
            onClick={() => onSoTien(String(conPhaiDong))}
          >
            {t('thanhToan.dongDu')}
          </Button>
        </div>
        <p
          className={`mt-1 text-xs ${con < 0 ? 'text-destructive' : 'text-muted-foreground'}`}
          aria-live="polite"
        >
          {/* Chưa có giá và chưa nhập gì thì im lặng — không báo "đã đóng đủ" cho đơn trống. */}
          {con > 0
            ? t('thanhToan.conThieu', { so: tien(con, donVi) })
            : con < 0
              ? t('thanhToan.vuot', { so: tien(-con, donVi) })
              : conPhaiDong > 0 && t('thanhToan.daDu')}
        </p>
      </div>

      {ngayThuMacDinh !== undefined && (
        <div>
          <Label htmlFor="ngayThu">{t('chiTietKhach.ngayThu')} *</Label>
          <Input id="ngayThu" name="ngayThu" type="date" required defaultValue={ngayThuMacDinh} />
        </div>
      )}

      <div>
        <Label htmlFor="ptThu">{t('khachHang.phuongThuc')}</Label>
        <SelectTimKiem
          id="ptThu"
          luaChon={CAC_PHUONG_THUC.map((p) => ({
            giaTri: p,
            nhan: t(`phuongThucThanhToan.${p}`),
          }))}
          giaTri={phuongThuc}
          onDoi={(v) => onPhuongThuc((v as PhuongThucThanhToan) ?? 'ChuyenKhoan')}
          choPhepXoa={false}
        />
      </div>

      <div>
        <Label htmlFor="ghiChuThu">{t('thanhToan.ghiChu')}</Label>
        <Input id="ghiChuThu" value={ghiChu} onChange={(e) => onGhiChu(e.target.value)} />
      </div>

      {/* Đã tích thì luôn hiện, kể cả khi không còn thiếu — giấu đi là giấu dữ liệu đang lưu. */}
      {so > 0 && (con > 0 || mien) && (
        <div>
          <label className="flex items-center gap-2 text-sm">
            <input
              type="checkbox"
              className="h-4 w-4 accent-[hsl(var(--primary))]"
              checked={mien}
              onChange={(e) => onMien(e.target.checked)}
            />
            {t('thanhToan.mien')}
          </label>
          <p className="mt-1 text-xs text-muted-foreground">{t('thanhToan.mienGoiY')}</p>
        </div>
      )}
    </fieldset>
  )
}
