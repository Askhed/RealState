CREATE OR ALTER PROCEDURE spPropertyGetByExternalKey
    @Key UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Title, Description, Address, AirbnbIcalUrl, ExternalIcalUrlKey, CreatedAt
    FROM Properties
    WHERE ExternalIcalUrlKey = @Key;
END
