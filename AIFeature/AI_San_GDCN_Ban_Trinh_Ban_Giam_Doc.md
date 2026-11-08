# ỨNG DỤNG TRÍ TUỆ NHÂN TẠO (AI)
# TRÊN SÀN GIAO DỊCH CÔNG NGHỆ

### Bản trình Ban Giám đốc

*Tài liệu tóm tắt để ra quyết định — viết bằng ngôn ngữ đời thường, không đi vào kỹ thuật.*

---

## 1. Nói gọn trong một câu

> Chúng ta đưa **một trợ lý AI** vào Sàn Giao dịch Công nghệ để **người dùng tự tra cứu, doanh nghiệp được gợi ý đối tác, hồ sơ được phân loại nhanh hơn, và lãnh đạo nhìn được toàn cảnh thị trường** — trong đó **AI chỉ gợi ý, con người vẫn quyết định cuối cùng.**

Tổng dự toán đề xuất: **900 triệu đồng** (tạm tính, chưa VAT), **chia nhỏ theo giai đoạn**, không chi một lần.

---

## 2. Vì sao nên làm

| Vấn đề hiện nay | Sau khi có AI |
|---|---|
| Người dùng không biết gõ từ khóa gì, gọi điện hỏi nhân viên | Hỏi bằng lời thường, AI trả lời 24/7 kèm nguồn |
| Hồ sơ công nghệ tồn đọng vì thiếu người đọc chuyên sâu | AI đọc trước, gợi ý phân loại, nhân viên chỉ duyệt |
| Cung – cầu khó gặp nhau, phải dò thủ công | AI gợi ý đối tác phù hợp, kèm lý do |
| Lãnh đạo phải tổng hợp báo cáo thủ công | Một trang bản đồ nhìn ra toàn thị trường |

---

## 3. Đề xuất gồm 6 phần

| # | Chức năng | Phục vụ ai | Kinh phí |
|---|-----------|-----------|---------:|
| 1 | Trợ lý AI trả lời tự động | Người dùng sàn | 200 tr |
| 2 | AI đọc & phân loại hồ sơ | Nhân viên nghiệp vụ | 140 tr |
| 3 | AI gợi ý kết nối bên bán – bên mua | Doanh nghiệp | 160 tr |
| 4 | Bản đồ công nghệ trực quan | Lãnh đạo & nhà đầu tư | 170 tr |
| 5 | Bảng điều khiển quản trị AI | Ban quản lý sàn | 110 tr |
| 6 | Chi phí vận hành AI năm đầu | Toàn hệ thống | 120 tr |
| | | **Tổng** | **900 tr** |

---

## 4. AI hoạt động thế nào — nguyên tắc cốt lõi

Điều quan trọng nhất Ban Giám đốc cần yên tâm: **AI không tự quyết**. Mọi việc AI làm đều dừng lại ở bước "gợi ý", con người mới là người bấm nút cuối cùng.

```mermaid
flowchart LR
    U["Người dùng<br/>hoặc nhân viên"] --> AI["AI tìm kiếm<br/>và đề xuất<br/>(luôn kèm nguồn)"]
    AI --> H{"Cán bộ<br/>xem xét"}
    H -->|"Đồng ý"| OK["Thực hiện / Công bố"]
    H -->|"Chưa ổn"| BACK["Chỉnh lại hoặc bỏ"]
```

> Nhờ vậy, dù AI có sai sót, **thiệt hại được chặn ngay tại bước con người duyệt.** Mọi thao tác đều được ghi lại để tra cứu khi cần.

---

## 5. Bốn tình huống thực tế

### Tình huống 1 — Doanh nghiệp Bình Dương tìm công nghệ *(dùng chức năng 1 + 3)*

Công ty cơ khí ở Bàu Bàng cần xử lý nước thải sơn nhưng không biết gọi tên công nghệ đó là gì.

```mermaid
flowchart LR
    A["Gõ câu hỏi thường:<br/>'cần xử lý nước thải sơn,<br/>tầm đầu tư ~2 tỷ'"] --> B["AI hiểu ý,<br/>dò kho công nghệ"]
    B --> C["Gợi ý các công nghệ phù hợp<br/>+ chuyên gia Đông Nam Bộ"]
    C --> D["Nhân viên sàn<br/>xem lại & kết nối"]
```
> **Nếu không có AI:** doanh nghiệp phải tự lọc hàng trăm hồ sơ hoặc gọi điện hỏi.

### Tình huống 2 — Viện nghiên cứu ở TP.HCM nộp hồ sơ *(dùng chức năng 2)*

