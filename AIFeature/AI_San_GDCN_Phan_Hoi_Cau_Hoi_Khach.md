# Phản hồi các câu hỏi của Lãnh đạo Sở / Ban quản lý sàn

**Tài liệu chuẩn bị cho buổi họp — trả lời thẳng, không trấn an**

> Chúng tôi ghi nhận toàn bộ các câu hỏi. Đây là những câu hỏi *đúng* mà một chủ đầu tư nghiêm túc phải hỏi. Dưới đây là trả lời trung thực: chỗ nào chứng minh được, chúng tôi đưa bằng chứng; chỗ nào chưa chứng minh được, chúng tôi nói rõ là chưa và đề xuất cách kiểm chứng.

---

## 1. "Nền móng AI là thật hay chỉ là code demo?" — Trả lời bằng bằng chứng

**Chứng minh được (đã kiểm tra trực tiếp trong mã nguồn):**

- Các dịch vụ AI đã **đăng ký và tích hợp vào luồng sản xuất**, không phải file rời: bộ đánh index chạy nền tự động (`ProductEmbeddingUpdaterService`), dịch vụ so khớp ngữ nghĩa (`AISupplierMatchingService`), và **ô tìm kiếm thật của người dùng đã được nối AI** (khi bật cờ, kết quả AI hiển thị ra giao diện). Tổng ~737 dòng mã dịch vụ có cấu trúc.
- Nghĩa là: phần "đấu dây" hạ tầng đã xong — đây là lợi thế thật, tiết kiệm thời gian thật.

- Hệ thống **đã vận hành thật trên môi trường sản xuất** với khóa API cấu hình riêng phía máy chủ (bản mã nguồn để trống khóa là quy ước bảo mật khi phát triển, không phải hệ thống chưa bật). Toàn bộ truy vấn tìm kiếm được ghi nhật ký (`AISearchLogs`) → **có sẵn dữ liệu thật để đo.**

**Điều cần bổ sung — và chúng tôi nói thẳng:**

- Cái còn thiếu **không phải là "hệ thống chưa chạy"**, mà là **báo cáo đo lường có hệ thống**: độ chính xác, thời gian phản hồi, tỷ lệ câu trả lời được — hiện đang nằm rải rác trong log sản xuất, chưa được tổng hợp thành bộ chỉ số baseline để anh/chị nhìn.
- Vì vậy câu "rủi ro kỹ thuật thấp" **có cơ sở thực tế (hệ thống đang chạy)**, và chúng tôi sẽ **chứng minh bằng số liệu rút từ log thật**, không chỉ bằng lời.

**Đề xuất:** **Phase 0 = "báo cáo baseline từ dữ liệu đang chạy"** (xem Mục 8) — trích xuất log sản xuất hiện có, tổng hợp thành bộ chỉ số (độ chính xác, thời gian phản hồi, tỷ lệ câu trả lời được, câu hỏi chưa đáp được) **trước khi** anh/chị cam kết phần ngân sách lớn. Anh/chị quyết dựa trên số thật của chính sàn mình, không phải lời hứa.

---

## 2. "So với các sàn khu vực, hệ thống này đứng ở đâu?" — Thang năng lực, không né tránh

Chúng tôi **không có dữ liệu cạnh tranh cập nhật theo thời gian thực** trong tài liệu này, và sẽ không bịa. Thay vào đó, đây là **thang 3 bậc năng lực AI** cho sàn giao dịch công nghệ để anh/chị định vị:

| Bậc | Năng lực | Dự toán 900 triệu đạt tới đâu |
|-----|----------|-------------------------------|
| **Bậc 1 — Tra cứu thông minh** | Chatbot RAG có nguồn, tìm kiếm ngôn ngữ tự nhiên | ✅ Đạt (Mục 1) |
| **Bậc 2 — Kết nối & phân tích** | Gợi ý cung–cầu có giải thích, phân loại hồ sơ, bản đồ công nghệ | ✅ Đạt (Mục 2, 3, 4) |
| **Bậc 3 — Tự động hóa nghiệp vụ** | AI **định giá công nghệ tự động**, AI **hỗ trợ đàm phán hợp đồng**, dự báo thị trường | ❌ **Ngoài phạm vi 900 triệu** |

