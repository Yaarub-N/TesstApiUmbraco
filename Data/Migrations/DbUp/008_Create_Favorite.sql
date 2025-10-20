IF OBJECT_ID('dbo.Favorite', 'U') IS NULL
BEGIN
  CREATE TABLE dbo.Favorite
  (
    Id BIGINT IDENTITY(1,1) NOT NULL
      CONSTRAINT PK_Favorite PRIMARY KEY,
    [Key] NVARCHAR(300) NOT NULL
      CONSTRAINT UQ_Favorite_Key UNIQUE,
    Title NVARCHAR(200) NULL,
    ImageUrl NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL
      CONSTRAINT DF_Favorite_CreatedAt DEFAULT (SYSUTCDATETIME())
  );

  CREATE INDEX IX_Favorite_CreatedAt ON dbo.Favorite(CreatedAt);
END
