IF OBJECT_ID('dbo.MatchFavorite', 'U') IS NULL
BEGIN
  CREATE TABLE dbo.MatchFavorite
  (
    Id BIGINT IDENTITY(1,1) NOT NULL
      CONSTRAINT PK_MatchFavorite PRIMARY KEY,
    HouseholdId UNIQUEIDENTIFIER NOT NULL
      CONSTRAINT FK_MatchFavorite_Household
        FOREIGN KEY (HouseholdId) REFERENCES dbo.Household(Id)
        ON DELETE CASCADE,
    RecipeUdi NVARCHAR(200) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
      CONSTRAINT DF_MatchFavorite_CreatedAt DEFAULT (SYSUTCDATETIME()),

    -- Samma recept ska bara finnas en gång per hushåll
    CONSTRAINT UQ_MatchFavorite_Household_Recipe UNIQUE (HouseholdId, RecipeUdi)
  );

  CREATE INDEX IX_MatchFavorite_HouseholdId ON dbo.MatchFavorite(HouseholdId);
  CREATE INDEX IX_MatchFavorite_RecipeUdi   ON dbo.MatchFavorite(RecipeUdi);
END