**Nói thẳng:** dự toán này đưa sàn lên **vững Bậc 1–2** — đủ để dẫn đầu trong nước và đón khách quốc tế ở mức tra cứu/kết nối. Nhưng những thứ anh/chị nhắc (AI đàm phán, AI định giá tự động) là **Bậc 3** — khác hẳn về ngân sách, dữ liệu huấn luyện và rủi ro pháp lý. Muốn "đầu tàu Bậc 3" là một lộ trình đầu tư riêng, phải nói rõ ngay từ đầu chứ không gói trong 900 triệu.

**Đề xuất:** nếu anh/chị đồng ý, chúng tôi làm một **báo cáo benchmark riêng** (so với các sàn Đông Nam Á / Hàn Quốc) trong 1–2 tuần, để quyết định có nhắm Bậc 3 ngay hay đi Bậc 1–2 trước rồi nâng cấp.

---

## 3. "Song ngữ phải là yêu cầu từ đầu, không phải bản vá" — Đồng ý, và đây là sự thật kỹ thuật

Anh/chị **đúng về nguyên tắc**: vá song ngữ sau khi đã thiết kế thuần Việt là tốn kém và rủi ro. Nhưng có một sự thật kỹ thuật cần làm rõ để anh/chị quyết đúng:

- **Phần "đường ống" AI làm song ngữ từ đầu thì RẺ:** dùng mô hình embedding đa ngữ, một câu hỏi tiếng Anh **vẫn truy hồi được tài liệu tiếng Việt** mà không cần dịch toàn bộ kho dữ liệu. Nếu quyết ở Phase 0, chi phí thiết kế tăng không đáng kể.
- **Phần ĐẮT là nội dung, không phải AI:** chi phí thật nằm ở (a) **dịch giao diện + hiển thị bản đồ/kết quả song ngữ**, và (b) chất lượng bản dịch nội dung công nghệ. Đây mới là khoản phát sinh cần báo giá.

**Trả lời thẳng cho câu hỏi "thay đổi bao nhiêu nếu yêu cầu song ngữ ngay từ Phase 0":**
- Kiến trúc: **thay đổi nhỏ nếu quyết bây giờ**, thay đổi lớn nếu để sau — nên chúng tôi hoàn toàn ủng hộ chốt ngay.
- Chi phí: khoản phát sinh chủ yếu ở lớp giao diện + dịch nội dung cho Mục 1, 3, 4. Chúng tôi sẽ đưa **con số cụ thể trong bản dự toán điều chỉnh** (không để anh/chị phát hiện sau khi ký).

> Cam kết: chúng tôi ghi "song ngữ Việt–Anh" thành **yêu cầu bắt buộc từ Phase 0** trong hợp đồng nếu đây là mục tiêu, không xếp vào add-on.

---

## 4. "Chuẩn hóa dữ liệu — ai làm, bao lâu, tính vào 900 triệu hay chi phí ẩn?"

Anh/chị đúng: đây **không phải chi tiết nhỏ**, mà là **điều kiện sống còn** cho Mục 3 và Mục 4 (tổng 330 triệu). Chúng tôi nhận trách nhiệm đã để nó "nhẹ" trong bản trước. Làm rõ:

| Câu hỏi | Trả lời |
|---------|---------|
| **Ai làm?** | Bên thi công thực hiện phần kỹ thuật (tách tỉnh từ địa chỉ, chuẩn hóa trường giá về dạng số). Phía sàn xác nhận quy tắc nghiệp vụ và các trường hợp ngoại lệ. |
| **Bao lâu?** | Là một hạng mục có thời lượng riêng trong Phase 0, ước lượng cụ thể sau khi khảo sát mẫu dữ liệu thật (xác định % dữ liệu bẩn). |
| **Tính vào 900 triệu?** | **Phải tách thành một dòng chi phí minh bạch.** Nếu khối lượng dữ liệu bẩn lớn, đây là chi phí thật cần bổ sung — chúng tôi sẽ báo trước bằng kết quả khảo sát, **không phải chi phí ẩn phát hiện lúc nghiệm thu.** |

