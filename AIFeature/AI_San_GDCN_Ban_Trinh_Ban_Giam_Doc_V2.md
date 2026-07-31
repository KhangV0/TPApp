# TỜ TRÌNH TÓM TẮT
# Chủ trương triển khai AI cho Sàn Giao dịch Công nghệ Techport

**Kính gửi:** Ban Giám đốc  
**Mục đích:** Xin chủ trương triển khai gói ứng dụng AI theo phạm vi tổng thể, có bước khảo sát - thiết kế chi tiết ban đầu và nghiệm thu theo mốc để kiểm soát rủi ro.  
**Tổng dự toán cơ sở:** 900 triệu đồng, chưa VAT, triển khai theo một gói nhưng chia mốc bàn giao và nghiệm thu bằng KPI.

---

## 1. Kiến nghị quyết định

Đề xuất Ban Giám đốc **phê duyệt chủ trương triển khai gói ứng dụng AI cho Sàn Giao dịch Công nghệ** với tổng dự toán cơ sở **900 triệu đồng, chưa VAT**.

Để phù hợp cách triển khai dự án/gói thầu, đề xuất không tách thành nhiều hợp đồng nhỏ, mà tổ chức thành **một gói triển khai tổng thể** có các mốc kiểm soát bên trong:

1. **Mốc 1 - Khảo sát, thiết kế chi tiết và kiểm chứng dữ liệu:** rà soát nền kỹ thuật hiện có, chất lượng dữ liệu, độ chính xác ban đầu, tốc độ phản hồi, nhu cầu song ngữ và rủi ro vận hành.
2. **Mốc 2 - Xác nhận phạm vi và tiêu chí nghiệm thu:** chốt bộ KPI, kịch bản kiểm thử, phạm vi dữ liệu được dùng cho AI, các phần nằm trong gói và các phần cần phát sinh nếu có.
3. **Mốc 3 trở đi - Triển khai, nghiệm thu từng phân hệ:** chatbot, phân tích hồ sơ, matching cung - cầu, bản đồ công nghệ, dashboard quản trị và vận hành.

**Thông điệp chính:** Techport đã có nền kỹ thuật AI ban đầu, nhưng cần một mốc khảo sát - thiết kế chi tiết trong gói để đo bằng dữ liệu thật, khóa phạm vi và giảm rủi ro khi triển khai toàn bộ.

---

## 2. Mục tiêu của dự án

Dự án hướng tới việc biến AI thành một lớp hỗ trợ vận hành trên Sàn Giao dịch Công nghệ, giúp khai thác tốt hơn dữ liệu sẵn có và giảm tải cho cán bộ nghiệp vụ.

Các mục tiêu chính:

1. **Nâng chất lượng tra cứu cho người dùng:** cho phép doanh nghiệp, viện/trường, chuyên gia và nhà đầu tư tìm kiếm công nghệ bằng ngôn ngữ tự nhiên, không phụ thuộc hoàn toàn vào từ khóa chuyên môn.
2. **Tăng hiệu quả kết nối cung - cầu:** dùng AI để gợi ý công nghệ, thiết bị, nhà cung ứng, chuyên gia hoặc đối tác phù hợp với từng nhu cầu cụ thể.
3. **Giảm tải xử lý hồ sơ:** AI đọc trước hồ sơ công nghệ, trích xuất thông tin, gợi ý phân loại, TRL, SHTT và tiềm năng thương mại hóa để cán bộ kiểm tra nhanh hơn.
4. **Tạo công cụ điều hành cho lãnh đạo:** xây dựng bản đồ công nghệ và dashboard để nhìn được xu hướng, lĩnh vực mạnh/yếu, địa bàn, khoảng trống cung - cầu và hiệu quả vận hành AI.
5. **Kiểm soát rủi ro khi dùng AI:** mọi kết quả AI chỉ là gợi ý, có nguồn tham chiếu, có phân quyền, có log và có cán bộ phê duyệt ở các nghiệp vụ quan trọng.

Mục tiêu của dự án **không phải thay thế con người**, mà là tăng năng lực phục vụ, phân tích và ra quyết định cho sàn.

---

## 3. Bức tranh tổng thể

