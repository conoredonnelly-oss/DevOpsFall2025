CREATE TABLE [dbo].[RequestTickets]
(
    [TicketID] INT PRIMARY KEY IDENTITY,
    [UserID] INT FOREIGN KEY REFERENCES Users(UserID),
    [TypeID] INT FOREIGN KEY REFERENCES RequestTicketTypes(TypeID),
    [StatusID] INT FOREIGN KEY REFERENCES RequestTicketStatuses(StatusID),
    [Description] NVARCHAR(500),
    [CreatedDate] DATETIME DEFAULT GETDATE()
);