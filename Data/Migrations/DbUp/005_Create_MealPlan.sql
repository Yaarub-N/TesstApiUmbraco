IF OBJECT_ID('dbo.MealPlan', 'U') IS NULL
BEGIN
  CREATE TABLE dbo.MealPlan
  (
    Id BIGINT IDENTITY(1,1) NOT NULL
      CONSTRAINT PK_MealPlan PRIMARY KEY,
    HouseholdId UNIQUEIDENTIFIER NOT NULL
      CONSTRAINT FK_MealPlan_Household
        FOREIGN KEY (HouseholdId) REFERENCES dbo.Household(Id)
        ON DELETE CASCADE,
    WeekStartDate DATE NOT NULL,  -- måndag (ISO) eller valfritt startdatum

    -- En plan per hushåll och vecka
    CONSTRAINT UQ_MealPlan_Household_Week UNIQUE (HouseholdId, WeekStartDate)
  );

  CREATE INDEX IX_MealPlan_HouseholdId ON dbo.MealPlan(HouseholdId);
  CREATE INDEX IX_MealPlan_WeekStartDate ON dbo.MealPlan(WeekStartDate);
END
