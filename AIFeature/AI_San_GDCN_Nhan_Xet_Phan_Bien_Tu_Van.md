# Nhận xét phản biện tư vấn
# Đề xuất ứng dụng AI trên Sàn Giao dịch Công nghệ Techport

**Mục đích tài liệu:** giải thích lại kịch bản đề xuất AI hiện có, đánh giá tính hợp lý, chỉ ra điểm cần chỉnh trước khi trình lãnh đạo/chủ đầu tư, và đề xuất cách đóng gói thương mại - kỹ thuật an toàn hơn.

---

## 1. Tóm tắt kịch bản đang được đề xuất

Đề xuất hiện tại xây dựng gói ứng dụng Trí tuệ Nhân tạo cho Sàn Giao dịch Công nghệ theo 6 nhóm chức năng, tổng dự toán tạm tính **900 triệu đồng, chưa VAT**:

| # | Hạng mục | Giá trị nghiệp vụ chính | Dự toán |
|---|---|---|---:|
| 1 | Trợ lý AI & Chatbot tra cứu thông minh | Người dùng hỏi bằng ngôn ngữ tự nhiên, AI trả lời kèm nguồn, câu khó chuyển cho cán bộ | 200 triệu |
| 2 | AI phân tích, chuẩn hóa & đánh giá hồ sơ công nghệ | AI đọc hồ sơ, gợi ý lĩnh vực, TRL, SHTT, khả năng thương mại hóa | 140 triệu |
| 3 | AI hỗ trợ kết nối cung - cầu | Gợi ý công nghệ, thiết bị, chuyên gia, đối tác phù hợp, có mức độ tương thích và lý do | 160 triệu |
| 4 | Bản đồ công nghệ & cá nhân hóa | Trực quan hóa dữ liệu theo lĩnh vực, địa bàn, TRL, xu hướng, khoảng trống cung - cầu | 170 triệu |
| 5 | Quản trị, giám sát & đánh giá AI | Dashboard quản trị AI, phân quyền, audit log, thống kê câu chưa đáp, theo dõi chi phí | 110 triệu |
| 6 | Dịch vụ AI & vận hành 12 tháng | Duy trì LLM, embedding, vector DB, cập nhật tri thức, hỗ trợ vận hành năm đầu | 120 triệu |

Tinh thần chính của đề xuất là: **Techport không xây AI từ số 0**, mà mở rộng từ một số nền móng kỹ thuật đã có như embedding, matching, log, search, rồi nâng thành các chức năng hoàn chỉnh phục vụ người dùng và ban quản lý.

Điểm quan trọng nhất trong kịch bản là **Phase 0 - Cổng chứng minh**. Phase này được đặt trước phần đầu tư lớn để đo hiện trạng thật: dữ liệu có sạch không, AI đang trả lời ra sao, tốc độ thế nào, cần song ngữ đến mức nào, và KPI nghiệm thu nên chốt ra sao.

---

## 2. Đánh giá tổng quan

Về hướng đi, đề xuất này **đúng và có thể dùng làm khung trình bày**. Nó không bán AI theo kiểu mơ hồ, mà đã biết đưa vào các khái niệm cần thiết khi làm với lãnh đạo/chủ đầu tư:

- đầu tư theo phase;
- nghiệm thu bằng KPI;
- human-in-the-loop;
- không khóa toàn bộ ngân sách từ đầu;
- tách phần rủi ro dữ liệu;
- làm rõ song ngữ ngay từ đầu;
- thừa nhận Bậc 3 như AI định giá/đàm phán tự động nằm ngoài phạm vi 900 triệu.

Tuy nhiên, bản hiện tại **cần chỉnh lại cách diễn đạt ở vài điểm nhạy cảm**. Nếu trình nguyên văn, có thể bị hỏi ngược ở các câu như “đã vận hành thật trên production”, “ô tìm kiếm đã nối AI”, “900 triệu đạt dẫn đầu khu vực”, hoặc “AI trả lời đúng/hữu ích >= 80%” nhưng chưa nói rõ cách đo.

Quan điểm tư vấn của tôi: **giữ khung Claude đề xuất, nhưng hạ bớt các câu khẳng định tuyệt đối, thay bằng ngôn ngữ có kiểm chứng**. Làm như vậy không yếu đi; ngược lại, nghe đáng tin hơn.

