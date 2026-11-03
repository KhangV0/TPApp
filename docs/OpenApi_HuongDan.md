# Techport Open Data API – Hướng dẫn kết nối (v1)

Đây là API dùng để chia sẻ dữ liệu của Sàn giao dịch công nghệ Techport cho các đơn vị đối tác. Căn cứ: Thỏa thuận hợp tác phối hợp giữa Sở KH&CN TP.HCM và Sở KH&CN tỉnh Lâm Đồng, **Điều 6 mục 3** (Liên kết dữ liệu Sàn giao dịch công nghệ).

| Mục | Giá trị |
|---|---|
| Địa chỉ gốc | `https://techport.vn/api/v1` |
| Tài liệu tương tác (Swagger) | `https://techport.vn/api/docs` |
| Giao thức | Chỉ HTTPS. Dữ liệu trả về dạng JSON, mã hóa UTF-8 |
| Xác thực | **Tên đăng nhập + mật khẩu** gửi kèm mỗi request, theo chuẩn HTTP Basic |
| Múi giờ | Mọi mốc thời gian theo **giờ Việt Nam (UTC+7)**, định dạng ISO 8601 |

## 1. Nhận tài khoản

Techport cấp cho đơn vị:

- **Tên đăng nhập** (`client_id`), ví dụ `tp_3f9c...`
- **Mật khẩu** (`client_secret`): **chỉ hiển thị một lần** lúc cấp. Đơn vị phải lưu trữ bảo mật, không đưa vào mã nguồn phía trình duyệt.
- Nhóm dữ liệu được phép lấy: công nghệ/thiết bị, nhà cung ứng, chuyên gia.
- Giới hạn số request mỗi phút. Có thể kèm danh sách IP được phép gọi.

Nếu lộ mật khẩu, liên hệ Techport để **cấp lại mật khẩu**. Mật khẩu cũ hết hiệu lực ngay khi cấp lại.

## 2. Cách gửi tên đăng nhập và mật khẩu

**Mỗi request** gửi kèm header `Authorization` theo chuẩn HTTP Basic:

```
Authorization: Basic base64(<client_id>:<client_secret>)
```

Hầu hết công cụ và thư viện đều hỗ trợ sẵn, chỉ cần truyền tên đăng nhập và mật khẩu:

```bash
curl -u "<CLIENT_ID>:<CLIENT_SECRET>" "https://techport.vn/api/v1/technologies?pageSize=10"
```

```powershell
$cred = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes("<CLIENT_ID>:<CLIENT_SECRET>"))
Invoke-RestMethod -Uri "https://techport.vn/api/v1/technologies?pageSize=10" -Headers @{ Authorization = "Basic $cred" }
```

```python
import requests
r = requests.get("https://techport.vn/api/v1/technologies", params={"pageSize": 10},
                 auth=("<CLIENT_ID>", "<CLIENT_SECRET>"))
```

```csharp
var http = new HttpClient();
http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
    Convert.ToBase64String(Encoding.UTF8.GetBytes("<CLIENT_ID>:<CLIENT_SECRET>")));
var json = await http.GetStringAsync("https://techport.vn/api/v1/technologies?pageSize=10");
```

Không có bước lấy token, và không cần gọi đăng nhập trước.

## 3. Các API dữ liệu

| Endpoint | Nhóm quyền cần có | Mô tả |
|---|---|---|
| `GET /api/v1/technologies` | công nghệ/thiết bị | Danh sách công nghệ, thiết bị, sản phẩm trí tuệ đã duyệt |
| `GET /api/v1/technologies/{id}` | công nghệ/thiết bị | Chi tiết một công nghệ / thiết bị / sản phẩm |
| `GET /api/v1/organizations` | nhà cung ứng | Danh sách nhà cung ứng đang hoạt động |
| `GET /api/v1/organizations/{id}` | nhà cung ứng | Chi tiết một nhà cung ứng |
| `GET /api/v1/experts` | chuyên gia | Danh sách chuyên gia đã duyệt |
| `GET /api/v1/experts/{id}` | chuyên gia | Chi tiết một chuyên gia |
| `GET /api/v1/categories` | (bất kỳ) | Danh mục / lĩnh vực, dùng để ánh xạ mã |

### Tham số của các API danh sách

| Tham số | Áp dụng cho | Mô tả |
|---|---|---|
| `page` | tất cả | Số trang, bắt đầu từ 1 |
| `pageSize` | tất cả | Số bản ghi mỗi trang. Mặc định 50, tối đa 100 |
| `updatedSince` | tất cả | Chỉ lấy bản ghi tạo mới hoặc cập nhật từ mốc này, ví dụ `2026-10-27T00:00:00` |
| `keyword` | tất cả | Tìm theo tên |
| `type` | technologies | `1` = Công nghệ, `2` = Thiết bị, `3` = Sản phẩm trí tuệ |
| `categoryId` | technologies | Mã danh mục |
| `linhVucId` | organizations, experts | Mã lĩnh vực |

Kết quả được sắp xếp **tăng dần theo thời điểm cập nhật**. Cấu trúc kết quả:

