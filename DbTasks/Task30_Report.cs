using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DbTasks
{
    public static class Task30_Report
    {
        public static async Task RunAsync()
        {
            string cs = DbConnectionFactory.GetConnectionString();
            const string sql = @"
                SELECT d.DepartmentName,
                       COUNT(e.EmployeeId) AS EmpCount,
                       AVG(e.Salary) AS AvgSalary
                FROM Departments d
                LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
                GROUP BY d.DepartmentName
                ORDER BY d.DepartmentName;";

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
                            Console.WriteLine("Отчёт пуст: нет данных по отделам.");
                            return;
                        }

                        Console.WriteLine("{0,-25} | {1,8} | {2,15}", "Отдел", "Кол-во", "Средняя ЗП");
                        Console.WriteLine(new string('-', 55));

                        while (await reader.ReadAsync())
                        {
                            string dept = reader.GetString(0);
                            int count = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                            string avg = reader.IsDBNull(2)
                                ? "N/A"
                                : reader.GetDecimal(2).ToString("F2", CultureInfo.InvariantCulture);

                            Console.WriteLine("{0,-25} | {1,8} | {2,15}", dept, count, avg);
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
