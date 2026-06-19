/* ============================================================================
   University Event Management System
   SQL Server database creation script
   Database: UniversityEventManagementDB

   NOTE: The application uses Entity Framework Core "Code First" migrations and
   will create / update this schema automatically on first run (see DbSeeder).
   This script is provided for reference and for manual / DBA-driven setup.
   ============================================================================ */

IF DB_ID('UniversityEventManagementDB') IS NULL
BEGIN
    CREATE DATABASE UniversityEventManagementDB;
END
GO

USE UniversityEventManagementDB;
GO

/* ---------------------------------------------------------------------------
   Drop existing tables (child first because of foreign keys)
   --------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Feedbacks', 'U')      IS NOT NULL DROP TABLE dbo.Feedbacks;
IF OBJECT_ID('dbo.Attendances', 'U')    IS NOT NULL DROP TABLE dbo.Attendances;
IF OBJECT_ID('dbo.Registrations', 'U')  IS NOT NULL DROP TABLE dbo.Registrations;
IF OBJECT_ID('dbo.Events', 'U')         IS NOT NULL DROP TABLE dbo.Events;
IF OBJECT_ID('dbo.Users', 'U')          IS NOT NULL DROP TABLE dbo.Users;
GO

/* ---------------------------------------------------------------------------
   Table: Users          (Admins and Students)
   --------------------------------------------------------------------------- */
