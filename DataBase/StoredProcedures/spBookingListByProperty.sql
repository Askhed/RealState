CREATE OR ALTER PROCEDURE spBookingListByProperty
    @PropertyId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, PropertyId, StartDate, EndDate, GuestName, Source, CreatedAt
    FROM ExternalBookings
    WHERE PropertyId = @PropertyId;
END
