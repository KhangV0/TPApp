-- ============================================================
-- Tham số hệ thống: kết nối API Sàn Cần Thơ (PARTNER_CT_*).
-- Chạy lại nhiều lần không ghi đè giá trị đã khai báo.
-- client_id / client_secret: nhập trong CMS, KHÔNG ghi vào file này.
-- ============================================================
INSERT INTO dbo.SYS_PARAMETERS (Name, Val, Description, IsSystem, Activated, Domain, LanguageId, ParentId, SiteId)
SELECT v.Name, v.Val, v.Description, 1, 1, N'techport', 1, 0, 1
FROM (VALUES
    (N'PARTNER_CT_API_BASE',            N'https://mekongx.vn/api/v1', N'Sàn Cần Thơ: địa chỉ API'),
    (N'PARTNER_CT_CLIENT_ID',           N'',   N'Sàn Cần Thơ: mã kết nối (client_id)'),
    (N'PARTNER_CT_SECRET',              N'',   N'Sàn Cần Thơ: mật khẩu kết nối (client_secret)'),
    (N'PARTNER_CT_ENABLED',             N'0',  N'Sàn Cần Thơ: tự động lấy tin hằng ngày (1 = bật, 0 = tắt)'),
    (N'PARTNER_CT_DAILY_HOUR',          N'2',  N'Sàn Cần Thơ: giờ bắt đầu lấy tin hằng ngày (0-23)'),
    (N'PARTNER_CT_FULL_SYNC_DAYS',      N'7',  N'Sàn Cần Thơ: số ngày giữa 2 lần lấy lại toàn bộ'),
    (N'PARTNER_CT_REQUESTS_PER_MINUTE', N'50', N'Sàn Cần Thơ: số lượt gọi API tối đa mỗi phút')
) v (Name, Val, Description)
WHERE NOT EXISTS (SELECT 1 FROM dbo.SYS_PARAMETERS p WHERE p.Name = v.Name);
GO
