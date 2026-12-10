CREATE PROCEDURE dbo.ChangeBreadStatus
    @id INT
AS
BEGIN
UPDATE
    dbo.Breads
SET
    IsAvailable = IIF(IsAvailable = 1, 0, 1),
    DateModified = GETDATE()
WHERE Id = @id
END