---

## 3. Điểm mạnh của đề xuất

### 3.1. Định vị đúng: không phải dự án AI từ số 0

Trong mã nguồn hiện có đã thấy các thành phần nền liên quan đến AI:

- `OpenAIEmbeddingService`: gọi OpenAI để sinh embedding;
- `ProductEmbeddingService`: tạo nội dung embedding từ dữ liệu sản phẩm/công nghệ;
- `ProductEmbeddingUpdaterService`: job nền để tạo embedding cho sản phẩm;
- `AISupplierMatchingService`: matching nhà cung ứng bằng cosine similarity và hybrid score;
- `SanPhamEmbeddings`: bảng lưu embedding;
- `AISearchLogs`: bảng ghi log truy vấn AI;
- `SearchController` và `SearchService`: có nhánh giao diện/logic cho chế độ tìm kiếm AI.

Vì vậy, luận điểm “không xây từ số 0” là có cơ sở. Đây là lợi thế tốt khi trình lãnh đạo: dự án không phải ý tưởng trên giấy, mà có nền kỹ thuật ban đầu để phát triển tiếp.

### 3.2. Phase 0 là điểm rất đáng giữ

Phase 0 giúp chuyển cuộc trao đổi từ “tin tôi đi” sang “hãy đo bằng số thật”. Với chủ đầu tư, nhất là trong bối cảnh ngân sách nhà nước hoặc bán công, đây là cách tiếp cận an toàn:

- đo baseline trước khi cam kết lớn;
- kiểm tra chất lượng dữ liệu;
- xác định phần nào nằm trong 900 triệu, phần nào phát sinh;
- chốt KPI nghiệm thu;
- có quyền dừng hoặc đổi hướng sau Phase 0.

Nên coi Phase 0 là **hạng mục bắt buộc**, không phải phần tùy chọn.

### 3.3. Tư duy human-in-the-loop đúng

Đề xuất không để AI tự quyết định. AI chỉ gợi ý, cán bộ có thẩm quyền xem xét và phê duyệt. Đây là nguyên tắc rất quan trọng vì lĩnh vực giao dịch công nghệ có nhiều quyết định mang yếu tố chuyên môn, pháp lý, thương mại và uy tín tổ chức.

Nên giữ rõ các cơ chế:

- AI phải kèm nguồn tham chiếu;
- đề xuất rủi ro cao phải có người duyệt;
- cán bộ phê duyệt phải ghi lý do với các hành động quan trọng;
- audit log lưu lại ai duyệt, duyệt lúc nào, AI đề xuất gì.

### 3.4. Không ôm Bậc 3 vào ngân sách 900 triệu

Cách chia năng lực thành 3 bậc là hợp lý:

- **Bậc 1:** tra cứu thông minh, chatbot có nguồn;
- **Bậc 2:** matching, phân tích, bản đồ, hỗ trợ quyết định;
- **Bậc 3:** định giá tự động, hỗ trợ đàm phán hợp đồng, dự báo thị trường.

Dự toán 900 triệu nên định vị là đạt **Bậc 1 - Bậc 2**. Không nên hứa Bậc 3 trong cùng ngân sách, vì Bậc 3 đòi hỏi dữ liệu chuẩn hơn, trách nhiệm pháp lý cao hơn, quy trình kiểm soát phức tạp hơn và chi phí lớn hơn.

---

## 4. Điểm cần phản biện và chỉnh lại

### 4.1. Không nên nói quá mạnh rằng AI search đã hoàn chỉnh trên production

Trong tài liệu hiện có câu theo hướng: “nền tảng AI vận hành thật trên môi trường sản xuất”, “ô tìm kiếm người dùng đã được nối AI”, “pipeline sống”.

Nên cẩn trọng. Khi đối chiếu code, có thể thấy phần nền AI là thật, nhưng `SearchService.SearchAIAsync` hiện vẫn có đoạn TODO về việc lấy query embedding và rerank bằng semantic similarity. Điều đó nghĩa là nhánh AI search trên giao diện có thể đang dùng kết quả FullText rồi nhóm lại, chưa phải toàn bộ semantic search hoàn chỉnh.

**Cách nói nên dùng:**

