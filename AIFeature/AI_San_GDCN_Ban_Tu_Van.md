# Ứng dụng Trí tuệ Nhân tạo (AI) trên Sàn Giao dịch Công nghệ

**Tài liệu tư vấn triển khai — dành cho lãnh đạo và bộ phận nghiệp vụ**

> Tài liệu này giải thích bằng ngôn ngữ dễ hiểu 6 nhóm chức năng AI trong dự toán, kèm tình huống thực tế tại TP.HCM / Việt Nam và góc nhìn phục vụ nhà đầu tư nước ngoài, để anh/chị hình dung rõ **sẽ nhận được gì** và **cần quyết định gì** trước khi triển khai.

---

## 1. Bức tranh tổng thể

Sàn Giao dịch Công nghệ hiện đã có sẵn một số **nền móng AI cơ bản** (công cụ tìm kiếm thông minh, khả năng "hiểu" nội dung công nghệ, khung hội thoại, nhật ký hoạt động). Ví như đã có **móng nhà và hạ tầng kỹ thuật** — việc còn lại là **xây tiếp 6 "căn phòng"**, mỗi phòng phục vụ một nhu cầu cụ thể.

Điều này có hai ý nghĩa quan trọng cho anh/chị:

- **Không xây từ số 0** → phần lớn ngân sách là *mở rộng và hoàn thiện* trên nền có sẵn, rủi ro kỹ thuật thấp hơn làm mới.
- **Nguyên tắc xuyên suốt:** mọi kết quả AI đưa ra chỉ mang **giá trị gợi ý, tham khảo**. Cán bộ nghiệp vụ luôn là người **xem lại và quyết định cuối cùng** trước khi công bố hay thực hiện kết nối. AI không tự ý thay đổi dữ liệu gốc, và mọi câu trả lời đều **kèm nguồn tham chiếu** (không "bịa").

---

## 2. Sáu nhóm chức năng — nói dễ hiểu và giá trị nhận được

| # | Chức năng | Nói ngắn gọn | Anh/chị nhận được gì | Kinh phí |
|---|-----------|--------------|----------------------|----------|
| 1 | **Trợ lý AI & Chatbot tra cứu** | Ô chat trên sàn, hỏi bằng lời thường, AI tìm và trả lời kèm nguồn; câu khó tự chuyển cho nhân viên | Người dùng tra cứu 24/7; giảm tải tổng đài/tư vấn | 200 tr |
| 2 | **AI đọc & phân loại hồ sơ công nghệ** | Doanh nghiệp nộp hồ sơ, AI đọc trước, gợi ý lĩnh vực và mức độ sẵn sàng thương mại | Xử lý hồ sơ nhanh hơn, đỡ công đọc thủ công | 140 tr |
| 3 | **AI gợi ý kết nối cung – cầu** | AI dò kho dữ liệu tìm bên bán/mua phù hợp nhất, xếp hạng kèm lý do | Tăng tỷ lệ ghép nối cung–cầu thành công | 160 tr |
| 4 | **Bản đồ công nghệ trực quan** | Trang tổng quan cho thấy lĩnh vực nào nhiều/thiếu công nghệ, xu hướng, khoảng trống thị trường | Lãnh đạo nhìn một trang hiểu toàn thị trường | 170 tr |
| 5 | **Bảng điều khiển quản trị AI** | Công cụ nội bộ theo dõi AI trả lời bao nhiêu, câu nào chưa được, chi phí vận hành | Ban quản lý kiểm soát AI, không bị "mất lái" | 110 tr |
| 6 | **Chi phí vận hành AI 12 tháng** | Tiền thuê "bộ não" AI (như tiền điện/internet) để 5 phần trên chạy liên tục năm đầu | Hệ thống hoạt động ổn định trong 12 tháng | 120 tr |
| | | | **TỔNG CỘNG** | **900 tr** |

*(Đơn giá tạm tính, chưa gồm VAT. Chi phí Mục 6 tính cho 12 tháng vận hành đầu tiên kể từ ngày nghiệm thu; sau đó tính phí duy trì riêng.)*

---

## 3. Tình huống thực tế — để dễ hình dung

Thay vì mô tả chức năng chung chung, dưới đây là những tình huống cụ thể theo bối cảnh Việt Nam (tên doanh nghiệp là giả định minh họa).

### Tình huống 1 — Doanh nghiệp cơ khí ở Bình Dương tìm công nghệ
*(Sử dụng Mục 1 + 3)*

