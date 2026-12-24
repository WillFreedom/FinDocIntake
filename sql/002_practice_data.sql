USE FinDocIntake;
GO

-- 1. Nullable columns (realistic, needed to study NULL)
IF COL_LENGTH('dbo.Accounts', 'ClosedOn') IS NULL
    ALTER TABLE dbo.Accounts ADD ClosedOn DATE NULL;
IF COL_LENGTH('dbo.Transactions', 'Description') IS NULL
    ALTER TABLE dbo.Transactions ADD Description NVARCHAR(200) NULL;
GO

-- 2. Reset data (local dev only)
DELETE FROM dbo.Balances;
DELETE FROM dbo.Transactions;
DELETE FROM dbo.Accounts;
DBCC CHECKIDENT ('dbo.Transactions', RESEED, 0);
DBCC CHECKIDENT ('dbo.Accounts', RESEED, 0);
GO

-- 3. Accounts
INSERT INTO dbo.Accounts (AccountNumber, HolderName, BaseCurrency, OpenedOn, ClosedOn) VALUES
('ACC-0001', N'José Peña',       'MXN', '2025-03-10', NULL),
('ACC-0002', N'María López',     'MXN', '2025-06-01', NULL),
('ACC-0003', N'John Carter',     'USD', '2024-11-20', '2026-09-30'),
('ACC-0004', N'Ana Ruiz',        'MXN', '2026-01-15', NULL),
('ACC-0005', N'Lucía Fernández', 'USD', '2026-12-01', NULL);   -- no transactions yet

-- 4. Transactions (looked up by account number, not by ID)
INSERT INTO dbo.Transactions (AccountId, TransactionType, Amount, Currency, ValueDate, ExternalReference, Description)
SELECT a.AccountId, v.TransactionType, v.Amount, v.Currency, v.ValueDate, v.ExternalReference, v.Description
FROM (VALUES
    ('ACC-0001', 'C',   25000.00, 'MXN', '2026-12-01', 'EXT-1001', N'Payroll deposit'),
    ('ACC-0001', 'D',    1200.50, 'MXN', '2026-12-03', 'EXT-1002', N'Card payment'),
    ('ACC-0001', 'D',     350.00, 'MXN', '2026-12-05', 'EXT-1003', NULL),
    ('ACC-0001', 'D',   60000.00, 'MXN', '2026-12-10', 'EXT-1004', N'Wire transfer'),
    ('ACC-0002', 'C',   18000.00, 'MXN', '2026-12-01', 'EXT-2001', N'Payroll deposit'),
    ('ACC-0002', 'D',    4500.00, 'MXN', '2026-12-02', 'EXT-2002', N''),
    ('ACC-0002', 'D',     999.99, 'MXN', '2026-12-15', 'EXT-2003', NULL),
    ('ACC-0002', 'C',     500.00, 'USD', '2026-12-16', 'EXT-2004', N'FX deposit'),
    ('ACC-0003', 'C',    3000.00, 'USD', '2026-08-01', 'EXT-3001', N'Transfer in'),
    ('ACC-0003', 'D',    3000.00, 'USD', '2026-09-29', 'EXT-3002', N'Account closing'),
    ('ACC-0004', 'C', 1500000.00, 'MXN', '2026-12-04', 'EXT-4001', N'Large deposit'),
    ('ACC-0004', 'D',      75.25, 'MXN', '2026-12-04', 'EXT-4002', NULL),
    ('ACC-0004', 'D',   52000.00, 'MXN', '2026-12-18', 'EXT-4003', N'Property tax')
) AS v (AccountNumber, TransactionType, Amount, Currency, ValueDate, ExternalReference, Description)
JOIN dbo.Accounts a ON a.AccountNumber = v.AccountNumber;

-- 5. Daily balance snapshots
INSERT INTO dbo.Balances (AccountId, BalanceDate, Amount, Currency)
SELECT a.AccountId, v.BalanceDate, v.Amount, v.Currency
FROM (VALUES
    ('ACC-0001', '2026-12-10',  -36550.50, 'MXN'),
    ('ACC-0002', '2026-12-15',   12500.01, 'MXN'),
    ('ACC-0004', '2026-12-18', 1447924.75, 'MXN')
) AS v (AccountNumber, BalanceDate, Amount, Currency)
JOIN dbo.Accounts a ON a.AccountNumber = v.AccountNumber;
GO

-- 6. Check
SELECT (SELECT COUNT(*) FROM dbo.Accounts)     AS Accounts,
       (SELECT COUNT(*) FROM dbo.Transactions) AS Transactions,
       (SELECT COUNT(*) FROM dbo.Balances)     AS Balances;