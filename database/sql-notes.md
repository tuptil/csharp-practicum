# SQL notes

> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.
> Все запросы выполнялись в SSMS, сервер `.\SQLEXPRESS`.

---

## Task 01 — Создание базы и таблиц

### SQL

```sql
-- Проверка таблиц
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Проверка внешних ключей
SELECT fk.name AS FK_Name,
       tp.name AS ParentTable,
       tr.name AS ReferencedTable
FROM sys.foreign_keys fk
JOIN sys.tables tp ON fk.parent_object_id = tp.object_id
JOIN sys.tables tr ON fk.referenced_object_id = tr.object_id
ORDER BY fk.name;
```

### Результат

Таблицы: `Departments`, `EmployeeProjects`, `Employees`, `Projects`.
Внешние ключи: `FK_EP_Employees`, `FK_EP_Projects`, `FK_Employees_Departments`, `FK_Employees_Manager`.

### Вывод

База и таблицы созданы скриптом `init.sql`, все 4 таблицы и 4 внешних ключа на месте, включая self-reference `Employees.ManagerId → Employees.EmployeeId`.

---

## Task 02 — INSERT: заполнение данными

### SQL

```sql
SELECT 'Departments' AS TableName, COUNT(*) AS RowCount FROM Departments
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Projects', COUNT(*) FROM Projects
UNION ALL SELECT 'EmployeeProjects', COUNT(*) FROM EmployeeProjects;
```

### Результат

| TableName | RowCount |
|---|---|
| Departments | 4 |
| Employees | 10 |
| Projects | 5 |
| EmployeeProjects | 14 |

### Вывод

Данные залиты скриптом `init.sql` с множественными `INSERT ... VALUES`. Количество строк соответствует ожиданиям.

---

## Task 03 — SELECT + WHERE: базовые выборки

### SQL

```sql
-- 1. Salary > 50000
SELECT EmployeeId, EmployeeName, Salary FROM Employees
WHERE Salary > 50000 ORDER BY Salary DESC;

-- 2. HireDate в 2023
SELECT EmployeeId, EmployeeName, HireDate FROM Employees
WHERE YEAR(HireDate) = 2023 ORDER BY HireDate;

-- 3. Имя на «А»
SELECT EmployeeId, EmployeeName FROM Employees
WHERE EmployeeName LIKE N'А%' ORDER BY EmployeeName;

-- 4. DepartmentId = 2
SELECT EmployeeId, EmployeeName, DepartmentId FROM Employees
WHERE DepartmentId = 2 ORDER BY EmployeeName;

-- 5. Salary BETWEEN 40000 AND 60000
SELECT EmployeeId, EmployeeName, Salary FROM Employees
WHERE Salary BETWEEN 40000 AND 60000 ORDER BY Salary;
```

### Результат

1. 7 строк: Алексей Лебедев (90000), Пётр Сидоров (72000), Анна Иванова (65000), Ольга Смирнова (61000), Дмитрий Орлов (58000), Мария Кузнецова (55000), Елена Волкова (52000).
2. 2 строки: Иван Петров (2023-02-10), Елена Волкова (2023-06-01).
3. 2 строки: Алексей Лебедев, Анна Иванова.
4. 3 строки: Дмитрий Орлов, Елена Волкова, Ольга Смирнова.
5. 6 строк: Дмитрий (58000), Мария (55000), Елена (52000), Иван (48000), Сергей (45000), Наталья (43000).

### Вывод

`LIKE N'А%'` с кириллической «А» и префиксом `N` корректно находит русские имена. `BETWEEN` включителен с обеих сторон.

---

## Task 04 — ORDER BY + TOP

### SQL

```sql
SELECT TOP (3) EmployeeName, Salary FROM Employees
ORDER BY Salary DESC;

SELECT TOP (5) EmployeeName, HireDate FROM Employees
ORDER BY HireDate ASC;

SELECT EmployeeName, DepartmentId, Salary FROM Employees
ORDER BY DepartmentId ASC, Salary DESC;
```