> Techport đã có nền móng AI kỹ thuật ban đầu: sinh embedding, lưu embedding, job cập nhật embedding, module matching nhà cung ứng bằng vector similarity, log truy vấn và giao diện chế độ AI search. Tuy nhiên, luồng tìm kiếm AI người dùng cuối vẫn cần Phase 0 để xác nhận mức độ tích hợp thực tế, bổ sung semantic reranking/instrumentation nếu cần, và đo baseline trên dữ liệu thật.

**Cách nói nên tránh:**

> Hệ thống AI đã vận hành hoàn chỉnh trên production và đã được kiểm chứng bằng lưu lượng thật.

Lý do: câu này dễ bị yêu cầu đưa log, traffic, accuracy, latency, tỷ lệ lỗi. Nếu chưa có số, không nên nói.

### 4.2. Cần tách “nền kỹ thuật đã có” và “sản phẩm hoàn chỉnh”

Hiện có thể khẳng định:

- có service embedding;
- có job tạo embedding;
- có service matching;
- có entity/bảng log;
- có feature flag bật/tắt AI;
- có giao diện tab AI.

Nhưng không nên đánh đồng các thành phần này với một sản phẩm AI hoàn chỉnh đã nghiệm thu. Một hệ thống AI hoàn chỉnh cần thêm:

- bộ câu hỏi kiểm thử;
- cơ chế chấm độ đúng;
- dashboard đo chất lượng;
- kiểm soát chi phí token;
- quản trị tri thức;
- phân quyền dữ liệu;
- audit đầy đủ;
- quy trình fallback khi AI không biết;
- quy trình cập nhật tri thức.

Vì vậy, thông điệp đúng nên là:

> Đã có nền móng để giảm rủi ro xây dựng, nhưng vẫn cần đầu tư để biến thành sản phẩm vận hành có kiểm soát.

### 4.3. KPI hiện còn chung, cần định nghĩa cách đo

Các KPI như “độ chính xác >= 80%”, “phản hồi < 3 giây”, “tỷ lệ chuyển đúng >= 90%” là đúng hướng nhưng chưa đủ để đưa vào hợp đồng.

Cần bổ sung:

- mẫu kiểm thử gồm bao nhiêu câu;
- câu hỏi lấy từ log thật hay tự soạn;
- ai là người chấm;
- thang điểm chấm thế nào;
- tính trung bình hay P95/P99;
- lỗi do thiếu dữ liệu có tính là lỗi AI không;
- kết quả có cần kèm nguồn không;
- tiếng Việt và tiếng Anh có chấm riêng không;
- dữ liệu test có bị đưa vào huấn luyện/cấu hình trước không.

**KPI đề xuất chỉnh lại:**

| Nhóm | KPI nên dùng | Ngưỡng tham khảo |
|---|---|---:|
| Chatbot | Tỷ lệ câu trả lời đúng/hữu ích trên bộ tối thiểu 100-200 câu hỏi thật | >= 80% |
| Chatbot | Tỷ lệ câu trả lời có nguồn tham chiếu hợp lệ | >= 90% |
| Chatbot | Tỷ lệ từ chối/chuyển cán bộ đúng khi thiếu dữ liệu hoặc vượt phạm vi | >= 90% |
| Hiệu năng | P95 thời gian phản hồi | < 5 giây |
| Matching | Tỷ lệ đề xuất top 5 được cán bộ đánh giá phù hợp | >= 60-70% |
| Phân loại hồ sơ | Độ chính xác gợi ý lĩnh vực cấp 1 | >= 80% |
| Phân loại hồ sơ | Độ chính xác gợi ý TRL sơ bộ | >= 65-75% |
| Dữ liệu | Tỷ lệ địa chỉ chuẩn hóa đúng tỉnh/vùng | >= 90% |
| Quản trị | 100% hành động AI quan trọng có audit log | 100% |

### 4.4. Chi phí 900 triệu phải được khóa bằng phạm vi rõ

Tài liệu hiện đã nói “đơn giá tạm tính” và “có thể điều chỉnh sau khảo sát”, nhưng nên làm mạnh hơn bằng bảng scope.