AI được đề xuất như một lớp năng lực dùng chung đặt trên dữ liệu hiện có của Techport. Lớp này phục vụ đồng thời 4 nhóm đối tượng: người dùng bên ngoài, doanh nghiệp/nhà đầu tư, cán bộ nghiệp vụ và Ban Giám đốc.

```mermaid
flowchart LR
    D["Dữ liệu Techport<br/>công nghệ, thiết bị, nhà cung ứng,<br/>chuyên gia, hồ sơ, chính sách, log"] --> AI["Lớp AI dùng chung<br/>tra cứu, phân tích, matching,<br/>tóm tắt, gợi ý, giám sát"]
    AI --> U["Người dùng sàn<br/>hỏi đáp, tra cứu 24/7"]
    AI --> B["Doanh nghiệp / nhà đầu tư<br/>gợi ý đối tác, công nghệ phù hợp"]
    AI --> O["Cán bộ nghiệp vụ<br/>đọc hồ sơ nhanh, kiểm tra, phê duyệt"]
    AI --> M["Ban Giám đốc<br/>bản đồ công nghệ, dashboard, KPI"]
```

Nguyên tắc vận hành:

- Dữ liệu là tài sản của sàn; AI chỉ được dùng dữ liệu trong phạm vi được phép.
- AI trả lời/gợi ý dựa trên nguồn trong hệ thống, không tự ý tạo dữ liệu mới.
- Các quyết định có ảnh hưởng nghiệp vụ vẫn do cán bộ có thẩm quyền phê duyệt.
- Ban quản lý có dashboard để theo dõi chất lượng, chi phí, câu hỏi chưa đáp được và hiệu quả sử dụng.

Nói ngắn gọn, dự án không chỉ là “lắp một chatbot”, mà là xây một **hạ tầng AI hỗ trợ vận hành sàn**: từ tra cứu, xử lý hồ sơ, kết nối cung - cầu đến điều hành và giám sát.

---

## 4. Vì sao Techport nên làm AI lúc này

Sàn Giao dịch Công nghệ hiện có nhiều dữ liệu và nghiệp vụ phù hợp để AI hỗ trợ: công nghệ, thiết bị, nhà cung ứng, chuyên gia, hồ sơ, nhu cầu doanh nghiệp, bài viết/chính sách. Tuy nhiên, giá trị dữ liệu chưa được khai thác hết vì người dùng vẫn phải tìm kiếm thủ công, cán bộ phải đọc - phân loại nhiều, còn lãnh đạo cần báo cáo tổng hợp từ nhiều nguồn.

AI có thể tạo giá trị ở 4 điểm:

| Nhu cầu hiện nay | Giá trị khi có AI |
|---|---|
| Người dùng khó tìm đúng công nghệ vì không biết từ khóa chuyên môn | Hỏi bằng ngôn ngữ tự nhiên, AI gợi ý kết quả phù hợp và kèm nguồn |
| Hồ sơ công nghệ cần nhiều thời gian đọc, phân loại, đánh giá sơ bộ | AI đọc trước, gợi ý lĩnh vực, TRL, SHTT, khả năng thương mại hóa để cán bộ duyệt |
| Kết nối cung - cầu phụ thuộc nhiều vào dò tìm thủ công | AI đề xuất nhà cung ứng, công nghệ, chuyên gia hoặc đối tác phù hợp, có lý do |
| Lãnh đạo cần nhìn tổng quan thị trường, ngành, vùng, khoảng trống cung - cầu | Bản đồ công nghệ và dashboard giúp ra quyết định nhanh hơn |

AI không thay thế cán bộ. AI chỉ hỗ trợ tra cứu, gợi ý và tổng hợp; quyết định cuối cùng vẫn thuộc người có thẩm quyền.

---

## 5. Minh họa tình huống thực tế

Để Ban Giám đốc dễ hình dung giá trị thực tế, dưới đây là bốn tình huống tiêu biểu trong bối cảnh vận hành sàn.

### Tình huống 1 - Doanh nghiệp tìm công nghệ

Một doanh nghiệp cơ khí ở Bình Dương cần công nghệ xử lý nước thải sơn tĩnh điện, nhưng không biết gọi đúng tên công nghệ trong hệ thống. Thay vì tự lọc nhiều hồ sơ, doanh nghiệp có thể hỏi bằng ngôn ngữ tự nhiên: “cần xử lý nước thải sơn, tầm đầu tư khoảng 2 tỷ”. AI hiểu nhu cầu, dò kho dữ liệu công nghệ, gợi ý công nghệ phù hợp và đề xuất thêm chuyên gia/khu vực liên quan để cán bộ sàn xem xét kết nối.

