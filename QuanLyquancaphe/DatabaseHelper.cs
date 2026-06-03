using System.Data.SqlClient;

public class DatabaseHelper
{
    private static string connectionString =
        @"Data Source=MSI\SQLEXPRESS;Initial Catalog=""Coffee Management"";Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}