| Nội dung | Trong 900 triệu base scope | Cần báo giá/khảo sát riêng |
|---|---|---|
| Chatbot tiếng Việt có nguồn | Có | - |
| Semantic matching cung - cầu cơ bản | Có | - |
| Phân loại hồ sơ công nghệ cơ bản | Có | - |
| Dashboard quản trị AI cơ bản | Có | - |
| Vận hành AI 12 tháng đầu | Có, theo hạn mức thống nhất | Nếu vượt usage/hạn mức |
| Song ngữ AI hiểu truy vấn tiếng Anh | Có thể đưa vào kiến trúc từ đầu | Cần chốt trong Phase 0 |
| Dịch toàn bộ giao diện/nội dung sang tiếng Anh | Không nên mặc định | Báo giá riêng |
| Làm sạch dữ liệu giá/địa chỉ quy mô lớn | Không nên mặc định | Báo giá sau khảo sát |
| Benchmark khu vực Đông Nam Á/Hàn Quốc | Không nên mặc định | Gói tư vấn riêng |
| AI định giá/đàm phán/dự báo | Không | Lộ trình Bậc 3 riêng |

Thông điệp thương mại nên là:

> 900 triệu là ngân sách dự kiến cho năng lực Bậc 1 - Bậc 2 trong phạm vi dữ liệu và vận hành đã khảo sát. Các phần phụ thuộc chất lượng dữ liệu, song ngữ nội dung và Bậc 3 sẽ được lượng hóa sau Phase 0.

### 4.5. Cần bổ sung phần bảo mật, pháp lý, dữ liệu

Đây là điểm tài liệu hiện còn mỏng. Với AI, lãnh đạo có thể hỏi:

- Dữ liệu nào được gửi sang LLM?
- Có gửi hồ sơ nhạy cảm ra ngoài không?
- Có dùng dữ liệu của Techport để huấn luyện model công cộng không?
- Người dùng hỏi prompt độc hại thì sao?
- AI có lộ thông tin nội bộ không?
- Log có lưu thông tin cá nhân không?
- Có phân quyền theo vai trò không?

Nên thêm một mục “An toàn dữ liệu và kiểm soát rủi ro AI” với các cam kết:

- chỉ gửi dữ liệu cần thiết theo từng truy vấn;
- không gửi dữ liệu ngoài phạm vi phân quyền của người dùng;
- masking hoặc loại bỏ thông tin nhạy cảm khi cần;
- prompt/system policy giới hạn phạm vi trả lời;
- chống prompt injection ở lớp truy xuất và lớp trả lời;
- câu trả lời bắt buộc kèm nguồn với các nội dung nghiệp vụ;
- lưu audit log cho truy vấn, nguồn dùng, hành động duyệt;
- dashboard theo dõi chi phí và bất thường.

---

## 5. Đề xuất cấu trúc triển khai nên dùng

### Phase 0 - Cổng chứng minh

**Mục tiêu:** không xây lớn ngay, mà đo hiện trạng thật để chốt scope, chi phí, KPI và rủi ro.

**Đầu ra cần có:**

1. Báo cáo hiện trạng AI hiện có trong code và môi trường chạy.
2. Báo cáo dữ liệu: sản phẩm/công nghệ, nhà cung ứng, chuyên gia, giá, địa chỉ, lĩnh vực, TRL.
3. Bộ câu hỏi kiểm thử ban đầu từ dữ liệu thật.
4. Baseline: độ đúng, tỷ lệ có nguồn, tốc độ, tỷ lệ không trả lời được.
5. Đề xuất kiến trúc AI chính thức: RAG, embedding, reranking, permission, audit, fallback.
6. Quyết định song ngữ: chỉ truy vấn tiếng Anh hay song ngữ toàn bộ giao diện/nội dung.
7. Dự toán điều chỉnh và phụ lục KPI trước khi vào Phase 1.

**Điều kiện đi tiếp:** chỉ triển khai Phase 1 khi Phase 0 cho thấy dữ liệu và nền kỹ thuật đủ khả thi, hoặc đã có kế hoạch làm sạch dữ liệu rõ ràng.

### Phase 1 - Chatbot và quản trị lõi

Làm chatbot/RAG tiếng Việt có nguồn, dashboard quản trị cơ bản, log, phân quyền, cơ chế chuyển cán bộ khi AI không chắc.

