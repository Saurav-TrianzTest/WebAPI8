/*  Tracking module (Contoso.Logistics.Tracking.Api) - schema [tracking]; append-only */
USE ContosoLogistics;
GO
CREATE TABLE tracking.TrackingEvent
(
    Id              bigint IDENTITY(1, 1) NOT NULL CONSTRAINT PK_TrackingEvent PRIMARY KEY,
    ShipmentNumber  varchar(12)     NOT NULL,
    EventType       varchar(20)     NOT NULL,   -- PickedUp, Departed, Arrived, Delayed, Delivered
    Location        nvarchar(80)    NOT NULL,
    Notes           nvarchar(500)   NULL,
    OccurredUtc     datetime2       NOT NULL,
    RecordedUtc     datetime2       NOT NULL
);
CREATE INDEX IX_TrackingEvent_ShipmentNumber_OccurredUtc ON tracking.TrackingEvent (ShipmentNumber, OccurredUtc);
GO
