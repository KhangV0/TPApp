# PHẦN BỔ SUNG CHO TỜ TRÌNH (V2)
# Chủ trương triển khai AI cho Sàn Giao dịch Công nghệ Techport

*Tài liệu này gồm các mục bổ sung để chèn vào Tờ trình V2, giữ nguyên văn phong và cấu trúc hiện có. Mỗi mục ghi rõ vị trí chèn đề xuất. Cuối tài liệu có phần "Đính chính nhỏ" cho V2.*

---

## BS-1. Minh họa tình huống thực tế
> **Vị trí chèn đề xuất:** ngay sau Mục 4 "Vì sao Techport nên làm AI lúc này".

Để Ban Giám đốc dễ hình dung giá trị thực tế, dưới đây là bốn tình huống tiêu biểu tại TP.HCM / Việt Nam và một tình huống khách quốc tế (tên doanh nghiệp là giả định minh họa).

### Nguyên tắc chung: AI gợi ý, con người quyết định

Trước khi đi vào từng tình huống, cần nhấn mạnh nguyên tắc xuyên suốt: mọi việc AI làm đều dừng ở bước "đề xuất", cán bộ có thẩm quyền mới là người quyết định cuối cùng.

```mermaid
flowchart LR
    U["Người dùng<br/>hoặc cán bộ"] --> AI["AI tìm kiếm<br/>và đề xuất<br/>(luôn kèm nguồn)"]
    AI --> H{"Cán bộ<br/>xem xét"}
    H -->|"Đồng ý"| OK["Thực hiện / Công bố"]
    H -->|"Chưa đạt"| BACK["Chỉnh lại hoặc bỏ"]
```

### Tình huống 1 — Doanh nghiệp cơ khí ở Bình Dương tìm công nghệ *(Hạng mục 1 + 3)*

Một doanh nghiệp cơ khí ở Bàu Bàng cần công nghệ xử lý nước thải sơn tĩnh điện nhưng không biết gọi tên công nghệ đó là gì trong hệ thống.

```mermaid
flowchart LR
    A["Gõ câu hỏi thường:<br/>'cần xử lý nước thải sơn,<br/>tầm đầu tư ~2 tỷ'"] --> B["AI hiểu ý,<br/>dò kho công nghệ"]
    B --> C["Gợi ý các công nghệ phù hợp<br/>+ chuyên gia Đông Nam Bộ"]
    C --> D["Cán bộ sàn<br/>xem lại & kết nối"]
```
> **Nếu không có AI:** doanh nghiệp phải tự lọc hàng trăm hồ sơ hoặc gọi điện hỏi trực tiếp.

### Tình huống 2 — Viện nghiên cứu ở TP.HCM nộp hồ sơ công nghệ *(Hạng mục 2)*

Một viện ở Quận 10 nộp hồ sơ 40 trang về công nghệ cảm biến đo chất lượng không khí.

```mermaid
flowchart LR
    A["Nộp hồ sơ<br/>40 trang"] --> B["AI đọc<br/>trong vài phút"]
    B --> C["Gợi ý: lĩnh vực Môi trường – Cảm biến,<br/>mức sẵn sàng ~ thử nghiệm thực tế"]
    C --> D["Cán bộ xem lại<br/>& bấm duyệt"]
```
> **Giá trị:** rút ngắn khâu phân loại ban đầu — điểm nghẽn cố hữu do thiếu nhân sự chuyên môn sâu từng ngành.

### Tình huống 3 — Nhà đầu tư nước ngoài tìm đối tác tại Việt Nam *(Hạng mục 3 + 4)*

Một quỹ đầu tư từ Singapore muốn tìm startup nông nghiệp công nghệ cao (AgriTech) nhưng không rành thị trường Việt Nam.

```mermaid
flowchart LR
    A["Quỹ Singapore<br/>tìm startup AgriTech"] --> B["Xem Bản đồ công nghệ"]
    B --> C["Thấy vùng nào mạnh,<br/>AI gợi ý doanh nghiệp phù hợp"]
    C --> D["Quỹ tự đánh giá<br/>theo lý do đề xuất"]
```
> **Lưu ý:** để phục vụ khách quốc tế cần **song ngữ Việt–Anh** — nội dung này cần quyết sớm (xem Mục 10 của Tờ trình).

### Tình huống 4 — Ban quản lý sàn kiểm soát chất lượng và chi phí AI *(Hạng mục 5)*

Sau vài tháng vận hành, ban quản lý muốn biết AI đang hoạt động hiệu quả đến đâu.

