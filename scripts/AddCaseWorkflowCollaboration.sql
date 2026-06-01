BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE TABLE [CaseParticipants] (
        [Id] uniqueidentifier NOT NULL,
        [CaseId] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Role] nvarchar(50) NOT NULL,
        [Notes] nvarchar(500) NULL,
        [JoinedAt] datetime2 NOT NULL,
        [LeftAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [CreatedById] uniqueidentifier NULL,
        [UpdatedById] uniqueidentifier NULL,
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_CaseParticipants] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CaseParticipants_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CaseParticipants_AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CaseParticipants_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CaseParticipants_Cases_CaseId] FOREIGN KEY ([CaseId]) REFERENCES [Cases] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE TABLE [InternalCaseReferrals] (
        [Id] uniqueidentifier NOT NULL,
        [CaseId] uniqueidentifier NOT NULL,
        [PersonId] uniqueidentifier NOT NULL,
        [FromUserId] uniqueidentifier NOT NULL,
        [ToUserId] uniqueidentifier NOT NULL,
        [ServiceArea] nvarchar(150) NOT NULL,
        [Instructions] nvarchar(1000) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
        [ReferredAt] datetime2 NOT NULL,
        [DueDate] datetime2 NULL,
        [CompletedAt] datetime2 NULL,
        [CompletionNotes] nvarchar(1000) NULL,
        [ParentReferralId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [CreatedById] uniqueidentifier NULL,
        [UpdatedById] uniqueidentifier NULL,
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_InternalCaseReferrals] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InternalCaseReferrals_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InternalCaseReferrals_AspNetUsers_FromUserId] FOREIGN KEY ([FromUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InternalCaseReferrals_AspNetUsers_ToUserId] FOREIGN KEY ([ToUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InternalCaseReferrals_AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InternalCaseReferrals_Cases_CaseId] FOREIGN KEY ([CaseId]) REFERENCES [Cases] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InternalCaseReferrals_InternalCaseReferrals_ParentReferralId] FOREIGN KEY ([ParentReferralId]) REFERENCES [InternalCaseReferrals] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InternalCaseReferrals_Persons_PersonId] FOREIGN KEY ([PersonId]) REFERENCES [Persons] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE TABLE [UserNotifications] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] uniqueidentifier NOT NULL,
        [Type] nvarchar(80) NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Message] nvarchar(1000) NOT NULL,
        [CaseId] uniqueidentifier NULL,
        [InternalReferralId] uniqueidentifier NULL,
        [IsRead] bit NOT NULL,
        [ReadAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [CreatedById] uniqueidentifier NULL,
        [UpdatedById] uniqueidentifier NULL,
        [IsActive] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_UserNotifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserNotifications_AspNetUsers_CreatedById] FOREIGN KEY ([CreatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserNotifications_AspNetUsers_UpdatedById] FOREIGN KEY ([UpdatedById]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserNotifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserNotifications_Cases_CaseId] FOREIGN KEY ([CaseId]) REFERENCES [Cases] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserNotifications_InternalCaseReferrals_InternalReferralId] FOREIGN KEY ([InternalReferralId]) REFERENCES [InternalCaseReferrals] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CaseParticipants_CaseId_UserId] ON [CaseParticipants] ([CaseId], [UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_CaseParticipants_CreatedById] ON [CaseParticipants] ([CreatedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_CaseParticipants_UpdatedById] ON [CaseParticipants] ([UpdatedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_CaseParticipants_UserId] ON [CaseParticipants] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_InternalCaseReferrals_CaseId] ON [InternalCaseReferrals] ([CaseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_InternalCaseReferrals_CreatedById] ON [InternalCaseReferrals] ([CreatedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_InternalCaseReferrals_FromUserId] ON [InternalCaseReferrals] ([FromUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_InternalCaseReferrals_ParentReferralId] ON [InternalCaseReferrals] ([ParentReferralId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_InternalCaseReferrals_PersonId] ON [InternalCaseReferrals] ([PersonId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_InternalCaseReferrals_ToUserId_Status] ON [InternalCaseReferrals] ([ToUserId], [Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_InternalCaseReferrals_UpdatedById] ON [InternalCaseReferrals] ([UpdatedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_UserNotifications_CaseId] ON [UserNotifications] ([CaseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_UserNotifications_CreatedById] ON [UserNotifications] ([CreatedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_UserNotifications_InternalReferralId] ON [UserNotifications] ([InternalReferralId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_UserNotifications_UpdatedById] ON [UserNotifications] ([UpdatedById]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    CREATE INDEX [IX_UserNotifications_UserId_IsRead_CreatedAt] ON [UserNotifications] ([UserId], [IsRead], [CreatedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260519193614_AddCaseWorkflowCollaboration'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260519193614_AddCaseWorkflowCollaboration', N'8.0.0');
END;
GO

COMMIT;
GO

