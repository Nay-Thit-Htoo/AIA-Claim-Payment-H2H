-- ============================================
-- AIA Claim Payment H2H - Database Creation Script
-- ============================================
-- Database: ClaimsDb
-- Tables: ClaimFile, ConfigSetting, IL_Claim, CRM_Claim, COAST_Claim,
--         Matched_Report_Transfer, Failed_Report_Alert
-- ============================================

-- Drop existing tables (in dependency order)
IF OBJECT_ID('dbo.Matched_Report_Transfer', 'U') IS NOT NULL DROP TABLE dbo.Matched_Report_Transfer;
IF OBJECT_ID('dbo.Failed_Report_Alert', 'U') IS NOT NULL DROP TABLE dbo.Failed_Report_Alert;
IF OBJECT_ID('dbo.IL_Claim', 'U') IS NOT NULL DROP TABLE dbo.IL_Claim;
IF OBJECT_ID('dbo.CRM_Claim', 'U') IS NOT NULL DROP TABLE dbo.CRM_Claim;
IF OBJECT_ID('dbo.COAST_Claim', 'U') IS NOT NULL DROP TABLE dbo.COAST_Claim;
IF OBJECT_ID('dbo.ConfigSetting', 'U') IS NOT NULL DROP TABLE dbo.ConfigSetting;
IF OBJECT_ID('dbo.ClaimFile', 'U') IS NOT NULL DROP TABLE dbo.ClaimFile;

-- ============================================
-- 1. ClaimFile Table
-- ============================================
CREATE TABLE dbo.ClaimFile (
    ClaimFileID    INT IDENTITY(1,1) PRIMARY KEY,
    Name           NVARCHAR(255) NOT NULL,
    Path           NVARCHAR(500) NOT NULL,
    FileType       NVARCHAR(50) NULL,
    TotalCount     INT NOT NULL DEFAULT 0,
    SuccessCount   INT NOT NULL DEFAULT 0,
    RejectCount    INT NOT NULL DEFAULT 0,
    CreatedDate    DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedDate    DATETIME NOT NULL DEFAULT GETDATE()
);

-- ============================================
-- 2. Config Setting Table
-- ============================================
CREATE TABLE dbo.ConfigSetting (
    ID           INT IDENTITY(1,1) PRIMARY KEY,
    Name         NVARCHAR(255) NOT NULL,
    [Key]        NVARCHAR(255) NOT NULL UNIQUE,
    Value        NVARCHAR(MAX) NOT NULL,
    IsActive     BIT NOT NULL DEFAULT 1,
    CreatedDate  DATETIME NOT NULL DEFAULT GETDATE(),
    UpdateDate   DATETIME NOT NULL DEFAULT GETDATE()
);

-- ============================================
-- 3. IL Claim Table
-- ============================================
CREATE TABLE dbo.IL_Claim (
    IL_ID                      INT IDENTITY(1,1) PRIMARY KEY,
    ClaimFileID                INT NOT NULL,
    RegisterDate               DATETIME NULL,
    RegisterTime               TIME NULL,
    RegisterAmount             DECIMAL(18,2) NULL,
    TransactionDate            DATETIME NULL,
    [Time stamp]               DATETIME NULL,
    [Type of Benefit]          NVARCHAR(100) NULL,
    [Policy No]                NVARCHAR(100) NULL,
    [Policy Holder Name]       NVARCHAR(255) NULL,
    [Name of Bank]             NVARCHAR(255) NULL,
    [Name of Account Holder]   NVARCHAR(255) NULL,
    [Account Number]           NVARCHAR(100) NULL,
    [Payment Amount]           DECIMAL(18,2) NULL,
    [Payment Requested by]     NVARCHAR(255) NULL,
    [Payment Approved date]    DATETIME NULL,
    [Payment Approved by]      NVARCHAR(255) NULL,
    [Payment Authorised date]  DATETIME NULL,
    [Authorised by]            NVARCHAR(255) NULL,
    [Payment date]             DATETIME NULL,
    [Payment No]               NVARCHAR(100) NULL,
    CreatedDate                DATETIME NOT NULL DEFAULT GETDATE(),
    UpdateDate                 DATETIME NOT NULL DEFAULT GETDATE(),
    [Status]                   NVARCHAR(20) NOT NULL DEFAULT 'Invalid' CHECK ([Status] IN ('Invalid','Valid','Matched','Rejected')),
    [Reason]                   NVARCHAR(MAX) NULL,
    CONSTRAINT FK_IL_Claim_ClaimFile FOREIGN KEY (ClaimFileID) REFERENCES dbo.ClaimFile(ClaimFileID)
);