```mermaid
flowchart LR
    A["Mở bảng điều khiển<br/>quản trị AI"] --> B["Thấy: chi phí vận hành,<br/>câu hỏi chưa trả lời được"]
    B --> C["Phát hiện thiếu dữ liệu<br/>về 'chính sách khởi nghiệp'"]
    C --> D["Quyết định<br/>bổ sung đúng chỗ"]
```
> **Giá trị:** ban quản lý kiểm soát được cả chất lượng lẫn chi phí, không bị "mù" về hiệu quả AI.

---

## BS-2. Hiệu quả kỳ vọng
> **Vị trí chèn đề xuất:** sau Mục 4, hoặc gộp cạnh phần "Mục tiêu của dự án" (Mục 2).

Dự án hướng tới các kết quả có thể quan sát và đo lường sau khi đưa vào vận hành ổn định (giá trị cụ thể sẽ được chốt làm KPI sau mốc khảo sát):

| Nhóm giá trị | Kỳ vọng thay đổi |
|---|---|
| Trải nghiệm người dùng | Tra cứu 24/7 bằng ngôn ngữ tự nhiên; giảm phụ thuộc vào việc gọi/hỏi cán bộ |
| Năng suất nghiệp vụ | Rút ngắn thời gian phân loại hồ sơ ban đầu; cán bộ chuyển từ "đọc từ đầu" sang "kiểm tra & duyệt" |
| Hiệu quả kết nối | Tăng tỷ lệ ghép nối cung – cầu nhờ gợi ý có lý do, giảm dò tìm thủ công |
| Năng lực điều hành | Lãnh đạo có bản đồ công nghệ & dashboard để nắm toàn cảnh thị trường, khoảng trống cung – cầu |
| Kiểm soát & minh bạch | Toàn bộ hoạt động AI được ghi vết, đo chất lượng và theo dõi chi phí theo thời gian thực |
| Vị thế | Đưa Techport từ Mức 1 (danh mục số) lên Mức 2–3 (tra cứu thông minh + kết nối/điều hành), sẵn sàng đón khách quốc tế khi bật song ngữ |

> Các con số mục tiêu cụ thể (ví dụ % giảm thời gian xử lý hồ sơ, % tăng lượt kết nối) sẽ được thiết lập trên baseline đo tại Mốc 1 và đưa vào phụ lục KPI.

---

## BS-3. Tiến độ dự kiến & cơ cấu thanh toán theo mốc
> **Vị trí chèn đề xuất:** sau Mục 8 "Lộ trình triển khai trong một gói".

### Tiến độ dự kiến

Thời lượng dưới đây là **dự kiến**, sẽ được chuẩn hóa sau Mốc 1; giai đoạn vận hành (Hạng mục 6) kéo dài 12 tháng kể từ khi đưa vào sử dụng.

```mermaid
flowchart LR
    M1["Mốc 1<br/>Khảo sát & thiết kế<br/>~3–4 tuần"] --> M2["Mốc 2<br/>Trợ lý AI + quản trị<br/>~6–8 tuần"]
    M2 --> M3["Mốc 3<br/>Kết nối cung–cầu<br/>~5–6 tuần"]
    M3 --> M4["Mốc 4<br/>Hồ sơ + Bản đồ<br/>~6–8 tuần"]
    M4 --> M5["Mốc 5<br/>Hoàn thiện & bàn giao<br/>~3–4 tuần"]
    M5 --> OP["Vận hành<br/>12 tháng"]
```

Tổng thời gian phát triển dự kiến khoảng **5–6 tháng**, sau đó chuyển sang giai đoạn vận hành 12 tháng đầu.

### Cơ cấu thanh toán theo mốc (dự kiến, thống nhất trong hợp đồng)

Thanh toán gắn với nghiệm thu từng mốc; mốc nào chưa đạt KPI thì chưa thanh toán phần tương ứng.

| Mốc | Nội dung bàn giao | Tỷ lệ thanh toán dự kiến |
|---|---|---:|
| Mốc 1 | Khảo sát, thiết kế chi tiết, baseline, KPI chốt | 10% |
| Mốc 2 | Trợ lý AI + quản trị lõi (nghiệm thu KPI) | 25% |
| Mốc 3 | Kết nối cung – cầu (nghiệm thu KPI) | 20% |
| Mốc 4 | Phân tích hồ sơ + bản đồ công nghệ (nghiệm thu KPI) | 20% |
| Mốc 5 | Hoàn thiện, đào tạo, bàn giao | 15% |
| Vận hành | Nghiệm thu vận hành 12 tháng (theo kỳ) | 10% |

