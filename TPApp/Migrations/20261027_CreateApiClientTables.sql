-- ============================================================
-- Open Data API: tài khoản client (bên thứ 3) + nhật ký request
-- Theo Thỏa thuận hợp tác Sở KH&CN TP.HCM – Sở KH&CN Lâm Đồng (Điều 6.3)
-- Run on TechMartNew database
-- ============================================================

IF OBJECT_ID('dbo.ApiClients', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApiClients (
        Id                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name               NVARCHAR(200)  NOT NULL,
        ClientId           VARCHAR(64)    NOT NULL,
        SecretHash         VARCHAR(512)   NOT NULL,
        Scopes             VARCHAR(500)   NOT NULL CONSTRAINT DF_ApiClients_Scopes DEFAULT ('technologies;organizations;experts'),
        AllowedIps         VARCHAR(1000)  NULL,
        RateLimitPerMinute INT            NOT NULL CONSTRAINT DF_ApiClients_RateLimit DEFAULT (60),
        IsActive           BIT            NOT NULL CONSTRAINT DF_ApiClients_IsActive DEFAULT (1),
        ExpiresAt          DATETIME       NULL,
        LastUsedAt         DATETIME       NULL,
        Note               NVARCHAR(1000) NULL,
        Created            DATETIME       NOT NULL CONSTRAINT DF_ApiClients_Created DEFAULT (GETDATE()),
        CreatedBy          NVARCHAR(50)   NULL,
        Modified           DATETIME       NULL,
        Modifier           NVARCHAR(50)   NULL
    );
    CREATE UNIQUE INDEX UX_ApiClients_ClientId ON dbo.ApiClients (ClientId);
END

IF OBJECT_ID('dbo.ApiRequestLogs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApiRequestLogs (
        Id          BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ApiClientId INT           NULL,
        Method      VARCHAR(10)   NOT NULL,
        Path        VARCHAR(500)  NOT NULL,
        QueryString NVARCHAR(1000) NULL,
        StatusCode  INT           NOT NULL,
        DurationMs  INT           NOT NULL,
        ClientIp    VARCHAR(64)   NULL,
        Created     DATETIME      NOT NULL CONSTRAINT DF_ApiRequestLogs_Created DEFAULT (GETDATE())
    );
    CREATE INDEX IX_ApiRequestLogs_Client_Created ON dbo.ApiRequestLogs (ApiClientId, Created);
END