**Nên ưu tiên trước** vì đây là phần dễ nhìn thấy giá trị, dễ đo KPI, và tạo dữ liệu sử dụng thật cho các phase sau.

### Phase 2 - Matching cung - cầu

Phát triển gợi ý nhà cung ứng/công nghệ/chuyên gia phù hợp với nhu cầu của người dùng, có giải thích lý do phù hợp.

Điều kiện bắt buộc: dữ liệu nhà cung ứng, sản phẩm, lĩnh vực, giá và địa bàn phải được chuẩn hóa ở mức tối thiểu.

### Phase 3 - Phân tích hồ sơ và bản đồ công nghệ

AI đọc hồ sơ, gợi ý phân loại, TRL, SHTT, khả năng thương mại hóa; đồng thời xây bản đồ công nghệ theo lĩnh vực, địa bàn, xu hướng.

Không nên làm bản đồ quá sớm nếu dữ liệu địa bàn chưa sạch, vì bản đồ sai sẽ làm giảm niềm tin lãnh đạo rất nhanh.

### Phase 4 - Hoàn thiện vận hành

Hoàn thiện dashboard quản trị, báo cáo chi phí, quy trình cập nhật tri thức, SLA vận hành, tài liệu hướng dẫn và bàn giao.

---

## 6. Cách trả lời các câu hỏi khó của lãnh đạo

### Câu 1: Nền móng AI là thật hay chỉ demo?

**Nên trả lời:**

> Nền móng là thật ở mức kỹ thuật: đã có service sinh embedding, bảng lưu embedding, job cập nhật embedding, module matching bằng vector similarity, log truy vấn và giao diện chế độ AI. Tuy nhiên, chúng tôi không nói quá rằng hệ thống đã được kiểm chứng vận hành quy mô lớn. Vì vậy mới cần Phase 0 để đo baseline trên dữ liệu thật trước khi cam kết ngân sách lớn.

### Câu 2: 900 triệu có đưa Techport thành đầu tàu khu vực không?

**Nên trả lời:**

> 900 triệu phù hợp để đưa Techport lên nhóm năng lực Bậc 1 - Bậc 2: tra cứu thông minh, matching cung - cầu, phân tích hồ sơ và bản đồ công nghệ có kiểm soát. Nếu mục tiêu là AI định giá tự động, AI đàm phán, dự báo thị trường như các nền tảng rất nâng cao, đó là Bậc 3 và cần lộ trình đầu tư riêng.

### Câu 3: Song ngữ có phải làm từ đầu không?

**Nên trả lời:**

> Có. Nếu Techport muốn phục vụ nhà đầu tư/quỹ/công ty quốc tế, song ngữ phải được chốt từ Phase 0. Phần kiến trúc AI để hiểu truy vấn tiếng Anh có thể xử lý sớm với chi phí không quá lớn. Phần tốn kém hơn là dịch giao diện, chuẩn hóa nội dung tiếng Anh và kiểm định chất lượng bản dịch chuyên ngành.

### Câu 4: Chuẩn hóa dữ liệu có nằm trong 900 triệu không?

**Nên trả lời:**

> Không nên cam kết mù. Chuẩn hóa dữ liệu phải được khảo sát trong Phase 0. Nếu chỉ là mức kỹ thuật cơ bản phục vụ AI, có thể đưa vào scope. Nếu dữ liệu bẩn nhiều, thiếu trường, địa chỉ tự do, giá dạng chữ phức tạp, thì phải tách thành dòng chi phí minh bạch.

### Câu 5: Nếu AI sai thì ai chịu trách nhiệm?

**Nên trả lời:**

> AI chỉ là công cụ gợi ý, quyết định cuối cùng thuộc cán bộ có thẩm quyền. Tuy nhiên, bên triển khai vẫn chịu trách nhiệm về lỗi kỹ thuật, lỗi tích hợp, vi phạm SLA, thiếu audit, hoặc AI trả lời ngoài phạm vi đã cam kết. Cần đưa ma trận RACI vào hợp đồng để phân định rõ trách nhiệm.

### Câu 6: Nếu đang làm mà muốn dừng thì sao?

**Nên trả lời:**

