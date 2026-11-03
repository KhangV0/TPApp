-- =====================================================================
-- TPApp — Deploy script 2026-08-11
--   PHẦN 1: NhaCungUng.SortId  (cột sắp xếp thủ công)
--   PHẦN 2: NhaTuVan.SortId    (cột sắp xếp thủ công — Chuyên gia)
--   PHẦN 3: dbo.uspReIndexSearchContents  (dựng lại chỉ mục tìm kiếm)
--
-- Yêu cầu: SQL Server 2016 SP1 trở lên (dùng CREATE OR ALTER).
-- Toàn bộ script idempotent — chạy lại nhiều lần không hỏng dữ liệu.
--
-- LƯU Ý: script cố ý KHÔNG có câu USE để tránh chạy nhầm DB.
--        Chọn đúng database của app (ConnectionStrings:DefaultConnection)
--        trước khi chạy.
-- =====================================================================

SET NOCOUNT ON;
GO


-- =====================================================================
-- PHẦN 1 — NhaCungUng.SortId
-- Quy ước: SortId LỚN hiển thị trước; SortId NULL xếp xuống cuối.
-- Dùng ở: /nha-cung-ung.html, dropdown chọn NCC khi đăng CNTB,
--         cột "Thứ tự" trong CMS > Nhà cung ứng.
-- =====================================================================
PRINT '=== PHAN 1: NhaCungUng.SortId ===';
GO

-- 1.1 Thêm cột
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'NhaCungUng' AND COLUMN_NAME = 'SortId')
BEGIN
    ALTER TABLE dbo.NhaCungUng ADD SortId INT NULL;
    PRINT '  [+] Da them cot SortId vao dbo.NhaCungUng';
END
ELSE
BEGIN
    PRINT '  [=] Cot SortId da ton tai';
END
GO

-- 1.2 Khởi tạo SortId = CungUngId (chỉ với bản ghi chưa có giá trị)
UPDATE dbo.NhaCungUng
SET    SortId = CungUngId
WHERE  SortId IS NULL;

PRINT '  [+] Da khoi tao SortId = CungUngId cho ' + CAST(@@ROWCOUNT AS NVARCHAR(20)) + ' ban ghi';
GO

-- 1.3 Index phục vụ ORDER BY
IF NOT EXISTS (SELECT * FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.NhaCungUng') AND name = 'IX_NhaCungUng_SortId')
BEGIN
    CREATE INDEX IX_NhaCungUng_SortId ON dbo.NhaCungUng (SortId) INCLUDE (CungUngId);
    PRINT '  [+] Da tao index IX_NhaCungUng_SortId';
END
ELSE
BEGIN
    PRINT '  [=] Index IX_NhaCungUng_SortId da ton tai';
END
GO


-- =====================================================================
-- PHẦN 2 — NhaTuVan.SortId  (Chuyên gia)
-- Quy ước: SortId LỚN hiển thị trước; SortId NULL xếp xuống cuối.
-- Dùng ở: /chuyen-gia.html và cột "Thứ tự" trong CMS > Chuyên gia.
-- =====================================================================
PRINT '=== PHAN 2: NhaTuVan.SortId ===';
GO

-- 2.1 Thêm cột
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS
               WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'NhaTuVan' AND COLUMN_NAME = 'SortId')
BEGIN
    ALTER TABLE dbo.NhaTuVan ADD SortId INT NULL;
    PRINT '  [+] Da them cot SortId vao dbo.NhaTuVan';
END
ELSE
BEGIN
    PRINT '  [=] Cot SortId da ton tai';
END
GO

-- 2.2 Khởi tạo SortId = TuVanId (chỉ với bản ghi chưa có giá trị)
UPDATE dbo.NhaTuVan
SET    SortId = TuVanId
WHERE  SortId IS NULL;

PRINT '  [+] Da khoi tao SortId = TuVanId cho ' + CAST(@@ROWCOUNT AS NVARCHAR(20)) + ' ban ghi';
GO

-- 2.3 Index phục vụ ORDER BY
IF NOT EXISTS (SELECT * FROM sys.indexes
               WHERE object_id = OBJECT_ID('dbo.NhaTuVan') AND name = 'IX_NhaTuVan_SortId')
BEGIN
    CREATE INDEX IX_NhaTuVan_SortId ON dbo.NhaTuVan (SortId) INCLUDE (TuVanId);
    PRINT '  [+] Da tao index IX_NhaTuVan_SortId';
END
ELSE
BEGIN
    PRINT '  [=] Index IX_NhaTuVan_SortId da ton tai';
END
GO


-- =====================================================================
-- PHẦN 3 — dbo.uspReIndexSearchContents
-- Store KHÔNG nhận tham số (site chỉ có 1 ngôn ngữ, LanguageId = 1).
-- Được gọi từ CMS: nút "Cập nhật chỉ mục tìm kiếm" ở góc trái dưới
-- sidebar → POST /cms/SearchIndex/Reindex.
-- =====================================================================
PRINT '=== PHAN 3: uspReIndexSearchContents ===';
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

