# 2026-12-25

## Đã làm

Nhánh `feature/khoi-thanh-toan`: một khối **Thanh toán** dùng chung cho ghi đơn (màn Khách hàng,
màn Doanh thu) và bổ sung / sửa lần thu. Mô tả ở [crm.md](../06-nghiep-vu/crm.md).

## Quyết định

- Phát sinh từ một đơn thật: khoá 21,6 triệu, khách đóng một nửa, đơn báo *đã đóng đủ*. Nguyên
  nhân nhiều khả năng: ô **"Số tiền thu"** thực ra lưu thành số cam kết, còn ô *đã nhận đủ tiền*
  tích sẵn — gõ số khách vừa đóng vào đó là đơn thành đủ.
- Tách hai con số: **Giá chốt** (tự điền theo giá khoá) và **Số tiền đóng lần này** (để trống).
  Loại phương án điền sẵn số đóng bằng giá chốt: đúng là thứ đã gây lỗi.
- Ô *đã nhận đủ tiền* đổi thành **Miễn phần còn thiếu** — tên cũ đọc như "khách vừa trả đủ".
- API thêm trường, giữ `daThuDu` để không vỡ client cũ. Không đổi schema.

## Vướng mắc & phát hiện

- Ảnh lỗi E2E lộ ra: chưa chọn khoá mà khối đã báo "Đã đóng đủ". Đã sửa, có kiểm trong E2E.
- Đơn đã ghi sai **không tự sửa**; phải sửa giá chốt bằng nút bút chì.
- Workflow deploy vẫn đỏ vì hai test `NhanXetBuoiHocTests` có sẵn, nên merge không tự triển khai.

## Việc kế tiếp

- Sửa hai test đỏ để deploy chạy lại.
- Rà trên dữ liệu thật các đơn *đã đóng đủ* mà thấp hơn giá gốc.
