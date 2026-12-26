/*  Fleet module (Contoso.Logistics.Fleet.Api) - schema [fleet] */
USE ContosoLogistics;
GO
CREATE TABLE fleet.Driver
(
    Id                  int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Driver PRIMARY KEY,
    EmployeeNumber      varchar(10)     NOT NULL CONSTRAINT UQ_Driver_EmployeeNumber UNIQUE,
    FullName            nvarchar(100)   NOT NULL,
    LicenceCategory     varchar(3)      NOT NULL,
    LicenceExpiry       date            NOT NULL,
    Phone               varchar(30)     NULL,
    IsActive            bit             NOT NULL
);

CREATE TABLE fleet.Vehicle
(
    Id                      int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Vehicle PRIMARY KEY,
    Registration            varchar(10)     NOT NULL CONSTRAINT UQ_Vehicle_Registration UNIQUE,
    Type                    varchar(20)     NOT NULL,   -- Van, RigidTruck, Articulated
    CapacityKg              int             NOT NULL CONSTRAINT CK_Vehicle_Capacity CHECK (CapacityKg > 0),
    HomeDepot               nvarchar(40)    NOT NULL,
    Status                  varchar(20)     NOT NULL,   -- Available, Assigned, Maintenance, Retired
    CurrentShipmentNumber   varchar(12)     NULL,
    CurrentDriverId         int             NULL CONSTRAINT FK_Vehicle_Driver REFERENCES fleet.Driver (Id),
    CreatedUtc              datetime2       NOT NULL,
    ModifiedUtc             datetime2       NOT NULL,
    RowVersion              rowversion      NOT NULL
);
CREATE UNIQUE INDEX UQ_Vehicle_CurrentDriver ON fleet.Vehicle (CurrentDriverId) WHERE CurrentDriverId IS NOT NULL;
CREATE INDEX IX_Vehicle_Status ON fleet.Vehicle (Status, CapacityKg);
GO