### Tình huống 2 - Cán bộ xử lý hồ sơ công nghệ

Một viện nghiên cứu nộp hồ sơ 40 trang về cảm biến đo chất lượng không khí. AI đọc trước hồ sơ, trích xuất thông tin chính, gợi ý lĩnh vực “Môi trường - Cảm biến”, mức sẵn sàng công nghệ và các điểm cần kiểm tra. Cán bộ không phải đọc từ đầu toàn bộ hồ sơ, mà chuyển sang vai trò kiểm tra, hiệu chỉnh và phê duyệt.

### Tình huống 3 - Nhà đầu tư nước ngoài tìm đối tác Việt Nam

Một quỹ đầu tư từ Singapore muốn tìm startup AgriTech tại Việt Nam nhưng không nắm rõ thị trường. Bản đồ công nghệ giúp họ nhìn nhanh vùng/lĩnh vực có thế mạnh; AI gợi ý doanh nghiệp hoặc công nghệ phù hợp với tiêu chí đầu tư, kèm lý do đề xuất. Nếu Techport muốn phục vụ nhóm này tốt, cần xác định song ngữ Việt - Anh ngay từ đầu.

### Tình huống 4 - Ban quản lý kiểm soát hiệu quả AI

Sau vài tháng vận hành, Ban quản lý mở dashboard để xem AI đang tốn bao nhiêu chi phí, câu hỏi nào chưa trả lời được, lĩnh vực nào người dùng hỏi nhiều. Nếu phát hiện nhiều câu hỏi về “chính sách hỗ trợ khởi nghiệp” nhưng dữ liệu còn thiếu, sàn biết chính xác cần bổ sung tri thức ở đâu.

---

## 6. Hiệu quả kỳ vọng

Dự án hướng tới các kết quả có thể quan sát và đo lường sau khi đưa vào vận hành ổn định. Các chỉ tiêu cụ thể sẽ được chốt sau mốc khảo sát - thiết kế chi tiết.

| Nhóm giá trị | Kỳ vọng thay đổi |
|---|---|
| Trải nghiệm người dùng | Tra cứu 24/7 bằng ngôn ngữ tự nhiên; giảm phụ thuộc vào việc gọi/hỏi cán bộ |
| Năng suất nghiệp vụ | Rút ngắn thời gian phân loại hồ sơ ban đầu; cán bộ chuyển từ “đọc từ đầu” sang “kiểm tra và duyệt” |
| Hiệu quả kết nối | Tăng tỷ lệ ghép nối cung - cầu nhờ gợi ý có lý do, giảm dò tìm thủ công |
| Năng lực điều hành | Lãnh đạo có bản đồ công nghệ và dashboard để nắm toàn cảnh thị trường, khoảng trống cung - cầu |
| Kiểm soát và minh bạch | Hoạt động AI được ghi vết, đo chất lượng và theo dõi chi phí theo thời gian thực |
| Vị thế | Đưa Techport từ Mức 1 lên Mức 2 - 3, sẵn sàng đón khách quốc tế khi triển khai song ngữ |

---

## 7. Tham chiếu các sàn tương tự

Để Ban Giám đốc dễ hình dung, có thể đối chiếu Techport với một số mô hình sàn/marketplace công nghệ trong nước, khu vực và quốc tế. Đây là tham chiếu định vị, **không phải báo cáo benchmark chính thức**.

