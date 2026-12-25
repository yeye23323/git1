using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace test1
{
    public sealed class CompanyInfo
    {
        public string CompanyName { get; set; } = "COLLAINE AIRCONDITIONING SERVICES";
        public string CompanyTagline { get; set; } = "Sales  *  Installation  *  Inventory";
        public string CompanyAddress { get; set; } = "Mabalacat City, Pampanga";
        public string CompanyContact { get; set; } = "0917-000-0000";
        public string CompanyTIN { get; set; } = "";
        public string ReceiptFooterNote { get; set; } = "Thank you for choosing Collaine Airconditioning Services. Please keep this statement for your records.";
    }

    public sealed class LatePaymentPolicy
    {
        public int GracePeriodDays { get; set; } = 3;
        public string PenaltyType { get; set; } = "Percent"; // "Percent" or "Fixed"
        public decimal PenaltyValue { get; set; } = 3.00m; // Month 1 penalty (kept for compatibility)
        public decimal Month1PenaltyPercent { get; set; } = 3.00m;
        public decimal Month2PenaltyPercent { get; set; } = 5.00m;
        public int PullOutEligibleMonths { get; set; } = 3;
    }

    public sealed class InstallmentPlanInfo
    {
        public int PlanID { get; set; }
        public string PlanName { get; set; }
        public int Months { get; set; }
        public decimal TotalInterestRate { get; set; }
        public override string ToString()
        {
            return $"{PlanName} ({TotalInterestRate:0.##}% total)";
        }
    }

    public static class DatabaseHelper
    {
        // Universal connection string for local Microsoft SQL Server Express
        // cian string pc
        //public static string ConnectionString = @"Server=DESKTOP-TJJ99FG\SQLEXPRESS;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
        //// ren laptop
<<<<<<< HEAD
        // public static string ConnectionString = @"Server=localhost\SQLEXPRESS01;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
        // ren pc
        public static string ConnectionString = @"Server=localhost\SQLEXPRESS;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
=======
        public static string ConnectionString = @"Server=localhost\SQLEXPRESS01;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
        // ren pc
        // public static string ConnectionString = @"Server=localhost\SQLEXPRESS;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
>>>>>>> fe31233206ecdf69fdb87bded4ee949c55a19b76

        private static bool _schemaEnsured = false;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    errorMessage = null;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Ensures all master data, settings, and schema upgrades exist in RAC_DB.
        /// Safe to call repeatedly; runs once per app session unless forceRefresh is true.
        /// </summary>
        public static void EnsureEnterpriseSchema(bool forceRefresh = false)
        {
            if (_schemaEnsured && !forceRefresh) return;

            EnsureSupplierBrandsTable();
            EnsureSystemSettingsTable();

            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    -- 1. Per-product low stock threshold on Inventory
                    IF COL_LENGTH('dbo.Inventory', 'LowStockThreshold') IS NULL
                    BEGIN
                        ALTER TABLE dbo.Inventory ADD LowStockThreshold INT NOT NULL CONSTRAINT DF_Inventory_LowStockThreshold DEFAULT 5;
                    END;

                    -- Existing products remain approved; new procurement products require admin pricing approval.
                    IF COL_LENGTH('dbo.Inventory', 'IsSellingPriceApproved') IS NULL
                    BEGIN
                        ALTER TABLE dbo.Inventory ADD IsSellingPriceApproved BIT NOT NULL CONSTRAINT DF_Inventory_SellingPriceApproved DEFAULT 1;
                    END;
                    EXEC sys.sp_executesql N'UPDATE dbo.Inventory SET IsSellingPriceApproved = 0 WHERE CashPrice IS NULL OR CashPrice <= 0';

                    IF COL_LENGTH('dbo.Inventory', 'ConditionStatus') IS NULL
                        ALTER TABLE dbo.Inventory ADD ConditionStatus NVARCHAR(40) NOT NULL CONSTRAINT DF_Inventory_ConditionStatus DEFAULT 'New';
                    IF COL_LENGTH('dbo.Inventory', 'RepossessedFromContractID') IS NULL
                        ALTER TABLE dbo.Inventory ADD RepossessedFromContractID INT NULL;

                    IF COL_LENGTH('dbo.InstallmentSchedule', 'PenaltyAmount') IS NULL
                        ALTER TABLE dbo.InstallmentSchedule ADD PenaltyAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_InstallmentSchedule_PenaltyAmount DEFAULT 0;
                    IF COL_LENGTH('dbo.SalesContracts', 'FinancedPrincipal') IS NULL
                        ALTER TABLE dbo.SalesContracts ADD FinancedPrincipal DECIMAL(18,2) NULL;
                    IF COL_LENGTH('dbo.SalesContracts', 'OriginalInterestRate') IS NULL
                        ALTER TABLE dbo.SalesContracts ADD OriginalInterestRate DECIMAL(8,2) NULL;

                    IF OBJECT_ID('dbo.ContractNotices', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.ContractNotices (
                            NoticeID INT IDENTITY(1,1) PRIMARY KEY,
                            ContractID INT NOT NULL,
                            NoticeType NVARCHAR(30) NOT NULL,
                            NoticeDate DATETIME NOT NULL DEFAULT GETDATE(),
                            DeliveryMethod NVARCHAR(40) NOT NULL,
                            Notes NVARCHAR(500) NULL,
                            RecordedBy NVARCHAR(120) NOT NULL,
                            CONSTRAINT UQ_ContractNotices_Contract_Type UNIQUE (ContractID, NoticeType)
                        );
                    END;

                    IF OBJECT_ID('dbo.ContractManagementActions', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.ContractManagementActions (
                            ActionID INT IDENTITY(1,1) PRIMARY KEY,
                            ContractID INT NOT NULL,
                            ActionType NVARCHAR(30) NOT NULL,
                            ActionDate DATETIME NOT NULL DEFAULT GETDATE(),
                            Reason NVARCHAR(500) NOT NULL,
                            PrincipalAmount DECIMAL(18,2) NULL,
                            PenaltyAmount DECIMAL(18,2) NULL,
                            InterestRate DECIMAL(8,2) NULL,
                            TermsMonths INT NULL,
                            RestructuredAmount DECIMAL(18,2) NULL,
                            PreviousPaymentsReceived DECIMAL(18,2) NULL,
                            BalanceWrittenOff DECIMAL(18,2) NULL,
                            NewInventoryItemID INT NULL,
                            UnitSerialNumber NVARCHAR(100) NULL,
                            ResalePrice DECIMAL(18,2) NULL,
                            ProcessedBy NVARCHAR(120) NOT NULL
                        );
                    END;

                    -- 1b. Active flag on SupplierCatalog so unlinked/disabled brands or models can be blocked from POs without losing history
                    IF COL_LENGTH('dbo.SupplierCatalog', 'IsActive') IS NULL
                    BEGIN
                        ALTER TABLE dbo.SupplierCatalog ADD IsActive BIT NOT NULL CONSTRAINT DF_SupplierCatalog_IsActive DEFAULT 1;
                    END;

                    -- 2. Optional warranty, service area, and service fee metadata on SalesContracts
                    IF COL_LENGTH('dbo.SalesContracts', 'WarrantyTerms') IS NULL
                        ALTER TABLE dbo.SalesContracts ADD WarrantyTerms NVARCHAR(250) NULL;
                    IF COL_LENGTH('dbo.SalesContracts', 'ServiceFeeAmount') IS NULL
                        ALTER TABLE dbo.SalesContracts ADD ServiceFeeAmount DECIMAL(18,2) NOT NULL CONSTRAINT DF_SalesContracts_ServiceFee DEFAULT 0;
                    IF COL_LENGTH('dbo.SalesContracts', 'ServiceArea') IS NULL
                        ALTER TABLE dbo.SalesContracts ADD ServiceArea NVARCHAR(150) NULL;

                    -- 3. Optional ServiceArea, StatusReason, Email & Valid ID photo columns on Customers
                    IF COL_LENGTH('dbo.Customers', 'ServiceArea') IS NULL
                        ALTER TABLE dbo.Customers ADD ServiceArea NVARCHAR(150) NULL;
                    IF COL_LENGTH('dbo.Customers', 'StatusReason') IS NULL
                        ALTER TABLE dbo.Customers ADD StatusReason NVARCHAR(250) NULL;
                    IF COL_LENGTH('dbo.Customers', 'Email') IS NULL
                        ALTER TABLE dbo.Customers ADD Email NVARCHAR(150) NULL;
                    IF COL_LENGTH('dbo.Customers', 'ValidIDType') IS NULL
                        ALTER TABLE dbo.Customers ADD ValidIDType NVARCHAR(100) NULL;
                    IF COL_LENGTH('dbo.Customers', 'ValidIDFront') IS NULL
                        ALTER TABLE dbo.Customers ADD ValidIDFront VARBINARY(MAX) NULL;
                    IF COL_LENGTH('dbo.Customers', 'ValidIDBack') IS NULL
                        ALTER TABLE dbo.Customers ADD ValidIDBack VARBINARY(MAX) NULL;
                    IF OBJECT_ID('dbo.Suppliers', 'U') IS NOT NULL AND COL_LENGTH('dbo.Suppliers', 'Email') IS NULL
                        ALTER TABLE dbo.Suppliers ADD Email NVARCHAR(150) NULL;

                    -- 4. Technicians Master Data table (replaces Technician login accounts)
                    IF OBJECT_ID('dbo.Technicians', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.Technicians (
                            TechnicianID INT IDENTITY(1,1) PRIMARY KEY,
                            FullName NVARCHAR(120) NOT NULL UNIQUE,
                            ContactNumber NVARCHAR(50) NULL,
                            Specialty NVARCHAR(100) NULL DEFAULT 'AC Installation & Service',
                            IsActive BIT NOT NULL DEFAULT 1,
                            CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                        );
                    END;

                    -- Migrate any legacy Technician users into Technicians table and remove Technician login rows
                    INSERT INTO dbo.Technicians (FullName, Specialty, IsActive)
                    SELECT DISTINCT u.FullName, 'AC Installation & Service', u.IsActive
                    FROM dbo.Users u
                    WHERE u.Role = 'Technician'
                      AND NOT EXISTS (SELECT 1 FROM dbo.Technicians t WHERE LOWER(t.FullName) = LOWER(u.FullName));

                    DELETE FROM dbo.Users WHERE Role = 'Technician';

                    -- Normalize Staff/Cashier -> Staff
                    UPDATE dbo.Users SET Role = 'Staff' WHERE Role = 'Staff/Cashier';

                    -- 5. Standard Installation / Service Fees
                    IF OBJECT_ID('dbo.ServiceFees', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.ServiceFees (
                            FeeID INT IDENTITY(1,1) PRIMARY KEY,
                            ServiceName NVARCHAR(120) NOT NULL UNIQUE,
                            DefaultAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
                            UnitLabel NVARCHAR(50) NULL DEFAULT 'per job',
                            IsActive BIT NOT NULL DEFAULT 1
                        );
                        INSERT INTO dbo.ServiceFees (ServiceName, DefaultAmount, UnitLabel, IsActive) VALUES
                            ('Free Standard Installation', 0.00, 'per unit', 1),
                            ('Standard Split-Type Installation', 2500.00, 'per unit', 1),
                            ('Standard Window-Type Installation', 1000.00, 'per unit', 1),
                            ('Extra Copper Pipe & Insulation', 350.00, 'per foot', 1),
                            ('Heavy-Duty Outdoor Wall Bracket', 850.00, 'per set', 1),
                            ('General Cleaning & Checkup', 800.00, 'per unit', 1);
                    END;

                    -- 6. Valid ID Types
                    IF OBJECT_ID('dbo.ValidIDTypes', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.ValidIDTypes (
                            IDTypeID INT IDENTITY(1,1) PRIMARY KEY,
                            IDTypeName NVARCHAR(100) NOT NULL UNIQUE,
                            IsActive BIT NOT NULL DEFAULT 1
                        );
                        INSERT INTO dbo.ValidIDTypes (IDTypeName, IsActive) VALUES
                            ('PhilSys / National ID', 1),
                            ('Driver''s License', 1),
                            ('UMID', 1),
                            ('Passport', 1),
                            ('SSS / GSIS ID', 1),
                            ('Postal ID', 1),
                            ('Voter''s ID', 1),
                            ('PRC ID', 1);
                    END;

                    -- 7. Warranty Templates
                    IF OBJECT_ID('dbo.WarrantyTemplates', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.WarrantyTemplates (
                            WarrantyID INT IDENTITY(1,1) PRIMARY KEY,
                            TemplateName NVARCHAR(120) NOT NULL UNIQUE,
                            PartsServiceMonths INT NOT NULL DEFAULT 12,
                            CompressorMonths INT NOT NULL DEFAULT 60,
                            Description NVARCHAR(300) NULL,
                            IsActive BIT NOT NULL DEFAULT 1
                        );
                        INSERT INTO dbo.WarrantyTemplates (TemplateName, PartsServiceMonths, CompressorMonths, Description, IsActive) VALUES
                            ('Standard Inverter Warranty', 12, 60, '1 Year Parts & Service, 5 Years Compressor Warranty', 1),
                            ('Standard Non-Inverter Warranty', 12, 36, '1 Year Parts & Service, 3 Years Compressor Warranty', 1),
                            ('Commercial Heavy-Duty Warranty', 24, 60, '2 Years Parts & Service, 5 Years Compressor Warranty', 1);
                    END;

                    -- 8. Service Areas / Barangays or Cities
                    IF OBJECT_ID('dbo.ServiceAreas', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.ServiceAreas (
                            AreaID INT IDENTITY(1,1) PRIMARY KEY,
                            AreaName NVARCHAR(120) NOT NULL,
                            CityMunicipality NVARCHAR(120) NOT NULL,
                            DeliveryFee DECIMAL(18,2) NOT NULL DEFAULT 0,
                            IsActive BIT NOT NULL DEFAULT 1,
                            CONSTRAINT UQ_ServiceAreas_AreaCity UNIQUE (AreaName, CityMunicipality)
                        );
                        INSERT INTO dbo.ServiceAreas (AreaName, CityMunicipality, DeliveryFee, IsActive) VALUES
                            ('Mabiga', 'Mabalacat City', 0.00, 1),
                            ('Dau', 'Mabalacat City', 0.00, 1),
                            ('Balibago', 'Angeles City', 200.00, 1),
                            ('Sto. Rosario', 'Angeles City', 250.00, 1),
                            ('Dolores', 'San Fernando', 400.00, 1);
                    END;

                    -- 9. Cancel / Void / Blacklist Reasons
                    IF OBJECT_ID('dbo.StatusReasons', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.StatusReasons (
                            ReasonID INT IDENTITY(1,1) PRIMARY KEY,
                            Category NVARCHAR(50) NOT NULL,
                            ReasonText NVARCHAR(200) NOT NULL,
                            IsActive BIT NOT NULL DEFAULT 1,
                            CONSTRAINT UQ_StatusReasons_CatText UNIQUE (Category, ReasonText)
                        );
                        INSERT INTO dbo.StatusReasons (Category, ReasonText, IsActive) VALUES
                            ('Blacklist', 'Repeated missed payments / Delinquent account', 1),
                            ('Blacklist', 'Falsified ID or invalid contact information', 1),
                            ('Blacklist', 'Unreachable / Relocated without notice', 1),
                            ('Cancel', 'Customer requested cancellation before installation', 1),
                            ('Cancel', 'Supplier delivery delay / Out of stock', 1),
                            ('Cancel', 'Duplicate or erroneous order entry', 1),
                            ('Void', 'Incorrect payment amount encoded', 1),
                            ('Void', 'Wrong payment method or reference number', 1);
                    END;

                    -- 10. PaymentMethods table fallback
                    IF OBJECT_ID('dbo.PaymentMethods', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.PaymentMethods (
                            MethodID INT IDENTITY(1,1) PRIMARY KEY,
                            MethodName NVARCHAR(100) NOT NULL UNIQUE,
                            IsActive BIT NOT NULL DEFAULT 1,
                            SortOrder INT NOT NULL DEFAULT 0
                        );
                        INSERT INTO dbo.PaymentMethods (MethodName, IsActive, SortOrder) VALUES
                            ('Cash', 1, 1),
                            ('GCash', 1, 2),
                            ('Bank Transfer', 1, 3),
                            ('Check', 1, 4);
                    END;

                    -- 11. Installment Plans & Per-Term Interest Rates
                    IF OBJECT_ID('dbo.InstallmentPlans', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.InstallmentPlans (
                            PlanID INT IDENTITY(1,1) PRIMARY KEY,
                            PlanName NVARCHAR(80) NOT NULL,
                            Months INT NOT NULL UNIQUE,
                            TotalInterestRate DECIMAL(8,2) NOT NULL DEFAULT 0.00,
                            IsActive BIT NOT NULL DEFAULT 1
                        );
                        INSERT INTO dbo.InstallmentPlans (PlanName, Months, TotalInterestRate, IsActive) VALUES
                            ('3 Months Plan', 3, 4.50, 1),
                            ('6 Months Plan', 6, 12.00, 1),
                            ('9 Months Plan', 9, 22.50, 1),
                            ('12 Months Plan', 12, 36.00, 1);
                    END;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string migrateInterestSql = @"
                    IF COL_LENGTH('dbo.InstallmentPlans', 'TotalInterestRate') IS NULL
                        ALTER TABLE dbo.InstallmentPlans ADD TotalInterestRate DECIMAL(8,2) NULL;

                    IF COL_LENGTH('dbo.InstallmentPlans', 'MonthlyInterestRate') IS NOT NULL
                        EXEC(N'UPDATE dbo.InstallmentPlans
                               SET TotalInterestRate = CONVERT(DECIMAL(8,2), MonthlyInterestRate * Months)
                               WHERE TotalInterestRate IS NULL');
                    ELSE
                        UPDATE dbo.InstallmentPlans SET TotalInterestRate = 0.00 WHERE TotalInterestRate IS NULL;

                    IF EXISTS (
                        SELECT 1 FROM sys.columns
                        WHERE object_id = OBJECT_ID('dbo.InstallmentPlans')
                          AND name = 'TotalInterestRate'
                          AND is_nullable = 1)
                        ALTER TABLE dbo.InstallmentPlans ALTER COLUMN TotalInterestRate DECIMAL(8,2) NOT NULL;

                    IF NOT EXISTS (
                        SELECT 1
                        FROM sys.default_constraints dc
                        INNER JOIN sys.columns c
                            ON c.object_id = dc.parent_object_id
                           AND c.column_id = dc.parent_column_id
                        WHERE dc.parent_object_id = OBJECT_ID('dbo.InstallmentPlans')
                          AND c.name = 'TotalInterestRate')
                        ALTER TABLE dbo.InstallmentPlans
                            ADD CONSTRAINT DF_InstallmentPlans_TotalInterestRate DEFAULT (0.00) FOR TotalInterestRate;";
                using (var cmd = new SqlCommand(migrateInterestSql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            _schemaEnsured = true;
        }

        public static void EnsureSupplierBrandsTable()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    IF OBJECT_ID('dbo.SupplierBrands', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.SupplierBrands (
                            SupplierBrandID INT IDENTITY(1,1) PRIMARY KEY,
                            SupplierID INT NOT NULL,
                            BrandID INT NOT NULL,
                            CONSTRAINT UQ_SupplierBrands_Supplier_Brand UNIQUE (SupplierID, BrandID),
                            CONSTRAINT FK_SupplierBrands_Suppliers FOREIGN KEY (SupplierID) REFERENCES dbo.Suppliers(SupplierID),
                            CONSTRAINT FK_SupplierBrands_Brands FOREIGN KEY (BrandID) REFERENCES dbo.Brands(BrandID)
                        );

                        INSERT INTO dbo.SupplierBrands (SupplierID, BrandID)
                        SELECT DISTINCT sc.SupplierID, b.BrandID
                        FROM dbo.SupplierCatalog sc
                        INNER JOIN dbo.Brands b ON LOWER(b.BrandName) = LOWER(sc.Brand)
                        WHERE NOT EXISTS (
                            SELECT 1 FROM dbo.SupplierBrands sb
                            WHERE sb.SupplierID = sc.SupplierID AND sb.BrandID = b.BrandID
                        );
                    END";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void EnsureSystemSettingsTable()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"
                    IF OBJECT_ID('dbo.SystemSettings', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.SystemSettings (
                            SettingKey NVARCHAR(100) NOT NULL PRIMARY KEY,
                            SettingValue NVARCHAR(400) NOT NULL,
                            Description NVARCHAR(300) NULL,
                            UpdatedAt DATETIME NOT NULL DEFAULT GETDATE()
                        );
                    END;

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'DefaultDownPaymentPercent')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('DefaultDownPaymentPercent', '16.67', 'Default down payment percentage applied to AC installment price');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'DefaultTermsMonths')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('DefaultTermsMonths', '6', 'Default installment duration in months');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'GracePeriodDays')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('GracePeriodDays', '3', 'Days past due date before late penalty applies (e.g. 1-3 days)');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'LatePenaltyType')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('LatePenaltyType', 'Percent', 'Percent or Fixed');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'LatePenaltyValue')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('LatePenaltyValue', '3.00', '1st month overdue penalty percentage or fixed PHP amount');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'Month1PenaltyPercent')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('Month1PenaltyPercent', '3.00', '1st month overdue penalty rate (%) after grace period');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'Month2PenaltyPercent')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('Month2PenaltyPercent', '5.00', '2nd+ month overdue escalated penalty rate (%)');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'PullOutEligibleMonths')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('PullOutEligibleMonths', '3', 'Overdue month threshold for administrator review of physical unit recovery');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'DefaultLowStockThreshold')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('DefaultLowStockThreshold', '5', 'Default low-stock threshold assigned to newly created AC products');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'CompanyName')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('CompanyName', 'COLLAINE AIRCONDITIONING SERVICES', 'Business name printed on official receipts and headers');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'CompanyTagline')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('CompanyTagline', 'Sales  *  Parts  *  Service  *  Installation', 'Business tagline printed on receipts');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'CompanyAddress')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('CompanyAddress', 'Mabalacat City, Pampanga', 'Business address printed on receipts');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'CompanyContact')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('CompanyContact', '0917-000-0000', 'Business contact number printed on receipts');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'CompanyTIN')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('CompanyTIN', '', 'Business TIN printed on receipts');

                    IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = 'ReceiptFooterNote')
                        INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, Description)
                        VALUES ('ReceiptFooterNote', 'Thank you for choosing Collaine Airconditioning Services. Please keep this statement for your records.', 'Footer message on official PDF receipts');

                    DELETE FROM dbo.SystemSettings WHERE SettingKey = 'DarkModeEnabled';

                    IF COL_LENGTH('dbo.PaymentTransactions', 'IsVoided') IS NULL
                        ALTER TABLE dbo.PaymentTransactions ADD IsVoided BIT NOT NULL CONSTRAINT DF_PaymentTransactions_IsVoided DEFAULT 0;
                    IF COL_LENGTH('dbo.PaymentTransactions', 'VoidedAt') IS NULL
                        ALTER TABLE dbo.PaymentTransactions ADD VoidedAt DATETIME NULL;
                    IF COL_LENGTH('dbo.PaymentTransactions', 'VoidedBy') IS NULL
                        ALTER TABLE dbo.PaymentTransactions ADD VoidedBy NVARCHAR(120) NULL;
                    IF COL_LENGTH('dbo.PaymentTransactions', 'VoidReason') IS NULL
                        ALTER TABLE dbo.PaymentTransactions ADD VoidReason NVARCHAR(500) NULL;

                    IF OBJECT_ID('dbo.PaymentTransactionAllocations', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.PaymentTransactionAllocations (
                            AllocationID INT IDENTITY(1,1) PRIMARY KEY,
                            PaymentID INT NOT NULL,
                            ScheduleID INT NOT NULL,
                            Amount DECIMAL(18,2) NOT NULL,
                            CreatedAt DATETIME NOT NULL CONSTRAINT DF_PaymentTransactionAllocations_CreatedAt DEFAULT GETDATE(),
                            CONSTRAINT UQ_PaymentTransactionAllocations_Payment_Schedule UNIQUE (PaymentID, ScheduleID),
                            CONSTRAINT CK_PaymentTransactionAllocations_Amount CHECK (Amount > 0)
                        );
                    END;

                    IF OBJECT_ID('dbo.FinancialActionRequests', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.FinancialActionRequests (
                            RequestID INT IDENTITY(1,1) PRIMARY KEY,
                            ActionType NVARCHAR(30) NOT NULL,
                            PaymentID INT NULL,
                            ContractID INT NOT NULL,
                            Reason NVARCHAR(500) NOT NULL,
                            Status NVARCHAR(20) NOT NULL CONSTRAINT DF_FinancialActionRequests_Status DEFAULT 'Pending',
                            RequestedBy NVARCHAR(120) NOT NULL,
                            RequestedAt DATETIME NOT NULL CONSTRAINT DF_FinancialActionRequests_RequestedAt DEFAULT GETDATE(),
                            ReviewedBy NVARCHAR(120) NULL,
                            ReviewedAt DATETIME NULL,
                            ReviewNotes NVARCHAR(500) NULL,
                            RefundAmount DECIMAL(18,2) NULL,
                            RefundMethod NVARCHAR(100) NULL,
                            RefundReference NVARCHAR(150) NULL,
                            RetainedAmount DECIMAL(18,2) NULL,
                            RetainedReason NVARCHAR(500) NULL
                        );
                        CREATE INDEX IX_FinancialActionRequests_ContractStatus
                            ON dbo.FinancialActionRequests (ContractID, Status, ActionType);
                    END;

                    IF OBJECT_ID('dbo.ContractRefunds', 'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.ContractRefunds (
                            RefundID INT IDENTITY(1,1) PRIMARY KEY,
                            RequestID INT NOT NULL,
                            ContractID INT NOT NULL,
                            RefundAmount DECIMAL(18,2) NOT NULL,
                            PaymentMethod NVARCHAR(100) NOT NULL,
                            ReferenceReceipt NVARCHAR(150) NOT NULL,
                            RecordedBy NVARCHAR(120) NOT NULL,
                            RecordedAt DATETIME NOT NULL CONSTRAINT DF_ContractRefunds_RecordedAt DEFAULT GETDATE(),
                            CONSTRAINT UQ_ContractRefunds_Request UNIQUE (RequestID),
                            CONSTRAINT CK_ContractRefunds_Amount CHECK (RefundAmount > 0)
                        );
                    END;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static Dictionary<string, string> ReadAllSettings()
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                EnsureSystemSettingsTable();
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT SettingKey, SettingValue FROM dbo.SystemSettings", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string key = r["SettingKey"]?.ToString();
                            string val = r["SettingValue"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(key))
                                dict[key] = val;
                        }
                    }
                }
            }
            catch
            {
                // Fallback to defaults if DB unavailable
            }
            return dict;
        }

        public static List<InstallmentPlanInfo> GetActiveInstallmentPlans()
        {
            var plans = new List<InstallmentPlanInfo>();
            try
            {
                EnsureEnterpriseSchema();
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("SELECT PlanID, PlanName, Months, TotalInterestRate FROM dbo.InstallmentPlans WHERE IsActive = 1 ORDER BY Months", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            plans.Add(new InstallmentPlanInfo
                            {
                                PlanID = Convert.ToInt32(r["PlanID"]),
                                PlanName = r["PlanName"].ToString(),
                                Months = Convert.ToInt32(r["Months"]),
                                TotalInterestRate = Convert.ToDecimal(r["TotalInterestRate"])
                            });
                        }
                    }
                }
            }
            catch { }

            if (plans.Count == 0)
            {
                plans.Add(new InstallmentPlanInfo { PlanID = 0, PlanName = "3 Months Plan", Months = 3, TotalInterestRate = 4.50m });
                plans.Add(new InstallmentPlanInfo { PlanID = 0, PlanName = "6 Months Plan", Months = 6, TotalInterestRate = 12.00m });
                plans.Add(new InstallmentPlanInfo { PlanID = 0, PlanName = "9 Months Plan", Months = 9, TotalInterestRate = 22.50m });
                plans.Add(new InstallmentPlanInfo { PlanID = 0, PlanName = "12 Months Plan", Months = 12, TotalInterestRate = 36.00m });
            }
            return plans;
        }

        public static void GetInstallmentDefaults(
            out decimal downPaymentPercent,
            out int defaultTermsMonths)
        {
            downPaymentPercent = 16.67m;
            defaultTermsMonths = 6;

            var settings = ReadAllSettings();
            if (settings.TryGetValue("DefaultDownPaymentPercent", out string dpStr) && decimal.TryParse(dpStr, out decimal dp))
                downPaymentPercent = Math.Max(0m, Math.Min(100m, dp));
            if (settings.TryGetValue("DefaultTermsMonths", out string tmStr) && int.TryParse(tmStr, out int tm) && tm > 0)
                defaultTermsMonths = tm;
        }

        public static void SaveInstallmentDefaults(
            decimal downPaymentPercent,
            int defaultTermsMonths)
        {
            EnsureSystemSettingsTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                UpsertSetting(conn, "DefaultDownPaymentPercent", downPaymentPercent.ToString("0.##"));
                UpsertSetting(conn, "DefaultTermsMonths", defaultTermsMonths.ToString());
            }
        }

        public static LatePaymentPolicy GetLatePaymentPolicy()
        {
            var policy = new LatePaymentPolicy();
            var settings = ReadAllSettings();
            if (settings.TryGetValue("GracePeriodDays", out string gp) && int.TryParse(gp, out int days))
                policy.GracePeriodDays = Math.Max(1, Math.Min(3, days));
            if (settings.TryGetValue("LatePenaltyType", out string pt) && !string.IsNullOrWhiteSpace(pt))
                policy.PenaltyType = pt.Equals("Fixed", StringComparison.OrdinalIgnoreCase) ? "Fixed" : "Percent";
            if (settings.TryGetValue("Month1PenaltyPercent", out string m1) && decimal.TryParse(m1, out decimal v1))
                policy.Month1PenaltyPercent = Math.Max(0m, v1);
            else if (settings.TryGetValue("LatePenaltyValue", out string pv) && decimal.TryParse(pv, out decimal val))
                policy.Month1PenaltyPercent = Math.Max(0m, val);
            policy.PenaltyValue = policy.Month1PenaltyPercent;
            if (settings.TryGetValue("Month2PenaltyPercent", out string m2) && decimal.TryParse(m2, out decimal v2))
                policy.Month2PenaltyPercent = Math.Max(0m, v2);
            if (settings.TryGetValue("PullOutEligibleMonths", out string pm) && int.TryParse(pm, out int pullMonths))
                policy.PullOutEligibleMonths = Math.Max(2, Math.Min(12, pullMonths));
            return policy;
        }

        public static void SaveLatePaymentPolicy(int gracePeriodDays, string penaltyType, decimal penaltyValue)
        {
            LatePaymentPolicy existing = GetLatePaymentPolicy();
            decimal m2 = Math.Max(penaltyValue, existing.Month2PenaltyPercent);
            SaveLatePaymentPolicy(gracePeriodDays, penaltyType, penaltyValue, m2, existing.PullOutEligibleMonths);
        }

        public static void SaveLatePaymentPolicy(int gracePeriodDays, string penaltyType, decimal month1Penalty, decimal month2Penalty, int pullOutMonths)
        {
            EnsureSystemSettingsTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                UpsertSetting(conn, "GracePeriodDays", Math.Max(1, Math.Min(3, gracePeriodDays)).ToString());
                UpsertSetting(conn, "LatePenaltyType", penaltyType == "Fixed" ? "Fixed" : "Percent");
                UpsertSetting(conn, "LatePenaltyValue", Math.Max(0m, month1Penalty).ToString("0.##"));
                UpsertSetting(conn, "Month1PenaltyPercent", Math.Max(0m, month1Penalty).ToString("0.##"));
                UpsertSetting(conn, "Month2PenaltyPercent", Math.Max(0m, month2Penalty).ToString("0.##"));
                UpsertSetting(conn, "PullOutEligibleMonths", Math.Max(2, Math.Min(12, pullOutMonths)).ToString());
            }
        }

        public static void RefreshDelinquencyStatus()
        {
            EnsureEnterpriseSchema();
            LatePaymentPolicy policy = GetLatePaymentPolicy();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string updateSchedules = @"UPDATE s
                            SET PenaltyAmount = CASE WHEN calc.TargetPenalty > s.PenaltyAmount THEN calc.TargetPenalty ELSE s.PenaltyAmount END,
                                Status = CASE
                                    WHEN s.AmountPaid >= s.AmountDue + (CASE WHEN calc.TargetPenalty > s.PenaltyAmount THEN calc.TargetPenalty ELSE s.PenaltyAmount END) THEN 'PAID'
                                    WHEN s.DueDate < CAST(GETDATE() AS DATE) THEN 'OVERDUE'
                                    WHEN s.AmountPaid > 0 THEN 'PARTIAL'
                                    ELSE 'UNPAID'
                                END
                            FROM dbo.InstallmentSchedule s
                            CROSS APPLY
                            (
                                SELECT CASE
                                    WHEN s.DueDate < DATEADD(DAY, -@GraceDays, CAST(GETDATE() AS DATE))
                                     AND (s.AmountPaid < s.AmountDue OR
                                          (s.AmountPaid >= s.AmountDue AND s.DatePaid IS NOT NULL AND
                                           CAST(s.DatePaid AS DATE) > DATEADD(DAY, @GraceDays, s.DueDate)))
                                    THEN CASE
                                        WHEN DATEDIFF(DAY, s.DueDate, CAST(GETDATE() AS DATE)) >= 30
                                        THEN CASE WHEN @PenaltyType = 'Fixed' THEN @Month2Penalty
                                                  ELSE ROUND(s.AmountDue * @Month2Penalty / 100.0, 2) END
                                        ELSE CASE WHEN @PenaltyType = 'Fixed' THEN @Month1Penalty
                                                  ELSE ROUND(s.AmountDue * @Month1Penalty / 100.0, 2) END
                                    END
                                    ELSE s.PenaltyAmount
                                END AS TargetPenalty
                            ) calc
                            WHERE s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')";
                        using (var cmd = new SqlCommand(updateSchedules, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@GraceDays", policy.GracePeriodDays);
                            cmd.Parameters.AddWithValue("@PenaltyType", policy.PenaltyType);
                            cmd.Parameters.AddWithValue("@Month1Penalty", policy.Month1PenaltyPercent);
                            cmd.Parameters.AddWithValue("@Month2Penalty", Math.Max(policy.Month1PenaltyPercent, policy.Month2PenaltyPercent));
                            cmd.ExecuteNonQuery();
                        }

                        string updateContracts = @"UPDATE c
                            SET ContractStatus = CASE WHEN delinquency.HasDelinquentBalance = 1
                                                      THEN 'Active - Delinquent'
                                                      WHEN c.ContractStatus = 'Active - Delinquent' THEN 'Active'
                                                      ELSE c.ContractStatus END,
                                RemainingBalance = CASE WHEN balance.ScheduleCount > 0
                                                        THEN balance.ScheduleBalance ELSE c.RemainingBalance END
                            FROM dbo.SalesContracts c
                            CROSS APPLY
                            (
                                SELECT COUNT(*) AS ScheduleCount,
                                       COALESCE(SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                         THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid ELSE 0 END), 0) AS ScheduleBalance
                                FROM dbo.InstallmentSchedule s
                                WHERE s.ContractID = c.ContractID
                                  AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                            ) balance
                            CROSS APPLY
                            (
                                SELECT CASE WHEN EXISTS
                                (
                                    SELECT 1 FROM dbo.InstallmentSchedule s
                                    WHERE s.ContractID = c.ContractID
                                      AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED', 'PAID')
                                      AND s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                      AND s.DueDate < DATEADD(DAY, -@GraceDays, CAST(GETDATE() AS DATE))
                                ) THEN 1 ELSE 0 END AS HasDelinquentBalance
                            ) delinquency
                            WHERE c.ContractStatus IN ('Active', 'Active - Delinquent', 'Completed')";
                        using (var cmd = new SqlCommand(updateContracts, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@GraceDays", policy.GracePeriodDays);
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public static int GetDefaultLowStockThreshold()
        {
            var settings = ReadAllSettings();
            if (settings.TryGetValue("DefaultLowStockThreshold", out string val) && int.TryParse(val, out int th))
                return Math.Max(0, th);
            return 5;
        }

        public static void SaveDefaultLowStockThreshold(int threshold)
        {
            EnsureSystemSettingsTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                UpsertSetting(conn, "DefaultLowStockThreshold", Math.Max(0, threshold).ToString());
            }
        }

        public static CompanyInfo GetCompanyInfo()
        {
            var info = new CompanyInfo();
            var settings = ReadAllSettings();
            if (settings.TryGetValue("CompanyName", out string name) && !string.IsNullOrWhiteSpace(name))
                info.CompanyName = name;
            if (settings.TryGetValue("CompanyTagline", out string tag) && !string.IsNullOrWhiteSpace(tag))
                info.CompanyTagline = tag;
            if (settings.TryGetValue("CompanyAddress", out string addr))
                info.CompanyAddress = addr;
            if (settings.TryGetValue("CompanyContact", out string contact))
                info.CompanyContact = contact;
            if (settings.TryGetValue("CompanyTIN", out string tin))
                info.CompanyTIN = tin;
            if (settings.TryGetValue("ReceiptFooterNote", out string footer) && !string.IsNullOrWhiteSpace(footer))
                info.ReceiptFooterNote = footer;
            return info;
        }

        public static void SaveCompanyInfo(CompanyInfo info)
        {
            EnsureSystemSettingsTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                UpsertSetting(conn, "CompanyName", info.CompanyName?.Trim() ?? "");
                UpsertSetting(conn, "CompanyTagline", info.CompanyTagline?.Trim() ?? "");
                UpsertSetting(conn, "CompanyAddress", info.CompanyAddress?.Trim() ?? "");
                UpsertSetting(conn, "CompanyContact", info.CompanyContact?.Trim() ?? "");
                UpsertSetting(conn, "CompanyTIN", info.CompanyTIN?.Trim() ?? "");
                UpsertSetting(conn, "ReceiptFooterNote", info.ReceiptFooterNote?.Trim() ?? "");
            }
        }

        public static int SubmitPaymentVoidRequest(int paymentId, string reason, string requestedBy)
        {
            EnsureEnterpriseSchema();
            if (paymentId <= 0) throw new ArgumentOutOfRangeException(nameof(paymentId));
            if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("A void reason is required.", nameof(reason));

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        int contractId;
                        decimal paymentAmount;
                        string paymentType;
                        bool isVoided;
                        decimal allocationTotal;
                        int allocationCount;
                        using (var cmd = new SqlCommand(@"SELECT pt.ContractID, pt.Amount, pt.PaymentType, pt.IsVoided,
                                                               COUNT(a.AllocationID) AS AllocationCount,
                                                               COALESCE(SUM(a.Amount), 0) AS AllocationTotal
                                                        FROM dbo.PaymentTransactions pt WITH (UPDLOCK, HOLDLOCK)
                                                        LEFT JOIN dbo.PaymentTransactionAllocations a ON a.PaymentID = pt.PaymentID
                                                        WHERE pt.PaymentID = @PaymentID
                                                        GROUP BY pt.ContractID, pt.Amount, pt.PaymentType, pt.IsVoided", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@PaymentID", paymentId);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The selected payment no longer exists.");
                                contractId = Convert.ToInt32(reader["ContractID"]);
                                paymentAmount = Convert.ToDecimal(reader["Amount"]);
                                paymentType = Convert.ToString(reader["PaymentType"]);
                                isVoided = Convert.ToBoolean(reader["IsVoided"]);
                                allocationCount = Convert.ToInt32(reader["AllocationCount"]);
                                allocationTotal = Convert.ToDecimal(reader["AllocationTotal"]);
                            }
                        }

                        if (isVoided) throw new InvalidOperationException("This payment has already been voided.");
                        if (paymentType != "Monthly Installment" && paymentType != "Full Settlement")
                            throw new InvalidOperationException("Down payments and full-payment sales must be handled through the separate sale-cancellation workflow.");
                        if (allocationCount == 0 || allocationTotal != paymentAmount)
                            throw new InvalidOperationException("This payment has no verified installment-allocation record. Older payments cannot be safely reversed because their original schedule allocation was not saved.");

                        using (var cmd = new SqlCommand(@"SELECT ContractStatus FROM dbo.SalesContracts WITH (UPDLOCK, HOLDLOCK)
                                                        WHERE ContractID = @ContractID", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ContractID", contractId);
                            object status = cmd.ExecuteScalar();
                            if (status == null || status == DBNull.Value || status.ToString() == "Cancelled" || status.ToString() == "Repossessed")
                                throw new InvalidOperationException("The contract is no longer eligible for payment reversal.");
                        }

                        using (var cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.FinancialActionRequests WITH (UPDLOCK, HOLDLOCK)
                                                          WHERE ContractID = @ContractID AND Status = 'Pending')
                                                        BEGIN
                                                            SELECT CAST(0 AS INT);
                                                        END
                                                        ELSE
                                                        BEGIN
                                                            INSERT INTO dbo.FinancialActionRequests
                                                                (ActionType, PaymentID, ContractID, Reason, RequestedBy)
                                                            VALUES ('PaymentVoid', @PaymentID, @ContractID, @Reason, @RequestedBy);
                                                            SELECT CAST(SCOPE_IDENTITY() AS INT);
                                                        END", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@PaymentID", paymentId);
                            cmd.Parameters.AddWithValue("@ContractID", contractId);
                            cmd.Parameters.AddWithValue("@Reason", reason.Trim());
                            cmd.Parameters.AddWithValue("@RequestedBy", string.IsNullOrWhiteSpace(requestedBy) ? "Staff" : requestedBy.Trim());
                            int requestId = Convert.ToInt32(cmd.ExecuteScalar());
                            if (requestId == 0) throw new InvalidOperationException("Another financial action is already pending for this contract.");
                            trans.Commit();
                            return requestId;
                        }
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public static int SubmitContractCancellationRequest(int contractId, string reason, string requestedBy)
        {
            EnsureEnterpriseSchema();
            if (contractId <= 0) throw new ArgumentOutOfRangeException(nameof(contractId));
            if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("A cancellation reason is required.", nameof(reason));

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        string contractStatus;
                        string installationStatus;
                        bool hasInstalledDate;
                        using (var cmd = new SqlCommand(@"SELECT ContractStatus, InstallationStatus, InstalledDate
                                                        FROM dbo.SalesContracts WITH (UPDLOCK, HOLDLOCK)
                                                        WHERE ContractID = @ContractID", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ContractID", contractId);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The selected sale or contract no longer exists.");
                                contractStatus = Convert.ToString(reader["ContractStatus"]);
                                installationStatus = Convert.ToString(reader["InstallationStatus"]);
                                hasInstalledDate = reader["InstalledDate"] != DBNull.Value;
                            }
                        }

                        if (!string.Equals(installationStatus, "Pending Installation", StringComparison.OrdinalIgnoreCase) || hasInstalledDate)
                            throw new InvalidOperationException("Sale cancellation is only available before installation. Installed units require a separate physical return and inspection process.");
                        if (string.Equals(contractStatus, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(contractStatus, "Repossessed", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("This contract is already cancelled or repossessed.");

                        using (var cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.FinancialActionRequests WITH (UPDLOCK, HOLDLOCK)
                                                          WHERE ContractID = @ContractID AND Status = 'Pending')
                                                        BEGIN
                                                            SELECT CAST(0 AS INT);
                                                        END
                                                        ELSE
                                                        BEGIN
                                                            INSERT INTO dbo.FinancialActionRequests (ActionType, ContractID, Reason, RequestedBy)
                                                            VALUES ('SaleCancellation', @ContractID, @Reason, @RequestedBy);
                                                            SELECT CAST(SCOPE_IDENTITY() AS INT);
                                                        END", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@ContractID", contractId);
                            cmd.Parameters.AddWithValue("@Reason", reason.Trim());
                            cmd.Parameters.AddWithValue("@RequestedBy", string.IsNullOrWhiteSpace(requestedBy) ? "Staff" : requestedBy.Trim());
                            int requestId = Convert.ToInt32(cmd.ExecuteScalar());
                            if (requestId == 0) throw new InvalidOperationException("Another financial action is already pending for this contract.");
                            trans.Commit();
                            return requestId;
                        }
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void ReviewFinancialAction(int requestId, bool approve, string reviewer,
            string reviewNotes, decimal refundAmount, string refundMethod, string refundReference,
            decimal retainedAmount, string retainedReason)
        {
            EnsureEnterpriseSchema();
            if (!UserSession.IsAdmin) throw new UnauthorizedAccessException("Only an administrator can review financial reversal requests.");
            if (requestId <= 0) throw new ArgumentOutOfRangeException(nameof(requestId));

            string actionType;
            int contractId;
            int? paymentId = null;
            string requestReason;
            string requestStatus;
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand(@"SELECT ActionType, ContractID, PaymentID, Reason, Status
                                                        FROM dbo.FinancialActionRequests WITH (UPDLOCK, HOLDLOCK)
                                                        WHERE RequestID = @RequestID", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@RequestID", requestId);
                            using (var reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read()) throw new InvalidOperationException("The reversal request no longer exists.");
                                actionType = Convert.ToString(reader["ActionType"]);
                                contractId = Convert.ToInt32(reader["ContractID"]);
                                if (reader["PaymentID"] != DBNull.Value) paymentId = Convert.ToInt32(reader["PaymentID"]);
                                requestReason = Convert.ToString(reader["Reason"]);
                                requestStatus = Convert.ToString(reader["Status"]);
                            }
                        }

                        if (!string.Equals(requestStatus, "Pending", StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException("This request has already been reviewed.");

                        if (!approve)
                        {
                            if (string.IsNullOrWhiteSpace(reviewNotes))
                                throw new ArgumentException("A reason is required when rejecting a request.", nameof(reviewNotes));
                            using (var cmd = new SqlCommand(@"UPDATE dbo.FinancialActionRequests
                                                            SET Status = 'Rejected', ReviewedBy = @Reviewer,
                                                                ReviewedAt = GETDATE(), ReviewNotes = @Notes
                                                            WHERE RequestID = @RequestID AND Status = 'Pending'", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Reviewer", reviewer ?? "Admin");
                                cmd.Parameters.AddWithValue("@Notes", reviewNotes.Trim());
                                cmd.Parameters.AddWithValue("@RequestID", requestId);
                                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("The request was changed by another user. Refresh and try again.");
                            }
                        }
                        else if (actionType == "PaymentVoid")
                        {
                            if (!paymentId.HasValue) throw new InvalidOperationException("The payment-void request has no payment reference.");
                            using (var cmd = new SqlCommand(@"SELECT ContractStatus FROM dbo.SalesContracts WITH (UPDLOCK, HOLDLOCK)
                                                            WHERE ContractID = @ContractID", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                object status = cmd.ExecuteScalar();
                                if (status == null || status == DBNull.Value || status.ToString() == "Cancelled" || status.ToString() == "Repossessed")
                                    throw new InvalidOperationException("The contract is no longer eligible for payment reversal.");
                            }
                            decimal paymentAmount;
                            bool isVoided;
                            string paymentType;
                            using (var cmd = new SqlCommand(@"SELECT Amount, IsVoided, PaymentType
                                                            FROM dbo.PaymentTransactions WITH (UPDLOCK, HOLDLOCK)
                                                            WHERE PaymentID = @PaymentID AND ContractID = @ContractID", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@PaymentID", paymentId.Value);
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read()) throw new InvalidOperationException("The referenced payment no longer exists.");
                                    paymentAmount = Convert.ToDecimal(reader["Amount"]);
                                    isVoided = Convert.ToBoolean(reader["IsVoided"]);
                                    paymentType = Convert.ToString(reader["PaymentType"]);
                                }
                            }
                            if (isVoided) throw new InvalidOperationException("This payment has already been voided.");
                            if (paymentType != "Monthly Installment" && paymentType != "Full Settlement")
                                throw new InvalidOperationException("This payment type must be handled through sale cancellation, not payment void.");

                            var allocations = new DataTable();
                            using (var cmd = new SqlCommand(@"SELECT a.ScheduleID, a.Amount
                                                            FROM dbo.PaymentTransactionAllocations a WITH (UPDLOCK, HOLDLOCK)
                                                            INNER JOIN dbo.InstallmentSchedule s WITH (UPDLOCK, HOLDLOCK)
                                                                ON s.ScheduleID = a.ScheduleID AND s.ContractID = @ContractID
                                                            WHERE a.PaymentID = @PaymentID", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@PaymentID", paymentId.Value);
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                using (var adapter = new SqlDataAdapter(cmd)) adapter.Fill(allocations);
                            }
                            decimal allocationTotal = 0m;
                            foreach (DataRow allocation in allocations.Rows)
                                allocationTotal += Convert.ToDecimal(allocation["Amount"]);
                            if (allocations.Rows.Count == 0 || allocationTotal != paymentAmount)
                                throw new InvalidOperationException("The original schedule allocations are missing or inconsistent; this payment cannot be safely reversed.");

                            foreach (DataRow allocation in allocations.Rows)
                            {
                                using (var cmd = new SqlCommand(@"UPDATE s
                                                                SET AmountPaid = AmountPaid - @Amount,
                                                                    DatePaid = CASE WHEN AmountPaid - @Amount <= 0 THEN NULL
                                                                        ELSE COALESCE((SELECT MAX(pt.PaymentDate)
                                                                                       FROM dbo.PaymentTransactionAllocations a
                                                                                       INNER JOIN dbo.PaymentTransactions pt ON pt.PaymentID = a.PaymentID
                                                                                       WHERE a.ScheduleID = s.ScheduleID AND pt.PaymentID <> @PaymentID AND pt.IsVoided = 0), s.DatePaid) END,
                                                                    Status = CASE
                                                                        WHEN AmountPaid - @Amount >= AmountDue + PenaltyAmount THEN 'PAID'
                                                                        WHEN DueDate < CAST(GETDATE() AS DATE) THEN 'OVERDUE'
                                                                        WHEN AmountPaid - @Amount > 0 THEN 'PARTIAL'
                                                                        ELSE 'UNPAID'
                                                                    END,
                                                                    Remarks = 'Payment reversal applied'
                                                                FROM dbo.InstallmentSchedule s
                                                                WHERE ScheduleID = @ScheduleID AND ContractID = @ContractID
                                                                  AND AmountPaid >= @Amount
                                                                  AND Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')", conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@Amount", allocation["Amount"]);
                                    cmd.Parameters.AddWithValue("@PaymentID", paymentId.Value);
                                    cmd.Parameters.AddWithValue("@ScheduleID", allocation["ScheduleID"]);
                                    cmd.Parameters.AddWithValue("@ContractID", contractId);
                                    if (cmd.ExecuteNonQuery() != 1)
                                        throw new InvalidOperationException("The installment schedule changed since this payment was recorded. No reversal was applied.");
                                }
                            }

                            using (var cmd = new SqlCommand(@"UPDATE dbo.PaymentTransactions
                                                            SET IsVoided = 1, VoidedAt = GETDATE(), VoidedBy = @Reviewer, VoidReason = @Reason
                                                            WHERE PaymentID = @PaymentID AND IsVoided = 0", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Reviewer", reviewer ?? "Admin");
                                cmd.Parameters.AddWithValue("@Reason", requestReason);
                                cmd.Parameters.AddWithValue("@PaymentID", paymentId.Value);
                                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("This payment was already changed by another user.");
                            }

                            using (var cmd = new SqlCommand(@"UPDATE c
                                                            SET RemainingBalance = balance.Amount,
                                                                ContractStatus = CASE
                                                                    WHEN balance.Amount <= 0 THEN 'Completed'
                                                                    WHEN c.ContractStatus = 'Completed' THEN 'Active'
                                                                    ELSE c.ContractStatus END
                                                            FROM dbo.SalesContracts c
                                                            CROSS APPLY
                                                            (
                                                                SELECT COALESCE(SUM(CASE WHEN s.AmountDue + s.PenaltyAmount > s.AmountPaid
                                                                    THEN s.AmountDue + s.PenaltyAmount - s.AmountPaid ELSE 0 END), 0) AS Amount
                                                                FROM dbo.InstallmentSchedule s
                                                                WHERE s.ContractID = c.ContractID
                                                                  AND s.Status NOT IN ('CANCELLED', 'WRITTEN OFF', 'RESTRUCTURED')
                                                            ) balance
                                                            WHERE c.ContractID = @ContractID
                                                              AND c.ContractStatus NOT IN ('Cancelled', 'Repossessed')", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("The contract is no longer eligible for payment reversal.");
                            }

                            using (var cmd = new SqlCommand(@"UPDATE dbo.FinancialActionRequests
                                                            SET Status = 'Approved', ReviewedBy = @Reviewer,
                                                                ReviewedAt = GETDATE(), ReviewNotes = @Notes
                                                            WHERE RequestID = @RequestID AND Status = 'Pending'", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Reviewer", reviewer ?? "Admin");
                                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(reviewNotes) ? (object)DBNull.Value : reviewNotes.Trim());
                                cmd.Parameters.AddWithValue("@RequestID", requestId);
                                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("The request was changed by another user. Refresh and try again.");
                            }
                        }
                        else if (actionType == "SaleCancellation")
                        {
                            if (refundAmount < 0m || retainedAmount < 0m)
                                throw new ArgumentOutOfRangeException("Refund and retained amounts cannot be negative.");
                            using (var cmd = new SqlCommand(@"SELECT ContractStatus, InstallationStatus, InstalledDate
                                                            FROM dbo.SalesContracts WITH (UPDLOCK, HOLDLOCK)
                                                            WHERE ContractID = @ContractID", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read() || Convert.ToString(reader["InstallationStatus"]) != "Pending Installation" ||
                                        reader["InstalledDate"] != DBNull.Value || Convert.ToString(reader["ContractStatus"]) == "Cancelled" ||
                                        Convert.ToString(reader["ContractStatus"]) == "Repossessed")
                                        throw new InvalidOperationException("The sale is no longer pending installation and cannot be cancelled by this workflow.");
                                }
                            }
                            decimal totalReceived;
                            using (var cmd = new SqlCommand(@"SELECT COALESCE(SUM(Amount), 0)
                                                            FROM dbo.PaymentTransactions WITH (UPDLOCK, HOLDLOCK)
                                                            WHERE ContractID = @ContractID AND IsVoided = 0", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                totalReceived = Convert.ToDecimal(cmd.ExecuteScalar());
                            }
                            if (refundAmount + retainedAmount != totalReceived)
                                throw new InvalidOperationException(string.Format("The refund and retained amount must reconcile exactly to the {0:N2} received on this contract.", totalReceived));
                            if (refundAmount > 0m && (string.IsNullOrWhiteSpace(refundMethod) || string.IsNullOrWhiteSpace(refundReference)))
                                throw new InvalidOperationException("Record the refund method and receipt/reference before approving the cancellation.");
                            if (retainedAmount > 0m && string.IsNullOrWhiteSpace(retainedReason))
                                throw new InvalidOperationException("A reason is required for any amount retained from the customer.");

                            using (var cmd = new SqlCommand(@"UPDATE dbo.SalesContracts
                                                            SET ContractStatus = 'Cancelled', InstallationStatus = 'Cancelled', RemainingBalance = 0
                                                            WHERE ContractID = @ContractID AND InstallationStatus = 'Pending Installation'
                                                              AND InstalledDate IS NULL AND ContractStatus NOT IN ('Cancelled', 'Repossessed')", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The sale is no longer pending installation. Installed units cannot be cancelled without a physical return and inspection process.");
                            }
                            using (var cmd = new SqlCommand(@"UPDATE dbo.InstallmentSchedule SET Status = 'CANCELLED'
                                                            WHERE ContractID = @ContractID AND Status NOT IN ('WRITTEN OFF', 'RESTRUCTURED')", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@ContractID", contractId);
                                cmd.ExecuteNonQuery();
                            }

                            using (var cmd = new SqlCommand(@"UPDATE dbo.FinancialActionRequests
                                                            SET Status = 'Approved', ReviewedBy = @Reviewer,
                                                                ReviewedAt = GETDATE(), ReviewNotes = @Notes,
                                                                RefundAmount = @RefundAmount, RefundMethod = @RefundMethod,
                                                                RefundReference = @RefundReference, RetainedAmount = @RetainedAmount,
                                                                RetainedReason = @RetainedReason
                                                            WHERE RequestID = @RequestID AND Status = 'Pending'", conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@Reviewer", reviewer ?? "Admin");
                                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(reviewNotes) ? (object)DBNull.Value : reviewNotes.Trim());
                                cmd.Parameters.AddWithValue("@RefundAmount", refundAmount);
                                cmd.Parameters.AddWithValue("@RefundMethod", refundAmount > 0m ? (object)refundMethod.Trim() : DBNull.Value);
                                cmd.Parameters.AddWithValue("@RefundReference", refundAmount > 0m ? (object)refundReference.Trim() : DBNull.Value);
                                cmd.Parameters.AddWithValue("@RetainedAmount", retainedAmount);
                                cmd.Parameters.AddWithValue("@RetainedReason", retainedAmount > 0m ? (object)retainedReason.Trim() : DBNull.Value);
                                cmd.Parameters.AddWithValue("@RequestID", requestId);
                                if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("The request was changed by another user. Refresh and try again.");
                            }
                            if (refundAmount > 0m)
                            {
                                using (var cmd = new SqlCommand(@"INSERT INTO dbo.ContractRefunds
                                                                (RequestID, ContractID, RefundAmount, PaymentMethod, ReferenceReceipt, RecordedBy)
                                                                VALUES (@RequestID, @ContractID, @Amount, @Method, @Reference, @RecordedBy)", conn, trans))
                                {
                                    cmd.Parameters.AddWithValue("@RequestID", requestId);
                                    cmd.Parameters.AddWithValue("@ContractID", contractId);
                                    cmd.Parameters.AddWithValue("@Amount", refundAmount);
                                    cmd.Parameters.AddWithValue("@Method", refundMethod.Trim());
                                    cmd.Parameters.AddWithValue("@Reference", refundReference.Trim());
                                    cmd.Parameters.AddWithValue("@RecordedBy", reviewer ?? "Admin");
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                        else
                        {
                            throw new InvalidOperationException("Unknown financial action request type.");
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }

            LogAudit(approve ? "APPROVE_FINANCIAL_REVERSAL" : "REJECT_FINANCIAL_REVERSAL",
                "FinancialActionRequest", requestId.ToString(),
                "Action=" + actionType + "; Contract=" + contractId + "; Payment=" + (paymentId.HasValue ? paymentId.Value.ToString() : "N/A") +
                "; Reviewer=" + (reviewer ?? "Admin") + "; Notes=" + (reviewNotes ?? ""));
        }

        private static void UpsertSetting(SqlConnection conn, string key, string value)
        {
            string sql = @"
                IF EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = @Key)
                    UPDATE dbo.SystemSettings SET SettingValue = @Value, UpdatedAt = GETDATE() WHERE SettingKey = @Key;
                ELSE
                    INSERT INTO dbo.SystemSettings (SettingKey, SettingValue, UpdatedAt) VALUES (@Key, @Value, GETDATE());";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Key", key);
                cmd.Parameters.AddWithValue("@Value", value ?? "");
                cmd.ExecuteNonQuery();
            }
        }

        public static void LogAudit(string actionName, string entityName, string entityId, string details)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    string sql = @"INSERT INTO dbo.AuditLog (UserID, Username, ActionName, EntityName, EntityID, Details)
                                   VALUES (@UserID, @Username, @ActionName, @EntityName, @EntityID, @Details)";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", UserSession.UserID > 0 ? (object)UserSession.UserID : DBNull.Value);
                        cmd.Parameters.AddWithValue("@Username", UserSession.Username ?? "System");
                        cmd.Parameters.AddWithValue("@ActionName", actionName ?? "");
                        cmd.Parameters.AddWithValue("@EntityName", entityName ?? "");
                        cmd.Parameters.AddWithValue("@EntityID", entityId ?? "");
                        cmd.Parameters.AddWithValue("@Details", details ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Audit logging should never block primary operations
            }
        }
    }
}