> Tỷ lệ trên là đề xuất tham khảo để cân đối dòng tiền và ràng buộc chất lượng; con số cuối cùng do hai bên thống nhất trong hợp đồng.

---

## BS-4. Trách nhiệm các bên & điều kiện phía Techport cần chuẩn bị
> **Vị trí chèn đề xuất:** sau Mục 12 "Kiểm soát rủi ro".

### Phân định trách nhiệm (RACI rút gọn)

| Nội dung | Bên thực hiện | Phía Techport |
|---|---|---|
| Chất lượng kỹ thuật, tích hợp, SLA, độ chính xác mô hình | Chịu trách nhiệm chính | Phối hợp nghiệm thu |
| Quyết định nghiệp vụ sau khi AI đề xuất (kết nối, công bố) | Cung cấp công cụ & nguồn | Chịu trách nhiệm quyết định |
| Chuẩn bị & xác nhận dữ liệu đầu vào | Xử lý kỹ thuật | Xác nhận tính đúng & quy tắc nghiệp vụ |
| Chốt KPI, phạm vi, song ngữ | Đề xuất phương án | Phê duyệt |

> Nguyên tắc: lỗi kỹ thuật/tích hợp/vi phạm SLA thuộc bên thực hiện; quyết định nghiệp vụ sau khi đã có đủ thông tin thuộc cán bộ phê duyệt. Ranh giới này được ghi rõ trong hợp đồng.

### Việc phía Techport cần chuẩn bị

Để dự án chạy đúng tiến độ, đề nghị Ban Giám đốc giao bộ phận phụ trách:

1. **Xác nhận dữ liệu** công nghệ, nhà cung ứng, chuyên gia hiện có là nguồn tin cậy để AI khai thác.
2. **Cử một đầu mối nghiệp vụ** xuyên suốt để phối hợp khảo sát và nghiệm thu từng mốc.
3. **Cho phép chuẩn hóa dữ liệu** (giá, địa chỉ) ở mức kỹ thuật cần thiết — chỉ cần xác nhận chủ trương.
4. **Quyết định định hướng song ngữ** (có phục vụ khách quốc tế hay không) ngay tại Mốc 1.
5. **Định hướng nhà cung cấp AI** để ước lượng chi phí vận hành sát thực tế.

---

## BS-5. An toàn dữ liệu & tuân thủ
> **Vị trí chèn đề xuất:** mở rộng từ dòng "Lộ dữ liệu" trong bảng Mục 12, hoặc tách thành một mục riêng.

Với đặc thù dữ liệu công nghệ và doanh nghiệp có phần nhạy cảm, đề xuất áp dụng các cam kết:

- **Tối thiểu hóa dữ liệu:** chỉ gửi phần dữ liệu cần thiết cho từng truy vấn tới mô hình AI, không gửi trọn hồ sơ khi không cần.
- **Tôn trọng phân quyền:** AI không truy xuất dữ liệu ngoài phạm vi người dùng được phép.
- **Không dùng dữ liệu của sàn để huấn luyện mô hình công cộng.**
- **Che/loại bỏ thông tin nhạy cảm** khi không cần thiết cho việc trả lời.
- **Giới hạn phạm vi trả lời** và phòng chống thao túng câu lệnh (prompt injection) ở cả khâu truy xuất lẫn khâu trả lời.
- **Bắt buộc kèm nguồn** với nội dung nghiệp vụ; lưu vết đầy đủ truy vấn – nguồn – hành động duyệt.
- **Theo dõi chi phí và cảnh báo bất thường** qua dashboard quản trị.

> Nội dung an toàn dữ liệu nên được cụ thể hóa thành phụ lục cam kết bảo mật kèm hợp đồng.

---

## Đính chính nhỏ cho V2

- **Mục 10** ("Phạm vi cần làm rõ trước khi ký"): các tiểu mục đang đánh số **7.1 / 7.2 / 7.3** — nên sửa thành **10.1 / 10.2 / 10.3** cho đúng thứ tự.
- **Nhất quán thuật ngữ mức năng lực:** Mục 5 dùng "Mức 1–4"; Mục 12 (bảng rủi ro) lại nhắc "Bậc 1-2 / Bậc 3". Nên thống nhất một cách gọi (đề xuất dùng "Mức 1–4" xuyên suốt).
- **Mục 11 và Mục 6** đều liệt kê phạm vi trong/ngoài 900 triệu — có thể giữ cả hai (Mục 6 nêu tổng quan, Mục 11 nêu chi tiết) nhưng nên thêm một dòng dẫn ở Mục 6 trỏ tới Mục 11 để tránh cảm giác trùng lặp.