| Phạm vi | Ví dụ tham chiếu | Điểm nổi bật | Hàm ý cho Techport |
|---|---|---|---|
| Việt Nam | Sàn giao dịch KH&CN Việt Nam - Techmart Vietnam | Mô hình sàn quốc gia kết nối nghiên cứu, sản xuất và thị trường; dữ liệu pha đầu gồm công nghệ chào bán, nhu cầu tìm mua, chuyên gia tư vấn/môi giới | Techport cần nâng chất lượng tra cứu, matching và quản trị dữ liệu để không chỉ là nơi đăng danh mục, mà là nơi hỗ trợ kết nối thực chất |
| Đông Nam Á | IPI Singapore Innovation Marketplace | Có Tech Offers, Tech Needs, Tech Experts, Sustainability Hub, Innovation Challenges và các chương trình đồng đổi mới quốc tế | Techport nên học cấu trúc “cung - cầu - chuyên gia - thách thức đổi mới”, không chỉ dừng ở danh sách công nghệ |
| Đông Nam Á | ASEAN IP Marketplaces: MyIPO IPR Marketplace, Thailand IP Mart, Singapore IPI, Philippines IP Depot | Các nền tảng IP/technology marketplace cho mua, bán, cấp phép IP và tìm đối tác đổi mới | Nếu muốn mở quốc tế, Techport cần song ngữ, chuẩn dữ liệu IP/công nghệ và quy trình tiếp nhận nhu cầu rõ ràng |
| Châu Á | Korea Smart Tech-Bridge | Nền tảng giao dịch công nghệ theo nhu cầu, kết nối công nghệ của viện/trường/doanh nghiệp với nhu cầu SME; nhấn mạnh AI, matching, dữ liệu công nghệ, IP và hỗ trợ tài chính theo từng bước thương mại hóa | Đây là mô hình tham chiếu cao hơn: không chỉ niêm yết công nghệ, mà hỗ trợ toàn quy trình từ tìm kiếm, matching đến thương mại hóa |
| Thế giới | Innoget, yet2 | Mạng lưới open innovation/technology scouting toàn cầu, kết nối nhu cầu công nghệ, chuyên gia, startup, viện nghiên cứu và doanh nghiệp lớn | Ở mức quốc tế, giá trị không chỉ là phần mềm, mà là dữ liệu, mạng lưới chuyên gia, quy trình tư vấn và năng lực scouting |

### Định vị đề xuất cho Techport

Từ các mô hình trên, có thể chia năng lực sàn giao dịch công nghệ thành 4 mức:

| Mức | Mô tả năng lực | Techport nên đạt trong gói này? |
|---|---|---|
| Mức 1 - Danh mục số | Đăng công nghệ, thiết bị, nhà cung ứng, chuyên gia; tìm kiếm cơ bản | Techport hiện đã có nền |
| Mức 2 - Tra cứu thông minh | Người dùng hỏi bằng ngôn ngữ tự nhiên, AI tìm kết quả phù hợp và kèm nguồn | Nên đạt |
| Mức 3 - Matching và điều hành | AI gợi ý cung - cầu, phân tích hồ sơ, bản đồ công nghệ, dashboard quản trị | Nên đạt ở mức cơ bản trong gói 900 triệu |
| Mức 4 - Thương mại hóa nâng cao | Định giá công nghệ, hỗ trợ đàm phán, dự báo thị trường, scouting quốc tế, tài chính hóa giao dịch | Chưa nên đưa vào gói 900 triệu; cần lộ trình riêng |

Như vậy, gói AI lần này nên được định vị là đưa Techport từ **Mức 1 lên Mức 2 - 3**, tức từ sàn dữ liệu/danh mục sang sàn có khả năng tra cứu thông minh, hỗ trợ matching và điều hành. Không nên cam kết đạt Mức 4 trong cùng phạm vi.

Nguồn tham chiếu công khai:

- Sàn giao dịch KH&CN Việt Nam - Techmart Vietnam: https://baochinhphu.vn/ra-mat-san-giao-dich-khoa-hoc-va-cong-nghe-viet-nam-10225070110052645.htm
- IPI Singapore Innovation Marketplace: https://innovation-challenge.sg/innovation-marketplace
- ASEAN IP Marketplaces: https://www.aseanip.org/resources/asean-ip-marketplaces
- Korea Smart Tech-Bridge: https://tb.kibo.or.kr/ktbseng/overview/smart-tech-bridge/overviewOfSTB.do
- Innoget: https://www.innoget.com/
- yet2: https://www.yet2.com/about/

---

## 8. Phạm vi đầu tư cơ sở

Dự toán cơ sở gồm 6 nhóm chức năng:

| # | Hạng mục | Mục tiêu | Dự toán |
|---|---|---|---:|
| 1 | Trợ lý AI & Chatbot tra cứu | Người dùng hỏi đáp, tra cứu thông minh, câu trả lời kèm nguồn | 200 triệu |
| 2 | AI phân tích hồ sơ công nghệ | Trích xuất, phân loại, gợi ý TRL/SHTT/tiềm năng thương mại hóa | 140 triệu |
| 3 | AI kết nối cung - cầu | Gợi ý công nghệ, nhà cung ứng, chuyên gia, đối tác phù hợp | 160 triệu |
| 4 | Bản đồ công nghệ | Trực quan hóa theo lĩnh vực, địa bàn, TRL, xu hướng, khoảng trống | 170 triệu |
| 5 | Quản trị và giám sát AI | Dashboard, audit log, phân quyền, đánh giá chất lượng, theo dõi chi phí | 110 triệu |
| 6 | Vận hành AI năm đầu | LLM, embedding, vector DB, cập nhật tri thức, hỗ trợ kỹ thuật | 120 triệu |
| | | **Tổng dự toán cơ sở** | **900 triệu** |

**Lưu ý:** 900 triệu là dự toán cho một gói năng lực AI ở mức tra cứu thông minh, kết nối, phân tích và bản đồ. Các năng lực nâng cao như AI định giá công nghệ tự động, AI đàm phán hợp đồng hoặc dự báo thị trường không nằm trong phạm vi gói này. Chi tiết phần nằm trong/ngoài dự toán được nêu tại Mục 13.

---

## 9. Hiện trạng và nguyên tắc triển khai

Techport đã có một số nền móng kỹ thuật ban đầu liên quan đến AI như embedding, matching, log và nhánh giao diện tìm kiếm AI. Điều này giúp giảm rủi ro so với xây dựng từ đầu.

Tuy nhiên, chưa nên coi đây là hệ thống AI đã được kiểm chứng vận hành ở quy mô lớn. Hiện vẫn cần đo lại bằng dữ liệu thật:

- AI trả lời đúng/hữu ích ở mức nào;
- tốc độ phản hồi thực tế;
- tỷ lệ câu hỏi không trả lời được;
- dữ liệu giá, địa chỉ, lĩnh vực, hồ sơ đã đủ sạch chưa;
- chi phí vận hành theo lưu lượng thật;
- phạm vi song ngữ cần đến đâu.

Vì vậy, đề xuất triển khai theo nguyên tắc:

1. **Khảo sát - thiết kế chi tiết trước khi phát triển đại trà:** dùng mốc đầu tiên của gói để kiểm chứng số liệu và khóa phạm vi.
2. **Một gói, nhiều mốc bàn giao:** phù hợp cơ chế ký gói nhưng vẫn kiểm soát được tiến độ, chất lượng và thanh toán.
3. **Nghiệm thu bằng KPI:** không nghiệm thu theo cảm tính.
4. **Con người quyết định cuối cùng:** AI chỉ gợi ý, cán bộ phê duyệt.
5. **Minh bạch phạm vi:** nói rõ phần nằm trong 900 triệu và phần cần báo giá riêng.

---

## 10. Lộ trình triển khai trong một gói

### Mốc 1 - Khảo sát, thiết kế chi tiết và kiểm chứng dữ liệu

**Mục tiêu:** xác nhận tính khả thi, khóa phạm vi kỹ thuật và thống nhất tiêu chí nghiệm thu trước khi phát triển đại trà.

**Đầu ra:**

- báo cáo hiện trạng nền kỹ thuật AI hiện có;
- báo cáo chất lượng dữ liệu: công nghệ, nhà cung ứng, chuyên gia, giá, địa chỉ, hồ sơ;
- bộ câu hỏi kiểm thử lấy từ tình huống thật;
- baseline về độ chính xác, tốc độ, tỷ lệ có nguồn, tỷ lệ không trả lời được;
- đề xuất KPI nghiệm thu chính thức;
- quyết định phạm vi song ngữ;
- danh mục phần nằm trong gói và phần ngoài phạm vi nếu có phát sinh do dữ liệu hoặc song ngữ.

**Điều kiện chuyển mốc:** chỉ chuyển sang phát triển đại trà khi biên bản khảo sát, thiết kế chi tiết, dữ liệu đầu vào và KPI nghiệm thu được xác nhận.

### Mốc 2 - Trợ lý AI và quản trị lõi

