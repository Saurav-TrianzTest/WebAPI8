/*  Shipments module (Contoso.Logistics.Shipments.Api) - schema [shipments]
    VehicleId / DriverId refer to the Fleet module (no cross-schema foreign keys). */
USE ContosoLogistics;
GO
CREATE TABLE shipments.Shipment
(
    Id                  int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Shipment PRIMARY KEY,
    ShipmentNumber      AS CAST('SHP-' + RIGHT('0000000' + CAST(Id AS varchar(10)), 7) AS varchar(12)) PERSISTED,
    CustomerReference   nvarchar(40)    NOT NULL,
    ShipperName         nvarchar(120)   NOT NULL,
    ConsigneeName       nvarchar(120)   NOT NULL,
    OriginCity          nvarchar(60)    NOT NULL,
    DestinationCity     nvarchar(60)    NOT NULL,
    DistanceKm          int             NOT NULL CONSTRAINT CK_Shipment_Distance CHECK (DistanceKm > 0),
    WeightKg            int             NOT NULL CONSTRAINT CK_Shipment_Weight CHECK (WeightKg > 0),
    Status              varchar(20)     NOT NULL,   -- Booked, Assigned, InTransit, Delivered, Cancelled
    VehicleId           int             NULL,
    DriverId            int             NULL,
    ReceivedBy          nvarchar(100)   NULL,
    BookedUtc           datetime2       NOT NULL,
    AssignedUtc         datetime2       NULL,
    DispatchedUtc       datetime2       NULL,
    DeliveredUtc        datetime2       NULL,
    CancelledUtc        datetime2       NULL,
    RowVersion          rowversion      NOT NULL
);
CREATE UNIQUE INDEX IX_Shipment_ShipmentNumber ON shipments.Shipment (ShipmentNumber);
CREATE INDEX IX_Shipment_Status_BookedUtc ON shipments.Shipment (Status, BookedUtc);
GO
