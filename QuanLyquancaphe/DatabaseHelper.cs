using System.Data.SqlClient;

public class DatabaseHelper
{
    private static string connectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=QuanLyMon;Integrated Security=True;";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }
}