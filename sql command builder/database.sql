CREATE DATABASE SchoolDB
go
use  SchoolDB
go

CREATE TABLE Students
(
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    StudentName VARCHAR(100),
    Age INT
);
go

INSERT INTO Students (StudentName, Age)
VALUES
('Ali', 20),
('Ahmed', 22),
('Mohamed', 21);

select * from Students


select @@servername