-- ============================================
-- 4. CRM Claim Table
-- ============================================
CREATE TABLE dbo.CRM_Claim (
    CRM_ID                    INT IDENTITY(1,1) PRIMARY KEY,
    ClaimFileID               INT NOT NULL,
    [Case Number]             NVARCHAR(100) NULL,
    [Owner]                   NVARCHAR(255) NULL,
    [Finance Date]            DATETIME NULL,
    [Policy Holder Name]      NVARCHAR(255) NULL,
    [Group Master Policy]     NVARCHAR(100) NULL,
    [Policy No]               NVARCHAR(100) NULL,
    [Bank Account Name]       NVARCHAR(255) NULL,
    [Bank Account No.]        NVARCHAR(100) NULL,
    [Type of Benefit]         NVARCHAR(100) NULL,
    [Type of Payment]         NVARCHAR(100) NULL,
    [Total Claim Payable Amount] DECIMAL(18,2) NULL,
    [Bank Name]               NVARCHAR(255) NULL,
    [Bank]                    NVARCHAR(255) NULL,
    [Banca/Agent]             NVARCHAR(255) NULL,
    [System (Yes/No)]         BIT NULL DEFAULT 0,
    [DOA Approver]            NVARCHAR(255) NULL,
    [DOA Authorizer]          NVARCHAR(255) NULL,
    [Claim +G5]               NVARCHAR(MAX) NULL,
    [Case Type]               NVARCHAR(100) NULL,
    [Channel]                 NVARCHAR(100) NULL,
    [Case Category]           NVARCHAR(100) NULL,
    CreatedDate               DATETIME NOT NULL DEFAULT GETDATE(),
    UpdateDate                DATETIME NOT NULL DEFAULT GETDATE(),
    [Status]                  NVARCHAR(20) NOT NULL DEFAULT 'Invalid' CHECK ([Status] IN ('Invalid','Valid','Matched','Rejected')),
    [Reason]                  NVARCHAR(MAX) NULL,
    CONSTRAINT FK_CRM_Claim_ClaimFile FOREIGN KEY (ClaimFileID) REFERENCES dbo.ClaimFile(ClaimFileID)
);