### Результат

1. Алексей Лебедев (90000), Пётр Сидоров (72000), Анна Иванова (65000).
2. Алексей Лебедев (2018-05-25), Пётр Сидоров (2019-07-01), Анна Иванова (2020-03-15), Ольга Смирнова (2020-09-05), Сергей Морозов (2021-12-12).
3. Строки сгруппированы по DepartmentId, внутри — по убыванию зарплаты.

### Вывод

`TOP (n)` без `ORDER BY` не гарантирует порядок, поэтому всегда указываем сортировку.

---

## Task 05 — Агрегация

### SQL

```sql
SELECT COUNT(*) AS TotalEmployees,
       SUM(Salary) AS SumSalary,
       ROUND(AVG(Salary), 2) AS AvgSalary,
       MIN(Salary) AS MinSalary,
       MAX(Salary) AS MaxSalary,
       SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END) AS Above50k
FROM Employees;
```

### Результат

| TotalEmployees | SumSalary | AvgSalary | MinSalary | MaxSalary | Above50k |
|---|---|---|---|---|---|
| 10 | 589000.00 | 58900.00 | 43000.00 | 90000.00 | 7 |

### Вывод

`AVG` для `DECIMAL` возвращает точное значение, `ROUND(..., 2)` фиксирует два знака. Подсчёт с условием удобно делать через `SUM(CASE ...)`.

---

## Task 06 — GROUP BY: статистика по отделам

### SQL

```sql
SELECT DepartmentId,
       COUNT(*) AS EmpCount,
       ROUND(AVG(Salary), 2) AS AvgSalary,
       SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AvgSalary DESC;
```

### Результат

| DepartmentId | EmpCount | AvgSalary | TotalSalary |
|---|---|---|---|
| 4 | 1 | 90000.00 | 90000.00 |
| 1 | 4 | 60000.00 | 240000.00 |
| 2 | 3 | 57000.00 | 171000.00 |
| 3 | 2 | 44000.00 | 88000.00 |

### Вывод

`GROUP BY` сжимает строки в одну на отдел. Сортировка по агрегату (`AVG`) допустима, т.к. он в `SELECT`.

---

## Task 07 — GROUP BY + HAVING

### SQL

```sql
SELECT DepartmentId, COUNT(*) AS EmpCount
FROM Employees
GROUP BY DepartmentId
HAVING COUNT(*) > 2;

SELECT DepartmentId, ROUND(AVG(Salary), 2) AS AvgSalary
FROM Employees
GROUP BY DepartmentId
HAVING AVG(Salary) > 55000;

SELECT DepartmentId, SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
HAVING SUM(Salary) > 150000;
```

### Результат

1. Отделы 1, 2.
2. Отделы 1, 2, 4.
3. Отделы 1, 2.

### Вывод

`HAVING` фильтрует уже сгруппированные данные, `WHERE` — строки до группировки.

---

## Task 08 — INNER JOIN: сотрудники и отделы

### SQL

```sql
SELECT e.EmployeeName, d.DepartmentName, e.Salary
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName, e.Salary DESC;
```

### Результат

10 строк, у каждого сотрудника есть название отдела.

### Вывод

`INNER JOIN` отбрасывает строки без пары; т.к. `DepartmentId NOT NULL`, все 10 сотрудников попали в результат.

---

## Task 09 — LEFT JOIN: сотрудники без проектов

### SQL

```sql
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
WHERE ep.EmployeeId IS NULL;
```

### Результат

| EmployeeId | EmployeeName |
|---|---|
| 9 | Наталья Соколова |

### Вывод

`LEFT JOIN` + `IS NULL` на ключе правой таблицы — классический способ найти «сирот». Наталья не назначена ни на один проект.

---

## Task 10 — Множественный JOIN

### SQL

