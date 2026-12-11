-- PASSWORDMANAGER Database Creation Script
CREATE DATABASE [PASSWORDMANAGER]
GO

USE [PASSWORDMANAGER]
GO

-- Users Table
CREATE TABLE [dbo].[Users](
    [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [LoginName] [nvarchar](50) NOT NULL,
    [Password] [nvarchar](255) NOT NULL,
    [RealName] [nvarchar](100) NULL,
    [EmailAddress] [nvarchar](100) NULL,
    [Avatar] [nvarchar](255) NULL,
    [Status] [int] NOT NULL DEFAULT 1,
    [Telephone] [nvarchar](20) NULL,
    [Qq] [nvarchar](50) NULL,
    [WebsiteUrl] [nvarchar](255) NULL,
    [CreatedOn] [datetime] NOT NULL DEFAULT GETDATE(),
    [CreatedIp] [nvarchar](50) NULL,
    [LoginCount] [int] NOT NULL DEFAULT 0,
    [LatestLoginDate] [datetime] NULL,
    [LatestLoginIp] [nvarchar](50) NULL,
    [ModifiedOn] [datetime] NULL,
    [Type] [int] NOT NULL DEFAULT 1
)
GO

-- PasswordRecords Table
CREATE TABLE [dbo].[PasswordRecords](
    [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UserId] [int] NOT NULL,
    [Title] [nvarchar](255) NOT NULL,
    [Url] [nvarchar](500) NULL,
    [Category] [nvarchar](100) NOT NULL,
    [Username] [nvarchar](100) NOT NULL,
    [EncryptedPassword] [nvarchar](max) NOT NULL,
    [Notes] [nvarchar](1000) NULL,
    [CreatedDate] [datetime] NOT NULL DEFAULT GETDATE(),
    [ModifiedDate] [datetime] NOT NULL DEFAULT GETDATE(),
    [IsActive] [bit] NOT NULL DEFAULT 1,
    [PasswordLength] [int] NOT NULL DEFAULT 12,
    [IncludeNumbers] [bit] NOT NULL DEFAULT 1,
    [IncludeSpecialChars] [bit] NOT NULL DEFAULT 1
)
GO

-- Indexes
CREATE UNIQUE INDEX [IX_Users_LoginName] ON [dbo].[Users] ([LoginName])
GO
CREATE INDEX [IX_Users_EmailAddress] ON [dbo].[Users] ([EmailAddress])
GO
CREATE INDEX [IX_Users_Status] ON [dbo].[Users] ([Status])
GO
CREATE INDEX [IX_PasswordRecords_UserId] ON [dbo].[PasswordRecords] ([UserId])
GO
CREATE INDEX [IX_PasswordRecords_Category] ON [dbo].[PasswordRecords] ([Category])
GO
CREATE INDEX [IX_PasswordRecords_Title] ON [dbo].[PasswordRecords] ([Title])
GO
CREATE INDEX [IX_PasswordRecords_IsActive] ON [dbo].[PasswordRecords] ([IsActive])
GO
CREATE INDEX [IX_PasswordRecords_ModifiedDate] ON [dbo].[PasswordRecords] ([ModifiedDate] DESC)
GO

-- Foreign Key
ALTER TABLE [dbo].[PasswordRecords] 
ADD CONSTRAINT [FK_PasswordRecords_Users] 
FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id])
ON DELETE CASCADE
GO

-- Test Data - DÜZELTME: admin şifresinin doğru MD5 hash'i
INSERT INTO [dbo].[Users] ([LoginName], [Password], [RealName], [EmailAddress], [CreatedIp])
VALUES ('admin', '21232f297a57a5a743894a0e4a801fc3', 'System Administrator', 'admin@passwordmanager.com', '127.0.0.1')
GO

INSERT INTO [dbo].[PasswordRecords] ([UserId], [Title], [Url], [Category], [Username], [EncryptedPassword], [Notes])
VALUES 
(1, 'Google Account', 'https://gmail.com', 'E-posta', 'user@gmail.com', 'encrypted_password_1', 'Personal email account'),
(1, 'Facebook', 'https://facebook.com', 'Sosyal Medya', 'facebook_user', 'encrypted_password_2', 'Social media account'),
(1, 'Online Banking', 'https://mybank.com', 'Banka', 'bank_user', 'encrypted_password_3', 'Internet banking')
GO

PRINT 'PASSWORDMANAGER database created successfully!'
PRINT 'Default login information -> User: admin , Password: admin'
GO