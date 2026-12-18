CREATE DATABASE CollegeDormitoryDB;
GO
USE CollegeDormitoryDB;
GO

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(30) NOT NULL
);

CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    GroupName NVARCHAR(50) NOT NULL,
    Specialty NVARCHAR(150) NOT NULL,
    Course INT NOT NULL,
    Phone NVARCHAR(20)
);

CREATE TABLE Rooms (
    RoomID INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber INT NOT NULL UNIQUE,
    Floor INT NOT NULL,
    Capacity INT NOT NULL
);

CREATE TABLE Applications (
    ApplicationID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    ApplicationDate DATE NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    IINDocument NVARCHAR(30) NOT NULL,
    Course INT NOT NULL,
    RegistrationAddress NVARCHAR(300) NOT NULL,
    StudentPhone NVARCHAR(20) NOT NULL,
    ParentPhone NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_Applications_Students FOREIGN KEY (StudentID)
        REFERENCES Students(StudentID)
);

CREATE TABLE Accommodation (
    AccommodationID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    RoomID INT NOT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NULL,
    Status NVARCHAR(50) NOT NULL,
    CONSTRAINT FK_Accommodation_Students FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    CONSTRAINT FK_Accommodation_Rooms FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);

INSERT INTO Users (Login, Password, Role) VALUES ('admin', '12345', 'Administrator');
INSERT INTO Students (FullName, GroupName, Specialty, Course, Phone) VALUES
(N'Ахметов Алихан Ерланұлы', N'ИС-21', N'Ақпараттық жүйелер', 2, N'87001234567'),
(N'Серікбаев Данияр Болатұлы', N'ИС-21', N'Ақпараттық жүйелер', 2, N'87007654321');
INSERT INTO Rooms (RoomNumber, Floor, Capacity) VALUES (101,1,4),(102,1,4),(103,1,3),(201,2,4),(202,2,3);
