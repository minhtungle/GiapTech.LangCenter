# Tiến độ học theo mốc

## FR-33 — Mốc tiến độ, thông báo cho người phụ trách, thống kê

Chốt với chủ sản phẩm ngày 24/12/2026. Mục tiêu: người bán biết học viên đang học tới đâu và
chăm đúng lúc.

### Cách tính

| | |
|---|---|
| Mẫu số | Số buổi của **lớp**, không tính buổi huỷ |
| Tử số | Buổi **đã dạy**: đã chốt, hoặc đã tới giờ và giáo viên / quản trị đã điểm danh |
| Mốc | 25 · 50 · 75 · 100%, đạt khi `đã dạy × 100 >= mốc × tổng` (làm tròn lên số buổi) |
| Chuyên cần | Số buổi có mặt / đi muộn — hiện kèm, **không** dùng để tính mốc |

Lưu điểm danh không tự chốt buổi, nên chỉ đếm buổi đã chốt thì có thể không bao giờ báo.
Học viên tự khai không làm buổi thành "đã dạy".

Lớp mới xếp lịch **một phần** (ví dụ 8 trên 48 buổi) sẽ tính trên 8 buổi — cần xếp đủ lịch.

### Khi nào ghi mốc

Ngay sau khi lưu điểm danh, chốt buổi, đổi trạng thái, huỷ hoặc xoá buổi. Chỉ học viên đang
học trong lớp. Mỗi (lớp, học viên, mốc) **một lần** (`UNIQUE`), mở lại buổi rồi chốt lại không
báo trùng; mốc đã ghi không bị rút khi thêm buổi.

Vượt nhiều mốc cùng lúc thì chỉ mốc cao nhất được báo. Các mốc đã qua của lớp đang chạy lúc
triển khai được migration ghi nhận im lặng.

### Ai nhận

Người mang khách về (`KHACH_HANG.created_by_id`) — cùng quy ước với doanh số ở FR-28. Học
viên không nối với khách hàng nào thì có mốc nhưng không ai nhận.

### Hộp thông báo và việc cần chăm

Chuông ở đầu trang (người có `KhachHang.Xem`), hỏi lại mỗi 30 giây. Bấm một thông báo mở tab
Lịch sử chăm sóc với form điền sẵn gợi ý theo mốc và trạng thái *Đã mua*. **Không** tự ghi
lịch sử chăm sóc: lưu form thì mốc mới tính là đã chăm; xoá lần chăm sóc thì việc quay lại.

Chỉ mốc cao nhất đã báo mới là việc chờ. Mốc thấp bị vượt qua mà chưa chăm thì không còn nhãn
*Chờ chăm*, bấm vào chỉ mở lịch sử chăm sóc, không điền sẵn.

`GET /api/v1/toi/thong-bao` · `POST /api/v1/toi/thong-bao/{id}/da-doc` ·
`POST /api/v1/toi/thong-bao/da-doc-tat-ca` — chỉ dữ liệu của chính người gọi.

### Thống kê

Tab **Tiến độ học** trong Thống kê CRM (`ThongKeDoanhThu.Xem`, không có số tiền):
`GET /api/v1/thong-ke-crm/tien-do` — số học viên theo nhóm, số đã báo / đã chăm theo mốc, danh
sách lọc theo người phụ trách, khoá, lớp. Số liệu tính động từ buổi học; một học viên học hai
lớp đếm hai lần. Lớp huỷ hoặc chưa có buổi nào không được tính.
