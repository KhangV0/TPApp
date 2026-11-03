# Hướng dẫn triển khai Open Data API lên Production

Tài liệu này dành cho bộ phận vận hành hệ thống Techport. Nó mô tả các bước bật tính năng **Open Data API** (`/api/v1`) trên máy chủ production, để cấp **tên đăng nhập / mật khẩu** cho đơn vị đối tác (ví dụ Sở KH&CN tỉnh Lâm Đồng) lấy dữ liệu.

Thời gian thực hiện khoảng **20 phút**. Website sẽ gián đoạn khoảng 1 phút khi khởi động lại ứng dụng.

Tóm tắt: **chạy 1 file SQL → cập nhật code → tạo tài khoản trong CMS**. Không cần thêm cấu hình mới vào `appsettings.json`.

> Tài liệu kỹ thuật gửi cho đơn vị đối tác là file riêng: [OpenApi_HuongDan.md](OpenApi_HuongDan.md).

---

## 0. Chuẩn bị

| Cần có | Ghi chú |
|---|---|
| Gói cập nhật `CapNhat_OpenAPI` | Gồm 3 thư mục: `1_Code`, `2_Database`, `3_HuongDan` |
| Quyền chạy script trên database production | Dùng SQL Server Management Studio (SSMS) |
| Quyền quản trị máy chủ IIS | Để chép file và khởi động lại Application Pool |
| Tài khoản **admin** CMS | Để tạo tài khoản API cho đối tác |
| Website production đang chạy **HTTPS** | **Bắt buộc**, vì tên đăng nhập và mật khẩu được gửi kèm mỗi request |

## 1. Sao lưu

1. **Sao lưu database** production, bằng SSMS → *Tasks → Back Up…* hoặc theo quy trình sẵn có.
2. **Sao lưu thư mục website** trên IIS. Copy nguyên thư mục ra một nơi khác, ví dụ `D:\Backup\Techport_2026-10-27\`.

## 2. Tạo bảng trong database

1. Mở SSMS và kết nối vào database production.
2. Mở file `2_Database\20261027_CreateApiClientTables.sql` trong gói cập nhật rồi bấm **Execute**.
3. Kiểm tra lại:

   ```sql
   SELECT name FROM sys.tables WHERE name IN ('ApiClients', 'ApiRequestLogs');
   ```

   Kết quả phải có **2 dòng**.

Script chỉ **tạo 2 bảng mới**, không sửa bảng cũ. Chạy lại nhiều lần cũng không gây lỗi.

## 3. Cập nhật mã nguồn lên máy chủ

1. Chép **toàn bộ file trong thư mục `1_Code`** của gói cập nhật vào thư mục website trên máy chủ, chọn **ghi đè** (Replace) khi được hỏi.
2. Thư mục `1_Code` gồm 8 file:

   | File | Ghi chú |
   |---|---|
   | `TPApp.dll`, `TPApp.pdb` | Mã nguồn ứng dụng đã biên dịch (có tính năng Open API) |
   | `TPApp.deps.json` | Danh sách thư viện ứng dụng sử dụng |
   | `TPApp.xml` | Mô tả API hiển thị trên trang tài liệu `/api/docs` |
   | `Swashbuckle.AspNetCore.Swagger.dll`, `Swashbuckle.AspNetCore.SwaggerGen.dll`, `Swashbuckle.AspNetCore.SwaggerUI.dll`, `Microsoft.OpenApi.dll` | Thư viện mới cho trang tài liệu API |

> ⚠️ Gói **không chứa** `appsettings.json` và `web.config`. Giữ nguyên 2 file này trên máy chủ, vì chúng chứa cấu hình riêng của production (chuỗi kết nối DB...).

## 4. Kiểm tra `AppSettings:MainDomain`

API trả về đường dẫn tuyệt đối (`detailUrl`, `imageUrl`) dựa trên giá trị `AppSettings:MainDomain` trong `appsettings.json` **của server**. Giá trị này phải đúng là domain production, có `/` ở cuối:

```json
    "AppSettings": {
        "MainDomain": "https://techport.vn/",
        ...
    }
