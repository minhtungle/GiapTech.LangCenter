# CHANGELOG

Định dạng dựa theo [Keep a Changelog](https://keepachangelog.com/), phiên bản theo
[Semantic Versioning](https://semver.org/).

Bối cảnh chi tiết từng ngày: [`docs/nhat-ky/`](./docs/nhat-ky/README.md).
Tiến độ và lộ trình: [`docs/01-tong-quan/ke-hoach.md`](docs/01-tong-quan/ke-hoach.md).

## [Unreleased]

### Changed — Một khối "Thanh toán" cho ghi đơn và bổ sung thanh toán (25/12/2026)

- "Số tiền thu" đổi thành **Giá chốt** (và "Cam kết" đổi theo).
- Bỏ ô tích sẵn "Đã nhận đủ tiền": người bán nhập **số tiền đóng lần này** hoặc bấm **Đóng đủ**.
  Trước đó gõ số khách vừa đóng vào ô giá thì đơn thành "đã đóng đủ".
- API ghi đơn nhận thêm `soTienDaDong`, `ghiChuThu`, `xacNhanDuTien`; `daThuDu` vẫn dùng được.
- Không đổi schema, không sửa đơn đã có.

### Added — Tiến độ học theo mốc (FR-33, 24/12/2026)

Mốc 25/50/75/100% theo số buổi lớp đã dạy; chuông thông báo cho người mang khách về; việc cần
chăm gắn với lịch sử chăm sóc; tab Tiến độ học trong Thống kê CRM.

Migration `ThemMocTienDo` chỉ thêm bảng `MOC_TIEN_DO` và ghi nhận im lặng các mốc lớp đang
chạy đã qua — không sửa dữ liệu cũ.

### Added — Sửa số cam kết của đơn ở tab Lịch sử đơn hàng (24/12/2026)

Nút bút chì cạnh số cam kết; trạng thái đóng đủ / còn thiếu tự tính lại.
Endpoint mới `PUT /api/v1/doanh-thu/{id}/cam-ket`, không đổi schema.

### Security — Vá 2 lỗ hổng thư viện, rà soát toàn hệ thống (18/10/2026)

Rà soát lần 2 (lần 1 ngày 22/09 chỉ soi luồng đăng nhập; từ đó thêm email, phôi tài liệu,
ngôn ngữ — chưa thứ nào được rà).

**Đã vá:**

- `System.Security.Cryptography.Pkcs 10.0.0` → **10.0.13** (GHSA-846f-f764-76mx, CVSS 7.5).
  MimeKit kéo về. Rủi ro thực tế thấp vì dự án chỉ gửi SMTP, không xác minh chữ ký S/MIME —
  vẫn ghim để lần rà sau không đỏ.
- `axios 1.19.0` → **1.20.0**: 12 advisory, nhiều lỗi *prototype pollution* ở fetch adapter,
  mà axios xử lý mọi request của giao diện.

**Không tìm thấy** lỗ hổng cho phép đọc/ghi chéo trung tâm hay leo thang quyền. Kiểm bằng API
thật: token tenant A đọc/sửa/xoá dữ liệu tenant B đều **404**; không token **401**; tài khoản
thường gọi endpoint chủ hệ thống **404**; 12 lần đăng nhập sai thì từ lần 10 là **429**.

Chi tiết và hai nợ mang sang: `docs/02-kien-truc/ra-soat-bao-mat-dang-nhap.md`.

### Changed — Modal dựng lại theo chuẩn header · body · footer (11/10/2026)

Chủ sản phẩm chỉ ra cách làm đúng và nhận xét tôi đang **chắp vá**: `sticky bottom-0` chỉ là
mẹo giữ footer trong vùng cuộn, không phải cấu trúc đúng.

Dựng lại ba phần thật: header `shrink-0` · body `min-h-0 flex-1 overflow-y-auto` · footer
`shrink-0` **ngoài vùng cuộn**.

`min-h-0` là mấu chốt: trong flex column, con mặc định `min-height: auto` nên không co nhỏ
hơn nội dung — thiếu nó thì `overflow-y-auto` không bao giờ kích hoạt.

**`Modal` tự tách `<ModalChan>`** khỏi `children` rồi dựng làm anh em của body, nên 31 chỗ
gọi không phải sửa. Nút `type="submit"` bị tách khỏi `<form>` vẫn chạy nhờ `form="<id>"` —
thuộc tính chuẩn HTML5.

Phát hiện thêm: **20/30 file tự viết hàng nút** `<div className="flex justify-end gap-2">`
thay vì `<ModalChan>`, nên chỉ một phần ba modal có footer cố định. Đã chuyển hết 28 chỗ.

Kiểm: 4 màn đều 3 phần, footer ngoài vùng cuộn; cuộn 414px mà tiêu đề và nút đứng yên; tạo
được bản ghi qua form dài lẫn màn vừa chuyển đổi.

### Fixed — MỌI modal hiện cùng lúc, chồng lên nhau (11/10/2026)

Chủ sản phẩm báo "các modal đồng loạt lỗi hiển thị". Lỗi do chính thay đổi sticky
header/footer vài phút trước: tôi thêm class `flex` vào `<dialog>`.

`<dialog>` chưa mở có `display: none` **do trình duyệt đặt**. Class `flex` không điều kiện ghi
đè cái đó ⇒ mọi modal trong trang hiện cùng lúc. Đo được **2 dialog `display: flex` trong khi
0 cái có thuộc tính `open`**.

Nhìn ảnh thì tưởng "modal mất tiêu đề" — thực ra là hộp xác nhận của modal khác đang nằm đè
lên, che mất tiêu đề và nội dung bên dưới.

Sửa: `open:flex` thay `flex`. Kiểm 5 màn, tất cả đều 0 dialog hiện khi chưa mở.

Ghi thêm vào mục "⚠️ Sửa component DÙNG CHUNG": `<dialog>` + class `display` là bẫy riêng,
luôn dùng biến thể `open:`.

### Fixed — Tiêu đề và hàng nút của modal đứng yên khi cuộn (11/10/2026)

Chủ sản phẩm báo header/footer modal không cố định, kèm nhận xét **"bạn đang làm phần này lỗi
phần khác"**.

Lỗi này **có sẵn từ trước**, không do thay đổi hôm nay: cả `<dialog>` cuộn nên tiêu đề trôi
mất và nút Lưu phải cuộn xuống đáy mới bấm được. Nhưng việc tôi cho đường kẻ chân modal chạy
hết bề ngang làm nó đập vào mắt.

Đổi sang ba tầng: dialog `flex flex-col overflow-hidden` · tiêu đề `shrink-0` · thân
`flex-1 overflow-y-auto` · `ModalChan` `sticky bottom-0 bg-card`.

Chú thích cũ trong `Modal` cảnh báo *"KHÔNG dùng overflow-y-auto, sẽ cắt dropdown của
SelectTimKiem"* — **đã lạc hậu**: `SelectTimKiem` và `MenuThaoTac` nay dùng `position: fixed`
với toạ độ viewport. Kiểm lại trên trình duyệt trước khi đổi, và sửa luôn chú thích.

Đo: cuộn 438px mà tiêu đề đứng yên `top: 33`, nút Lưu `top: 583`. Dropdown Phòng ban mở trong
modal đã cuộn vẫn hiện đủ 7 mục, không bị cắt.

**Thêm mục "⚠️ Sửa component DÙNG CHUNG"** vào `docs/04-frontend/ui-ux-nguyen-tac.md`: bảng ba
sự cố liên tiếp (khoá cột bảng ⇒ menu bị đè ⇒ portal ⇒ bấm-ngoài sai) và bốn câu phải trả lời
trước khi sửa component có 30–50 nơi gọi.

### Changed — Bố cục modal cân đối ở mọi màn (11/10/2026)

Chủ sản phẩm báo "nhiều modal bố trí chưa cân đối". Đếm ra **77 khung lưới** trong các modal
dùng **6 mức gap khác nhau** — mỗi modal thưa dày một kiểu.

Sửa ở **component dùng chung**, không sửa 77 chỗ gọi: `Modal` đặt một mức `gap-4` cho mọi
form/lưới con, `ModalChan` cho đường kẻ chạy hết bề ngang và bỏ khe thừa, `NutLocThem` cho ô
lọc lẻ cuối cùng kéo hết hàng. Một chỗ sửa, mọi modal theo, form viết sau này tự đúng.

Hai phép đo chỉ ra lỗi mà nhìn ảnh không thấy rõ:

- Ô lẻ phải nhắm `div:last-of-type` chứ không `*:last-child` — dòng chú thích `<p>` ở cuối đã
  tự chiếm 2 cột nên nó mới là `last-child`, luật đầu tiên tôi viết nhắm trượt (ô lọc vẫn
  263px trong khi chú thích 542px).
- `LocDoiNhom` hard-code `w-48` làm hai ô đó hẹp hơn các ô cùng hàng (192px so với 263px).

Sau khi sửa: cả 4 ô lọc đều **263px**, ô lẻ **542px** lấp hết hàng.

### Added — Danh mục ngôn ngữ, lọc theo ngôn ngữ, bộ lọc gom vào modal (11/10/2026)

**Danh mục ngôn ngữ** (`/crm/ngon-ngu`): bảng `NGON_NGU` riêng, không enum — mỗi trung tâm
dạy một bộ ngôn ngữ khác nhau và bộ đó đổi theo thời gian. Khoá học và sản phẩm trỏ tới bằng
khoá ngoại, nên đổi tên là một lần ghi thay vì sửa mọi hàng.

`ngon_ngu_id` **nullable**: 52 khoá học hiện có giữ nguyên, chưa gắn, và lọc "Tất cả" vẫn thấy
(chốt với chủ sản phẩm — quy tắc #1).

**Lọc theo ngôn ngữ** ở màn Doanh thu và Khách hàng. Ngôn ngữ nằm ở *mặt hàng*, không ở đơn,
nên bộ lọc đi qua một cấp nữa; khách lọc được vì "có ít nhất một đơn thuộc ngôn ngữ đó".

Kiểm trên dữ liệu thật: gắn một khoá ⇒ doanh thu 1057 → 224 đơn, khách 939 → 201.

**Bộ lọc gom vào modal** (`NutLocThem`): panel cũ mở xuống đẩy bảng khỏi màn hình — bật lọc
xong phải cuộn mới thấy kết quả. Modal đè lên, đóng lại là bảng vẫn ở chỗ cũ. Vẫn giữ con số
trên nút vì đóng modal rồi thì không còn gì cho thấy đang lọc.

**Nút xoá hiện kèm lý do** thay vì ẩn hẳn (`MucThaoTac.khoa`): ẩn thì người dùng không biết
chức năng tồn tại và tự hỏi vì sao mục này xoá được còn mục kia thì không.

4 test mới. Kiểm bằng đột biến: bỏ nhánh lọc ngôn ngữ ⇒ test đỏ.

### Fixed — Rà soát toàn bộ: state cha đọng giữa hai lần mở form (11/10/2026)

Rà có hệ thống sau khi sửa lỗi modal, vì `key` chỉ dựng lại ô `defaultValue` — **state ở
component CHA nằm ngoài modal nên key không chạm tới**.

Quét 29 màn có `<Modal>`, so state mà `moSua` đặt với state mà đường "Thêm mới" đặt lại. Ra
một lỗi thật ở màn **Người dùng**: `PhongBan`, `ChucVu`, `Mxhs` chỉ được đặt khi SỬA, không
được xoá khi THÊM.

Dựng lại được: sửa một người, thêm một liên kết MXH, bấm Huỷ, mở "Thêm" ⇒ **dòng MXH của
người kia vẫn còn**, lưu là gán nhầm liên kết cho người mới.

Gom về một hàm `datLaiForm()` dùng cho cả hai đường, thay vì hai danh sách song song — đó
chính là cách chúng trôi khỏi nhau: đường "Thêm" đặt lại `TaoTaiKhoan`/`QuyenChon` nhưng quên
`PhongBan`/`ChucVu`/`Mxhs`, còn `moSua` thì ngược lại.

Các màn còn lại đã kiểm và **không dính**: `KhoaHoc`/`SanPham` đối xứng sẵn; `PhoiTaiLieu`
dùng `{mo && <Modal/>}` nên unmount thật; `moSo`/`hocVienChon` là state hiển thị, giữ lại là
đúng.

### Fixed — Modal sửa dùng lại dữ liệu của lần mở trước (11/10/2026)

Chủ sản phẩm báo màn Khoá học: danh sách ghi 7.275.000đ / 15 buổi nhưng modal hiện 0đ / 40
buổi — số của lần nhập trước đó.

`<Modal>` dựng bằng `<dialog>` nên đóng modal **không gỡ khỏi DOM**, chỉ đổi `open`. React chỉ
đọc `defaultValue` ở lần dựng đầu tiên ⇒ mọi ô uncontrolled giữ giá trị cũ. Nguy hiểm hơn cả
hiển thị sai: bấm Lưu là **ghi đè dữ liệu dòng này bằng số của dòng khác**.

Không riêng Khoá học — đếm ra **15+ màn, 70+ ô `defaultValue`** cùng dính.

Sửa trong chính `Modal` bằng `key` đổi theo số lần mở: một chỗ, mọi modal hưởng, form viết sau
này tự đúng. Đổi 70+ ô sang controlled hoặc gắn `key` ở 20+ nơi gọi đều dễ sót hơn.

`tsc`, `npm run build` và vitest đều xanh với lỗi này, nên canh bằng **E2E**
(`modal-dien-lai-du-lieu.spec.ts`). Kiểm bằng đột biến: bỏ `key` ⇒ test đỏ đúng triệu chứng
("Expected: Khoá Alpha, Received: Khoá Beta").

### Fixed — Xoá doanh thu nổ 500 (11/10/2026)

Chủ sản phẩm báo "xoá doanh thu đang gặp lỗi". Dựng lại được ngay: **HTTP 500
`LOI_HE_THONG`**, log là PostgreSQL `23503` vi phạm khoá ngoại
`fk_thu_tien_dang_ky_dang_ky_khoa_hoc_dang_ky_id`.

`THU_TIEN_DANG_KY → DANG_KY_KHOA_HOC` là `Restrict` **có chủ ý** (tiền không biến mất theo
đơn), nhưng `XoaDangKyHandler` không kiểm gì nên lệnh rơi thẳng xuống DB. Trên dữ liệu thật
1029/1056 đơn có lần thu ⇒ gần như **mọi** lệnh xoá đều 500.

Nay chặn ở handler với mã lỗi đọc được: `DON_HANG_DA_CO_LAN_THU`. Phát hiện thêm khoá ngoại
`Restrict` **thứ hai** (`YEU_CAU_XEP_LOP`) cũng nổ y hệt, hiếm gặp hơn nên lâu mới lộ —
chặn luôn bằng `DON_HANG_DA_GUI_XEP_LOP`.

**Không đổi sang Cascade**: cuốn theo sổ thu tiền là mất dấu vết tiền đã nhận, đúng thứ
`Restrict` dựng ra để chặn. Thông báo lỗi chỉ rõ phải xoá từng lần thu trước.

2 test mới, gồm chiều ngược "đơn chưa thu vẫn xoá được". Kiểm bằng đột biến: bỏ guard ⇒ đỏ.

### Added — Vòng xoay khi đang chạy, thông báo khi xong (11/10/2026)

Chủ sản phẩm báo: gửi mail trông như **treo máy**, và nhiều thao tác xong mà không biết có
thành công không.

**Đo trước khi sửa**: 58/65 lệnh ghi không báo gì khi xong — chỉ 7 lệnh có.

**Vòng xoay trên nút** (`<Button dangXuLy>`, 50 nút). Thanh tiến trình trên đỉnh màn đã có từ
22/09 nhưng mảnh 2px, chỉ hiện sau 250ms và nằm xa chỗ vừa bấm. Màn gửi mail thậm chí đã đổi
nhãn thành "Đang gửi…" mà vẫn bị đọc nhầm là treo — chữ tĩnh vẫn trông như đứng hình.
`dangXuLy` tự khoá nút, nên không thể quên `disabled` rồi bấm hai lần gửi hai email.

**Thông báo nổi** góc dưới phải, đặt ở `MutationCache` nên **một chỗ phủ mọi lệnh ghi** —
kể cả lệnh viết sau này. Nhãn suy từ phương thức HTTP (`delete` → "Đã xoá"), không bắt 19 lệnh
xoá tự khai. Màn đã có phản hồi riêng khai `meta: { tuBao: true }` để không nhận hai lời xác
nhận chồng nhau.

Với `prefers-reduced-motion`, vòng xoay quay chậm lại chứ không dừng hẳn — dừng hẳn thì nút
chỉ còn mờ đi, đúng trạng thái bị đọc nhầm là treo.

6 test mới (`thongBao.test.ts`). Kiểm bằng đột biến: bỏ `toLowerCase()` ⇒ test đỏ.

### Changed — Bảng rộng cuộn ngang thay vì bóp cột; khoá cột đầu và cột thao tác (10/10/2026)

Chủ sản phẩm đề nghị cho ẩn bớt cột + cuộn ngang + khoá cột. **Đo trước khi làm** và kết quả
đổi hướng giải pháp:

- **Cuộn ngang đã có sẵn** — `Table` bọc mọi bảng trong `overflow-x-auto` từ đầu.
- **Chỉ 1/29 bảng có ≥ 9 cột** (con số "14 cột" đếm ban đầu là sai: đó là hai bảng 6+8 cột
  trong cùng file Học phí).
- **Vấn đề thật**: bảng chỉ có `w-full` nên LUÔN vừa khung, cuộn ngang không bao giờ kích
  hoạt. Đo ở 1280px: bảng 972 trong khung 974 — không tràn, nhưng mọi cột bị bóp, "Hình thức
  thanh toán" vỡ 3 dòng, màn 900px chỉ thấy 4 dòng dữ liệu.

Nên **không làm cơ chế ẩn cột** (thêm state, thêm UI, thêm chỗ hỏng cho đúng một bảng) mà sửa
ba thứ rẻ hơn:

1. `Table` thêm `min-w-[56rem]` + `whitespace-nowrap` ⇒ bảng đạt bề rộng thật, hẹp hơn thì
   cuộn. Sau khi sửa: 1177px trong khung 972px, hàng 53px, **8 dòng** thay vì 4.
2. `Th`/`Td` nhận `dinh="dau"` / `dinh="cuoi"` để khoá cột — áp dụng cho **7 bảng ≥ 7 cột**.
   Màn Học phí đã thử rồi hoàn tác: cột cuối ở đó là trạng thái, không phải thao tác.
3. Màn Doanh thu ẩn **"% giá gốc"** và **"Quy đổi VND"** khi dữ liệu đang hiện toàn VND và
   toàn đúng giá niêm yết — trên dữ liệu VIETGEN là 1056/1056 đơn. Suy từ dữ liệu chứ không
   xoá hẳn: trung tâm khác bán EUR hoặc có chiết khấu thì hai cột lại cần.

Cũng gỡ một `div.overflow-x-auto` thừa bọc ngoài `Table` ở màn Doanh thu: khung ngoài nuốt mất
thanh cuộn của khung trong, làm `scrollLeft` kẹt ở 0 và cột dính vô tác dụng.

### Added — Màn Doanh thu hiện số ĐÃ THU; cột Phụ trách ở Doanh thu và Khách hàng (10/10/2026)

**Đã thu.** Chủ sản phẩm báo "bổ sung thanh toán thì chưa ghi nhận ở module Doanh thu".
Doanh thu tính trên **cam kết** (`so_tien` của đăng ký) là chủ ý và không đổi — nhưng màn này
trước đó **không hiện số đã thu ở đâu cả**, nên thêm tiền xong quay lại không thấy gì khác.

Nay `DangKyDto.DaThu` hiện ngay dưới số cam kết trong bảng (đỏ khi chưa đủ), và
`TongHopDoanhThuDto.DaThuVnd` là một ô riêng cạnh tổng cam kết kèm phần còn thiếu.

**Cột Phụ trách** ở cả màn Doanh thu và màn Khách hàng: tên nhân viên, đội nhóm ở dòng phụ.
Mốc là **người mang khách về** (`KhachHang.CreatedById`) — cùng mốc với bộ lọc đội nhóm/nhân
viên đã có trên chính hai màn đó và với màn Thống kê CRM. Lấy theo người nhập đơn sẽ làm cột
hiện một tên còn bộ lọc ngay cạnh lọc theo tên khác.

2 test mới trong `CrmTests`, gồm test khẳng định hai màn trả về CÙNG một người phụ trách. Kiểm
bằng đột biến: trả cứng `DaThu = 0` ⇒ test đỏ.

### Fixed — Đơn tạo ở màn Doanh thu không có lần thu gốc (10/10/2026)

Chủ sản phẩm báo: bấm vào khoá học/sản phẩm đã mua trong lịch sử đơn hàng thì **không thấy
lần thanh toán đầu tiên** — lần làm phát sinh chính đơn đó.

Nguyên nhân: đơn hàng tạo được từ **hai** màn, và chúng hành xử khác nhau.
`MuaHangCommand` (màn Chi tiết khách hàng) có cờ `DaThuDu` để ghi luôn lần thu gốc;
`LuuDangKyCommand` (màn Doanh thu) **không có cờ đó**, nên mọi đơn tạo ở đây đều "chưa thu"
dù tiền đã nhận — và nằm mãi trong danh sách công nợ.

Nay hai đường tạo đơn hành xử giống nhau. Hai ràng buộc:

- **Chỉ khi TẠO MỚI** — lệnh sửa đi qua cùng handler, đẻ thêm lần thu khi sửa sẽ phá lịch sử
  thanh toán người dùng nhập tay (quy tắc #1);
- **Chỉ khi `SoTien > 0`** — đơn 0đ (tặng, học thử) không có gì để thu.

3 test mới trong `CrmTests`, gồm test chiều ngược "sửa đơn không đẻ thêm lần thu". Kiểm bằng
đột biến: bỏ nhánh ghi lần thu ⇒ 2 test đỏ; bỏ điều kiện `taoMoi` ⇒ test chiều ngược đỏ.

**Đơn CŨ không vá tự động** — không có cách nào biết đơn nào đã thu tiền thật, đơn nào là nợ
thật; đoán sai sẽ tạo ra lần thu không tồn tại. Người dùng tự ghi bổ sung vào sổ thu.

### Fixed — Thư chào mừng có link đăng nhập; ô chọn đuôi nói rõ khi chưa khai (09/10/2026)

Chủ sản phẩm báo hai điểm sau khi dùng thật:

**Thư không có link.** Người nhận cầm tên đăng nhập và mật khẩu tạm mà không biết gõ địa chỉ
nào vào trình duyệt. Thêm biến `{{duongDanDangNhap}}`: ưu tiên domain riêng của trung tâm
(ADR-0008), chưa gắn thì rơi về `APP_BASE_URL`. Giá trị đi qua interface `IDiaChiUngDung` vì
`Application` không đọc `IConfiguration` (quy tắc #10).

Trước đây **không email nào của hệ thống có link** — thư quên mật khẩu cũng chỉ gửi mã.

**Ô chọn đuôi biến mất không giải thích.** Nó chỉ hiện khi trung tâm đã khai đuôi, mà chưa
khai thì không có gì chỉ ra tính năng tồn tại. Nay hiện một dòng chỉ đường tới Thiết lập
chung → Đăng nhập.

### Added — Thư báo tài khoản + hồ sơ khi tạo người dùng (09/10/2026)

Tạo người dùng kèm tài khoản (`POST /nguoi-dung`) hoặc cấp tài khoản cho người đã có hồ sơ
(`POST /tai-khoan`) nay **tích chọn được "gửi email báo thông tin"**. Thư dựng từ mẫu
`ChaoMungHocVien` (FR-31) — mẫu đã có từ 30/09 nhưng tới nay chưa nơi nào gọi.

Thư gồm bộ ba đăng nhập (mã trung tâm · tên đăng nhập · mật khẩu tạm) và hồ sơ đã khai hộ, để
người nhận soát lại. Thêm 4 biến mẫu: `vaiTro` · `emailHoSo` · `soDienThoai` · `ngaySinh`.

**Mặc định TẮT.** Gửi email không rút lại được — mật khẩu tạm đã nằm trong hộp thư người ta.
Người tạo phải tích chọn; client cũ và `TenantSeeder` không vô tình gửi.

**Gửi trong handler**, vì thư mang mật khẩu dạng rõ mà hệ thống chỉ lưu hash: qua khỏi lệnh
tạo là không đọc lại được. **Lỗi gửi không làm hỏng lệnh** — người và tài khoản đã ghi xong,
ném lỗi sẽ trả 500 cho một lệnh đã thành công rồi đẩy người tạo vào `USERNAME_DA_TON_TAI` khi
họ thử lại.

Hai đường tạo dùng chung service `IThuChaoMung` thay vì mỗi nơi tự ghép chuỗi — hai bản sẽ
trôi khỏi nhau, sửa nội dung một chỗ thì chỗ kia vẫn gửi bản cũ.

Hồ sơ không có email ⇒ không gửi, không báo lỗi; giao diện khoá sẵn ô tích và nói rõ vì sao.
Tên đăng nhập trong thư là tên **đã ghép đuôi** — gửi tên thô là gửi một tên không tồn tại.

5 test mới (`ThuChaoMungTests`), đã kiểm bằng đột biến: lật mặc định thành `true` và gửi tên
thô đều làm test đỏ.

### Added — Thiết lập file: phôi .docx có biến, xuất bản in (09/10/2026)

Màn **Thiết lập file** (`/quan-tri/phoi-tai-lieu`): tải phôi .docx lên, hệ thống đọc danh sách
key `{{...}}` trong tệp, đặt giá trị mặc định, xuất file đã điền, xem trước ngay trong hệ thống
và đính kèm vào mail gửi khách.

**Word CẮT RỜI `{{key}}` thành nhiều `<w:r>`** — đo trên phôi thật: 0 key tìm thấy trên XML
thô, 4 key sau khi gỡ thẻ, vì Word chèn `<w:proofErr>` vào giữa. Nên `xml.Replace("{{key}}",…)`
không khớp gì cả; phải nối nội dung mọi `<w:t>` trong một `<w:p>` rồi mới thay.

**Không thêm thư viện docx nào** — `System.IO.Compression` + regex làm được, đã chứng minh
trên phôi thật. Preview dùng **Mammoth.js** ở trình duyệt (theo `GiapTech.BindingDocx`), nạp
bằng `import()` động nên 1,9 MB không nằm trong gói chính.

Giới hạn **10 MB** riêng cho phôi, chặt hơn mức 20 MB của kho tệp chung — mức đó dành cho file
nghe của học liệu, hạ xuống sẽ chặn nhầm module khác.

Bảng mới: `PHOI_TAI_LIEU`, `BAN_XUAT_PHOI`. Bản đã xuất lưu lại thay vì chỉ cho tải: khi khách
hỏi "bản anh đưa tôi ghi gì", câu trả lời phải là đúng tệp đã đưa.

### Added — gửi email cho khách hàng (08/10/2026)

Tab **Email** ở chi tiết khách hàng: soạn thư (chọn một trong 4 mẫu để điền sẵn), gửi, xem
lịch sử. Bảng `LICH_SU_EMAIL` lưu **nội dung đã gửi**, không phải con trỏ tới mẫu — mẫu sửa
được, mở lại sau ba tháng sẽ thấy nội dung hiện tại chứ không phải thứ khách đã nhận.

Ghi lịch sử cả lần **gửi hỏng**: người bán cần biết thư không tới nơi, nếu không họ ngồi chờ
phản hồi cho một email chưa bao giờ rời máy chủ. Một địa chỉ hỏng không làm cả đợt chết — trả
`{soThanhCong, soLoi, khachLoi}`.

Quyền riêng `EmailKhachHang` (`Xem` + `GuiThu`), tách khỏi `ThietLapEmail` (cấu hình SMTP —
việc quản trị) và khỏi `ChamSocKhachHang` (ghi cuộc gọi đã xảy ra ≠ bắn thư thật ra ngoài).

### Added — trình soạn email đầy đủ (09/10/2026)

6 nút thành 27 (32 khi con trỏ trong bảng): gạch chân · gạch ngang · căn lề · cỡ chữ · màu
chữ · màu nền · bảng · hoàn tác/làm lại.

Tiêu chí chọn nút vẫn là **"Outlook có dựng được không"** — và kiểm bằng test, không bằng suy
luận: 8 test chạy HTML y hệt Tiptap sinh ra qua chính `ChuanBiHtml`, khẳng định mọi định dạng
sống sót qua PreMailer.

Vẫn không thêm: màu tự do (bảng màu chọn sẵn — chữ xám nhạt trên nền tối là không đọc được,
mà người soạn không bao giờ thấy), cỡ chữ tuỳ ý, ảnh.

### Added — sửa tên đăng nhập, lọc tài khoản, mật khẩu mặc định

**Sửa được tên đăng nhập** ở form tài khoản. Đổi tên **đá phiên đang mở**: token đang cầm mang
claim tên cũ, và nhật ký thao tác ghi username từ claim đó — giữ phiên nghĩa là mọi thao tác
tới lúc token hết hạn đều ghi dưới cái tên không còn tồn tại.

**4 bộ lọc** cho màn tài khoản: trạng thái · nhóm quyền · có gắn người · lần đăng nhập đầu.

**Mật khẩu mặc định** cho tài khoản mới (Thiết lập → Đăng nhập), **mã hoá AES-GCM** chứ không
băm: đây là giá trị điền sẵn vào form mà admin phải đọc lại được để đọc cho người dùng mới.
Áp cùng chính sách mật khẩu — đặt mặc định yếu thì mọi tài khoản tạo từ nó đều yếu, mà lỗi chỉ
lộ ra lúc người dùng đăng nhập.

Migration: `ThemLichSuEmail`, `ThemPhoiTaiLieu`, `ThemMatKhauMacDinh`.

### Added — bộ chuyển dữ liệu VIETGEN Academy (06/10/2026)

`scripts/chuyen-doi-vietgen/` — chuyển tài khoản · phân quyền · đơn hàng · doanh thu của trung
tâm VIETGEN Academy từ hệ cũ (SQL Server, export JSON) sang một trung tâm mới trong LangCenter.

**Không sửa một dòng code nào của LangCenter.** Schema, phân quyền và 11 quy tắc là chuẩn; dữ
liệu cũ biến đổi cho khớp, thứ gì không có chỗ chứa thì không chuyển (chỉ tiêu doanh thu tháng,
cấp bậc NS-1…NS-5, giới tính, quyền xem từng khách).

Nạp bằng **SQL thẳng, không qua EF**: `SaveChanges` luôn ghi `created_at = now`, nạp qua EF là
mất trục thời gian của mọi báo cáo doanh thu. Một giao dịch, chỉ `INSERT`, và 5 chốt an toàn
chặn nếu trung tâm đích không còn trắng (quy tắc #1).

Mật khẩu MD5 **không chuyển**: `password_hash` là chuỗi giữ chỗ không hợp lệ (`KiemTra` bắt
`FormatException` → đăng nhập bị từ chối), mật khẩu thật đặt qua API để chính LangCenter băm.

Đã chạy thử đầu-cuối trên DB riêng: 173 người · 145 tài khoản hoạt động · 939 khách · 1056 đơn ·
1115 lần thu · 15.273.437.000đ — khớp 14/14 chỉ số kỳ vọng, 97 cặp quyền không có ô chết.

Tài liệu: [`docs/07-ha-tang/chuyen-du-lieu-vietgen.md`](docs/07-ha-tang/chuyen-du-lieu-vietgen.md)
(checklist chạy thật trên VPS + phương án quay lui) và
[`prompt-chuyen-du-lieu-vietgen.md`](docs/07-ha-tang/prompt-chuyen-du-lieu-vietgen.md)
(prompt copy & dán cho Claude trên VPS).

`02-dat-mat-khau-tam.sh` nay đọc `POSTGRES_USER` / `POSTGRES_DB` từ môi trường: VPS dùng
`langcenter_app`, dev dùng `langcenter`. Hard-code một trong hai thì môi trường kia lỗi xác thực
**sau khi `01` đã nạp xong** — đúng lúc khó quay lui nhất.

Trên VPS, `01-chuyen-doi.sql` được **sinh tại chỗ** từ `du-lieu/` chứ không `scp` lên: file SQL
bị `.gitignore` chặn nên `git pull` không có nó, và sinh tại chỗ thì sửa luật làm sạch xong chạy
lại là đủ, không sợ bản trên VPS là bản cũ. Đã giả lập trọn quy trình từ thư mục ngoài repo —
bản sinh ra giống bản đã kiểm thử từng byte.

### Changed — Thiết lập chung chia ba tab, ba đuôi tên đăng nhập (05/10/2026)

**Thiết lập chung** chia ba tab: *Trung tâm* · *Đăng nhập* · *Chuyển khoản*.

Ba tab nằm trong **cùng một `<form>`** và tab ẩn **không gỡ khỏi DOM**, chỉ ẩn bằng CSS. Gỡ
khỏi DOM thì `FormData` mất trường, `?? ''` biến nó thành chuỗi rỗng, và **lưu tab Trung tâm
sẽ xoá sạch thông tin chuyển khoản** — lỗi 16/08/2026 mặc áo mới (quy tắc #1). Hệ quả cố ý:
một nút Lưu cho cả ba tab, nói rõ bằng một dòng cạnh nút.

Dùng class `hidden` chứ không thuộc tính `hidden` của HTML: nhóm đang hiện cần
`display: contents` để các ô con nhận grid của form, mà `display: contents` **ghi đè**
`display: none` của thuộc tính `hidden` ⇒ tab ẩn vẫn hiện nguyên. Bắt được khi chụp màn thật.

**Đuôi tên đăng nhập: một → ba.** Trung tâm khai tối đa ba đuôi (nhân sự · học viên · tên miền
cũ). Form tạo tài khoản đổi từ ô tick sang **ô chọn** liệt kê các đuôi đã khai cộng mục
*"— Không nối đuôi —"*; `TaoTaiKhoanCommand.NoiDuoi` (bool) thành `DuoiSo` (int?, 1-3 hoặc
null).

Chọn ô đuôi đang để trống thì **giữ tên ngắn**, không rơi về đuôi thứ nhất — `?? DuoiTenDangNhap`
là cái bẫy dễ viết nhất và nó sai âm thầm: người tạo chọn ô 3 nhưng nhận đuôi ô 1.

Ba cột trên `TENANT` chứ không bảng riêng: ba giá trị cố định, không thuộc tính nào đi kèm,
bảng riêng chỉ thêm một join cho mọi lần tạo tài khoản. Cột cũ giữ nguyên tên nên trung tâm đã
khai đuôi không mất dữ liệu.

Migration `ThemHaiDuoiTenDangNhap` — `TENANT.duoi_ten_dang_nhap_2` và `_3` (nullable, 100).
`HasColumnName` tường minh vì quy ước tự sinh cho ra `duoi_ten_dang_nhap2`, dính số vào chữ.

### Added — đuôi tên đăng nhập theo trung tâm (05/10/2026)

Thiết lập chung có thêm ô **đuôi tên đăng nhập** (ví dụ `@vietgeneducation.edu.vn`). Khai rồi
thì khi tạo tài khoản, gõ `nv1` sẽ lưu thành `nv1@vietgeneducation.edu.vn`.

Người tạo **chọn được có nối hay không** — ô tick trên form, mặc định bật, chỉ hiện khi trung
tâm đã khai đuôi. Tài khoản kỹ thuật hoặc nick ngắn cố ý thì bỏ tick.

**Nối ở tầng Application** (`DuoiTenDangNhapHelper.GhepAsync`), không ở form và không ở DB:

- Ở form thì **hai** đường tạo tài khoản (màn Tài khoản và màn tạo người kèm tài khoản) phải
  tự ghép, và ai gọi thẳng API đều bỏ qua được.
- Ở DB thì `UNIQUE(tenant_id, username)` kiểm trên chuỗi **chưa** nối, nên hai người cùng phần
  đầu vẫn lọt. Nối **trước** khi kiểm trùng mới đúng.

Gõ sẵn cả đuôi vào ô (`nv1@vietgeneducation.edu.vn`) thì **không nối lần hai** — form điền sẵn
đuôi để người dùng nhìn thấy nên đây là thao tác hay gặp, không phải ca hiếm.

Đuôi **không áp dụng ngược** cho tài khoản đã có: đổi username của người đang dùng là đổi thứ
họ gõ mỗi sáng, phải là quyết định tường minh chứ không phải hệ quả của một lần sửa thiết lập
(quy tắc #1).

Kèm theo: `username` nay cho phép ký tự `@` — `^[a-zA-Z0-9._-]+(@[a-zA-Z0-9.-]+)?$`, nới ở
**cả hai** validator (`TaoTaiKhoanCommand` và `TaoNguoiDungCommand`).

Migration `ThemDuoiTenDangNhap` — thêm cột `TENANT.duoi_ten_dang_nhap` (nullable, 100 ký tự).

### Added — xác nhận "đã nhận đủ tiền" cho từng đơn (05/10/2026)

Form **bổ sung thanh toán** có thêm ô *"Đã nhận đủ tiền cho đơn này"*, giống ô đã có ở form
ghi đơn nhưng mang nghĩa khác.

**Vì sao cần cột riêng khi "còn thiếu" đã tính được.** Phép trừ `cam kết − đã thu` trả lời
"còn thiếu bao nhiêu TIỀN"; nó không trả lời "trung tâm còn đòi nữa không". Hai câu lệch nhau
ở những ca thường gặp: miễn phần lẻ, giảm giá sau khi chốt đơn, khách trả bằng hiện vật, xoá
nợ. Không phân biệt được thì những đơn đó nằm mãi trong danh sách nhắc nợ.

| Hỏi gì | Đọc gì |
|---|---|
| Còn thiếu bao nhiêu tiền | `ConThieu` — vẫn là số thật, kể cả khi đã xác nhận đủ |
| Đơn này còn phải đòi không | `DaXacNhanDuTien` — thống kê công nợ và nhắc nợ đọc cờ này |

Màn chi tiết khách nay có **bốn** trạng thái thay vì ba: *Đã đóng đủ* · *Đã đủ — miễn X* ·
*Thiếu X* · *Chưa đóng*. Đơn đã xác nhận đủ ẩn nút "Bổ sung thanh toán".

Ô **không tick sẵn**: xác nhận đủ tiền là quyết định có hậu quả, người thu phải chủ động chọn.

Migration **chỉ thêm cột** `xac_nhan_du_tien` với mặc định `false` — mọi lần thu đang có giữ
nguyên nghĩa, công nợ vẫn suy từ phép trừ như trước (quy tắc #1). Không migration dữ liệu.

Thêm 3 test, cả hai mutant (quên gán cờ · DTO luôn trả false) đều bị bắt.
**718 test backend xanh** (613 tích hợp + 105 đơn vị).


### Changed — form khách hàng chỉ hỏi thông tin liên hệ (02/10/2026)

Gỡ hai ô khỏi form thêm/sửa khách hàng theo yêu cầu chủ sản phẩm:

| Ô gỡ | Vì sao |
|---|---|
| **Hình thức thanh toán** | Thuộc tính của ĐƠN HÀNG, không phải của khách. `MuaHangCommand` đã có trường `PhuongThuc` riêng và khởi tạo `ChuyenKhoan` cứng — không đọc từ hồ sơ khách. Hỏi ở form tạo khiến sale tưởng phải khai trước khi bán được. |
| **Nối với hồ sơ học viên** | Khách hàng CHÍNH LÀ nơi quản lý thông tin người học. Việc nối đã **tự động** từ 09/09/2026: duyệt yêu cầu xếp lớp (FR-21) tự tạo hồ sơ học viên từ dữ liệu khách rồi nối lại. Ô nhập tay là thừa. |

Cột DB **giữ nguyên** — không migration, không mất dữ liệu cũ (17/32 khách đang có liên kết).

**Lệnh cập nhật vẫn gửi lại giá trị cũ của hai trường này.** Đây là bẫy của quy tắc #1 ở dạng
khó thấy nhất: lệnh ghi đè mọi trường nó nhận, mà form không còn ô đó để ai nhìn thấy mình
vừa làm mất gì. Đã thử trên dữ liệu thật — gửi `nguoiDungId: null` xoá sạch liên kết, âm thầm.
Canh bởi `Sua_khach_hang_khong_lam_mat_lien_ket_hoc_vien` (mutation test xác nhận nó bắt lỗi).

Gỡ 3 khoá i18n thành thừa ở cả 5 ngôn ngữ; `phuongThuc` và `chuaVaoHoc` giữ lại vì màn mua
hàng và cột bảng vẫn dùng.

**715 test backend xanh** (610 tích hợp + 105 đơn vị).


### Fixed — lỗi nhập liệu nay nói rõ sai ở đâu (30/09/2026)

Tạo tài khoản với mật khẩu ngắn chỉ báo **"Dữ liệu nhập vào chưa hợp lệ"** — không nói được
sai ô nào, sai thế nào. Người dùng không đoán được là do chính sách **12 ký tự** (nâng từ 6
lên hôm 22/09).

Nguyên nhân: FluentValidation trả hai tầng — `errorCode` là `DU_LIEU_KHONG_HOP_LE` cho mọi
lỗi nhập liệu, còn lý do THẬT nằm trong `duLieu.truong`. `layMaLoi` chỉ đọc tầng ngoài, nên
**25 bản dịch cụ thể đã có sẵn** trong `vi.ts` không bao giờ được dùng.

Nay `layMaLoi` lấy mã cụ thể khi có: *"Mật khẩu phải có ít nhất 12 ký tự"*, *"Tên đăng nhập
chỉ gồm chữ, số và . _ -"*. Sửa một chỗ, **36 màn** cùng được lợi.

Chỉ nhận mã dạng hằng (`MAT_KHAU_QUA_NGAN`): FluentValidation trả câu tiếng Anh mặc định khi
rule không khai `WithErrorCode`, hiện thẳng câu đó lên giao diện tiếng Việt còn tệ hơn thông
báo chung chung.

Thêm bản dịch `MUC_HAI_LONG_KHONG_HOP_LE` — mã duy nhất trong 26 mã validator còn thiếu.
Trước đây vô hại vì không bao giờ hiện; sau thay đổi này người dùng sẽ thấy chuỗi mã thô.

`layMaLoi` tách sang `maLoi.ts` để test được: `api.ts` chạm `window` ngay lúc nạp module, mà
bộ test frontend cố ý chạy môi trường `node` không có DOM. **45 test frontend xanh** (40 → 45).


### Changed — FR-11/FR-12: một ô nộp cho mỗi buổi, bố cục kiểu Classroom (30/09/2026)

**`BAI_NOP` chuyển từ trỏ `BAI_TAP` sang trỏ `BUOI_HOC`.** Giáo viên giao nhiều đầu việc
trong một buổi (Writing task 1, task 2, ngữ pháp) nhưng học viên nộp **một lần** cho cả
buổi, thường là một tệp chứa tất cả. Bắt nộp riêng từng đầu việc nghĩa là cùng một tệp tải
lên ba lần, và giáo viên chấm ba điểm cho một buổi rồi tự cộng lại.

| | Trước | Sau |
|---|---|---|
| Khoá ngoại | `BAI_NOP.bai_tap_id` | `BAI_NOP.buoi_hoc_id` |
| UNIQUE | `(bai_tap_id, hoc_vien_id, lan_nop)` | `(buoi_hoc_id, hoc_vien_id, lan_nop)` |
| Endpoint | `/bai-tap/{id}/bai-nop` · `/bai-tap/{id}/nop` | `/buoi-hoc/{id}/bai-nop` · `/buoi-hoc/{id}/nop-bai` |

**Breaking change của API** — không tăng version (ADR-0003): hệ thống chưa phát hành ra
ngoài và chỉ có một client là frontend trong cùng repo.

Migration **chuyển đổi dữ liệu**, không chỉ đổi tên cột: tra ngược id buổi từ bài tập, rồi
đánh số lại `lan_nop` cho trường hợp một học viên từng nộp cho hai đầu việc của cùng một
buổi (giữ **mọi** bản ghi — quy tắc #1). Đã chạy thử trên bản sao DB dev có đúng ca đó.

Bỏ chốt chặn `BAI_TAP_DA_CO_BAI_NOP`: nay xoá một đầu việc không đụng tới bài nộp nào. Giữ
lại sẽ khoá cứng mọi đầu việc của buổi đã có người nộp — gõ nhầm một chữ cũng không sửa được.

Thêm `BUOI_CHUA_CO_BAI_TAP`: buổi chưa giao gì thì không nộp được, tránh bài nộp lạc lõng.

**Bố cục màn hình theo kiểu Google Classroom.** Ở tab Bài tập của một buổi: đề bài và tệp ở
trên, chỗ nộp (học viên) hoặc bảng theo dõi (giáo viên) **ngay bên dưới** — bỏ hẳn nút "Xem
bài nộp" mở hộp thoại riêng. Học viên nay có ô nộp bài ngay trên màn đó.

**714 test backend xanh** (609 tích hợp + 105 đơn vị).


### Changed — FR-11/FR-12: theo dõi tiến độ nộp bài, đính kèm đề bài (30/09/2026)

**Bảng bài nộp nay hiện cả học viên CHƯA nộp.** Trước đây chỉ trả bảng `BAI_NOP`, nên bài
tập 5 học viên mà chưa ai nộp thì giáo viên mở ra thấy bảng **trống** — không biết phải nhắc
những ai. Người chưa nộp có `id = null`, nhãn *Chưa nộp*, ô điểm khoá; đầu bảng có thanh
tiến độ `x/y`.

Hai quy tắc lọc ngược chiều nhau: học viên **bảo lưu/đã nghỉ** không bị đòi nộp (không còn
nghĩa vụ, hiện lên là báo động giả), nhưng người đã rời lớp mà **đã nộp** thì **vẫn hiện**
(bài đã nộp là việc đã làm, đã chấm thì điểm phải xem lại được).

**Đính kèm được tệp đề bài ngay khi giao bài.** Trước đây ô đính kèm chỉ hiện lúc *sửa*, nên
muốn có đề phải tạo xong rồi mở lại — một bước thừa mà ai cũng quên. Nay bấm Lưu → bài tập
được tạo → form chuyển sang chế độ đính kèm tại chỗ.

**Tab Bài tập của một buổi không hỏi lại buổi nào** — mặc định đúng buổi đang xem. Hỏi lại
là mời chọn nhầm sang buổi khác, rồi bài vừa giao biến mất khỏi màn hình đang đứng.

Thêm 4 test tích hợp. **712 test backend xanh** (607 tích hợp + 105 đơn vị).


### Added — FR-31: gửi email theo trung tâm + mẫu nội dung (30/09/2026)

Mỗi trung tâm cấu hình hộp thư SMTP riêng và soạn sẵn nội dung 4 loại email.
Chi tiết: [`docs/06-nghiep-vu/email.md`](docs/06-nghiep-vu/email.md) ·
[ADR-0010](docs/02-kien-truc/adr/0010-cau-hinh-email-theo-tenant.md).

| | |
|---|---|
| Bảng mới | `MAU_EMAIL` (49 → **50 bảng**) |
| Cột mới | 6 cột `smtp_*` trên `TENANT` |
| Chức năng quyền | `ThietLapEmail` (Xem · Sửa · **GuiThu**) · `MauEmail` (Xem · Sửa · Xoá) |
| Soạn thảo | **Tiptap 3.31.3** (MIT) — không dùng CKEditor vì GPL/thương mại |

**Mật khẩu SMTP mã hoá AES-GCM, khoá ở biến môi trường `EMAIL_KHOA_MA_HOA`** — không nằm
trong DB, nên một bản backup rò ra ngoài vẫn không mở được hộp thư của các trung tâm. Chọn
GCM chứ không CBC vì nó là AEAD: bản mã bị sửa sẽ bị phát hiện lúc giải mã. Chưa cấu hình
khoá thì **từ chối lưu**, không âm thầm ghi bản rõ.

**API không bao giờ trả mật khẩu**, kể cả cho quản trị viên của chính trung tâm đó — chỉ cờ
`coMatKhau`. Để trống ô mật khẩu khi lưu = **giữ nguyên giá trị cũ** (ngoại lệ có chủ ý với
quy tắc #1: trường này không hiển thị được nên form không gửi lại được).

Mẫu nào chưa soạn thì **mẫu mặc định nằm trong mã**, danh sách duyệt theo enum chứ không theo
bảng — loại chưa đụng tới vẫn hiện, không biến mất khỏi màn hình. Hai loại `NhacNoHocPhi` và
`NhacLichHoc` chưa có tác vụ nền chạy theo lịch nên được đánh dấu `tuGuiDuoc: false` và màn
soạn cảnh báo rõ, để trung tâm không soạn xong rồi ngồi đợi một email không bao giờ tới.

Bố cục email bọc trong khung `<table>` và CSS nội tuyến bằng PreMailer.Net lúc GỬI: Outlook
trên Windows dựng HTML bằng engine của Word — không flexbox, không grid. Thanh công cụ soạn
thảo cố ý chỉ có 6 nút, mỗi nút thừa là một cách tạo ra email vỡ trên máy người nhận.

Thêm 8 test tích hợp + 9 test đơn vị.

**Gửi thư dùng MailKit 4.18.1 (MIT), không phải `System.Net.Mail.SmtpClient`.** `SmtpClient`
với `EnableSsl = true` chỉ làm STARTTLS nên **cổng 465 không bao giờ gửi được** (Gmail trả
`Syntax error, command unrecognized`) — mà nhiều hosting Việt Nam chỉ mở cổng này. Kiểu mã
hoá nay suy từ số cổng: 465 → SSL ngầm · 587 → STARTTLS · khác → TLS nếu máy chủ có.

Ba mã lỗi riêng `SMTP_SAI_DANG_NHAP` · `SMTP_KHONG_KET_NOI_DUOC` · `SMTP_GUI_THAT_BAI` thay
cho `LOI_HE_THONG` 500: nút "Gửi thử" sinh ra để chẩn đoán, trả mã chung thì nó không chẩn
đoán được gì. Màn thiết lập in sẵn ba bước tạo **mật khẩu ứng dụng Gmail** — Google chặn
đăng nhập SMTP bằng mật khẩu thường từ 2022, và thông báo lỗi gốc không nhắc gì tới điều đó.

**708 test backend xanh** (603 tích hợp + 105 đơn vị).


### Added — FR-30: trang đích công khai (LDP), hệ thống con thứ tư (24/09/2026)

Mỗi trung tâm có một trang giới thiệu công khai; LDP là module soạn nội dung, song song
HRM · CRM · LMS. Chi tiết: [`docs/06-nghiep-vu/ldp.md`](docs/06-nghiep-vu/ldp.md).

| | |
|---|---|
| Bảng mới | `TRANG_DICH` · `KHOI_LDP` · `MUC_LDP` · `LIEN_HE_LANDING` |
| Khối | **10 loại**, bố cục cố định — sửa nội dung, bật/tắt, sắp thứ tự |
| Đường công khai | domain riêng (ADR-0008), hoặc `/t/{mã}` khi chưa trỏ DNS |
| Endpoint ẩn danh | 10 → **14** |

**Nội dung nhập RIÊNG, không đọc `KHOA_HOC`/`HO_SO_GIAO_VIEN`.** Nhập hai lần phiền hơn,
nhưng nối thẳng dữ liệu nghiệp vụ ra trang công khai là mở đường rò rỉ **vĩnh viễn**: mỗi cột
ai đó thêm vào sau này đều có nguy cơ xuất hiện trên Internet mà không ai rà. DTO công khai
(`...CongKhaiDto`) tách hẳn DTO quản trị — không có `id`, không có khoá ảnh, không có cờ `hien`.

**Bố cục trang công khai** dựng theo khuôn landing giáo dục phổ biến (chủ sản phẩm đưa
edulife.com.vn làm tham chiếu): header dính có nút gọi hành động, hero căn giữa, lưới thẻ,
băng chuyền ngang cho cảm nhận và giáo viên, dải logo đối tác, các bước đánh số, khối cơ sở,
nút gọi nổi trên di động.

Lấy **khuôn bố cục** — thứ vốn là quy ước chung của loại trang này. **Không** lấy chữ nghĩa,
hình ảnh, logo hay bảng màu của trang tham chiếu: màu dùng design token của chính hệ thống,
nội dung do từng trung tâm tự nhập. Ba khối thêm mới: `QuyTrinh` · `DoiTac` · `CoSo`.

Băng chuyền dùng CSS `scroll-snap` thay vì thư viện carousel — không thêm phụ thuộc, vuốt được
trên di động, bàn phím vẫn cuộn được.

**Form liên hệ** là endpoint ẩn danh GHI, có bốn lớp: rate limit riêng 5/phút, honeypot bỏ qua
im lặng, giới hạn độ dài ở validator, không trả dữ liệu. Lưu `LIEN_HE_LANDING` rồi người phụ
trách bấm chuyển sang CRM — điều chỉnh so với chốt ban đầu "ghi thẳng", lý do ghi trong FR-30.

### Added — nhận diện tenant qua domain · site chủ hệ thống (23/09/2026)

Hai ADR, chốt trước khi viết code (quy tắc #7).

**[ADR-0008](docs/02-kien-truc/adr/0008-nhan-dien-tenant-qua-domain.md) — tenant giải được bằng
hai đường, cả hai luôn cùng sống:**

| Đường vào | Ai quyết tenant | Ô mã trên màn đăng nhập |
|---|---|---|
| Domain riêng đã gắn | **domain** | **ẩn**, hiện tên trung tâm |
| Domain mặc định · local · E2E | **mã** người dùng gõ | hiện |

Lý do cốt lõi: Global Query Filter có nhánh `TenantIdHienTai == null` tắt filter (cần cho
seeder). An toàn chừng nào mọi endpoint còn đòi JWT — landing công khai làm tiền đề đó sai, và
khi ấy tra hụt tenant **trả dữ liệu mọi trung tâm** thay vì trả rỗng.

Chốt kèm: `Host` do client gửi nên không đáng tin (nginx là nguồn duy nhất, dùng `$server_name`);
tra hụt thì **404 tại middleware**; domain đã gắn thì **bỏ qua mã client gửi**. Không rẽ nhánh
theo `IsDevelopment()`.

**[ADR-0009](docs/02-kien-truc/adr/0009-tai-khoan-cap-he-thong.md) — bảng `QUAN_TRI_HE_THONG`
riêng** thay vì cờ trên `TAI_KHOAN`: với cờ thì mọi chỗ đọc `TAI_KHOAN` phải nhớ kiểm, quên một
chỗ là leo thang đặc quyền.

Site chủ quản **vòng đời tenant**: xem danh sách, tạo trung tâm, gắn/gỡ domain. Cố ý **không**
đọc dữ liệu nghiệp vụ bên trong tenant, và **không** có xoá tenant.

### Fixed

- **Nợ N3 (Cao) — đóng.** Tạo trung tâm nay đi qua site chủ có xác thực, thay endpoint ẩn danh.
- **Nợ N11 — chữa tận gốc.** `globalTeardown` dọn tenant E2E sau mỗi lượt chạy; trước đó phải
  dọn tay **năm lần** và repo tích 5 script `.sql` dọn rác.
- `check-doc-links.py` nay quét cả chú thích trong `.cs`/`.ts` — nó bắt được ngay một tham chiếu
  hỏng vừa sót, và một cái hỏng sẵn từ trước trong `deploy.yml`.
- ADR-0007: bảng tóm tắt còn ghi `SameSite=Strict` trong khi phần đính chính cuối file đã đổi
  sang `Lax` — người đọc lướt bảng lấy nhầm giá trị.

### Changed — tái cấu trúc tài liệu

`docs/` sắp theo thứ tự đọc (`01-tong-quan` … `09-cam-nang`), thêm `docs/README.md` làm điểm vào
theo **mục đích**, và thêm **`09-cam-nang/`** — viết cho người ngoài dự án, đọc được độc lập, để
dùng làm cơ sở cho dự án khác.

### Added — đa ngôn ngữ: Anh · Trung · Hàn · Nhật (23/09/2026)

Yêu cầu chủ sản phẩm. **Chỉ dịch giao diện** — tên lớp, tên học viên, ghi chú giữ nguyên, đúng
như i18n vốn hoạt động. Có E2E canh điều này.

| | |
|---|---|
| Ngôn ngữ | vi (gốc) · en · zh · ko · ja |
| Khoá mỗi ngôn ngữ | **1198**, lệch placeholder **0** |
| Lưu lựa chọn | `localStorage` theo từng máy/người — **không cần migration** |
| Nút chuyển | sidebar **và** màn đăng nhập |

Nút ở màn đăng nhập là bắt buộc: người chưa vào được mà không đọc được tiếng Việt thì không
còn đường nào khác.

**Ngày/số/tiền cũng đổi theo.** 12 tệp từng gọi cứng `toLocaleDateString('vi-VN')` — để nguyên
thì chữ đổi mà ngày vẫn kiểu Việt, và **gây đọc nhầm**: người quen định dạng Mỹ hiểu `23/09`
thành 9 tháng 23. Gom vào `ngon-ngu/dinhDang.ts`. Tiếng Anh dùng `en-GB` để giữ thứ tự
ngày-trước. **Tiền luôn hiện `₫`** dù ngôn ngữ nào — đổi ký hiệu là nói sai đơn vị.

**Bài học: đừng ghép chuỗi bằng tiền tố.** Khoá `buoiHoc.thuTuNgan` là `'Buổi '` rồi code nối
số — chỉ đúng với ngôn ngữ đặt số ở SAU. Tiếng Nhật/Hàn/Trung đếm kiểu bao quanh số nên ra
`第3`, `제 3` — câu bỏ dở. Sửa thành khoá có biến để mỗi ngôn ngữ tự đặt số vào chỗ của mình:
`第3回` · `3차시` · `第 3 次课`. Hai tác nhân dịch **độc lập** chỉ ra cùng chỗ này.

Quy tắc rút ra, ghi trong `docs/04-frontend/da-ngon-ngu.md`: **một chuỗi hiển thị là một khoá trọn
vẹn**, kể cả khi có biến ở giữa. Cắt đôi rồi nối trong code là ngầm giả định trật tự từ tiếng Việt.

**Hai lỗi khác sửa dọc đường:**
- Tiêu đề tab kẹt tiếng Việt vì đọc `document.title` một lần lúc nạp (tức đọc chuỗi cứng trong
  `index.html`). Nay lấy từ bảng dịch.
- `check-i18n-keys.py` báo "thừa 2 khoá" trong khi hai tệp giống hệt: nó so bằng regex, mà
  `vi.ts` viết gọn một dòng thì regex không thấy khoá con còn tệp sinh tự động thì thấy. Nay
  đọc đúng dữ liệu qua Node, và **kiểm chéo mọi ngôn ngữ với `vi.ts`**.

**Cách dịch**: 4 tác nhân song song, mỗi tác nhân một ngôn ngữ, cùng một **bảng thuật ngữ bắt
buộc** để không mỗi chỗ dịch một kiểu. Kết quả **kiểm lại bằng script**, không tin báo cáo: số
khoá, placeholder, chuỗi tiếng Việt còn sót.

⚠️ **Chưa có người bản ngữ rà.** Thuật ngữ phổ thông thì ổn; thuật ngữ nghiệp vụ riêng (*xếp
lớp*, *sổ thu*, *chốt sổ*) nên có người bản ngữ xem trước khi dùng cho khách thật.

### Fixed — linh vật đi giật lùi, lời thoại bị che (23/09/2026)

Chủ sản phẩm báo hai lỗi sau khi xem bản Lottie.

**Đi giật lùi.** Tôi thêm `scale-x-[-1]` vì **đoán** tệp gốc vẽ chó quay trái — sai, nó quay
phải. Hai phép lật nhân nhau nên chó đi ngược ở **cả hai** nửa chu kỳ.

Gỡ phép lật vẫn chưa đủ: `di-ngang` nội suy **cả `translateX` lẫn `scaleX` trong một
`matrix`**, nên giữa cú quay giá trị lật là số lẻ (đo được `-0.48`) và animation bù cho bong
bóng thoại không tài nào khớp. Chữa đúng gốc bằng cách **tách phép lật ra thẻ riêng** bọc con
chó, dùng `steps(1)` cho nó nhảy bậc thay vì nội suy — bong bóng là thẻ anh em nên không dính,
bỏ hẳn animation bù `lat-lai`.

Còn một mốc lệch ở giây 37 vì điểm quay đầu đặt 48–52% trong khi phép lật ở 50%. Đưa về đúng
50%. **Đo 76 điểm trong chu kỳ 38 giây: 0 mốc giật lùi.**

**Lời thoại bị che** — hai nguyên nhân chồng nhau:

| | Nguyên nhân | Sửa |
|---|---|---|
| 1 | `overflow-hidden` + khung `h-28` xén mất **30px** phần trên bong bóng | `h-48` + `overflow-x-clip` |
| 2 | Chó chạy sát mép phải ⇒ bong bóng rộng 16rem bị cắt đôi | Chừa 14rem mép phải, 2rem mép trái |

Cả hai lỗi **không lộ ra khi đọc code**: phải đo bằng `getComputedStyle` ở từng mốc thời gian
và chụp màn hình so sánh. Riêng lỗi giật lùi nhìn ảnh tĩnh rất khó thấy vì nhân vật nhỏ — chỉ
khi tính tích hai phép lật mới rõ.

### Changed — linh vật dùng Lottie thay SVG vẽ tay (22/09/2026)

Chủ sản phẩm xem bản SVG vẽ tay và nhận xét *"animation đang xấu"* — đúng: vài đường `path`
không ra được dáng đi tự nhiên với chân bước luân phiên, đuôi vẫy, tai nảy.

Thay bằng **`lottie-web` + tệp "Dog Walk" của Satvir Singh** (Lottie Simple License — dùng
thương mại, không bắt buộc ghi công).

**Cách chọn tệp**: dùng API công khai của LottieFiles để tìm, tải **bốn** ứng viên về rồi so
bằng số liệu, và **xem ảnh động thật** trước khi quyết — không chọn theo tên tệp.

| Tệp | Cỡ | Ảnh nhúng | |
|---|---|---|---|
| **Dog Walk** | **29 KB** | **0** | ✅ chọn |
| walking | 60 KB | 0 | to gấp đôi, 1 lớp nên đơn điệu |
| walk2 | 63 KB | **56** | nhúng ảnh raster ⇒ vỡ khi phóng to |

Tiêu chí loại quan trọng nhất là **ảnh nhúng**: Lottie nhúng raster mất hẳn ưu thế vector (một
tệp thử nghiệm 364 KB hoá ra chứa 25 ảnh base64). Nguồn và lý lẽ ghi ở
`assets/cho-di-dao.NGUON.md`.

⚠️ **Cái giá đã nói trước và được chấp nhận**: bundle **314 KB → 428 KB gzip** (+114 KB). Đã
trình bày phương án tải lười (không đổi bundle chính) nhưng chủ sản phẩm chọn gộp thẳng để
nhân vật hiện ngay.

Hai chi tiết chỉnh theo ảnh chụp, không đoán: phóng khung từ `h-16` lên `h-24` (tệp gốc có
nhiều khoảng trắng quanh hình nên ở cỡ cũ con chó chỉ bằng cái icon), và `-mb-3` cho chó đứng
sát mặt đất thay vì lơ lửng. Gỡ keyframes `nhun-nhe` — Lottie tự lo phần nhún.

### Added — linh vật, thanh tiến trình, favicon theo trung tâm (22/09/2026)

**Favicon + tiêu đề tab theo trung tâm.** Người dùng mở nhiều tab (lớp học, khách hàng, thống
kê); tab nào cũng mang logo mặc định thì phải bấm thử từng cái. Nay tab mang logo và tên trung
tâm.

Không đặt thẳng `<link rel="icon" href="/api/v1/anh/{khoa}">` được — thẻ `<link>` **không gắn
được header `Authorization`**, mà endpoint ảnh chung cần token. Trong quản trị phải tải blob
qua `api` rồi dùng object URL; ở màn đăng nhập thì dùng endpoint ẩn danh
`/auth/logo/{maTrungTam}` (nhận MÃ, không nhận khoá ảnh).

Cũng thay favicon mặc định: tệp cũ là **logo mẫu của shadcn-admin** còn sót lại, không liên
quan gì tới dự án.

**Thanh tiến trình** ở mép trên khi có request đang chạy (`useIsFetching` + `useIsMutating`).
Không dùng spinner che màn — nó khoá người dùng lại và làm thao tác nhanh trông như chậm. Có
**độ trễ 250ms** trước khi hiện: phần lớn request xong dưới ngưỡng đó, hiện ngay thì thành một
vệt nhấp nháy ở mọi thao tác.

**Linh vật** đi dạo dưới đáy màn, thỉnh thoảng nói một câu. Vẽ bằng SVG inline (không ảnh,
không thư viện) nên đổi màu theo chế độ sáng/tối. Có **nút tắt, nhớ theo từng máy** — người
dùng hệ thống này ngồi với nó cả ngày, và chuyển động trong tầm mắt ngoại vi là thứ gây phân
tâm kinh điển.

**Bốn lỗi chỉ thấy khi nhìn màn hình thật**, không lỗi nào lộ ra từ trình biên dịch:

1. **Linh vật đè lên footer** ở màn đăng nhập. Biến CSS khai bằng class trên thẻ bao ngoài
   không tới được component — nó mount ở `App.tsx`, **ngoài cây DOM của trang**. Phải đặt biến
   lên `:root`.
2. **Chữ trong bong bóng thoại bị viết ngược** ở nửa sau chu kỳ: `scaleX(-1)` để nhân vật quay
   đầu áp cho **cả cây con**. Thêm animation lật lại đúng nhịp.
3. **Mũ dùng `currentColor`** nên gần như tàng hình trên ảnh banner. Đổi sang token cố định,
   thêm viền theo màu nền để tách nhân vật khỏi nền.
4. **`aria-hidden` giấu luôn nút tắt** khỏi cây accessibility — giấu một control thật là lỗi
   tiếp cận. Chuyển `aria-hidden` xuống riêng phần hình vẽ.

Cả bốn đều tôn trọng `prefers-reduced-motion`: chuyển động tắt hẳn (không phải làm chậm), còn
thanh tiến trình vẫn hiện để không mất tín hiệu "đang tải".

**Test:** 5 E2E mới — tiêu đề tab ở cả hai màn, linh vật không đè footer (so **toạ độ**, không
so class), tắt được và nhớ lựa chọn, và **không nuốt cú click** của trang (lỗi kinh điển của
mọi thứ nổi trên màn, triệu chứng là "thỉnh thoảng bấm không ăn" — gần như không lần ra được
từ báo lỗi người dùng).

### Security — mục 7: refresh token vào cookie `httpOnly` (22/09/2026)

**ADR-0007.** Hoàn tất đợt rà soát: **8/8 mục đã vá**.

| | Trước | Sau |
|---|---|---|
| Access token (60 phút) | `localStorage` | **RAM của tab** |
| Refresh token (30 ngày) | `localStorage` | **Cookie** `httpOnly; Secure; SameSite=Lax; Path=/api/v1/auth` |
| Chống CSRF | không cần | **double-submit token** |

XSS — hoặc một gói npm bị chiếm, thực tế hơn nhiều — nay **không mang được phiên đi nơi khác**:
cookie `httpOnly` JavaScript không đọc được, và `localStorage` không còn gì của phiên.

⚠️ **Triển khai sẽ đá mọi người đang đăng nhập ra một lần.** Không tránh được; đã cân nhắc bản
trung gian đọc cả hai nguồn và bỏ, vì nó giữ nguyên lỗ hổng thêm một thời gian.

**BA LỖI CÓ SẴN TỪ TRƯỚC mà việc này lôi ra** — phần giá trị nhất của đợt thay đổi:

1. **Đổi mật khẩu tự giết phiên của chính mình.** Lệnh thu hồi *mọi* refresh token, kể cả của
   người đang đổi. `localStorage` che đi vì access token còn sống 60 phút; nay F5 ngay sau khi
   đổi mật khẩu là văng. Sửa: cấp lại cặp token cho chính phiên đó.

2. **`React.StrictMode` tự kích hoạt cơ chế chống trộm token.** Effect khôi phục phiên chạy hai
   lần ⇒ lần hai cầm token vừa bị lần một xoay vòng ⇒ backend hiểu là bị đánh cắp ⇒ thu hồi
   toàn bộ. Không riêng dev: **hai tab mở cùng lúc** cũng vậy. Sửa: dùng chung hàng đợi
   `dangLamMoi` vốn đã có sẵn.

3. **Phiên bị đẩy ra kéo theo phiên của người vừa đăng nhập.** A bị đẩy ra → A gọi làm mới →
   backend tưởng bị trộm → thu hồi toàn bộ → **B cũng bị đá ra**. Hai người cùng văng.
   `REFRESH_TOKEN` không lưu *lý do* thu hồi nên không phân biệt được "bị xoay vòng" (nghi trộm)
   với "bị đẩy ra" (bình thường).

   Đã thử suy từ `PhienHienTai` và **bỏ**: sau một lần xoay vòng hợp lệ thì cột đó cũng khác
   `jti` của token cũ ⇒ suy đoán coi ca trộm thật là "bị đẩy ra" ⇒ nới lỏng đúng chốt chặn quan
   trọng nhất. Test chống trộm đỏ ngay và chặn lại.

   Sửa đúng gốc: **migration `LyDoThuHoiRefreshToken`** thêm cột `ly_do` (chỉ THÊM một cột
   nullable; đã sao lưu, đếm 1329 hàng trước/sau đều khớp).

**Điều chỉnh so với bản ADR đầu**: `SameSite=Strict` → **`Lax`**. `Strict` chặn cookie ở điều
hướng tài liệu (gõ URL, F5, mở link) — đúng những thao tác cần cookie nhất.

**Test:** 630 backend (+2 cho cookie/CSRF/đổi mật khẩu, +1 phân biệt đẩy-ra/trộm) · 3 E2E mới
(XSS không đọc được token · F5 giữ phiên · tab mới vào thẳng). Mutation **hai chiều** cho cột
`ly_do`: "luôn thu hồi toàn bộ" và "không bao giờ thu hồi" đều chết.

**Bài học cho test E2E**: phải **lấy lại token sau mỗi `page.goto`/`reload`** — token cũ thành
401 vì xoay vòng. Đây là lỗi im lặng, đỏ ở chỗ trông như lỗi nghiệp vụ. Ghi ở `tro-giup.ts`.

### Security — vá nốt mục 5 và 6 của đợt rà soát đăng nhập (22/09/2026)

**5 — Header bảo mật ở tầng ứng dụng.** Trước đây toàn bộ header chỉ nằm trong
`deploy/nginx/langcenter.conf`, tệp **phải copy tay lên VPS**; cài sai hay quên reload thì
production chạy không HSTS, không `nosniff`, không `X-Frame-Options` — và chú thích trong chính
tệp đó xác nhận việc này **đã từng xảy ra**.

`HeaderBaoMatMiddleware` là **lớp đáy**, không thay Nginx: dùng `TryAdd` nên Nginx đã đặt thì
giữ của Nginx (ghi đè sẽ làm hai nơi cấu hình âm thầm đá nhau). HSTS **chỉ gửi khi thật sự
HTTPS** — gửi qua `http://localhost` ở dev sẽ khoá luôn localhost sang HTTPS trong trình duyệt
lập trình viên, lỗi rất khó chẩn đoán vì nằm trong cache chứ không trong mã. CSP vẫn ở Nginx vì
nó phụ thuộc thứ **trang** tải, không phải thứ **API** trả.

**6 — Mật khẩu tối thiểu 12 ký tự** (từ 6). Quy tắc từng nằm rải ở **5 nơi** backend + **5 ô**
`minLength` frontend, mỗi nơi chép tay số 6 — năm bản sao của một quy tắc thì sớm muộn cũng
lệch, và chỗ quên sửa thành cửa hậu đặt mật khẩu yếu. Nay gom vào `ChinhSachMatKhau` và
`DO_DAI_MAT_KHAU_TOI_THIEU`.

**Không** thêm luật "phải có hoa/thường/số/ký tự đặc biệt" — theo NIST SP 800-63B luật đó phản
tác dụng, người dùng đáp ứng bằng `Matkhau@123` còn dễ đoán hơn một cụm từ dài.

**Còn nợ:** blocklist mật khẩu phổ biến (cần đóng gói danh sách lớn hoặc gọi HIBP — quyết định
riêng, không gộp vào thay đổi độ dài).

Đổi ngưỡng làm **157 test đỏ** vì chúng dùng mật khẩu 9–10 ký tự; đã kéo dài các giá trị đó.

**Test:** +11 (619 xanh, từ 608). Mutation: gỡ middleware header / hạ ngưỡng về 6 / gửi HSTS bất
kể giao thức → chết cả ba.

### Security — vá 5/8 mục của đợt rà soát đăng nhập (22/09/2026)

Chủ sản phẩm chốt *"lần lượt toàn bộ"*. Đợt này xong **mục 1, 2, 3, 4, 8**; mục 5 và 6 tiếp
theo; **mục 7 để riêng** (chuyển refresh token sang cookie `httpOnly` là thay đổi kiến trúc,
cần ADR và sẽ đá mọi phiên đang mở ra khi triển khai).

**1 + 8 — ĐĂNG XUẤT THẬT.** Thêm `POST /auth/dang-xuat`; trước đó endpoint này **không tồn
tại**, nút "Đăng xuất" chỉ xoá `localStorage` nên token vẫn sống 60 phút (access) và 30 ngày
(refresh). Làm ba việc cùng lúc: thu hồi refresh token, ghi dấu vào `PhienHienTai`, xoá cache
phiên.

Cái bẫy: bản rà soát đề xuất ghi `PhienHienTai = null`, nhưng `null` mang nghĩa *"chưa từng
đăng nhập"* và middleware **cố ý cho qua** — làm vậy thì token vừa đăng xuất vẫn đi lọt, tức
thêm endpoint mà không chặn được gì. Dùng `TaiKhoan.DaDangXuat` (Guid hằng) thay thế.

Đi kèm bắt buộc: **gỡ nhánh fail-open** của `PhienDuyNhatMiddleware` (token thiếu `jti` nay bị
chặn). Phải làm cùng lúc, nếu không thì đăng xuất ghi dấu xong middleware vẫn cho qua.

**2 — Mật khẩu admin NGẪU NHIÊN.** Mọi trung tâm mới từng có `admin`/`123456` trong DB cho tới
khi ai đó đăng nhập lần đầu. Nay sinh bằng CSPRNG (16 ký tự, bỏ `0/O`, `1/l/I` cho dễ đọc),
trả về **đúng một lần** trong response đăng ký.

Đổi luôn kiểu trả về của `ITenantSeeder` thành `TenantMoi(Tenant, MatKhauAdmin)` để **trình
biên dịch bắt** mọi chỗ gọi — chỉ sửa trong seeder thì controller vẫn trả `"123456"`, cặp đó
không đăng nhập được, tức vá bảo mật xong lại hỏng đăng ký.

**3 — Bịt kênh thời gian.** Đăng nhập: nhánh không tìm thấy tenant/tài khoản từng `throw` ngay
mà **không chạy PBKDF2**, chênh hàng chục ms so với nhánh sai mật khẩu ⇒ đo được là dò ra
username có thật. Nay gọi `IPasswordHasher.BamGia()`. Quên mật khẩu: việc gửi SMTP **ra khỏi
đường trả lời** (chênh lệch ở đó còn to hơn, hàng trăm ms tới vài giây).

**4 — Khoá tạm sau 10 lần sai.** Rate limit cũ chỉ theo IP, nên botnet phân tán thử vào **cùng
một tài khoản** không bao giờ bị chặn. Nay đếm theo `{mã trung tâm, username}`, khoá 15 phút.
Khoá **tự mở** và **hết hạn tuyệt đối** (không trượt) — nếu không thì kẻ tấn công giữ tài khoản
nạn nhân đóng vĩnh viễn, biến phòng thủ thành công cụ tấn công.

**Test:** +23 test backend (608 xanh, từ 585). Mutation test mọi cơ chế mới — trong đó **một
mutation SỐNG** chỉ ra bản vá fail-open lúc đó chưa có gì canh, phải viết thêm test dựng token
không có `jti` ký bằng khoá thật.

Chi tiết và trạng thái từng mục: [`docs/02-kien-truc/ra-soat-bao-mat-dang-nhap.md`](docs/02-kien-truc/ra-soat-bao-mat-dang-nhap.md).

### Added — "Nhớ đăng nhập" (22/09/2026)

Ô tích ở màn đăng nhập, ghi nhớ **mã trung tâm + tên đăng nhập** cho lần sau. **Không lưu mật
khẩu** — chủ sản phẩm yêu cầu *"thêm nút nhớ mật khẩu"*, nhưng phiên hiện tại đã sống 30 ngày và
`localStorage` giữ token qua cả lần đóng trình duyệt, nên thứ người dùng tưởng đang thiếu thì
thực ra đã có. Hỏi lại kèm đánh đổi từng phương án; chốt nhớ mã + tên đăng nhập.

Đó cũng là thứ giải đúng phiền toái thật: mật khẩu do người dùng tự đặt nên còn nhớ được, còn
**mã 7 ký tự vô nghĩa** (`W686AE9`) thì không ai thuộc. Mật khẩu để trình duyệt lo — nó mã hoá
theo tài khoản hệ điều hành, an toàn hơn hẳn `localStorage` đọc được bằng JavaScript.

**Mặc định tắt** (máy quầy lễ tân dùng chung — điền sẵn tên người trước là nói cho người sau
biết ai vừa dùng máy). **Bỏ tích thì quên ngay**, không đợi lần đăng nhập thành công kế tiếp.

Test: `nhoDangNhap.test.ts` (7 test, có một test kiểm **chuỗi thô** trong `localStorage` để chặn
việc sau này ai đó "bổ sung cho đủ" bằng cách nhét mật khẩu vào) + `nho-dang-nhap.spec.ts` (E2E).
Mutation test 6 đột biến, 6 chết.

### Security — rà soát luồng đăng nhập (22/09/2026)

Rà soát toàn bộ luồng xác thực theo OWASP Top 10 + ASVS chương 2. Kết quả đầy đủ:
[`docs/02-kien-truc/ra-soat-bao-mat-dang-nhap.md`](docs/02-kien-truc/ra-soat-bao-mat-dang-nhap.md).

**27 hạng mục đạt** — PBKDF2, refresh token xoay vòng có phát hiện tái sử dụng, hash token trong
DB, `ClockSkew = 0`, fail-fast `JWT_SECRET`, cách ly tenant lấy từ claim do server ký.
**Không có lỗ hổng nào cho phép vượt qua xác thực hay đọc dữ liệu trung tâm khác.**

**8 việc cần sửa**, chưa làm — chờ chủ sản phẩm quyết thứ tự. Nặng nhất:
- không có `POST /auth/dang-xuat` (đăng xuất chỉ xoá `localStorage`; token còn sống 60 phút / 30 ngày)
- mọi trung tâm mới vẫn có `admin` / `123456` trong DB
- kênh thời gian lộ username (không thấy tài khoản thì `throw` ngay, không chạy PBKDF2)
- không khoá tài khoản sau N lần sai (rate limit chỉ theo IP)

Tài liệu ghi lại cả **5 thứ nghi ngờ nhưng kết luận không phải lỗ hổng**, để lần rà soát sau
không mất công điều tra lại.

### Changed — tên "LangCenter", ảnh banner thật, đóng tự đăng ký (22/09/2026)

Ba phản hồi của chủ sản phẩm sau khi xem bố cục mới.

**Tên**: "GiapTech LangCenter" → **"LangCenter"**. Dòng bản quyền vẫn ghi *"Phần mềm được phát
triển bởi GiapTex"*.

**Ảnh banner mặc định**: thay gradient bằng **ảnh thật về học tập** (nhóm người lớn học cùng
nhau, Unsplash License — dùng thương mại không cần ghi công). Đã xem ba ứng viên và loại hai:
ảnh lớp học có chữ trên màn chiếu (chọi với chữ phủ lên), ảnh sách + khối ABC (đọc ra lớp trẻ
em, mà trung tâm ngoại ngữ dạy cả người lớn). Cắt sẵn về 3:4 dọc cho khớp cột banner — 87 KB
thay vì tải ảnh ngang rồi cắt bỏ hai bên. Nguồn và lý do chọn ghi ở
`assets/banner-hoc-tap.NGUON.md`.

**Tự đăng ký trung tâm: ĐÓNG mặc định.** Yêu cầu là *"ẩn nút tạo trung tâm"*; khi được hỏi,
chủ sản phẩm chọn **đóng hẳn chức năng** chứ không chỉ ẩn lối vào — chỉ tắt cờ thì ai biết
đường dẫn vẫn `curl` tạo được tenant.

- Cờ `CHO_TU_DANG_KY`, **mặc định tắt**: quên cấu hình thì hậu quả là "không ai tạo được"
  (phiền, dễ thấy) chứ không phải "ai cũng tạo được" (âm thầm, nguy hiểm).
- Endpoint trả **404** khi tắt, không phải 403 — 403 xác nhận endpoint tồn tại.
- Cờ `/tinh-nang` và chốt chặn đọc **chung một nguồn** (`TinhNang.ChoTuDangKy`). Test
  `Co_khop_voi_hanh_vi_that_cua_endpoint_dang_ky` canh đúng chuyện này và **đã đỏ** khi tôi
  mới chỉ tắt cờ mà chưa đóng endpoint — cờ nói dối là tệ hơn không có cờ.
- **Bộ E2E cần `CHO_TU_DANG_KY=true`** (mỗi test tự tạo một trung tâm); CLAUDE.md đã cập nhật.

Một chi tiết chỉ thấy khi soi ảnh: chữ địa chỉ nằm đúng vùng laptop sáng trong ảnh nền nên khó
đọc — đổi lớp phủ tối từ gradient dọc sang **chéo**, đậm nhất ở góc dưới-trái.


### Changed — bố cục màn đăng nhập: banner trái · form phải · footer (22/09/2026)

*"Màn hình đăng nhập đang hơi trống — đưa khung đăng nhập sang phải, bên trái để hiển thị 1
khung banner được setting trong thiết lập như logo, nếu chưa có hãy để mặc định, nhớ làm
responsive... footer có 1 dòng bản quyền phần mềm của GiapTex."*

**Banner có ba trạng thái**: chưa gõ mã → gradient + câu giới thiệu (không để trống, đúng cái
"hơi trống" cần chữa); gõ đúng mã → logo + tên + mô tả + địa chỉ; có ảnh bìa → ảnh làm nền,
phủ lớp tối để chữ đọc được.

**Responsive**: dưới 1024px ẩn hẳn banner, form chiếm trọn màn. Nhồi cả hai vào màn điện thoại
thì form bị đẩy xuống dưới nếp gấp — tệ hơn hẳn so với không có banner. Kiểm ở 1440 / 820 /
390px: không màn nào cuộn ngang, nút đăng nhập luôn thấy được.

**Footer** trải ngang cả hai cột (nằm trong cột phải thì dừng ở mép banner, nhìn như bị cắt).
Chỉ có dòng bản quyền GiapTex — thông tin trung tâm ở banner, chỉ hiện sau khi gõ đúng mã.

Dữ liệu: endpoint tra mã trả thêm `moTa`, `diaChi`, `coAnhBia`; ảnh bìa có endpoint ẩn danh
riêng `GET /auth/anh-bia/{ma}`, cùng khuôn với logo. **`diaChi` rời danh sách cấm nhưng
`lienHe` giữ nguyên**: số điện thoại là thứ người dò dùng được ngay.

Hai chi tiết đáng ghi:

- **Ảnh bìa dùng `<img>` phủ kín, không `background-image`** — `onError` bắt được ảnh hỏng và
  để lộ gradient bên dưới; `background-image` hỏng thì chỉ còn khoảng trống.
- **Test phải kiểm `toBeHidden()`, không `toHaveCount(0)`** — `hidden lg:flex` ẩn bằng CSS nên
  phần tử vẫn trong DOM. Kiểm số lượng thì đỏ oan dù giao diện đúng.


### Added — nhận diện trung tâm ở màn đăng nhập và trong sidebar (22/09/2026)

*"Nhập đúng mã trung tâm tại đăng nhập sẽ load đúng thông tin trung tâm như trong thiết lập
(logo, tên, ...), bên trong giao diện quản trị cũng vậy."*

**Màn đăng nhập**: gõ đủ 7 ký tự là hiện **logo thật + tên + tên viết tắt**. Endpoint tra mã
(ẩn danh) trả thêm `tenVietTat` và `coLogo` — **không** trả địa chỉ, liên hệ, id, dù chúng cũng
nằm trong Thiết lập: ai dò trúng mã cũng đọc được những gì endpoint này trả.

**Logo có endpoint riêng** `GET /auth/logo/{maTrungTam}` (ẩn danh, có rate limit). Không mở
`GET /anh/{khoa}` cho ẩn danh — endpoint đó nhận khoá tự do, mở ra là lộ luôn **ảnh học viên,
ảnh CCCD, ảnh QR chuyển khoản**. Ở đây người gọi chỉ đưa mã, server tự tra khoá. Mã sai và chưa
có logo đều 404, không phân biệt.

**Sidebar**: dùng logo thật thay ô chữ cái, và lấy tên từ `/toi/cau-hinh` chứ không từ JWT —
token chỉ mang tên lúc đăng nhập, nên đổi tên ở Thiết lập thì sidebar vẫn hiện tên cũ. Không
dùng `/thiet-lap` vì nó gác `ThietLapChung.Xem`, giáo viên và học viên nhận 403.

Ba điều đáng ghi lại:

- **`MinioLuuTruAnh.TaiVe` cố ý từ chối khi không biết tenant** (quy tắc #2), nên endpoint ẩn
  danh nhận 404 dù logo có thật. Không nới chốt chặn; controller tự đặt phạm vi bằng
  `DatPhamVi(tenantId)` — id do server tra từ mã, không phải người gọi đưa.
- **`MoiEndpointPhaiDuocGacTests` chặn đúng lúc**: thêm endpoint ẩn danh thứ 7 làm test đỏ, buộc
  dừng lại viết ra lý do thay vì thêm âm thầm.
- **Một mutation SỐNG**: test E2E đầu kiểm sidebar hiện đúng tên, nhưng tên trong JWT và trong
  thiết lập giống nhau nên bỏ hẳn `useNhanDienTrungTam` test vẫn xanh. Sửa thành **đổi tên rồi
  mới kiểm** — giờ mutation chết.


### Fixed — lịch "Lớp học" kẹt khi chuyển tới tháng không có buổi (21/09/2026)

Chủ sản phẩm báo: *"chuyển ngày đi xa thì hiện 'Chưa có buổi học nào' và không thao tác
được"*. Đúng vậy — tôi thay **cả tấm lịch** bằng `TrangTrong` khi `buoi.length === 0`, nên
lịch biến mất **cùng với nút điều hướng**: đi xa là kẹt, không quay lại được.

Nay luôn vẽ lịch; tháng rỗng dùng `noEventsText` sẵn có của FullCalendar.

### Added — lọc lịch theo khoảng ngày (21/09/2026)

Chọn được **một đầu hoặc cả hai** (*"lọc theo cả thời gian hoặc khoảng thời gian"*). Đầu còn
trống lấy theo tháng đang xem — endpoint bắt buộc cả hai, thiếu một đầu là 400. Kèm dòng chú
thích khi đang lọc (nút chuyển tháng không đổi dữ liệu nữa) và nút **Bỏ lọc**.

### Changed — Bảng / Lịch thành nút chuyển view, bỏ tab riêng (21/09/2026)

*"Danh sách lớp và lịch học không cần tách đôi 2 tab, hãy dùng dạng chuyển view như trong lịch
& điểm danh."* Cùng khuôn với `LichVaDiemDanh` để người dùng chỉ phải học một lần.

Bản đầu tôi làm thành tab riêng, lập luận bảng liệt kê *lớp* còn lịch vẽ *buổi* nên bộ lọc
không dùng chung. Cách chuyển view đúng hơn: đây vẫn là "xem lớp học", chỉ khác cách trình
bày — tab riêng làm màn hình có hai tầng điều hướng cho cùng một thứ. Mỗi view giữ bộ lọc
riêng của nó.


### Added — tab "Lịch học" ở màn Lớp học: lịch của MỌI lớp (21/09/2026)

*"Phần lớp học — bổ sung chế độ xem dạng lịch như lịch học."*

Khác lịch trong từng lớp: cái kia trả lời *"lớp này học buổi nào"*, còn đây trả lời *"tuần này
trung tâm dạy gì, có trùng giờ không"*. Dùng lại `LichBuoiHoc` sẵn có — component đã có cờ
`hienTenLop` dựng từ trước cho đúng tình huống này nhưng chưa ai dùng.

- **Là TAB, không phải nút chuyển bảng/lịch**: bảng liệt kê *lớp*, lịch vẽ *buổi học* — gộp một
  khung nhìn thì ô tìm kiếm và bộ lọc trạng thái lớp thành vô nghĩa khi đang xem lịch.
- **Tải theo tháng** (`onDoiThang` mới), không gộp từ bảng danh sách: bảng có phân trang, gộp
  thì lịch chỉ có buổi của 20 lớp đang hiện và đổi nội dung khi sang trang 2.
- **Lọc theo lớp** — tấm lịch cả trung tâm dễ rối.
- **Ở view tháng, nhãn ẩn giờ**: ô ngày ~130px, "18 giờ " chiếm gần một phần ba nên tên lớp bị
  cắt thành `IELTS 6.5 cấ` — không phân biệt được K1 với K6. Giờ vẫn có ở tooltip và view
  Tuần/Danh sách. Phát hiện khi soi ảnh chụp màn hình, không phải do test.

Phạm vi dữ liệu do backend lọc sẵn (`IPhamViLopHoc`): kiểm chứng với nick `co.lan` — chỉ thấy
đúng 3 lớp cô dạy, không thấy lớp của thầy Hoà.


### Added — một phiên mỗi tài khoản (20/09/2026)

Yêu cầu chủ sản phẩm: *"chỉ cho phép 1 người đăng nhập tài khoản cùng lúc"*. Chốt phương án
**đẩy phiên CŨ ra** (người vừa đăng nhập được vào, như Facebook/Zalo) và **hiệu lực ngay**.

**Vì sao không chỉ thu hồi refresh token.** JWT là stateless — server không tra DB mỗi request.
Thu hồi refresh token thôi thì phiên cũ vẫn gọi API bình thường tới **60 phút** (hạn access
token); một tiếng hai người dùng song song thì không còn là "chỉ 1 người cùng lúc".

Ba mảnh, thiếu một là hở:

- `TAI_KHOAN.phien_hien_tai` lưu `jti` của access token phát ở lần đăng nhập gần nhất.
- `PhienDuyNhatMiddleware` so `jti` mỗi request; lệch ⇒ **401 `PHIEN_DA_BI_DAY_RA`**.
- Handler đăng nhập ghi `jti` mới **và** thu hồi refresh token cũ (phiên cũ không sống lại).

**Dùng lại `jti` có sẵn, không thêm claim mới** (quy tắc #1): thêm claim là phá vỡ tương thích
với token đang lưu hành — mọi người đang mở app bị đá ra ngay lúc triển khai. Token cũ không có
`jti`, và `phien_hien_tai` rỗng, đều **cố ý cho qua**.

Frontend: interceptor nhận mã này thì **không** thử làm mới token (vô ích — refresh token đã bị
thu hồi), mà về thẳng màn đăng nhập kèm câu giải thích *"Tài khoản này vừa đăng nhập ở nơi khác…
Nếu không phải bạn, hãy đăng nhập lại và đổi mật khẩu"*.

Hai lỗi tự gây, đều do kiểm chứng trên hệ thống thật chứ không phải đọc code:

- **Người vừa đăng nhập cũng bị chặn**: middleware cache `phien_hien_tai` 10 giây mà quên xoá
  lúc đăng nhập ⇒ máy B đăng nhập xong gọi API nhận **401**. Thêm `IPhienService.XoaCache`.
- **Làm mới token tự đá mình ra**: `LamMoiTokenHandler` phát `jti` mới nhưng không chuyển
  `phien_hien_tai` ⇒ cứ 60 phút người dùng lại văng về màn đăng nhập. Test
  `Lam_moi_token_tra_ve_cap_token_moi` bắt được.

> **Giới hạn đã biết**: đổi mật khẩu thu hồi refresh token của phiên khác nhưng không đổi
> `phien_hien_tai`, nên access token máy kia còn dùng được tối đa 60 phút. Chặt hơn thì phải
> đưa `jti` vào `ICurrentUser` — chưa làm vì ngoài phạm vi yêu cầu.

### Chore — dọn 441 tenant rác E2E (20/09/2026)

DB dev lại phình: **444 → 6 tenant**. Tạo trung tâm từ 3,5s xuống 2,4s. W686AE9 nguyên vẹn
(75 người, 8 lớp, 12 buổi). Đây là nợ **N11** tái diễn — mỗi test E2E tạo một trung tâm và
không dọn sau.


### Fixed — "lưu điểm danh không lưu được" (18/09/2026)

Bảng điểm danh mặc định cho mọi học viên là **Vắng** với ô lý do **trống**, mà validator bắt
buộc vắng phải có lý do (`THIEU_LY_DO_VANG` — chủ ý, *"báo cáo vắng không lý do là báo cáo vô
dụng"*). Bấm Lưu là nhận 400.

**Quy tắc đúng, nhưng màn hình không dùng được**: lỗi trả theo TỪNG DÒNG trong `duLieu.truong`,
còn `layMaLoi` chỉ đọc `errorCode` ở tầng ngoài ⇒ người dùng thấy đúng một câu *"Dữ liệu nhập vào
chưa hợp lệ"*. Biết là sai mà không biết sai ở đâu trong 6 dòng, cũng không biết có đường nào
khác. Nên nó *"lỗi không lưu được"* chứ không phải *"thiếu lý do vắng"*.

Chữa ở frontend:

- **Liệt kê tên** học viên còn thiếu lý do, không chỉ đếm (lớp 20 người thì con số vẫn buộc dò
  từng dòng), kèm gợi ý đường thoát: dùng **"Chốt buổi"** để tự ghi `"Không điểm danh"`.
- **Viền đỏ + `aria-invalid`** ở đúng ô còn thiếu — dòng cảnh báo nói *"ai"*, viền nói *"gõ vào
  đâu"*.
- **Khoá nút Lưu** kèm `title` giải thích, thay vì cho bấm để nhận 400.
- `onError` lấy **mã lỗi cụ thể** trong `duLieu.truong` để hiện thay mã chung — các mã đó đều đã
  có bản dịch, chỉ là trước đây bị bỏ đi.

Bất đối xứng "chốt tự bịa lý do, lưu thì không" là chủ ý: chốt là *kết luận cả buổi*, lưu là *ghi
đúng từng người* — nên lưu không tự đặt lời vào miệng giáo viên.

Canh bởi `e2e/luu-diem-danh-thieu-ly-do.spec.ts`, **cả hai chiều** (chặn khi thiếu, lưu được khi
đủ). Mutation test: bỏ cảnh báo · bỏ khoá nút · khoá nút vĩnh viễn — cả ba đều bị bắt.

581 test backend · 33 vitest · 43 E2E xanh.


### Fixed — trạng thái buổi học: buổi đã qua vẫn hiện "Đã lên lịch" (18/09/2026)

Trên dữ liệu thật: **129/129 buổi đều `DaLenLich`, trong đó 85 buổi đã qua** — chưa buổi nào
được chốt, nên bảng và lịch nói mọi buổi đều "Đã lên lịch".

Tách **hai lớp khái niệm**: `BUOI_HOC.trang_thai` chỉ lưu thứ **con người quyết định**
(`DaLenLich` · `DaHoanThanh` · **`ChuyenLich`** mới · `DaHuy`), còn `ChuaBatDau`/`DangDienRa`/
**`ChuaChot`** thì **suy từ giờ**. Chủ sản phẩm chốt phương án suy thay vì lưu: lưu thành cột
thì cần job chạy nền đổi trạng thái theo giờ, mà job chết là trạng thái đứng im và sai âm thầm.

- Endpoint mới `POST /buoi-hoc/{id}/trang-thai` (gác `BuoiHoc.Sua`) — *"Quản lý lớp có thể chọn
  trạng thái cho buổi học"*. Từ chối các giá trị suy-từ-giờ; buổi đã chốt phải **mở lại** trước
  khi đổi sang trạng thái khác (chốt là lúc điểm danh thành bằng chứng chuyên cần).
- Luật suy nằm **một chỗ** ở `Domain`, frontend giữ một bản sao có chủ ý (màn lịch mở cả buổi
  sáng phải tự chuyển trạng thái mà không chờ tải lại). Hai bộ test cố tình lặp cùng bộ ca.

### Added — màu cho từng trạng thái buổi, trên cả bảng và lịch (18/09/2026)

Sáu tình trạng, sáu màu, khai **một chỗ** cho cả badge ở bảng và sự kiện trên lịch. "Chưa chốt"
dùng vàng cảnh báo vì đó là **việc tồn đọng**, không phải trạng thái bình thường. Lịch thêm
**chú giải màu** — bảng có chữ trong badge, còn lịch chỉ có màu.

"Chưa bắt đầu" **không** dùng `--primary`: primary của dự án là xanh lá, cùng họ với
`--status-ok` ("đã xong"), hai ô cạnh nhau trên chú giải gần như một màu.

### Fixed — lịch hiện sai giờ: buổi 18:00 thành "11 giờ" (18/09/2026)

Phát hiện khi soi ảnh chụp màn hình, **không** phải do test: FullCalendar bản không có plugin múi
giờ chỉ hiểu `'local'`/`'UTC'`, đưa tên IANA (`Asia/Ho_Chi_Minh`) thì nó **âm thầm rơi về UTC**.
Bảng danh sách ngay cạnh hiện đúng 18:00 — hai chỗ nói hai giờ khác nhau về cùng một buổi.

Chữa bằng cách quy đổi mốc sang **giờ treo tường** của trung tâm trước khi đưa cho lịch, thay vì
thêm một phụ thuộc chỉ để định dạng giờ. Lỗi có từ trước (chạy lại trên bản gốc cũng ra "11 giờ").

### Changed — chấm sao → chấm tiêu chí RIÊNG giáo viên và trợ giảng (18/09/2026)

*"Phần đánh sao cho mức hài lòng cần thay bằng tiêu chí đánh giá cho giáo viên và trợ giảng như
đã quy định tại HRM, bố trí lại giao diện phần nhận xét."*

Bản 16/09 đã có điểm tiêu chí nhưng **chấm chung cho cả buổi**, nên xếp hạng trợ giảng ở FR-29
thực chất là điểm của giáo viên. Nay mỗi người một cột điểm:

- `DIEM_TIEU_CHI.nguoi_duoc_cham_id` (nullable); UNIQUE mở rộng kèm **`NULLS NOT DISTINCT`** —
  thiếu cờ này thì một tiêu chí có nhiều điểm "chấm chung" trong cùng phiếu.
- Handler kiểm **người được chấm phải thực sự đứng lớp buổi đó** (`NGUOI_DUOC_CHAM_KHONG_DUNG_LOP`)
  — tham số do client gửi, không kiểm thì học viên chấm được giáo viên lớp khác.
- Thống kê tách đúng người; **3 loại điểm cùng tồn tại**, dữ liệu trước 18/09 vẫn tính như cũ
  (quy tắc #1). Kiểm chứng trên tenant thật: cô Lan 5.0 · trợ giảng 3.33, trước đây cả hai 3.0.
- Giao diện: mỗi người một khối kèm nhãn vai trò, bên trong là **bảng** tiêu chí × mức 1–5 (2
  người × N tiêu chí xếp dọc thì phiếu dài mấy màn hình). Ô "mức hài lòng" bỏ khỏi form nhưng
  **vẫn hiện để đọc** ở nhận xét cũ.

**Hai lỗi phân quyền phải chữa kèm**, không thì tính năng không chạy:

1. Học viên gọi endpoint danh mục tiêu chí nhận **403** → frontend `catch` trả rỗng và **âm thầm
   rơi về chấm sao**. Thêm thao tác `TieuChiDanhGia.TuLam` + endpoint hẹp
   `GET /tieu-chi-danh-gia/de-cham`. Trung tâm lập trước 18/09 chạy
   `scripts/cap-quyen-tieu-chi-cho-hoc-vien.sql`.
2. `TieuChiDanhGia` thuộc **HRM**, nên vừa cấp ô đó là học viên "vào được HRM" ⇒ sidebar nhân sự
   và **mất menu Lớp học**. Thêm `ChucNang.MoLoiVaoHeThong` — danh sách hẹp các cặp (chức năng,
   thao tác) không mở lối vào hệ thống của chúng. **E2E `doi-nick-khong-giu-quyen-cu` bắt được
   lỗi này**, tsc và lint không biết gì về việc một ô quyền làm đổi sidebar.

581 test backend · 33 vitest · 42 E2E xanh.


### Fixed — đổi nick xong giao diện vẫn giữ quyền của nick cũ (17/09/2026)

Đăng xuất rồi đăng nhập tài khoản khác thì sidebar/nút vẫn theo **quyền của người vừa thoát**,
phải Ctrl+Shift+R mới đúng. Tái hiện đúng như người dùng báo: từ `admin` đổi sang học viên thì
học viên thấy nguyên menu quản trị — cả *Phân quyền* lẫn *Nhật ký hệ thống*.

**Không rò rỉ dữ liệu** — backend vẫn 403 mọi endpoint ngoài quyền, bấm vào chỉ nhận lỗi. Nhưng
hiện menu người ta không dùng được là sai, và với dữ liệu nghiệp vụ đã tải sẵn (danh sách nhân
sự, khách hàng…) thì đó là dữ liệu phiên trước còn nằm trên màn.

Gốc rễ: mọi `queryKey` trong app đều là **hằng** — `['toi-quyen']`, `['toi-he-thong']`… — tức
không mang danh tính người đăng nhập; cộng với `staleTime: Infinity` ở `useQuyen` thì phiên mới
dùng lại nguyên cache phiên cũ. Chữa bằng `queryClient.clear()` ở cả `dangNhap` và `dangXuat`
(`frontend/src/lib/auth.tsx`), **không** đi thêm `username` vào từng khoá: ~20 chỗ phải nhớ, và
chỗ thứ 21 thêm sau sẽ quên.

Ba điều rút ra khi kiểm chứng:

- **Test E2E đầu tiên vô dụng mà vẫn xanh**: nó dùng `page.goto('/dang-nhap')` để quay về màn
  đăng nhập, mà `goto` là tải lại trang ⇒ cache mất sạch ⇒ xanh **kể cả khi đã gỡ hết bản sửa**
  — đúng cái "Ctrl+Shift+R" người dùng đang phải làm tay. Phải **bấm nút Đăng xuất** mới đi vào
  đường đang hỏng. Mutation test lộ ra điều này, không phải đọc code.
- **Hai `qc.clear()` là thừa có chủ ý**: gỡ một trong hai thì test vẫn xanh (chỉ gỡ cả hai mới
  đỏ). Giữ cả hai vì chúng lo hai việc khác nhau — `dangNhap` lo **đúng** (vào thẳng không qua
  `dangXuat`: phiên hết hạn ở tab khác), `dangXuat` lo **kín** (máy dùng chung). Đã ghi lý do
  ngay tại chỗ để không ai gỡ vì tưởng dead code.
- Bản sửa làm lộ một **race có sẵn** ở `hoc-vien-chi-xem-buoi-hoc.spec.ts`: nó chờ ghi chú "chỉ
  có quyền xem" (vẽ từ *quyền*) rồi đếm ngay ô `select` của bảng điểm danh (đến từ *query khác*).
  Cache trống làm khoảng chờ rộng ra và test đỏ. Đã thêm bước chờ dòng đầu của bảng.

Test mới: `frontend/e2e/doi-nick-khong-giu-quyen-cu.spec.ts` — đi một vòng quản trị → học viên →
quản trị, menu phải **co lại rồi nở ra**, và F5 không được làm đổi gì nữa.


### Chore — dọn 661 tenant rác E2E khỏi DB dev (17/09/2026)

DB dev phình từ việc chạy E2E: mỗi test tự tạo một trung tâm qua `/dang-ky-trung-tam` và không
dọn sau. Đã dọn: **662 → 1 tenant**, **51 MB → 12 MB**, kèm **80 thư mục ảnh MinIO mồ côi**
(2,6 MB → 4 KB). `W686AE9` giữ nguyên 100% — 75 người, 11 tài khoản, 8 lớp, 85 đơn, 32 khách,
4 tiêu chí.

Thêm `scripts/don-tenant-e2e.sql`. Hai điều đáng ghi lại:

- **Xoá thẳng ở `TENANT` KHÔNG chạy được**: nhiều khoá ngoại giữa các bảng nghiệp vụ là
  `RESTRICT` (cố ý, chặn xoá nhầm), nên nó đứng ở `LOP_HOC → NGUOI_DUNG`. Dry-run trên DB bản sao
  lộ ra điều này và rollback sạch.
- Thay danh sách thứ tự viết tay bằng **vòng lặp theo đồ thị khoá ngoại**: mỗi vòng thử xoá mọi
  bảng có `tenant_id`, bảng nào còn bị tham chiếu thì vòng sau thử lại. Danh sách tay sẽ lạc hậu
  im lặng mỗi lần thêm bảng.

Script có ba chốt an toàn: danh sách tenant giữ lại **khai tường minh** (không dựa vào "cái nào
không phải E2E"), dừng nếu mã trong danh sách đó không tồn tại (gõ sai ⇒ xoá sạch), và kiểm
`W686AE9` còn ≥70 người dùng sau khi xoá.

Đây là **nợ N11 tái phát** (12/09 đã dọn 212 tenant). Dọn tay không phải cách chữa —
`globalTeardown` cho E2E mới là.

### Fixed — ghi đơn ở Doanh thu và Lịch sử đơn hàng chưa đồng nhất (17/09/2026)

Chủ sản phẩm báo: *"phần ghi mua hàng tại lịch sử mua hàng và doanh thu đang chưa đồng nhất về cả
tên và thao tác"*. Hai lỗi khác nhau:

**1. Tên** — cùng một việc gọi hai kiểu: *"Ghi mua hàng"* (chi tiết khách) vs *"Thêm đăng ký"*
(Doanh thu). Nay cả hai dùng chung khối từ vựng `donHang`: **Ghi đơn** · **Lịch sử đơn hàng** ·
**Sửa đơn hàng**. Chọn "đơn hàng" vì đúng cho cả khoá học lẫn sản phẩm.

**2. Thao tác** — màn Doanh thu chỉ gửi `khoaHocId`, nên **không ghi được đơn sản phẩm** và
**sửa đơn sản phẩm thì 400** (`PHAI_CHON_DUNG_MOT_MAT_HANG`). Đã kiểm trên dữ liệu thật: **10/85
đơn** hiện có không sửa nổi một lỗi gõ.

Gốc rễ ở `DangKyDto` — nó chỉ trả `TenMatHang` (chuỗi), **không trả id**, nên form sửa không điền
lại được mặt hàng đã chọn. Nay DTO trả `KhoaHocId` + `SanPhamId` (đúng một cái khác null), và màn
Doanh thu có đủ ô chọn loại mặt hàng + số lượng, giống form ở chi tiết khách. Số lượng chỉ hiện
với sản phẩm; đổi loại thì bỏ mặt hàng đang chọn.

Test: +4 integration · +1 E2E. Bốn đột biến kiểm đỏ (DTO bỏ `SanPhamId`, nới luật "đúng một mặt
hàng", đổi lại tên cũ, bỏ ô chọn loại ở màn Doanh thu).

### Fixed — học viên thấy nút sinh lịch và sửa được bảng điểm danh (17/09/2026)

Chủ sản phẩm báo: *"học viên vẫn có thể sinh lịch học và điểm danh trong buổi học. học viên chỉ có
quyền xem thôi"*.

**Không phải lỗ hổng bảo mật** — kiểm bằng tài khoản học viên thật, mọi endpoint ghi đều trả 403
(`sinh-lich`, `chot`, `huy`). Lỗi ở **frontend**: `LichVaDiemDanh.tsx` và `BangDiemDanh.tsx` không
gọi `coQuyen` một lần nào, nên học viên thấy đủ "Sinh lịch", "Sinh lại lịch", "Chốt buổi", "Lưu
điểm danh" và **ô chọn trạng thái điểm danh của cả lớp**. Bấm vào chỉ nhận lỗi đỏ.

Lối vào chính: tab *Điểm danh* gác bằng `DiemDanh` với thao tác mặc định `Xem` — quyền mà học viên
**có**.

Nay mỗi nút gác đúng thao tác của endpoint nó gọi: `LopHoc.SinhLich` (sinh/sinh lại lịch) ·
`BuoiHoc.Them` (thêm buổi) · `BuoiHoc.Huy` · `BuoiHoc.Xoa` · `DiemDanh.Sua` (bảng điểm danh) ·
`DiemDanh.Chot`. Người chỉ có quyền xem thấy bảng ở chế độ **chỉ đọc** kèm một dòng giải thích.

**Suýt sửa hỏng**: bản đầu gom "Thêm buổi" chung cờ với "Sinh lịch" — hai nút gọi hai endpoint gác
hai quyền khác nhau, giáo viên có `BuoiHoc.Them` nhưng **không** có `LopHoc.SinhLich`. Gom một cờ
là giáo viên mất nút. Test kiểm **cả hai chiều** trong cùng một file nên bắt được.

Test: +1 E2E. Ba đột biến tái hiện đúng bug gốc đều kiểm đỏ.

### Added — Tổng quan hiện buổi sắp tới, bấm tới thẳng chi tiết (17/09/2026)

Theo yêu cầu chủ sản phẩm. Màn Tổng quan (học viên · giáo viên · quản trị đều dùng chung) nay có
khối **Buổi sắp tới**: ba buổi gần nhất trong phạm vi người đang đăng nhập, mỗi dòng đủ **tên lớp ·
số buổi · thời gian** (kèm phòng học / link online nếu có), bấm cả dòng là tới thẳng
`/lms/buoi-hoc/{id}`.

Trước đó chỉ có con số `buoiHomNay` — không nói được lớp nào, mấy giờ, và **không bấm được**, trái
đúng nguyên tắc số 1 của màn này: *"mỗi con số phải dẫn tới một màn xử lý"*. Con số đó vẫn giữ làm
bối cảnh.

Ba chốt của truy vấn, mỗi cái sai một kiểu: **gồm cả hôm nay** (buổi 18h tối nay vẫn là việc sắp
tới lúc 8h sáng); mốc **`KetThuc >= bây giờ`** chứ không `BatDau` (buổi đang dạy dở vẫn cần mở để
điểm danh — lấy `BatDau` thì nó biến mất ngay khi chuông reo); **bỏ buổi đã huỷ**.

Test: +1 E2E. Ba đột biến kiểm đỏ — link tới màn lớp thay vì chi tiết buổi, bỏ số buổi khỏi dòng,
backend lấy buổi đã qua.

### Changed — lịch học ưu tiên buổi sắp tới lên đầu (16/09/2026)

Theo yêu cầu chủ sản phẩm. Bảng buổi học ở tab *Lịch & điểm danh* chia hai nhóm có tiêu đề:
**SẮP TỚI** (gần nhất trước) rồi **ĐÃ QUA** (mới nhất trước). Buổi đã huỷ xuống nhóm "đã qua" dù
ngày còn ở tương lai; dòng đã qua hiện mờ hơn; số buổi vẫn hiện nên không mất ngữ cảnh giáo trình.

**Sắp ở frontend, KHÔNG sửa `OrderBy` của API** — endpoint `/lop-hoc/{id}/buoi-hoc` có bốn màn
khác dùng, trong đó `ChiTietBuoiHoc` suy "buổi trước/sau" từ **vị trí trong mảng**: đổi thứ tự ở
API thì nút "buổi sau" nhảy về quá khứ, lỗi im lặng. E2E canh cả hai chiều — đột biến đổi `OrderBy`
ở backend làm đỏ đúng assert "API phải giữ thứ tự theo số buổi".

Kèm theo: vá `e2e/trung-sdt.spec.ts` và `scripts/tao-du-lieu-mau.py` còn **cắm cứng**
`Admin@12345`. Đợt đồng bộ mật khẩu dev hôm nay làm test này đỏ mà tôi không phát hiện ngay — nay
cả hai đọc từ `MK_QUAN_TRI`, mặc định `123456`.

### Changed — đồng bộ mật khẩu tài khoản dev về `123456` (16/09/2026)

Yêu cầu chủ sản phẩm để thử nghiệm nhiều vai trò: 11 tài khoản của tenant dev `W686AE9` nay dùng
chung mật khẩu `123456`, và **tắt cờ buộc đổi mật khẩu** để đăng nhập là vào thẳng.

Thêm `scripts/dong-bo-mat-khau-dev.sh`. Hai điều script làm đúng, đáng ghi lại:

- **Gọi API để băm**, không ghi hash trực tiếp vào DB — ghi tay là tự cài một thuật toán băm thứ
  hai, lệch với `IPasswordHasher` là mọi nick hỏng cùng lúc.
- **Đổi tài khoản đang gọi API SAU CÙNG.** Dry-run lần đầu lộ ra: đổi `admin` trước thì token đang
  cầm hết hiệu lực ngay, 10 nick còn lại nhận **403** — mà script vẫn chạy tới cuối và in ra như
  thành công. Nay có kiểm mã trả về và `exit 1` nếu nick nào không đổi được.

Chỉ đụng 11 tài khoản của `W686AE9`; **378 tài khoản trong 337 tenant rác E2E giữ nguyên** (chúng
sẽ bị xoá khi dọn tenant test, đổi mật khẩu cho chúng là vô ích). Đã backup và dry-run trên DB bản
sao — kiểm cả 11 nick đăng nhập được — rồi mới chạy thật.

### Added — FR-29: thống kê nhân sự + module tiêu chí đánh giá (16/09/2026)

Theo yêu cầu chủ sản phẩm: thống kê ở HRM *"tương tự thống kê tại CRM nhưng chỉ cho nhân viên kinh
doanh, giáo viên và trợ giảng"*, kèm *"các tiêu chí để học viên chấm theo thang 5 thay vì chỉ nhận
xét"*.

**Ba bảng xếp hạng** (`/hrm/thong-ke`), mỗi vai trò một bộ chỉ số:

| Vai trò | Chỉ số |
|---|---|
| Nhân viên kinh doanh | doanh thu · số học viên · chất lượng chăm sóc |
| Giáo viên | số lớp · số buổi dạy đủ · chất lượng giảng dạy |
| Trợ giảng | như giáo viên |

**Module tiêu chí** (`/hrm/tieu-chi-danh-gia`): danh mục do trung tâm tự cấu hình, chia hai nhóm —
`KinhDoanh` (quản lý chấm theo kỳ tháng) và `GiangDay` (học viên chấm từng buổi học). Ba bảng mới:
`TIEU_CHI_DANH_GIA`, `DIEM_TIEU_CHI`, `PHIEU_DANH_GIA_NHAN_VIEN`; migration **chỉ thêm**, không
đụng dữ liệu cũ (đã dry-run trên DB bản sao rồi mới chạy thật).

Quyền mới: `TieuChiDanhGia` [Xem, Them, Sua] · `ThongKeNhanSu` [Xem, Cham].

**Chỗ tính sai mà không có gì báo:** `BUOI_HOC.giao_vien_id = null` nghĩa là *giáo viên chính của
lớp*, không phải "không có giáo viên" — đếm thẳng cột đó thì mọi giáo viên ra 0 buổi (dữ liệu thật
W686AE9: 12/12 buổi đều null). Đột biến bỏ fallback làm đỏ 3 test.

**Một bug tự gây, chỉ test đầu-cuối bắt được:** `BuoiHocController.GuiNhanXetBody` là DTO riêng cho
thân request; thêm `DiemTieuChis` vào command mà quên khai ở DTO đó thì điểm học viên chấm **rơi âm
thầm** — command nhận `null`, handler chạy đúng theo `null`, không lỗi nào.

FR-29 là **cầu nối chéo rộng nhất tới nay** (HRM → CRM + LMS) — đã khai vào `CauNoiDuocPhep` và ghi
vào ADR-0005 kèm giới hạn: chỉ ĐỌC, không gọi handler hệ thống khác, không đọc cột tiền của LMS.

**Hai module RIÊNG, không phải tab của `/hrm`** (theo yêu cầu chủ sản phẩm ngay sau bản đầu). Lý do
quan trọng hơn thẩm mỹ: mỗi module gác bằng **quyền riêng**, nên nhồi vào `/hrm` (gác `NhanSu`) thì
trưởng phòng có `ThongKeNhanSu.Xem` mà không có `NhanSu.Xem` sẽ không thấy mục nào để vào. Ba tab
còn lại vẫn gộp — chúng nói về cùng một tập người. Link `?tab=` cũ vẫn chuyển hướng.

Bẫy khi tách: mục sidebar `/hrm` phải giữ `cuoi: true`, thiếu nó thì `startsWith('/hrm')` khớp luôn
`/hrm/thong-ke` và tiêu đề thanh trên hiện sai. Đã bỏ một nhịp và phải trả lại.

Test: +18 integration · +1 E2E. Bốn đột biến kiểm đỏ (fallback giáo viên, chỉ đếm buổi hoàn thành,
null≠0, frontend không gửi điểm).

### Changed — Thống kê CRM lọc từ ngày → đến ngày (16/09/2026)

Theo yêu cầu chủ sản phẩm: *"phần khoảng thời gian lọc hãy đổi thành từ ngày tới ngày giống khách
hàng và doanh thu"*. Bỏ ô chọn sẵn *12 tháng / 6 tháng / 3 tháng / tháng này*; ba màn CRM nay cùng
một cách lọc thời gian. Vẫn giữ mặc định 12 tháng gần nhất, thêm nút **"Kỳ mặc định"**.

**Lệch một ngày — cái bẫy của màn này.** Handler thống kê so `NgayDangKy < den`, khác màn Doanh thu
(`<= denNgay`). Nên frontend gửi **ngày hôm sau**; gửi thẳng thì mất trọn ngày cuối kỳ (chọn "đến
30/09" mà đơn 30/09 không được tính) — không có gì báo lỗi, chỉ là con số nhỏ hơn thực tế.

**Một lỗi tự gây, tự bắt:** màn này `return` sớm khi không có dữ liệu — hợp lý hồi bộ lọc là ô chọn
sẵn (luôn hợp lệ), nhưng với ô nhập tay thì một kỳ rỗng làm cả trang **kể cả bộ lọc** thành "Không
tìm thấy dữ liệu", người dùng không còn ô nào để sửa và phải F5. Nay chỉ phần thân phụ thuộc dữ
liệu.

Test: +1 E2E. Cả hai mệnh đề kiểm bằng đột biến — bỏ `+1 ngày`, và khôi phục `return` sớm.
Đột biến thứ hai lúc đầu **sống**: ca "khoảng đảo đầu" không bắt được nó vì TanStack Query giữ dữ
liệu của lần gọi trước khi query bị tắt; đã thêm ca **kỳ rỗng** (tái hiện chắc chắn) thì bắt được.

### Added — vai trò Nhân viên kinh doanh (16/09/2026)

Theo yêu cầu chủ sản phẩm: *"vai trò nhân viên => nhân viên kinh doanh. tránh nhầm lẫn"*.

**Thêm vai trò riêng `NhanVienKinhDoanh = 4`, KHÔNG đổi tên `NhanVien`.** Rà dữ liệu thật trước
khi sửa cho thấy trong 6 người `NhanVien` chỉ 4 là sale — còn lại là nhân sự và quản trị hệ thống;
và `NhanVien` chính là vai trò mà seeder gán cho **tài khoản quản trị** của mọi tenant. Đổi nhãn nó
sẽ gọi người quản trị là nhân viên kinh doanh ở mọi trung tâm mới.

| Giá trị | Nhãn |
|---|---|
| `NhanVien = 0` | **Nhân viên khác** (hành chính, nhân sự, kế toán, IT) |
| `NhanVienKinhDoanh = 4` | **Nhân viên kinh doanh** |

- Giá trị **4**, không chen vào giữa: DB lưu `int`, đổi số của giá trị cũ là làm sai dữ liệu đang
  có một cách im lặng (quy tắc #1).
- Hai vai trò dùng chung `HO_SO_NHAN_VIEN` — khác nghiệp vụ, không khác trường hồ sơ.
- Bộ lọc CRM tự nhận vai trò mới (nó liệt kê mọi vai trò không phải học viên).
- `scripts/chuyen-vai-tro-nhan-vien-kinh-doanh.sql` chuyển 4 người sale đang có. Đã backup DB và
  dry-run trên bản sao trước khi chạy thật — `UPDATE 4`, đúng 4 người, admin và nhân sự giữ nguyên.

Test: +7 integration · +1 E2E. Đột biến "quên khai vai trò mới vào `VaiTroNhanSu`" (lỗi im lặng:
tạo được nhưng danh sách không hiện) làm đỏ 5 test; đột biến "đổi nhãn thay vì thêm vai trò" làm đỏ
E2E ở đúng dòng *Quản trị viên*.

### Added — đặt tên tệp hồ sơ nhân sự + hạn mức 10 tệp (16/09/2026)

Theo yêu cầu chủ sản phẩm: *"khi tải tệp hồ sơ nhân sự lên, cho phép đặt tên file để dễ theo
dõi, giới hạn tổng số lượng file là 10"*.

- **Đặt tên lúc tải lên**: chọn tệp mở hộp thoại đặt tên (gợi ý sẵn tên tệp đã bỏ đuôi), tải lên
  xảy ra khi bấm Lưu — huỷ thì không để lại tệp tên máy quét nào trong hồ sơ.
- **Đổi tên tệp đã có**: `PUT /nhan-su/tep/{id}/ten`. Phần lớn hồ sơ đã nằm sẵn trong hệ thống
  mang tên `SCAN_0012.pdf`, không ai xoá rồi tải lại chỉ để sửa tên.
- **Hạn mức 10 tệp mỗi hồ sơ** (không phải toàn trung tâm). Nút tải lên bị khoá hẳn khi đủ, kèm
  dòng `đã dùng n/10 tệp`.

**Đuôi tệp luôn lấy từ tệp thật, không từ tên người dùng gõ** — lấy đuôi họ gõ thì một PDF tải
về thành `.exe`/`.html`, là đường lừa người dùng từ hệ thống nội bộ.

**Một lỗi tự bắt trong lúc làm:** hộp thoại mới dùng chung state lỗi với trang, mà `<Modal>`
dựng bằng `<dialog>` nên luôn ở trong DOM ⇒ thông báo lỗi hiện ở **cả hai** chỗ. Đúng lỗi đã gặp
ở `CoCauToChuc.tsx` hôm nay; lần này E2E bắt (`strict mode violation: resolved to 2 elements`)
thay vì người dùng.

Test: +15 integration (`HoSoNhanSuTests`) · +1 E2E (`tep-ho-so-nhan-su.spec.ts`), kiểm bằng đột
biến cả 5 mệnh đề chính (off-by-one hạn mức, đuôi tệp, phạm vi hạn mức, gửi tên, khoá nút).

### Added — HRM gộp một trang ba tab, bấm sĩ số ra danh sách người (16/09/2026)

Theo yêu cầu chủ sản phẩm: *"cơ cấu tổ chức đang chưa xem được chi tiết danh sách nhân sự"* và
*"hồ sơ nhân viên, cơ cấu, chức vụ đang bị tách biệt"*.

- **Sidebar 3 mục → 1 mục** `/hrm`, ba màn thành ba tab lưu ở `?tab=`. Đường cũ
  (`/hrm/co-cau`, `/hrm/nhan-su`, `/hrm/chuc-vu`) chuyển hướng sang tab tương ứng — link đã lưu
  vẫn vào được. Đổi tab giữ nguyên `phongBanId`.
- **Sĩ số trên cây cơ cấu bấm được** → sang tab Nhân sự đã lọc sẵn phòng đó. Trước đây cây hiện
  sĩ số mà không có đường nào xem *ai*.
- **`/nhan-su` thêm ba bộ lọc**: `phongBanId`, `gomPhongBanCon` (đi xuống **mọi** cấp, không chỉ
  một cấp), `chucVuId`. Dựng tập id trong bộ nhớ thay vì recursive CTE để không mất Global Query
  Filter của multi-tenant (quy tắc #2).

**Một lỗi tự gây, tự bắt trong lúc làm:** cây chỉ đếm người `DangLamViec` còn `/nhan-su` mặc định
trả cả người đã nghỉ, nên bấm vào số `1` ra `2` dòng. Đứt ở **hai** mắt (link không mang
`trangThaiNhanSu`, và màn Nhân sự không đọc tham số đó từ URL) và **không làm đỏ test backend
nào** — chỉ E2E bắt được, vì chuỗi bắc qua ba lớp.

Test: +4 integration (`LocNhanSuTheoCoCauTests`) · +1 E2E (`hrm-mot-trang-ba-tab.spec.ts`).
Cả 5 đều đã kiểm bằng đột biến — không có test rỗng.

### Fixed — dọn rác dữ liệu trong tenant dev (16/09/2026)

Các lượt rà soát 14–16/09 chạy thẳng trên tenant thật `W686AE9` (chốt 12/09: không tạo tenant
mới) nên mỗi lượt để lại một ít rác. Đã rà toàn bộ và dọn đúng năm nhóm, **giữ nguyên toàn bộ
dữ liệu demo** — nó là thứ làm biểu đồ, bộ lọc, thống kê có hình dạng để xem.

| Đã xoá | Vì sao là rác |
|---|---|
| 1 hồ sơ "Cô Lan" trùng tên | Script demo bản cũ tạo mù quáng (đã vá 15/09). Hồ sơ này 0 lớp, 0 hồ sơ giáo viên, không phòng ban — đăng nhập `co.lan` thấy 0 lớp, trông như lỗi phân quyền. Nay `nv5` (4 lớp, 12 buổi) đổi tên thành `co.lan` |
| 3 học viên mồ côi | Không tài khoản, không lớp, không nối khách hàng, không ghi danh khoá online |
| 109 refresh token | Từ ~30 lượt script đăng nhập; còn hạn nên nằm lại mãi |
| 84 object MinIO mồ côi + bucket cũ `langcenter-lms-anh` | Tệp PDF của các tenant test đã xoá. DB không tham chiếu ảnh nào (nợ N5 + N23) |
| 2 database bản sao `thu_gop`, `thu_rac` | Bản sao dựng để chạy thử migration, quên drop |

**Một điều kiện an toàn đã cứu dữ liệu thật:** danh sách học viên mồ côi ban đầu có 4 người,
nhưng script kiểm thêm `GHI_DANH_KHOA_ONLINE` / `BAI_NOP` / `DIEM_DANH` nên giữ lại "Ngô Thị
Nam" — cô ấy **đang học một khoá online**. Xoá theo danh sách 4 người là mất dữ liệu ghi danh.

**Không có bất nhất logic nào** trong dữ liệu nghiệp vụ: 0 học viên lọt vào cơ cấu tổ chức,
0 quyền chức năng chết, 0 khoá ngoại treo. Nên không cần sửa gì thêm.

`scripts/don-rac-du-lieu-thu.sql` — chạy tay, idempotent (mọi lệnh theo điều kiện, không theo
id cứng), sao lưu + chạy thử trên DB bản sao trước. Sau khi dọn: người dùng 78→74, tài khoản
12→11, **khách 32 · đơn 85 · lớp 8 · buổi 12 · ghi danh 48 · ghi danh online 34 · quyền 181 —
không đổi**.

Kiểm chứng sau dọn: 510 backend · 28 vitest · 31 E2E xanh; 11/11 màn không lỗi; tải ảnh vẫn
chạy (bucket **tự tạo lại** qua `BaoDamBucket`, khoá mang `tenantId` đúng thiết kế cách ly);
`co.lan` nối đúng hồ sơ dạy 4 lớp.


### Fixed — xoá phòng ban làm **trắng màn hình** (16/09/2026)

Người dùng báo: *"lỗi khi xóa cơ cấu thì màn hình bị trắng tinh không hiện gì, phải reload lại"*.

**Nguyên nhân.** Xoá thành công (`204`) → cây tải lại (`200`) → `@headless-tree` vẫn giữ id vừa
xoá trong state nội bộ (`expandedItems`, `focusedItem`) và hỏi lại dữ liệu của nó →
`dataLoader.getItem` trả `null` → thư viện làm `if (!data) throw` (`core/dist/index.js:1362`,
bản 1.7) → **React sập, màn trắng tinh**. Xoá thì đã xong ở DB nên reload xong thấy đúng — chỉ
có cảm giác là hệ thống vỡ.

`!data` bắt cả `null` **và** `undefined`, nên trả `null` cho node không còn là sập app. Nay
`getItem` luôn trả một **node giữ chỗ** (object thật, `id` rỗng) và vòng render bỏ nó qua. Node
gốc ảo cũng dùng node giữ chỗ thay vì `null`.

**Lỗi thứ hai tìm được khi vá:** cùng một mã lỗi hiện **hai chỗ** — `<Modal>` luôn nằm trong
DOM, nên điều kiện `!moForm` ở thân trang không ngăn được khối lỗi bên trong form. Người dùng mở
form thêm phòng sau đó còn thấy sẵn lỗi của thao tác trước. Tách `maLoi` (trong form) khỏi
`maLoiTrang` (thao tác trên trang), và dọn lỗi trang mỗi khi mở form.

**Màn Cơ cấu tổ chức trước đó KHÔNG có E2E nào** — đó là lý do lỗi lọt: nó không hiện trong
unit test (không có DOM), không hiện khi `tsc` (kiểu vẫn đúng), và không hiện ở lần tải đầu. Nay
có `co-cau-to-chuc.spec.ts` (2 test) kiểm **"màn còn sống sau khi xoá"** — `#root` còn nội dung,
không `pageerror`, không hàng trống — cho bốn ca: xoá phòng con trong nhánh đang mở, xoá phòng
gốc, xoá phòng con cuối rồi xoá phòng cha, và xoá bị chặn.

Tiêm lại đúng lỗi gốc (`getItem` trả `null`) thì test đỏ với thông báo "MÀN TRẮNG — React đã
sập"; hoàn nguyên state lỗi dùng chung thì test đỏ với "resolved to 2 elements".

Dọn kèm: 17 phòng ban rác do các lần chạy thử tay để lại trong `W686AE9` (chạy thử trên DB bản
sao trước — 6 phòng thật và tag nguyên vẹn, 32 khách / 85 đơn / 6 nhân sự không đổi).


### Added — tag vai trò cho phòng ban: chỉ phòng đánh tag xuất hiện ở module khác (16/09/2026)

Yêu cầu: *"bổ sung tag (nhóm kinh doanh, nhóm giáo viên, nhóm trợ giảng) để nhận diện đúng vai
trò nhóm khi lọc dữ liệu… Không còn hiển thị cả các phòng ban khác, chỉ phòng nào đánh tag mới
có thể xuất hiện, phòng nào không đánh thì chỉ mang tính chất diễn tả khi mở cơ cấu thôi."*

`PHONG_BAN.tag_vai_tro` (nullable): `KinhDoanh` · `GiaoVien` · `TroGiang`. **`null` = phòng chỉ
diễn tả cơ cấu** — hiện trong cây, xếp được nhân sự, nhưng không xuất hiện ở bộ lọc của module
nào. Một tag mỗi phòng (chốt với chủ sản phẩm): nhiều tag thì phòng mang cả `KinhDoanh` và
`GiaoVien` vẫn hiện trong danh sách đội bán hàng, không ai hiểu vì sao.

**Nguồn duy nhất cho mọi bộ lọc:** `GET /phong-ban/nhom-theo-tag?tag=KinhDoanh`. Lọc ở backend,
không để frontend tự lọc cây — "phòng nào xuất hiện ở module nào" là quy tắc nghiệp vụ, để
frontend lọc thì mỗi màn lọc một kiểu và màn mới sẽ quên. Endpoint gác bằng **`DoanhThu.Xem`**,
không `PhongBan.Xem`: nhóm "Nhân sự & Kế toán" xem được doanh thu mà **không** có quyền HRM (đo
trên W686AE9) — gác bằng quyền HRM là bộ lọc của họ rỗng trắng, không lỗi nào hiện ra.

Áp dụng: bộ lọc đội nhóm ở **Khách hàng · Doanh thu · Thống kê CRM** giờ chỉ liệt kê phòng tag
`KinhDoanh`. Trước đó cả 8 phòng đều hiện, kể cả "Phòng đào tạo", "Tiếng Anh", "Tiếng Đức".

**Biểu đồ Thống kê GOM phần còn lại vào mục "Khác", không ẩn.** Đơn của người thuộc phòng không
tag vẫn được tính. Ẩn đi thì tổng biểu đồ nhỏ hơn ô "tổng doanh thu" ngay trên cùng màn và
người đọc không biết tiền đi đâu — kiểm thật: 622.595.000 đ khớp tuyệt đối ở mọi trạng thái tag
(0 phòng tag → toàn bộ vào `KHAC`; 3 phòng tag → 3 cột riêng + `KHAC`).

**Lọc bằng id phòng không tag vẫn chạy**, không trả lỗi: tag quyết định phòng nào *hiện trong ô
chọn*, không chặn truy vấn — link và bookmark cũ tiếp tục dùng được.

**Migration không đoán tag** (quy tắc #1): `AddColumn` nullable + index partial, mọi phòng mặc
định `null`. Đã chạy thử trên DB bản sao trước: 8 phòng / 32 khách / 85 đơn / 6 nhân sự nguyên
vẹn. Chủ trung tâm tự đánh tag trên màn Cơ cấu tổ chức — form có ô chọn kèm gợi ý hệ quả đổi
theo lựa chọn, và badge tag hiện ngay trên cây (xanh cho Kinh doanh, xám cho hai nhóm còn lại).

Khi **chưa phòng nào có tag**, ô chọn đội nhóm hiện *"Chưa phòng ban nào được đánh tag Kinh
doanh — Đánh tag ở Cơ cấu tổ chức →"* kèm link, thay vì rỗng im lặng (rỗng thì người dùng tưởng
hệ thống hỏng).

Test: +6 backend (`TagVaiTroPhongBanTests`) · +1 E2E. Bốn đột biến backend và một đột biến E2E
đều bị bắt, gồm "nguồn bộ lọc trả cả phòng không tag" và "biểu đồ ẩn phần còn lại thay vì gom".
Hai E2E lọc CRM cũ phải cập nhật — chúng tạo phòng rồi mong nó hiện trong ô lọc, đó là kỳ vọng
của hành vi cũ.


### Added — lọc khách hàng & doanh thu theo đội nhóm · nhân viên · và 4 chiều nữa (15/09/2026)

Yêu cầu: *"thêm lọc khách hàng, doanh thu theo (đội nhóm, nhân viên…)"* — kèm đề xuất thêm.

**Mốc quy doanh số: NGƯỜI MANG KHÁCH VỀ** (`KHACH_HANG.created_by_id`), không phải người nhập
đơn. Đúng mốc màn Thống kê CRM đã chốt: lệch mốc thì cùng một đội ra hai con số ở hai màn và
không ai biết số nào đúng. Khách **tự đăng ký** không có ai phụ trách nên tự rơi ra khỏi mọi bộ
lọc đội/nhân viên — đúng ý, đơn của họ không tính vào doanh số cá nhân.

Bốn bộ lọc bổ sung, đều từ dữ liệu **đã có sẵn** (không migration):

| Màn | Thêm | Vì sao |
|---|---|---|
| Khách hàng | đội nhóm · nhân viên · **nguồn khách** · **khoảng ngày tạo hồ sơ** | `nguon` đã có dữ liệu nhưng chưa lọc được, mà nó phân biệt khách tự đến với khách sale mang về |
| Doanh thu | đội nhóm · nhân viên · **hình thức thanh toán** · **sản phẩm** | Hình thức để đối chiếu tiền mặt với sao kê; sản phẩm vì đơn hàng chứa cả khoá và sản phẩm từ FR-20 mà chỉ lọc được khoá |

**Bộ lọc nâng cao ẩn sau nút "Lọc thêm"** kèm badge số bộ lọc đang bật (nguyên tắc UI/UX mục
1). Sáu ô bày hết ra một hàng thì vỡ bố cục, và đóng panel mà còn lọc thì bảng ít dòng một cách
không giải thích được. `LocDoiNhom` là component dùng chung hai màn — chọn đội thì danh sách
nhân viên thu hẹp theo, và bỏ nhân viên đang chọn để không thành "đội A + người đội B" (ra rỗng
mà không có lời giải thích nào trên màn).

**Một lỗi múi giờ tìm được khi viết test.** Lọc khách "đến ngày X" dùng `denNgay.Date.AddDays(1)`
— `.Date` bỏ mất offset nên mốc thành `00:00 giờ MÁY CHỦ` (UTC+7), cắt mất 7 giờ cuối ngày:
khách tạo lúc 17:16 UTC biến mất khỏi kết quả "hôm nay". Nay quy mốc theo **múi giờ trung tâm**
rồi mới so với `CreatedAt` — cùng bài học với FR-15 và Thống kê CRM.

Test: +7 backend (`LocCrmTests`) · +2 E2E (`loc-crm.spec.ts`). **Sáu đột biến**, trong đó ba
cái lọt lần đầu và phải viết lại test:

- "quên truyền bộ lọc xuống endpoint tổng hợp" → bị bắt ngay (`[Theory]` cho từng bộ lọc).
- "lọc đội theo người NHẬP ĐƠN" → **lọt**, vì test cho mỗi nhân viên tự tạo khách rồi tự nhập
  đơn nên hai mốc trùng nhau. Sửa: một đơn do người khác nhập hộ (ca thật: kế toán nhập).
- "bỏ hẳn lọc nguồn" → **lọt**, vì dữ liệu toàn `NhanVienTao` nên phép cộng vô tình đúng. Sửa:
  kiểm cả chiều LOẠI, không chỉ chiều giữ.
- Hai E2E ban đầu chạy trên tenant rỗng nên **xanh cả khi bỏ bộ lọc**. Sửa: dựng dữ liệu phân
  biệt được (2 đơn khác hình thức; 2 khách khác đội).

**Sửa kèm:** hai E2E dùng `getByRole('button', {name: /thêm/i}).first()` — regex đó giờ khớp cả
nút "Lọc thêm" đứng trước trong DOM, nên mở panel lọc thay vì modal. Đổi sang tên nút chính xác.


### Fixed — rà soát v1, đợt 2 (15/09/2026)

**Lỗi validation lộ cấu trúc nội bộ.** Gửi body sai kiểu thì ASP.NET trả nguyên văn
*"The JSON value could not be converted to
GiapTech.LangCenter.API.Controllers.V1.LopHocController+SinhLichBody. Path: $.ngayKhaiGiang |
LineNumber: 0 | BytePositionInLine: 27"* kèm `traceId`. Ba thứ sai cùng lúc: lộ namespace +
tên class, lộ chi tiết chỉ người vận hành cần, và trả câu tiếng Anh thay vì mã lỗi (quy tắc
#3). `ExceptionMiddleware` không cứu được vì model binding thất bại **trước khi** vào action.

Nay tuỳ biến `InvalidModelStateResponseFactory`: trả `DU_LIEU_KHONG_HOP_LE` kèm **tên trường**
sai (dữ liệu của client, form cần để tô đỏ đúng ô) và lọc tên tham số kỹ thuật (`body`, `$.`).
Canh bởi `KhongRoChiTietNoiBoTests` (7 test) — có cả **chiều ngược** để không ai lách bằng
cách trả body rỗng; hai đột biến đều bị bắt.

**Nợ N27 — form khoá trực tuyến thiếu hộp xác nhận.** Bốn form ghi (tạo khoá, sửa khoá, thêm
bài, cấp quyền học) là ngoại lệ duy nhất trong dự án từ 13/09. Nay đã theo đúng quy ước; E2E
`khoa-online.spec.ts` cập nhật theo (nó vốn phải viết khác đi vì chính lỗi này).

**Quyền module mới không tới ba nhóm mặc định.** `TenantSeeder` chỉ chạy lúc tạo trung tâm,
nên trung tâm tạo trước FR-26 có nhóm Giáo viên / Trợ giảng / Học viên **không có quyền Học
trực tuyến nào** — giáo viên không soạn được khoá, học viên không mở được bài, dù chức năng
đã xong. Kiểm thật trên W686AE9: cả ba nhóm đều 0 ô quyền online.

`scripts/bo-khuyet-quyen-nhom-mac-dinh.sql` (68 cặp, sinh tự động từ `NhomQuyenMacDinh` rồi
lọc qua `ThaoTacTheoChucNang`) — chạy **tay**, `ON CONFLICT DO NOTHING`, chỉ thêm không xoá,
in ra những gì sắp thêm trước khi thêm. Không tự động lúc khởi động vì đó là ghi vào dữ liệu
đang có (quy tắc #1): admin đã cố ý bỏ một ô thì lần khởi động sau không được cấp lại.

Chạy thử trên DB bản sao trước đã cứu một lỗi: script thiếu cột `created_at` (NOT NULL, thêm
12/09) nên INSERT đỏ — transaction rollback, bản sao không hỏng. Sau khi vá: Giáo viên 18→32,
Trợ giảng 15→21, Học viên 10→16, Quản trị viên giữ nguyên 107; chạy lần hai không thêm gì.

**Script dữ liệu mẫu tạo hồ sơ TRÙNG TÊN.** `tao-du-lieu-mau.py` tạo nhân sự mù quáng, nên
chạy trên tenant đã có người là sinh hồ sơ thứ hai cùng tên. Hậu quả thật trong W686AE9: hai
hồ sơ "Cô Lan" — tài khoản `co.lan` nối hồ sơ dạy **0 lớp**, còn 4 lớp gán cho hồ sơ của
`nv5`. Đăng nhập bằng `co.lan` thấy 0 lớp, trông y như lỗi phân quyền. Nay script dùng lại hồ
sơ cùng tên nếu đã có.

### Security — rà soát chuẩn bị bản v1 (15/09/2026)

Rà theo luồng thao tác thật để chốt bản đóng gói chính thức. Bốn lỗi **chặn phát hành**, tất cả
nằm ở tầng hạ tầng/cấu hình — không phải logic nghiệp vụ.

**1. Production thiếu HOÀN TOÀN header bảo mật.** `Caddyfile` trong repo có đủ HSTS,
`X-Frame-Options`, `nosniff` — nhưng **Caddy không còn được dùng** (VPS dùng Nginx + certbot có
sẵn, xem `docker-compose.yml`), và cấu hình Nginx thì chỉ sống trên VPS, không có trong repo.
Đọc repo tưởng đã an toàn, thực tế không có header nào. Đây chính là cách một lỗ hổng biến mất
khỏi tầm mắt: cấu hình bảo mật không nằm cùng chỗ với mã.

Nay có [`deploy/nginx/langcenter.conf`](./deploy/nginx/langcenter.conf) trong repo, **đã dựng
Nginx thật để kiểm**: 6 header ra đủ, hạn mức chặn đúng (bắn 8 request → 4 cái sau nhận 429),
và `X-Forwarded-For` client tự đặt bị **ghi đè** bằng IP thật — điểm sống còn vì
`GioiHanTanSuat.LayIp` đọc phần tử cuối, nếu Nginx *append* thì ai cũng vượt được hạn mức.
Xoá `Caddyfile` production (mồ côi, gây hiểu lầm), giữ `Caddyfile.dev` vì dev thật dùng.

**2. Rò chi tiết nội bộ ra endpoint ẩn danh.** `/dang-ky-trung-tam` trả
`chiTiet = ex.Message` — chỗ duy nhất trong `src/` làm vậy, và đúng trên endpoint mở ra
Internet. Nay chỉ trả mã lỗi, chi tiết vào log (quy tắc #3).

**3. Thiếu `JWT_SECRET` thì app khởi động IM LẶNG rồi 500 lúc đăng nhập.** Khối cấu hình JWT
bọc trong `if (!string.IsNullOrEmpty(...))`, nên thiếu khoá là không đăng ký authentication nào
— mà `/health` vẫn trả 200, deploy vẫn xanh. Kiểm độ dài chỉ có lúc *phát hành* token, quá
muộn. Nay fail-fast lúc khởi động, kèm kiểm ≥32 ký tự; đã thử thật cả hai ca (thiếu / 8 ký tự).

**4. `/auth/lam-moi-token` là endpoint ẩn danh duy nhất không có hạn mức.** Lý do miễn trừ cũ
("có phát hiện tái sử dụng, chặt hơn rate limit") lẫn hai mối đe doạ: phát hiện tái sử dụng
chống **đánh cắp token**, không chống **gây tải** — mỗi request vẫn tốn một truy vấn DB. Nay có
policy riêng 60/phút, **rộng hơn** `XacThuc` (10/phút) có chủ ý: dùng chung sẽ đăng xuất oan cả
văn phòng sau NAT dùng một IP. Đã gỡ khỏi danh sách miễn trừ của `GioiHanTanSuatTests`.

### Fixed — ba lỗi tìm được khi rà theo luồng

- **Cảnh báo trùng số điện thoại mất màu**: `border-status-warn` / `bg-status-warn` — token
  **không tồn tại** (thật là `status-cho`). Tailwind im lặng bỏ qua nên nền trong suốt hoàn
  toàn: cảnh báo cần nổi bật nhất lại hiện như văn bản thường. Cùng lỗi ở FR-15 Tổng quan.
- **`NhatKy` thiếu `key`**: `.map` trả về hai `<tr>` bọc trong `<>` — cú pháp Fragment ngắn
  **không nhận `key`**, nên `key` trên `<tr>` bên trong là vô dụng. Không chỉ là cảnh báo:
  React tái dùng DOM theo thứ tự nên hàng đang mở rộng có thể giữ chi tiết của hàng khác. Nay
  dùng `<Fragment key>`, và **bật luật `react/jsx-key`** trong oxlint để lần sau build đỏ.
- **Bật `react/jsx-key`** — lint trước đó chỉ bật 2 luật, nên cả lớp lỗi này lọt.

### Added — hai chốt chặn tự động mới

- `scripts/check-token-mau.py`: mọi class `status-*` và `var(--*)` phải tồn tại thật trong
  `tailwind.config.js` / `index.css`. Cần script riêng vì tên token là **chuỗi** — `tsc` không
  kiểm, lint không biết Tailwind config, và Tailwind im lặng bỏ qua class sai. Đây là lỗi thứ
  **ba** cùng loại trong dự án (`--cho`, `status-warn` ×2), tất cả chỉ ảnh chụp mới bắt được.
  Đã kiểm ngược: tiêm lại cả ba lỗi thật thì script đỏ, kèm gợi ý token đúng.
- Luật lint `react/jsx-key`.


### Changed — thiết kế lại màn phân quyền: bảng → lưới thẻ, modal → trang riêng (14/09/2026)

Phản hồi của chủ sản phẩm: *"thiết kế form phân quyền quá xấu"*. Đúng — bản trước là giải pháp
kỹ thuật cho một bảng quá rộng, không phải giải pháp thiết kế.

**Chẩn đoán.** Sau khi tách thành 18 thao tác, tab LMS thành bảng **15 cột**; nhãn dài ("Cấu
hình ma trận quyền") phải **xoay dọc** mới vừa. Tệ hơn, ma trận rất **thưa** — 49 ô có nghĩa
rải trên 300 vị trí — nên mắt không lần được hàng nào ứng với cột nào, và `Sinh lịch học` chiếm
một cột suốt chiều cao bảng dù chỉ đúng một chức năng cần.

**Đổi trục.** Mỗi chức năng một **thẻ**, thao tác nằm trong thẻ: nhãn nằm ngang, không còn ô
trống, mỗi thẻ mang số đếm riêng (`4/7`). Trong thẻ chia hai nhóm — `Xem · Thêm · Sửa · Xóa`
trước, thao tác đặc thù sau một đường kẻ. Ô là **nhãn bấm được** (`<label>` bọc `<input
sr-only>`), không phải checkbox trần: mang luôn tên thao tác, vùng bấm rộng, vẫn giữ Tab/Space
và trình đọc màn hình.

**Modal → trang riêng** `/quan-tri/phan-quyen/:id`: gửi được link tới đúng nhóm quyền, F5 không
mất chỗ, nút Back hoạt động. Đúng quy ước đã chốt *"bản ghi có nhiều mặt → trang riêng"*. Thanh
Lưu dính đáy. Trang danh sách giữ modal cho việc tạo nhóm (một ô tên) rồi chuyển sang trang
cấu hình.

**Mô tả hệ quả ngay cạnh ô cần cân nhắc.** `ChucNang.CanCanNhac` (13 cặp) đánh dấu quyền không
đảo ngược được, leo thang đặc quyền, dính tiền, hoặc mở rộng phạm vi dữ liệu; UI hiện câu giải
thích: *"Chốt sổ — khoá sổ điểm danh, và ghi Vắng cho mọi người chưa khai. Không sửa lại được."*
Backend chỉ trả **dấu hiệu**, câu chữ nằm ở `i18n.ts` (quy tắc #3).

**Mẫu vai trò.** Ba nút Giáo viên · Trợ giảng · Học viên áp bộ quyền dựng sẵn rồi tinh chỉnh,
thay vì tick hai chục ô từ số không. `NhomQuyenMacDinh` chuyển từ `Infrastructure/Seed` lên
`Domain/Common` để UI và seeder dùng **chung một nguồn** — không sinh bản sao thứ hai sẽ trôi
khỏi nhau. Mẫu **thay** chứ không cộng dồn, nhưng **giữ** ô lạc hậu (quy tắc #1).

Sửa kèm: `hsl(var(--cho))` là token **không tồn tại** (tên thật `--status-cho`, và dự án dùng
lớp Tailwind `status-cho`) nên ô cần cân nhắc khi bật mất hẳn màu lẫn dấu tích. Bỏ màu nhấn
khỏi số đếm và số tài khoản — dùng màu cảnh báo cho thông tin bình thường làm mất giá trị của
nó ở chỗ thật sự cần.

Test: +16 vitest cho phép tính (28 tổng) · +2 E2E (26 tổng). Ba đột biến trên hàm thuần và hai
trên E2E đều bị bắt, gồm đột biến "mẫu cộng dồn thay vì thay" và "tab giữ state riêng".


### Changed — ma trận phân quyền theo thao tác THẬT (14/09/2026)

Yêu cầu: *"tôi cần đầy đủ danh sách chức năng kèm thao tác thực tế trong chức năng đó chứ
không chỉ thêm sửa xóa xem cơ bản, các quyền cần thực tế, chính xác để phân quyền chặt chẽ"*.

**Vấn đề:** màn phân quyền hiện đủ bốn ô `Xem · Thêm · Sửa · Xoá` cho mọi chức năng, nên **31
trên 108 ô tick cũng không làm gì** (`NhatKyHeThong.Xoa` — nhật ký chỉ ghi thêm; `ChucVu.Xem` —
bị `NhanSu.Xem` thay; `HocOnline.Sua`…). Người cấu hình không biết ô nào có tác dụng nên tick
bừa cho chắc. Đồng thời bốn ô CRUD không diễn đạt nổi nghiệp vụ: "chốt buổi học" và "sửa điểm
danh" đều mượn `Sua`, nên không tách được quyền giáo viên chính với trợ giảng.

**14 thao tác đặc thù mới** (`enum HanhDong`, số ≥ 10 — giá trị 0–3 giữ nguyên vì DB lưu số
nguyên): `Duyet` `Chot` `Huy` `SinhLich` `ThuTien` `Cham` `TuLam` `DocTep` `QuanLyTep`
`CauHinhTien` `CauHinhQuyen` `HoanTat` `XepNhanSu` `GuiXepLop`.

**6 chức năng mới** tách từ chức năng đang bị dùng chung: `HoSoNguoiDung` (tách khỏi
`TaiKhoan` — người sống lâu hơn tài khoản), `GhiDanhLop`, `XepLop`, `NhanXetBuoiHoc`,
`ChamSocKhachHang`, `ThongKeDoanhThu`.

**Ma trận nay THƯA:** `ChucNang.ThaoTacTheoChucNang` khai từng chức năng có đúng thao tác nào;
UI chỉ hiện bấy nhiêu ô, ô không áp dụng để **trống** (không phải checkbox mờ). **540 → 106 ô.**

**Sửa lỗi rò rỉ kèm theo:** học viên trước đây có `NhanXetBuoiHoc.Xem`, nhưng handler dùng
quyền đó với nghĩa "đọc nhận xét của MỌI người" — tức học viên đọc được phản hồi riêng của bạn
cùng lớp. Nay học viên chỉ có `TuLam`; endpoint `GET /buoi-hoc/{id}/nhan-xet` gác bằng `TuLam`
(thao tác hẹp nhất) và handler đọc thêm `Xem` để quyết định phạm vi.

**`PhanQuyen.Sua` → `CauHinhQuyen`:** frontend còn kiểm quyền `Sua` không còn tồn tại, nên nút
Sửa nhóm quyền bị ẩn với mọi người.

**Quyền phạm vi dữ liệu tách thành nhóm riêng** trên UI (`ChucNang.PhamViDuLieu`): nó không
chặn endpoint mà mở rộng tập dữ liệu thấy được — cấp thừa thì rò rỉ **mà không có lỗi nào
hiện ra**. Trộn chung một bảng làm người cấu hình không phân biệt được hai hành xử.

**Dọn 57 hàng quyền chết** trong `QUYEN_CHUC_NANG` bằng `scripts/don-quyen-o-chet.sql` — chạy
tay, không tự động lúc khởi động (xoá dữ liệu đang có, quy tắc #1). Nhóm quản trị vẫn đủ 106 ô.

**Từ nay chức năng mới phải khai quyền trong cùng PR** (quy tắc #9 mở rộng, mục 11 của
`quy-uoc-code.md`). Bốn chốt chặn tự động:

| Canh gì | Ở đâu |
|---|---|
| Endpoint gác bằng quyền chưa khai → 403 cho cả quản trị | `MaTranQuyenPhaiKhopThucTeTests` |
| Quyền đã khai mà không endpoint nào dùng (ô chết) | *(chiều ngược, cùng file)* |
| Nhóm mặc định cấp ô màn phân quyền không hiện | *(cùng file)* |
| Thiếu nhãn tiếng Việt / thiếu giá trị trong kiểu TS | `scripts/check-nhan-phan-quyen.py` |

**Một lỗi tự gây ra và đã vá:** tôi xoá `KhoaOnline.Xem` vì test "ô chết" báo không endpoint
nào dùng — nhưng nó là quyền **phạm vi**, `PhamViKhoaOnline.LocKhoa` đọc để phân biệt người
soạn với người học. Mất nó thì khoá vừa tạo biến mất khỏi màn của chính người tạo. 489 test
backend xanh hết, chỉ E2E bắt được; nay có test canh riêng quét `CoQuyenAsync` ở tầng phạm vi.

Test: +11 backend (490 tổng), 24 E2E xanh. Mọi test mới đều thử đột biến, kể cả đột biến làm
hỏng chính regex đọc mã nguồn — test đọc mã nguồn mà regex sai thì xanh một cách vô nghĩa.


### Added — cảnh báo trùng số điện thoại ngay khi gõ (14/09/2026)

Yêu cầu: *"nếu tên và số điện thoại cùng đã tồn tại thì báo khách hàng đã tồn tại và cho phép
mở xem chi tiết"*.

**Giữ tiêu chí chặt hơn yêu cầu.** Hệ thống đang chặn trùng **chỉ theo số điện thoại** —
UNIQUE partial index ở tầng DB. Đổi sang "tên **và** sđt" sẽ **nới lỏng** ràng buộc: hai người
cùng số điện thoại khác tên sẽ tạo được, trong khi số điện thoại là thứ định danh một người.
Chủ sản phẩm chốt giữ nguyên SĐT là duy nhất.

**Cảnh báo ngay khi gõ, không đợi bấm Lưu.** Trước đây người dùng bấm Lưu mới biết trùng, rồi
phải đóng form đi tìm khách đó bằng tay. Nay gõ xong số là hiện *"Số này đã là của Lê Ngọc An"*
kèm nút **Mở hồ sơ khách này →** đi thẳng tới view chi tiết.

- Thêm tham số `soDienThoaiChinhXac` cho `GET /khach-hang` — khớp **chính xác**, khác `timKiem`
  khớp một phần (`0901` khớp một phần trả về cả chục khách, không trả lời được "số này đã có ai").
- Chỉ gọi API khi số dài ≥ 9 ký tự; sửa chính khách đó thì không coi là trùng.

Test: 1 backend + 1 E2E. Đột biến đầu **không bắt được** vì hai số thử không phải tiền tố của
nhau nên `Contains` và `==` cho cùng kết quả — sửa thành cặp `0988111` / `09881112222`.


### Changed — dữ liệu mẫu dựng thẳng vào trung tâm đang test (14/09/2026)

Bản trước tạo trung tâm mới mỗi lần chạy, nên **mã đổi liên tục** (`TAJZDEC` → `GJX4Z77` →
`87ET3SF` → `MMP89QG`) và lần nào cũng phải nhớ mã khác — phiền khi test tay. Chủ sản phẩm chốt:
*"dùng luôn cổng thật W686AE9, không cần xoá mỗi lần nữa"*.

- `scripts/tao-du-lieu-mau.py` dựng thẳng vào `W686AE9`, đăng nhập bằng tài khoản sẵn có.
- Thêm `scripts/xoa-du-lieu-nghiep-vu.sql` — xoá dữ liệu nghiệp vụ nhưng **giữ hạ tầng đăng
  nhập** (tài khoản · nhóm quyền · thiết lập · phòng ban · chức vụ). Chạy lại bộ dữ liệu không
  làm mất đường vào hệ thống.
- Script **dừng lại và báo** nếu trung tâm còn khách hàng, thay vì chồng dữ liệu lên nhau.
- Mật khẩu quản trị đọc từ biến môi trường `MK_QUAN_TRI`, tách khỏi mật khẩu của các tài khoản
  script tạo — đổi cái này không làm hỏng cái kia.


### Added — vitest: test frontend đầu tiên của dự án (14/09/2026)

Vá **triệt để** lỗi 417% (phễu tính % sai bản chất). Sửa công thức thôi chưa đủ: nó nằm trong
biểu thức nhúng giữa JSX nên **không gì canh được** và có thể tái diễn.

- Tách phép tính ra `components/bieu-do/tinh-toan.ts` — hàm thuần, không JSX, không hook.
- 12 test trong `tinh-toan.test.ts`, chạy ~0.5s bằng `npm test`.
- Vitest dùng chung `vite.config.ts`, `include` giới hạn `src/**/*.test.ts` — không thì nó quét
  cả `e2e/` của Playwright và cố chạy test trình duyệt trong Node.
- Component **gọi chính hàm đó**, không giữ bản sao — nếu không thì test canh một thứ và màn
  hình chạy một thứ khác.

**Bốn đột biến kiểm đỏ**, trong đó có đúng công thức cũ gây ra 417%.

Quét thêm 14 phép tính % khác trong frontend: ba chỗ chia cho biến có thể bằng 0 (`% so kỳ
trước`, `tỷ lệ đã thu`, `tỷ lệ hoàn thành`) đều **đã chặn đúng** từ trước. Lỗi phễu là duy nhất
thuộc loại "công thức sai bản chất", không phải lỗi kỹ thuật lặp lại.

Quy ước mới ở [`docs/08-quy-uoc/quy-uoc-code.md`](docs/08-quy-uoc/quy-uoc-code.md) mục 10, với hai câu hỏi bắt buộc
cho mọi phép chia hiển thị — câu thứ hai (*"kết quả có thể vượt 100% không?"*) là câu bắt được
lỗi này.


### Added — script dựng dữ liệu demo (14/09/2026)

`scripts/tao-du-lieu-mau.py` dựng một trung tâm demo đầy đủ **qua API thật**, không `INSERT`
thẳng DB: dữ liệu phải đi qua đúng mọi quy tắc nghiệp vụ — tự gán `tenant_id`, bốn cột audit,
validator, mã hoá mật khẩu, ghi nhật ký. `INSERT` thẳng tạo ra dữ liệu mà chính hệ thống không
bao giờ tạo được, nên test trên đó không nói lên gì.

Quy mô: 4 phòng ban · 6 nhân sự · 50 học viên · 32 khách · ~80 đơn rải 13 tháng · 8 lớp ·
3 khoá trực tuyến (19 bài, 41 lượt ghi danh) · 69 lần thu tiền · lịch sử chăm sóc đủ 4 bước phễu.

Hạt giống ngẫu nhiên **cố định** nên chạy lại cho ra cùng bộ số — ảnh chụp và con số đối chiếu
được giữa các lần.

### Fixed — phễu bán hàng tính % sai bản chất (14/09/2026)

Phễu tính tỷ lệ **so với bước liền trước**, nhưng `TrangThaiKhachHang` là trạng thái **hiện
tại** và các bước **loại trừ nhau** — khách đã mua thì không còn ở "đang tư vấn". Chia cho bước
trước ra những con số vô lý: dữ liệu demo hiện *"Đã mua 25 · **417%**"* vì 25/6.

Đổi sang **% trên tổng**; nay ba bước cộng lại đúng 100%. Phễu tích luỹ thật (mỗi bước là tập
con của bước trước) mới dùng được "% so bước trước" — dữ liệu ở đây không phải loại đó.

Lỗi này chỉ lộ ra khi có **dữ liệu đủ nhiều**: với 2-3 khách thì mọi tỷ lệ đều dưới 100%.


### Fixed — N14: giáo viên đọc được hồ sơ mọi học viên trung tâm (14/09/2026)

Nợ đáng lo nhất còn lại. Endpoint `/hoc-vien` gác bằng `TaiKhoan.Xem` — quyền nhóm Giáo viên có
sẵn kèm chú thích *"xem học viên lớp mình"* — nhưng handler **không lọc gì**. Ý định của quyền
và hành vi thật lệch nhau: giáo viên đọc được số điện thoại, địa chỉ, ngày sinh, tên và điện
thoại phụ huynh của **mọi** học viên.

Không tầng nào hiện có bắt được: `[RequirePermission]` cho qua vì họ đúng là có quyền, Query
Filter chỉ lọc tenant, và `IPhamViLopHoc.LocTheoPhamVi` chỉ nhận `IQueryable<LopHoc>`.

Thêm `LocHocVienTheoPhamVi` — tầng phạm vi nay áp cả cho **hồ sơ con người**, không chỉ lớp.

**Chỉ áp khi tập vai trò đúng bằng `{HocVien}`.** Màn lớp học gọi cùng query đó để chọn người
thêm vào lớp; lọc ở đó thì giáo viên chỉ thấy học viên **đã ở trong lớp** — tức không bao giờ
thêm được ai mới. Vá lỗ hổng xong chặn oan người đang dùng là đúng thứ quy tắc #1 cấm.

4 test mới, **hai đột biến kiểm đỏ ở hai chiều ngược nhau**: bỏ lọc (rò rỉ trở lại) và lọc quá
tay (chặn oan màn lớp học).

> Một nhánh tôi suýt viết là **mã chết**: "học viên chỉ thấy chính mình". Nhóm Học viên không có
> `ChucNang.TaiKhoan` nào nên họ nhận 403 ngay ở cổng, không bao giờ chạm tới phép lọc. Test đổi
> thành khẳng định đúng điều đó.


### Changed — đồng bộ tài liệu sau bốn ngày làm việc (14/09/2026)

Số liệu trong tài liệu lạc hậu tới 4 ngày. Rà và cập nhật:

| Chỗ | Cũ | Nay |
|---|---|---|
| `README.md` | 20/24 FR · 387 test | **27/28 FR · 464 test · 23 E2E** |
| `CLAUDE.md` | 23/24 FR · 440 test · 37 bảng | **27 FR · 464 test · 42 bảng** |
| `docs/01-tong-quan/ke-hoach.md` | 444 test · 22 migration | **464 test · 24 migration** |
| `docs/05-database/erd.md` | 37 bảng | **42 bảng** |

Sửa ba chỗ mô tả sai hiện trạng:

- **"Ba tầng bảo vệ"** → **bốn**: thêm `IPhamViKhoaOnline` (13/09). Cần riêng vì
  `IPhamViLopHoc` bám vào `LOP_HOC`, mà khoá trực tuyến không có lớp nào.
- `hoc-tap-truc-tuyen.md` còn mô tả cấp tài khoản ở màn `/lms/hoc-vien` — **màn đó đã bỏ** 13/09.
  Nay hướng nối đảo ngược: CRM tạo hồ sơ và nối luôn.
- Bảng FR thiếu **FR-25 → FR-28**.

Thêm hai nhật ký: [13/09 elearning](./docs/nhat-ky/2026-09-13-elearning.md) ·
[14/09 thống kê CRM](./docs/nhat-ky/2026-09-14-thong-ke-crm.md).


### Added — FR-28: thống kê CRM với biểu đồ (14/09/2026)

Màn `/crm/thong-ke`, gác bằng `DoanhThu.Xem` — số tiền toàn trung tâm, người trực tổng đài
không nên thấy doanh số cả đội.

**Doanh số của một đơn tính cho người TẠO HỒ SƠ KHÁCH** (`KHACH_HANG.created_by_id`). Không
dùng "người nhập đơn" (lệch khi kế toán nhập hộ) và không dùng "người đang chăm" — cái sau làm
**báo cáo tháng trước tự đổi số** mỗi lần bàn giao khách.

Sáu nhóm: 4 ô số dẫn · doanh thu theo tháng · theo cá nhân · theo đội nhóm · theo mặt hàng ·
theo nguồn khách · phễu bán hàng.

**Bảng màu kiểm bằng script, không ước lượng bằng mắt.** Bản đầu tôi tự chọn bị báo ba lỗi
không nhìn ra được: xanh lá đọc thành xám (chroma 0.083), tím lẫn xanh dương khi mù màu đỏ
(ΔE 4.3), cam thiếu tương phản (2.76:1). Bản cuối **ALL CHECKS PASS** cả light lẫn dark.

Biểu đồ dựng bằng **SVG thuần, không thêm thư viện** — bốn dạng cần dùng đều là vài chục dòng,
trong khi recharts kéo theo 100-300KB.

> Dự án **chưa có công tắc nền tối** — CSS `.dark` viết sẵn từ trước nhưng chưa mã nào bật được.
> Token biểu đồ dark đã đặt đúng chỗ, sẽ tự chạy khi có công tắc.


### Changed — bỏ module Học viên khỏi LMS, quản lý tập trung ở CRM (13/09/2026)

Theo yêu cầu chủ sản phẩm: *"module này không cần vì học viên giờ quản lý tập trung tại CRM"*.

- **Xoá** `frontend/src/pages/dao-tao/HocVien.tsx`, route `/lms/hoc-vien`, mục menu, và redirect
  từ đường cũ `/hoc-vien`.
- **Thêm** "Cấp tài khoản học viên" vào menu thao tác màn Khách hàng (CRM). Tạo từ đây thì hồ
  sơ **tự nối** `KHACH_HANG.nguoi_dung_id` — một con người không thể thành hai hồ sơ ở hai hệ
  thống, đúng rủi ro khiến việc tạo hồ sơ được gom về một chỗ.
- Mục chỉ hiện khi khách **chưa** có hồ sơ học viên, và người dùng có cả `TaiKhoan.Them` lẫn
  `KhachHang.Sua`.
- Cờ `PhamViNguoiDung.chonKhachHang` (FR-25, thêm hôm qua) **bỏ luôn**: hướng nối nay đảo
  ngược — CRM tạo hồ sơ chứ không phải LMS chọn khách. Để lại là mã chết.

**Endpoint `/hoc-vien` GIỮ NGUYÊN** — 2 chỗ khác vẫn dùng: chọn người khi cấp quyền khoá online,
và danh sách nối hồ sơ ở CRM. Bỏ màn hình không có nghĩa là bỏ API.

Sửa kèm: form cấp tài khoản ban đầu **thiếu hộp xác nhận lưu** — mọi thao tác ghi khác trong dự
án đều có từ 07/09. Ở đây đáng giá hơn bình thường: nó tạo một con người mới và nối cứng với
khách hàng, mà giao diện không có đường gỡ.


### Added — FR-26 giao diện: soạn và học khoá trực tuyến (13/09/2026)

Bước 3/4. Elearning **dùng được đầu-cuối** từ đây (bài tập chấm điểm ở bước 4).

- `/lms/khoa-online` — **một màn cho cả hai vai trò**, nội dung tự đổi theo quyền: giáo vụ thấy
  cột "học viên", học viên thấy cột "tiến độ". Backend đã lọc phạm vi nên hai vai trò gọi cùng
  một endpoint.
- `/lms/khoa-online/:id` — tab Bài học (ai cũng thấy) + tab Học viên (chỉ người điều phối).
- Bài không đọc được hiện **ổ khoá** thay vì để người dùng bấm rồi nhận 404: họ cần biết nội
  dung đó tồn tại và vì sao mình chưa vào được.
- Menu gác bằng `HocOnline` chứ không `KhoaOnline` — học viên phải thấy menu để vào khoá mình
  học, mà họ không có quyền soạn.

### Fixed — sửa bài học ghi đè nhầm nội dung bài khác (13/09/2026)

Lỗi **chỉ E2E thấy được**. `Modal` giữ children khi đóng (nó chỉ đóng thẻ `<dialog>`), nên
`defaultValue` chỉ áp dụng đúng **lần mount đầu**. Mở sửa Bài 1 sau khi vừa soạn Bài 2 thì ô nội
dung hiện nội dung Bài 2 — bấm Lưu là ghi đè Bài 1 (quy tắc #1).

`tsc` xanh, 456 test tích hợp xanh, vì lỗi nằm ở vòng đời component chứ không ở handler. Vá bằng
`key={formBai?.id}` để React dựng lại form mỗi lần đổi bài.

> Test đầu tiên tôi viết cho chỗ này **không bắt được** — nó chỉ soạn một bài, nên không phân
> biệt nổi "nạp đúng nội dung" với "giữ lại nội dung lần trước". Phải hai bài khác nội dung.

### Fixed — E2E `url-he-thong-con` lạc hậu từ 12/09 (13/09/2026)

Test bấm mục "Học phí" trong sidebar, mà mục đó đã bỏ khỏi sidebar hôm 12/09 khi ẩn tiền khỏi
LMS (N18) — tôi sửa sidebar mà không cập nhật test. Nó chỉ đỏ khi chạy **cả bộ** E2E nên không
ai thấy suốt một ngày. Đổi sang mục "Tài liệu".


### Added — FR-26 backend: khoá học trực tuyến (13/09/2026)

Bước 2/4. **4 bảng mới, không bảng nào trỏ sang CRM** — quản trị cấp quyền học bằng tay.

- `KHOA_ONLINE` · `BAI_HOC_ONLINE` · `GHI_DANH_KHOA_ONLINE` · `TIEN_DO_BAI_HOC`
- **3 chức năng phân quyền tách rời**: `KhoaOnline` (soạn) · `GhiDanhKhoaOnline` (cấp quyền) ·
  `HocOnline` (học). Gộp lại thì ai sửa được bài cũng cấp được quyền — kể cả cho chính mình.
- **`IPhamViKhoaOnline` — tầng phạm vi thứ tư**, ba nhánh: ghi danh còn hạn · bài công khai ·
  người soạn. Cần riêng vì `IPhamViLopHoc` lọc theo `LOP_HOC` mà khoá online không có lớp.
- Lọc ở **hai mức** — khoá và bài. Thấy khoá không đồng nghĩa đọc được mọi bài trong đó: học
  viên hết hạn thấy đủ tên bài nhưng chỉ mở được bài `CongKhai`.
- Không xoá được khoá đã có người học (`KHOA_ONLINE_DA_CO_NGUOI_HOC`): xoá sẽ Cascade cả ghi
  danh lẫn tiến độ, tức xoá dấu vết học tập của người đã trả tiền (quy tắc #1).
- Thu quyền học **không** xoá tiến độ; gia hạn thì học tiếp từ chỗ cũ.

6 test, **4 đột biến kiểm đỏ**: bỏ kiểm hạn · bỏ nhánh công khai · `LocBaiHoc` không lọc gì ·
bỏ chặn khoá nháp.


### Added — FR-25: nối hồ sơ học viên với khách hàng CRM (13/09/2026)

Bước 1/4 của học tập trực tuyến. Người mua khoá online là `KHACH_HANG` ở CRM, chưa phải học
viên; quản trị tạo tài khoản học viên và **nối lại** để một con người không thành hai hồ sơ.

- `TaoNguoiDungCommand.KhachHangId` **tuỳ chọn** — học viên học thử hay được tặng khoá thì
  không có đơn nào ở CRM; bắt buộc nối sẽ biến ca hợp lệ thành ca không nhập được.
- Ghi vào `KHACH_HANG.nguoi_dung_id` — cột đã có, FR-21 dùng khi duyệt vào lớp. **Không copy**
  họ tên/email sang `NGUOI_DUNG`.
- Chặn khách đã nối hồ sơ khác (`KHACH_HANG_DA_NOI_HO_SO_KHAC`): quan hệ một-một, ghi đè sẽ âm
  thầm cắt hồ sơ cũ khỏi lịch sử mua hàng của chính họ (quy tắc #1).
- Ô chọn chỉ hiện ở màn Học viên (LMS), khi TẠO MỚI, và khi người dùng có `KhachHang.Xem` —
  thiếu điều kiện cuối thì giáo vụ chỉ có quyền LMS nhận 403 ở một ô họ không cần dùng.

### Fixed — lỗ hổng thứ hai trong lưới canh ranh giới hệ thống con (13/09/2026)

`RanhGioiHeThongConTests` chỉ quét ba thư mục `Crm/`, `DaoTao/`, `NhanSu/` — nên `QuanTri/`,
`DangNhap/`, `Common/` **hoàn toàn ngoài lưới**. Thêm `db.KhachHangs` vào
`QuanTri/NguoiDung/NguoiDungDtos.cs` mà cả bộ test vẫn xanh.

Hôm qua vá lỗ hổng *"namespace không thấy `db.X`"*; hôm nay là *"lưới không phủ hết thư mục"* —
cùng một bài học: **danh sách những-chỗ-được-kiểm phải là danh sách đóng**.

Nay mọi thư mục phải rơi vào một trong ba nhóm khai tường minh: `ThuMucHeThong` ·
`ThuMucDungChung` (vẫn quét) · `ThuMucMienTru` (không quét, có lý do). Thêm
`Moi_thu_muc_phai_nam_trong_luoi_hoac_duoc_khai_mien_tru` canh chiều ngược.

> Bản đầu của chính test chiều ngược đó **không thể đỏ** — nó hỏi "thư mục có được quét không",
> mà câu trả lời luôn là có. Phát hiện khi tiêm đột biến tạo thư mục mới.


### Fixed — gộp hai cột trùng nghĩa + thêm khoá ngoại cho cột audit (13/09/2026)

Hai sót của lần thêm 4 cột audit hôm qua, lộ ra khi bàn về khách vãng lai.

- **4 bảng có HAI cột cùng nghĩa**: `LOP_HOC`, `KHACH_HANG`, `BAI_TAP`, `BAI_KIEM_TRA` đã có
  `nguoi_tao_id` từ trước, thêm `created_by_id` vào `BaseEntity` thành ra có cả hai — cùng gán
  `ICurrentUser.UserId`, cùng trỏ `NGUOI_DUNG`. Gộp về `created_by_id`, chuyển dữ liệu bằng
  `COALESCE` (ưu tiên giá trị mới hơn).
- **Cột audit không có khoá ngoại** — nghiêm trọng hơn. Chú thích nói "trỏ `PERSON.id`" nhưng
  không gì ép; trong khi cột cũ nó thay thế thì **có** FK. Nay áp **74 FK** `SET NULL` cho cả
  `CreatedById` lẫn `UpdatedById` trên mọi entity.

Hai bẫy chỉ lộ khi sinh migration, `dotnet build` xanh cả hai lần: `HasOne(typeof(...))` tạo
**108 cột bóng** `CreatedById1`; và `NGUOI_DUNG` tự tham chiếu làm EF tưởng hai navigation là
một quan hệ 1-1.

Thêm `Lop_nhap_chi_nguoi_tao_thay`: nhánh "lớp nháp chỉ người tạo thấy" dùng đúng cột vừa đổi mà
**không test nào canh** — đổi sai thì 444 test vẫn xanh trong khi lớp nháp lộ cho người khác.
Đột biến đã kiểm đỏ.

### Added — khách vãng lai: cột `KHACH_HANG.nguon` (13/09/2026)

`NhanVienTao` (mặc định) / `TuDangKy`. Lưu cột chứ không suy từ `created_by_id is null`: null ở
đó đã mang sẵn hai nghĩa khác (khách cũ trước 12/09, người tạo đã bị xoá), chồng nghĩa thứ ba
làm "khách tự đăng ký" và "dữ liệu cũ" không phân biệt được — mà đó đúng là con số báo cáo doanh
số cá nhân dựa vào.


### Added — FR-15 Tổng quan: mã FR cuối cùng chạy đầu-cuối (12/09/2026)

`GET /api/v1/toi/tong-quan` + màn `TongQuan.tsx` viết lại. **24/24 FR** chạy đầu-cuối.

Hai chỗ làm **khác kế hoạch**, đều có lý do:

- Kế hoạch ghi *"3 dashboard Admin / Giáo viên / Học viên"* → làm **một màn**. `IPhamViLopHoc`
  lọc đúng phạm vi từng người rồi, nên cùng một truy vấn cho ra con số đúng với từng người —
  admin thấy toàn trung tâm, giáo viên thấy lớp mình dạy, học viên thấy lớp mình học. Ba bản sao
  là ba chỗ phải sửa khi đổi, và trái với cách dự án làm phân quyền (quy tắc #9).
- Kế hoạch ghi *"cảnh báo nợ học phí"* → **bỏ**: LMS không hiển thị tiền học nữa (N18, cùng
  ngày). Canh bởi `Khong_co_truong_tien_nao_trong_DTO`.

**Năm con số, mỗi số dẫn tới một màn xử lý** — nguyên tắc giữ từ bản base: *"một con số không
kèm đường đi tiếp chỉ làm người dùng biết có việc mà không biết làm ở đâu"*. Nên DTO cố tình
**không** có "tổng số học viên" hay "tổng số lớp".

- **Việc tồn đọng** (chỉ hiện khi > 0): buổi quá hạn chưa điểm danh · bài nộp chưa chấm ·
  yêu cầu chờ xếp lớp.
- **Bối cảnh**: buổi hôm nay · lớp đang hoạt động.
- `choXepLop` trả **0** với người không có `LopHoc` + `Sua` — hàng chờ chỉ có nghĩa với người
  điều phối được; trả số cho người không bấm được là mời họ vào ngõ cụt (đúng lỗi menu
  10/09/2026).
- **"Hôm nay" theo múi giờ trung tâm**, không phải UTC: buổi 6h sáng giờ Việt Nam là 23h UTC
  *hôm trước*, lấy ngày theo UTC sẽ đếm thiếu.
- Endpoint **không `[RequirePermission]`** — mọi người đăng nhập đều thấy màn chủ; lý do khai
  trong danh sách ngoại lệ của `MoiEndpointPhaiDuocGacTests`.

Đặc tả: [`docs/06-nghiep-vu/thong-ke.md`](docs/06-nghiep-vu/thong-ke.md).


### Changed — LMS không hiển thị tiền học nữa; chỉ CRM nắm số tiền (12/09/2026)

Đóng nợ **N18** theo hướng khác hẳn kế hoạch. Nợ ghi *"số đã thu ở CRM không chảy sang sổ học
phí LMS"* và ba phương án đề xuất đều là **đồng bộ hai sổ**. Chủ sản phẩm chọn hướng thứ tư:

> *"LMS không quản lý tiền học nữa, cũng không hiển thị tiền. Bảo mật thông tin — chỉ CRM mới
> nắm được số tiền."*

Hai sổ lệch nhau vì **có hai sổ**. Bỏ một sổ thì không còn gì để đồng bộ.

- **`LopHocDto.HocPhi` và `HocVienTrongLopDto.HocPhiApDung` LUÔN trả `null`.** Trước đó gác bằng
  `IPhamViHocPhi.DuocXemTienCuaLop`; bỏ cổng đó là **chặt hơn**, không lỏng hơn — không còn
  nhánh nào trả ra số tiền nên không còn chỗ để sai.
- Giữ nguyên trường trong DTO thay vì xoá: xoá là breaking change, mà `null` đã có nghĩa "không
  được xem" từ trước nên frontend xử lý sẵn.
- **Bỏ mục Học phí khỏi sidebar LMS** và **bỏ tab Học phí** khỏi view chi tiết lớp.
- **Route `/lms/hoc-phi` GIỮ LẠI** có chủ ý: bookmark và link đã gửi không chết, bật lại chỉ cần
  thêm một dòng menu. Endpoint vẫn gác bằng `HocPhi.Xem` như cũ.
- **Dữ liệu và schema giữ nguyên hoàn toàn** — `KHOAN_THU_HOC_PHI`, `LOP_HOC.hoc_phi`,
  `LOP_HOC_HOC_VIEN.hoc_phi_ap_dung` đều còn. FR-21 **vẫn ghi** học phí từ đơn CRM khi duyệt vào
  lớp; CRM và báo cáo đọc từ đó. Đây là lựa chọn **đảo ngược được**.

**Test đổi theo, và mạnh hơn.** Ba test cũ trong `RoRiHocPhiTests` khẳng định *"học viên thấy
mức của chính mình"* và *"admin thấy đủ mọi số tiền"* — nay sai. Gộp thành một test:
`Khong_ai_thay_tien_hoc_qua_API_cua_LMS_ke_ca_quan_tri`, duyệt **cả bốn vai trò**, kèm **chiều
ngược** kiểm dữ liệu vẫn còn trong DB (thiếu nó thì xoá sạch cột tiền cũng làm test xanh).

Sáu test nghiệp vụ về tiền (`XepLopTests`, `LopHocTests`) chuyển sang **đọc thẳng DB** qua helper
`HocPhiTrongDb`/`TienTrongDb`: hành vi *"FR-21 ghi đúng số từ đơn CRM"* vẫn phải đúng, chỉ là
không kiểm qua API LMS được nữa.

Đột biến (trả lại `l.HocPhi` cho API) làm đỏ đúng test với thông báo *"quản trị KHÔNG được thấy
học phí lớp"*.

### Fixed — Đóng nợ N16 và N12: bộ test xanh hết (12/09/2026)

E2E từ **16 xanh / 4 đỏ** thành **20 xanh / 0 đỏ**; backend hết đỏ ngẫu nhiên.

**N16 — bốn test E2E lạc hậu.** Hai test `dang-nhap-tra-ma` chờ chữ "đội" thời dự án bóng đá.
Hai test `quan-tri` lạc hậu **sâu hơn** nợ mô tả: chúng mở modal Tài khoản để điền `#diaChi`,
nhưng modal đó không còn ô địa chỉ — nó đã sang `/hrm/nhan-su` qua **hai lần dịch chuyển** (tách
người ≠ tài khoản 07/09, chia ba hệ thống con 08/09). Cả hai còn thiếu bước **xác nhận lưu**
(thêm 07/09 cho mọi thao tác ghi).

**N12 — KHÔNG phải "test chớp nháy".** Test đổi **ký tự cuối** chữ ký base64url để tạo token
giả. Chữ ký HS256 là 32 byte = 43 ký tự, nên ký tự cuối chỉ mang **2 bit có nghĩa**: đo được
**16 nhóm ký tự cho ra cùng chữ ký** (`A`,`B`,`C`,`D` là một nhóm). Rơi trúng cùng nhóm thì chữ
ký không đổi, token vẫn hợp lệ, API trả 200 thay vì 401. Xác suất ~25% mỗi lần — không liên quan
chạy riêng hay chạy cả bộ. Nay đổi ký tự **ở giữa**; chạy 5 lần đơn + 3 lần toàn bộ đều xanh.

> Nợ này bị chẩn đoán sai hai ngày. Nhãn "flaky" là lời giải thích dễ chấp nhận và nó khiến
> không ai tìm nguyên nhân thật.

Bắt được thêm một lỗi khi chạy cả bộ: `modal-long-nhau.spec.ts` đọc `api.length`, nhưng endpoint
hàng chờ đã đổi sang phân trang cùng ngày → sửa thành `api.tongSoDong`.

### Added — Tài liệu quy ước viết mã cho toàn dự án (12/09/2026)

[`docs/08-quy-uoc/quy-uoc-code.md`](docs/08-quy-uoc/quy-uoc-code.md) — quy ước áp cho cả C#, TypeScript, SQL và tài
liệu. Trước đó chỉ có `quy-uoc-migration.md` nói về DB, và nó còn ví dụ từ **dự án bóng đá cũ**
(`TRAN_DAU`, `DONGGOP_QUY`, `cau_thu_id`) — đã sửa sang ví dụ thật của dự án này.

Chín mục, trong đó ba mục rút từ lỗi đã thực sự xảy ra:

- **Ranh giới ngôn ngữ đặt tên** — bảng/entity/biến tiếng Việt không dấu; migration và từ vựng
  kỹ thuật tiếng Anh; chuỗi hiển thị qua i18n. Không trộn hai thứ tiếng trong một định danh.
- **Quy ước `null` trong lệnh cập nhật** — `null` = giữ nguyên, `""` = chủ động xoá, `[]` = bỏ
  hết. Quy tắc #1 đã bị vi phạm hai lần vì chỗ này.
- **Test phải kiểm chiều ngược và chứng minh bằng đột biến.** Kèm bài học 12/09: một test audit
  tạo và sửa bằng cùng một người nên đột biến vẫn qua — phải dùng hai người khác nhau.
- **Mục 9: đổi tên hàng loạt** — đọc trước khi làm, rút từ lần thất bại cùng ngày.

### Changed — ADR-0006 ghi rõ trạng thái thật (12/09/2026)

Phần **cột audit đã xong**; phần **đổi tên tiếng Anh đã chốt nhưng HOÃN thi hành**. Thêm mục
"Lần thử 12/09/2026 và vì sao dừng": đã đổi xong 37 bảng + 149 cột + 37 entity + 24 hằng trên DB
thật, rồi dừng ở 148/376 test đỏ và 108 tên trường JSON frontend, và **hoàn nguyên**.

Hai sai lầm ghi lại để không lặp:

1. **Tưởng tách được "đổi DB" khỏi "đổi code"** — `UseSnakeCaseNamingConvention()` suy tên cột
   TỪ tên property, nên hai việc là một; và property đổi thì tên trường JSON đổi theo, kéo cả
   test lẫn frontend.
2. **Regex hàng loạt trên 100.000 dòng** — ba lỗi ngữ nghĩa lọt qua trình biên dịch, nguy nhất
   là chuỗi `"NguoiDung"` trong `SuyChucNang()` bị đổi làm nhật ký mất trường chức năng mà build
   vẫn xanh.

Từ điển thuật ngữ trong ADR **vẫn dùng được** — đã đối chiếu khớp 100% với 37 bảng, 149 cột và
24 hằng thật.

### Added — Bốn cột audit trên mọi bảng + ADR-0006 đặt tên tiếng Anh (12/09/2026)

Theo yêu cầu chủ sản phẩm: *"cần cột người tạo, người sửa, ngày tạo, ngày sửa để check lịch sử
dữ liệu khi cần"*, và *"nhất quán tiếng Anh cho tên bảng, hàm, biến"*.

**[ADR-0006](docs/02-kien-truc/adr/0006-dat-ten-tieng-anh-va-cot-audit.md)** chốt cả hai quyết
định, thay thế quy ước *"tiếng Việt không dấu"* cũ. Ranh giới: **mã nguồn tiếng Anh, giao diện và
URL tiếng Việt** — route `/lms/hoc-vien` giữ nguyên vì đó là thứ người dùng Việt thấy, đổi sang
`/lms/students` không phục vụ mục tiêu open-source mà lại phá bookmark.

Trạng thái trước: `ngay_tao`/`ngay_cap_nhat` có ở 37/37 bảng, `nguoi_tao_id` chỉ **4/37** (thêm
lẻ tẻ), người sửa **0/37**.

- **`BaseEntity` nay có 4 cột**: `CreatedAt` · `UpdatedAt` · `CreatedById` · `UpdatedById` —
  đủ **37/37 bảng**. Đổi tên hai cột cũ sang tiếng Anh cùng lúc (bước đầu của ADR-0006).
- `AppDbContext.SaveChangesAsync` **tự gán cả bốn**, cùng cách đã dùng cho `TenantId`: chỗ nào
  để handler tự điền là chỗ sẽ có người quên.
- **`CreatedById` KHÔNG đổi khi cập nhật** (`IsModified = false`). Gán ở nhánh chung thì người
  sửa âm thầm trở thành "người tạo" — không có gì báo vì cả hai đều là `Guid` hợp lệ.
- Nullable + FK `SetNull`: hàng có từ trước không truy ngược được; lệnh chạy bởi hệ thống
  (seeder, job nền, endpoint ẩn danh) không có người dùng; nhân viên nghỉ việc bị xoá thì dữ
  liệu nghiệp vụ **không** biến mất theo.
- **Không thay `AUDIT_LOG`** (FR-16) — hai cơ chế trả lời hai câu khác nhau: cột cho *"ai sửa
  lần cuối"* (1 truy vấn, hiện được trên UI), log cho *"toàn bộ lịch sử sửa"* kèm trường nào đổi.
- Migration `ThemCotAudit`: `Up` chỉ `AddColumn` + `RenameColumn` — **không mất dữ liệu** (quy
  tắc #1). 74 `DropColumn` nằm ở `Down`, đúng vai trò hoàn tác.

**Test suýt xanh sai.** Bản đầu tạo và sửa bằng **cùng một người**, nên đột biến (bỏ hẳn chốt
giữ `CreatedById`) vẫn qua — giá trị ghi đè bằng đúng giá trị cũ. Phải tạo người thứ hai và
assert `NotEqual(taoBoi, suaBoi)` thì đột biến mới đỏ.

### Changed — Tab Học viên của lớp: gọn lại + modal thông tin kèm nhân viên kinh doanh (12/09/2026)

Theo yêu cầu chủ sản phẩm.

- **Ô "Thêm học viên" và khối "Đang chờ xếp lớp" vào MODAL**, không bày sẵn trên bảng. Trước đó
  mỗi lần chỉ muốn xem danh sách đều phải cuộn qua hai khối không dùng tới — mà xem danh sách
  mới là việc làm thường xuyên, thêm người chỉ thỉnh thoảng. Cùng hướng với form sửa lớp đã
  chuyển vào modal 09/09.
- Modal giữ **hai đường riêng biệt**, không gộp: "Đang chờ xếp lớp" (học phí từ **đơn CRM**, gồm
  miễn giảm đã chốt) và "Thêm trực tiếp" (học phí từ **lớp**). Gộp thì người dùng không biết
  mình đang áp mức nào — lỗi tiền bạc. Badge số người chờ hiện ngay trên nút mở modal.
- **Cột mới `KHACH_HANG.nguoi_tao_id`** (migration `ThemNguoiTaoKhachHang`) — nhân viên kinh
  doanh đã tạo hồ sơ khách. Handler tự gán từ `ICurrentUser.UserId`, **chỉ ở nhánh TẠO MỚI**:
  gán ở phần ghi trường chung sẽ biến người sửa thành người tạo mà không có gì báo.
- Nullable + `SetNull`: khách tạo trước 12/09 không truy ngược được ai tạo, và nhân viên nghỉ
  việc bị xoá thì hồ sơ khách **không** được biến mất theo — đó là tài sản của trung tâm.
- **`HocVienTrongLopDto.TenNhanVienKinhDoanh` gác riêng bằng `KhachHang.Xem`**, không để lộ theo
  `LopHoc.Xem`. Endpoint này gác `LopHoc.Xem` — quyền mà giáo viên và học viên đều có; đúng cái
  bẫy đã làm rò rỉ học phí 07/09/2026. Học viên **không** thấy kể cả dòng của chính mình: ai bán
  mình không phải thông tin của mình.
- **Modal thông tin học viên** (menu ⋯ → Xem thông tin): email, điện thoại, ngày vào lớp, học
  phí, NVKD, ghi chú. Bảng bỏ cột email (dài, hiếm khi đọc lướt), số điện thoại xuống dưới tên.
- `tenNhanVienKinhDoanh` null có **ba nghĩa** (không đủ quyền · thêm tay không qua CRM · khách
  cũ) nên UI **ẩn hẳn dòng** thay vì hiện "—" — dấu gạch làm người dùng tưởng dữ liệu mất.

### Added — Test canh ranh giới hệ thống con qua DbSet (12/09/2026)

`RanhGioiHeThongConTests` chỉ bắt tham chiếu **namespace** (`using ...Application.Crm`), **không
bắt** `db.KhachHangs` vì mọi `DbSet` nằm chung trong `IAppDbContext`. Phát hiện khi thêm tên NVKD:
cầu nối mới lọt qua lưới cũ mà test vẫn xanh.

Thêm `Khong_doc_thang_DbSet_cua_he_thong_khac_ngoai_cau_noi_da_khai` + sửa test chiều ngược để
nhận ra cầu nối kiểu này (nếu không, cầu nối vừa khai bị báo "lạc hậu" ngay). Đột biến (bỏ khai
cầu nối) → đỏ kèm tên file và `db.KhachHangs`.

### Changed — Hàng chờ xếp lớp: phân trang, tìm kiếm, bảng gọn hơn (12/09/2026)

Theo yêu cầu chủ sản phẩm *"làm gọn hơn, vì sau có thể có nhiều học viên"*.

- **`GET /lop-hoc/cho-xep-lop` nay trả `KetQuaTrang`** (20 dòng/trang) thay vì mảng trần. Trước
  đó hàng chờ vài trăm dòng về hết một lần — đúng điều `ThamSoTrang` cảnh báo: *"tải hết về rồi
  mới cắt sẽ chậm dần và không ai để ý cho tới khi quá muộn"*. **Breaking change nội bộ**, nhưng
  không tăng version API vì endpoint chưa có client ngoài (ADR-0003).
- **Tìm theo tên học viên hoặc số điện thoại** (`?timKiem=`). Đếm `tongSoDong` **sau khi lọc** —
  đếm trước thì thanh phân trang báo 50 trang trong khi chỉ có 1 kết quả.
- Dùng `ToLower().Contains()` như các màn danh sách khác, **không** `EF.Functions.ILike`: đó là
  hàm của Npgsql mà `Application` không được phụ thuộc provider (quy tắc #10).
- **Bảng gọn lại**: gộp *người gửi + ngày gửi* thành một cột (ẩn ở màn hẹp, thông tin xuống dòng
  dưới tên để không mất); gộp *điện thoại + ghi chú* một dòng có `truncate` + `title` — ghi chú
  500 ký tự từng đẩy một dòng cao gấp ba, nay mọi dòng cao đều **53px**.
- **Từ chối vào `MenuThaoTac`**, giữ nút Duyệt ra ngoài: duyệt là việc làm hàng chục lần mỗi
  phiên, bắt bấm hai lần cho thao tác chính là tính thêm một cú bấm vào mọi học viên. Cột thao
  tác từ ~210px còn ~140px.
- Badge số ở tab và tiêu đề dùng `tongSoDong`, không `duLieu.length` — nếu không thì badge báo
  20 trong khi hàng chờ có 25.
- Badge đếm ở `LopHoc.tsx` xin `soDong=1` rồi đọc `tongSoDong`, không kéo cả danh sách về chỉ để
  `.length`.
- Danh sách chọn người chờ **trong lớp** (`HocVienCuaLop`) xin `soDong=200`: đó là danh sách chọn
  để lấp chỗ, không phải bảng duyệt — mặc định 20 sẽ cắt mất người chờ lâu nhất.
- Trang trống phân biệt *"chưa ai chờ"* vs *"tìm không thấy"* — cùng một câu thì người dùng tưởng
  hàng chờ rỗng trong khi chỉ gõ sai tên.
- Canh bởi 2 test mới. Đột biến (đếm trước khi lọc) làm đỏ **cả hai**.

### Added — Tab Tổng quan của lớp hiện khoá học (12/09/2026)

Dòng "Khoá học lớp này dạy" trong tab Tổng quan; lớp chưa gán thì hiện "Chưa gán khoá học" chứ
không để trống. Dữ liệu có sẵn từ `GET /lop-hoc/{id}`, không thêm request nào.

### Added — Lớp học gán khoá học (tối đa 3) + cảnh báo lệch khoá khi duyệt (12/09/2026)

Theo yêu cầu chủ sản phẩm. **Đóng nợ N19** — trước đây `LOP_HOC` không nối `KHOA_HOC` nên lúc
duyệt học viên, hệ thống không biết đơn CRM có khớp lớp không; người điều phối phải tự đối chiếu
tên khoá bằng mắt.

- **Bảng mới `LOP_HOC_KHOA_HOC`** (migration `ThemLopHocKhoaHoc`, 37 → 38 bảng). Chỉ
  `CreateTable`, không đụng bảng nào có dữ liệu (quy tắc #1).
- Bảng trung gian chứ không 3 cột `KhoaHoc1Id/2/3`: ba cột thì mọi truy vấn "lớp nào dạy khoá X"
  phải `OR` ba lần và quên một cột là lọt, còn thêm khoá thứ tư phải đổi schema.
- **Giới hạn 3 ép ở validator, không ở schema** — con số do nghiệp vụ đặt, đổi nó không nên cần
  migration. `Distinct()` trước khi đếm: gửi cùng một khoá ba lần không phải 3 khoá.
- `UNIQUE(lop_hoc_id, khoa_hoc_id)` ở tầng DB (quy tắc #8). FK về `KHOA_HOC` là **RESTRICT**
  không Cascade: xoá khoá đang được lớp dạy sẽ âm thầm bỏ liên kết và lớp mất căn cứ đối chiếu.
- **Cảnh báo lệch khoá khi duyệt** — `KHOA_HOC_KHONG_KHOP_LOP`. Là **cảnh báo, KHÔNG chặn**:
  lần gọi đầu trả mã lỗi kèm `duLieu` (khoá của đơn · khoá của lớp · tên lớp) để UI hỏi lại;
  người duyệt đồng ý thì client gọi lại với `boQuaCanhBaoKhoaHoc: true`.
- Cờ mặc định **false** để client cũ (hoặc ai gọi API trực tiếp) vẫn nhận được cảnh báo thay vì
  bỏ qua âm thầm.
- Dùng `AppException.DuLieu` chứ không nhét tên khoá vào chuỗi message: frontend dựng câu tiếng
  Việt đầy đủ mà API vẫn chỉ trả **mã lỗi** (quy tắc #3).
- **Lớp chưa gán khoá thì KHÔNG cảnh báo**: mọi lớp tạo trước 12/09 đều rỗng, cảnh báo hết sẽ
  thành tiếng ồn và người duyệt học cách bấm qua mà không đọc.
- **Không kiểm `DangBan`** khi gán: khoá ngừng bán vẫn đang được dạy ở lớp đã mở (FR-19 — đã bán
  thì ngừng bán, không xoá). Chặn ở đây sẽ không sửa nổi lớp cũ khi khoá của nó ngừng bán.
- Lệnh cập nhật giữ quy ước `null = giữ nguyên` (quy tắc #1): form không gửi `khoaHocIds` thì
  khoá đang gán còn nguyên; danh sách rỗng mới là chủ động bỏ hết.
- **UI**: ô chọn khoá trong form lớp (tối đa 3, chặn chọn cái thứ 4 ngay tại UI), hộp cảnh báo
  "Vẫn duyệt" ở **cả hai** đường duyệt — tab Chờ xếp lớp và tab Học viên của lớp.
- Canh bởi 4 test mới. Đột biến (coi như không bao giờ lệch) làm đỏ đúng test cảnh báo, 28 test
  khác vẫn xanh.

### Changed — Trạng thái tham gia lớp suy động từ bảng ghi danh (12/09/2026)

Theo yêu cầu chủ sản phẩm. Gốc vấn đề: `TenLopDaXep` suy từ **trạng thái yêu cầu xếp lớp**, nên
gỡ học viên khỏi lớp thì CRM vẫn báo "Đã vào lớp X" mãi — yêu cầu vẫn `DaXep`.

- **Bỏ chốt `DON_DA_DUOC_XEP_LOP`**: đơn đã xếp lớp nay **vẫn gửi được yêu cầu mới** — học thêm
  lớp, học lại, hoặc xếp lại sau khi bị gỡ khỏi lớp. Trước đây ba ca đó đều bế tắc: đơn đã
  "DaXep" thì người bán không gửi được yêu cầu nào nữa.
- **Giữ chốt `DA_GUI_YEU_CAU_XEP_LOP`**: mỗi khoá chỉ gửi tiếp khi yêu cầu hiện tại **đã duyệt
  hoặc đã từ chối**. Hai yêu cầu cùng chờ trên một đơn làm người điều phối thấy hai dòng trùng
  mà không biết duyệt cái nào. Partial unique index ở DB giữ nguyên.
- **`DangKyKemThuDto` thay `TenLopDaXep`** bằng `CacLopDangHoc` · `CacLopDaHoc` ·
  `DangThamGiaLop` · `TenLopDangHoc` — đọc trực tiếp `LOP_HOC_HOC_VIEN`. Yêu cầu `DaXep` trở về
  đúng vai trò **lịch sử** ("đã từng được duyệt vào lớp X"), không còn kiêm việc mô tả trạng
  thái hiện tại.
- **Hệ quả: gỡ khỏi lớp và huỷ lớp tự động đúng**, không cần viết đồng bộ ngược. Cùng nguyên tắc
  "công nợ tính động, không lưu cột" của FR-14.
- "Đang tham gia" = lớp **không** `DaKetThuc`/`DaHuy` **và** học viên `DangHoc`/`BaoLuu`. Lớp đã
  đóng hoặc người đã nghỉ rơi sang `CacLopDaHoc` — vẫn trả lời được "đã từng học lớp nào".
- **UI**: badge trạng thái lớp và nút "Gửi yêu cầu" **không còn loại trừ nhau** — đã vào lớp vẫn
  gửi tiếp được. Chỉ khi đang chờ thì nút mới ẩn. Thêm badge `daHocLop` cho lớp đã đóng.
- Mã lỗi `DON_DA_DUOC_XEP_LOP` xoá khỏi `i18n.ts` (backend không còn phát) — để không ai tưởng
  hành vi đó còn.
- **`LOP_HOC` chưa có FK về `KHOA_HOC`** (nợ N19) nên chưa biết lớp nào ứng với đơn nào: mọi đơn
  khoá học của một khách cùng thấy danh sách lớp của người đó. Đủ để trả lời "đang học lớp nào".
- Canh bởi 3 test mới trong `XepLopTests`; test `Don_da_xep_lop_thi_khong_gui_lai_duoc` **xoá**
  vì canh đúng hành vi vừa bỏ.

**Chưa có endpoint kết thúc lớp** — `TrangThaiLopHoc.DaKetThuc` có trong enum nhưng không chỗ
nào set được (chỉ có `/huy` → `DaHuy`). Logic đã xử lý đúng `DaKetThuc`, nhưng phải thêm đường
kết thúc lớp mới dùng tới.

### Fixed — Duyệt xếp lớp khi học viên đã ở trong lớp: hết bế tắc (11/09/2026)

Người dùng báo *"Nguyễn Thu Hà vẫn còn trong danh sách chờ, ấn duyệt thì báo học viên đã trong
lớp này"*. Đây là **bế tắc thật**, không phải cái bẫy click ở mục dưới.

- **Nguyên nhân**: `ThemHocVienVaoLopCommand` (thêm học viên vào lớp bằng tay) **không đóng yêu
  cầu xếp lớp chờ nào**. Sau khi thêm tay, `DuyetVaoLopCommand` gặp `HOC_VIEN_DA_TRONG_LOP` và
  `throw` — nên duyệt thì 400, mà hàng chờ không tự sạch. **Không có đường nào thoát.** Nhật ký
  của trung tâm thật ghi **7 lần** bấm duyệt liên tiếp đều cùng mã lỗi đó.
- **Sửa**: học viên đã ở trong lớp đích thì **bỏ qua bước ghi danh** (không tạo dòng thứ hai —
  `UNIQUE(lop_hoc_id, hoc_vien_id)` cũng chặn, và tính học phí hai lần là lỗi tiền bạc) nhưng
  **vẫn đóng yêu cầu**: `DaXep` + gắn `lop_hoc_id`. Đích của việc duyệt là *"người này vào lớp
  này"*; họ đã ở trong lớp thì đích đã đạt.
- **Học phí ghi đè theo đơn CRM** (quyết định của chủ sản phẩm 11/09): thêm tay lấy giá lớp, mà
  đơn CRM mới là số khách thật sự nợ. Ca thật: lớp 5.000.000đ trong khi đơn IELTS 6.5 cấp tốc là
  10.800.000đ — giữ giá lớp thì sổ học phí LMS **thiếu 5.800.000đ**.
- **KHÔNG đóng lây yêu cầu khác của cùng học viên**: mỗi yêu cầu là một đơn riêng, một khoá
  riêng, cần một lớp riêng — học viên học nhiều lớp song song là bình thường (chốt 11/09).
  Ca thật: Thu Hà mua **hai** khoá, duyệt khoá IELTS thì khoá "Giao tiếp cơ bản" phải **vẫn
  chờ** lớp của nó.
- Sức chứa nay chỉ đếm người **thật sự được thêm mới** — người đã ở trong lớp không chiếm thêm
  chỗ.
- `HOC_VIEN_DA_TRONG_LOP` **giữ nguyên** ở đường thêm tay (`ThemHocVienVaoLopHandler`): ở đó nó
  đúng, vì người dùng đang chọn sai người.
- Canh bởi 2 test mới trong `XepLopTests`. Đột biến (trả lại `throw`) làm đỏ đúng test bế tắc;
  đột biến (bỏ ghi đè học phí) cho `Expected: 5000000, Actual: 1000`.

### Fixed — Modal lồng nhau: chỉ lớp trên cùng nhận tương tác (11/09/2026)

Người dùng báo *"duyệt học viên vào lớp rồi mà vẫn còn trong danh sách chờ"*. Điều tra đầu-cuối
trên PostgreSQL thật: **nghiệp vụ đúng hoàn toàn** — duyệt đặt `TrangThai = DaXep`, từ chối đặt
`TuChoi`, mà query hàng chờ lọc `DangCho`, nên cả hai đều rời danh sách ngay. Lỗi nằm ở chỗ
**cú bấm không tới được handler**.

- **Nguyên nhân**: `showModal()` đưa dialog vào **top layer**, và `::backdrop` của dialog trên
  chỉ che nội dung trang thường — **không che dialog khác cũng ở top layer**. Nên khi modal
  "Duyệt học viên vào lớp" mở tiếp hộp xác nhận, nút của modal dưới **vẫn thấy và vẫn bấm
  được**.
- **Cái bẫy**: cả hai nút cùng nhãn **"Duyệt vào lớp"** (`i18n.xepLop.duyet`), cùng màu xanh,
  cách nhau ~77px. Bấm nhầm nút lớp dưới thì chỉ mở lại chính hộp xác nhận đó — **không ghi gì,
  không báo lỗi gì**. Người dùng tưởng xong; F5 thì dòng quay lại hàng chờ.
- **Sửa ở tầng `Modal`**, không ở màn Chờ xếp lớp: giữ ngăn xếp dialog đang mở, lớp không phải
  trên cùng bị `inert` (chặn cả click, tab và focus) và mờ còn 40%. Vá một chỗ cho **20 màn
  dùng `Modal` × 23 chỗ dùng `useXacNhan`**, không riêng chỗ phát hiện ra.
- Dùng `inert` chứ không `pointer-events: none`: cái sau vẫn cho tab tới nút rồi gõ Enter.
- Có `useEffect` dọn khi unmount lúc đang mở (đổi route, cha ngừng render) — thiếu nó thì dialog
  nằm lại trong ngăn xếp và khoá `inert` vĩnh viễn lên mọi modal mở sau đó.
- Canh bởi `e2e/modal-long-nhau.spec.ts`. Đột biến (`d.inert = false`) làm test đỏ đúng dòng
  "modal dưới phải inert khi hộp xác nhận mở".

### Changed — "Chờ xếp lớp" thành tab của màn Lớp học, không còn module riêng (10/09/2026)

- `/lms/lop-hoc` nay có 2 tab: **Danh sách lớp** · **Chờ xếp lớp** (`?tab=cho-xep-lop`). Bỏ mục
  menu riêng ở sidebar; route cũ `/lms/lop-hoc/cho-xep-lop` vẫn giữ nên link đã gửi không chết.
- **Sửa luôn một lỗi phân quyền thật**: mục menu cũ gác bằng `LopHoc.Xem`, còn ba endpoint chờ
  xếp lớp đòi `LopHoc.Sua`. `Xem` là quyền **giáo viên và học viên cũng có** → họ thấy menu rồi
  bấm vào nhận **403** (kiểm bằng tay: giáo viên có đúng `['Xem']` trên `LopHoc`). Nay tab gác
  bằng `LopHoc.Sua`, và gõ thẳng `?tab=cho-xep-lop` khi không có quyền thì rơi về danh sách.
- Thanh tab **chỉ hiện khi có nhiều hơn một tab được phép** — người chỉ có `LopHoc.Xem` thấy
  đúng bảng lớp như trước, không thêm thanh tab một mục vô nghĩa.
- Query đếm hàng chờ (badge trên nhãn tab) có `enabled` theo quyền: không có nó thì giáo viên và
  học viên bắn một request chắc chắn 403 mỗi lần mở màn Lớp học.
- `ChoXepLop` nhận prop `nhung` để bỏ tiêu đề/link quay lại của riêng nó khi nằm trong tab —
  cùng quy ước với `LichVaDiemDanh`, `BaiTapCuaLop`.
- Canh bởi `e2e/cho-xep-lop-tab.spec.ts`; đột biến (gác tab lại bằng `Xem` như lỗi cũ) làm test
  đỏ đúng chỗ "giáo viên không được thấy tab".

### Added — Test canh phạm vi lớp học của HỌC VIÊN (10/09/2026)

Chủ sản phẩm hỏi "học viên và giáo viên dùng chung module lớp học hay cần module khác". Rà lại
thì **hành vi đã đúng** (`IPhamViLopHoc` lọc hàng, ba vai trò dùng chung một module), nhưng phát
hiện **lỗ hổng vùng phủ test**: chỉ có test cho giáo viên, nhánh học viên
(`l.HocViens.Any(...)`) trong `PhamViLopHoc.LocTheoPhamVi` **không test nào canh**.

- Thêm `LopHocTests.Hoc_vien_chi_thay_lop_minh_dang_hoc` — kiểm cả danh sách lẫn **IDOR** (gõ
  thẳng id lớp mình không học → 404, không phải 403 vì 403 xác nhận lớp đó tồn tại).
- Đột biến chứng minh test có răng: bỏ nhánh học viên khỏi bộ lọc → **chỉ test này đỏ**, 13 test
  khác trong `LopHocTests` vẫn xanh, tức trước đây xoá nhánh đó đi cả bộ test vẫn xanh.

### Changed — URL LMS thêm tiền tố `/lms`, đồng nhất ba hệ thống con (10/09/2026)

Người dùng phát hiện: vào HRM/CRM thì URL có `/hrm/`, `/crm/`, còn LMS thì không.

- 7 route LMS thành `/lms/hoc-vien`, `/lms/lop-hoc`, `/lms/lop-hoc/cho-xep-lop`,
  `/lms/lop-hoc/:id`, `/lms/buoi-hoc/:id`, `/lms/tai-lieu`, `/lms/hoc-phi`. (Nguyên nhân cũ: LMS
  dựng trước khi tách ba hệ thống con.)
- **Đường cũ vẫn chuyển tiếp** sang `/lms/...`, **giữ nguyên `:id` và query** — bookmark và link
  đã gửi cho nhau không chết. `<Navigate to>` tĩnh sẽ làm mất chúng nên dùng component
  `DoiSangLms` đọc `useLocation()`.
- **Xoá được danh sách 5 đường hardcode trong `Layout.tsx`**: nay cả ba hệ thống đều suy từ tiền
  tố, chỉ còn một bảng tra. Trước đó thêm một màn LMS mới mà quên khai vào danh sách thì sidebar
  hiện sai hệ thống con — lỗi im lặng, không có lỗi biên dịch.
- **Không đụng endpoint API**: `/api/v1/lop-hoc` giữ nguyên. Chỉ sửa 18 dòng điều hướng
  (`navigate(`/`to=`/`to:`), đã kiểm chéo hai chiều để không lời gọi API nào bị đổi.
- Canh bởi `e2e/url-he-thong-con.spec.ts`; đột biến (bỏ `search`/`hash` khi chuyển tiếp) làm test
  đỏ đúng chỗ.

### Added — Xem tệp hồ sơ online + giới hạn định dạng, dung lượng (10/09/2026)

- **Endpoint mới `GET /nhan-su/tep/{id}`** gác bằng `NhanSu.Xem` (không `Sua` — đọc hợp đồng
  không phải hành vi sửa hồ sơ). `?taiVe=true` đổi `Content-Disposition` từ `inline` sang
  `attachment`; một endpoint hai chế độ để không nhân đôi chỗ có thể quên gác.
- **Chỉ nhận PDF · Word (doc/docx) · Excel (xls/xlsx)**, tối đa **20 MB** mỗi tệp.
- Whitelist đặt ở **tầng Application** (`LoaiTepHoSo`), **không** siết `MinioLuuTruTep`: kho dùng
  chung với học liệu LMS, mà lớp ngoại ngữ cần `mp3`, ảnh bài nộp và `pptx` — siết danh sách
  chung sẽ hỏng nghiệp vụ đang chạy để thoả một yêu cầu của HRM.
- Kiểm loại **trước** khi stream vào kho: tệp sai định dạng không nằm trong MinIO dù chỉ một lúc.
- Mã lỗi riêng **`LOAI_TEP_HO_SO_KHONG_HO_TRO`** — không dùng lại mã của kho, vì hai thông điệp
  liệt kê hai danh sách khác nhau.
- **PDF xem trong modal**, Word/Excel chỉ có nút Tải về (trình duyệt không render được, cho bấm
  Xem thì modal trắng trơn). Nhúng qua Microsoft/Google viewer bị loại: phải public URL tệp ra
  Internet, vi phạm quy tắc #6 và làm lộ hợp đồng/CCCD.
- Frontend tải **blob** rồi `createObjectURL` — endpoint cần header `Authorization` mà
  `<iframe src>` không gửi được.
- `inline` an toàn được **nhờ whitelist hẹp** (không có SVG/HTML), cộng
  `X-Content-Type-Options: nosniff`. Nới whitelist về sau phải xem lại chỗ này.

### Changed — View chi tiết hồ sơ nhân sự chia hai tab (10/09/2026)

- **Thông tin chung** và **Tệp hồ sơ** thành hai tab thay vì hai thẻ xếp dọc. Thẻ tệp đẩy phần
  thông tin xuống, người có nhiều tệp phải cuộn mới xem hết — mà thông tin chung mới là thứ người
  ta vào view này để xem.
- **Số tệp hiện trên nhãn tab** để biết có gì bên đó mà không cần bấm sang; bỏ badge đếm trùng ở
  tiêu đề trong thẻ.
- Mã tab nằm trong `?tab=`, `replace: true` nên bấm qua lại **không sinh mục lịch sử**: nút Back
  về danh sách nhân sự chứ không lùi từng tab. Trạng thái mặc định giữ URL sạch (`?tab=` biến mất
  hẳn, không phải `?tab=thong-tin`).
- Cùng khuôn với view chi tiết khách hàng: khoá i18n **gắn sẵn trên hằng `CAC_TAB`**, không ghép
  chuỗi động — ghép động sinh `tab_thong-tin` không khớp khoá nào và người dùng thấy chuỗi khoá
  (lỗi thật 07/09).
- Canh bởi `e2e/chi-tiet-nhan-su.spec.ts`: hai khối **loại trừ nhau** (bỏ điều kiện là UI về đúng
  trạng thái cũ mà `npm run build` vẫn xanh — đã chứng minh bằng đột biến), `?tab=` sống qua F5,
  badge đếm đúng.

### Added — FR-23 Hồ sơ nhân sự mở rộng: CCCD, số tài khoản, MXH, tệp (10/09/2026)

**HRM nay đủ nghiệp vụ** (FR-22 → FR-24), 23/24 mã FR chạy đầu-cuối.

- `NGUOI_DUNG` thêm `cccd`, `so_tai_khoan`, `ten_ngan_hang`, `ghi_chu` — hiện cho **mọi vai trò
  nhân sự**, vì CCCD và số tài khoản là thứ cần cho hợp đồng và trả lương, áp cả cho giáo viên.
- **`cccd` KHÔNG unique**: dữ liệu nhập tay thường thiếu, ép duy nhất sẽ chặn lưu hồ sơ chỉ vì
  hai người cùng để trống. Trùng CCCD là việc cảnh báo ở UI.
- Bảng mới **`LIEN_KET_MXH`** — nhiều dòng mỗi người (Facebook · Zalo · LinkedIn · Telegram ·
  Khác). Bảng riêng chứ không vài cột trên `NGUOI_DUNG` (thêm mạng mới là thêm cột + migration)
  và không `jsonb` (mảng không mang `tenant_id` nên nằm ngoài Global Query Filter). **Không**
  unique theo `(nguoi_dung_id, loai)`: một người có hai Facebook là chuyện thật.
- `duong_dan` **không validate là URL** — Zalo thường là số điện thoại; UI chỉ mở tab mới khi giá
  trị bắt đầu bằng `http(s)://`.
- **Tệp hồ sơ** (hợp đồng, bằng cấp scan) dùng `TEP_DINH_KEM` với **cột FK thứ sáu**
  `nguoi_dung_id`, tải/xoá ở view chi tiết.

### Fixed — Thiếu `Include` làm danh sách MXH không thay thế được (10/09/2026)

Handler cập nhật thiếu `.Include(u => u.LienKetMxhs)` nên `RemoveRange(nd.LienKetMxhs)` chạy trên
collection rỗng: gửi danh sách rỗng **không** xoá được liên kết cũ, và gửi danh sách mới thì
**cộng thêm** thay vì thay thế. Hai test bắt được ngay lần chạy đầu; đã kiểm bằng đột biến (bỏ
`Include` → đúng 2 test đỏ).

### Ba điểm thiết kế đáng ghi

1. **Thêm cột FK vào `TEP_DINH_KEM` phải sửa cả `CHECK`.** Constraint
   `ck_tep_dinh_kem_dung_mot_chu` đếm "đúng một cột khác null", nên quên là mọi tệp hồ sơ bị
   chặn ở tầng DB — lỗi lộ lúc chạy, không lúc biên dịch. Đã thử ba chiều trên PostgreSQL: chỉ
   `nguoi_dung_id` → vào được; không cột nào → chặn; hai cột → chặn.
2. **Handler tải tệp RIÊNG, không thêm nhánh vào `TaiTepCommand`** của học liệu — lệnh kia phụ
   thuộc `IPhamViLopHoc` ("lớp mình dạy"), không liên quan hồ sơ nhân sự. Thêm nhánh là đặt logic
   HRM trong handler LMS và `RanhGioiHeThongConTests` sẽ đỏ (ADR-0005). Vẫn dùng chung
   `ILuuTruTep` + bảng `TEP_DINH_KEM`.
3. **Quy tắc #1 với `List` khác với `Guid?`**: `lienKetMxhs = null` → giữ nguyên, danh sách (kể
   cả rỗng) → thay thế. Không cần cờ riêng như `DoiChucVu` vì `List` có **hai** giá trị trống
   phân biệt được.

11 test mới (`HoSoNhanSuTests`). 414 test xanh, build 0 warning. Migration thuần additive — đối
chiếu: 66 người dùng · 2 tệp · 48 chức vụ **không đổi**. Đã lái UI: 11/11 trường hiện đúng ở view
chi tiết, form sửa nạp lại đủ MXH.

### Added — FR-24 Danh mục chức vụ, gồm "Ban quản lý" (10/09/2026)

- Bảng `CHUC_VU` do admin tự quản (tên · mô tả · thứ tự · còn dùng), màn `/hrm/chuc-vu`. Seeder
  dựng sẵn 5 chức vụ cho tenant mới: **Ban quản lý**, Quản trị hệ thống, Trưởng phòng, Nhân viên
  kinh doanh, Kế toán.
- **KHÔNG thêm "ban quản lý" vào `LoaiNguoiDung`** — enum đó load-bearing ở 6+ chỗ LMS/CRM (ai
  gán được vào lớp, ai ghi danh được, hồ sơ con nào áp dụng), và "ban quản lý" là **chức danh**
  chứ không phải loại nghiệp vụ. Một người có cả hai: `GiaoVien` + "Ban quản lý" — đã kiểm trên
  API thật.
- Áp cho **mọi vai trò nhân sự** (cột `chuc_vu_id` trên `NGUOI_DUNG`, cùng lý do với
  `phong_ban_id`). Học viên không có chức vụ.
- **Ngừng dùng thay vì xoá**: xoá chức vụ đang có người giữ bị chặn; bỏ tích `dang_dung` thì nó
  biến khỏi form chọn nhưng giữ nguyên ở hồ sơ đã gán (cùng cơ chế `dang_ban` của `KHOA_HOC`).
- Cờ **`DoiChucVu`** trên lệnh cập nhật, cùng lý do với `DoiPhongBan` (quy tắc #1 — `Guid?` chỉ
  có một giá trị trống).
- **Chức vụ không cấp quyền gì**; màn Chức vụ nói rõ ngay đầu trang.

### Added — View chi tiết hồ sơ nhân sự (10/09/2026)

Bấm một dòng ở màn Hồ sơ nhân sự mở `/hrm/nhan-su/{id}` — chỉ đọc, sửa qua modal ở màn danh sách
(cùng quy ước với chi tiết khách hàng và lớp học).

`GET /nhan-su/{id}` **dùng lại** `LayDanhSachNguoiDungQuery` với phạm vi ba vai trò nhân sự thay
vì viết query riêng: nhờ đó gõ id **học viên** vào URL nhận 404, không phải hồ sơ học viên — thứ
một query riêng rất dễ để lọt.

### Removed — Hai màn "Nhân viên kinh doanh" và "Giáo viên (nhân sự)" (10/09/2026)

Cả hai chỉ là khung trống; hồ sơ của ba vai trò đã nằm ở màn Hồ sơ nhân sự. Kéo theo hai đổi tên
trong danh mục phân quyền:

| Cũ | Mới | Vì sao |
|---|---|---|
| `GiaoVienNhanSu` | `NhanSu` | Nó **luôn** gác cả ba vai trò nhân sự — tên cũ gây hiểu sai |
| `NhanVienKinhDoanh` | `ChucVu` | Không còn màn nào dùng; quyền đã cấp chuyển sang danh mục chức vụ |

⚠️ Migration `ThemChucVuVaDoiTenChucNang` đổi cả **dữ liệu** trong `QUYEN_CHUC_NANG`, không chỉ
code. Ba điểm đáng biết:

1. **Chuyển dữ liệu TRƯỚC khi xoá cột.** Cột `HO_SO_NHAN_VIEN.chuc_vu` có 40 hàng dữ liệu thật;
   EF sinh `DropColumn` ngay đầu `Up()` — để nguyên là mất sạch. Đã chuyển xuống sau khối SQL
   bằng tay: sinh danh mục từ chính các giá trị đang có (theo từng tenant) → nối người vào danh
   mục → mới xoá cột.
2. **Bỏ trùng trước khi đổi tên.** 42/43 nhóm quyền có **cả hai** chức năng cũ, nên đổi tên trực
   tiếp sẽ đụng `UNIQUE(quyen_id, ten_chuc_nang, hanh_dong)`. Xoá 170 hàng `NhanVienKinhDoanh`
   trùng — đã kiểm không nhóm nào mất quyền nhân sự.
3. Nhóm "Quản trị viên" nhận lại `ChucVu` qua **bổ khuyết quyền idempotent lúc khởi động** — đã
   kiểm: 168 hàng (42 tenant × 4 thao tác).

Đối chiếu sau migration: 40 chức vụ sinh ra · 40 người có `chuc_vu_id` · 170 `NhanSu` · 65 người
dùng — **không mất hàng nào**.

16 test mới (`ChucVuTests` 13 + `DongThoiTests` 1 + 2 test `CapNhatKhongMatDuLieuTests` cập nhật
theo shape mới). Đã kiểm bằng đột biến: bỏ ghi `ChucVuId` → test rule #1 đỏ đúng chỗ.

### Changed — Cập nhật tài liệu theo số liệu ĐO THẬT (09/09/2026)

Không sửa số theo trí nhớ — đếm lại từ code và DB rồi mới sửa. Tìm ra **11 chỗ lệch**:

| Chỗ | Ghi sai | Thật |
|---|---|---|
| `README.md` | 14/15 mã FR · 306 test | 20/24 · 387 |
| `README.md` | "Nghiệp vụ **của dự án cũ**", "DB còn 7 bảng hệ thống" | 24 FR thật · ERD 34 bảng |
| `docs/01-tong-quan/tong-thuat.md` | Chỉ 5 nhóm chức năng (dừng ở FR-14) | **8 nhóm** — thêm CRM (FR-17→21) và HRM (FR-22→24) |
| `docs/01-tong-quan/tong-thuat.md` | "HRM và CRM chỉ có hồ sơ nhân sự chạy thật" | LMS + CRM đủ nghiệp vụ; HRM có FR-22 |
| `docs/03-backend/phan-quyen-dong.md` | Bảng chức năng thiếu **6 mục** (`KhachHang`, `KhoaHoc`, `SanPham`, `PhongBan`…) và ghi "*(đang làm)*" cho việc đã xong | **24/24 khớp `ChucNang.TatCa`** — đã đối chiếu bằng script |
| `docs/02-kien-truc/tong-quan-kien-truc.md` | Denormalize 25/26 bảng | 33/34 |
| `docs/05-database/README.md` | ERD 16 bảng | 34 |
| `docs/05-database/erd.md` | Nhóm học liệu 6 bảng, thiếu `TAI_LIEU_LOP_HOC` | 7 bảng — **tổng các nhóm nay = 34, khớp DB** |
| `docs/07-ha-tang/prompt-trien-khai-vps.md` | 26 bảng · 306 test + 11 E2E | 34 · 387 + 13 |
| `docs/01-tong-quan/ke-hoach.md` + `docs/01-tong-quan/tong-thuat.md` | Ma trận 20 chức năng | 24 |
| `docs/01-tong-quan/ke-hoach.md` | "PostgreSQL thật: 20 bảng" | 34 bảng, 17 migration |

Nợ kỹ thuật: **N11 sửa từ "20 tenant rác" → 39/42** (đếm 09/09, nâng lên mức Cao vì làm chậm mọi
truy vấn `TENANT`). Thêm 4 nợ mới phát hiện hôm nay: **N21** chưa canh `Command` phải có
`Validator` · **N22** `RanhGioiHeThongConTests` chưa quét tầng `API/Controllers` · **N23** role
PostgreSQL và bucket MinIO cũ còn nằm đó sau khi đổi tên · **N24** chưa bật kéo-thả trong cây cơ cấu.

Cũng gỡ 3 khẳng định "HRM còn khung trống" — FR-22 đã chạy.

### Added — Ba test canh kiến trúc, ép quy tắc thay vì chỉ ghi tài liệu (09/09/2026)

Trả lời yêu cầu *"mã nguồn phải tuân theo một bộ kiến trúc để có sự chặt chẽ"*: **không** đổi
sang ABP (trùng lặp multi-tenant/phân quyền đã tự làm, và ABP giả định username duy nhất toàn cục
— trái multi-tenant của dự án). Thay vào đó **ép** bộ kiến trúc đang có bằng test, nâng từ 3 lên
**6 test canh**.

- **`MoiEndpointPhaiDuocGacTests`** — mọi endpoint phải có `[RequirePermission]` hoặc
  `[AllowAnonymous]` hoặc khai lý do. Đếm tay trước đó: 122 endpoint, 115 gác, 6 ẩn danh,
  **4 không có gì** — cả bốn đều đúng (`/toi/*` chỉ trả dữ liệu của chính người gọi) nhưng
  **không có gì ép**. Chốt luôn số endpoint ẩn danh (6) vì đó là bề mặt tấn công lớn nhất.
- **`RanhGioiHeThongConTests`** — HRM · CRM · LMS không gọi chéo nhau ngoài cầu nối đã khai. Hiện
  đúng **một** cầu nối: FR-21 (`YeuCauXepLopDtos.cs → DaoTao`). Giữ đường lui rẻ theo ADR-0005.
- **`MoiEntityPhaiCoConfigTests`** — mọi entity có `IEntityTypeConfiguration` (kiểm qua tên bảng
  `SNAKE_CASE`) và mọi cột chuỗi có `HasMaxLength`.

Cả ba theo khuôn của `CachLyTenantTests`: **danh sách ngoại lệ có khai lý do** + **test chiều
ngược** để danh sách không lạc hậu. Đã kiểm bằng đột biến mã: bỏ gác một endpoint → đỏ đúng tên;
cho HRM `using` sang LMS → đỏ đúng file.

### Fixed — 9 cột chuỗi không giới hạn độ dài (09/09/2026)

Test mới phát hiện: 9 cột là `text` vô hạn trong DB thật. Không test nào bắt được trước đó vì
build xanh, migration sinh bình thường, **chỉ schema là sai**.

- Đặt giới hạn cho **7 cột**: URL ảnh (`NGUOI_DUNG.anh_dai_dien_url`, `TENANT.logo_url`,
  `anh_bia_url`, `anh_qr_url`) 500 · `NGUOI_DUNG.dia_chi` 500 · `QUYEN.mo_ta` 500 ·
  `TAI_KHOAN.password_hash` 200 (hash Identity v3 dài 84).
- **Miễn 2 cột** `NHAT_KY_HE_THONG.chi_tiet`/`tham_so` — chứa JSON độ dài không đoán trước, cắt
  bớt là mất bằng chứng mà nhật ký không có đường phục hồi.
- Migration `GioiHanDoDaiCotChuoi` làm **hẹp cột** (quy tắc #1) — đã đo trước: dữ liệu dài nhất
  84 ký tự, xa dưới mọi giới hạn. Đối chiếu sau khi áp: 41 tenant · 57 tài khoản · 166 quyền ·
  64 người dùng — **không đổi**; đăng nhập bằng hash cũ và tạo trung tâm mới (ghi hash mới) đều OK.

### Changed — Đổi tên toàn bộ về `GiapTech.LangCenter` (bỏ hậu tố `.LMS`) (09/09/2026)

Dự án nay gồm cả CRM (FR-17 → FR-21) và HRM (FR-22 → FR-24), nên tên "LMS" gây nhầm là chỉ có
đào tạo. Quyết định và số đo ghi ở [ADR-0005](docs/02-kien-truc/adr/0005-mot-source-va-doi-ten-langcenter.md).

**Mã nguồn** (214 file, không rủi ro dữ liệu):
- Namespace `GiapTech.LangCenter.LMS.*` → `GiapTech.LangCenter.*`
- 6 project + solution đổi tên (`git mv` để giữ lịch sử file)

**Định danh hạ tầng** (động tới dữ liệu — làm từng bước có đối chiếu):
- Database `langcenter_lms` → `langcenter` bằng `ALTER DATABASE ... RENAME`, **không** dump/restore.
  Đã đối chiếu 6 con số trước/sau: 35 bảng · 41 tenant · 64 người dùng · 4 lớp · 9 đơn · 10 phòng ban
  — **khớp tuyệt đối**.
- Role PostgreSQL: **không** rename được (role đang kết nối, và container không có superuser
  `postgres`) → tạo role `langcenter` mới, role cũ giữ lại.
- Bucket MinIO `langcenter-lms-anh` → `langcenter-anh`: bucket không rename được nên
  `mc cp --recursive`, đối chiếu **từng khoá và kích thước**; bucket cũ giữ làm dự phòng.
- `JWT_ISSUER` `langcenter-lms-api` → `langcenter-api` ở **cả ba chỗ** (`Program.cs` validate ·
  `TokenService.cs` phát hành · `ApiFactory.cs` test). Lệch một chỗ là mọi request 401 mà không
  có lỗi biên dịch.
- Image Docker, docker-compose project, Dockerfile user, `SMTP_FROM`, `.env.example`.

⚠️ **`ValidateIssuer = true`** nên đổi `JWT_ISSUER` **vô hiệu mọi token đang lưu hành** — khi
triển khai production phải thông báo trước là mọi người đăng nhập lại. Các bước triển khai an toàn
ghi trong ADR-0005.

**Chưa đổi** (ngoài repo): tên repo GitHub và thư mục local.

Kiểm chứng: 380 test xanh, build 0 warning. Chạy API trên DB + bucket mới, đăng nhập bằng **dữ
liệu cũ** thành công (issuer = `langcenter-api`), 5 endpoint trả 200, tải ảnh mới vào bucket mới
OK, lái UI 4 màn đều có dữ liệu, 0 lỗi console.

### Added — ADR-0005: một source cho cả ba hệ thống con (09/09/2026)

Trả lời câu hỏi "có nên tách 3 source theo HRM/CRM/LMS?" — **không**, kèm số đo:
- FR-21 là **giao dịch cắt ngang** CRM↔LMS trong một `SaveChanges` — tách là mất ACID.
- `NGUOI_DUNG` bị **17 bảng của cả ba hệ thống** trỏ vào; ba database là ba bản phải đồng bộ.
- Hạ tầng dùng chung **3.031 dòng** > nghiệp vụ riêng của từng hệ thống — tách là nhân ba phần
  chứa Global Query Filter và phân quyền động.
- ADR-0004 chốt 1 VPS: tách 3 service trên cùng máy không được lợi ích microservice nào.

Kèm ba dấu hiệu để xét lại về sau (scale lệch · hai đội chờ nhau · bán riêng từng module).

### Added — Màn cơ cấu tổ chức (FR-22, phần giao diện) (09/09/2026)

- Route `/hrm/co-cau` + mục menu **Cơ cấu tổ chức** ở đầu nhóm HRM. Trước đó FR-22 chỉ có API —
  không có route, không có mục menu, nên **không thấy module đâu cả**.
- Cây phòng ban: thụt lề theo cấp, thu/mở nhánh, sĩ số **riêng / cả nhánh**, badge người quản lý,
  `MenuThaoTac` mỗi dòng (thêm phòng cấp dưới · thêm nhân sự · sửa · xoá).
- **Cách 2 của FR-22** làm được từ đây: chọn nhiều nhân sự đã có xếp vào phòng. Danh sách hiện
  phòng ban hiện tại của từng người và **không có học viên** (họ không thuộc cơ cấu).
- Thư viện `@headless-tree/core` + `@headless-tree/react` (MIT, ~13.5 KB gzip, **0 dependency
  runtime**). Chọn nó vì *headless* — mọi JSX là của mình nên dùng lại được `MenuThaoTac`,
  `Badge`, token Tailwind sẵn có; và nó lo sẵn điều hướng bàn phím + ARIA `tree`/`treeitem`.
  Bundle 731 → 767 KB (+~10 KB gzip).
- Ô "Phòng ban" trên form hồ sơ (**cách 1**) đổi từ chuỗi tự do sang select, **hiện cho mọi vai
  trò nhân sự** kể cả giáo viên. Nhãn mang đường dẫn cha ("Ban giám đốc / Đào tạo / Bộ môn Anh")
  vì tên lá hay trùng giữa các nhánh.

### Added — FR-22 Cơ cấu tổ chức: cây phòng ban (09/09/2026)

- Bảng `PHONG_BAN` tự tham chiếu (`phong_ban_cha_id`), có `nguoi_quan_ly_id`, `thu_tu`, `mo_ta`.
  API: `GET /phong-ban` trả **cây lồng nhau** kèm sĩ số riêng và sĩ số cả nhánh; thêm/sửa/xoá;
  `POST /phong-ban/xep-nhan-su` xếp nhiều người một lần.
- **Hai cách xếp nhân sự**: (1) chọn phòng ban ngay trên form hồ sơ, (2) vào cây chọn người đã
  có. Cả hai ghi cùng một cột `NGUOI_DUNG.phong_ban_id`.
- **Mọi vai trò nhân sự xếp được vào phòng ban** — nhân viên · giáo viên · trợ giảng (chốt:
  *giáo viên cũng là nhân viên*). Vì thế cột nằm trên `NGUOI_DUNG` chứ không `HO_SO_NHAN_VIEN`:
  bảng đó là hồ sơ của riêng vai trò `NhanVien`, và trong DB thật đã có một trợ giảng còn giữ
  `HO_SO_NHAN_VIEN` từ hồi làm nhân viên — phòng ban nằm ở đó thì không trả lời được "phòng ban
  hiện tại của người này".
- **Học viên không vào cơ cấu**, chặn ở **cả hai đường vào** và lọc cả ở tầng đọc (sĩ số phòng);
  đổi vai trò sang học viên thì tự rời cơ cấu.
- **Chống chu trình** ở handler (không ép được bằng constraint — cần recursive CTE): gán một
  phòng làm con của hậu duệ nó bị chặn (`PHONG_BAN_CHU_TRINH`), nhưng chuyển nhánh sang cha khác
  vẫn được.
- Hai unique index (quy tắc #8): `(tenant_id, phong_ban_cha_id, ten)` và **partial**
  `(tenant_id, ten) WHERE phong_ban_cha_id IS NULL`. Cái thứ hai là bắt buộc: PostgreSQL coi
  `NULL != NULL` nên index đầu không chặn hai phòng **gốc** trùng tên — đã thử trực tiếp trên DB,
  hai dòng `(1, NULL, 'X')` đều insert được.
- `nguoi_quan_ly_id` là **thông tin tổ chức, KHÔNG phải quyền** — quyền vẫn đọc từ
  `QUYEN_CHUC_NANG` (quy tắc #9). Chức năng mới `ChucNang.PhongBan` (HRM).
- Lệnh cập nhật người dùng có cờ **`DoiPhongBan`** riêng: `Guid?` không có hai giá trị trống để
  phân biệt "không gửi" với "gỡ ra", nên thiếu cờ này thì mọi form không có ô phòng ban sẽ âm
  thầm gỡ người khỏi cơ cấu (quy tắc #1 — đúng lỗi 16/08 với ô địa chỉ).
- 17 test mới (`PhongBanTests`) + 2 dòng canh ràng buộc trong `DongThoiTests`. Đã kiểm bằng đột
  biến mã: bỏ chống chu trình → 2 test đỏ; bỏ cờ `DoiPhongBan` → 1 test đỏ.

### Removed — Cột chuỗi `HO_SO_NHAN_VIEN.phong_ban` (09/09/2026)

- Thay bằng `NGUOI_DUNG.phong_ban_id` → `PHONG_BAN`. Chuỗi tự do thì "Phòng Đào tạo" và "phòng
  đào tạo" là hai phòng khác nhau, và không cây nào dựng được từ đó.
- **An toàn khi bỏ: NULL cả 44 hàng** (chưa ai dùng) — đã đếm trước khi xoá. Khác `chuc_vu`: cột
  đó đang có **39 hàng dữ liệu thật**, nên FR-24 phải sinh danh mục từ giá trị đang có rồi nối
  lại, không xoá được. Đã kiểm sau migration: `chuc_vu` còn đủ 39 hàng.

### Fixed — Bộ chuyển hệ thống không chuyển được từ trang thuộc hệ thống khác (09/09/2026)

- Đứng ở `/crm/khach-hang` bấm HRM thì **không có gì xảy ra**. Nguyên nhân: `doi()` chỉ ghi
  `localStorage`, rồi effect "URL thắng" (thêm 08/09) đọc lại đường dẫn `/crm/...` và ghi đè về
  `Crm`. Đo được bằng cách chặn `Storage.prototype.setItem`: **hai lần ghi cách nhau 16ms** —
  "Hrm" rồi "Crm".
- Bộ chuyển như chết trên **mọi** trang thuộc hệ thống, tức gần như toàn bộ app. Từ Tổng quan
  (`/`) thì chuyển được bình thường nên rất dễ bỏ sót khi thử tay.
- Sửa: đổi hệ thống nay **điều hướng** sang trang đầu tiên vào được của hệ thống đích, để URL và
  lựa chọn nói cùng một chuyện. Đích suy từ **chính menu đã lọc quyền**, không hard-code — thêm
  module hay thu quyền thì đích tự đúng theo.
- 2 test E2E mới (`sidebar.spec.ts`): một cho chuỗi CRM → HRM → LMS → CRM từ trang thuộc hệ
  thống, một cho chiều ngược (URL vẫn thắng khi mở link trực tiếp — chức năng effect kia tồn tại
  để làm). Đã kiểm bằng đột biến: bỏ điều hướng → đúng 1 test đỏ.

### Changed — Tab thông tin của view chi tiết chỉ ĐỌC, sửa qua modal (09/09/2026)

- `ChiTietKhachHang` (tab *Thông tin chung*) và `ChiTietLopHoc` (tab *Tổng quan*): form sửa
  không còn hiện sẵn cạnh khối thông tin, thay bằng **một nút mở modal**.
- Đọc thông tin là việc thường xuyên hơn sửa nhiều lần; để form nằm sẵn thì mỗi lần chỉ muốn xem
  số điện thoại hay sĩ số đều phải nhìn qua một form không dùng tới, và ở lưới hai cột thì khối
  thông tin bị bóp còn nửa bề rộng. Nay thông tin dàn hết chiều ngang.
- **Bỏ được mẹo `key` remount** ở `ChiTietLopHoc`: bản cũ phải ghép `key` từ mọi trường để form
  nạp lại giá trị sau khi lưu (ô `defaultValue` không tự cập nhật). Modal chỉ mount form lúc mở
  nên không cần nữa.
- Ô select lưu bằng `useState` được **reset khi đóng modal** — không reset thì lần mở sau vẫn giữ
  lựa chọn vừa bỏ dở.
- Bỏ dòng "Đã lưu" tạm ở cả hai chỗ: modal tự đóng đã là phản hồi đủ rõ.
- `FormLopHoc` **không sửa** (còn dùng ở màn tạo lớp) — chỉ truyền thêm prop `onHuy` đã có sẵn để
  modal có nút Huỷ.

### Fixed — Textarea kéo được vô hạn, đẩy nút Lưu ra khỏi màn hình (09/09/2026)

- `resize-y` không kèm giới hạn nên tay cầm kéo được vô hạn. Đo thật: ô ghi chú kéo lên
  **3082px** trong modal cao 836px, nút Lưu bị đẩy xuống dưới **3667px scroll**.
- Thêm **trần** `max-h-72` (288px ≈ 12 dòng) — quá đó nội dung cuộn trong ô, không đẩy form dài
  ra — và **sàn** theo `calc(rows * 1.5em + 1rem)`, tức đúng chiều cao `rows` của **từng ô**.
  Một sàn cứng dùng chung sẽ bóp ô `rows={4}` (100px) xuống còn 64px.
- Sàn đặt sau `{...props}` và trải lại `props.style`: đặt trước thì caller truyền `style` sẽ ghi
  đè cả object và mất sàn — lỗi im lặng, không có cảnh báo biên dịch.
- Sửa một chỗ ở `LichVaDiemDanh` viết `<textarea>` **thô** thay vì dùng component: chép class
  bằng tay nên mất cả focus ring, trạng thái disabled và trần mới. Nay dùng `<Textarea>`.
- Áp cho **cả 15 chỗ** dùng textarea vì sửa ở component dùng chung. Đã đo lại: `rows=2` → sàn
  58px, `rows=3` → 79px, `rows=4` → 100px, tất cả trần 288px.

### Added — FR-21: ghi chú, người gửi, và lịch sử nhiều lần gửi yêu cầu xếp lớp (09/09/2026)

- Form gửi yêu cầu nay có ô **ghi chú cho bên đào tạo** (trình độ, nguyện vọng giờ học…) — người
  xếp lớp dựa vào đó chọn lớp. **Người gửi** lấy từ token, không do client gửi lên.
- Bên đào tạo **từ chối** được (`POST /lop-hoc/cho-xep-lop/{id}/tu-choi`) với **lý do bắt buộc**.
  `TuChoi` là trạng thái riêng, không gộp với `DaHuy`: từ chối là bên đào tạo không nhận, huỷ là
  bên bán thu lại — gộp thì không trả lời được ai quyết định.
- **Một đơn gửi được nhiều lần**: bị từ chối thì người bán bổ sung thông tin rồi gửi lại, **giữ
  nguyên lần cũ**. Tab *Lịch sử mua hàng* hiện badge *đã gửi n lần* và, khi mở đơn, danh sách
  từng lần kèm trạng thái · người gửi · người xử lý · thời điểm · ghi chú · lý do từ chối. Form
  gửi lại nhắc lại lý do bị từ chối lần trước để người bán biết phải bổ sung gì.
- Danh sách chờ bên LMS hiện **ghi chú của người gửi** và đánh dấu *lần gửi thứ n* khi n > 1 —
  người xử lý đọc bối cảnh thay vì từ chối lại vì cùng một lý do.

### Changed — FR-21: bỏ `UNIQUE(dang_ky_id)`, thay bằng "chỉ một lần ĐANG CHỜ" (09/09/2026)

- Ràng buộc cũ (thêm cùng ngày, commit trước) chỉ cho **một** yêu cầu mỗi đơn, nên đơn bị từ
  chối là bế tắc. Nay hai ràng buộc ở tầng DB (quy tắc #8): `UNIQUE(dang_ky_id, lan_gui)` và
  **partial** unique index `UNIQUE(dang_ky_id) WHERE trang_thai = 0`.
- `lan_gui` là **cột** chứ không đếm động — đó là số thứ tự của chính dòng đó, xoá dòng giữa thì
  các lần sau không được đánh số lại.
- Đổi tên cột `thoi_diem_xep` → `thoi_diem_xu_ly`: nay giữ cả thời điểm **từ chối**. Migration
  dùng `RenameColumn` nên **giữ nguyên dữ liệu**; `lan_gui` thêm với `defaultValue: 1` (không
  phải 0 như EF sinh mặc định) vì các yêu cầu đã có đều là lần gửi thứ nhất.
- Chốt chặn mới: **đã xếp lớp thì không gửi lại** (`DON_DA_DUOC_XEP_LOP`).
- 8 test mới + 1 test cũ cập nhật (`XepLopTests`, 21 test) và `DongThoiTests` thêm 3 dòng
  `InlineData` cho CRM + một test riêng cho partial index. Đã kiểm bằng đột biến mã: chặn mọi
  lần gửi lại → 3 test đỏ; bỏ bắt buộc lý do → 1 test đỏ; bỏ filter của index → test partial
  index đỏ.

### Added — FR-21 Yêu cầu xếp lớp: cầu nối CRM → LMS (09/09/2026)

- Bán xong một khoá, người bán bấm **Gửi yêu cầu tạo lớp** ngay trên dòng đơn ở tab *Lịch sử mua
  hàng*; bên đào tạo thấy học viên trong **danh sách chờ xếp lớp** (màn mới `/lop-hoc/cho-xep-lop`).
- **Hai cách đưa vào lớp**, cùng một endpoint `POST /lop-hoc/{id}/duyet-cho-xep-lop`:
  *Cách 1* từ màn chờ → bấm duyệt → chọn lớp (dành cho người điều phối nhìn cả hàng chờ);
  *Cách 2* từ tab Học viên của một lớp → chọn người đang chờ (dành cho người lấp chỗ một lớp).
- **Hồ sơ học viên tự tạo từ dữ liệu khách** khi khách chưa có: sinh `NGUOI_DUNG` +
  `HO_SO_HOC_VIEN` rồi nối lại vào `KHACH_HANG.nguoi_dung_id`. Không bắt người bán gõ lại họ tên
  — gõ lại là mở đường cho hai bản ghi lệch nhau. Mua khoá thứ hai dùng đúng hồ sơ đó.
- **Học phí áp dụng lấy từ đơn CRM**, không lấy giá niêm yết của lớp: đơn đã gồm miễn giảm đã
  chốt với khách. Đơn ngoại tệ quy về VND bằng tỷ giá đã chụp.
- Bảng mới `YEU_CAU_XEP_LOP` (migration `ThemYeuCauXepLop`, chỉ CREATE TABLE — không đụng dữ liệu
  hiện có) với `UNIQUE(dang_ky_id)` ở tầng DB (quy tắc #8). Bảng riêng chứ không phải cột trạng
  thái trên đơn: giữ được ai gửi · ai duyệt · lúc nào · vào lớp nào.
- Chốt chặn: đơn sản phẩm không xếp lớp được (`CHI_KHOA_HOC_MOI_XEP_LOP`), không gửi hai lần
  (`DA_GUI_YEU_CAU_XEP_LOP`), **không duyệt hai lần** (`YEU_CAU_DA_XU_LY` — nếu không học viên bị
  tính học phí hai lần), vượt sức chứa **chặn cả lô**, huỷ thì giữ vết chứ không xoá.
- 13 test mới (`XepLopTests`) gồm cách ly tenant cả ba khẳng định; đã kiểm chứng bằng đột biến mã
  (đổi nguồn học phí sang giá lớp → 2 test đỏ đúng chỗ).
- **Chưa nối**: `LOP_HOC` chưa có FK về `KHOA_HOC` nên hộp thoại chọn lớp không ưu tiên được lớp
  cùng khoá; số **đã thu** ở CRM cũng chưa chảy sang sổ học phí LMS.

### Changed — Gộp tab "Lịch sử mua hàng" và "Số tiền đã đóng" (09/09/2026)

- Còn **một** tab thay vì hai: hai câu hỏi đó luôn được hỏi cùng lúc ("khách mua gì" đi liền "trả
  bao nhiêu rồi"), tách ra thì người bán phải nhớ số ở tab này để so với tab kia. Mã URL
  `?tab=da-dong` không còn.
- Mỗi đơn là một dòng có tình trạng thanh toán, **bấm mở ra sổ thu từng lần** của chính đơn đó —
  ẩn mặc định vì phần lớn lúc xem người dùng chỉ cần biết "đủ hay thiếu".
- Nút **Ghi mua hàng** chuyển từ tab *Lịch sử chăm sóc* sang tab này: mua hàng thuộc về màn nói
  về hàng đã mua. Backend vẫn ghi kèm một dòng chăm sóc như trước.
- Đơn chưa đóng đủ có nút **Bổ sung thanh toán** — một lần bấm sinh **một lần doanh thu mới và
  một lần chăm sóc mới** (`LuuThuTienCommand.GhiChamSoc`, cùng một `SaveChanges`). Dòng chăm sóc
  nói rõ còn thiếu bao nhiêu, không chỉ "đã đóng tiền". **Sửa** một lần thu cũ thì KHÔNG sinh
  thêm chăm sóc — sửa không phải một lần liên hệ khách.

### Changed — Tab "Khoá học tham gia" → "Lịch sử mua hàng", nhóm theo loại (08/09/2026)

- Đổi tên tab và mã URL (`?tab=khoa-hoc` → `?tab=mua-hang`) — tab này nay chứa cả sản phẩm nên
  tên cũ sai nghĩa.
- **Nhóm theo LOẠI** (Khoá học · Sản phẩm), mỗi nhóm là một bảng riêng kèm **số lần mua** và
  **tổng tiền nhóm**; có thêm **tổng chung** khi khách mua cả hai loại. Danh sách phẳng theo thời
  gian thì người xem phải tự lọc bằng mắt "khách đã mua khoá nào, sản phẩm gì" — đúng câu hỏi
  của tab này.
- Mỗi dòng hiện: mặt hàng (kèm số buổi hoặc số lượng, ghi chú) · ngày mua · giá gốc · số tiền
  thu · % giá gốc · đã thu. Đơn ngoại tệ hiện thêm số quy đổi VND để nối được với tổng nhóm.
- Tổng nhóm quy về **VND**: một khách có thể mua khoá giá CAD và sách giá VND — cộng thẳng hai
  đơn vị là con số vô nghĩa.
- Nhóm rỗng bị bỏ (tiêu đề không có gì bên dưới trông như giao diện hỏng); khách chỉ mua một loại
  thì không hiện "Tổng tất cả" trùng lặp.
- Tab **Số tiền đã đóng** cố ý **không** nhóm: ở đó người dùng đi theo từng đơn để ghi thu, thứ
  tự thời gian đúng hơn.
- Cột "Đã thu" nay có **ba** trạng thái, không hai: *Đã đóng đủ* · số tiền đã đóng · **Chưa
  đóng**. Hiện "0,00 CA$" cho đơn chưa thu đồng nào thì nhìn giống một số tiền bình thường.

### Changed — Modal không còn đóng khi bấm ra nền (08/09/2026)

- Chỉ đóng bằng **nút ✕, Esc, hoặc Huỷ**. Bỏ handler `onClick` so `e.target === ref.current`.
- Vì sao: form trong dự án này thường dài (đăng ký khoá học, hồ sơ nhân sự, mua hàng), và người
  dùng hay bấm ra ngoài để bỏ focus một ô hoặc đóng khung select đang mở — đóng theo cú bấm đó
  là **mất toàn bộ dữ liệu đang nhập mà không cảnh báo gì**.
- Đo thật bằng Playwright: bản cũ bấm nền → modal đóng, mất dữ liệu; bản mới → **vẫn mở, dữ liệu
  còn nguyên**, còn Esc / ✕ / Huỷ đều đóng đúng.
- `chanDoiKhiXuLy` (chặn đóng khi đang lưu) vẫn giữ nguyên tác dụng với ✕ và Esc.

### Added — Hai hình thức mua hàng: khoá học và sản phẩm (FR-20) (08/09/2026)

Bảng mới `SAN_PHAM` (32 bảng): sách, học cụ, đồng phục — tên, giá + đơn vị tiền, **đơn vị tính**
("quyển", "bộ"), có **số lượng** khi bán.

- **Bảng riêng, không gộp `KHOA_HOC` kèm cột `loai`**: gộp thì `so_buoi` luôn NULL cho sách,
  `don_vi_tinh` luôn NULL cho khoá, và mọi query khoá học phải nhớ `WHERE loai = ...` — quên một
  lần là sách lọt vào danh sách khoá.
- **Đơn hàng dùng hai FK nullable loại trừ nhau** (`khoa_hoc_id` / `san_pham_id`) + `CHECK` ở
  tầng DB: đúng một cột khác NULL. Cùng khuôn `TEP_DINH_KEM`. Không dùng hai bảng đơn hàng riêng
  vì doanh thu sẽ phải `UNION` ở mọi báo cáo.
- `so_luong`: khoá học **luôn 1** (ép ở handler, không tin client); sản phẩm mua 3 quyển là 1
  dòng. `gia_goc`/`so_tien` là **tổng của cả dòng**, không phải đơn giá.
- Doanh thu lọc thêm theo **loại đơn** và theo sản phẩm; cột "Khoá học" đổi thành "Mặt hàng" kèm
  nhãn phân biệt Khoá học / Sản phẩm.

### Added — Mua hàng ngay từ tab chăm sóc (08/09/2026)

Tab Lịch sử chăm sóc có **hai nút**: *Ghi lần chăm sóc* và *Ghi mua hàng*.

- `POST /khach-hang/{id}/mua-hang` ghi **cả ba** trong **một `SaveChanges`**: đơn hàng · lần thu
  (nếu tích "đã nhận đủ tiền") · dòng lịch sử chăm sóc. Không để frontend gọi hai API — API thứ
  hai lỗi sẽ để lại **đơn hàng không có dấu vết chăm sóc**, người bán sau không biết ai chốt đơn.
- Trạng thái phễu **tự thành Đã mua**; nội dung để trống thì tự ghi `Mua <mặt hàng> × <số lượng>`.
- **Không gộp dòng doanh thu của cùng một khách** — mỗi lần mua là một sự kiện riêng, có ngày và
  mức giá riêng. Đã kiểm: một khách mua 3 lần → 3 dòng doanh thu + 3 dòng chăm sóc.
- Gác bằng `DoanhThu` (không `KhachHang`): người trực tổng đài thấy nút *Ghi lần chăm sóc* mà
  không thấy nút *Ghi mua hàng*.

Migration `ThemSanPhamVaDonHangHaiLoai` — **sửa tay `defaultValue` của `so_luong` từ 0 → 1**:
EF sinh 0, mà `CHECK (so_luong > 0)` sẽ **làm migration thất bại** trên mọi dòng đang có. Kiểm
bằng cách áp lên DB thật có 3 đơn hàng; `AlterColumn` là **nới** (`khoa_hoc_id` NOT NULL →
nullable), không làm mất dữ liệu.

### Changed — Khung thả xuống của select định vị `fixed`, tự mở lên trên khi thiếu chỗ (08/09/2026)

- `SelectTimKiem` và `SelectTimKiemNhieu` đổi từ `position: absolute` sang **`fixed` + toạ độ
  chụp lúc mở** — cùng cách `MenuThaoTac` đã dùng để thoát `overflow-x-auto` của `Table`.
  Khung ra khỏi mọi khung cuộn, nên không bị `Modal` (`overflow-y-auto`) cắt hay ảnh hưởng.
- **Tự mở LÊN TRÊN** khi chỗ bên dưới không đủ — select ở cuối form là ca hay gặp nhất. Đo thật:
  select "Hình thức thanh toán" ở đáy modal đã cuộn, bản cũ mở xuống tới 4px sát viền dialog,
  bản mới mở lên trên và cách viền thoải mái.
- Chiều cao khung giới hạn theo chỗ còn lại của viewport (`maxHeight` động thay cho `max-h-56`
  cứng), nên không tràn khi cả hai phía đều hẹp.
- Cuộn thân modal thì khung **đi theo neo** (giữ đúng khoảng cách 4px, đã đo) chứ không trôi
  lơ lửng — `fixed` đòi phải tính lại vị trí khi cuộn.
- Một hook `useViTriTha` dùng cho **cả hai** biến thể, không chép logic hai lần.

> Chủ sản phẩm chốt: **giữ khung nổi phủ lên các ô bên dưới** (không đẩy nội dung xuống), chỉ cần
> luôn đủ chỗ hiện. Đây là cách hầu hết thư viện làm và không làm form dài ra.

### Added — View chi tiết khách hàng 4 tab + phễu bán hàng + sổ thu nhiều đợt (08/09/2026)

Hai bảng mới (31 bảng): `LICH_SU_CHAM_SOC`, `THU_TIEN_DANG_KY`.

- **Bấm một khách mở `/crm/khach-hang/:id`** — 4 tab: Thông tin chung (sửa tại chỗ) · Lịch sử
  chăm sóc · Khoá học tham gia · Số tiền đã đóng.
- **Lịch sử chăm sóc**: từng lần liên hệ (ngày · hình thức · nội dung · người phụ trách ·
  **trạng thái sau**). Hình thức: Gọi điện · Zalo/Facebook · Email · Gặp trực tiếp · Khác.
  `nguoi_phu_trach_id` lấy từ **token**, không nhận từ client.
- **Phễu bán hàng**: trạng thái khách (Mới · Đang tư vấn · Đã mua · Từ chối) = `trang_thai_sau`
  của lần chăm sóc **mới nhất**. **Không lưu cột** trên `KHACH_HANG` — hai chỗ lưu cùng một
  thông tin thì lệch nhau ngay lần đầu ai đó sửa lịch sử mà quên cột kia.
- **Đăng ký là CAM KẾT, không phải đã thu.** Sổ `THU_TIEN_DANG_KY` ghi tiền thật, khách đóng
  nhiều đợt; **còn thiếu = cam kết − tổng thu, tính động**. Thu vượt cam kết bị chặn
  (`THU_VUOT_CAM_KET`) — thường là gõ thêm một số 0.
  **Doanh thu vẫn tính trên cam kết**: bán được bao nhiêu và đã cầm về bao nhiêu là hai câu hỏi
  khác nhau.
- Sửa một lần thu **trừ chính dòng đang sửa** ra khỏi tổng — không trừ thì sửa 3tr→2tr bị chặn
  oan vì hệ thống vẫn cộng cả 3tr cũ. Có test riêng.
- Tab tiền gác bằng `DoanhThu`: người trực tổng đài xem được hồ sơ và lịch sử chăm sóc nhưng
  **không** thấy khách đã trả bao nhiêu.

Xác nhận hành vi hai màn (đúng như đã có, không cần sửa): **Khách hàng hiện TẤT CẢ** khách kể cả
người chưa mua; **Doanh thu chỉ hiện khách đã trả tiền**.

### Fixed — Mở link CRM/LMS trực tiếp thì sidebar hiện sai hệ thống (08/09/2026)

- Hệ thống đang chọn chỉ đọc từ `localStorage`, **không suy từ URL**. Mở bookmark (hoặc link
  đồng nghiệp gửi) `/crm/khach-hang` khi đang lưu `Hrm` → trang là CRM mà **sidebar là HRM**, bộ
  chuyển ghi "HRM — Nhân sự", và **tên trang ở header trống** vì đường dẫn không có trong menu
  đang hiện.
- Nay **URL thắng**: vào `/crm/...` hay `/hrm/...` (hoặc route LMS) thì hệ thống nhảy theo —
  nhưng chỉ khi người dùng thật sự vào được hệ thống đó, tránh kẹt ở sidebar trống.
- Phát hiện khi lái UI thật; không test nào bắt được vì đây là hành vi điều hướng ở frontend.

### Added — Nghiệp vụ CRM: khách hàng · doanh thu · khoá học (FR-17 → FR-19) (08/09/2026)

Ba màn, một dòng chảy: **Khách hàng** (quan tâm) → **Doanh thu** (mua) → **Khoá học** (danh mục
bán). "Ai mua hàng thì chuyển qua doanh thu" = khách có đăng ký mới xuất hiện ở màn Doanh thu —
đó là định nghĩa nghiệp vụ, không phải một nút bấm.

**Ba bảng mới** (29 bảng): `KHACH_HANG`, `KHOA_HOC`, `DANG_KY_KHOA_HOC`.

- **FR-17 Khách hàng** — họ tên, email, sđt, **link Facebook**, ghi chú, hình thức thanh toán.
  Bảng **riêng**, không dùng `NGUOI_DUNG`: khách chưa chắc thành học viên, nhồi vào đó thì danh
  sách học viên bên LMS lẫn người chưa học. Nối bằng `nguoi_dung_id` nullable khi khách thật sự
  vào học — **không copy** họ tên sang, tránh hai nguồn sự thật.
  `UNIQUE(tenant_id, so_dien_thoai)` **partial** (`IS NOT NULL AND <> ''`): chặn hai người bán
  nhập cùng một khách, nhưng cho phép nhiều khách chỉ để lại Facebook.
- **FR-18 Doanh thu** — một khách đăng ký **nhiều khoá** (kể cả cùng khoá hai lần: học lại).
  **Ba con số tiền, không phải một**: `gia_goc` snapshot lúc đăng ký · `so_tien` thực thu ·
  **% trên giá gốc tính động**, không lưu cột. UI xem trước % ngay khi nhập.
- **Quy đổi tiền VND/USD/EUR/CAD** — `ty_gia_ve_vnd` **chụp lúc đăng ký**, không tra động:
  doanh thu tháng 9 xem hôm nay và xem tuần sau phải ra **cùng một số**. Đơn vị VND thì tỷ giá
  bị **ép về 1** ở handler — client gửi 25000 thì doanh thu phồng 25 000 lần.
- **FR-19 Khoá học** — tên, ghi chú, giá + đơn vị, số buổi. Khác `LOP_HOC` (một **lần mở** có
  giáo viên và lịch): gộp thì không bán được trước khi mở lớp. Khoá đã bán **không xoá được**
  (FK Restrict) — bỏ tích "Còn bán" để ngừng bán mà giữ lịch sử đơn.
- **Ba chức năng phân quyền riêng** (`KhachHang`, `KhoaHoc`, `DoanhThu`): người trực tổng đài
  nhập khách mới cần quyền khách hàng mà **không** thấy số tiền của mọi đơn hàng.
- Tổng hợp doanh thu là **endpoint riêng** (`/doanh-thu/tong-hop`), tính trên toàn bộ tập lọc —
  cộng trên trang đang xem là số vô nghĩa mà người dùng rất dễ tin là tổng thật.

Migration `ThemCrmKhachHangKhoaHocDangKy`: `Up` **chỉ CreateTable/CreateIndex**, không đụng dữ
liệu hiện có (đã kiểm tách Up/Down; `pg_dump` trước khi áp).

### Fixed — Cột hình thức thanh toán hiện khoá i18n thô (08/09/2026)

- Màn Doanh thu hiện `phuongThucThanhToan.ChuyenKhoan` thay vì "Chuyển khoản". Nhãn có thật
  nhưng nằm ở `hocPhi.pt.*` — **namespace LỒNG**, mà `check-i18n-keys.py` chỉ quét hai cấp.
- Thêm namespace **cấp một** `phuongThucThanhToan` dùng chung; `hocPhi.pt.*` giữ nguyên để
  không phá màn Học phí.
- **Vá script**: nay quét cả namespace lồng (641 khoá, trước 636) và khoá ba cấp. Đã ghi rõ hạn
  chế còn lại vào chính script: **khoá ghép động vẫn không phát hiện được** — kiểm chứng bằng
  cách xoá `hocPhi.pt.TienMat` (dùng qua `t(\`hocPhi.pt.${x}\`)`) mà script vẫn xanh.

### Fixed — Ngày khai giảng của lớp bị ghi năm 0001, và không tính lại khi xoá buổi (08/09/2026)

Hai lỗi tìm ra khi **chạy hệ thống và lái UI thật**, không lỗi nào bị test cũ bắt.

- **`TuNgay` / `NgayKhaiGiang` không có validation.** `DateOnly` không nullable nên client gửi
  thiếu trường — hoặc gửi đúng dữ liệu nhưng **sai tên trường** (`ngayKhaiGiang` cho lệnh dùng
  `tuNgay`) — sẽ nhận `default` = 01/01/0001. Handler ghi ngày đó vào `LOP_HOC.ngay_khai_giang`,
  PostgreSQL lưu thành **`-infinity`**, UI hiện **"1/1/1"**, và **không có lỗi nào ở giữa**.
  Nay cả hai validator chặn bằng `NGAY_KHONG_HOP_LE` (có bản dịch).
- **`XoaBuoiHocHandler` không tính lại mốc ngày của lớp.** Xoá buổi đầu — hoặc xoá hết buổi —
  mà lớp vẫn khai ngày khai giảng/kết thúc của buổi **không còn tồn tại**. Trái đúng quy ước
  "ngày của lớp suy từ lịch, không cho sửa tay". Nay tính lại từ buổi còn lại; không còn buổi
  nào thì về `null`.
- Vá dữ liệu dev: một lớp có `ngay_khai_giang = -infinity` được tính lại từ buổi học thật
  (`pg_dump` trước, chạy trong transaction, chỉ đụng hàng đang hỏng).
- 4 test mới, đã thử bỏ cả hai bản vá để chắc chúng đỏ đúng chỗ.

### Changed — Đổi tên token trạng thái: `win/lose/draw` → `ok/loi/cho` (08/09/2026)

Đóng nợ **N8**. Tên cũ là di sản của dự án tiền thân và **đọc lên trái hẳn nghĩa thật**:
`variant="win"` cho "học phí đã đủ", `'lose'` cho "tài khoản bị vô hiệu hoá" — không có
"thắng/thua" nào trong nghiệp vụ đào tạo.

- Biến CSS `--status-ok` · `--status-loi` · `--status-cho`; ánh xạ Tailwind và `Badge variant`
  dùng cùng ba tên. Đổi ở 16 file.
- Nghĩa ghi thẳng vào JSDoc của `Badge`: xong·đạt·đủ / hỏng·quá hạn·bị từ chối / đang chờ·cần chú ý.
- `--primary` bỏ lý do "gợi sân cỏ" → "trung tính, đủ tương phản với chữ trắng (WCAG AA)".
  **Giá trị hex không đổi** — đổi màu là redesign, không ai yêu cầu.
- Kiểm chứng: `npm run build` **không đủ** (đổi tên biến CSS mà quên một chỗ thì build vẫn xanh,
  chỉ màu biến mất). Đã grep bundle CSS trong `dist/` để chắc 3 biến + 6 class sinh ra và không
  còn tên cũ, rồi chạy một test Playwright tạm đọc `getComputedStyle` trên app đang chạy.

### Removed — Sáu nhật ký của dự án tiền thân (08/09/2026)

- Gỡ `2026-08-16` → `2026-08-21` (1.014 dòng): sàn đối thủ, quỹ CLB, đăng ký đá trận qua link.
  Chúng cạnh tranh chú ý với nhật ký thật của dự án, và ba mã nợ **N3/N4/N9** trong đó **đánh số
  khác** bảng nợ hiện tại — ai đối chiếu là hiểu sai. Nội dung còn trong git history.
- Trích bài học **code hiện tại còn dẫn chiếu tới** vào
  `docs/nhat-ky/2026-08-bai-hoc-du-an-tien-than.md`: sự cố mất địa chỉ 16/08 (nguồn của quy tắc
  #1), hạn mức phải kiểm được bằng **con số** chứ không chỉ tên policy, chốt còn người quản trị cuối.
- Sửa **thứ tự bảng mục lục nhật ký** — entry 08/09 nằm giữa danh sách, 09/06 nằm dưới 09/05.

### Removed — ADR-0005 (lời mời thách đấu qua link) (08/09/2026)

- Nghiệp vụ này **không còn dòng code nào** trong repo (gỡ 05/09 cùng nghiệp vụ bóng đá), nên ADR
  mô tả nó chỉ gây nhiễu cho người đọc tài liệu. Nội dung còn trong git history.
- CLAUDE.md: 5 → **4 ADR**. Tham chiếu trong CHANGELOG chuyển thành ghi chú không-liên-kết để
  bản ghi phát hành cũ vẫn đọc được.

### Changed — ADR-0001/0002/0004 viết lại theo dự án này (08/09/2026)

Chủ sản phẩm yêu cầu tài liệu bám sát dự án hiện tại, **bác** lập luận "giữ ADR làm bản ghi lịch
sử" của tôi ở lượt trước. Ba ADR còn hiệu lực nay mô tả LMS:

- **ADR-0001**: bối cảnh "quản lý CLB đá bóng" → "quản lý trung tâm ngoại ngữ". Lý do kỹ thuật
  (.NET 8, PostgreSQL, shared-schema) **không đổi** — có ghi chú nói rõ quyết định chốt 16/08 cho
  dự án khác trên cùng nền tảng và vẫn giữ hiệu lực.
- **ADR-0004**: **sửa quyết định thật** — reverse proxy Caddy → **Nginx + certbot**. Bản gốc chọn
  Caddy; khi triển khai thật thì VPS đích đã có Nginx phục vụ nhiều domain, thêm Caddy sẽ tranh
  port 80/443. Tệ hơn: ADR cũ liệt kê "Nginx + Certbot" ở mục **phương án đã loại bỏ** — đúng
  ngược thực tế. Ghi sửa đổi tại chỗ vì đây là đổi một lựa chọn công cụ do ràng buộc môi trường,
  không phải đổi hướng kiến trúc.
- **ADR-0002**: bỏ ví dụ "sơ đồ chiến thuật kéo-thả".

### Changed — Viết lại tài liệu triển khai và FR-06 (08/09/2026)

- **`prompt-trien-khai-vps.md` viết lại toàn bộ.** Bản cũ mô tả ứng dụng là "quản lý CLB bóng đá
  phong trào", ghi sẵn một domain không phải của dự án, và **hướng dẫn khởi động Caddy** — làm
  theo là tranh port với Nginx đang chạy. Bản mới: bỏ domain cứng (dùng `<domain>`), cảnh báo
  không cài Caddy, thêm bước cấu hình Nginx + certbot, luồng thử nghiệm theo nghiệp vụ LMS
  (tạo giáo viên/học viên → lớp → lịch → điểm danh → học phí), và nhắc rate limit tầng Nginx.
  Sửa số liệu bịa: "399 test + 57 E2E" → **306 test + 11 E2E** (đếm thật).
- **FR-06 Thiết lập chung viết lại** theo đúng 17 cột của bảng `TENANT`. Bản cũ có cả một mục
  **"Bộ áo đấu"** (8 màu, `mau_ao_json`, `MauAoDongBoTests`) — không tồn tại trong LMS. Bản mới
  ghi bốn nhóm trường thật, trong đó `mui_gio` và `so_ngay_canh_bao_no_hoc_phi` là hai trường
  vận hành hay bị coi nhẹ.
- **`multi-tenant.md`**: bảng "5 endpoint ngoài tenant" có **3 endpoint đã bị gỡ** (`/cong-dong`,
  `/cong-dong/loi-moi`, `/moi-qua-link/xem`). Viết lại thành **6 endpoint ẩn danh thật**, mỗi cái
  kèm giới hạn đã kiểm chứng trong code.
- Bỏ hai ghi chú "*FR này vẫn còn trong code nhưng từ ngữ đã đổi*" ở `dang-nhap.md` và
  `quan-tri-he-thong.md` — dùng thẳng từ ngữ đúng thay vì bắt người đọc tự dịch.
- Đổi từ ngữ còn sót ở `README.md` (bỏ câu "**đây là BASE, chưa có nghiệp vụ**" — sai, 14/15 FR
  đã chạy, và câu "tài liệu trong `docs/` vẫn là của dự án cũ"), `SECURITY.md`, `CONTRIBUTING.md`,
  `phan-quyen-dong.md`, `design-tokens.md`, `ui-ux-nguyen-tac.md`, `trien-khai-pull-code.md`.

### Security — `/dang-ky-trung-tam` thiếu giới hạn tần suất (08/09/2026)

- Endpoint ẩn danh **GHI** dữ liệu (tạo tenant + tài khoản admin) mà **không có
  `[EnableRateLimiting]`** — một script sinh tenant rác không giới hạn. `AuthController` đã có
  hạn mức từ 21/08, endpoint đăng ký bị bỏ sót.
- Nguyên nhân gốc là **tài liệu sai**: nợ N3 ghi "đang chặn bằng `IsDevelopment()`", và danh
  sách miễn trừ trong `GioiHanTanSuatTests` chép lại đúng tiền đề đó ("chỉ bật ở Development").
  Nhưng controller nói rõ **MỞ Ở MỌI MÔI TRƯỜNG**. Test canh endpoint ẩn danh thiếu rate limit
  đã có sẵn — nó xanh vì endpoint này nằm trong danh sách miễn trừ dựa trên tiền đề sai.
- Nay có `[EnableRateLimiting(XacThuc)]` (10 req/phút mỗi IP) và **đã gỡ khỏi miễn trừ**, nên
  test sẽ đỏ nếu ai bỏ nó đi. Rate limit ở reverse proxy vẫn bắt buộc — nợ N3 viết lại cho đúng.

### Docs — Dọn di sản dự án bóng đá và đồng bộ số liệu (08/09/2026)

- **Sửa mô tả sai gây hiểu nhầm khi triển khai**: `/dang-ky-clb` → `/dang-ky-trung-tam`, "tạo
  CLB đầu tiên" → "tạo trung tâm đầu tiên", bỏ tham chiếu FR-18 (lời mời thách đấu — không tồn
  tại trong LMS).
- **Sửa tên sai trong tài liệu frontend**: claim JWT `ten_doi` → `ten_trung_tam`, hàm
  `capNhatTenDoi()` → `capNhatTenTrungTam()` (tên thật trong `auth.tsx`).
- **Ghi rõ nghĩa hiện tại của `--status-win/lose/draw`**: xong·đạt·đủ / hỏng·quá hạn / đang chờ
  — kèm cảnh báo tên token là di sản bóng đá (nợ N8), đọc theo bảng chứ không theo kết quả trận.
- **Cập nhật nguyên tắc xác nhận thao tác** theo quyết định 07/09: hỏi trước **mọi** thao tác
  ghi (trước đó tài liệu ghi "không hỏi khi không mất gì"), kèm quy tắc một xác nhận cho một
  đơn vị công việc — bài học từ bảng chấm điểm 20 hộp thoại.
- **Đồng bộ số liệu**: 16 → **20 chức năng**, 7 → **25/26 bảng** có `tenant_id`, 8 → **13 nợ**,
  cập nhật cuối 05/09 → 08/09.
- **Bổ sung ba hệ thống con** vào `TONG-QUAN-KIEN-TRUC.md`, `docs/06-nghiep-vu/README.md`,
  `tong-thuat.md`, `ke-hoach.md` (giai đoạn 5b) — trước đó chỉ có trong `phan-quyen-dong.md`.
- **Thêm 5 thuật ngữ dễ nhầm** vào `THUAT-NGU.md`: hệ thống con, chức năng dùng chung, Nhân sự
  vs Học viên, `trang_thai_nhan_su` vs `TAI_KHOAN.trang_thai`, `UserId` vs `TaiKhoanId`.
- Lượt đầu tôi **giữ nguyên ADR** với lý do "bản ghi lịch sử" (quy tắc #7). Chủ sản phẩm **bác
  lại**: tài liệu phải bám sát dự án này. Xem mục dưới.

### Changed — Tách màn hồ sơ con người: Nhân sự (HRM) và Học viên (LMS) (08/09/2026)

- Màn "Người dùng" cũ quản cả 4 vai trò, nay tách đôi theo hệ thống:
  **HRM → Hồ sơ nhân sự** (nhân viên, giáo viên, trợ giảng) · **LMS → Học viên**.
  Học viên là **khách, không phải nhân sự**: người phụ trách tuyển sinh cần thêm học viên
  nhưng không nên thấy hợp đồng, lương của giáo viên.
- **Tài khoản** (tên đăng nhập, mật khẩu, nhóm quyền) ở lại cụm Quản trị dùng chung — đó là
  quyền ĐĂNG NHẬP, việc của quản trị, không phải của nhân sự. Nó vẫn gán được cho **cả bốn**
  vai trò nên vẫn gọi `/nguoi-dung`.
- Endpoint mới `/nhan-su` (gác `GiaoVienNhanSu`) và `/hoc-vien` (gác `TaiKhoan`). Lọc vai trò
  ở **server** — lọc trên trang đã tải thì phân trang và tổng số bản ghi đều sai.
- Chặn hai chiều: không tạo được học viên qua `/nhan-su` (`KHONG_PHAI_NHAN_SU`) và không tạo
  được nhân sự qua `/hoc-vien` (`KHONG_PHAI_HOC_VIEN`) — UI ẩn gì thì gọi API trực tiếp vẫn
  lách được, nên phải chặn ở handler.
- Một component `NguoiDung` dùng cho cả hai màn qua prop `phamVi`; chép thành hai file là chép
  ~600 dòng form ba loại hồ sơ rồi hai bản trôi khỏi nhau.

### Fixed — Học viên đọc được danh sách mọi học viên (08/09/2026)

- Ban đầu tôi gác `/hoc-vien` bằng `LopHoc` — nhưng **`LopHoc.Xem` là quyền học viên cũng có**
  (để xem lớp mình học), nên học viên đọc được họ tên, số điện thoại, địa chỉ, tên và số điện
  thoại phụ huynh của mọi học viên khác.
- Nay gác bằng `TaiKhoan`: nhóm Giáo viên có `TaiKhoan.Xem` sẵn ("xem học viên lớp mình"), nhóm
  Học viên không có chức năng `TaiKhoan` nào. **Không** dùng `LopHocToanTrungTam` — giáo viên cố
  ý không có nó, gác bằng nó sẽ chặn oan chính người cần dùng màn này nhất.
- Phát hiện khi kiểm tay bằng tài khoản `hv1` thật. Test viết cùng lượt **không bắt được vì chỉ
  dùng admin** — nay có test bằng tài khoản học viên và tài khoản giáo viên (hai chiều).

### Added — Ba hệ thống con HRM · CRM · LMS (08/09/2026)

Chia hệ thống lớn thành ba hệ thống nhỏ theo nhóm quyền. **Không tách service**: vẫn một API,
một database, một lần đăng nhập — "hệ thống" là cách NHÓM chức năng phân quyền để lọc sidebar.

- `HeThong` enum (Hrm · Crm · Lms) + `ChucNang.HeThongCua()` là **nguồn sự thật duy nhất** cho
  việc nhóm. Không lưu xuống DB: hệ thống của một chức năng là thuộc tính của mã nguồn.
- **Ba chức năng mới**: `NhanVienKinhDoanh`, `GiaoVienNhanSu` (HRM), `DoanhThu` (CRM). Nhóm
  "Quản trị viên" tự có chúng — seeder lặp `ChucNang.TatCa`, và `BoKhuyetQuyenQuanTri` cấp bù
  cho tenant đã tồn tại lúc khởi động.
- **Nhóm dùng chung** (`TaiKhoan`, `PhanQuyen`, `ThietLapChung`, `Anh`,
  `DoiMatKhauNguoiKhac`, `NhatKyHeThong`) không thuộc hệ thống nào — hiện ở sidebar và ở mọi
  tab phân quyền. Ép vào một hệ thống thì người quản trị nhân sự phải sang LMS mới sửa được
  tài khoản.
- `GET /toi/he-thong` — hệ thống người dùng vào được. **Bỏ qua nhóm dùng chung**: tính cả thì
  người chỉ quản trị tài khoản "vào được" cả ba mà ba lối vào giống hệt nhau.
- `GET /quyen/danh-muc` trả thêm `heThongs` — màn phân quyền dựng **tab HRM · CRM · LMS**.
  Chuyển tab **không mất** ô đã tích ở tab khác (một tập `oDaChon` duy nhất); tab có số đếm ô
  đã tích để thấy ngay hệ thống nào đang được cấp quyền.
- **Bộ chuyển hệ thống** ngay trên nút Đăng xuất, chỉ hiện khi vào được từ 2 hệ thống trở lên.
  Sidebar lọc theo hệ thống đang chọn — không gộp quyền của hệ thống khác.
- Lựa chọn hệ thống lưu `localStorage`, nhưng **chỉ dùng khi còn quyền**: admin thu quyền HRM
  thì lần vào sau người đó rơi về hệ thống khác, không kẹt ở sidebar trống.
- Ba module mới hiện là **khung trống** (`DangPhatTrien`) — phân quyền và điều hướng chạy thật,
  nghiệp vụ bổ sung sau.

### Added — View chi tiết buổi học + nhận xét hai chiều (07/09/2026)

- **Route mới `/buoi-hoc/:id`** — 5 tab: Thông tin buổi · Điểm danh · Nhận xét · Bài tập ·
  Tài liệu. Bấm một buổi ở bảng lịch hoặc trên lịch dạng calendar đều vào đây.
- **Chuyển buổi không cần về lịch**: nút trước/sau để chấm lần lượt cả khoá, danh sách thả
  xuống để nhảy tới một buổi cụ thể. **Giữ nguyên tab đang xem** khi đổi buổi — điểm danh 20
  buổi không phải bấm lại tab 20 lần.
- **Nhận xét hai chiều** (`GET`/`POST /buoi-hoc/{id}/nhan-xet` + bảng `NHAN_XET_BUOI_HOC`):
  - Giáo viên nhận xét **từng học viên** trong buổi → cột `DIEM_DANH.nhan_xet`, nhập ở tab
    Điểm danh (bảng đã có đúng một dòng cho mỗi học viên).
  - Học viên nhận xét **về buổi** → bảng riêng, kèm `muc_hai_long` 1–5 tuỳ chọn.
  - **Học viên chỉ đọc nhận xét của mình**; giáo viên của lớp và quản trị đọc tất cả. Lọc ở
    handler, không ở frontend.
- `GET /bai-tap` nhận thêm `?buoiHocId=` — tab Bài tập lọc ở **server**, không `.filter()` trên
  mảng đã tải (lọc phía client thì hai view dùng chung cache và danh sách của lớp bị cắt).
- `BangDiemDanh` tách khỏi `LichVaDiemDanh.tsx` thành file riêng, bọc `KhungNoiDung` để dùng
  được cả dạng modal lẫn dạng tab. Thêm **cột nhận xét của giáo viên**.

### Fixed — Tab Thông tin buổi: thiếu trợ giảng, hiện khoá i18n thô (07/09/2026)

- Nhãn hiện ra chuỗi `buoiHoc.linkHoc` vì khối `buoiHoc` trong `i18n.ts` **chưa có** ba khoá
  `phongHoc`, `linkHoc`, `ghiChu` (quy tắc #3). Thêm đủ.
- **Thiếu hẳn dòng Trợ giảng.** `BuoiHocDto` thêm `TenTroGiangs` — lấy từ `LOP_HOC_TRO_GIANG`
  vì **không có** bảng phân công trợ giảng theo buổi; UI ghi rõ "trợ giảng của lớp".
- Phòng học/link của buổi sinh theo lịch luôn là `null` (quy ước "null = theo lớp", cùng kiểu
  `GiaoVienId`), nên UI hiện dấu gạch — đọc thành "không có phòng" thay vì "P.101 theo lớp".
  DTO thêm `PhongHocHieuLuc`/`LinkHocHieuLuc`/`DiaDiemRieng`, tính ở backend để mọi màn hình
  hiểu giống nhau.
- **Thêm `scripts/check-i18n-keys.py` vào CI.** Thiếu bản dịch không làm `npm run build`,
  oxlint hay test API đỏ — chỉ người dùng thấy chuỗi khoá trên màn hình. Đây là lần thứ hai
  trong ngày, nên đưa vào máy kiểm thay vì dặn nhau nhớ.

### Fixed — Giáo viên bị "bạn không thuộc lớp này" khi viết nhận xét buổi (07/09/2026)

- Tab Nhận xét hiện form gửi cho **mọi** vai trò, nhưng `NHAN_XET_BUOI_HOC` là kênh riêng của
  học viên (giáo viên gửi vào đó sẽ làm lệch thống kê hài lòng) nên backend chặn bằng
  `KHONG_THUOC_LOP_NAY`. Giáo viên của lớp nhập xong mới nhận lỗi — vô lý với người đang dạy.
- `BuoiHocDto` thêm cờ **`toiLaHocVien`**; UI chỉ hiện form cho học viên của lớp, còn giáo viên
  / trợ giảng / quản trị thấy câu giải thích **chỉ đúng chỗ ghi nhận xét của họ** (tab Điểm
  danh, mỗi học viên một ô) thay vì chỉ ẩn form đi.
- Backend **không đổi hành vi** — vẫn chặn như trước. Lỗi nằm ở UI mời người dùng làm việc
  chắc chắn thất bại.

### Fixed — Xoá buổi đã có nhận xét trả 500 thay vì mã lỗi (07/09/2026)

- `NHAN_XET_BUOI_HOC → BUOI_HOC` là Restrict, nhưng `XoaBuoiHocHandler` chỉ kiểm `DIEM_DANH`
  nên FK nổ ở tầng DB → API trả `500 LOI_HE_THONG`. Người dùng không hiểu vì sao và cũng không
  biết việc cần làm là **huỷ** buổi chứ không phải xoá.
- Nay trả `400 BUOI_HOC_DA_CO_NHAN_XET` (đã có bản dịch). Phát hiện khi kiểm tay trên
  PostgreSQL thật — không test nào đỏ vì chưa có test nào xoá buổi có nhận xét.

### Changed — Gộp "Thêm buổi" và "Sinh thêm buổi" thành một (07/09/2026)

- Hai lệnh làm cùng một việc ở hai mức số lượng, và hai nút cạnh nhau với tên gần giống nhau
  gây nhầm. Nay chỉ còn `POST /lop-hoc/{id}/sinh-them-buoi`; **thêm một buổi = để `SoBuoi = 1`**.
- Form mặc định **1 buổi** khi thêm (ca hay dùng nhất), vẫn 24 buổi khi sinh lịch mới.
- Các trường của buổi lẻ chuyển sang lệnh còn lại: `LaHocBu`, `GiaoVienId`, `PhongHoc`,
  `LinkHoc`, `GhiChu`. Bỏ chúng sẽ mất hẳn khả năng ghi buổi dạy bù.
- `POST /lop-hoc/{id}/buoi-hoc` **đã gỡ** (nay trả 405).


### Changed — Bảng chấm điểm lưu một lần cho cả bảng (07/09/2026)

- Nhập điểm và nhận xét cho mọi bài nộp rồi bấm **Lưu điểm** một lần, thay vì gọi API ở
  `onBlur` từng ô. Việc hỏi xác nhận trước mọi thao tác ghi làm cách cũ thành hỏi mỗi lần rời
  một ô — chấm lớp 20 học viên là 20 hộp thoại.
- Chỉ gửi dòng đã sửa, gửi tuần tự (mỗi lượt là một bản ghi nhật ký và một lần `SaveChanges`).
- **Thêm ô nhận xét** — trước đây `nhanXet` chỉ được gửi lại giá trị cũ nên giáo viên không có
  đường nhập.


### Added — Nhật ký hệ thống (FR-16, 07/09/2026)

- **Bảng `NHAT_KY_HE_THONG`** ghi lịch sử thao tác mọi module: ai · lúc nào · lệnh gì · tham số
  · trường nào đổi từ giá trị gì sang gì · IP · thời gian xử lý · thành công hay mã lỗi.
- **Ghi tự động ở pipeline MediatR** (`NhatKyBehavior`) nên 46 lệnh hiện có và mọi lệnh thêm
  sau này đều được ghi, không phải nhớ thêm code. Chỉ ghi lệnh GHI, không ghi truy vấn đọc.
- **Một bản ghi cho mỗi LỆNH**, không phải mỗi dòng dữ liệu: `GhiDiemDanhCommand` ghi 20–30
  dòng một lần, log từng dòng sẽ làm bảng này lớn hơn cả `DIEM_DANH`.
- Giá trị trước/sau lấy từ `ChanBatThayDoi` — một `SaveChangesInterceptor` chụp ChangeTracker
  TRƯỚC khi EF ghi.
- **Chỉ ghi thêm**: không có endpoint sửa hay xoá, có test canh. Chức năng phân quyền mới
  `NhatKyHeThong` — chỉ nhóm quản trị có.
- Màn Quản trị → Nhật ký hệ thống: lọc theo module / hành động / chỉ-thất-bại, mở rộng từng
  dòng để xem trường đã đổi và tham số lệnh.

### Added — Xác nhận trước mọi thao tác ghi

- Hook **`useXacNhan()`** dùng chung cho 11 màn. Hỏi trước mọi thao tác thêm/sửa/xoá, kể cả bấm
  Lưu trong form.
- Lời văn nói **cụ thể đổi gì hoặc mất gì**, không dùng "Bạn có chắc không?" — hỏi nhiều thì
  rủi ro lớn nhất là người dùng bấm Đồng ý theo phản xạ.
- `HopXacNhan` thêm prop `nguyHiem`: nút đỏ và biểu tượng cảnh báo chỉ dành cho thao tác phá
  huỷ, để màu đỏ không mất nghĩa.

### Fixed

- **Nhật ký ghi `chi_tiet` rỗng**: bản đầu đọc ChangeTracker SAU `SaveChanges`, lúc EF đã đặt
  `OriginalValue = CurrentValue`. Phát hiện khi chạy thật. Sửa bằng `SaveChangesInterceptor`.
- **Mật khẩu lộ nguyên văn trong `tham_so`**: cột đó là command THÔ nên mang mật khẩu dạng chữ,
  và mật khẩu còn LỒNG trong khối `TaiKhoan`. Nay che đệ quy cả đối tượng lồng và mảng, thay
  giá trị bằng `***` nhưng giữ tên trường. Phát hiện khi kiểm tay; test cũ bỏ sót vì chỉ kiểm
  cột `chi_tiet`.
- `ApiFactory` (test) thay hoàn toàn cấu hình DbContext nên **mất interceptor** — phải đăng ký
  lại, nếu không mọi test về nhật ký xanh sai.

### Migration

`ThemNhatKyHeThong` — chỉ tạo bảng mới, không đụng dữ liệu hiện có.


### Added — View lịch dạng calendar (07/09/2026)

- **Lịch tháng / tuần / danh sách** cho buổi học, dựng trên **FullCalendar 6.1.21** (MIT).
  Chọn nó thay `react-big-calendar` vì có `timeZone` sẵn và chỉ kéo theo `preact`, trong khi
  bên kia mang cả moment, luxon, lodash và globalize. Dùng 6.1.21 vì v7 các gói view còn beta.
- **`GET /toi/cau-hinh`** trả múi giờ trung tâm — mọi vai trò gọi được. Trước đây frontend
  hiển thị giờ theo múi giờ **máy người xem**; với lịch thì lệch giờ làm buổi nhảy sang ô ngày
  khác.
- Màu trên lịch khớp badge ở bảng; buổi bù dùng viền nhấn. Trục giờ giới hạn 6h–22h.
- Lịch **tải theo yêu cầu** (`lazy`): bundle chính 865 → 631 kB, lịch thành chunk riêng 234 kB.
- CSS map `--fc-*` sang design token nên lịch theo đúng bảng màu và chế độ tối của dự án.


### Added — Bổ sung buổi học (07/09/2026)

- **Thêm buổi lẻ** (`POST /lop-hoc/{id}/buoi-hoc`) — dạy bù, ôn tập. Có cờ "học bù".
- **Sinh thêm buổi** (`POST /lop-hoc/{id}/sinh-them-buoi`) — nối tiếp lịch đang có, **không
  xoá buổi nào**. Trước đây chỉ có `sinh-lich` vốn xoá sạch rồi sinh lại.
- **Xoá buổi** (`DELETE /buoi-hoc/{id}`) — khác `huy` vốn giữ bản ghi. Chặn nếu đã có điểm danh.
- Cả hai đường bổ sung đều chặn trùng giờ (`BUOI_HOC_TRUNG_GIO`), đánh số tiếp theo `MAX(ThuTu)`.
- Giao diện: ba nút riêng với ba hộp xác nhận riêng; nút "Sinh lại" viền đỏ vì là nút duy nhất
  xoá dữ liệu.

### Fixed — Buổi đã chốt bị sửa và huỷ được

- `CapNhatBuoiHoc` và `HuyBuoiHoc` **không kiểm trạng thái**, nên sửa được giờ và huỷ được cả
  buổi ĐÃ CHỐT — làm bản ghi điểm danh nói về một thời điểm không còn tồn tại.
- Thêm `BuoiHoc.DaKhoa` ở Domain (một chỗ duy nhất), bốn handler hỏi qua nó: sửa, huỷ, xoá,
  sinh lịch. `sinh-lich` nay **giữ nguyên buổi đã chốt** thay vì xoá sạch hoặc từ chối.
- `ThemBuoiHoc` ban đầu quên chặn trùng giờ (trong khi `SinhThemBuoi` có) — bấm nút hai lần ra
  hai buổi y hệt. Phát hiện khi kiểm tay, đã vá.


### Added — Ẩn menu và nút theo quyền (07/09/2026, đóng nợ N2)

- **`GET /toi/quyen`** trả toàn bộ quyền hiệu lực của phiên hiện tại. Không gác
  `[RequirePermission]` (ai cũng phải biết quyền của mình) nhưng không nhận tham số id nên
  không dò được quyền người khác. Dùng lại `QuyenService` sẵn có, chung cache.
- **Hook `useQuyen()`** — `coQuyen(chucNang, hanhDong)` và `xemTienCaLop()`. Áp cho menu
  sidebar, tab trong chi tiết lớp, và nút Thêm/Sửa/Xoá ở 6 màn. Giáo viên không còn thấy menu
  "Học phí"; học viên vẫn thấy (để tra công nợ của mình) nhưng không thấy số của cả lớp.
- Ẩn ở frontend là **tiện lợi, không phải bảo vệ** — mọi endpoint vẫn tự gác quyền của nó.

### Fixed

- `BaiTapCuaLop` và `TaiLieu` còn dùng nút icon rời (sót ở lượt gom `MenuThaoTac` trước) — nay
  đã gom vào menu.
- `PhanQuyen` dùng `confirm()` của trình duyệt để xác nhận xoá, trái nguyên tắc UI/UX (không
  style được, không dịch được). Thay bằng `HopXacNhan`.


### Fixed — Rò rỉ học phí qua DTO module lớp học (07/09/2026)

- **Giáo viên và trợ giảng đọc được học phí**, và **học viên đọc được học phí của bạn cùng
  lớp**. Số tiền nằm trong `LopHocDto.HocPhi` và `HocVienTrongLopDto.HocPhiApDung` — hai DTO
  gác bằng `LopHoc.Xem`, quyền mà cả ba vai trò đều có, nên hoàn toàn vòng qua cổng học phí.
  Ma trận quyền và tầng `IPhamViHocPhi` đều đúng; lỗi là trường tiền nằm sai module.
- Vá bằng `IPhamViHocPhi.DuocXemTienCuaLop()` — **che cột** (trả `null`), khác với
  `LocTheoPhamVi` vốn chỉ **lọc hàng**. Học viên vẫn thấy mức áp dụng của chính mình; giáo
  viên vẫn thấy đủ danh sách học viên để điểm danh.
- `RoRiHocPhiTests` — 7 test canh, gồm cả chiều ngược (admin phải vẫn thấy đủ).

### Changed — Gom thông tin học phí về một tab

- Tab Học phí thêm tổng phải thu / đã thu / còn nợ + thanh tiến độ ở đầu trang.
- Tab Tổng quan bỏ hai ô tiền và dòng học phí; bảng danh sách lớp bỏ cột Học phí; form thông
  tin lớp bỏ ô học phí khi sửa (giữ khi tạo, vì lúc đó chưa có tab Học phí).
- Tab Học viên ẩn cột mức áp dụng khi người xem không được phép.
- Vào tab Học phí không có quyền thì hiện thông báo rõ ràng thay vì bảng trống.


### Added — Menu thao tác và view chi tiết lớp học (07/09/2026)

- **`MenuThaoTac`** — nút thao tác trong bảng gom vào một menu có chữ, thay cho dải icon trần.
  Áp cho Lớp học (6 nút → menu), Tài khoản, Người dùng, Học phí. Menu định vị `fixed` vì
  `Table` bọc trong `overflow-x-auto` sẽ cắt mất menu `absolute` ở dòng cuối.
- **View chi tiết lớp học tại `/lop-hoc/:id`** với 6 tab: Tổng quan (mới), Học viên, Lịch &
  điểm danh, Bài tập, Học phí, Tài liệu. Tab lưu ở query `?tab=` nên gửi link được và F5 không
  mất chỗ. Trước đây mỗi thứ là một modal riêng.
- **`KhungNoiDung`** — cho phép một component vừa mở dạng modal vừa nhúng làm tab, không phải
  chép nội dung sang file thứ hai.
- Màn Tài liệu và Học phí nhận prop `lopHocId` để lọc theo lớp. API đã hỗ trợ sẵn, không sửa
  backend dòng nào.
- Tên lớp trong bảng danh sách nay là liên kết tới trang chi tiết.
- **Sửa thông tin lớp ngay trong tab Tổng quan**, không phải mở modal. `FormLopHoc` tách thành
  component dùng chung cho cả modal ở danh sách lẫn form tại chỗ — form có 12 trường và ba quy
  ước null tinh tế, chép sang file thứ hai là mời gọi lỗi mất dữ liệu.

### Fixed

- **Nhãn tab hiện ra chuỗi khoá i18n** (`lopHoc.tab_tong-quan` thay vì "Tổng quan"): mã tab
  dùng gạch ngang cho URL còn khoá i18n dùng gạch dưới, nên ghép động ra khoá không tồn tại.
  Nay nhãn gắn thẳng vào định nghĩa tab.


### Changed — Tách người dùng khỏi tài khoản (07/09/2026)

- **`NGUOI_DUNG` nay là bảng "con người", `TAI_KHOAN` là bảng đăng nhập.** Trước đó một cột
  `TrangThai` gánh hai nghĩa — "còn đăng nhập được" và "còn làm ở trung tâm" — nên vô hiệu hoá
  tài khoản một giáo viên đã nghỉ thì không phân công được họ vào lớp cũ nữa. Nay hai cột
  riêng: `NGUOI_DUNG.trang_thai_nhan_su` và `TAI_KHOAN.trang_thai`.
- Ba bảng hồ sơ theo vai trò: `HO_SO_GIAO_VIEN` (bằng cấp, chuyên môn, ngày vào làm),
  `HO_SO_HOC_VIEN` (trường/lớp, tên và SĐT phụ huynh), `HO_SO_NHAN_VIEN` (chức vụ, phòng ban).
  Đổi vai trò **không xoá** hồ sơ cũ — bằng cấp là sự thật lịch sử.
- **12 khoá ngoại nghiệp vụ không đổi một dòng nào** — `NGUOI_DUNG` giữ nguyên tên và id. Chỉ
  3 khoá ngoại đăng nhập (`NGUOIDUNG_QUYEN`, `REFRESH_TOKEN`, `TOKEN_DATLAI_MATKHAU`) chuyển
  sang `TAI_KHOAN`.
- Màn Quản trị → Tài khoản nay có **hai tab**: Người dùng và Tài khoản. Tạo người mới có thể
  tích ô tạo luôn tài khoản — một lượt gọi, một giao dịch.
- Tài khoản có thể **không gắn ai** (tài khoản kỹ thuật) và người có thể **không có tài khoản**
  (học viên nhỏ tuổi, giáo viên thỉnh giảng).
- JWT thêm claim `tai_khoan_id`; `NameIdentifier` **giữ nguyên là id người**. Token cũ không có
  claim mới → ba thao tác trên chính tài khoản từ chối rõ ràng thay vì đoán nhầm.

### Fixed

- **Việc lọc theo vai trò trước nay chỉ nằm ở frontend** — gọi API trực tiếp là gán được một
  học viên làm giáo viên chính. Nay `KiemNhanSu` kiểm cả vai trò.
- Ba chỗ tra quyền vẫn truyền id người sau khi quyền chuyển sang khoá theo tài khoản:
  `QuyenAuthorizationHandler` (cổng quyền toàn hệ thống), `PhamViLopHoc` và `PhamViHocPhi`
  (admin không thấy sổ học phí nào). Ranh giới nay ghi vào `CLAUDE.md`.
- Dropdown chọn giáo viên/học viên nay lọc `DangLamViec` ở server, không còn hiện người đã nghỉ
  rồi mới bị backend từ chối.

### Migration

`TachNguoiDungVaTaiKhoan` — **viết tay phần chuyển dữ liệu**. Bản EF tự sinh xoá thẳng
`username`/`password_hash` rồi tạo `TAI_KHOAN` rỗng: mọi tài khoản mất mật khẩu và không ai
đăng nhập được (quy tắc #1). Thứ tự đúng: tạo bảng → chuyển dữ liệu → đổi khoá ngoại → xoá cột.
Đã `pg_dump` trước khi áp; kiểm chứng đăng nhập bằng mật khẩu cũ sau migration.


### Added — LMS giai đoạn 4: Học phí (05/09/2026)

- `KHOAN_THU_HOC_PHI` — sổ thu từng khoản: số tiền, ngày thu, hình thức, số phiếu đối chiếu,
  người thu. `numeric(18,2)` + `CHECK (so_tien > 0)` ở tầng DB. Không UNIQUE: nộp nhiều đợt là
  chuyện thường.
- **Công nợ tính động, không có cột `da_thu`** — `hoc_phi_ap_dung − SUM(so_tien)`, cộng dồn
  trong SQL. Lưu cột là mở cửa cho sai lệch khi ai đó sửa hoặc xoá một khoản thu.
- Cảnh báo quá hạn theo `TENANT.so_ngay_canh_bao_no_hoc_phi` (mặc định 14 ngày) tính từ ngày
  khai giảng. Lớp chưa khai giảng không bao giờ quá hạn.
- Màn Học phí hai tab: Công nợ và Sổ thu. Học viên vào cùng màn này để tự tra nợ.
- `IPhamViHocPhi` — **tầng phạm vi riêng cho dữ liệu tiền**, tách khỏi `IPhamViLopHoc`. Giáo
  viên thấy lớp mình dạy nhưng học phí là quan hệ giữa học viên và trung tâm; dùng chung một
  tầng lọc là mở sổ thu cho toàn bộ giáo viên.

### Fixed

- **Đường ghi sổ thu lỏng hơn đường sửa.** `ThuHocPhiHandler` ban đầu cổng bằng phạm vi *lớp*,
  nghĩa là giáo viên ghi được tiền vào sổ — trong khi họ không sửa hay xoá lại được, tạo ra
  khoản thu không ai gỡ nổi. Nay ghi đi qua đúng điều kiện với sửa (`DuocGhiSo`).
- **DTO trả `nguoiThu`, UI đọc `tenNguoiThu`** — cột "Người thu" luôn trống. 11 test tích hợp
  xanh hết vì không test nào chạm cột đó; chỉ lộ khi chạy tay trên PostgreSQL thật. Đổi tên cho
  nhất quán và thêm hai test khoá hợp đồng JSON.

### Changed

- **Dọn dứt điểm tài liệu dự án cũ.** `docs/` trước đó phần lớn vẫn là hệ quản lý CLB bóng đá,
  mang cảnh báo "tài liệu dự án cũ" ở đầu file, và bảng tra FR còn **trùng mã** (FR-07 vừa là
  Lớp học vừa là Lọc trận đấu). Xoá 5 file nghiệp vụ cũ; viết lại `nghiep-vu/README.md`,
  `tong-thuat.md`, `ke-hoach.md`, và `database/erd.md` (20 bảng, **đối chiếu từ
  `information_schema` của DB thật**). Liên kết chết trong CHANGELOG/ADR/nhật ký cũ được gỡ
  nhưng giữ nguyên chữ — lịch sử không sửa.


### Added — LMS giai đoạn 3: Học liệu (06/09/2026)

- `TEP_DINH_KEM` một bảng dùng chung với năm cột FK loại trừ nhau + `CHECK` constraint. Mảng
  jsonb thì không dọn được tệp mồ côi và không có `tenant_id`; năm bảng riêng thì job dọn rác
  phải UNION cả năm.
- `BAI_TAP` + `BAI_NOP` (nộp nhiều lần, giữ lịch sử), `BAI_KIEM_TRA` + `BAI_LAM` (schema sẵn,
  API sau), `TAI_LIEU` + `TAI_LIEU_LOP_HOC`. **Có giao diện** cho bài tập và tài liệu.
- Chấm điểm là endpoint riêng, command không có trường nội dung — quyền `Sua` trên bài nộp là
  để chấm, không phải sửa bài học viên.

### Fixed

- **Quyền trên tệp không kiểm chủ sở hữu.** `Anh.Xoa` chỉ nói "được xoá tệp", không nói "xoá
  tệp nào" — học viên gỡ được tệp trong bài nộp của bạn cùng lớp chỉ cần đoán đúng id (mà id
  nằm ngay trong danh sách bài nộp). Phát hiện khi kiểm tay, đã vá và có test canh cả hai chiều.
- Ma trận quyền mặc định thiếu `Anh.Them` cho cả bốn nhóm — học viên không đính kèm được bài
  nộp, giáo viên không đính kèm được đề bài. Lộ ra ngay khi chạy thật.


### Added — LMS giai đoạn 2: Buổi học & Điểm danh (06/09/2026)

- `BUOI_HOC` + `DIEM_DANH`, sinh lịch tự động theo tần suất, **có giao diện**.
- `SinhLichBuoiHoc` — hàm thuần ở Domain, 19 unit test phủ mọi ca biên. Ngày lễ ảnh hưởng
  **khác nhau** tuỳ điều kiện dừng: theo số buổi thì vẫn đủ buổi (ngày kết thúc lùi ra), theo
  ngày thì ít buổi đi.
- **Điểm danh hai nguồn, hai cột trạng thái.** Giáo viên luôn thắng và ghi đè là một chiều,
  nhưng lời khai của học viên được GIỮ để đối chiếu khi tranh chấp. Gộp một cột thì sau khi ghi
  đè không còn biết học viên khai gì — mà "em có điểm danh mà sao bị tính vắng" là tình huống
  thường xuyên.
- Endpoint tự điểm danh **không nhận id học viên** (lấy từ token) — không có tham số nào để lạm
  dụng, dù có quyền `DiemDanh.Them`.
- `IMuiGioTrungTam` — bọc `TimeZoneInfo` với cache và fallback. Không có nó thì một id múi giờ
  gõ sai làm sập cả module lịch.
- **Không có cột "ngày học"**: lọc theo khoảng thời gian tuyệt đối. Cột riêng là dữ liệu thừa và
  sai âm thầm khi trung tâm đổi múi giờ.


### Added — LMS giai đoạn 1: Lớp học (06/09/2026)

- `LOP_HOC` + `LOP_HOC_HOC_VIEN` + `LOP_HOC_TRO_GIANG`, CRUD đầy đủ, **có giao diện**.
- `IPhamViLopHoc` — tầng giới hạn "chỉ lớp mình phụ trách". `[RequirePermission]` chỉ quyết
  định có gọi được endpoint hay không, Query Filter chỉ lọc tenant; không có tầng này thì giáo
  viên đọc được mọi lớp của trung tâm kèm học phí và ghi chú nội bộ.
- Vòng đời lớp: Nháp → Sắp khai giảng → Đang học → Đã kết thúc, nhánh phụ Đã huỷ. Hai trạng
  thái giữa **suy từ ngày lúc đọc**, không lưu cột — tránh phải có job đổi trạng thái lúc nửa
  đêm (job chết là lớp kẹt sai trạng thái mà không ai biết).
- Học phí theo từng học viên (`hoc_phi_ap_dung`, snapshot lúc vào lớp) — cho phép miễn giảm,
  và sửa học phí lớp không đổi hồi tố công nợ người đã đóng.

### Fixed

- **Dockerfile thiếu `tzdata` + `icu-libs`** — lỗi chỉ nổ trên production. Lịch học lưu UTC
  nhưng "buổi học ngày nào" là câu hỏi theo giờ địa phương, nên code cần
  `TimeZoneInfo.FindSystemTimeZoneById`. Alpine không có sẵn cả hai gói; máy dev chạy hoàn hảo
  và mọi test xanh. Đã kiểm chứng bằng cách dựng thử 4 tổ hợp container.


### Added — LMS giai đoạn 0 (06/09/2026)

Đặt nền cho nghiệp vụ LMS theo đặc tả Vietgenedu. Chưa có entity nghiệp vụ; giai đoạn này vá hai
lỗ hổng của base và dựng danh mục quyền.

- `NguoiDung`: thêm `HoTen` (bắt buộc), `NgaySinh`, `AnhDaiDienUrl`, `LoaiNguoiDung`. Mọi màn LMS
  hiển thị họ tên, không ai hiển thị username. Theo quy tắc #1, trường mới vào **cả** DTO, form và
  payload trong cùng PR.
- `Tenant`: thêm `MuiGio` (tiền đề để tính "buổi học ngày nào" — lớp 6h sáng giờ VN rơi sang ngày
  UTC hôm trước) và `SoNgayCanhBaoNoHocPhi` (mỗi trung tâm một chính sách thu).
- `ILuuTruTep` + `MinioLuuTruTep`: kho tệp PDF/Office/ZIP, hạn mức 20 MB. **Tách khỏi**
  `ILuuTruAnh` chứ không nới nó — nới ra là cho phép tải PDF lên làm logo.
- Danh mục `ChucNang`: 5 → **16 chức năng**. Tách nhỏ vì ma trận đặc tả lệch cột-theo-cột (trợ
  giảng toàn quyền bài tập nhưng chỉ xem bài kiểm tra).
- `LopHocToanTrungTam` — không phải module mà là **phạm vi**, cách nhận ra người quản trị mà không
  hard-code vai trò (suy từ dữ liệu quyền, không từ tên nhóm).
- `TenantSeeder` tạo sẵn **4 nhóm quyền** (Quản trị viên / Giáo viên / Trợ giảng / Học viên) đúng
  ma trận đặc tả — giữ phân quyền động (quy tắc #9) thay vì đổi sang role enum cứng.
- `BoKhuyetQuyenQuanTri`: cấp bù quyền cho nhóm quản trị của trung tâm **đã tồn tại** khi danh mục
  chức năng dài ra. Không có bước này thì thêm module = admin trung tâm cũ bị 403 trên toàn bộ
  tính năng mới, âm thầm và rất khó chẩn.

### Fixed

- Suýt làm hẹp cột `NGUOI_DUNG.dia_chi` từ `text` xuống `varchar(300)` — EF cảnh báo "may result
  in the loss of data", đã bỏ `HasMaxLength` và tạo lại migration (quy tắc #1).
- Sửa hai `defaultValue` EF sinh sai trong migration: `mui_gio` `""` → `Asia/Ho_Chi_Minh` (rỗng
  làm mọi buổi học lệch ngày), `so_ngay_canh_bao_no_hoc_phi` `0` → `14` (0 = cảnh báo nợ ngay hôm
  khai giảng).

### Kiểm chứng

143 test xanh (35 unit + 108 integration, tăng 15), build 0 warning, frontend typecheck sạch.
Trên PostgreSQL thật: migration áp sạch, trung tâm mới có 4 nhóm với 64/25/18/14 quyền, xoá 96
hàng quyền rồi khởi động lại thì bổ khuyết cấp lại đúng 44 quyền và không đụng nhóm khác.


## [2.0.0] — 2026-09-05 — Tách base cho dự án LMS

Repo chuyển từ **quản lý CLB đá bóng** (`GiapTech.SoccerRoom`) thành **base cho hệ thống quản
lý trung tâm ngoại ngữ** (`GiapTech.LangCenter`): giữ toàn bộ tầng hệ thống, bỏ hết nghiệp
vụ bóng đá. Bản bóng đá đầy đủ vẫn còn ở repo cũ.

### Removed

- **Nghiệp vụ bóng đá** (~55.000 dòng): lịch thi đấu, chi tiết trận, đội hình + sơ đồ chiến
  thuật, mẫu đội hình, video, đối thủ, Cộng đồng/sàn bắt đối, lời mời (thách đấu · qua link ·
  đăng ký nhanh), tài chính (quỹ · khoản chi), thống kê, hồ sơ cầu thủ, dữ liệu mẫu.
- `NguoiDung`: bỏ `CauThuId` (liên kết hồ sơ) và `LaTruongNhom`.
- `Tenant`: bỏ `MauAoJson`, `SanNha`, `NgayThanhLap`. Giữ nhóm chung, nhóm liên hệ và nhóm
  ngân hàng/QR (trung tâm cũng cần thu học phí).
- 14 migration cũ → tạo lại một `InitialCreate` gồm 7 bảng hệ thống.
- 5 thư viện frontend không còn ai dùng: `recharts`, `@calendarjs/ce`, `qrcode`,
  `@tanstack/react-table`, `class-variance-authority`.

### Changed

- **Đổi tên đồng bộ** toàn source: 4 project + 2 test project, solution, namespace, Dockerfile,
  compose, CI, docs.
- **Thống nhất 4 lược đặt tên** vốn lẫn lộn từ trước — `GiapTech.SoccerRoom` (code),
  `soccercity` (compose + image), `soccerroom` (JWT issuer · MinIO bucket · SMTP), `clubmgmt`
  (DB name) — về một tên `langcenter`. CI trước đây push
  `ghcr.io/$owner/soccerroom-api` còn compose kéo `soccercity-api`: **hai bên đã lệch nhau**,
  nay khớp.
- **Từ ngữ định danh**: `MaDoi`/`TenDoi` → `MaTrungTam`/`TenTrungTam`; claim JWT
  `ma_doi`/`ten_doi` → `ma_trung_tam`/`ten_trung_tam`; route `/dang-ky-clb` →
  `/dang-ky-trung-tam`, `/auth/ten-doi/{ma}` → `/auth/ten-trung-tam/{ma}`, `/anh/clb/*` →
  `/anh/trung-tam/*`. `KhuVuc` → `DiaChi`, `LienHeCongKhai` → `LienHe`.
- `ChucNang`: còn `TaiKhoan`, `PhanQuyen`, `ThietLapChung`, `DoiMatKhauNguoiKhac` và **thêm
  `Anh`** — xem phần Fixed.
- i18n 814 → 207 dòng (bỏ 17 namespace + 58 mã lỗi nghiệp vụ, giữ 29 mã hệ thống).
- Frontend: 15 → 4 route bảo vệ, 13 → 4 mục menu; `index.css` 276 → 89 dòng. Màn Tổng quan
  thành khung dẫn tới các màn quản trị, chờ thiết kế mới.
- localStorage `sr_*` → `lms_*` (người đang có phiên sẽ phải đăng nhập lại một lần).

### Fixed

- **Endpoint đọc ảnh dùng chung không còn gác bằng quyền của một module cụ thể.** Trước đây nó
  dùng `[RequirePermission(ChucNang.CauThu, Xem)]`; bỏ danh mục đó mà không đổi thì **mọi ảnh
  kể cả logo trả 403** — âm thầm, không test nào bắt được. Nay có `ChucNang.Anh` riêng.
- **Quy tắc #1 — cập nhật thiết lập không còn xoá trường không gửi.** `TenVietTat`, `MoTa`,
  `LogoUrl`, `AnhBiaUrl` gán trực tiếp (`t.MoTa = request.MoTa`) trong khi các trường khác dùng
  `is { }` để phân biệt "không gửi" với "gửi rỗng" — hai quy ước trái ngược trong cùng một
  handler. Phát hiện khi kiểm tay trên PostgreSQL thật, đã đưa về một quy ước và có
  `CapNhatKhongMatDuLieuTests` canh (đã kiểm bằng phản chứng).
- **Route tra tên trung tâm khớp lại giữa BE và FE.** Backend còn `ten-doi` trong khi frontend
  đã gọi `ten-trung-tam`; test cũng dùng tên cũ nên **vẫn xanh dù thực tế đã lệch**. Đã đồng bộ
  và soát toàn bộ endpoint FE gọi so với Swagger.

### Added

- `DongThoiTests` viết lại trên 7 ràng buộc UNIQUE hệ thống, **thêm hai test chiều ngược** mà
  bản gốc chưa có: `UNIQUE(username)` phải gồm `tenant_id`, và cùng một username tạo được ở hai
  tenant khác nhau.
- Test E2E quy tắc #1 cho màn Thiết lập — nơi quy ước `null`/`''` khác màn Tài khoản.
- Ghi chú trong `playwright.config.ts` về việc làm lại endpoint dọn tenant test khi có nghiệp vụ.

### Kiểm chứng

- 128 test backend xanh (35 unit + 93 integration), `dotnet build` 0 warning.
- Frontend `tsc -b` + `vite build` sạch.
- **PostgreSQL thật**: migration áp sạch, đúng 7 bảng, `ix_nguoi_dung_tenant_id_username` gồm
  `tenant_id`; chạy đầu-cuối tạo trung tâm → đăng nhập → bị chặn buộc đổi mật khẩu → đổi → vào
  hệ thống → tải logo (MinIO) đọc lại 200; tenant 2 đọc ảnh của tenant 1 trả 404 đúng.


### Added

**Tài liệu**
- Tổ chức lại `docs/` theo module: nghiệp vụ (16 mã FR) · database · backend · frontend · hạ tầng.
- `docs/01-tong-quan/ke-hoach.md` — bảng tiến độ 16 FR, lộ trình, nợ kỹ thuật.
- `docs/nhat-ky/` — nhật ký làm việc theo ngày.

**Nền tảng**
- Solution .NET 8, Clean Architecture 4 lớp + 2 project test.
- `LuatPhuThuocTests` canh luật phụ thuộc — `Domain` giữ 0 package.
- 16 entity, `AppDbContext` đa tenant với 2 tầng phòng vệ tự động (Global Query Filter theo
  reflection + tự gán `tenant_id` khi ghi).
- 17 bảng qua 3 migration, đã kiểm chứng áp sạch trên PostgreSQL thật.

**Xác thực (FR-01, FR-02)**
- Đăng nhập bằng bộ ba {mã đội, username, mật khẩu}; đổi mật khẩu; quên mật khẩu qua email.
- Refresh token có **xoay vòng** và **phát hiện tái sử dụng** — dùng lại token đã thu hồi thì thu
  hồi toàn bộ phiên.
- Middleware buộc đổi mật khẩu lần đầu, chặn ở tầng API.
- Cả refresh token lẫn token đặt lại mật khẩu đều lưu **hash**, không lưu token thô.
- **Trang đăng nhập tra tên đội theo mã** — gõ đủ 7 ký tự là hiện tên CLB, sai thì hiện "Không
  tìm thấy đội tương ứng". Trước đó gõ sai mã chỉ biết sau khi điền hết form và nhận "sai thông
  tin đăng nhập", không phân biệt được sai mã hay sai mật khẩu.
  `GET /auth/ten-doi/{maDoi:length(7)}` ẩn danh, chỉ trả `tenDoi`, chỉ khớp mã **chính xác** —
  **không** có đường tìm theo tên (quyết định 20/08, xem nhật ký).

**Đăng ký đá trận qua link/QR (FR-19)**
- Trưởng nhóm sinh link + QR cho lời mời đăng ký; người **không có tài khoản** mở link, chọn tên
  mình, bấm Tham gia / Chưa chắc / Không. Cập nhật thẳng vào bảng phản hồi.
- Tab **Đăng ký** trong chi tiết trận (trước đó nút tạo nằm ở Hòm thư, tách rời khỏi trận).
- Chọn/bỏ ai được mời — trước đó luôn mời tất cả, không có cách bỏ ai. Bỏ người **đã trả lời** bị
  chặn cho tới khi xác nhận, kèm tên cụ thể (quy tắc #1).
- Bốn mốc hạn link (5 phút · 1 giờ · tới giờ đá · 7 ngày) chặn ở validator, cộng nút thu hồi.
- **Không** áp cho vote MVP: "chọn tên mình" phá vỡ tính bí mật của bầu chọn.

**Màn Tổng quan (FR-20)**
- **Việc cần làm** — lời mời thách đấu chờ trả lời · trận chưa mời đăng ký · khoản quỹ chưa thu ·
  việc của chính mình. Mỗi dòng bấm được để tới đúng chỗ xử lý.
- **Trận kế tiếp + trận vừa rồi**, kèm tiến độ đăng ký (`chưa mời` khác `0/16`).
- Phân vai: trưởng nhóm thấy việc của đội, cầu thủ thường chỉ thấy việc của mình.
- Không bắt quyền: đây là màn đầu tiên sau đăng nhập, bắt quyền thì người không có quyền nào rơi
  vào trang trắng.

**Cầu thủ nghỉ thi đấu (FR-04 bổ sung)**
- Cho cầu thủ dừng hoạt động với nhóm — **không xoá**: hồ sơ và toàn bộ lịch sử (bàn thắng, phiếu
  MVP, đóng quỹ) giữ nguyên và vẫn tính vào thống kê. Chỉ ẩn khỏi các chỗ chọn người cho việc sắp
  tới (mời đăng ký, xếp đội hình).
- Trước đó chỉ có xoá cứng, mà xoá bị chặn nếu cầu thủ từng đóng quỹ — nên người đá lâu năm rồi
  nghỉ thì không xoá được, cũng không có cách đánh dấu.
- Bộ lọc `Đang đá / Đã nghỉ / Tất cả`, mặc định "đang đá". Cho đá lại bất cứ lúc nào.
- Tuỳ chọn khoá kèm tài khoản, **không** tự động: có người nghỉ đá mà vẫn làm thủ quỹ. Chặn tự
  khoá tài khoản của chính người đang đăng nhập.

**Hạ tầng & chất lượng**
- **Giới hạn tần suất** cho 7 endpoint ẩn danh (`Microsoft.AspNetCore.RateLimiting`, cửa sổ trượt
  theo IP): tra cứu 30/phút · lời mời theo token 10/phút · xác thực 10/phút. Trả 429
  `QUA_NHIEU_YEU_CAU` kèm `Retry-After`. Có test quét **toàn bộ** controller để bắt endpoint ẩn
  danh mới mà quên gắn giới hạn.
- `EnableRetryOnFailure` cho Npgsql — không có nó thì mỗi lần PostgreSQL restart, request **đầu
  tiên** sau đó trả 500 "Đã có lỗi xảy ra" còn các request sau tự lành.
- `POST /du-lieu-mau/don-tenant-test` (chỉ Development) + `globalTeardown` của Playwright — E2E
  không còn để lại CLB rác trên trang Cộng đồng.

**Quản trị hệ thống (FR-03 → FR-06)**
- CRUD tài khoản · hồ sơ cầu thủ · nhóm quyền · thiết lập chung.
- Phân quyền động: `[RequirePermission]` + policy sinh động + handler đọc `QUYEN_CHUC_NANG` có cache.
- Seeder tạo CLB mới kèm admin mặc định và nhóm quyền "Quản trị viên" đầy đủ.

**Chọn đối thủ khi thêm trận (FR-10)**
- Ba đường vào trong cùng một dropdown: chọn từ sổ · gõ tên lạ tạo ngay · tra mã CLB 7 ký tự.
- `GET /doi-thu/tra-cuu-clb/{maDoi}` — endpoint **duy nhất** đọc ngoài tenant, giới hạn chặt:
  chỉ khớp mã chính xác, không trả `id`, và 404 **giống hệt nhau** cho mã sai định dạng / không
  tồn tại / của chính mình (phân biệt được là giúp người dò thu hẹp không gian mã).
- `DOI_THU.ma_doi_he_thong` lưu **mã đội, không phải FK**: FK cho phép join xuyên tenant, và
  sẽ Cascade mất lịch sử đối đầu nếu CLB kia xoá tài khoản.
- Canh bởi `TraCuuClbTests` (12 test, 5 phản chứng) + `e2e/chon-doi-thu.spec.ts` (5 test).
- **Nợ kỹ thuật:** cần rate limit ở tầng Caddy cho endpoint này trước khi lên production.

**Thông tin chuyển khoản quỹ (FR-16)**
- Khai số tài khoản · ngân hàng · chủ tài khoản · ảnh QR ở Thiết lập chung; checkbox **theo từng
  đợt quỹ** để chọn có hiện lên màn thu tiền hay không (đợt thu tiền mặt tại sân thì tắt).
- **Hệ thống KHÔNG xử lý tiền** — chỉ hiển thị. Thủ quỹ vẫn nhập tay số đã nhận. Không cổng
  thanh toán, không webhook, không đối chiếu sao kê; màn thu tiền nói rõ điều này để người
  chuyển không tưởng thất bại rồi chuyển lại lần nữa.
- Bốn trường này là dữ liệu **NỘI BỘ**, khác `lien_he_cong_khai`: không lên Cộng đồng. Ảnh QR
  dùng thư mục riêng `qr-chuyen-khoan/`, tách khỏi logo và ảnh bìa (hai loại đó có lên Cộng đồng).
- Lỗi đã TRÁNH: hai handler ảnh dùng `default:` cho ảnh bìa — thêm `LoaiAnh.AnhQr` mà không đổi
  thành `case` tường minh sẽ khiến QR ghi lên `anh_bia_url`, mất ảnh bìa và làm QR hiện công khai.
- Canh bởi 8 test tích hợp mới (6 phản chứng) + 1 test E2E.

**Lời mời thách đấu qua link/QR (FR-18)**
- Sinh link + QR mời đối thủ **chưa liên kết**. Họ mở link (KHÔNG cần đăng nhập để xem), đăng
  nhập hoặc **tạo đội mới ngay tại đó**, chấp nhận → đối thủ "chỉ là cái tên" **nâng cấp thành
  CLB có ID thật**, trận vào lịch cả hai bên.
- Xử lý **13 trường hợp** — xem FR-18 và ADR-0005 (*cả hai đã gỡ 08/09/2026 cùng nghiệp vụ này;
  còn trong git history*). Gồm: link bị chuyển tiếp (xác nhận
  danh tính + huỷ liên kết được) · hết hạn · thu hồi · dùng token hai lần · mời chéo (gộp trận) ·
  trận đã đá xong · đối thủ trùng lặp (gộp).
- Bảng `LOI_MOI_LINK` RIÊNG, không mở rộng `LOI_MOI_BAT_DOI`: bảng đó cần cả hai tenant, còn
  lời mời link chưa biết bên nhận là ai.
- Token lưu **hash** (SHA-256), dùng lại cơ chế token đặt lại mật khẩu. Truyền trong **body**
  không phải URL — URL đi vào log Caddy, history trình duyệt, và header `Referer`.
- **Mở đăng ký CLB ở production** (nợ N4): luồng "đối thủ chưa có tài khoản" là ca phổ biến nhất
  và không chạy được nếu đăng ký bị chặn. ⚠️ Rate limit ở Caddy giờ là **bắt buộc** trước khi lên
  Internet (nợ N3).
- 20 test tích hợp, 9 phản chứng.

**Bộ dữ liệu mẫu để test tay**
- `POST /api/v1/du-lieu-mau/seed` (chỉ Development): 7 CLB, 39 cầu thủ, 64 trận, 8 đợt quỹ,
  4 lời mời thách đấu — dựng trong ~8 giây. Tài liệu đã gỡ cùng nghiệp vụ cũ.
- Hai CLB đầy đủ NGANG NHAU để test cách ly dữ liệu và lời mời hai chiều; ba vai mỗi CLB
  (admin/manager/player) để test phân quyền.
- 6 tháng quá khứ + 1 tháng tương lai; đủ mọi trạng thái quỹ, lời mời, trận đấu.
- Tỷ số nhà **cộng từ đánh giá cầu thủ** qua `DongBoTySoNha()`, không gán tay: gán tay tạo ra
  dữ liệu hệ thống không sinh nổi (tỷ số 3-1 mà tổng bàn cầu thủ = 0).
- `xoaDuLieuCu` mặc định `false` — xoá dữ liệu là lựa chọn tường minh (quy tắc #1).
- 14 test tích hợp, 6 phản chứng.

**Cộng đồng (FR-17)** *(đổi tên từ "Sàn đối thủ" theo yêu cầu)*
- **Trang chi tiết CLB** `/cong-dong/{maDoi}`: mô tả, khu vực, sân nhà, bộ áo, thành tích đầy đủ
  (kèm bàn thắng/thua), 10 trận gần nhất, số trận đối đầu với ta, và nút thách đấu.
  Vẫn KHÔNG lộ tên cầu thủ, ghi chú/nhận xét từng trận, quỹ, hay số điện thoại.
- Route dùng `{maDoi:length(7)}`: `{maDoi}` trần cũng khớp `khu-vuc` và `loi-moi` — cả hai **đúng
  7 ký tự**, nên chỉ thứ tự literal của ASP.NET Core đang giữ. Test canh bằng chuỗi 6 và 8 ký tự.
- Đổi tên: URL `/san-doi-thu` → `/cong-dong`, entity `LoiMoiBatDoi` → `LoiMoiThachDau`.
  **Tên bảng `LOI_MOI_BAT_DOI` giữ nguyên** — đổi là mất dữ liệu đang có (quy tắc #1); đã kiểm
  bằng `dotnet ef migrations add` thử: `Up()` rỗng, không đụng schema.
- Danh sách CLB đã đăng ký hệ thống + gửi lời mời thách đấu. Lọc theo tên/mã và theo khu vực.
- `LOI_MOI_BAT_DOI` — **bảng duy nhất thuộc HAI tenant cùng lúc**, nên không có Global Query
  Filter. Mọi truy vấn tự lọc `TenantGuiId == toi || TenantNhanId == toi`; FK dùng **Restrict**
  chứ không Cascade (xoá một CLB không được xoá lời mời khỏi hòm thư CLB kia).
- Đồng ý tạo **hai trận độc lập**, một ở lịch mỗi bên — trận dùng chung sẽ buộc một CLB sửa dữ
  liệu nằm trong tenant của CLB kia.
- Ba ô mới ở Thiết lập chung: khu vực · sân nhà · liên hệ thách đấu, tách thành nhóm và ghi rõ
  "hiện CÔNG KHAI".
- ⚠️ **Quyết định của chủ sản phẩm:** mọi CLB tự động lên cộng đồng, không tắt được, kèm thành tích
  thắng/hoà/thua. Cố ý đi ngược thiết kế của `tra-cuu-clb` (vốn dựng để chặn liệt kê CLB) — xem
  FR-17.
- Canh bởi `CongDongTests` (16 test, 8 phản chứng) + `e2e/cong-dong.spec.ts` (5 test).
- `CachLyTenantTests` thêm test **chiều ngược**: entity KHÔNG có Query Filter phải là ngoại lệ
  đã khai lý do. Thêm entity không kế thừa `TenantEntity` giờ làm test đỏ thay vì lọt im lặng.

**Cờ tính năng**
- `GET /api/v1/tinh-nang` (ẩn danh) — API khai những gì đang bật, để frontend không vẽ ra lối
  vào dẫn tới ngõ cụt. Chỉ khai `dangKyClb`, **không khai tên môi trường**.
- Trang đăng nhập ẩn link "Tạo câu lạc bộ" và trang `/dang-ky` báo "Đăng ký chưa mở" khi cờ tắt.
- `ApiFactory` cho ghi đè môi trường (`MoiTruong`) — không có nó thì test "cờ khớp hành vi thật"
  là vô nghĩa: ở Development cả cờ lẫn endpoint đều bật nên `IsDevelopment()` và `true` không
  phân biệt được. Phản chứng này đã lọt một lần.

**Frontend**
- Vite + React + TS + Tailwind + TanStack Query; 8 màn hình.
- Interceptor tự làm mới token có khử đua (tránh kích hoạt nhầm cơ chế chống đánh cắp).
- i18n với bảng dịch mã lỗi; design token (xanh sân cỏ + cam nhấn + 3 màu trạng thái, có dark mode).

### Changed
- Chuyển bộ khung từ `repo-scaffold/` lên gốc repo — sửa link hỏng và đường dẫn sai trong CI.
- Chốt tên `GiapTech.LangCenter` cho namespace/solution/image.
- **`ma_doi` đổi từ chuỗi người dùng tự đặt sang mã 7 ký tự sinh tự động** (bộ 31 ký tự bỏ `0/O`
  và `1/I/L`, không phân biệt hoa/thường). Tên dạng "FC ..." rất dễ trùng giữa các CLB.
- CI bỏ bước build image frontend — frontend là static do Caddy phục vụ (ADR-0004).
- API nhận và trả enum dạng **chuỗi** thay vì số.

### Fixed
- **Quân đối thủ trên bảng chiến thuật hiện dấu "?"** — bộ dữ liệu mẫu sinh quân đối thủ không có
  số áo nên `SoDoSan` rơi về fallback. Tìm thấy khi chạy hệ thống và xem ảnh chụp.
- **Ba luồng tạo bản ghi TRÙNG khi request đồng thời** (rà soát vòng hai 20/08). 5 request song
  song cho ra: 5 trận + 5 đối thủ trùng (chấp nhận lời mời link) · 5 lời mời thách đấu · 5 link
  mời. Nguyên nhân chung: ràng buộc "chỉ một" chỉ kiểm ở tầng ứng dụng (`AnyAsync` rồi `Add`) nên
  hai request song song đều thấy "chưa có". Vote MVP không bị vì đã có UNIQUE ở DB.
  Thêm ba UNIQUE index có filter riêng, và middleware trả **409 `THAO_TAC_TRUNG`** cho SQLSTATE
  23505 thay vì 500 "Lỗi hệ thống".
- **Rà soát toàn hệ thống 20/08** — tài liệu đã gỡ cùng nghiệp vụ cũ. Năm
  thiếu sót, tất cả đã sửa:
  - **Thu quỹ QUÁ số phải đóng** được nhận: thu 999.000.000₫ cho khoản 100.000₫ → tiến độ hiện
    `999000000 / 100000`, người đó tính là đã đóng đủ, và số sai lan vào mọi thẻ ở màn Tài chính.
    Giờ chặn `THU_QUA_SO_PHAI_DONG`, trả kèm số phải đóng để UI nói rõ.
  - **Xoá cầu thủ làm tỷ số trận mất căn cứ**: cầu thủ ghi 2 bàn trong trận thắng 2-1 → xoá →
    trận vẫn 2-1 với **0 bàn trong đánh giá**. `DongBoTySoNha` chỉ được gọi khi lưu đánh giá.
    Giờ tính lại tỷ số của đúng những trận có liên quan.
  - **Chỉ số kỹ năng ngoài thang 1–10** được nhận (`{"tanCong": 99}`) → radar vẽ ra ngoài khung.
    Backend trước đây KHÔNG biết danh sách 6 chỉ số — nó chỉ có ở frontend. Thêm
    `Domain/Common/ChiSoKyNang.cs` + test đồng bộ hai tầng (như `MauAoDongBoTests`).
  - **Bàn thắng một cầu thủ không có giới hạn trên** (500 → tỷ số 500-1). Giới hạn mềm 50.
  - **Ô nhập giữ con số vừa bị từ chối** — phát sinh khi sửa lỗi đầu, phát hiện bằng ảnh chụp:
    `key={id}-${soTien}` không đổi khi bị từ chối (số tiền trong DB không đổi) nên React giữ
    nguyên ô, mâu thuẫn với cột "Còn thiếu".
- **Đối thủ trùng lặp khi liên kết** (ca 13 của FR-18): bên mời vừa gõ tay tên đội, vừa đã tra mã
  đội đó từ Cộng đồng → hai bản ghi cùng `ma_doi_he_thong`, thành tích đối đầu đếm sai. Giờ gộp
  trận sang một bản ghi. Phát hiện khi **xem màn Đối thủ** sau khi chạy luồng thật.
- **CLB khác thu hồi được link của mình** nếu bỏ Query Filter — test cách ly cũ chỉ canh chiều
  ĐỌC (danh sách), không canh chiều GHI qua id trực tiếp. Đã thêm test.
- **Bốn lỗi trong bộ dữ liệu mẫu**, cả bốn chỉ lộ khi xem con số trên màn hình: 18 người "đóng"
  1₫–17₫ vì `_ => canDong` trong switch **lồng** bị C# hiểu là pattern gán biến; trận hiện 22:00
  vì ghi `TimeSpan.Zero` thay vì UTC+7; bảng xếp hạng thiếu 4 người và **cột "Cứu thua" trống
  hoàn toàn** vì đội hình xoay `i % 4`; và test "số tiền" vẫn xanh khi tổng quỹ là 153₫.
- **Không hoàn tác được khi bấm nhầm "đã đóng đủ".** Backend vốn đã cho (gửi số tiền 0), nhưng UI
  chỉ sửa được bằng cách tự xoá ô rồi gõ `0` — không ai đoán ra. Thêm nút **↺ Hoàn tác** kèm hộp
  xác nhận nói rõ tên + số tiền + hậu quả.
- **Ô "Đã đóng" không cập nhật sau khi bấm ✓.** `defaultValue` chỉ có tác dụng ở render đầu, nên ô
  vẫn hiện 0 trong khi cột "Còn thiếu" báo đã đủ — người dùng tưởng chưa lưu được. Thêm `key` buộc
  React dựng lại ô khi số tiền đổi từ phía server.
- Nút ✓ và ↺ **không dùng chung vị trí** nữa: sau khi bấm ✓, nút ↺ nhảy vào đúng toạ độ đó và cú
  bấm tiếp theo theo quán tính sẽ xoá mất khoản vừa ghi.
- **Lưu đợt quỹ không làm mới cache chi tiết.** Chỉ `invalidateQueries(['quy'])`, thiếu
  `['quy-chi-tiet']` — nên tắt hiển thị chuyển khoản xong mở lại màn thu tiền vẫn thấy số tài
  khoản. Lỗi có sẵn từ trước, tính năng chuyển khoản làm nó lộ ra. Phát hiện khi xem màn hình.
- **Cộng đồng trả `lienHeCongKhai` của mọi CLB.** Một lần gọi API là thu được số điện thoại
  toàn hệ thống — đúng cửa spam mà việc "chỉ hiện liên hệ sau khi chấp nhận" ở hòm thư định chặn.
  Phát hiện khi gọi API thật và đọc kết quả, không test nào bắt được lúc đó.
- **Link "Tạo câu lạc bộ" hiện cả trên production**, nơi `/dang-ky-clb` trả 404 vì chỉ bật ở
  Development. Người dùng bấm vào, điền tên, rồi nhận "Đã có lỗi xảy ra" — trông như app hỏng
  chứ không phải "chức năng chưa mở". Gõ thẳng `/dang-ky` cũng mở được form.
- **Bốn lỗi giao diện của dropdown chọn đối thủ**, tất cả chỉ nhìn màn hình mới thấy (220 test
  backend đều xanh khi chúng còn): "Không tìm thấy" hiện lúc sổ đối thủ rỗng sẵn (chưa ai tìm gì);
  placeholder `font-mono` chồng chữ trong ô hẹp; **thông báo lỗi nằm dưới lớp dropdown** nên bấm
  "Tra" mà không thấy phản hồi nào; và cùng một câu in hai lần khi sổ rỗng.
- `MA_DOI_KHONG_HOP_LE` bị pipeline FluentValidation gộp thành `DU_LIEU_KHONG_HOP_LE` — chuyển
  kiểm định dạng mã đội xuống handler (cùng vết đã gặp với `THANH_VIEN_TRUNG`).
- **Rò rỉ dữ liệu chéo tenant**: query filter trỏ ra object ngoài `DbContext` bị EF "nướng cứng" vào
  context đầu tiên, khiến tenant B đọc được dữ liệu tenant A. Lỗi im lặng, không exception.
- Màn Phân quyền hỏng khi lưu do API chỉ nhận enum dạng số.
- `DesignTimeDbContextFactory` hard-code connection string nên không chạy migration lên DB thật được.
- Gỡ tham chiếu tới hai file `.docx` không tồn tại trong repo.
