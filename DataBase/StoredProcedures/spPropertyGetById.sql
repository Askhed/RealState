CREATE OR ALTER PROCEDURE spPropertyGetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Title, Description, Address, AirbnbIcalUrl, ExternalIcalUrlKey, CreatedAt
    FROM Properties
    WHERE Id = @Id;
END
