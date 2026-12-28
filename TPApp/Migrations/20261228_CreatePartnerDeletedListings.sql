-- ============================================================
-- Tin sàn đối tác đã xóa trong CMS: giữ ID gốc để không lấy về lại.
-- Chạy sau 20261228_CreatePartnerListingTables.sql, TRƯỚC khi chép bản code mới.
-- ============================================================
IF OBJECT_ID('dbo.PartnerDeletedListings', 'U') IS NULL
    CREATE TABLE dbo.PartnerDeletedListings (
        SiteId    INT           NOT NULL,
        SourceId  INT           NOT NULL,
        Name      NVARCHAR(200) NULL,
        DeletedAt DATETIME      NOT NULL,
        DeletedBy NVARCHAR(100) NULL,
        CONSTRAINT PK_PartnerDeletedListings PRIMARY KEY (SiteId, SourceId)
    );
GO