-- ============================================
-- 5. COAST Claim Table
-- ============================================
CREATE TABLE dbo.COAST_Claim (
    COAST_ID          INT IDENTITY(1,1) PRIMARY KEY,
    ClaimFileID       INT NOT NULL,
    [Source]          NVARCHAR(100) NULL,
    [Batch No]        NVARCHAR(100) NULL,
    [Voucher Number]  NVARCHAR(100) NULL,
    [Tran Date]       DATETIME NULL,
    [Dept Code]       NVARCHAR(50) NULL,
    [Desk Code]       NVARCHAR(50) NULL,
    [AC Code]         NVARCHAR(50) NULL,
    [Description]     NVARCHAR(MAX) NULL,
    [Due Date]        DATETIME NULL,
    [Suspense No]     NVARCHAR(100) NULL,
    [Policy No]       NVARCHAR(100) NULL,
    [Sub]             NVARCHAR(100) NULL,
    [Office]          NVARCHAR(100) NULL,
    [Prod Code]       NVARCHAR(50) NULL,
    [Tran Code]       NVARCHAR(50) NULL,
    [AGY-Agent Code]  NVARCHAR(50) NULL,
    [TY]              NVARCHAR(10) NULL,
    [Curr Code]       NVARCHAR(10) NULL,
    [Debit]           DECIMAL(18,2) NULL DEFAULT 0,
    [Credit]          DECIMAL(18,2) NULL DEFAULT 0,
    [Account Code]    NVARCHAR(50) NULL,
    [Claim Payment No] NVARCHAR(100) NULL,
    [Biz Source]      NVARCHAR(100) NULL,
    [Reference No]    NVARCHAR(100) NULL,
    CreatedDate       DATETIME NOT NULL DEFAULT GETDATE(),
    UpdateDate        DATETIME NOT NULL DEFAULT GETDATE(),
    [Status]          NVARCHAR(20) NOT NULL DEFAULT 'Invalid' CHECK ([Status] IN ('Invalid','Valid','Matched','Rejected')),
    [Reason]          NVARCHAR(MAX) NULL,
    CONSTRAINT FK_COAST_Claim_ClaimFile FOREIGN KEY (ClaimFileID) REFERENCES dbo.ClaimFile(ClaimFileID)
);

-- ============================================
-- 6. Matched Report Transfer Table
-- ============================================
CREATE TABLE dbo.Matched_Report_Transfer (
    ID                          INT IDENTITY(1,1) PRIMARY KEY,
    CRM_ID                      INT NULL,
    COAST_ID                    INT NULL,
    IL_ID                       INT NULL,
    [Report Message ID]         UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID() UNIQUE,
    [ReportName]                NVARCHAR(255) NULL,
    [ValueDate]                 DATETIME NULL,
    [Payment Type]              NVARCHAR(100) NULL,
    [Currency]                  NVARCHAR(10) NULL,
    [Amount]                    DECIMAL(18,2) NULL DEFAULT 0,
    [Exchange Method]           NVARCHAR(100) NULL,
    [Purpose Of Remittance]     NVARCHAR(255) NULL,
    [Beneficiary Account No]    NVARCHAR(100) NULL,
    [Beneficiary Name]          NVARCHAR(255) NULL,
    [Beneficiary Address]       NVARCHAR(MAX) NULL,
    [Beneficiary City]          NVARCHAR(100) NULL,
    [Beneficiary Country]       NVARCHAR(100) NULL,
    [Beneficiary Bank Name]     NVARCHAR(255) NULL,
    [Branch Name Address]       NVARCHAR(MAX) NULL,
    [City]                      NVARCHAR(100) NULL,
    [Country]                   NVARCHAR(100) NULL,
    [Settlement Account No]     NVARCHAR(100) NULL,
    [Bank Charges]              DECIMAL(18,2) NULL DEFAULT 0,
    [Charges Account No]        NVARCHAR(100) NULL,
    [Information To Remittance Bank] NVARCHAR(MAX) NULL,
    [Message To Beneficiary]    NVARCHAR(MAX) NULL,
    [Beneficiary Email Address 1] NVARCHAR(255) NULL,
    [Beneficiary Email Address 2] NVARCHAR(255) NULL,
    [Contents]                  NVARCHAR(MAX) NULL,
    [Customer Reference]        NVARCHAR(255) NULL,
    [Request]                   NVARCHAR(MAX) NULL,
    [Response]                  NVARCHAR(MAX) NULL,
    [RetryCount]                INT NOT NULL DEFAULT 0,
    [Status]                    NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK ([Status] IN ('Pending','Success','Failed')),
    [CreatedDate]               DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_MRT_CRM FOREIGN KEY (CRM_ID) REFERENCES dbo.CRM_Claim(CRM_ID),
    CONSTRAINT FK_MRT_COAST FOREIGN KEY (COAST_ID) REFERENCES dbo.COAST_Claim(COAST_ID),
    CONSTRAINT FK_MRT_IL FOREIGN KEY (IL_ID) REFERENCES dbo.IL_Claim(IL_ID)
);

