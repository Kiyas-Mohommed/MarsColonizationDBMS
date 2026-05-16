-- Create the database
CREATE DATABASE MarsColonizationDBMS;
GO

-- Use the created database
USE MarsColonizationDBMS;
GO

-- Create Table for User Accounts
CREATE TABLE Users (
    Username NVARCHAR(50) PRIMARY KEY,
    Password NVARCHAR(255) NOT NULL,
    UserType NVARCHAR(50) -- e.g., Admin, User
);
GO

-- Create Table for Colonists
CREATE TABLE Colonists (
    MarsID NVARCHAR(50) PRIMARY KEY,
    FirstName NVARCHAR(100),
    MiddleName NVARCHAR(100),
    Surname NVARCHAR(100),
    Qualification NVARCHAR(100),
    Age INT,
    Address NVARCHAR(255),
    ContactNumber NVARCHAR(50),
    DOB DATE,
    Gender NVARCHAR(10),
    CivilStatus NVARCHAR(20),
    HouseID NVarchar(50),
    FamilyMembers INT,
    CONSTRAINT FK_Colonists_Houses FOREIGN KEY (HouseID) REFERENCES Houses(LotNumber)
        ON DELETE SET NULL -- Optional: specify what happens when the referenced record is deleted
);
GO

-- Create Table for Dependents
CREATE TABLE Dependents (
    DependentID NVARCHAR(50) PRIMARY KEY,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Age INT,
    Relationship NVARCHAR(50),
    DOB DATE,
    Gender NVARCHAR(10),
    ColonistID NVARCHAR(50),
    CONSTRAINT FK_Dependents_Colonists FOREIGN KEY (ColonistID) REFERENCES Colonists(MarsID)
        ON DELETE CASCADE -- Delete dependent when Colonist is deleted
);
GO

-- Create Table for E-Jets
CREATE TABLE EJets (
    JetCode NVARCHAR(50) PRIMARY KEY,
    NuclearEnginePower DECIMAL(18, 2),
    Weight DECIMAL(18, 2),
    PassengerSeats INT,
    YearMade DATE,
    PowerSource NVARCHAR(50)
);
GO

-- Create Table for Trips
CREATE TABLE Trips (
    TripID NVARCHAR(50) PRIMARY KEY,
    LaunchDate DATE,
    ReturnDate DATE,
    JetCode NVARCHAR(50),
    CONSTRAINT FK_Trips_EJets FOREIGN KEY (JetCode) REFERENCES EJets(JetCode)
        ON DELETE SET NULL -- Optional: specify what happens when the referenced record is deleted
);
GO

-- Create Table for Houses
CREATE TABLE Houses (
    LotNumber NVARCHAR(50) PRIMARY KEY,
    SquareFeet DECIMAL(18, 2),
    NumberOfRooms INT,
    IsFamilyHouse BIT
);
GO

-- Create Table for Jobs
CREATE TABLE Jobs (
    JobID NVARCHAR(50) PRIMARY KEY,
    JobName NVARCHAR(100)
);
GO

-- Create Table for Colonist Job Assignments
CREATE TABLE ColonistJobAssignments (
    MarsID NVARCHAR(50),
    JobID NVARCHAR(50),
    PRIMARY KEY (MarsID, JobID),
    CONSTRAINT FK_ColonistJobAssignments_Colonists FOREIGN KEY (MarsID) REFERENCES Colonists(MarsID)
        ON DELETE CASCADE, -- Delete assignment when Colonist is deleted
    CONSTRAINT FK_ColonistJobAssignments_Jobs FOREIGN KEY (JobID) REFERENCES Jobs(JobID)
        ON DELETE CASCADE -- Delete assignment when Job is deleted
);
GO

-- Create Table for Astronomers
CREATE TABLE Astronomers (
    AstronomerID NVARCHAR(50) PRIMARY KEY,
    FirstName NVARCHAR(100),
    LastName NVARCHAR(100),
    Qualification NVARCHAR(100),
    Rank NVARCHAR(50),
    ExperienceHours DECIMAL(18, 2),
    DOB DATE
);
GO

-- Create Table for Pilot Assignments
CREATE TABLE PilotAssignments (
    JetCode NVARCHAR(50),
    AstronomerID NVARCHAR(50),
    PRIMARY KEY (JetCode, AstronomerID),
    CONSTRAINT FK_PilotAssignments_EJets FOREIGN KEY (JetCode) REFERENCES EJets(JetCode)
        ON DELETE CASCADE, -- Delete assignment when EJet is deleted
    CONSTRAINT FK_PilotAssignments_Astronomers FOREIGN KEY (AstronomerID) REFERENCES Astronomers(AstronomerID)
        ON DELETE CASCADE -- Delete assignment when Astronomer is deleted
);
GO

INSERT INTO Houses (LotNumber, SquareFeet, NumberOfRooms, IsFamilyHouse)
VALUES ('H001', 1200, 3, 1);
GO

INSERT INTO Users (Username, Password, UserType)
VALUES ('admin', 'admin123', 'Admin');
GO

INSERT INTO Jobs (JobID, JobName)
VALUES ('J001', 'Pilot');
GO

INSERT INTO EJets (JetCode, NuclearEnginePower, Weight, PassengerSeats, YearMade, PowerSource)
VALUES ('E001', 5000, 20000, 5, '2020-01-01', 'Nuclear');
GO

INSERT INTO Astronomers (AstronomerID, FirstName, LastName, Qualification, Rank, ExperienceHours, DOB)
VALUES ('A001', 'Jane', 'Smith', 'Astrophysics', 'Senior', 1500, '1988-05-10');
GO

INSERT INTO Colonists (MarsID, FirstName, MiddleName, Surname, Qualification, Age, Address, ContactNumber, DOB, Gender, CivilStatus, HouseID, FamilyMembers)
VALUES ('M001', 'John', 'A', 'Doe', 'Engineer', 30, 'Earth St', '1234567890', '1994-01-01', 'Male', 'Single', 'H001', 0);
GO

INSERT INTO Dependents (DependentID, FirstName, LastName, Age, Relationship, DOB, Gender, ColonistID)
VALUES ('D001', 'Lily', 'Doe', 5, 'Child', '2019-03-15', 'Female', 'M001');
GO

INSERT INTO Trips (TripID, LaunchDate, ReturnDate, JetCode)
VALUES ('T001', '2024-01-01', '2024-06-01', 'E001');
GO

INSERT INTO ColonistJobAssignments (MarsID, JobID)
VALUES ('M001', 'J001');
GO

INSERT INTO PilotAssignments (JetCode, AstronomerID)
VALUES ('E001', 'A001');
GO

-- If we want to TRUNCATE the all tables data
DELETE FROM PilotAssignments;
DELETE FROM ColonistJobAssignments;
DELETE FROM Dependents;
DELETE FROM Trips;
DELETE FROM Colonists;
DELETE FROM Astronomers;
DELETE FROM EJets;
DELETE FROM Jobs;
DELETE FROM Houses;
DELETE FROM Users;
