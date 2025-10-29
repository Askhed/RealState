CREATE OR ALTER PROCEDURE spBookingInsert
    @PropertyId INT,
    @StartDate DATE,
    @EndDate DATE,
    @GuestName NVARCHAR(200),
    @Source NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO ExternalBookings (PropertyId, StartDate, EndDate, GuestName, Source)
    VALUES (@PropertyId, @StartDate, @EndDate, @GuestName, @Source);
END


select * from sys.databases