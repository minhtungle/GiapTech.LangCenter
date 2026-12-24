import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import { api } from '@/lib/api'
import {
  Badge, Card, CardContent, Label, Table, Td, Th, TrangTrong,
} from '@/components/ui'
import { SelectTimKiem } from '@/components/ui/SelectTimKiem'
import { OSo } from '@/components/bieu-do'

interface MucChon { id: string; ten: string }
interface Dong {
  lopHocId: string
  tenLop: string
  hocVienId: string
  tenHocVien: string
  khachHangId: string | null
  tenNguoiPhuTrach: string | null
  daDay: number
  tong: number
  coMat: number
  phanTram: number
  mocChoChamId: string | null
  mocChoCham: number | null
}
interface ThongKeTienDoDto {
  nhom: { tu: number; soHocVien: number }[]
  theoMoc: { moc: number; daBao: number; daCham: number }[]
  dong: Dong[]
  danhSachNguoiPhuTrach: MucChon[]
  danhSachLop: MucChon[]
  danhSachKhoa: MucChon[]
}

const KHOANG: Record<number, string> = {
  0: '0–24%', 25: '25–49%', 50: '50–74%', 75: '75–99%', 100: '100%',
}

/** FR-33 — thống kê tiến độ học: số hiện tại, tính động từ buổi học. */
export function ThongKeTienDo() {
  const { t } = useTranslation()
  const [nguoi, setNguoi] = useState<string | null>(null)
  const [lop, setLop] = useState<string | null>(null)
  const [khoa, setKhoa] = useState<string | null>(null)

  const { data, isLoading } = useQuery({
    queryKey: ['thong-ke-tien-do', nguoi, lop, khoa],
    queryFn: async () =>
      (await api.get<ThongKeTienDoDto>('/thong-ke-crm/tien-do', {
        params: {
          nguoiPhuTrachId: nguoi ?? undefined,
          lopHocId: lop ?? undefined,
          khoaHocId: khoa ?? undefined,
        },
      })).data,
  })

  const loc = (
    id: string, nhan: string, giaTri: string | null, ds: MucChon[] | undefined,
    onDoi: (v: string | null) => void,
  ) => (
    <div className="w-56">
      <Label htmlFor={id}>{nhan}</Label>
      <SelectTimKiem
        id={id}
        giaTri={giaTri}
        luaChon={(ds ?? []).map((m) => ({ giaTri: m.id, nhan: m.ten }))}
        onDoi={(v) => onDoi(v ?? null)}
      />
    </div>
  )

  return (
    <div className="grid gap-4">
      <div className="flex flex-wrap items-end gap-3">
        {loc('td-sale', t('tienDo.nguoiPhuTrach'), nguoi, data?.danhSachNguoiPhuTrach, setNguoi)}
        {loc('td-khoa', t('tienDo.khoaHoc'), khoa, data?.danhSachKhoa, setKhoa)}
        {loc('td-lop', t('tienDo.lop'), lop, data?.danhSachLop, setLop)}
      </div>

      {isLoading || !data ? (
        <TrangTrong thongDiep={t(isLoading ? 'chung.dangTai' : 'loi.LOI_HE_THONG')} />
      ) : (
        <>
          <div className="grid gap-3 sm:grid-cols-3 lg:grid-cols-5">
            {data.nhom.map((n) => (
              <OSo key={n.tu} nhan={KHOANG[n.tu]} giaTri={String(n.soHocVien)} />
            ))}
          </div>

          <Card>
            <CardContent className="flex flex-wrap gap-x-6 gap-y-2 pt-6 text-sm">
              {data.theoMoc.map((m) => (
                <span key={m.moc}>
                  <strong>{m.moc}%</strong>{' '}
                  {t('tienDo.theoMoc', {
                    bao: m.daBao, cham: m.daCham, cho: m.daBao - m.daCham,
                  })}
                </span>
              ))}
            </CardContent>
          </Card>

          {data.dong.length === 0 ? (
            <TrangTrong thongDiep={t('tienDo.trong')} />
          ) : (
            <Table>
              <thead>
                <tr>
                  <Th>{t('tienDo.hocVien')}</Th>
                  <Th>{t('tienDo.lop')}</Th>
                  <Th>{t('tienDo.nguoiPhuTrach')}</Th>
                  <Th className="text-right">{t('tienDo.tienDo')}</Th>
                  <Th className="text-right">{t('tienDo.coMat')}</Th>
                  <Th>{t('tienDo.chamSoc')}</Th>
                </tr>
              </thead>
              <tbody>
                {data.dong.map((d) => (
                  <tr key={`${d.lopHocId}-${d.hocVienId}`} className="hover:bg-muted/40">
                    <Td>
                      {d.khachHangId ? (
                        <Link
                          className="text-primary hover:underline"
                          to={`/crm/khach-hang/${d.khachHangId}?tab=cham-soc`
                            + (d.mocChoChamId
                              ? `&moc=${d.mocChoChamId}&phanTram=${d.mocChoCham}` : '')}
                        >
                          {d.tenHocVien}
                        </Link>
                      ) : d.tenHocVien}
                    </Td>
                    <Td>{d.tenLop}</Td>
                    <Td className="text-muted-foreground">{d.tenNguoiPhuTrach ?? '—'}</Td>
                    <Td className="text-right font-medium">
                      {d.phanTram}% ({d.daDay}/{d.tong})
                    </Td>
                    <Td className="text-right">{d.coMat}/{d.daDay}</Td>
                    <Td>
                      {d.mocChoCham ? (
                        <Badge variant="cho">
                          {t('tienDo.choChamMoc', { moc: d.mocChoCham })}
                        </Badge>
                      ) : '—'}
                    </Td>
                  </tr>
                ))}
              </tbody>
            </Table>
          )}
        </>
      )}
    </div>
  )
}
