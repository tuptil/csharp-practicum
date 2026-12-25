using System;
using Microsoft.Data.SqlClient;

namespace DbTasks
{
    public static class DbConnectionFactory
    {
        public static string GetConnectionString()
        {
            string cs = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
            if (string.IsNullOrWhiteSpace(cs))
            {
                throw new InvalidOperationException(
                    "Не задана переменная окружения PRACTICE_DB_CONNECTION. " +
                    "Пример: Server=(localdb)\\MSSQLLocalDB;Database=PracticeDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
            return cs;
        }

        public static void PrintSqlException(SqlException ex)
        {
            Console.WriteLine("Ошибка SQL Server:");
            Console.WriteLine("  Number: " + ex.Number);
            Console.WriteLine("  Message: " + ex.Message);
        }
    }
}
