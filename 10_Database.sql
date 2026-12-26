/*  Contoso Logistics - database, module schemas and module roles (SQL Server 2019 or later / Azure SQL).
    Each module owns one schema; modules never query each other's tables, they call each other's APIs.        */
IF DB_ID(N'ContosoLogistics') IS NULL
    CREATE DATABASE ContosoLogistics;
GO
USE ContosoLogistics;
GO
IF SCHEMA_ID(N'fleet') IS NULL EXEC (N'CREATE SCHEMA fleet AUTHORIZATION dbo;');
IF SCHEMA_ID(N'shipments') IS NULL EXEC (N'CREATE SCHEMA shipments AUTHORIZATION dbo;');
IF SCHEMA_ID(N'tracking') IS NULL EXEC (N'CREATE SCHEMA tracking AUTHORIZATION dbo;');
IF SCHEMA_ID(N'billing') IS NULL EXEC (N'CREATE SCHEMA billing AUTHORIZATION dbo;');
GO
IF DATABASE_PRINCIPAL_ID(N'fleet_api') IS NULL CREATE ROLE fleet_api;
IF DATABASE_PRINCIPAL_ID(N'shipments_api') IS NULL CREATE ROLE shipments_api;
IF DATABASE_PRINCIPAL_ID(N'tracking_api') IS NULL CREATE ROLE tracking_api;
IF DATABASE_PRINCIPAL_ID(N'billing_api') IS NULL CREATE ROLE billing_api;
GO
GRANT SELECT, INSERT, UPDATE ON SCHEMA::fleet TO fleet_api;
GRANT SELECT, INSERT, UPDATE ON SCHEMA::shipments TO shipments_api;
GRANT SELECT, INSERT ON SCHEMA::tracking TO tracking_api;
GRANT SELECT, INSERT, UPDATE ON SCHEMA::billing TO billing_api;
GO
