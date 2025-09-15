IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Actions] (
        [Id] int NOT NULL IDENTITY,
        [Type] int NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [AttachId] int NULL,
        [AttachType] nvarchar(max) NULL,
        [UserAttachId] int NULL,
        [UserAttachType] nvarchar(max) NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Actions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Activites] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Activites] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Channels] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Channels] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Demandeurs] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Login] nvarchar(255) NOT NULL,
        [Email] nvarchar(255) NOT NULL,
        [Password] nvarchar(max) NULL,
        [Sexe] int NULL,
        [Address] nvarchar(255) NULL,
        [Phone] nvarchar(255) NULL,
        [Others] nvarchar(255) NULL,
        [Otp] nvarchar(255) NULL,
        [VerifytAt] datetime2 NULL,
        [RefreshToken] nvarchar(max) NULL,
        [TokenCreated] datetime2 NULL,
        [TokenExpires] datetime2 NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Demandeurs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Fonctions] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Fonctions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Organisations] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Email] nvarchar(255) NOT NULL,
        [Address] nvarchar(max) NULL,
        [Phone] nvarchar(max) NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Organisations] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Permissions] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Permissions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Services] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Services] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [ActiviteOrganisation] (
        [ActiviteId] int NOT NULL,
        [OrganisationId] int NOT NULL,
        CONSTRAINT [PK_ActiviteOrganisation] PRIMARY KEY ([ActiviteId], [OrganisationId]),
        CONSTRAINT [FK_ActiviteOrganisation_Activites_ActiviteId] FOREIGN KEY ([ActiviteId]) REFERENCES [Activites] ([Id]),
        CONSTRAINT [FK_ActiviteOrganisation_Organisations_OrganisationId] FOREIGN KEY ([OrganisationId]) REFERENCES [Organisations] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [PermissionRole] (
        [PermissionId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_PermissionRole] PRIMARY KEY ([PermissionId], [RoleId]),
        CONSTRAINT [FK_PermissionRole_Permissions_PermissionId] FOREIGN KEY ([PermissionId]) REFERENCES [Permissions] ([Id]),
        CONSTRAINT [FK_PermissionRole_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NOT NULL,
        [Login] nvarchar(255) NOT NULL,
        [Email] nvarchar(255) NOT NULL,
        [Password] nvarchar(max) NULL,
        [Sexe] int NULL,
        [Address] nvarchar(255) NULL,
        [Phone] nvarchar(255) NULL,
        [RefreshToken] nvarchar(max) NULL,
        [TokenCreated] datetime2 NULL,
        [TokenExpires] datetime2 NULL,
        [FonctionId] int NOT NULL,
        [ServiceId] int NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Fonctions_FonctionId] FOREIGN KEY ([FonctionId]) REFERENCES [Fonctions] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Users_Services_ServiceId] FOREIGN KEY ([ServiceId]) REFERENCES [Services] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Demandes] (
        [Id] int NOT NULL IDENTITY,
        [Identifiant] nvarchar(255) NULL,
        [StartAt] datetime2 NOT NULL,
        [EndAt] datetime2 NOT NULL,
        [Place] nvarchar(255) NOT NULL,
        [Description] nvarchar(255) NULL,
        [Task] nvarchar(255) NULL,
        [IsConforme] bit NOT NULL,
        [IsPlanifier] bit NOT NULL,
        [ProcessId] nvarchar(max) NULL,
        [IsPubliReportage] bit NOT NULL,
        [UserAttachId] int NULL,
        [UserAttachType] nvarchar(max) NULL,
        [ClotureAt] datetime2 NULL,
        [ChannelId] int NOT NULL,
        [DemandeurId] int NOT NULL,
        [UserId] int NOT NULL,
        [OrganisationId] int NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Demandes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Demandes_Channels_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [Channels] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Demandes_Demandeurs_DemandeurId] FOREIGN KEY ([DemandeurId]) REFERENCES [Demandeurs] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Demandes_Organisations_OrganisationId] FOREIGN KEY ([OrganisationId]) REFERENCES [Organisations] ([Id]),
        CONSTRAINT [FK_Demandes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [RoleUser] (
        [RoleId] int NOT NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_RoleUser] PRIMARY KEY ([RoleId], [UserId]),
        CONSTRAINT [FK_RoleUser_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]),
        CONSTRAINT [FK_RoleUser_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Comments] (
        [Id] int NOT NULL IDENTITY,
        [Subject] nvarchar(255) NOT NULL,
        [Description] nvarchar(255) NOT NULL,
        [Type] int NOT NULL,
        [DemandeId] int NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Comments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Comments_Demandes_DemandeId] FOREIGN KEY ([DemandeId]) REFERENCES [Demandes] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Facturations] (
        [Id] int NOT NULL IDENTITY,
        [Reference] nvarchar(250) NOT NULL,
        [Montant] int NOT NULL,
        [Observation] nvarchar(250) NULL,
        [State] nvarchar(50) NULL,
        [DemandeId] int NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Facturations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Facturations_Demandes_DemandeId] FOREIGN KEY ([DemandeId]) REFERENCES [Demandes] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Files] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(250) NOT NULL,
        [Path] nvarchar(250) NOT NULL,
        [Page] int NULL,
        [ParutionAt] datetime2 NULL,
        [UserAttachId] int NULL,
        [UserAttachType] nvarchar(max) NULL,
        [DemandeId] int NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Files] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Files_Demandes_DemandeId] FOREIGN KEY ([DemandeId]) REFERENCES [Demandes] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE TABLE [Planifications] (
        [Id] int NOT NULL IDENTITY,
        [StartAt] datetime2 NOT NULL,
        [EndAt] datetime2 NOT NULL,
        [DemandeId] int NULL,
        [UserId] int NOT NULL,
        [Status] bit NOT NULL,
        [CreatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Planifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Planifications_Demandes_DemandeId] FOREIGN KEY ([DemandeId]) REFERENCES [Demandes] ([Id]),
        CONSTRAINT [FK_Planifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_ActiviteOrganisation_OrganisationId] ON [ActiviteOrganisation] ([OrganisationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Comments_DemandeId] ON [Comments] ([DemandeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Demandes_ChannelId] ON [Demandes] ([ChannelId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Demandes_DemandeurId] ON [Demandes] ([DemandeurId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Demandes_OrganisationId] ON [Demandes] ([OrganisationId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Demandes_UserId] ON [Demandes] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_Demandeurs_Email] ON [Demandeurs] ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_Demandeurs_Login] ON [Demandeurs] ([Login]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Facturations_DemandeId] ON [Facturations] ([DemandeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Files_DemandeId] ON [Files] ([DemandeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_Organisations_Email] ON [Organisations] ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_PermissionRole_RoleId] ON [PermissionRole] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_Permissions_Name] ON [Permissions] ([Name]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Planifications_DemandeId] ON [Planifications] ([DemandeId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Planifications_UserId] ON [Planifications] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_RoleUser_UserId] ON [RoleUser] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Users_FonctionId] ON [Users] ([FonctionId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Login] ON [Users] ([Login]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    CREATE INDEX [IX_Users_ServiceId] ON [Users] ([ServiceId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105120519_FirstMigration')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20230105120519_FirstMigration', N'7.0.2');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105150812_SecondMigration')
BEGIN
    ALTER TABLE [Demandes] DROP CONSTRAINT [FK_Demandes_Users_UserId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105150812_SecondMigration')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Demandes]') AND [c].[name] = N'UserId');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Demandes] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Demandes] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105150812_SecondMigration')
BEGIN
    ALTER TABLE [Demandes] ADD CONSTRAINT [FK_Demandes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20230105150812_SecondMigration')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20230105150812_SecondMigration', N'7.0.2');
END;
GO

COMMIT;
GO