-- ============================================
-- 7. Failed Report Alert Table
-- ============================================
CREATE TABLE dbo.Failed_Report_Alert (
    ID              INT IDENTITY(1,1) PRIMARY KEY,
    CRM_ID          INT NULL,
    COAST_ID        INT NULL,
    IL_ID           INT NULL,
    [RecipientEmail] NVARCHAR(255) NULL,
    [CcEmail]       NVARCHAR(255) NULL,
    [Subject]       NVARCHAR(255) NULL,
    [Status]        NVARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK ([Status] IN ('Pending','Success','Failed')),
    [Response]      NVARCHAR(MAX) NULL,
    [RetryCount]    INT NOT NULL DEFAULT 0,
    [CreatedDate]   DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_FRA_CRM FOREIGN KEY (CRM_ID) REFERENCES dbo.CRM_Claim(CRM_ID),
    CONSTRAINT FK_FRA_COAST FOREIGN KEY (COAST_ID) REFERENCES dbo.COAST_Claim(COAST_ID),
    CONSTRAINT FK_FRA_IL FOREIGN KEY (IL_ID) REFERENCES dbo.IL_Claim(IL_ID)
);

-- ============================================
-- Indexes for Matching Performance
-- ============================================
CREATE INDEX IX_IL_Claim_Match ON dbo.IL_Claim ([Policy No], [Payment Amount], [TransactionDate]);
CREATE INDEX IX_CRM_Claim_Match_IL ON dbo.CRM_Claim ([Policy No], [Total Claim Payable Amount], [Finance Date]);
CREATE INDEX IX_CRM_Claim_Match_Coast ON dbo.CRM_Claim ([Policy No], [Claim Payment No], [Finance Date]);
CREATE INDEX IX_COAST_Claim_Match ON dbo.COAST_Claim ([Policy No], [Credit], [Prod Code], [Tran Date]);

-- Indexes for ConfigSetting lookup
CREATE INDEX IX_ConfigSetting_Key ON dbo.ConfigSetting ([Key]) WHERE IsActive = 1;

-- Indexes for Matching/Transfer status
CREATE INDEX IX_Matched_Report_Transfer_Status ON dbo.Matched_Report_Transfer ([Status]);
CREATE INDEX IX_Failed_Report_Alert_Status ON dbo.Failed_Report_Alert ([Status]);

-- Indexes for FK columns
CREATE INDEX IX_IL_Claim_ClaimFileID ON dbo.IL_Claim (ClaimFileID);
CREATE INDEX IX_CRM_Claim_ClaimFileID ON dbo.CRM_Claim (ClaimFileID);
CREATE INDEX IX_COAST_Claim_ClaimFileID ON dbo.COAST_Claim (ClaimFileID);

-- ============================================
-- Seed Default ConfigSetting Values
-- ============================================
-- Authentication credentials
INSERT INTO dbo.ConfigSetting (Name, [Key], Value, IsActive, CreatedDate, UpdateDate)
VALUES 
    ('Admin Username', 'Auth:AdminUsername', 'admin', 1, GETDATE(), GETDATE()),
    ('Admin Password', 'Auth:AdminPassword', 'admin123', 1, GETDATE(), GETDATE()),
    ('JWT Secret Key', 'Auth:JwtSecretKey', 'DefaultSecretKey12345678901234567890', 1, GETDATE(), GETDATE()),
    ('JWT Issuer', 'Auth:JwtIssuer', 'ClaimsAPI', 1, GETDATE(), GETDATE()),
    ('JWT Audience', 'Auth:JwtAudience', 'ClaimsClient', 1, GETDATE(), GETDATE()),
    ('JWT Expiry Minutes', 'Auth:JwtExpiryMinutes', '60', 1, GETDATE(), GETDATE());

