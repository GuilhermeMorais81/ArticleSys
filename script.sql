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
CREATE TABLE [User] (
    [Id] uniqueidentifier NOT NULL,
    [Name] NVARCHAR(160) NOT NULL,
    [Email] VARCHAR(254) NOT NULL,
    [PasswordHash] VARCHAR(60) NOT NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([Id])
);

CREATE TABLE [Article] (
    [Id] uniqueidentifier NOT NULL,
    [Title] NVARCHAR(80) NOT NULL,
    [ReleaseDate] SMALLDATETIME NOT NULL DEFAULT (GETUTCDATE()),
    [Body] NVARCHAR(MAX) NOT NULL,
    [AuthorId] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Article] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AUTHOR_ART] FOREIGN KEY ([AuthorId]) REFERENCES [User] ([Id])
);

CREATE TABLE [Comment] (
    [ArticleId] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Body] NVARCHAR(2000) NOT NULL,
    [PostDate] SMALLDATETIME NOT NULL DEFAULT (GETUTCDATE()),
    CONSTRAINT [PK_Comment] PRIMARY KEY ([UserId], [ArticleId]),
    CONSTRAINT [FK_ART_COMMENT] FOREIGN KEY ([ArticleId]) REFERENCES [Article] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_USER_COMMENT] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id])
);

CREATE INDEX [IX_Article_AuthorId] ON [Article] ([AuthorId]);

CREATE INDEX [IX_ARTICLE_TITLE] ON [Article] ([Title]);

CREATE INDEX [IX_Comment_ArticleId] ON [Comment] ([ArticleId]);

CREATE INDEX [IX_USER_NAME] ON [User] ([Name]);

CREATE UNIQUE INDEX [UQ_USER_EMAIL] ON [User] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260728204321_InicialCreate', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Article] ADD [LastUpdate] SMALLDATETIME NOT NULL DEFAULT (GETUTCDATE());

ALTER TABLE [Article] ADD CONSTRAINT [CK_LAST_UPDATE] CHECK ([LastUpdate] >= [ReleaseDate]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260730131512_add_UpdateDate_column_in_Article', N'10.0.10');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Comment] DROP CONSTRAINT [PK_Comment];

ALTER TABLE [Comment] ADD [Id] uniqueidentifier NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

ALTER TABLE [Comment] ADD CONSTRAINT [PK_Comment] PRIMARY KEY ([Id]);

CREATE INDEX [IX_Comment_UserId] ON [Comment] ([UserId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260730185740_add_surrogate_key_for_comment', N'10.0.10');

COMMIT;
GO

