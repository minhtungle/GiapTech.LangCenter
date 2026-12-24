import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import { useNavigate } from 'react-router-dom'
import { Bell } from 'lucide-react'
import { api } from '@/lib/api'
import { Badge, Button } from '@/components/ui'
import { cn } from '@/lib/utils'

interface ThongBao {
  id: string
  moc: number
  thoiDiemDat: string
  tenHocVien: string
  tenLop: string
  soBuoiDaDay: number
  tongSoBuoi: number
  soBuoiCoMat: number
  khachHangId: string | null
  daDoc: boolean
  daCham: boolean
  canCham: boolean
}

/** FR-33 — hộp thông báo tiến độ học. Hỏi lại mỗi 30 giây. */
export function ChuongThongBao() {
  const { t, i18n } = useTranslation()
  const navigate = useNavigate()
  const qc = useQueryClient()
  const [mo, setMo] = useState(false)

  const { data } = useQuery({
    queryKey: ['thong-bao'],
    queryFn: async () =>
      (await api.get<{ chuaDoc: number; muc: ThongBao[] }>('/toi/thong-bao')).data,
    refetchInterval: 30_000,
  })

  const lamMoi = () => qc.invalidateQueries({ queryKey: ['thong-bao'] })
  const docMot = useMutation({
    mutationFn: (id: string) => api.post(`/toi/thong-bao/${id}/da-doc`),
    onSuccess: lamMoi,
    // Đánh dấu đã đọc không phải "lưu" dưới mắt người dùng — không hiện toast.
    meta: { tuBao: true },
  })
  const docHet = useMutation({
    mutationFn: () => api.post('/toi/thong-bao/da-doc-tat-ca'),
    onSuccess: lamMoi,
    // Đánh dấu đã đọc không phải "lưu" dưới mắt người dùng — không hiện toast.
    meta: { tuBao: true },
  })

  const chuaDoc = data?.chuaDoc ?? 0

  const chon = (m: ThongBao) => {
    if (!m.daDoc) docMot.mutate(m.id)
    setMo(false)
    if (m.khachHangId)
      navigate(
        `/crm/khach-hang/${m.khachHangId}?tab=cham-soc`
          + (m.canCham ? `&moc=${m.id}&phanTram=${m.moc}` : ''),
      )
  }

  return (
    <div className="relative ml-auto">
      <Button
        variant="ghost"
        size="sm"
        onClick={() => setMo((v) => !v)}
        aria-label={t('thongBao.tieuDe')}
        aria-expanded={mo}
        title={t('thongBao.tieuDe')}
      >
        <Bell className="h-4 w-4" />
        {chuaDoc > 0 && (
          <span className="rounded-full bg-primary px-1.5 text-[11px] font-semibold text-primary-foreground">
            {chuaDoc > 99 ? '99+' : chuaDoc}
          </span>
        )}
      </Button>

      {mo && (
        <>
          <div className="fixed inset-0 z-40" onClick={() => setMo(false)} aria-hidden />
          <div className="absolute right-0 top-full z-50 mt-1 w-[min(24rem,calc(100vw-1.5rem))] overflow-hidden rounded-md border border-border bg-background shadow-lg">
            <div className="flex items-center justify-between border-b border-border px-3 py-2">
              <span className="text-sm font-semibold">{t('thongBao.tieuDe')}</span>
              {chuaDoc > 0 && (
                <Button variant="ghost" size="sm" onClick={() => docHet.mutate()}>
                  {t('thongBao.docTatCa')}
                </Button>
              )}
            </div>
            <ul className="max-h-[60vh] overflow-y-auto">
              {(data?.muc.length ?? 0) === 0 && (
                <li className="px-3 py-6 text-center text-sm text-muted-foreground">
                  {t('thongBao.trong')}
                </li>
              )}
              {data?.muc.map((m) => (
                <li key={m.id} className="border-b border-border last:border-0">
                  <button
                    type="button"
                    onClick={() => chon(m)}
                    className={cn(
                      'block w-full px-3 py-2 text-left text-sm hover:bg-muted',
                      !m.daDoc && 'bg-primary/5 font-medium',
                    )}
                  >
                    <span className="block">
                      {t('thongBao.noiDung', {
                        hocVien: m.tenHocVien, moc: m.moc, lop: m.tenLop,
                      })}
                    </span>
                    <span className="mt-0.5 flex flex-wrap items-center gap-2 text-xs font-normal text-muted-foreground">
                      {t('thongBao.chiTiet', {
                        da: m.soBuoiDaDay, tong: m.tongSoBuoi, coMat: m.soBuoiCoMat,
                      })}
                      {' · '}
                      {new Date(m.thoiDiemDat).toLocaleDateString(i18n.language)}
                      {(m.daCham || m.canCham) && (
                        <Badge variant={m.daCham ? 'ok' : 'cho'}>
                          {t(m.daCham ? 'tienDo.daCham' : 'tienDo.choCham')}
                        </Badge>
                      )}
                    </span>
                  </button>
                </li>
              ))}
            </ul>
          </div>
        </>
      )}
    </div>
  )
}