CREATE OR ALTER PROCEDURE [dbo].[uspReIndexSearchContents]
AS
BEGIN
    SET NOCOUNT ON;
	truncate table SearchIndexContents
    ;WITH ABC AS (
        -- ═══ SanPhamCNTB: tách theo ProductType ═══
        SELECT
            s.ID AS Id,
            REPLACE(S.Name, '-', ' ') AS Title,
            S.MoTaNgan AS [Description],
            s.QuyTrinhHinhAnh AS [Image],
            '/2-cong-nghe-thiet-bi/' + CAST(s.ProductType AS NVARCHAR(10)) + '/'
                + s.QueryString + '-' + CAST(s.ID AS NVARCHAR(50)) + '.html' AS URL,
            CASE s.ProductType
                WHEN 1 THEN N'Công nghệ'
                WHEN 2 THEN N'Thiết bị'
                WHEN 3 THEN N'Tài sản trí tuệ'
            END AS TypeId,
            ISNULL(S.MoTaNgan,'') + ' ' + ISNULL(S.Thongso,'') + ' ' + ISNULL(S.UuDiem,'') AS Contents,
            s.ID AS RefId
        FROM dbo.SanPhamCNTB S
        WHERE s.StatusId = 3 AND s.LanguageId = 1

        UNION ALL
        -- ═══ NhaCungUng → Nhà cung ứng ═══
        SELECT
            s.CungUngId, S.FullName, s.DiaChi,
            '' AS [Image],
            '/nha-cung-ung/' + s.QueryString + '-' + CAST(s.CungUngId AS NVARCHAR(50)) + '.html',
            N'Nhà cung ứng',
            ISNULL(Phone,'') + ' ' + ISNULL(Email,'') + ' ' + ISNULL(Fax,'')
                + ' ' + ISNULL(Website,'') + ' ' + ISNULL(ChucNangChinh,''),
            s.CungUngId
        FROM dbo.NhaCungUng S
        WHERE s.LanguageId = 1 AND s.IsActivated = 1

        UNION ALL
        -- ═══ NhaTuVan → Chuyên gia ═══
        SELECT
            s.TuVanId, S.FullName, s.HocHam,
            s.HinhDaiDien,
            -- Route thuc te: ChuyenGiaController.Detail -> '/chuyen-gia/{slug}-{id}.html'
            '/chuyen-gia/' + s.QueryString + '-' + CAST(s.TuVanId AS NVARCHAR(50)) + '.html',
            N'Chuyên gia',
            '',
            s.TuVanId
        FROM dbo.NhaTuVan S
        WHERE s.StatusId = 3 AND s.LanguageId = 1

        UNION ALL
        -- ═══ Contents → Tin bài ═══
        SELECT
            s.Id, S.Title, S.[Description],
            s.[Image],
            '/' + CAST(s.MenuId AS NVARCHAR(50)) + '/' + s.QueryString + '-' + CAST(s.Id AS NVARCHAR(50)) + '.html',
            N'Tin bài',
            s.Contents,
            s.Id
        FROM dbo.Contents S
        WHERE s.LanguageId = 1 AND s.StatusId = 3
    )
    INSERT INTO SearchIndexContents (ImgPreview, Title, [Description], Contents, RefId, TypeName, URL, Created, Creator, LanguageId)
    SELECT A.[Image], A.Title, A.[Description], A.Contents, A.RefId, A.TypeId, A.URL, GETDATE(), 'sys', '1'
    FROM ABC A
    LEFT JOIN SearchIndexContents B ON A.TypeId = B.TypeName AND A.RefId = B.RefId
    WHERE B.Id IS NULL;

    -- Handle nulls
    UPDATE SearchIndexContents SET [Description] = '' WHERE [Description] IS NULL;
    UPDATE SearchIndexContents SET Contents = '' WHERE Contents IS NULL;
END
GO

PRINT '  [+] Da tao/cap nhat dbo.uspReIndexSearchContents';
GO


-- =====================================================================
-- PHẦN 4 — Dựng lại chỉ mục (TÙY CHỌN)
-- Store TRUNCATE toàn bộ SearchIndexContents rồi ghi lại. Trên production
-- nên chạy ngoài giờ cao điểm, hoặc bấm nút trong CMS thay vì chạy ở đây.
-- Bỏ comment 2 dòng dưới nếu muốn reindex ngay trong script này.
-- =====================================================================
-- EXEC dbo.uspReIndexSearchContents;
-- PRINT '  [+] Da dung lai chi muc tim kiem';
-- GO


-- =====================================================================
-- KIỂM TRA
-- =====================================================================
PRINT '=== KIEM TRA ===';
GO

-- 10 NCC hiển thị đầu tiên ngoài trang /nha-cung-ung.html
SELECT TOP 10 CungUngId, SortId, FullName
FROM   dbo.NhaCungUng
WHERE  LanguageId = 1 AND IsActivated = 1
ORDER  BY CASE WHEN SortId IS NULL THEN 1 ELSE 0 END, SortId DESC, Created DESC;

-- 10 Chuyên gia hiển thị đầu tiên ngoài trang /chuyen-gia.html
SELECT TOP 10 TuVanId, SortId, FullName
FROM   dbo.NhaTuVan
WHERE  LanguageId = 1 AND StatusId = 3
ORDER  BY CASE WHEN SortId IS NULL THEN 1 ELSE 0 END, SortId DESC, Created DESC;

-- Số bản ghi + URL mẫu theo từng loại trong chỉ mục
SELECT   TypeName, COUNT(*) AS SoBanGhi, MIN(URL) AS UrlMau
FROM     dbo.SearchIndexContents
GROUP BY TypeName
ORDER BY TypeName;
GO
