from openpyxl import Workbook
from openpyxl.styles import Font, Alignment, PatternFill, Border, Side

wb = Workbook()
ws = wb.active
ws.title = "Mapping Module"

# Styles
header_font = Font(bold=True, size=12, color="FFFFFF")
header_fill = PatternFill(start_color="2F5496", end_color="2F5496", fill_type="solid")
group_font = Font(bold=True, size=11)
group_fill = PatternFill(start_color="D6E4F0", end_color="D6E4F0", fill_type="solid")
green_font = Font(color="006100")
green_fill = PatternFill(start_color="C6EFCE", end_color="C6EFCE", fill_type="solid")
yellow_font = Font(color="9C6500")
yellow_fill = PatternFill(start_color="FFEB9C", end_color="FFEB9C", fill_type="solid")
wrap = Alignment(wrap_text=True, vertical="top")
thin_border = Border(
    left=Side(style="thin"), right=Side(style="thin"),
    top=Side(style="thin"), bottom=Side(style="thin")
)

# Headers
headers = ["STT", "Nhóm chức năng / Chức năng", "Mô tả", "Tương ứng sàn GDCN hiện có", "Ghi chú / Mức độ đáp ứng"]
ws.append(headers)
for col in range(1, 6):
    c = ws.cell(row=1, column=col)
    c.font = header_font
    c.fill = header_fill
    c.alignment = Alignment(horizontal="center", vertical="center", wrap_text=True)
    c.border = thin_border

ws.column_dimensions["A"].width = 6
ws.column_dimensions["B"].width = 35
ws.column_dimensions["C"].width = 50
ws.column_dimensions["D"].width = 40
ws.column_dimensions["E"].width = 55