-- SFTP Configuration (Live & Test Environments)
INSERT INTO dbo.ConfigSetting (Name, [Key], Value, IsActive, CreatedDate, UpdateDate)
VALUES 
    ('SFTP Connection ID', 'Sftp:ConnectionId', 'SFTP_CONN_001', 1, GETDATE(), GETDATE()),
    ('SFTP Environment', 'Sftp:Environment', 'Live', 1, GETDATE(), GETDATE()),
    ('SFTP Server FQDN', 'Sftp:ServerFQDN', 'localhost', 1, GETDATE(), GETDATE()),
    ('SFTP Port', 'Sftp:Port', '22', 1, GETDATE(), GETDATE()),
    ('SFTP Username', 'Sftp:Username', 'claimsuser', 1, GETDATE(), GETDATE()),
    ('SFTP Customer Private Key Path', 'Sftp:CustomerPrivateKeyPath', '', 1, GETDATE(), GETDATE()),
    ('SFTP Connection Password', 'Sftp:ConnectionPassword', '', 1, GETDATE(), GETDATE()),
    ('SFTP Bank Host Public Key', 'Sftp:BankHostPublicKey', 'ssh-rsa ', 1, GETDATE(), GETDATE()),
    ('SFTP Remote Directory', 'Sftp:RemoteDirectory', '/uploads/reports/', 1, GETDATE(), GETDATE());

-- PGP Configuration
INSERT INTO dbo.ConfigSetting (Name, [Key], Value, IsActive, CreatedDate, UpdateDate)
VALUES 
    ('PGP Public Key Path', 'Pgp:PublicKeyPath', '', 1, GETDATE(), GETDATE()),
    ('PGP Private Key Path', 'Pgp:PrivateKeyPath', '', 1, GETDATE(), GETDATE()),
    ('PGP Passphrase', 'Pgp:Passphrase', '', 1, GETDATE(), GETDATE());

-- Retry Policy Configuration
INSERT INTO dbo.ConfigSetting (Name, [Key], Value, IsActive, CreatedDate, UpdateDate)
VALUES 
    ('Retry Max Attempts', 'Retry:MaxAttempts', '3', 1, GETDATE(), GETDATE()),
    ('Retry Delay Seconds', 'Retry:DelaySeconds', '5', 1, GETDATE(), GETDATE()),
    ('Retry Max Delay Seconds', 'Retry:MaxDelaySeconds', '60', 1, GETDATE(), GETDATE()),
    ('Retry Enable Exponential Backoff', 'Retry:EnableExponentialBackoff', 'true', 1, GETDATE(), GETDATE());

-- Scheduler Job Configuration
INSERT INTO dbo.ConfigSetting (Name, [Key], Value, IsActive, CreatedDate, UpdateDate)
VALUES 
    ('Sftp Report Transfer Cron', 'Job:SftpReportTransfer:Cron', '0 */1 * * *', 1, GETDATE(), GETDATE()),
    ('Sftp Report Transfer IsActive', 'Job:SftpReportTransfer:IsActive', 'true', 1, GETDATE(), GETDATE()),
    ('Failed Report Email Cron', 'Job:FailedReportEmail:Cron', '0 */15 * * *', 1, GETDATE(), GETDATE()),
    ('Failed Report Email IsActive', 'Job:FailedReportEmail:IsActive', 'true', 1, GETDATE(), GETDATE());

-- SMTP Configuration
INSERT INTO dbo.ConfigSetting (Name, [Key], Value, IsActive, CreatedDate, UpdateDate)
VALUES 
    ('SMTP Host', 'Smtp:Host', 'localhost', 1, GETDATE(), GETDATE()),
    ('SMTP Port', 'Smtp:Port', '25', 1, GETDATE(), GETDATE()),
    ('SMTP Username', 'Smtp:Username', '', 1, GETDATE(), GETDATE()),
    ('SMTP Password', 'Smtp:Password', '', 1, GETDATE(), GETDATE()),
    ('SMTP Use SSL', 'Smtp:UseSsl', 'true', 1, GETDATE(), GETDATE());

-- ============================================
-- End of Script
-- ============================================