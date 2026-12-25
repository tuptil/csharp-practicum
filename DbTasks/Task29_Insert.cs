using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DbTasks
{
    public static class Task29_Insert
    {
        public static async Task RunAsync()
        {
            try
            {
                int id = await AddEmployee("Тестовый Сотрудник", 60000m, 1);
                Console.WriteLine("Добавлен сотрудник, EmployeeId = " + id);
                await SelectByIdAsync(id);
            }
            catch (SqlException ex)
            {
                DbConnectionFactory.PrintSqlException(ex);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Ошибка валидации: " + ex.Message);
            }

            Console.WriteLine();
            Console.WriteLine("Проверка обработки FK violation (DepartmentId = 999):");

            try
            {
                await AddEmployee("Некорректный Отдел", 50000m, 999);
            }
            catch (SqlException ex)
            {
                DbConnectionFactory.PrintSqlException(ex);
            }
        }

        public static async Task<int> AddEmployee(string name, decimal salary, int departmentId)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя не может быть пустым.", nameof(name));
            }
            if (salary <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(salary), "Зарплата должна быть > 0.");
            }
            if (departmentId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(departmentId), "DepartmentId должен быть > 0.");
            }

            string cs = DbConnectionFactory.GetConnectionString();
            const string insertSql = @"
                INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
                VALUES (@name, @salary, @hireDate, @deptId);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection conn = new SqlConnection(cs))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                {
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;

                    SqlParameter salaryParam = cmd.Parameters.Add("@salary", SqlDbType.Decimal);
                    salaryParam.Precision = 10;
                    salaryParam.Scale = 2;
                    salaryParam.Value = salary;

                    cmd.Parameters.Add("@hireDate", SqlDbType.Date).Value = DateTime.Today;
                    cmd.Parameters.Add("@deptId", SqlDbType.Int).Value = departmentId;

                    object result = await cmd.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
            }
        }

        private static async Task SelectByIdAsync(int employeeId)
        {
            string cs = DbConnectionFactory.GetConnectionString();
            const string sql = @"
                SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId
                FROM Employees
                WHERE EmployeeId = @id";

            using (SqlConnection conn = new SqlConnection(cs))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = employeeId;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (!await reader.ReadAsync())
                        {
                            Console.WriteLine("Сотрудник с id=" + employeeId + " не найден.");
                            return;
                        }

                        Console.WriteLine("Подтверждение SELECT:");
                        Console.WriteLine("  EmployeeId:   " + reader.GetInt32(0));
                        Console.WriteLine("  EmployeeName: " + reader.GetString(1));
                        Console.WriteLine("  Salary:       " + reader.GetDecimal(2).ToString("F2"));
                        Console.WriteLine("  HireDate:     " + reader.GetDateTime(3).ToString("dd.MM.yyyy"));
                        Console.WriteLine("  DepartmentId: " + reader.GetInt32(4));
                    }
                }
            }
        }
    }
}