Công ty TNHH Cơ khí Phương Nam (Bàu Bàng, Bình Dương) cần công nghệ xử lý nước thải sơn tĩnh điện nhưng **không biết gõ từ khóa nào cho đúng**. Họ vào sàn gõ bằng lời thường: *"Tôi cần công nghệ xử lý nước thải sơn công nghiệp, tầm đầu tư khoảng 2 tỷ."* AI hiểu ý, tìm ra các công nghệ phù hợp đang có trên sàn (kể cả những công nghệ ghi bằng **thuật ngữ kỹ thuật khác**), xếp theo độ phù hợp và gợi ý thêm chuyên gia khu vực Đông Nam Bộ có thể tư vấn.

> **Nếu không có AI:** doanh nghiệp phải tự lọc qua hàng trăm hồ sơ hoặc gọi điện hỏi trực tiếp nhân viên sàn.

### Tình huống 2 — Viện nghiên cứu ở TP.HCM nộp hồ sơ công nghệ
*(Sử dụng Mục 2)*

Một viện nghiên cứu ở Quận 10 hoàn thiện công nghệ cảm biến đo chất lượng không khí, nộp hồ sơ 40 trang. Thay vì nhân viên đọc hết để phân loại, AI đọc trong vài phút và gợi ý: *"thuộc lĩnh vực Môi trường – Cảm biến IoT; mức độ sẵn sàng: giai đoạn thử nghiệm thực tế (khoảng TRL 6/9)."* **Nhân viên chỉ xem lại và bấm duyệt** thay vì đọc từ đầu.

> **Giá trị cho sàn:** hồ sơ công nghệ ở Việt Nam thường xử lý chậm vì thiếu nhân sự chuyên môn sâu từng ngành — AI rút ngắn khâu phân loại ban đầu.

### Tình huống 3 — Nhà đầu tư nước ngoài tìm đối tác tại Việt Nam
*(Sử dụng Mục 3 + 4)*

Một quỹ đầu tư từ Singapore muốn tìm startup Việt Nam trong lĩnh vực AgriTech để rót vốn nhưng **không rành thị trường Việt Nam**. Vào "Bản đồ công nghệ" (Mục 4), họ thấy ngay khu vực nào đang mạnh về nông nghiệp thông minh, vùng nào mạnh về công nghệ sau thu hoạch. AI sau đó gợi ý các doanh nghiệp Việt Nam phù hợp với tiêu chí đầu tư, **kèm lý do rõ ràng** để họ tự đánh giá.

> **Đây chính là điểm mở ra cơ hội quốc tế cho sàn** — nhưng cần điều kiện về song ngữ Anh–Việt (xem Mục 5).

### Tình huống 4 — Ban quản lý sàn kiểm soát chi phí và chất lượng AI
*(Sử dụng Mục 5)*

Sau 3 tháng vận hành, ban quản lý (ví dụ tại Sở Khoa học và Công nghệ TP.HCM) muốn biết: AI tốn bao nhiêu/tháng, bao nhiêu câu chưa trả lời được. Vào bảng điều khiển, họ thấy AI hay bị hỏi về *"chính sách hỗ trợ khởi nghiệp"* nhưng **chưa có dữ liệu đó** trong hệ thống → biết chính xác cần bổ sung dữ liệu ở đâu.

> **Giá trị:** ban quản lý không bị "mù" về việc AI đang hoạt động tốt hay tệ.

---

## 4. Ba việc cần anh/chị xác nhận trước khi ký hợp đồng

Dưới góc nhìn tư vấn, đây là những điểm **ảnh hưởng trực tiếp đến độ chính xác của AI và phạm vi chi phí**. Bên em chủ động xử lý phần kỹ thuật; anh/chị chỉ cần **xác nhận chủ trương**, không cần rành kỹ thuật.

### 4.1. Ngôn ngữ phục vụ — Việt hay song ngữ Việt–Anh?
Dự toán 900 triệu hiện được thiết kế cho **dữ liệu và người dùng tiếng Việt**. Nếu sàn muốn phục vụ tốt khách quốc tế (như tình huống quỹ đầu tư Singapore), cần làm rõ:

- AI có cần **hiểu và trả lời tiếng Anh** không (ảnh hưởng Mục 1, 3, 4)?
- Dữ liệu công nghệ/doanh nghiệp đã có bản tiếng Anh sẵn chưa, hay AI phải **tự dịch** (ảnh hưởng độ chính xác)?

