/*  Reference and demo data for a new environment. */
USE ContosoLogistics;
GO
SET NOCOUNT ON;

INSERT INTO fleet.Driver (EmployeeNumber, FullName, LicenceCategory, LicenceExpiry, Phone, IsActive) VALUES
    ('E01234', N'Sam Patel', 'C', '2029-06-30', '+44 7700 900123', 1),
    ('E01877', N'Dana Kowalski', 'CE', '2028-11-15', '+44 7700 900456', 1),
    ('E02210', N'Lee Morgan', 'B', '2027-03-01', NULL, 1);

INSERT INTO fleet.Vehicle (Registration, Type, CapacityKg, HomeDepot, Status, CreatedUtc, ModifiedUtc) VALUES
    ('LK24FRT', 'RigidTruck', 12000, N'Daventry', 'Available', SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('MX73ART', 'Articulated', 26000, N'Daventry', 'Available', SYSUTCDATETIME(), SYSUTCDATETIME()),
    ('YB22VAN', 'Van', 1200, N'Leeds', 'Available', SYSUTCDATETIME(), SYSUTCDATETIME());

INSERT INTO billing.RateCard (Code, BaseCharge, RatePerKm, RatePerKg, Currency, ValidFrom, ValidTo) VALUES
    ('UK-STD-2026', 45.00, 1.35, 0.018, 'GBP', '2026-01-01', '2026-12-31'),
    ('UK-STD-2027', 47.50, 1.40, 0.019, 'GBP', '2027-01-01', NULL);
GO
