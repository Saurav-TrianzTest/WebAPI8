/*  Billing module (Contoso.Logistics.Billing.Api) - schema [billing] */
USE ContosoLogistics;
GO
CREATE TABLE billing.RateCard
(
    Id          int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_RateCard PRIMARY KEY,
    Code        varchar(20)     NOT NULL CONSTRAINT UQ_RateCard_Code UNIQUE,
    BaseCharge  decimal(19, 4)  NOT NULL,
    RatePerKm   decimal(19, 4)  NOT NULL,
    RatePerKg   decimal(19, 4)  NOT NULL,
    Currency    char(3)         NOT NULL,
    ValidFrom   date            NOT NULL,
    ValidTo     date            NULL
);

CREATE TABLE billing.Invoice
(
    Id                  int IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Invoice PRIMARY KEY,
    InvoiceNumber       AS CAST('INV-' + RIGHT('0000000' + CAST(Id AS varchar(10)), 7) AS varchar(12)) PERSISTED,
    ShipmentNumber      varchar(12)     NOT NULL,
    CustomerReference   nvarchar(40)    NOT NULL,
    DistanceKm          int             NOT NULL,
    WeightKg            int             NOT NULL,
    RateCardCode        varchar(20)     NOT NULL,
    Currency            char(3)         NOT NULL,
    BaseCharge          decimal(19, 2)  NOT NULL,
    DistanceCharge      decimal(19, 2)  NOT NULL,
    WeightCharge        decimal(19, 2)  NOT NULL,
    NetAmount           decimal(19, 2)  NOT NULL,
    TaxRate             decimal(5, 4)   NOT NULL,
    TaxAmount           decimal(19, 2)  NOT NULL,
    GrossAmount         decimal(19, 2)  NOT NULL,
    Status              varchar(20)     NOT NULL,   -- Draft, Issued, Paid, Void
    CreatedUtc          datetime2       NOT NULL,
    IssuedUtc           datetime2       NULL,
    DueDate             date            NULL,
    PaidUtc             datetime2       NULL,
    PaymentReference    nvarchar(40)    NULL,
    RowVersion          rowversion      NOT NULL
);
CREATE UNIQUE INDEX IX_Invoice_InvoiceNumber ON billing.Invoice (InvoiceNumber);
CREATE UNIQUE INDEX UQ_Invoice_OpenShipment ON billing.Invoice (ShipmentNumber) WHERE Status <> 'Void';
GO
