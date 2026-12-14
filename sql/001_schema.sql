-- ============================================================
-- DATABASE: FinDocIntake
-- ============================================================

IF DB_ID('FinDocIntake') IS NULL
    CREATE DATABASE FinDocIntake;
GO

USE FinDocIntake;
GO

-- ============================================================
-- 1. Accounts
-- ============================================================

CREATE TABLE dbo.Accounts
(
    AccountId       BIGINT IDENTITY(1,1) NOT NULL,
    AccountNumber   VARCHAR(20)          NOT NULL,
    HolderName      NVARCHAR(200)        NOT NULL,
    BaseCurrency    CHAR(3)              NOT NULL,
    OpenedOn        DATE                 NOT NULL,
    CreatedAtUtc    DATETIME2(3)         NOT NULL
        CONSTRAINT DF_Accounts_CreatedAtUtc
        DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_Accounts
        PRIMARY KEY CLUSTERED (AccountId),

    CONSTRAINT UQ_Accounts_AccountNumber
        UNIQUE (AccountNumber),

    CONSTRAINT CK_Accounts_BaseCurrency
        CHECK (BaseCurrency LIKE '[A-Z][A-Z][A-Z]' 
            COLLATE Latin1_General_BIN)
);
GO

-- ============================================================
-- 2. Transactions
-- ============================================================

CREATE TABLE dbo.Transactions
(
    TransactionId       BIGINT IDENTITY(1,1) NOT NULL,
    AccountId           BIGINT               NOT NULL,
    TransactionType     CHAR(1)              NOT NULL,
    Amount              DECIMAL(19,4)        NOT NULL,
    Currency            CHAR(3)              NOT NULL,
    ValueDate           DATE                 NOT NULL,
    ExternalReference   VARCHAR(50)          NOT NULL,
    CreatedAtUtc        DATETIME2(3)         NOT NULL
        CONSTRAINT DF_Transactions_CreatedAtUtc
        DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_Transactions
        PRIMARY KEY CLUSTERED (TransactionId),

    CONSTRAINT FK_Transactions_Accounts
        FOREIGN KEY (AccountId)
        REFERENCES dbo.Accounts (AccountId),

    CONSTRAINT CK_Transactions_TransactionType
        CHECK (TransactionType IN ('D', 'C')),

    CONSTRAINT CK_Transactions_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_Transactions_Currency
        CHECK (Currency LIKE '[A-Z][A-Z][A-Z]'
            COLLATE Latin1_General_BIN),

    CONSTRAINT UQ_Transactions_AccountId_ExternalReference
        UNIQUE (AccountId, ExternalReference)
);
GO

-- Covering index for reconciliation queries

CREATE NONCLUSTERED INDEX IX_Transactions_AccountId_ValueDate
    ON dbo.Transactions (AccountId, ValueDate)
    INCLUDE (TransactionType, Amount, Currency);
GO

-- ============================================================
-- 3. Balances
-- ============================================================

CREATE TABLE dbo.Balances
(
    AccountId       BIGINT          NOT NULL,
    BalanceDate     DATE            NOT NULL,
    Amount          DECIMAL(19,4)   NOT NULL,
    Currency        CHAR(3)         NOT NULL,
    CreatedAtUtc    DATETIME2(3)    NOT NULL
        CONSTRAINT DF_Balances_CreatedAtUtc
        DEFAULT (SYSUTCDATETIME()),

    CONSTRAINT PK_Balances
        PRIMARY KEY CLUSTERED (AccountId, BalanceDate),

    CONSTRAINT FK_Balances_Accounts
        FOREIGN KEY (AccountId)
        REFERENCES dbo.Accounts (AccountId),

    CONSTRAINT CK_Balances_Currency
        CHECK (Currency LIKE '[A-Z][A-Z][A-Z]'
            COLLATE Latin1_General_BIN)
);
GO