```sql
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
JOIN Departments d ON e.DepartmentId = d.DepartmentId
JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
JOIN Projects p ON ep.ProjectId = p.ProjectId
ORDER BY d.DepartmentName, e.EmployeeName, p.ProjectName;
```

### Результат

14 строк (по числу назначений), все 4 атрибута заполнены.

### Вывод

Цепочка JOIN через промежуточную таблицу `EmployeeProjects` даёт полную картину назначений.

---

## Task 11 — Self-join: иерархия руководителей

### SQL

```sql
SELECT e.EmployeeName, m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON e.ManagerId = m.EmployeeId
ORDER BY e.EmployeeName;
```

### Результат

4 сотрудника с руководителем (Мария → Пётр, Иван → Анна, Дмитрий → Ольга, Наталья → Алексей), остальные — `NULL`.

### Вывод

Self-join требует алиасов для одной и той же таблицы. `LEFT JOIN` сохраняет сотрудников без руководителя.

---

## Task 12 — Подзапросы в WHERE

### SQL

```sql
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary > (SELECT AVG(Salary) FROM Employees)
ORDER BY Salary DESC;

SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary = (SELECT MAX(Salary) FROM Employees);
```

### Результат

1. Сотрудники с зарплатой выше 58900: Алексей, Пётр, Анна, Ольга (4 строки).
2. Алексей Лебедев (90000).

### Вывод

Скалярный подзапрос вычисляется один раз и подставляется в сравнение.

---

## Task 13 — Скалярные подзапросы в SELECT

### SQL

```sql
SELECT e.EmployeeName,
       e.Salary,
       e.DepartmentId,
       ROUND((SELECT AVG(e2.Salary)
              FROM Employees e2
              WHERE e2.DepartmentId = e.DepartmentId), 2) AS DeptAvg,
       ROUND(e.Salary - (SELECT AVG(e2.Salary)
                         FROM Employees e2
                         WHERE e2.DepartmentId = e.DepartmentId), 2) AS Diff
FROM Employees e
ORDER BY e.DepartmentId, e.EmployeeName;
```

### Результат

10 строк, для каждого сотрудника показана средняя по его отделу и отклонение.

### Вывод

Коррелированный скалярный подзапрос в `SELECT` выполняется для каждой строки — работает, но на больших таблицах дорого; оконные функции (задание 24) быстрее.

---

## Task 14 — EXISTS / NOT EXISTS

### SQL

```sql
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
WHERE EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId)
ORDER BY e.EmployeeName;

SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId)
ORDER BY e.EmployeeName;
```

### Результат

1. 9 сотрудников (все, кроме Натальи).
2. 1 строка: Наталья Соколова.

### Вывод

Результаты совпали с заданиями 8 и 9. `EXISTS` часто быстрее JOIN, т.к. останавливается на первой найденной строке.

---

## Task 15 — UNION / UNION ALL

### SQL

```sql
SELECT EmployeeId, EmployeeName FROM Employees WHERE Salary > 60000
UNION
SELECT EmployeeId, EmployeeName FROM Employees WHERE YEAR(HireDate) < 2022;

SELECT EmployeeId, EmployeeName FROM Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeId, EmployeeName FROM Employees WHERE YEAR(HireDate) < 2022;
```

### Результат

`UNION` — 6 строк, `UNION ALL` — 10 строк (дубликаты сохранены).

### Вывод

`UNION` выполняет дедупликацию (дороже), `UNION ALL` просто склеивает результаты.

---

## Task 16 — UPDATE

### SQL

```sql
SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE DepartmentId = 1;

UPDATE Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;

UPDATE Employees SET Salary = Salary + 5000 WHERE YEAR(HireDate) < 2022;

UPDATE Employees SET HireDate = '2023-03-01' WHERE EmployeeId = 4;

SELECT EmployeeId, EmployeeName, Salary, HireDate FROM Employees WHERE DepartmentId = 1;
```

