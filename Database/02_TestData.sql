-- Yoxlama üçün nümunə məlumatlar (01_LibraryDB.sql-dən sonra, bir dəfə işə salın)

USE LibraryDB;
GO

INSERT INTO Authors (FirstName, LastName) VALUES
(N'Anar',  N'Rzayev'),
(N'Elçin', N'Əfəndiyev'),
(N'Kamal', N'Abdulla');

INSERT INTO Books (Title, AuthorId, PublishYear) VALUES
(N'Beşmərtəbəli evin altıncı mərtəbəsi', 1, 1981),
(N'Mahmud və Məryəm',                    2, 1983),
(N'Yarımçıq əlyazma',                    3, 2004);

INSERT INTO Members (FirstName, LastName, Email, Phone) VALUES
(N'Aysel', N'Quliyeva', N'aysel@example.com', N'050 000 00 01'),
(N'Murad', N'Həsənov',  N'murad@example.com', NULL);

INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES
(1, 1, '20261201', '20261210'),
(2, 2, '20261212', NULL);
GO