Viện ở Quận 10 nộp hồ sơ 40 trang về cảm biến chất lượng không khí.

```mermaid
flowchart LR
    A["Nộp hồ sơ<br/>40 trang"] --> B["AI đọc<br/>trong vài phút"]
    B --> C["Gợi ý: lĩnh vực Môi trường – Cảm biến,<br/>mức sẵn sàng ~ thử nghiệm thực tế"]
    C --> D["Nhân viên xem lại<br/>& bấm duyệt"]
```
> **Giá trị:** rút ngắn khâu phân loại ban đầu — điểm nghẽn cố hữu vì thiếu nhân sự chuyên môn sâu.

### Tình huống 3 — Nhà đầu tư nước ngoài tìm đối tác Việt Nam *(dùng chức năng 3 + 4)*

Một quỹ đầu tư từ Singapore muốn tìm startup nông nghiệp công nghệ cao nhưng không rành thị trường Việt Nam.

```mermaid
flowchart LR
    A["Quỹ Singapore<br/>tìm startup AgriTech"] --> B["Xem Bản đồ công nghệ"]
    B --> C["Thấy vùng nào mạnh,<br/>AI gợi ý doanh nghiệp phù hợp"]
    C --> D["Quỹ tự đánh giá<br/>theo lý do đề xuất"]
```
> **Lưu ý quan trọng:** muốn phục vụ khách quốc tế thì cần **song ngữ Việt–Anh** — đây là điểm Ban Giám đốc cần quyết sớm (xem Phần 9).

### Tình huống 4 — Ban quản lý sàn kiểm soát AI *(dùng chức năng 5)*

Sau vài tháng vận hành, ban quản lý muốn biết AI đang hoạt động tốt hay tệ.

```mermaid
flowchart LR
    A["Mở bảng điều khiển"] --> B["Thấy: AI tốn bao nhiêu tiền,<br/>câu nào chưa trả lời được"]
    B --> C["Phát hiện thiếu dữ liệu<br/>về 'chính sách khởi nghiệp'"]
    C --> D["Bổ sung dữ liệu<br/>đúng chỗ"]
```
> **Giá trị:** ban quản lý không bị "mù" về hiệu quả AI, kiểm soát được cả chất lượng lẫn chi phí.

---

## 6. Sự thật về hiện trạng — nói thẳng để Ban Giám đốc yên tâm

Chúng tôi **không tô hồng**. Đây là hiện trạng đúng:

- ✅ **Đã có nền móng kỹ thuật ban đầu** trong hệ thống (công cụ tìm kiếm thông minh, so khớp cung–cầu, ghi nhật ký). Nghĩa là **không xây từ số 0**, tiết kiệm được thời gian và chi phí phần dựng nền.
- ⚠️ **Nhưng chưa được kiểm chứng bằng người dùng thật ở quy mô lớn.** Tính năng AI mới được bật gần đây, chưa có đủ số liệu vận hành để khẳng định độ chính xác.
- 👉 Vì vậy **giá trị của nền móng hiện có là giảm rủi ro khi xây dựng**, chứ chưa phải "đã chạy hoàn chỉnh".

> Chính vì điều này, chúng tôi đề xuất một bước **"Giai đoạn 0 — Chứng minh bằng số thật"** trước khi Ban Giám đốc rót phần ngân sách lớn.

---

## 7. Cách tiêu tiền an toàn — chia giai đoạn, có điểm dừng

Ban Giám đốc **không bị khóa vào toàn bộ 900 triệu ngay từ đầu.** Mỗi giai đoạn là một quyết định đầu tư riêng; sau mỗi giai đoạn có **"cổng quyết định"** — được quyền dừng hoặc đổi hướng.

```mermaid
flowchart LR
    P0["GIAI ĐOẠN 0<br/>Chứng minh bằng số thật<br/>(chi phí nhỏ)"]:::gate --> P1["Giai đoạn 1<br/>Trợ lý AI + quản trị"]
    P1 --> P2["Giai đoạn 2<br/>Kết nối cung–cầu"]
    P2 --> P3["Giai đoạn 3<br/>Đọc hồ sơ + Bản đồ"]
    P3 --> P4["Giai đoạn 4<br/>Hoàn thiện vận hành"]
    classDef gate fill:#fde68a,stroke:#b45309,stroke-width:2px;
```

**Tại mỗi cổng (◆), Ban Giám đốc chỉ trả tiền cho phần đã bàn giao đạt yêu cầu.** Phần chưa làm không phát sinh chi phí.

