using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DbTasks
{
    public static class Task28_Select
    {
        public static async Task RunAsync()
        {
            string cs = DbConnectionFactory.GetConnectionString();
            const string sql = "SELECT EmployeeName, Salary FROM Employees ORDER BY EmployeeId";

            try
            {
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (!reader.HasRows)
                        {
                            Console.WriteLine("Сотрудники не найдены.");
                            return;
                        }

                        Console.WriteLine("{0,-25} | {1,12}", "Сотрудник", "Зарплата");
                        Console.WriteLine(new string('-', 42));

                        while (await reader.ReadAsync())
                        {
                            string name = reader.GetString(0);
                            decimal salary = reader.GetDecimal(1);
                            Console.WriteLine("{0,-25} | {1,12:F2}", name, salary);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                DbConnectionFactory.PrintSqlException(ex);
            }
        }
    }
}