> Hợp đồng nên chia phase. Mỗi phase có sản phẩm bàn giao độc lập, KPI độc lập và điểm dừng. Chủ đầu tư chỉ thanh toán phần đã nghiệm thu đạt KPI. Phần chưa khởi công không phát sinh chi phí; phần dở dang quyết toán theo khối lượng thực tế có biên bản.

---

## 7. Khuyến nghị chỉnh thông điệp trình bày

### Thông điệp nên dùng

> Techport đã có nền móng AI kỹ thuật ban đầu, nhưng chưa nên coi là hệ thống AI đã được kiểm chứng vận hành quy mô lớn. Phương án tốt nhất là triển khai Phase 0 có chi phí nhỏ để kiểm chứng dữ liệu, log, KPI, song ngữ và phạm vi thật; sau đó mới chốt phần đầu tư 900 triệu hoặc dự toán điều chỉnh.

### Thông điệp không nên dùng

> Hệ thống AI đã chạy hoàn chỉnh trên production, chỉ cần mở rộng thêm là xong.

Lý do không nên dùng: dễ bị yêu cầu chứng minh bằng số liệu sản xuất, log người dùng thật, accuracy, latency, tỷ lệ lỗi, chi phí token, benchmark đối thủ. Nếu chưa có dashboard/baseline, câu này tạo rủi ro.

### Cách định vị ngân sách

Nên nói:

> 900 triệu là ngân sách dự kiến cho năng lực AI Bậc 1 - Bậc 2, gồm tra cứu thông minh, matching, phân tích hồ sơ, bản đồ công nghệ và quản trị AI cơ bản. Con số cuối cùng phụ thuộc Phase 0, nhất là phạm vi song ngữ và chất lượng dữ liệu.

Không nên nói:

> 900 triệu là trọn gói mọi tính năng AI.

---

## 8. Đề xuất bổ sung vào tài liệu chính

Nên bổ sung 5 bảng/phần sau vào bản trình lãnh đạo:

1. **Bảng “Đã có / Cần làm tiếp / Chưa cam kết”**

| Nhóm | Đã có nền | Cần làm tiếp | Chưa cam kết |
|---|---|---|---|
| Embedding | Có service và bảng lưu | Kiểm tra dữ liệu, tối ưu cập nhật | Không cam kết accuracy nếu chưa đo |
| Search AI | Có nhánh giao diện/logic | Hoàn thiện semantic reranking, đo baseline | Không nói đã hoàn chỉnh |
| Matching | Có service vector matching | Đưa vào workflow người dùng, giải thích lý do | Không tự động quyết định |
| Log | Có log cơ bản | Bổ sung latency, nguồn, feedback, chi phí | Chưa đủ KPI |
| Dashboard | Có thể xây trên log | Thiết kế quản trị AI | Chưa có nếu không triển khai Mục 5 |

2. **Bảng scope 900 triệu vs ngoài scope**

3. **Bộ KPI có phương pháp đo**

4. **Ma trận RACI trách nhiệm**

5. **Mục an toàn dữ liệu và pháp lý AI**

---

## 9. Kết luận tư vấn

Đề xuất hiện tại có nền tảng tốt và nên tiếp tục phát triển theo hướng này. Điểm đáng giá nhất không phải là danh sách 6 hạng mục, mà là cách đóng gói **Phase 0 + KPI + exit gate**. Đây là cách làm giúp chủ đầu tư yên tâm, đồng thời bảo vệ bên triển khai khỏi việc bị ép cam kết những thứ chưa đo được.

Tuy nhiên, trước khi dùng để trình lãnh đạo, cần chỉnh lại các câu khẳng định về hiện trạng AI. Nên nói chính xác rằng Techport **đã có nền móng kỹ thuật ban đầu**, nhưng cần Phase 0 để chứng minh mức độ sẵn sàng vận hành, độ chính xác, tốc độ, chi phí và chất lượng dữ liệu.

Khuyến nghị cuối cùng:

> Không bán “900 triệu mua trọn AI”. Hãy bán “lộ trình AI Bậc 1 - Bậc 2 có kiểm soát, bắt đầu bằng Phase 0 để chứng minh bằng số thật”. Cách này chắc hơn, ít rủi ro hơn và tạo cảm giác chuyên nghiệp hơn khi làm việc với lãnh đạo/chủ đầu tư.

