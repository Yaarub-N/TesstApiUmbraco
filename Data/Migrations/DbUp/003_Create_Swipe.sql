IF OBJECT_ID('dbo.Swipe', 'U') IS NULL
BEGIN
  CREATE TABLE dbo.Swipe
  (
    Id BIGINT IDENTITY(1,1) NOT NULL
      CONSTRAINT PK_Swipe PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL
      CONSTRAINT FK_Swipe_User
        FOREIGN KEY (UserId) REFERENCES dbo.[User](Id)
        ON DELETE CASCADE,
    RecipeUdi NVARCHAR(200) NOT NULL,
    [Action] VARCHAR(10) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
      CONSTRAINT DF_Swipe_CreatedAt DEFAULT (SYSUTCDATETIME()),

    -- En rad per användare och recept (senaste action kan uppdateras via MERGE i appen)
    CONSTRAINT UQ_Swipe_User_Recipe UNIQUE (UserId, RecipeUdi),

    -- Tillåt endast 'Like' eller 'Pass'
    CONSTRAINT CK_Swipe_Action CHECK ([Action] IN ('Like', 'Pass'))
  );

  CREATE INDEX IX_Swipe_UserId ON dbo.Swipe(UserId);
  CREATE INDEX IX_Swipe_RecipeUdi ON dbo.Swipe(RecipeUdi);
END