# Data
rows = [
    # Group 1
    ("1", "CHỨC NĂNG CHUNG", "", "", "", True),
    ("1.1", "Giao diện trang chủ", "Hiển thị banner, menu, công nghệ nổi bật, thống kê, tin tức, đối tác", "HomeController + Views/Home (_TopBigBanner, _MainIcon, _AnalyticsSection, _CongNgheMoiCapNhat, _YeuCauCongNghe, _TinSuKien, ManLuoiDoiTac)", "✅ Đáp ứng ~80%. Có đầy đủ banner, thống kê Chart.js, tab CN mới/Video/Trên tay, section nhu cầu CN, tin sự kiện, mạng lưới đối tác. Cần tuỳ chỉnh theme/layout."),
    ("1.2", "Đăng nhập / Đăng ký", "Đăng ký tài khoản, đăng nhập, phân biệt cá nhân/doanh nghiệp", "AccountController + ApplicationUser (Identity<int>)", "✅ Đáp ứng 90%. ASP.NET Identity đầy đủ: OTP, xác thực email/phone (VerificationLevel 0-3), AccountTypeId (1=Cá nhân, 2=DN)."),
    ("1.3", "Phân quyền người dùng", "Phân quyền admin, NCU, chuyên gia, user thường", "Authorization folder + IsAdmin, UserTypeId, StepPermission", "✅ Đáp ứng 70%. Có phân quyền cơ bản. Nếu cần role-based chi tiết hơn, bổ sung bảng Role/Permission."),
    ("1.4", "Tìm kiếm toàn sàn", "Full-text search sản phẩm, NCU, chuyên gia, tin tức", "SearchController + SearchIndexContent", "✅ Đáp ứng 90%. Full-text search ADO.NET, highlight snippet, search index."),
    ("1.5", "Thông báo", "Email, SMS, bell notification", "NotificationsController + Notification + BackgroundServices", "✅ Đáp ứng 85%. Email/SMS, bell UI (IsRead), background retry. Cần bổ sung push notification nếu yêu cầu."),
    # Group 2
    ("2", "PHẦN MỀM KẾT NỐI CUNG CẦU", "", "", "", True),
    ("2.1", "Đăng thông tin nhu cầu công nghệ", "Đăng nhu cầu mua/tìm kiếm công nghệ", "NhucaucongngheController + ContentsYeuCau", "✅ Đáp ứng 90%. Title, Description, Contents (CKEditor), Image, LinhVucId, trạng thái. Hiển thị trên trang chủ."),
    ("2.2", "Đăng thông tin CN/TB/Sản phẩm trí tuệ", "Đăng sản phẩm công nghệ, thiết bị, sáng chế", "ProductController + QuanLySanPhamController + SanPhamCNTB", "✅ Đáp ứng 95%. 3 loại ProductType (CongNghe/ThietBi/SanPhamTriTue). Đầy đủ: mô tả, thông số, giá, TRL, chứng nhận ISO/Quatest, brochure."),
    ("2.3", "Quản lý hồ sơ nhà cung ứng / tổ chức KHCN", "Đăng ký, quản lý thông tin tổ chức", "NhaCungUngController + DangKyNhaCungUngController + NhaCungUng", "✅ Đáp ứng 85%. Tên, logo, video, đại diện, lĩnh vực, dịch vụ, sản phẩm, loại hình tổ chức, MST, chứng nhận. Flow đăng ký + admin duyệt."),
    ("2.4", "Quản lý hồ sơ chuyên gia / nhà tư vấn", "Đăng ký, quản lý profile chuyên gia", "ChuyenGiaController + DangKyTuVanController + NhaTuVan", "✅ Đáp ứng 90%. Học hàm, ORCID/Scholar, H-Index, đào tạo, công tác, công bố KH, sáng chế, dự án NC, kinh nghiệm, hiệp hội KH."),
    ("2.5", "Gian hàng (Storefront)", "Mỗi NCU có gian hàng riêng trưng bày sản phẩm", "SellerController + Store", "✅ Đáp ứng 80%. Title, Slogan, Logo, Banner, slider, map, rating, template. Cần tuỳ chỉnh giao diện."),
    ("2.6", "Danh mục / Phân loại lĩnh vực", "Quản lý cây danh mục lĩnh vực CN", "CMS: CategoryAdminController + Category", "✅ Đáp ứng 90%. Phân cấp (ParentId), đa ngôn ngữ, logo, sắp xếp."),
    # Group 3
    ("3", "QUY TRÌNH GIAO DỊCH (14 BƯỚC)", "", "", "", True),
    ("3.1", "Bước 1 - Yêu cầu chuyển giao CN", "Form nộp yêu cầu chuyển giao", "TechTransferController + TechTransferRequest", "✅ Đáp ứng 95%. Họ tên, chức vụ, đơn vị, ĐT, email, tên CN, mô tả nhu cầu, lĩnh vực, ngân sách. Liên kết Project."),
    ("3.2", "Bước 2 - Ký NDA", "Cam kết bảo mật thông tin", "NDAController + NDAAgreement", "✅ Đáp ứng 95%. Simplified 'Terms Acceptance': 6 điều khoản, checkbox đồng ý, pre-fill Bên A/B, ngày ký."),
    ("3.3", "Bước 3 - Yêu cầu báo giá (RFQ)", "Gửi RFQ đến nhà cung ứng", "RFQController + RFQRequest + RFQInvitation", "✅ Đáp ứng 90%. Gửi RFQ đến nhiều NCU (Invitation), tracking trạng thái."),
    ("3.4", "Bước 4 - Nộp đề xuất", "NCU nộp hồ sơ đề xuất, chấm điểm", "ProposalController + ProposalSubmission + ProposalScore", "✅ Đáp ứng 90%. Nộp đề xuất + hệ thống chấm điểm (ScoringController)."),
    ("3.5", "Bước 5 - Đàm phán", "Đàm phán giá và điều khoản", "NegotiationController + NegotiationForm", "✅ Đáp ứng 85%. Controller lớn nhất (42KB), đàm phán chi tiết."),
    ("3.6", "Bước 6 - Hợp đồng điện tử", "Soạn, rà soát pháp lý, ký hợp đồng", "ContractController + EContractController + LegalReviewController", "✅ Đáp ứng 85%. Hợp đồng + rà soát pháp lý + approval + audit log + comment."),
    ("3.7", "Bước 7 - Ký số điện tử", "Ký số hợp đồng bằng chữ ký điện tử", "SigningController + ESignController + TechMart.LocalSigner", "✅ Đáp ứng 80%. Signature request, LocalSigner module. Cần kiểm tra tích hợp CA."),
    ("3.8", "Bước 8 - Tạm ứng / Thanh toán", "Xác nhận tạm ứng, thanh toán", "AdvancePaymentController + AdvancePaymentConfirmation", "⚠️ Đáp ứng 70%. Có xác nhận tạm ứng. Cần tích hợp cổng thanh toán (VNPay/Momo) nếu yêu cầu."),
    ("3.9", "Bước 9 - Triển khai", "Ghi nhật ký triển khai dự án", "ImplementationLogController + ImplementationLog", "✅ Đáp ứng 75%. Ghi log triển khai. Bổ sung Gantt chart nếu cần."),
    ("3.10", "Bước 10 - Thử nghiệm", "Báo cáo thử nghiệm pilot", "PilotTestController + PilotTestReport", "✅ Đáp ứng 80%. Tiêu chí đánh giá, kết quả, kết luận."),
    ("3.11", "Bước 11 - Bàn giao tài liệu & đào tạo", "Bàn giao tài liệu kỹ thuật, đào tạo", "TechDocController + TrainingController", "✅ Đáp ứng 80%. TechnicalDocHandover + TrainingHandover."),
    ("3.12", "Bước 12 - Nghiệm thu", "Biên bản nghiệm thu", "AcceptanceController + AcceptanceReport", "✅ Đáp ứng 80%. Biên bản nghiệm thu."),
    ("3.13", "Bước 13 - Bàn giao", "Biên bản bàn giao", "HandoverController + HandoverReport", "✅ Đáp ứng 80%. Biên bản bàn giao."),
    ("3.14", "Bước 14 - Thanh lý", "Thanh lý hợp đồng", "LiquidationController + LiquidationReport", "✅ Đáp ứng 80%. Biên bản thanh lý."),
    # Group 4
    ("4", "DIỄN ĐÀN / TRAO ĐỔI", "", "", "", True),
    ("4.1", "Forum yêu cầu thiết bị", "Đăng yêu cầu tìm thiết bị", "ForumController + ForumYCTB", "✅ Đáp ứng 85%. Tiêu đề, nội dung, hình ảnh, like, comment, share."),
    ("4.2", "Forum yêu cầu dịch vụ", "Đăng yêu cầu dịch vụ tư vấn", "ForumController + ForumYCDV", "✅ Đáp ứng 85%. Tương tự ForumYCTB cho dịch vụ."),
    ("4.3", "Chat trực tuyến", "Chat realtime giữa buyer và supplier", "ChatController + SignalR Hub + ChatConversation/ChatMessage", "✅ Đáp ứng 80%. Chat realtime SignalR, liên kết sản phẩm."),
    # Group 5
    ("5", "QUẢN LÝ NỘI DUNG (CMS)", "", "", "", True),
    ("5.1", "Quản lý tin tức / bài viết", "CRUD bài viết, tin tức, sự kiện", "CMS: PostsController + Content", "✅ Đáp ứng 90%. CKEditor, SEO, phân loại Menu, video YouTube."),
    ("5.2", "Quản lý video", "Quản lý video công nghệ", "VideoController + Content (IsYoutube)", "✅ Đáp ứng 85%. Video qua Content entity, hiển thị tab 'Video CN'."),
    ("5.3", "Quản lý banner / quảng cáo", "CRUD banner quảng cáo", "CMS: ImageAdverAdminController + ImageAdver", "✅ Đáp ứng 90%. Hình ảnh, URL, vị trí, sắp xếp."),
    ("5.4", "Quản lý menu", "Quản lý cây menu navigation", "CMS: MenuAdminController + Menu", "✅ Đáp ứng 90%. Menu đa cấp."),
    # Group 6
    ("6", "TÌM KIẾM ĐỐI TÁC", "", "", "", True),
    ("6.1", "Tìm kiếm / kết nối đối tác", "Đăng tin tìm đối tác hợp tác", "TimKiemDoiTacController + TimKiemDoiTac", "✅ Đáp ứng 80%. Tên, đơn vị, lĩnh vực, sản phẩm, hình thức hợp tác. ViewComponent ManLuoiDoiTac."),
    # Group 7
    ("7", "ĐÁNH GIÁ & XẾP HẠNG", "", "", "", True),
    ("7.1", "Đánh giá sản phẩm / NCU", "Đánh giá sao, nhận xét", "EntityActionController + EntityRating", "⚠️ Đáp ứng 75%. Rating generic (Stars, Comment). Cần bổ sung UI review chi tiết (verified review)."),
    # Group 8
    ("8", "THỐNG KÊ / BÁO CÁO", "", "", "", True),
    ("8.1", "Dashboard thống kê", "Biểu đồ tổng quan hoạt động sàn", "DashboardController + CMS: DashboardDataController + AdminAnalytics", "⚠️ Đáp ứng 70%. Có DashboardSnapshot, MonthlyStats, Chart.js. Cần tuỳ chỉnh chỉ số."),
    ("8.2", "Báo cáo hoạt động", "Export báo cáo Excel/PDF", "CMS: AdminAnalyticsController", "⚠️ Đáp ứng 60%. Thống kê cơ bản. Cần phát triển export Excel/PDF chi tiết."),
    # Group 9
    ("9", "DỊCH VỤ TƯ VẤN", "", "", "", True),
    ("9.1", "Đăng ký dịch vụ tư vấn", "Đăng ký, sử dụng dịch vụ tư vấn CN", "DichVuTuVanController", "✅ Đáp ứng 80%. Controller 20KB, quy trình đăng ký & sử dụng dịch vụ tư vấn."),
    # Group 10
    ("10", "PHIẾU YÊU CẦU CNTB", "", "", "", True),
    ("10.1", "Phiếu yêu cầu công nghệ thiết bị", "Form yêu cầu mua CN/TB", "CMS: PhieuYeuCauCNTBAdminController + PhieuYeuCauCNTB", "✅ Đáp ứng 85%. Tiêu đề, nội dung, liên hệ, ngày yêu cầu, admin duyệt."),
    # Group 11
    ("11", "GIỎ HÀNG / QUAN TÂM", "", "", "", True),
    ("11.1", "Danh sách quan tâm", "Lưu sản phẩm yêu thích", "ShoppingCart entity", "⚠️ Đáp ứng 50%. Có entity cơ bản. Nên chuyển thành Wishlist phù hợp sàn GDCN."),
    # Group 12
    ("12", "HỆ THỐNG QUẢN TRỊ (ADMIN)", "", "", "", True),
    ("12.1", "Quản lý người dùng", "CRUD user, kích hoạt, phân quyền", "CMS: UsersController + ApplicationUser", "✅ Đáp ứng 85%. CRUD, kích hoạt/vô hiệu, VerificationLevel."),
    ("12.2", "Quản lý sản phẩm CNTB", "Duyệt, sửa, xoá sản phẩm", "CMS: SanPhamCNTBController (47KB)", "✅ Đáp ứng 90%. Controller lớn nhất CMS, quản lý 3 loại SP."),
    ("12.3", "Quản lý NCU", "Duyệt, sửa hồ sơ nhà cung ứng", "CMS: NhaCungUngAdminController", "✅ Đáp ứng 85%."),
    ("12.4", "Quản lý chuyên gia", "Duyệt, sửa hồ sơ chuyên gia", "CMS: NhaTuVanAdminController", "✅ Đáp ứng 85%."),
    ("12.5", "Quản lý dự án", "Theo dõi dự án, workflow", "CMS: ProjectsAdminController", "✅ Đáp ứng 80%."),
    ("12.6", "Quản lý phản hồi", "Xem, xử lý feedback", "CMS: FeedbackAdminController + Feedback", "✅ Đáp ứng 90%."),
    ("12.7", "AI gợi ý", "Gợi ý công nghệ phù hợp bằng AI", "AISuggestionController", "✅ Đáp ứng 70%. Có module AI suggestion. Cần tuỳ chỉnh model/logic."),
]

r = 2
for row in rows:
    is_group = len(row) == 6 and row[5] == True
    data = row[:5]
    for col, val in enumerate(data, 1):
        cell = ws.cell(row=r, column=col, value=val)
        cell.alignment = wrap
        cell.border = thin_border
        if is_group:
            cell.font = group_font
            cell.fill = group_fill
        elif col == 5:
            if val.startswith("✅"):
                cell.font = green_font
            elif val.startswith("⚠️"):
                cell.font = yellow_font
    r += 1

ws.auto_filter.ref = f"A1:E{r-1}"
ws.freeze_panes = "A2"

output = r"d:\2026\Techport\Mapping_Module_SanGDCN.xlsx"
wb.save(output)
print(f"Saved: {output}")
