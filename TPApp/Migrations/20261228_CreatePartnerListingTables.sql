-- ============================================================
-- Nhận tin từ sàn đối tác (Sàn Cần Thơ - mekongx.vn)
-- Tin nhận về nằm trong SanPhamCNTB với SiteId riêng của sàn đối tác (1 = site chính).
-- PartnerListings lưu cặp (SiteId, SourceId) để chống trùng. Duyệt tin bằng StatusId của SanPhamCNTB.
-- Chạy TRƯỚC khi chép bản code mới. Chạy lại nhiều lần không lỗi.
-- ============================================================

-- SiteId 15 phải khớp với cấu hình PartnerSync:SiteId.
IF EXISTS (SELECT 1 FROM dbo.RootSite WHERE SiteId = 15 AND ISNULL(DomainURL, '') NOT LIKE '%mekongx.vn%')
BEGIN
    RAISERROR (N'SiteId = 15 đã dùng cho sàn khác. Chọn số khác trong file này và trong PartnerSync:SiteId.', 16, 1);
    SET NOEXEC ON;
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.RootSite WHERE SiteId = 15)
    INSERT INTO dbo.RootSite (SiteId, SiteName, DomainURL, Domain, LanguageId, ParentId, Created, Creator)
    VALUES (15, N'Cần Thơ', N'https://mekongx.vn/', N'mekongx.vn', 1, 0, GETDATE(), N'partner-sync');
GO

IF OBJECT_ID('dbo.PartnerListings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PartnerListings (
        Id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SiteId           INT            NOT NULL,
        SourceId         INT            NOT NULL,
        SanPhamId        INT            NOT NULL,
        SourceUrl        NVARCHAR(1000) NULL,
        SourceCategories NVARCHAR(1000) NULL,
        OrganizationName NVARCHAR(500)  NULL,
        SourceUpdated    DATETIME       NULL,
        ContentHash      VARCHAR(64)    NOT NULL,
        DuplicateOfId    INT            NULL,
        RemovedAt        DATETIME       NULL,
        FirstSyncedAt    DATETIME       NOT NULL,
        LastSeenAt       DATETIME       NOT NULL,
        CONSTRAINT FK_PartnerListings_SanPhamCNTB FOREIGN KEY (SanPhamId)
            REFERENCES dbo.SanPhamCNTB (ID) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX UX_PartnerListings_Source ON dbo.PartnerListings (SiteId, SourceId);
    CREATE UNIQUE INDEX UX_PartnerListings_SanPham ON dbo.PartnerListings (SanPhamId);
END
GO

IF OBJECT_ID('dbo.PartnerSyncStates', 'U') IS NULL
    CREATE TABLE dbo.PartnerSyncStates (
        SiteId         INT            NOT NULL PRIMARY KEY,
        LastServerTime DATETIME       NULL,
        LastFullSyncAt DATETIME       NULL,
        LastAttemptAt  DATETIME       NULL,
        LastSuccessAt  DATETIME       NULL,
        LastMessage    NVARCHAR(1000) NULL
    );
GO

SET NOEXEC OFF;
GO