### Результат

Зарплаты отдела 1 выросли на 10 %, затем сотрудники с `HireDate < 2022` получили +5000, у Ивана Петрова изменена дата найма.

### Вывод

`UPDATE` без `WHERE` меняет все строки — обязательно проверять `SELECT` до и после.

---

## Task 17 — DELETE

### SQL

```sql
DELETE FROM EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) FROM EmployeeProjects;

DECLARE @EmpId INT = 9;
DELETE FROM EmployeeProjects WHERE EmployeeId = @EmpId;
DELETE FROM Employees WHERE EmployeeId = @EmpId;
SELECT COUNT(*) FROM Employees;

SELECT * INTO EmployeeProjects_Backup FROM EmployeeProjects;
DELETE FROM EmployeeProjects_Backup;
SELECT COUNT(*) FROM EmployeeProjects_Backup;
```

### Результат

Строк с `Hours = 0` нет — удалено 0. Сотрудник 9 (Наталья) удалён вместе с назначениями. Тестовая копия очищена полностью.

### Вывод

Перед `DELETE` сотрудника нужно удалить его дочерние записи из-за FK. `DELETE` без `WHERE` очищает таблицу целиком.

---

## Task 18 — Транзакции

### SQL

```sql
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
SELECT Salary FROM Employees WHERE EmployeeId = 1;
ROLLBACK;
SELECT Salary FROM Employees WHERE EmployeeId = 1;

BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
COMMIT;
SELECT Salary FROM Employees WHERE EmployeeId = 1;
```

### Результат

После `ROLLBACK` зарплата вернулась к исходной, после `COMMIT` — осталась изменённой.

### Вывод

Транзакция гарантирует атомарность: либо все изменения применяются, либо ни одно.

---

## Task 19 — Представления (VIEW)

### SQL

```sql
CREATE VIEW vw_EmployeeDetails AS
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
JOIN Departments d ON e.DepartmentId = d.DepartmentId
JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
JOIN Projects p ON ep.ProjectId = p.ProjectId;
GO

SELECT * FROM vw_EmployeeDetails;
GO

DROP VIEW vw_EmployeeDetails;
```

### Результат

`SELECT * FROM vw_EmployeeDetails` возвращает 14 строк. `DROP VIEW` выполняется без ошибок.

### Вывод

VIEW — сохранённый запрос, удобно инкапсулировать сложные JOIN.

---

## Task 20 — Индексы

### SQL

```sql
SET STATISTICS IO ON;

SELECT * FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;

CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON Employees(Salary);

SELECT * FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;

SET STATISTICS IO OFF;
```

### Результат

До индексов: `Сканирований 1, логических операций чтения 2`.
После индексов: `Сканирований 1, логических операций чтения 2`.
На таблице из 10 строк разницы нет — оба запроса читают 2 страницы.

### Вывод

Индексы ускоряют выборки на больших таблицах; на малых данных выигрыш не проявляется.

---

## Task 21 — Хранимые процедуры

### SQL

```sql
CREATE PROCEDURE sp_GetEmployeesByDepartment @DeptId INT
AS
BEGIN
    SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE DepartmentId = @DeptId;
END
GO

EXEC sp_GetEmployeesByDepartment @DeptId = 1;
GO

CREATE PROCEDURE sp_GetAvgSalaryByDepartment
    @DeptId INT,
    @AvgSalary DECIMAL(10,2) OUTPUT
AS
BEGIN
    SELECT @AvgSalary = AVG(Salary) FROM Employees WHERE DepartmentId = @DeptId;
END
GO

DECLARE @avg DECIMAL(10,2);
EXEC sp_GetAvgSalaryByDepartment @DeptId = 1, @AvgSalary = @avg OUTPUT;
SELECT @avg AS AvgSalary;
```

### Результат