```

Nếu đúng rồi thì không cần sửa gì. Nếu đang là `localhost` thì sửa lại, vì đối tác sẽ nhận về các link không mở được.

## 5. Khởi động lại ứng dụng

IIS Manager → *Application Pools* → chọn pool của website → **Recycle**.

Nếu máy chủ đặt sau **reverse proxy, load balancer hoặc Cloudflare**, ứng dụng sẽ chỉ thấy IP của proxy, nên tính năng "IP được phép gọi" sẽ không hoạt động đúng. Hãy báo bên phát triển để bật cấu hình *Forwarded Headers*. Nếu IIS nhận request trực tiếp thì bỏ qua lưu ý này.

## 6. Kiểm tra sau triển khai

Kiểm tra lần lượt:

| # | Kiểm tra | Kết quả đúng |
|---|---|---|
| 1 | Mở trang chủ `https://techport.vn/` | Website hiển thị bình thường |
| 2 | Mở `https://techport.vn/api/docs` | Trang tài liệu **Techport Open Data API**, liệt kê các API `/api/v1/...` |
| 3 | Mở `https://techport.vn/api/v1/technologies` (chưa đăng nhập) | Trình duyệt **hiện hộp thoại hỏi tên đăng nhập / mật khẩu**. Bấm Hủy thì thấy JSON có `"status":401` |
| 4 | Đăng nhập CMS → *Cấu hình hệ thống* → **Kết nối API (bên thứ 3)** | Trang quản lý tài khoản API mở được |

Kiểm tra số 3 cho kết quả là trang lỗi 500 hoặc trang đăng nhập của website thì xem mục 9.

## 7. Cấp tài khoản cho đối tác

### 7.1. Tạo tài khoản trong CMS

CMS → *Cấu hình hệ thống* → **Kết nối API (bên thứ 3)** → **Cấp tài khoản mới**.

| Trường | Gợi ý cho Sở KH&CN Lâm Đồng |
|---|---|
| Tên đơn vị | `Sở KH&CN tỉnh Lâm Đồng` |
| Nhóm dữ liệu được phép lấy | Chọn cả 3 nhóm (Điều 6.3 của thỏa thuận: công nghệ/thiết bị, nhà cung ứng, chuyên gia) |
| Giới hạn request / phút | `60` |
| Ngày hết hạn | Để trống, hoặc theo thời hạn của thỏa thuận |
| IP được phép gọi | **Nên** nhập IP máy chủ của đối tác (hỏi đối tác). Để trống = cho phép mọi IP |
| Ghi chú | Căn cứ thỏa thuận, đầu mối kỹ thuật bên đối tác |

Bấm **Lưu lại**. Màn hình hiện **Tên đăng nhập** (`client_id`) và **Mật khẩu** (`client_secret`).

> ⚠️ **Mật khẩu chỉ hiển thị đúng 1 lần.** Bấm nút copy và lưu lại ngay trước khi đóng hộp thoại. Lỡ đóng thì dùng nút 🔑 **Cấp lại mật khẩu**: hệ thống sinh mật khẩu mới, mật khẩu cũ hết hiệu lực.

Mật khẩu do hệ thống tự sinh (chuỗi ngẫu nhiên dài), không đặt tay được. Như vậy không ai đoán được mật khẩu.

### 7.2. Gửi thông tin cho đối tác

Gửi cho đầu mối kỹ thuật của đối tác:
- Địa chỉ API: `https://techport.vn/api/v1`
- Trang tài liệu: `https://techport.vn/api/docs`
- File hướng dẫn kết nối: [OpenApi_HuongDan.md](OpenApi_HuongDan.md) (có thể xuất ra PDF)
- Tên đăng nhập và mật khẩu

Khuyến nghị gửi **mật khẩu qua kênh khác** với tên đăng nhập. Ví dụ: tên đăng nhập gửi qua email công vụ, còn mật khẩu gửi qua tin nhắn hoặc gọi điện. Không đăng mật khẩu lên nhóm chat chung.

### 7.3. Thử gọi API trước khi bàn giao (tùy chọn)

Cách nhanh nhất: mở `https://techport.vn/api/v1/technologies?pageSize=1` trên trình duyệt, rồi nhập tên đăng nhập và mật khẩu vào hộp thoại. Kết quả đúng là trang JSON có `"total": <số lượng>`.

Hoặc dùng PowerShell. Nếu đã giới hạn IP thì phải chạy từ IP được phép:

```powershell
$base = "https://techport.vn/api/v1"
$cred = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes("<CLIENT_ID>:<CLIENT_SECRET>"))
$h = @{ Authorization = "Basic $cred" }
(Invoke-RestMethod -Uri "$base/technologies?pageSize=1" -Headers $h).total
(Invoke-RestMethod -Uri "$base/organizations?pageSize=1" -Headers $h).total
(Invoke-RestMethod -Uri "$base/experts?pageSize=1" -Headers $h).total
```

Kết quả đúng: 3 con số, lần lượt là tổng số công nghệ/thiết bị, nhà cung ứng và chuyên gia **đã duyệt** trên sàn. Sau đó vào **Nhật ký gọi API** trong CMS sẽ thấy các request vừa gọi.

## 8. Khôi phục (rollback)

Nếu cần quay lại bản cũ:
1. Chép lại thư mục website từ bản sao lưu ở mục 1.
2. Recycle Application Pool.

Hai bảng `ApiClients` và `ApiRequestLogs` có thể **để nguyên**, vì bản cũ không dùng tới.

## 9. Xử lý sự cố

| Hiện tượng | Nguyên nhân thường gặp | Cách xử lý |
|---|---|---|
| API trả 500, log có lỗi `Invalid object name 'ApiClients'` | Chưa chạy script SQL | Làm mục 2 |
| `/api/docs` trả 404, hoặc website không khởi động sau khi chép | Chép thiếu file trong `1_Code` | Chép lại đủ 8 file trong `1_Code` (mục 3), rồi Recycle |
| Đối tác báo 401 *"Sai tên đăng nhập hoặc mật khẩu"* | Gõ sai, thừa khoảng trắng, hoặc mật khẩu đã được cấp lại | Kiểm tra lại; nếu cần thì cấp lại mật khẩu |
| Đối tác báo 401 *"Tài khoản đã bị khóa / hết hạn"* | Tài khoản bị khóa, hoặc quá ngày hết hạn | Mở khóa, hoặc gia hạn trong CMS |
| Đối tác báo 401 *"IP không nằm trong danh sách được phép"* | Đối tác gọi từ IP khác | Hỏi IP mới của đối tác rồi cập nhật trong CMS |
| Đối tác báo `403` | Tài khoản chưa được chọn nhóm dữ liệu đó | Tick thêm nhóm dữ liệu trong CMS |
| Đối tác báo `429` | Vượt giới hạn request/phút | Tăng "Giới hạn request / phút" trong CMS nếu hợp lý |
| `detailUrl` / `imageUrl` trỏ về `localhost` | `AppSettings:MainDomain` chưa đúng | Sửa theo mục 4, rồi Recycle |

Mọi thay đổi trong CMS (khóa, mở khóa, đổi quyền, cấp lại mật khẩu) có hiệu lực trong vòng **khoảng 1 phút**.

## 10. Vận hành thường xuyên

| Việc | Cách làm |
|---|---|
| Theo dõi đối tác gọi API | CMS → **Kết nối API** → cột *Request 7 ngày*, hoặc nút **Nhật ký gọi API** (lọc theo đơn vị, ngày, lỗi) |
| Tạm ngừng cấp dữ liệu cho một đơn vị | Nút **Khóa** (🚫) |
| Mật khẩu bị lộ, hoặc đối tác đổi nhân sự | Nút **Cấp lại mật khẩu** (🔑), rồi gửi mật khẩu mới cho đối tác |
| Hết hạn thỏa thuận | Đặt *Ngày hết hạn*, hoặc khóa tài khoản |
| Dọn nhật ký cũ (khuyến nghị 3 tháng/lần) | Chạy SQL bên dưới |

```sql
DELETE FROM dbo.ApiRequestLogs WHERE Created < DATEADD(MONTH, -6, GETDATE());
```

**Dữ liệu được chia sẻ:**
- API chỉ trả **công nghệ/thiết bị đã duyệt**, **nhà cung ứng đang hoạt động** và **chuyên gia đã duyệt**, đúng như những gì đang hiển thị công khai trên sàn. Gỡ duyệt một bản ghi trong CMS thì bản ghi đó cũng không còn xuất hiện trong API.
- Thông tin cá nhân (SĐT, email, ngày sinh, địa chỉ, người đại diện, mã số thuế) và giá bán **không** được chia sẻ, theo Nghị định 13/2023/NĐ-CP.