```json
{
  "data": [ { "id": 1234, "name": "...", "detailUrl": "https://techport.vn/2-cong-nghe-thiet-bi/1/...-1234.html", "updated": "2026-10-26T15:20:11" } ],
  "page": 1,
  "pageSize": 50,
  "total": 812,
  "hasMore": true,
  "serverTime": "2026-10-27T02:00:00.123+07:00"
}
```

## 4. Đồng bộ hằng ngày (khuyến nghị)

1. **Lần đầu:** gọi không có `updatedSince` và lặp `page = 1, 2, …` cho đến khi `hasMore = false`. Lưu lại giá trị `serverTime` của **trang đầu tiên**.
2. **Các lần sau** (ví dụ 2 giờ sáng mỗi ngày): gọi với `updatedSince = <serverTime đã lưu>`, lặp hết các trang, rồi lưu `serverTime` mới.
3. Bản ghi bị gỡ khỏi sàn (hủy duyệt hoặc khóa) sẽ không còn xuất hiện ở danh sách, và API chi tiết trả `404`. Đơn vị nên định kỳ (ví dụ hằng tuần) đồng bộ lại toàn bộ để loại bỏ các bản ghi này.

```bash
curl -u "<CLIENT_ID>:<CLIENT_SECRET>" "https://techport.vn/api/v1/technologies?updatedSince=2026-10-26T02:00:00&page=1&pageSize=100"
```

## 5. Dữ liệu được chia sẻ

API chỉ trả về **thông tin công khai** đã hiển thị trên sàn. Để liên hệ chủ sở hữu, chuyên gia hoặc nhà cung ứng, dùng đường dẫn `detailUrl` để mở trang chi tiết trên Techport.

Theo Nghị định 13/2023/NĐ-CP về bảo vệ dữ liệu cá nhân, API **không** trả về: số điện thoại, email, ngày sinh, địa chỉ cá nhân, người đại diện, mã số thuế, giá bán.

- **Công nghệ / thiết bị (`technologies`):**
  - Định danh: `id`, `code`, `name`, `productType`, `productTypeName`, `categories[]`.
  - Mô tả: `moTaNgan`, `moTa` (HTML), `moTaText` (text thuần), `thongSo`, `uuDiem`.
  - Đặc điểm: `xuatXu`, `mucDo`, `trlLevel`, `transferMethod`, `developmentStage`, `targetCustomer`, `cooperationType`, `cooperationGoal`.
  - Văn bằng và chứng nhận: `soBang`, `ngayCapBang`, `coQuanChuTri`, `chungNhanISO`, `chungNhanQuatest`, `chungNhanKhac`.
  - Liên kết: `imageUrl`, `brochureUrl`, `organization {id, name, detailUrl}`, `detailUrl`.
  - Thời gian: `publishedDate`, `created`, `updated`.
- **Nhà cung ứng (`organizations`):**
  - Định danh và phân loại: `id`, `fullName`, `tenVietTat`, `loaiHinhToChuc[]`, `linhVuc[]`, `dichVu[]`.
  - Nội dung: `chucNangChinh` (HTML), `chucNangChinhText`, `sanPham`.
  - Liên kết: `website`, `logoUrl`, `videoUrl`, `detailUrl`.
  - Thời gian: `created`, `updated`.
- **Chuyên gia (`experts`):**
  - Thông tin chung: `id`, `fullName`, `hocHam`, `coQuan`, `chucVu`, `linhVuc[]`, `dichVu[]`.
  - Năng lực nghiên cứu: `ketQuaNghienCuu` (HTML), `ketQuaNghienCuuText`, `hIndex`, `tongTrichDan`, `maDinhDanh`, `hiepHoiKhoaHoc`.
  - Liên kết: `imageUrl`, `detailUrl`.
  - Thời gian: `created`, `updated`.

Danh sách trường đầy đủ, kèm kiểu dữ liệu, xem tại `/api/docs`. Trên trang này, bấm nút **Authorize**, nhập tên đăng nhập và mật khẩu, rồi có thể gọi thử từng API.

## 6. Giới hạn và mã lỗi

Khi lỗi, API trả về body dạng `application/problem+json`: `{ "status": 401, "title": "...", "detail": "..." }`. Trường `detail` ghi rõ nguyên nhân.

| HTTP | Ý nghĩa |
|---|---|
| 200 | Thành công |
| 401 | Thiếu header đăng nhập, sai tên đăng nhập hoặc mật khẩu, tài khoản bị khóa hoặc hết hạn, hoặc IP không được phép |
| 403 | Tài khoản không được cấp quyền cho nhóm dữ liệu này |
| 404 | Không tìm thấy bản ghi, hoặc bản ghi đã gỡ khỏi sàn |
| 429 | Vượt giới hạn số request mỗi phút → chờ theo header `Retry-After` (giây) rồi gọi lại |
| 500 | Lỗi phía máy chủ → thử lại sau, báo Techport nếu lỗi lặp lại |

Giới hạn mặc định: **60 request/phút** cho mỗi tài khoản.

Mọi request đều được ghi nhật ký (thời gian, tài khoản, đường dẫn, kết quả, IP) để phục vụ giám sát.
