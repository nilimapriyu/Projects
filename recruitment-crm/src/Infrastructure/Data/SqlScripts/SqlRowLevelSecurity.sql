-- ============================================================================
-- SQL Server Row-Level Security (RLS) for Multi-Tenant Isolation
-- Tier-3 Defense backstop against accidental cross-tenant queries
-- Stack: ASP.NET Core (.NET 9.0) + SQL Server Row-Level Security
-- ============================================================================

CREATE SCHEMA Security;
GO

-- 1. Create Tenant Security Predicate Function
-- Evaluates SESSION_CONTEXT('OrganizationId') against tenant OrganizationId column
CREATE OR ALTER FUNCTION Security.fn_TenantSecurityPredicate(@OrganizationId UNIQUEIDENTIFIER)
RETURNS TABLE
WITH SCHEMABINDING
AS
RETURN (
    SELECT 1 AS fn_securitypredicate_result
    WHERE 
        -- If sysadmin / background job has set bypass flag
        SESSION_CONTEXT(N'IsSuperAdmin') = 1
        OR
        -- Validate matching tenant session context
        @OrganizationId = CAST(SESSION_CONTEXT(N'OrganizationId') AS UNIQUEIDENTIFIER)
);
GO

-- 2. Create Security Policy on Core Multi-Tenant Tables
CREATE SECURITY POLICY Security.TenantFilterPolicy
    ADD FILTER PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Clients,
    ADD BLOCK PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Clients AFTER INSERT,

    ADD FILTER PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Jobs,
    ADD BLOCK PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Jobs AFTER INSERT,

    ADD FILTER PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Candidates,
    ADD BLOCK PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Candidates AFTER INSERT,

    ADD FILTER PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Applications,
    ADD BLOCK PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Applications AFTER INSERT,

    ADD FILTER PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Activities,
    ADD BLOCK PREDICATE Security.fn_TenantSecurityPredicate(OrganizationId) ON dbo.Activities AFTER INSERT
WITH (STATE = ON);
GO