Triển khai chatbot/RAG tiếng Việt có nguồn tham chiếu, phân quyền, log và dashboard quản trị cơ bản.

### Mốc 3 - Kết nối cung - cầu

Triển khai gợi ý công nghệ, nhà cung ứng, chuyên gia hoặc đối tác phù hợp với nhu cầu doanh nghiệp, có giải thích lý do.

### Mốc 4 - Phân tích hồ sơ và bản đồ công nghệ

Triển khai AI đọc hồ sơ, gợi ý phân loại, TRL/SHTT và bản đồ công nghệ theo lĩnh vực, địa bàn, xu hướng.

### Mốc 5 - Hoàn thiện vận hành và bàn giao

Hoàn thiện dashboard, quy trình cập nhật tri thức, báo cáo chi phí, tài liệu bàn giao, đào tạo và SLA vận hành.

---

## 11. Tiến độ dự kiến và phương án thanh toán

Thời lượng dưới đây là dự kiến, sẽ được chuẩn hóa sau mốc khảo sát - thiết kế chi tiết. Tổng thời gian phát triển dự kiến khoảng **60 ngày**, sau đó chuyển sang giai đoạn vận hành 12 tháng kể từ khi đưa vào sử dụng.

| Mốc | Nội dung chính | Thời lượng dự kiến |
|---|---|---:|
| Mốc 1 | Khảo sát, thiết kế chi tiết, kiểm chứng dữ liệu, chốt KPI | 7 ngày |
| Mốc 2 | Trợ lý AI và quản trị lõi | 15 ngày |
| Mốc 3 | Kết nối cung - cầu | 12 ngày |
| Mốc 4 | Phân tích hồ sơ và bản đồ công nghệ | 18 ngày |
| Mốc 5 | Hoàn thiện, đào tạo, bàn giao | 8 ngày |
| Vận hành | Hỗ trợ vận hành năm đầu | 12 tháng |

Tổng thời gian phát triển dự kiến khoảng **60 ngày**, chưa bao gồm thời gian vận hành 12 tháng đầu.

Các mốc trên dùng để quản lý tiến độ và nghiệm thu kỹ thuật. Về thanh toán, đề xuất áp dụng phương án **50/50** để đơn giản hồ sơ hợp đồng và phù hợp cách thanh toán theo tạm ứng - nghiệm thu hoàn thành.

### Phương án thanh toán 50/50

| Đợt | Điều kiện thanh toán | Tỷ lệ |
|---|---|---:|
| Đợt 1 | Sau khi ký hợp đồng/tạm ứng theo quy định và phê duyệt kế hoạch triển khai | 50% |
| Đợt 2 | Sau nghiệm thu hoàn thành toàn bộ gói, đào tạo, bàn giao và đưa vào vận hành | 50% |

Các mốc kỹ thuật vẫn cần được nghiệm thu nội bộ trước khi chuyển bước. Đợt thanh toán cuối chỉ thực hiện khi hoàn thành toàn bộ sản phẩm, có biên bản nghiệm thu, tài liệu bàn giao và kế hoạch vận hành năm đầu.

---

## 12. KPI nghiệm thu dự kiến

KPI chính thức sẽ được chốt sau mốc khảo sát - thiết kế chi tiết. Bộ KPI dự kiến:

| Nhóm | KPI | Ngưỡng tham khảo |
|---|---|---:|
| Chatbot | Tỷ lệ trả lời đúng/hữu ích trên bộ câu hỏi thật | >= 80% |
| Chatbot | Tỷ lệ câu trả lời có nguồn tham chiếu hợp lệ | >= 90% |
| Chatbot | Tỷ lệ chuyển cán bộ đúng khi thiếu dữ liệu/vượt phạm vi | >= 90% |
| Hiệu năng | P95 thời gian phản hồi | < 5 giây |
| Matching | Tỷ lệ đề xuất top 5 được cán bộ đánh giá phù hợp | >= 60-70% |
| Phân loại hồ sơ | Độ chính xác gợi ý lĩnh vực cấp 1 | >= 80% |
| Dữ liệu | Tỷ lệ địa chỉ chuẩn hóa đúng tỉnh/vùng | >= 90% |
| Quản trị | Hành động AI quan trọng có audit log | 100% |