CREATE TABLE dbo.Users
(
    UserId   INT IDENTITY(1,1) NOT NULL,
    Name     NVARCHAR(100)     NOT NULL,
    Email    NVARCHAR(150)     NOT NULL,
    Password NVARCHAR(MAX)     NOT NULL,   -- stored as a salted hash
    Role     NVARCHAR(20)      NOT NULL,   -- 'Admin' or 'Student'
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
GO

/* ---------------------------------------------------------------------------
   Table: Events
   --------------------------------------------------------------------------- */
CREATE TABLE dbo.Events
(
    EventId     INT IDENTITY(1,1) NOT NULL,
    Title       NVARCHAR(150)     NOT NULL,
    Description NVARCHAR(1000)    NOT NULL,
    Category    NVARCHAR(60)      NOT NULL,
    Venue       NVARCHAR(150)     NOT NULL,
    EventDate   DATETIME2         NOT NULL,
    StartTime   TIME              NOT NULL,
    EndTime     TIME              NOT NULL,
    Capacity    INT               NOT NULL,
    Status      NVARCHAR(20)      NOT NULL,  -- Upcoming / Ongoing / Completed / Cancelled
    CreatedBy   INT               NOT NULL,
    CONSTRAINT PK_Events PRIMARY KEY (EventId),
    CONSTRAINT FK_Events_Users_CreatedBy FOREIGN KEY (CreatedBy)
        REFERENCES dbo.Users(UserId) ON DELETE NO ACTION
);
GO

/* ---------------------------------------------------------------------------
   Table: Registrations   (Student <-> Event, many to many)
   --------------------------------------------------------------------------- */
CREATE TABLE dbo.Registrations
(
    RegistrationId   INT IDENTITY(1,1) NOT NULL,
    StudentId        INT               NOT NULL,
    EventId          INT               NOT NULL,
    RegistrationDate DATETIME2         NOT NULL CONSTRAINT DF_Reg_Date DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Registrations PRIMARY KEY (RegistrationId),
    CONSTRAINT FK_Reg_Users  FOREIGN KEY (StudentId) REFERENCES dbo.Users(UserId)  ON DELETE CASCADE,
    CONSTRAINT FK_Reg_Events FOREIGN KEY (EventId)   REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    CONSTRAINT UQ_Reg_Student_Event UNIQUE (StudentId, EventId)  -- prevents duplicate registration
);
GO

/* ---------------------------------------------------------------------------
   Table: Attendances
   --------------------------------------------------------------------------- */
CREATE TABLE dbo.Attendances
(
    AttendanceId   INT IDENTITY(1,1) NOT NULL,
    StudentId      INT               NOT NULL,
    EventId        INT               NOT NULL,
    IsPresent      BIT               NOT NULL,
    AttendanceDate DATETIME2         NOT NULL CONSTRAINT DF_Att_Date DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Attendances PRIMARY KEY (AttendanceId),
    CONSTRAINT FK_Att_Users  FOREIGN KEY (StudentId) REFERENCES dbo.Users(UserId)  ON DELETE CASCADE,
    -- NO ACTION on Events avoids multiple cascade paths in SQL Server.
    CONSTRAINT FK_Att_Events FOREIGN KEY (EventId)   REFERENCES dbo.Events(EventId) ON DELETE NO ACTION,
    CONSTRAINT UQ_Att_Student_Event UNIQUE (StudentId, EventId)
);
GO

/* ---------------------------------------------------------------------------
   Table: Feedbacks
   --------------------------------------------------------------------------- */
CREATE TABLE dbo.Feedbacks
(
    FeedbackId    INT IDENTITY(1,1) NOT NULL,
    StudentId     INT               NOT NULL,
    EventId       INT               NOT NULL,
    Rating        INT               NOT NULL,  -- 1..5
    Comments      NVARCHAR(1000)    NULL,
    SubmittedDate DATETIME2         NOT NULL CONSTRAINT DF_Fb_Date DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_Feedbacks PRIMARY KEY (FeedbackId),
    CONSTRAINT CK_Feedback_Rating CHECK (Rating BETWEEN 1 AND 5),
    CONSTRAINT FK_Fb_Users  FOREIGN KEY (StudentId) REFERENCES dbo.Users(UserId)  ON DELETE CASCADE,
    CONSTRAINT FK_Fb_Events FOREIGN KEY (EventId)   REFERENCES dbo.Events(EventId) ON DELETE NO ACTION,
    CONSTRAINT UQ_Fb_Student_Event UNIQUE (StudentId, EventId)
);
GO

/* ---------------------------------------------------------------------------
   Seed data
   IMPORTANT: The passwords below are PLAIN TEXT placeholders for manual SQL
   setup only. The running application stores HASHED passwords and seeds its
   own accounts automatically. If you log in through the app, use:
       Admin   : admin@university.edu / Admin@123
       Student : ali@university.edu   / Student@123
   --------------------------------------------------------------------------- */
INSERT INTO dbo.Users (Name, Email, Password, Role) VALUES
 ('System Administrator', 'admin@university.edu', 'Admin@123',   'Admin'),
 ('Ali Khan',            'ali@university.edu',   'Student@123', 'Student'),
 ('Sara Ahmed',          'sara@university.edu',  'Student@123', 'Student');
GO

DECLARE @adminId INT = (SELECT UserId FROM dbo.Users WHERE Email = 'admin@university.edu');

INSERT INTO dbo.Events (Title, Description, Category, Venue, EventDate, StartTime, EndTime, Capacity, Status, CreatedBy) VALUES
 ('Tech Innovation Summit 2026', 'A summit showcasing student tech projects and industry talks.', 'Technical', 'Main Auditorium',  DATEADD(DAY, 14, CAST(GETDATE() AS DATE)), '09:00', '13:00', 200, 'Upcoming', @adminId),
 ('Inter-University Sports Gala','Annual sports competition across departments.',                  'Sports',    'University Ground', DATEADD(DAY, 30, CAST(GETDATE() AS DATE)), '08:00', '17:00', 500, 'Upcoming', @adminId),
 ('Cultural Night',              'An evening of music, drama and cultural performances.',          'Cultural',  'Open Air Theatre',  DATEADD(DAY, 7,  CAST(GETDATE() AS DATE)), '18:00', '22:00', 300, 'Upcoming', @adminId);
GO

/* ---------------------------------------------------------------------------
   Useful reporting queries
   --------------------------------------------------------------------------- */
-- Registrations per event
-- SELECT e.Title, COUNT(r.RegistrationId) AS Registrations
-- FROM dbo.Events e LEFT JOIN dbo.Registrations r ON r.EventId = e.EventId
-- GROUP BY e.Title;

-- Attendance percentage per event
-- SELECT e.Title,
--        CAST(100.0 * SUM(CASE WHEN a.IsPresent = 1 THEN 1 ELSE 0 END) / NULLIF(COUNT(a.AttendanceId),0) AS DECIMAL(5,1)) AS AttendancePct
-- FROM dbo.Events e LEFT JOIN dbo.Attendances a ON a.EventId = e.EventId
-- GROUP BY e.Title;

-- Average feedback rating per event
-- SELECT e.Title, AVG(CAST(f.Rating AS DECIMAL(4,2))) AS AvgRating, COUNT(f.FeedbackId) AS Responses
-- FROM dbo.Events e LEFT JOIN dbo.Feedbacks f ON f.EventId = e.EventId
-- GROUP BY e.Title;
GO