> Đây là phần **bổ sung ngoài dự toán hiện tại**. Nếu anh/chị có định hướng quốc tế, bên em sẽ báo giá riêng — nhưng đây là khoản đầu tư đáng cân nhắc vì nó mở kênh thu hút vốn ngoại.

### 4.2. Dữ liệu giá / chi phí công nghệ
Hiện một phần thông tin giá trên sàn đang lưu **dạng chữ** (không phải dạng số). Để AI **lọc và gợi ý chính xác theo tầm giá** (như "khoảng 2 tỷ" ở tình huống 1), cần đồng ý cho **chuẩn hóa các trường giá về dạng số** trong quá trình triển khai. Nếu chưa chuẩn hóa, AI vẫn gợi ý được nhưng theo *tầm giá tương đối*, không lọc chính xác theo ngưỡng.

### 4.3. Dữ liệu địa bàn (tỉnh / vùng)
Để có **"bản đồ công nghệ theo vùng"** và gợi ý đối tác/chuyên gia theo khu vực, cần thống nhất **chuẩn hóa địa chỉ** của nhà cung ứng và chuyên gia về theo tỉnh/vùng kinh tế. Hiện dữ liệu công nghệ đã gắn tỉnh, nhưng dữ liệu nhà cung ứng và chuyên gia phần lớn đang là **địa chỉ chữ tự do** → cần bước chuẩn hóa để bản đồ hiển thị đúng.

---

## 5. Anh/chị cần chuẩn bị gì trong quá trình triển khai

1. **Xác nhận dữ liệu sạch:** xác nhận dữ liệu công nghệ, chuyên gia, doanh nghiệp hiện có là dữ liệu tin cậy để AI học từ đó (chỉ cần xác nhận, không phải làm thêm).
2. **Cử người đầu mối nghiệm thu:** 1 người phía anh/chị duyệt và góp ý ở mỗi giai đoạn bàn giao (khoảng **5 lần** trong suốt dự án).
3. **Quyết định sớm về nhà cung cấp AI:** chọn dùng "bộ não" AI của hãng nào — ảnh hưởng trực tiếp đến chi phí vận hành 120 triệu/năm (Mục 6). Bên em sẽ tư vấn phương án cụ thể để anh/chị chọn, không cần rành kỹ thuật.

---

## 6. Cam kết về kiểm soát và an toàn

- **Con người quyết định cuối cùng (Human-in-the-loop):** mọi đề xuất của AI đều qua cán bộ xem xét trước khi công bố/kết nối.
- **Minh bạch nguồn:** câu trả lời của AI kèm nguồn tham chiếu trong hệ thống, không bịa thông tin.
- **Phân quyền & lưu vết:** kiểm soát ai được dùng AI; toàn bộ hoạt động được ghi nhật ký (Audit Log).
- **Kiểm soát chi phí:** bảng điều khiển quản trị theo dõi chi phí vận hành theo thời gian thực, tránh phát sinh ngoài dự kiến.
- **Chỉ dùng dữ liệu đã kiểm duyệt & phân quyền:** AI không truy cập dữ liệu ngoài phạm vi được cấp.

---

## 7. Kết quả cuối cùng

Sau khi hoàn thành, anh/chị có một **Sàn Giao dịch Công nghệ thế hệ mới**:

- Người dùng **tự tra cứu bằng AI 24/7**, trả lời kèm nguồn tin cậy;
- Hồ sơ công nghệ được **AI hỗ trợ phân loại**, giảm tải nhân sự;
- Doanh nghiệp được **AI gợi ý đối tác phù hợp**, tăng tỷ lệ kết nối;
- **Bản đồ công nghệ trực quan** giúp lãnh đạo nắm toàn cảnh thị trường và khoảng trống cung–cầu;
- Ban quản lý có **công cụ giám sát toàn bộ hoạt động AI**;
- Và nếu chọn hướng song ngữ — một **cửa ngõ thu hút nhà đầu tư và đối tác công nghệ quốc tế** vào thị trường Việt Nam.

> Mọi kết quả AI đưa ra đều mang tính **gợi ý hỗ trợ** — con người vẫn là người quyết định cuối cùng.

---

*Đơn giá và nội dung chi tiết từng hạng mục sẽ được thống nhất cụ thể trong hợp đồng và phụ lục kỹ thuật kèm theo. Đơn giá nêu trên là dự kiến, có thể điều chỉnh sau khi khảo sát chi tiết hiện trạng dữ liệu và phạm vi triển khai thực tế.*