Nguyên tắc nghiệm thu: **mốc nào chưa đạt KPI thì chưa xác nhận nghiệm thu/khối lượng tương ứng cho đến khi khắc phục**. Việc thanh toán thực hiện theo điều khoản hợp đồng đã chọn, nhưng hồ sơ nghiệm thu phải phản ánh đúng kết quả từng mốc kỹ thuật.

---

## 13. Phạm vi cần làm rõ trước khi ký

Để tránh phát sinh hoặc hiểu nhầm, cần chốt sớm 3 vấn đề:

### 13.1. Song ngữ Việt - Anh

Nếu Techport muốn phục vụ nhà đầu tư, chuyên gia hoặc doanh nghiệp quốc tế, song ngữ phải được xác định từ đầu. Phần kiến trúc AI để hiểu truy vấn tiếng Anh có thể chuẩn bị sớm; phần tốn chi phí hơn là dịch giao diện, dữ liệu và kiểm định chất lượng nội dung tiếng Anh chuyên ngành.

### 13.2. Chuẩn hóa dữ liệu

Dữ liệu giá, địa chỉ, lĩnh vực, nhà cung ứng và chuyên gia ảnh hưởng trực tiếp đến chất lượng matching và bản đồ công nghệ. Nếu dữ liệu bẩn nhiều, cần tách hạng mục làm sạch dữ liệu thành chi phí minh bạch sau mốc khảo sát - thiết kế chi tiết.

### 13.3. Nhà cung cấp AI và chi phí vận hành

Chi phí vận hành phụ thuộc model, lưu lượng truy vấn, embedding, lưu trữ vector, cập nhật tri thức và mức SLA. Mốc khảo sát - thiết kế chi tiết cần ước lượng usage để tránh phát sinh ngoài dự kiến.

---

## 14. Phần nằm trong 900 triệu và phần cần báo giá riêng

| Nằm trong dự toán cơ sở | Cần khảo sát/báo giá riêng |
|---|---|
| Trợ lý AI tiếng Việt có nguồn | Dịch toàn bộ nội dung và giao diện sang tiếng Anh |
| Matching cung - cầu cơ bản | Làm sạch dữ liệu quy mô lớn nếu dữ liệu không đạt chuẩn |
| AI phân tích hồ sơ ở mức gợi ý sơ bộ | Benchmark khu vực Đông Nam Á/Hàn Quốc |
| Bản đồ công nghệ và dashboard cơ bản | AI định giá công nghệ tự động |
| Quản trị, log, phân quyền cơ bản | AI hỗ trợ đàm phán hợp đồng |
| Vận hành 12 tháng đầu theo hạn mức | Lưu lượng sử dụng vượt hạn mức hoặc SLA nâng cao |

---

## 15. Kiểm soát rủi ro

Các rủi ro chính và biện pháp kiểm soát:

| Rủi ro | Cách kiểm soát |
|---|---|
| AI trả lời sai hoặc thiếu nguồn | Bắt buộc kèm nguồn, có fallback chuyển cán bộ, nghiệm thu bằng bộ câu hỏi thật |
| Dữ liệu chưa sạch làm matching/bản đồ sai | Mốc khảo sát - thiết kế chi tiết đo chất lượng dữ liệu trước khi triển khai chức năng phụ thuộc dữ liệu |
| Chi phí AI tăng theo lưu lượng | Theo dõi usage, đặt hạn mức, dashboard chi phí, báo cáo định kỳ |
| Lộ dữ liệu hoặc dùng sai phân quyền | Chỉ truy xuất dữ liệu trong phạm vi người dùng được phép, audit log đầy đủ |
| Cán bộ duyệt hình thức | Với đề xuất rủi ro cao, bắt buộc ghi lý do duyệt; theo dõi tỷ lệ duyệt bất thường |
| Kỳ vọng vượt phạm vi 900 triệu | Tách rõ Mức 2-3 trong scope, Mức 4 là lộ trình riêng |

---

## 16. Trách nhiệm các bên và phần Techport cần chuẩn bị

### Phân định trách nhiệm rút gọn