> **Cam kết chống rủi ro "nghiệm thu mới biết":** Phase 0 có một mốc **"Báo cáo hiện trạng & chất lượng dữ liệu"** — đo tỷ lệ dữ liệu đạt chuẩn cho Mục 3, 4. Nếu chưa đạt ngưỡng, hai mục này **không khởi công** cho tới khi làm sạch xong. Anh/chị thấy rủi ro *trước*, không phải *sau*.

---

## 5. "Human-in-the-loop nghe hay — ai chịu trách nhiệm khi AI sai?"

Câu hỏi đúng và tài liệu trước thiếu. Trả lời:

- **Về nguyên tắc pháp lý:** AI chỉ đưa **đề xuất tham khảo**; quyết định là hành vi của cán bộ có thẩm quyền. Do đó **trách nhiệm quyết định thuộc về người phê duyệt**, giống mọi quy trình nghiệp vụ khác. Nhưng điều đó **không miễn trừ** bên thi công.
- **Chống "bấm duyệt cho có" (rubber-stamp):** hệ thống sẽ có cơ chế buộc trách nhiệm thực chất, không chỉ một nút bấm:
  - Với đề xuất **rủi ro cao** (kết nối đối tác, công bố), yêu cầu cán bộ **ghi lý do chấp thuận**, không cho duyệt trắng.
  - **Lưu vết đầy đủ (Audit Log):** ai duyệt, lúc nào, đề xuất gốc của AI là gì — truy vết được khi có sự cố.
  - Bảng quản trị (Mục 5) **thống kê tỷ lệ duyệt tức thì bất thường** để phát hiện rubber-stamp.
- **Phân định trách nhiệm bên thi công vs phía sàn:** đưa vào hợp đồng dưới dạng **ma trận RACI** — lỗi do mô hình/thi công (sai kỹ thuật, vi phạm SLA) thuộc bên thi công; lỗi do quyết định nghiệp vụ sau khi đã có đủ thông tin thuộc phía vận hành. Ranh giới này viết rõ trước khi ký.

---

## 6. "5 lần nghiệm thu là quá thưa — tôi muốn KPI đo được"

Đồng ý. Thay mô hình "xem rồi duyệt cảm tính" bằng **nghiệm thu theo phase nhỏ, gắn KPI**. Đề xuất bộ KPI mẫu (chốt con số cuối cùng cùng anh/chị):

| Chức năng | KPI mẫu | Ngưỡng đề xuất |
|-----------|---------|----------------|
| Chatbot (Mục 1) | Tỷ lệ trả lời đúng/hữu ích (chấm trên bộ câu hỏi thật) | ≥ 80% |
| Chatbot (Mục 1) | Thời gian phản hồi trung bình | < 3 giây |
| Chatbot (Mục 1) | Tỷ lệ chuyển đúng cho nhân viên khi vượt phạm vi | ≥ 90% |
| Phân loại hồ sơ (Mục 2) | Độ chính xác gợi ý lĩnh vực (so cán bộ) | ≥ 75% |
| Kết nối cung–cầu (Mục 3) | Tỷ lệ đề xuất được cán bộ chấp thuận | ≥ 60% |
| Bản đồ (Mục 4) | Dữ liệu địa bàn được chuẩn hóa đúng | ≥ 90% |

> Mỗi phase chỉ được nghiệm thu khi **đạt KPI đã cam kết**. KPI không đạt → không thanh toán mốc đó cho tới khi khắc phục. Đây là điều khoản bảo vệ anh/chị.

---

## 7. "Không có phương án nếu tôi đổi ý giữa chừng"

Đúng, cần điều khoản dừng theo phase. Đề xuất:

- **Cấu trúc thanh toán theo phase**, mỗi phase là một sản phẩm bàn giao độc lập, dùng được kể cả khi dừng.
- **Điểm dừng có kiểm soát (exit gate) sau mỗi phase:** anh/chị có quyền **dừng hoặc đổi hướng**. Đã trả cho phần *đã nghiệm thu đạt KPI*; phần chưa khởi công **không phát sinh chi phí**.
- Phần dở dang của phase đang chạy: quyết toán theo khối lượng thực tế đã hoàn thành, có biên bản.

