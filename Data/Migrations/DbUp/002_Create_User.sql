IF OBJECT_ID('dbo.[User]', 'U') IS NULL
BEGIN
  CREATE TABLE dbo.[User]
  (
    Id UNIQUEIDENTIFIER NOT NULL
      CONSTRAINT PK_User PRIMARY KEY,
    Email NVARCHAR(256) NOT NULL

      CONSTRAINT UQ_User_Email UNIQUE,
    DisplayName NVARCHAR(100) NULL,
    HouseholdId UNIQUEIDENTIFIER NULL
      -- om hushållet tas bort kan användaren kopplas loss:
      CONSTRAINT FK_User_Household
        FOREIGN KEY (HouseholdId) REFERENCES dbo.Household(Id)
        ON DELETE SET NULL
  );

  CREATE INDEX IX_User_HouseholdId ON dbo.[User](HouseholdId);
END
