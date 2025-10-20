-- Exempel: skapa ett hushåll + användare för snabb test

IF NOT EXISTS (SELECT 1 FROM dbo.Household WHERE InviteCode = 'DEMO12345678')
BEGIN
  DECLARE @hh UNIQUEIDENTIFIER = NEWID();

  INSERT INTO dbo.Household(Id, InviteCode)
  VALUES (@hh, 'DEMO12345678');

  DECLARE @u1 UNIQUEIDENTIFIER = NEWID(), @u2 UNIQUEIDENTIFIER = NEWID();

  INSERT INTO dbo.[User](Id, Email, DisplayName, HouseholdId)
  VALUES
    (@u1, 'demo1@example.com', 'Demo One', @hh),
    (@u2, 'demo2@example.com', 'Demo Two', @hh);
END