Первая процедура возвращает 4 сотрудников отдела 1. Вторая через `OUTPUT` возвращает среднюю зарплату отдела 1 — 60000.00.

### Вывод

Процедуры инкапсулируют логику; `OUTPUT`-параметр позволяет вернуть скалярное значение.

---

## Task 22 — Функции

### SQL

```sql
CREATE FUNCTION fn_GetAnnualSalary (@MonthlySalary DECIMAL(10,2))
RETURNS DECIMAL(12,2)
AS BEGIN RETURN @MonthlySalary * 12; END
GO

CREATE FUNCTION fn_GetEmployeesBySalaryRange (@Min DECIMAL(10,2), @Max DECIMAL(10,2))
RETURNS TABLE
AS RETURN (
    SELECT EmployeeId, EmployeeName, Salary FROM Employees
    WHERE Salary BETWEEN @Min AND @Max
);
GO

SELECT EmployeeName, Salary, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary FROM Employees;

SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(40000, 60000);
```

### Результат

Скалярная функция возвращает годовую зарплату в `SELECT`. Табличная — используется в `FROM` и возвращает 6 сотрудников в диапазоне.

### Вывод

Скалярные функции вызываются в `SELECT`, табличные — в `FROM`/`JOIN`.

---

## Task 23 — Оконные функции: ROW_NUMBER, RANK, DENSE_RANK

### SQL

```sql
SELECT EmployeeName,
       DepartmentId,
       Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNum,
       RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptRank,
       DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptDenseRank
FROM Employees
ORDER BY DepartmentId, Salary DESC;
```

### Результат

Вернулось 10 строк. `ROW_NUMBER` — уникальный номер по всей таблице. `RANK` и `DENSE_RANK` внутри отделов совпадают, так как в пределах одного отдела нет равных зарплат.

### Вывод

`ROW_NUMBER` всегда уникален; `RANK`/`DENSE_RANK` обрабатывают равные значения по-разному.

---

## Task 24 — Оконные агрегаты

### SQL

```sql
SELECT EmployeeName,
       DepartmentId,
       Salary,
       SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptTotal,
       AVG(Salary) OVER (PARTITION BY DepartmentId) AS DeptAvg,
       Salary - AVG(Salary) OVER (PARTITION BY DepartmentId) AS Diff
FROM Employees
ORDER BY DepartmentId, EmployeeName;
```

### Результат

10 строк, для каждого сотрудника — суммарная и средняя зарплата по отделу, отклонение. Совпадает с `GROUP BY` из задания 6.

### Вывод

Оконные агрегаты не сворачивают строки, в отличие от `GROUP BY`.

---

## Task 25 — CTE

### SQL

```sql
WITH AvgSalary AS (
    SELECT AVG(Salary) AS AvgSal FROM Employees
)
SELECT e.EmployeeId, e.EmployeeName, e.Salary
FROM Employees e
CROSS JOIN AvgSalary a
WHERE e.Salary > a.AvgSal
ORDER BY e.Salary DESC;

WITH DeptAvg AS (
    SELECT DepartmentId, AVG(Salary) AS AvgSal
    FROM Employees
    GROUP BY DepartmentId
)
SELECT TOP (3) DepartmentId, ROUND(AvgSal, 2) AS AvgSal
FROM DeptAvg
ORDER BY AvgSal DESC;
```

### Результат

Первый CTE возвращает 4 сотрудников (как и задание 12). Второй — топ-3 отдела по средней зарплате: 4, 1, 2.

### Вывод

CTE (`WITH`) читается лучше вложенных подзапросов и позволяет переиспользовать результат.

---

## Task 26 — CASE

### SQL

```sql
SELECT EmployeeName,
       Salary,
       CASE
           WHEN Salary > 60000 THEN 'High'
           WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
           ELSE 'Low'
       END AS SalaryLevel,
       HireDate,
       CASE
           WHEN YEAR(HireDate) < 2020 THEN 'Senior'
           WHEN YEAR(HireDate) BETWEEN 2020 AND 2022 THEN 'Mid'
           ELSE 'Junior'
       END AS Tenure
FROM Employees
ORDER BY Salary DESC;
```

