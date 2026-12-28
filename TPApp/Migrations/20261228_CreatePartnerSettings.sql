-- ============================================================
-- Thông tin kết nối API sàn đối tác, khai báo trong CMS.
-- Chạy TRƯỚC khi chép bản code mới.
-- ============================================================
IF OBJECT_ID('dbo.PartnerSettings', 'U') IS NULL
    CREATE TABLE dbo.PartnerSettings (
        SiteId       INT           NOT NULL CONSTRAINT PK_PartnerSettings PRIMARY KEY,
        BaseUrl      NVARCHAR(500) NOT NULL,
        ClientId     NVARCHAR(200) NULL,
        ClientSecret NVARCHAR(500) NULL,
        Enabled      BIT           NOT NULL,
        DailyHour    INT           NOT NULL,
        Modified     DATETIME      NOT NULL,
        Modifier     NVARCHAR(100) NULL
    );
GO
