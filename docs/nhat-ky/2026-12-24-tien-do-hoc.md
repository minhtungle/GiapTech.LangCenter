# 2026-12-24

## Đã làm

Commit `a334722` trên nhánh `feature/tien-do-hoc`.

- **FR-33 Tiến độ học**: mốc 25/50/75/100%, chuông thông báo, việc cần chăm gắn với lịch sử
  chăm sóc, tab thống kê trong CRM. Mô tả: [tien-do-hoc.md](../06-nghiep-vu/tien-do-hoc.md).
- **Sửa số cam kết của đơn** ở tab Lịch sử đơn hàng (`PUT /api/v1/doanh-thu/{id}/cam-ket`).

## Quyết định

- Thông báo nằm **trong ứng dụng** (chuông, tải lại mỗi 30 giây), không gửi email.
- "Sale phụ trách" = người mang khách về (`KHACH_HANG.CreatedById`).
- Tiến độ tính theo **lớp**: buổi đã dạy trên tổng buổi không huỷ. Học viên vào muộn theo tiến
  độ của lớp.
- Đạt mốc sinh ra **việc cần chăm**, không tự ghi lịch sử chăm sóc — lịch sử chỉ chứa lần chăm
  có thật.
- Nhảy qua nhiều mốc một lúc thì chỉ báo mốc cao nhất.
- Migration ghi nhận các mốc lớp đang chạy đã qua mà **không gửi thông báo**, tránh một loạt
  thông báo cũ khi triển khai.
- Muốn đổi "đã đóng đủ" thì **sửa số cam kết**, trạng thái vẫn suy ra từ số tiền.

## Vướng mắc & phát hiện

- Lớp tạo qua API vẫn ở trạng thái `Nhap` dù đã dạy, nên thống kê lọc bỏ `Nhap` ra rỗng.
  Chỉ loại lớp đã huỷ và lớp chưa có lịch.
- Bấm thông báo hiện toast "Đã lưu" do `MutationCache` chung; mutation đánh dấu đã đọc cần
  `meta: { tuBao: true }`.
- Hai test `NhanXetBuoiHocTests` đỏ sẵn trên `51c6763`, không phải do đợt này.
- **Giới hạn**: lớp mới xếp một phần lịch thì phần trăm tính trên số buổi đã xếp. Mốc thấp bị
  mốc cao hơn vượt qua thì không còn là việc chờ (đã sửa cho khớp giữa chuông và thống kê).
- Đơn có lần thu tích "Đã nhận đủ tiền" thì nâng cam kết vẫn hiện đủ, cho đến khi bỏ tích.
- E2E: 57 qua, 10 đỏ. Chạy lại đúng các tệp đỏ trên `main` thì cũng đỏ đúng 10 test đó.
- Giao diện sửa cam kết đã thử trên trình duyệt: đơn chuyển sang *Đã đóng đủ*.
- **Chưa kiểm**: dữ liệu thật xem người phụ trách có đúng là sale hay là người nhập.

## Việc kế tiếp

- Duyệt và merge PR #2.
- Trước khi triển khai: sao lưu DB, chạy migration `ThemMocTienDo`, rà người phụ trách và
  quyền (`KhachHang`, `ThongKeDoanhThu.Xem`) của nhóm sale.
