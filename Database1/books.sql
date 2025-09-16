CREATE TABLE [dbo].[books]
(
	[Id] INT NOT NULL PRIMARY KEY, 
    [isbn] NCHAR(10) NULL, 
    [bookname] NCHAR(10) NULL, 
    [author] NCHAR(10) NULL
)
