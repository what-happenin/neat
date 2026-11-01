SET IDENTITY_INSERT Config ON;
IF NOT EXISTS (SELECT 1 FROM Config WHERE Id=4)
BEGIN
    INSERT INTO Config (Id, Type, JsonData)
    VALUES (4, 'SecurityPolicy', '{"PasswordComplexityLevel":"MEDIUM","MaxFailedAttempts":5,"LockMinutes":15,"MaxSessions":20,"DefaultPassword":"Qwe!23","EnableForcePasswordChange":true}');
END
SET IDENTITY_INSERT Config OFF;
SELECT Id, Type FROM Config ORDER BY Id;
