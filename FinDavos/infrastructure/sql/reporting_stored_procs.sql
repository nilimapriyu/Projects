-- FinDavos ReportingService Stored Procedures (SQL Server)

CREATE OR ALTER PROCEDURE dbo.sp_GetDashboardMetrics
    @UserSubjectId NVARCHAR(128),
    @IsAdmin BIT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(1)
         FROM dbo.Reports r
         INNER JOIN dbo.Folders f ON r.FolderId = f.Id
         WHERE r.IsDeleted = 0 AND f.IsDeleted = 0
           AND (@IsAdmin = 1 OR r.OwnerSubjectId = @UserSubjectId OR f.OwnerSubjectId = @UserSubjectId
                OR EXISTS (SELECT 1 FROM dbo.FolderPermissions fp WHERE fp.FolderId = f.Id AND fp.UserSubjectId = @UserSubjectId AND fp.IsDeleted = 0))) AS TotalReports,
        (SELECT COUNT(1)
         FROM dbo.Folders f
         WHERE f.IsDeleted = 0
           AND (@IsAdmin = 1 OR f.OwnerSubjectId = @UserSubjectId
                OR EXISTS (SELECT 1 FROM dbo.FolderPermissions fp WHERE fp.FolderId = f.Id AND fp.UserSubjectId = @UserSubjectId AND fp.IsDeleted = 0))) AS TotalFolders;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetFolderTreeWithCounts
    @UserSubjectId NVARCHAR(128),
    @IsAdmin BIT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        f.Id,
        f.Name,
        f.ParentFolderId,
        f.OwnerSubjectId,
        COUNT(r.Id) AS ReportCount
    FROM dbo.Folders f
    LEFT JOIN dbo.Reports r ON r.FolderId = f.Id AND r.IsDeleted = 0
    WHERE f.IsDeleted = 0
      AND (@IsAdmin = 1 OR f.OwnerSubjectId = @UserSubjectId
           OR EXISTS (SELECT 1 FROM dbo.FolderPermissions fp WHERE fp.FolderId = f.Id AND fp.UserSubjectId = @UserSubjectId AND fp.IsDeleted = 0))
    GROUP BY f.Id, f.Name, f.ParentFolderId, f.OwnerSubjectId
    ORDER BY f.Name;
END;
GO