**Giai đoạn 0 làm gì:** bật hệ thống trên dữ liệu thật, đo xem AI trả lời đúng bao nhiêu, nhanh chậm ra sao, dữ liệu có sạch không, cần song ngữ tới mức nào — rồi **đưa ra con số thật** để Ban Giám đốc quyết đi tiếp hay không.

---

## 8. 900 triệu mua gì — và KHÔNG mua gì

Để tránh hiểu lầm "900 triệu là trọn gói mọi thứ", xin nói rõ:

| Nằm trong 900 triệu | Cần khảo sát / báo giá riêng |
|---|---|
| ✅ Trợ lý AI tiếng Việt, trả lời kèm nguồn | ⏳ Song ngữ Việt–Anh cho khách quốc tế |
| ✅ Gợi ý kết nối cung – cầu cơ bản | ⏳ Làm sạch dữ liệu quy mô lớn (nếu dữ liệu quá lộn xộn) |
| ✅ AI đọc & phân loại hồ sơ cơ bản | ⏳ Dịch toàn bộ nội dung/giao diện sang tiếng Anh |
| ✅ Bản đồ công nghệ & bảng quản trị cơ bản | ❌ AI **định giá tự động** / AI **đàm phán hợp đồng** (mức nâng cao, đầu tư riêng) |
| ✅ Vận hành 12 tháng đầu (theo hạn mức) | ⏳ Nếu dùng vượt hạn mức |

> **Định vị trung thực:** 900 triệu đưa sàn lên nhóm **"tra cứu thông minh + kết nối + bản đồ"** — đủ dẫn đầu trong nước. Những thứ nâng cao như AI tự định giá/đàm phán là **một tầm đầu tư khác**, cần bàn riêng.

---

## 9. Ba việc Ban Giám đốc cần quyết

1. **Có phục vụ khách quốc tế không?** Nếu có → chốt **song ngữ Việt–Anh ngay từ đầu** (rẻ hơn nhiều so với vá sau). Đây là khoản đầu tư mở kênh thu hút vốn ngoại.
2. **Đồng ý cho chuẩn hóa lại dữ liệu** (giá, địa chỉ) để AI chạy chính xác? Chỉ cần xác nhận chủ trương, phần kỹ thuật bên thực hiện lo.
3. **Chọn nhà cung cấp "bộ não" AI nào?** Ảnh hưởng chi phí vận hành hằng năm — bên thực hiện sẽ tư vấn phương án để Ban Giám đốc chọn.

---

## 10. An toàn & kiểm soát rủi ro

Ban Giám đốc thường lo AI làm lộ dữ liệu hoặc trả lời bậy. Các cam kết:

- **Chỉ dùng dữ liệu đã được phân quyền** — AI không "nhìn" được dữ liệu ngoài phạm vi người dùng được phép.
- **Không đưa dữ liệu của sàn đi huấn luyện mô hình bên ngoài.**
- **Mọi câu trả lời nghiệp vụ đều kèm nguồn** — không bịa.
- **Ghi nhật ký đầy đủ** (ai hỏi gì, AI đề xuất gì, ai duyệt) để truy trách nhiệm khi có sự cố.
- **Trách nhiệm rõ ràng:** lỗi kỹ thuật thuộc bên thực hiện; quyết định nghiệp vụ thuộc cán bộ phê duyệt — ghi rõ trong hợp đồng.
- **Nghiệm thu bằng chỉ số đo được** (AI trả lời đúng bao nhiêu %, nhanh chậm ra sao), không đạt thì chưa thanh toán.

---

## 11. Khuyến nghị

> **Nên phê duyệt chủ trương** triển khai AI cho Sàn Giao dịch Công nghệ theo lộ trình chia giai đoạn, **bắt đầu bằng Giai đoạn 0 chi phí nhỏ** để chứng minh bằng số liệu thật trước khi cam kết phần ngân sách lớn.

Cách làm này:
- **An toàn:** không chi một lần, có điểm dừng ở mỗi giai đoạn.
- **Minh bạch:** biết rõ 900 triệu mua gì, phần nào phát sinh.
- **Đáng tin:** quyết định dựa trên số thật của chính sàn, không dựa lời hứa.
- **Có tầm nhìn:** mở đường lên năng lực cao hơn và đón khách quốc tế khi sẵn sàng.

---

*Các con số chi tiết (chỉ tiêu nghiệm thu, chi phí song ngữ, chi phí chuẩn hóa dữ liệu) sẽ được xác định cụ thể sau Giai đoạn 0 và đưa vào hợp đồng cùng phụ lục kỹ thuật. Đơn giá nêu trên là dự kiến, có thể điều chỉnh sau khảo sát thực tế.*
