using System;
using System.Data;
using System.Data.SqlClient;

namespace test1
{
    public static class DatabaseHelper
    {
        // Universal connection string for local Microsoft SQL Server Express
        // cian string pc
        public static string ConnectionString = @"Server=DESKTOP-TJJ99FG\SQLEXPRESS;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
        //// ren laptop
        //public static string ConnectionString = @"Server=localhost\SQLEXPRESS01;Database=RAC_DB;Integrated Security=True;TrustServerCertificate=True;";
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
        /// Ensures the SupplierBrands junction table exists in RAC_DB and seeds any
        /// existing SupplierCatalog supplier-brand pairs if the table was just created.
        /// </summary>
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
    }
}