> Triết lý: anh/chị **không bị khóa vào toàn bộ 900 triệu ngay từ đầu.** Mỗi phase là một quyết định đầu tư riêng, dựa trên kết quả phase trước.

---

## 8. Cấu trúc thương mại đề xuất lại (giải quyết cùng lúc các lo ngại trên)

```
Phase 0 — CỔNG CHỨNG MINH (chi phí nhỏ, quyết định lớn)
  • Trích xuất log sản xuất đang chạy → tổng hợp baseline độ chính xác/tốc độ/tỷ lệ trả lời được
  • Báo cáo hiện trạng & chất lượng dữ liệu (giá, địa bàn) — tách chi phí chuẩn hóa minh bạch
  • Chốt: song ngữ hay không → khóa kiến trúc từ đầu
  • Báo cáo benchmark khu vực (tùy chọn) → định vị Bậc 1-2 hay nhắm Bậc 3
  → HẾT PHASE 0: anh/chị có bằng chứng + con số thật để quyết có đi tiếp không
      ┌─────────────── exit gate ───────────────┐
Phase 1  Chatbot + quản trị lõi   → nghiệm thu theo KPI
      ┌─────────────── exit gate ───────────────┐
Phase 2  Kết nối cung–cầu          → nghiệm thu theo KPI
      ┌─────────────── exit gate ───────────────┐
Phase 3  Phân loại hồ sơ + bản đồ  → nghiệm thu theo KPI
      ┌─────────────── exit gate ───────────────┐
Phase 4  Hoàn thiện quản trị + vận hành
```

Mỗi "exit gate" = một điểm anh/chị được dừng/đổi hướng, gắn KPI và thanh toán riêng.

---

## 9. Trả lời thẳng 3 câu hỏi trong buổi họp

**1. So với các sàn Đông Nam Á, hệ thống này đứng ở đâu sau khi hoàn thành?**
> Vững **Bậc 1–2** (tra cứu thông minh + kết nối/phân tích/bản đồ) — đủ dẫn đầu trong nước và đón khách quốc tế ở tầng kết nối. **Chưa** chạm Bậc 3 (AI định giá/đàm phán tự động) — đó là lộ trình đầu tư riêng. Chúng tôi sẵn sàng làm báo cáo benchmark chi tiết để anh/chị định vị chính xác trước khi quyết.

**2. Nếu yêu cầu song ngữ + chuẩn hóa dữ liệu ngay từ đầu, tổng chi phí và thời gian thực tế là bao nhiêu?**
> Không còn là "900 triệu, 4–5 tháng" cố định. Con số thật phụ thuộc hai biến mà **Phase 0 sẽ đo cụ thể**: (a) khối lượng dữ liệu cần chuẩn hóa, (b) phạm vi song ngữ (chỉ AI hiểu tiếng Anh, hay dịch cả nội dung + giao diện). Chúng tôi cam kết đưa **bản dự toán điều chỉnh có con số** sau Phase 0 — trước khi anh/chị cam kết phần lớn ngân sách. Không để anh/chị phát hiện phát sinh sau khi ký.

**3. KPI đo hiệu quả AI là gì, ai chịu trách nhiệm nếu không đạt?**
> Bộ KPI ở Mục 6 (độ chính xác ≥ 80%, phản hồi < 3 giây, v.v.), chốt con số cùng anh/chị và ghi vào hợp đồng. **Không đạt KPI = không thanh toán mốc đó** cho tới khi khắc phục. Trách nhiệm kỹ thuật (SLA, độ chính xác mô hình) thuộc bên thi công theo ma trận RACI; trách nhiệm quyết định nghiệp vụ thuộc người phê duyệt — ranh giới viết rõ trong hợp đồng.

---

*Tài liệu này nhằm minh bạch hóa rủi ro và cam kết trước khi ký. Các con số KPI, chi phí chuẩn hóa dữ liệu và phạm vi song ngữ sẽ được lượng hóa cụ thể sau Phase 0 và đưa vào phụ lục hợp đồng.*