| Nội dung | Bên thực hiện | Phía Techport |
|---|---|---|
| Chất lượng kỹ thuật, tích hợp, SLA, độ chính xác mô hình | Chịu trách nhiệm chính | Phối hợp nghiệm thu |
| Quyết định nghiệp vụ sau khi AI đề xuất | Cung cấp công cụ, nguồn và audit log | Chịu trách nhiệm quyết định |
| Chuẩn bị và xác nhận dữ liệu đầu vào | Xử lý kỹ thuật, chuẩn hóa theo quy tắc | Xác nhận tính đúng và quy tắc nghiệp vụ |
| Chốt KPI, phạm vi, song ngữ | Đề xuất phương án | Phê duyệt |
| Đào tạo, bàn giao, hỗ trợ vận hành | Chịu trách nhiệm chính | Bố trí người tiếp nhận |

Nguyên tắc: lỗi kỹ thuật/tích hợp/vi phạm SLA thuộc bên thực hiện; quyết định nghiệp vụ sau khi đã có đủ thông tin thuộc cán bộ phê duyệt. Ranh giới này cần ghi rõ trong hợp đồng.

### Việc phía Techport cần chuẩn bị

Để dự án chạy đúng tiến độ, đề nghị Ban Giám đốc giao bộ phận phụ trách:

1. **Cử một đầu mối nghiệp vụ xuyên suốt** để phối hợp khảo sát, phản hồi yêu cầu và nghiệm thu từng mốc.
2. **Xác nhận dữ liệu được phép dùng cho AI**, gồm dữ liệu công nghệ, thiết bị, nhà cung ứng, chuyên gia, hồ sơ, chính sách và log tìm kiếm nếu có.
3. **Phân loại dữ liệu công khai, nội bộ và nhạy cảm**, để AI không dùng hoặc hiển thị sai phạm vi.
4. **Cho phép chuẩn hóa dữ liệu giá và địa chỉ** ở mức kỹ thuật cần thiết; phía Techport xác nhận quy tắc nghiệp vụ và ngoại lệ.
5. **Quyết định định hướng song ngữ** ngay tại mốc khảo sát - thiết kế chi tiết nếu có mục tiêu phục vụ khách quốc tế.
6. **Tham gia chấm thử kết quả AI** trên bộ câu hỏi/hồ sơ thật để chốt KPI nghiệm thu.

---

## 17. An toàn dữ liệu và tuân thủ

Với đặc thù dữ liệu công nghệ và doanh nghiệp có phần nhạy cảm, đề xuất áp dụng các cam kết:

- **Tối thiểu hóa dữ liệu:** chỉ gửi phần dữ liệu cần thiết cho từng truy vấn tới mô hình AI, không gửi trọn hồ sơ khi không cần.
- **Tôn trọng phân quyền:** AI không truy xuất dữ liệu ngoài phạm vi người dùng được phép.
- **Không dùng dữ liệu của sàn để huấn luyện mô hình công cộng.**
- **Che hoặc loại bỏ thông tin nhạy cảm** khi không cần thiết cho việc trả lời.
- **Giới hạn phạm vi trả lời** và phòng chống thao túng câu lệnh ở cả khâu truy xuất lẫn khâu trả lời.
- **Bắt buộc kèm nguồn** với nội dung nghiệp vụ; lưu vết đầy đủ truy vấn, nguồn và hành động duyệt.
- **Theo dõi chi phí và cảnh báo bất thường** qua dashboard quản trị.

Nội dung an toàn dữ liệu nên được cụ thể hóa thành phụ lục cam kết bảo mật kèm hợp đồng.

---

## 18. Kết luận

AI là hướng nên triển khai cho Techport vì phù hợp với dữ liệu và nghiệp vụ của sàn: tra cứu, phân loại, kết nối, tổng hợp và hỗ trợ lãnh đạo ra quyết định. Tuy nhiên, nên triển khai theo cách phù hợp cơ chế dự án: **một gói tổng thể, bên trong có mốc khảo sát - thiết kế chi tiết để chứng minh bằng số liệu thật**, sau đó triển khai và nghiệm thu từng phân hệ theo KPI.

**Kiến nghị Ban Giám đốc phê duyệt chủ trương triển khai gói ứng dụng AI**, đồng thời giao bộ phận phụ trách phối hợp chuẩn bị dữ liệu, đầu mối nghiệp vụ và tiêu chí đánh giá để thực hiện mốc khảo sát - thiết kế chi tiết trước khi phát triển đại trà.