### Результат

10 строк, все категории назначены корректно, `NULL` нет.

### Вывод

`CASE` — условная логика в `SELECT`, порядок `WHEN` важен.

---

## Task 28 — C# + SQL: подключение и SELECT

### SQL
```sql
SELECT EmployeeName, Salary
FROM Employees
ORDER BY EmployeeId;
```

### Код C#
Файл: `DbTasks/Task28_Select.cs`

- Пакет `Microsoft.Data.SqlClient`.
- Строка подключения из переменной окружения `PRACTICE_DB_CONNECTION`.
- Асинхронное открытие: `OpenAsync`.
- Чтение через `SqlDataReader`.
- Обработка `SqlException`.

### Результат
```text
Сотрудник                 |     Зарплата
------------------------------------------
Анна Иванова              |     65000,00
Пётр Сидоров              |     72000,00
Мария Кузнецова           |     55000,00
Иван Петров               |     48000,00
Ольга Смирнова            |     61000,00
Дмитрий Орлов             |     58000,00
Елена Волкова             |     52000,00
Сергей Морозов            |     45000,00
Наталья Соколова          |     43000,00
Алексей Лебедев           |     90000,00
```

### Вывод
Подключение к SQL Server через Microsoft.Data.SqlClient, асинхронное чтение, строка подключения через переменную окружения, обработка SqlException.

---

## Task 29 — C# + SQL: параметризованный INSERT

### SQL
```sql
INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
VALUES (@name, @salary, @hireDate, @deptId);
SELECT CAST(SCOPE_IDENTITY() AS INT);
```

### Код C#
Файл: `DbTasks/Task29_Insert.cs`

- Метод `AddEmployee(string name, decimal salary, int departmentId)`.
- Параметры через `SqlParameter`, без конкатенации.
- Подтверждающий `SELECT` после вставки.
- Проверка FK violation при `DepartmentId = 999`.

### Результат
```text
Добавлен сотрудник, EmployeeId = 11
Подтверждение SELECT:
  EmployeeId:   11
  EmployeeName: Тестовый Сотрудник
  Salary:       60000,00
  HireDate:     25.12.2026
  DepartmentId: 1

Проверка обработки FK violation (DepartmentId = 999):
Ошибка SQL Server:
  Number: 547
  Message: Конфликт инструкции INSERT с ограничением FOREIGN KEY "FK_Employees_Departments". Конфликт произошел в базе данных "PracticeDB", таблица "dbo.Departments", column 'DepartmentId'.
```

### Вывод
Параметризованные запросы защищают от SQL-инъекций. Нарушение внешнего ключа ловится как SqlException с номером 547, приложение не падает.

---

## Task 30 — C# + SQL: мини-отчёт по отделам

### SQL
```sql
SELECT d.DepartmentName,
       COUNT(e.EmployeeId) AS EmpCount,
       AVG(e.Salary) AS AvgSalary
FROM Departments d
LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
GROUP BY d.DepartmentName
ORDER BY d.DepartmentName;
```

### Код C#
Файл: `DbTasks/Task30_Report.cs`

- Запрос через `ExecuteReaderAsync`.
- Табличный вывод с выравниванием.
- `NULL` обрабатывается как `0` и `N/A`.
- Пустой результат обрабатывается.

### Результат
```text
Отдел                     |   Кол-во |     Средняя ЗП
-------------------------------------------------------
Аналитика                 |        3 |          57000,00
Менеджмент                |        1 |          90000,00
Разработка                |        4 |          60000,00
Тестирование              |        2 |          44000,00
```

### Вывод
Агрегатные отчёты из C# с LEFT JOIN и GROUP BY, обработка NULL и пустых выборок, форматирование вывода.