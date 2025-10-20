IF OBJECT_ID('dbo.MealPlanItem', 'U') IS NULL
BEGIN
  CREATE TABLE dbo.MealPlanItem
  (
    Id BIGINT IDENTITY(1,1) NOT NULL
      CONSTRAINT PK_MealPlanItem PRIMARY KEY,
    MealPlanId BIGINT NOT NULL
      CONSTRAINT FK_MealPlanItem_MealPlan
        FOREIGN KEY (MealPlanId) REFERENCES dbo.MealPlan(Id)
        ON DELETE CASCADE,
    DayOfWeek TINYINT NOT NULL,         -- 0-6 (sön-lör) eller 1-7 (mån-sön), välj konvention i appen
    RecipeUdi NVARCHAR(200) NOT NULL,
    Notes NVARCHAR(400) NULL
  );

  CREATE INDEX IX_MealPlanItem_MealPlanId ON dbo.MealPlanItem(MealPlanId);
  CREATE INDEX IX_MealPlanItem_DayOfWeek  ON dbo.MealPlanItem(DayOfWeek);
  CREATE INDEX IX_MealPlanItem_RecipeUdi  ON dbo.MealPlanItem(RecipeUdi);

  -- Vill du förhindra fler än ett recept per dag i samma plan?
  -- Avkommentera nästa rad:
  -- ALTER TABLE dbo.MealPlanItem ADD CONSTRAINT UQ_MealPlanItem_UniqueDay UNIQUE (MealPlanId, DayOfWeek);
END
