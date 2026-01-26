using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using HOLOD_PP.Models;
using System.Security.Cryptography;
using System.Text;

namespace HOLOD_PP.Database
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Server=SAHAR\SQLSERVER;Database=HRDatabase;Integrated Security=true;";

        public static void InitializeDatabase()
        {
            try
            {
                // Сначала пытаемся подключиться к базе данных
                using (var connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        // Проверяем, какая база данных используется
                        System.Diagnostics.Debug.WriteLine($"Подключение к базе данных: {connection.Database}");
                        System.Diagnostics.Debug.WriteLine($"Сервер: {connection.DataSource}");
                    }
                    catch (SqlException ex)
                    {
                        // Если база данных не существует, пытаемся создать её
                        if (ex.Number == 4060) // База данных не существует
                        {
                            System.Diagnostics.Debug.WriteLine("База данных не существует, создаем...");
                            CreateDatabaseIfNotExists();
                            connection.Open();
                            System.Diagnostics.Debug.WriteLine($"База данных создана и подключение установлено: {connection.Database}");
                        }
                        else
                        {
                            throw new Exception($"Не удалось подключиться к базе данных. Убедитесь, что SQL Server запущен. Ошибка: {ex.Message}");
                        }
                    }

                    // Создание таблицы пользователей (без внешних ключей)
                    var createUsersTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Users] (
                                [Id] INT IDENTITY(1,1) PRIMARY KEY,
                                [Login] NVARCHAR(100) UNIQUE NOT NULL,
                                [Password] NVARCHAR(MAX) NOT NULL,
                                [Role] NVARCHAR(50) NOT NULL,
                                [EmployeeId] INT NULL,
                                [DepartmentId] INT NULL
                            )
                        END";

                    // Создание таблицы сотрудников (сначала создаем её, так как другие таблицы ссылаются на неё)
                    var createEmployeesTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employees]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Employees] (
                                [Id] INT IDENTITY(1,1) PRIMARY KEY,
                                [LastName] NVARCHAR(100) NOT NULL,
                                [FirstName] NVARCHAR(100) NOT NULL,
                                [MiddleName] NVARCHAR(100) NULL,
                                [Position] NVARCHAR(200) NULL,
                                [Department] NVARCHAR(200) NULL,
                                [Salary] DECIMAL(18,2) NULL,
                                [PassportSeries] NVARCHAR(10) NULL,
                                [PassportNumber] NVARCHAR(20) NULL,
                                [PassportIssueDate] DATE NULL,
                                [PassportIssuedBy] NVARCHAR(500) NULL,
                                [INN] NVARCHAR(20) NULL,
                                [SNILS] NVARCHAR(20) NULL,
                                [Phone] NVARCHAR(50) NULL,
                                [Email] NVARCHAR(200) NULL,
                                [Address] NVARCHAR(500) NULL,
                                [Education] NVARCHAR(200) NULL,
                                [MaritalStatus] NVARCHAR(50) NULL,
                                [BirthDate] DATE NULL,
                                [HireDate] DATE NULL,
                                [Status] NVARCHAR(50) DEFAULT 'Работает',
                                [ManagerId] INT NULL
                            )
                        END";

                    // Создание таблицы кадровых приказов
                    var createOrdersTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Orders] (
                                [Id] INT IDENTITY(1,1) PRIMARY KEY,
                                [OrderNumber] NVARCHAR(50) UNIQUE NOT NULL,
                                [OrderDate] DATE NOT NULL,
                                [OrderType] NVARCHAR(50) NOT NULL,
                                [EmployeeId] INT NOT NULL,
                                [Content] NVARCHAR(MAX) NULL,
                                [EffectiveDate] DATE NULL,
                                [CreatedBy] NVARCHAR(100) NULL,
                                CONSTRAINT FK_Orders_Employees FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id]) ON DELETE NO ACTION
                            )
                        END";

                    // Создание таблицы учета рабочего времени
                    var createWorkTimeTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[WorkTimeRecords]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[WorkTimeRecords] (
                                [Id] INT IDENTITY(1,1) PRIMARY KEY,
                                [EmployeeId] INT NOT NULL,
                                [Date] DATE NOT NULL,
                                [AttendanceStatus] NVARCHAR(50) NULL,
                                [HoursWorked] INT NULL,
                                [OvertimeHours] INT NULL,
                                [Notes] NVARCHAR(MAX) NULL,
                                CONSTRAINT FK_WorkTimeRecords_Employees FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id]) ON DELETE NO ACTION,
                                CONSTRAINT UQ_WorkTimeRecords UNIQUE([EmployeeId], [Date])
                            )
                        END";

                    // Создание таблицы отпусков
                    var createVacationsTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vacations]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Vacations] (
                                [Id] INT IDENTITY(1,1) PRIMARY KEY,
                                [EmployeeId] INT NOT NULL,
                                [StartDate] DATE NOT NULL,
                                [EndDate] DATE NOT NULL,
                                [DaysCount] INT NOT NULL,
                                [VacationType] NVARCHAR(50) NULL,
                                [Status] NVARCHAR(50) DEFAULT 'Запланирован',
                                [Notes] NVARCHAR(MAX) NULL,
                                CONSTRAINT FK_Vacations_Employees FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id]) ON DELETE NO ACTION
                            )
                        END";

                    // Создаем таблицы в правильном порядке (с обработкой ошибок)
                    try
                    {
                        ExecuteNonQuery(connection, createUsersTable);
                        ExecuteNonQuery(connection, createEmployeesTable);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Ошибка создания основных таблиц: {ex.Message}", ex);
                    }

                    // Создаем таблицы с внешними ключами (они создадутся даже если Employees пуста)
                    try
                    {
                        ExecuteNonQuery(connection, createOrdersTable);
                    }
                    catch (Exception ex)
                    {
                        // Логируем ошибку, но продолжаем
                        System.Diagnostics.Debug.WriteLine($"Предупреждение при создании таблицы Orders: {ex.Message}");
                        // Пробуем создать без внешнего ключа сначала
                        var createOrdersTableNoFK = createOrdersTable.Replace(
                            "FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id]) ON DELETE NO ACTION",
                            "-- FOREIGN KEY будет добавлен позже");
                        try
                        {
                            ExecuteNonQuery(connection, createOrdersTableNoFK);
                        }
                        catch
                        {
                            // Игнорируем
                        }
                    }

                    try
                    {
                        ExecuteNonQuery(connection, createWorkTimeTable);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Предупреждение при создании таблицы WorkTimeRecords: {ex.Message}");
                        // Пробуем создать без внешнего ключа
                        var createWorkTimeNoFK = createWorkTimeTable.Replace(
                            "FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id]) ON DELETE NO ACTION,",
                            "-- FOREIGN KEY будет добавлен позже,");
                        try
                        {
                            ExecuteNonQuery(connection, createWorkTimeNoFK);
                        }
                        catch
                        {
                            // Игнорируем
                        }
                    }

                    try
                    {
                        ExecuteNonQuery(connection, createVacationsTable);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Предупреждение при создании таблицы Vacations: {ex.Message}");
                        // Пробуем создать без внешнего ключа
                        var createVacationsNoFK = createVacationsTable.Replace(
                            "FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id]) ON DELETE NO ACTION",
                            "-- FOREIGN KEY будет добавлен позже");
                        try
                        {
                            ExecuteNonQuery(connection, createVacationsNoFK);
                        }
                        catch
                        {
                            // Игнорируем
                        }
                    }

                    // Создание индексов для производительности (с обработкой ошибок)
                    try
                    {
                        ExecuteNonQueryIfNotExists(connection, 
                            "CREATE INDEX idx_employees_department ON [dbo].[Employees]([Department])",
                            "SELECT COUNT(*) FROM sys.indexes WHERE name = 'idx_employees_department' AND object_id = OBJECT_ID('[dbo].[Employees]')");
                        ExecuteNonQueryIfNotExists(connection, 
                            "CREATE INDEX idx_orders_employee ON [dbo].[Orders]([EmployeeId])",
                            "SELECT COUNT(*) FROM sys.indexes WHERE name = 'idx_orders_employee' AND object_id = OBJECT_ID('[dbo].[Orders]')");
                        ExecuteNonQueryIfNotExists(connection, 
                            "CREATE INDEX idx_worktime_employee ON [dbo].[WorkTimeRecords]([EmployeeId])",
                            "SELECT COUNT(*) FROM sys.indexes WHERE name = 'idx_worktime_employee' AND object_id = OBJECT_ID('[dbo].[WorkTimeRecords]')");
                        ExecuteNonQueryIfNotExists(connection, 
                            "CREATE INDEX idx_vacations_employee ON [dbo].[Vacations]([EmployeeId])",
                            "SELECT COUNT(*) FROM sys.indexes WHERE name = 'idx_vacations_employee' AND object_id = OBJECT_ID('[dbo].[Vacations]')");
                    }
                    catch
                    {
                        // Индексы не критичны, продолжаем работу
                    }

                    // Создание администратора по умолчанию
                    try
                    {
                        CreateDefaultAdmin(connection);
                    }
                    catch (Exception ex)
                    {
                        // Логируем, но не прерываем инициализацию
                        System.Diagnostics.Debug.WriteLine($"Ошибка создания администратора по умолчанию: {ex.Message}");
                    }

                    // Проверяем, что таблицы созданы
                    var tablesCheck = @"
                        SELECT COUNT(*) FROM sys.tables 
                        WHERE name IN ('Users', 'Employees', 'Orders', 'WorkTimeRecords', 'Vacations')";
                    using (var cmd = new SqlCommand(tablesCheck, connection))
                    {
                        var tablesCount = Convert.ToInt32(cmd.ExecuteScalar());
                        if (tablesCount < 5)
                        {
                            System.Diagnostics.Debug.WriteLine($"Предупреждение: Создано только {tablesCount} из 5 необходимых таблиц");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка инициализации базы данных: {ex.Message}\n\nУбедитесь, что:\n1. SQL Server запущен\n2. База данных HOLOD существует или может быть создана\n3. У вас есть права на создание баз данных", ex);
            }
        }

        private static void CreateDatabaseIfNotExists()
        {
            // Получаем строку подключения к серверу без указания базы данных
            var serverConnectionString = connectionString;
            var dbNameIndex = serverConnectionString.IndexOf("Initial Catalog=", StringComparison.OrdinalIgnoreCase);
            if (dbNameIndex > 0)
            {
                var before = serverConnectionString.Substring(0, dbNameIndex);
                var after = serverConnectionString.Substring(dbNameIndex);
                var nextSemi = after.IndexOf(';');
                if (nextSemi > 0)
                {
                    serverConnectionString = before + after.Substring(nextSemi + 1);
                }
                else
                {
                    serverConnectionString = before;
                }
            }

            var dbName = "HOLOD";
            var dbNameIndex2 = connectionString.IndexOf("Initial Catalog=", StringComparison.OrdinalIgnoreCase);
            if (dbNameIndex2 > 0)
            {
                var dbPart = connectionString.Substring(dbNameIndex2 + 16);
                var semiIndex = dbPart.IndexOf(';');
                if (semiIndex > 0)
                {
                    dbName = dbPart.Substring(0, semiIndex).Trim();
                }
                else
                {
                    dbName = dbPart.Trim();
                }
            }

            // Подключаемся к master для создания базы данных
            using (var masterConnection = new SqlConnection(serverConnectionString))
            {
                masterConnection.Open();
                var createDbQuery = $"IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{dbName}') CREATE DATABASE [{dbName}]";
                using (var cmd = new SqlCommand(createDbQuery, masterConnection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void ExecuteNonQueryIfNotExists(SqlConnection connection, string createSql, string checkSql)
        {
            try
            {
                using (var checkCmd = new SqlCommand(checkSql, connection))
                {
                    var exists = checkCmd.ExecuteScalar();
                    int count = 0;
                    if (exists != null && exists != DBNull.Value)
                    {
                        int.TryParse(exists.ToString(), out count);
                    }
                    if (count == 0)
                    {
                        ExecuteNonQuery(connection, createSql);
                    }
                }
            }
            catch
            {
                // Если не удалось проверить, пробуем создать (если уже существует - будет ошибка, но мы её игнорируем)
                try
                {
                    ExecuteNonQuery(connection, createSql);
                }
                catch
                {
                    // Игнорируем ошибку если индекс уже существует
                }
            }
        }

        private static void CreateDefaultAdmin(SqlConnection connection)
        {
            var checkAdmin = "SELECT COUNT(*) FROM [dbo].[Users] WHERE [Login] = 'admin'";
            using (var command = new SqlCommand(checkAdmin, connection))
            {
                var count = Convert.ToInt32(command.ExecuteScalar());
                if (count == 0)
                {
                    var adminPassword = HashPassword("admin");
                    var insertAdmin = "INSERT INTO [dbo].[Users] ([Login], [Password], [Role]) VALUES ('admin', @password, 'Администратор')";
                    using (var cmd = new SqlCommand(insertAdmin, connection))
                    {
                        cmd.Parameters.AddWithValue("@password", adminPassword);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public static User AuthenticateUser(string login, string password)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var hashedPassword = HashPassword(password);
                var query = "SELECT [Id], [Login], [Password], [Role], [EmployeeId], [DepartmentId] FROM [dbo].[Users] WHERE [Login] = @login AND [Password] = @password";
                
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", hashedPassword);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = reader.GetInt32(0),
                                Login = reader.GetString(1),
                                Password = reader.GetString(2),
                                Role = reader.GetString(3),
                                EmployeeId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                                DepartmentId = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                            };
                        }
                    }
                }
            }
            return null;
        }

        // CRUD операции для сотрудников
        public static List<Employee> GetEmployees(string department = null, int? managerId = null)
        {
            var employees = new List<Employee>();
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM [dbo].[Employees] WHERE 1=1";
                if (!string.IsNullOrEmpty(department))
                    query += " AND [Department] = @department";
                if (managerId.HasValue)
                    query += " AND [ManagerId] = @managerId";
                query += " ORDER BY [LastName], [FirstName]";

                using (var command = new SqlCommand(query, connection))
                {
                    if (!string.IsNullOrEmpty(department))
                        command.Parameters.AddWithValue("@department", department);
                    if (managerId.HasValue)
                        command.Parameters.AddWithValue("@managerId", managerId.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            employees.Add(ReaderToEmployee(reader));
                        }
                    }
                }
            }
            return employees;
        }

        public static Employee GetEmployee(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM [dbo].[Employees] WHERE [Id] = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return ReaderToEmployee(reader);
                    }
                }
            }
            return null;
        }

        public static int AddEmployee(Employee employee)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = @"INSERT INTO [dbo].[Employees] ([LastName], [FirstName], [MiddleName], [Position], [Department], [Salary], 
                    [PassportSeries], [PassportNumber], [PassportIssueDate], [PassportIssuedBy], [INN], [SNILS], 
                    [Phone], [Email], [Address], [Education], [MaritalStatus], [BirthDate], [HireDate], [Status], [ManagerId])
                    VALUES (@lastName, @firstName, @middleName, @position, @department, @salary,
                    @passportSeries, @passportNumber, @passportIssueDate, @passportIssuedBy, @inn, @snils,
                    @phone, @email, @address, @education, @maritalStatus, @birthDate, @hireDate, @status, @managerId);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var command = new SqlCommand(query, connection))
                {
                    AddEmployeeParameters(command, employee);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public static void UpdateEmployee(Employee employee)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = @"UPDATE [dbo].[Employees] SET [LastName]=@lastName, [FirstName]=@firstName, [MiddleName]=@middleName,
                    [Position]=@position, [Department]=@department, [Salary]=@salary, [PassportSeries]=@passportSeries,
                    [PassportNumber]=@passportNumber, [PassportIssueDate]=@passportIssueDate, [PassportIssuedBy]=@passportIssuedBy,
                    [INN]=@inn, [SNILS]=@snils, [Phone]=@phone, [Email]=@email, [Address]=@address, [Education]=@education,
                    [MaritalStatus]=@maritalStatus, [BirthDate]=@birthDate, [HireDate]=@hireDate, [Status]=@status, [ManagerId]=@managerId
                    WHERE [Id]=@id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", employee.Id);
                    AddEmployeeParameters(command, employee);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteEmployee(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                // Проверяем наличие связанных записей
                var checkOrders = "SELECT COUNT(*) FROM [dbo].[Orders] WHERE [EmployeeId] = @id";
                var checkWorkTime = "SELECT COUNT(*) FROM [dbo].[WorkTimeRecords] WHERE [EmployeeId] = @id";
                var checkVacations = "SELECT COUNT(*) FROM [dbo].[Vacations] WHERE [EmployeeId] = @id";
                var checkUsers = "SELECT COUNT(*) FROM [dbo].[Users] WHERE [EmployeeId] = @id";
                
                int ordersCount = 0, workTimeCount = 0, vacationsCount = 0, usersCount = 0;
                
                using (var cmd = new SqlCommand(checkOrders, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    ordersCount = Convert.ToInt32(cmd.ExecuteScalar());
                }
                
                using (var cmd = new SqlCommand(checkWorkTime, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    workTimeCount = Convert.ToInt32(cmd.ExecuteScalar());
                }
                
                using (var cmd = new SqlCommand(checkVacations, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    vacationsCount = Convert.ToInt32(cmd.ExecuteScalar());
                }
                
                using (var cmd = new SqlCommand(checkUsers, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    usersCount = Convert.ToInt32(cmd.ExecuteScalar());
                }
                
                if (ordersCount > 0 || workTimeCount > 0 || vacationsCount > 0 || usersCount > 0)
                {
                    var message = "Невозможно удалить сотрудника, так как существуют связанные записи:\n";
                    if (ordersCount > 0) message += $"- Приказы: {ordersCount}\n";
                    if (workTimeCount > 0) message += $"- Записи рабочего времени: {workTimeCount}\n";
                    if (vacationsCount > 0) message += $"- Отпуска: {vacationsCount}\n";
                    if (usersCount > 0) message += $"- Пользователи: {usersCount}\n";
                    message += "\nСначала удалите все связанные записи.";
                    throw new Exception(message);
                }
                
                var query = "DELETE FROM [dbo].[Employees] WHERE [Id] = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void AddEmployeeParameters(SqlCommand command, Employee employee)
        {
            command.Parameters.AddWithValue("@lastName", employee.LastName ?? "");
            command.Parameters.AddWithValue("@firstName", employee.FirstName ?? "");
            command.Parameters.AddWithValue("@middleName", (object)employee.MiddleName ?? DBNull.Value);
            command.Parameters.AddWithValue("@position", (object)employee.Position ?? DBNull.Value);
            command.Parameters.AddWithValue("@department", (object)employee.Department ?? DBNull.Value);
            command.Parameters.AddWithValue("@salary", employee.Salary);
            command.Parameters.AddWithValue("@passportSeries", (object)employee.PassportSeries ?? DBNull.Value);
            command.Parameters.AddWithValue("@passportNumber", (object)employee.PassportNumber ?? DBNull.Value);
            command.Parameters.AddWithValue("@passportIssueDate", employee.PassportIssueDate.HasValue ? (object)employee.PassportIssueDate.Value : DBNull.Value);
            command.Parameters.AddWithValue("@passportIssuedBy", (object)employee.PassportIssuedBy ?? DBNull.Value);
            command.Parameters.AddWithValue("@inn", (object)employee.INN ?? DBNull.Value);
            command.Parameters.AddWithValue("@snils", (object)employee.SNILS ?? DBNull.Value);
            command.Parameters.AddWithValue("@phone", (object)employee.Phone ?? DBNull.Value);
            command.Parameters.AddWithValue("@email", (object)employee.Email ?? DBNull.Value);
            command.Parameters.AddWithValue("@address", (object)employee.Address ?? DBNull.Value);
            command.Parameters.AddWithValue("@education", (object)employee.Education ?? DBNull.Value);
            command.Parameters.AddWithValue("@maritalStatus", (object)employee.MaritalStatus ?? DBNull.Value);
            command.Parameters.AddWithValue("@birthDate", employee.BirthDate.HasValue ? (object)employee.BirthDate.Value : DBNull.Value);
            command.Parameters.AddWithValue("@hireDate", employee.HireDate.HasValue ? (object)employee.HireDate.Value : DBNull.Value);
            command.Parameters.AddWithValue("@status", employee.Status ?? "Работает");
            command.Parameters.AddWithValue("@managerId", (object)employee.ManagerId ?? DBNull.Value);
        }

        private static Employee ReaderToEmployee(SqlDataReader reader)
        {
            return new Employee
            {
                Id = reader.GetInt32(0),
                LastName = reader.GetString(1),
                FirstName = reader.GetString(2),
                MiddleName = reader.IsDBNull(3) ? null : reader.GetString(3),
                Position = reader.IsDBNull(4) ? null : reader.GetString(4),
                Department = reader.IsDBNull(5) ? null : reader.GetString(5),
                Salary = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6),
                PassportSeries = reader.IsDBNull(7) ? null : reader.GetString(7),
                PassportNumber = reader.IsDBNull(8) ? null : reader.GetString(8),
                PassportIssueDate = reader.IsDBNull(9) ? (DateTime?)null : reader.GetDateTime(9),
                PassportIssuedBy = reader.IsDBNull(10) ? null : reader.GetString(10),
                INN = reader.IsDBNull(11) ? null : reader.GetString(11),
                SNILS = reader.IsDBNull(12) ? null : reader.GetString(12),
                Phone = reader.IsDBNull(13) ? null : reader.GetString(13),
                Email = reader.IsDBNull(14) ? null : reader.GetString(14),
                Address = reader.IsDBNull(15) ? null : reader.GetString(15),
                Education = reader.IsDBNull(16) ? null : reader.GetString(16),
                MaritalStatus = reader.IsDBNull(17) ? null : reader.GetString(17),
                BirthDate = reader.IsDBNull(18) ? (DateTime?)null : reader.GetDateTime(18),
                HireDate = reader.IsDBNull(19) ? (DateTime?)null : reader.GetDateTime(19),
                Status = reader.IsDBNull(20) ? "Работает" : reader.GetString(20),
                ManagerId = reader.IsDBNull(21) ? (int?)null : reader.GetInt32(21)
            };
        }

        // CRUD операции для кадровых приказов
        public static List<Order> GetOrders(int? employeeId = null)
        {
            var orders = new List<Order>();
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM [dbo].[Orders] WHERE 1=1";
                if (employeeId.HasValue)
                    query += " AND [EmployeeId] = @employeeId";
                query += " ORDER BY [OrderDate] DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    if (employeeId.HasValue)
                        command.Parameters.AddWithValue("@employeeId", employeeId.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                Id = reader.GetInt32(0),
                                OrderNumber = reader.GetString(1),
                                OrderDate = reader.GetDateTime(2),
                                OrderType = reader.GetString(3),
                                EmployeeId = reader.GetInt32(4),
                                Content = reader.IsDBNull(5) ? null : reader.GetString(5),
                                EffectiveDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                                CreatedBy = reader.IsDBNull(7) ? null : reader.GetString(7)
                            });
                        }
                    }
                }
            }
            return orders;
        }

        public static int AddOrder(Order order)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = @"INSERT INTO [dbo].[Orders] ([OrderNumber], [OrderDate], [OrderType], [EmployeeId], [Content], [EffectiveDate], [CreatedBy])
                    VALUES (@orderNumber, @orderDate, @orderType, @employeeId, @content, @effectiveDate, @createdBy);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderNumber", order.OrderNumber);
                    command.Parameters.AddWithValue("@orderDate", order.OrderDate);
                    command.Parameters.AddWithValue("@orderType", order.OrderType);
                    command.Parameters.AddWithValue("@employeeId", order.EmployeeId);
                    command.Parameters.AddWithValue("@content", (object)order.Content ?? DBNull.Value);
                    command.Parameters.AddWithValue("@effectiveDate", order.EffectiveDate.HasValue ? (object)order.EffectiveDate.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@createdBy", (object)order.CreatedBy ?? DBNull.Value);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public static void UpdateOrder(Order order)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = @"UPDATE [dbo].[Orders] SET 
                    [OrderNumber] = @orderNumber,
                    [OrderDate] = @orderDate,
                    [OrderType] = @orderType,
                    [EmployeeId] = @employeeId,
                    [Content] = @content,
                    [EffectiveDate] = @effectiveDate,
                    [CreatedBy] = @createdBy
                    WHERE [Id] = @id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", order.Id);
                    command.Parameters.AddWithValue("@orderNumber", order.OrderNumber);
                    command.Parameters.AddWithValue("@orderDate", order.OrderDate);
                    command.Parameters.AddWithValue("@orderType", order.OrderType);
                    command.Parameters.AddWithValue("@employeeId", order.EmployeeId);
                    command.Parameters.AddWithValue("@content", (object)order.Content ?? DBNull.Value);
                    command.Parameters.AddWithValue("@effectiveDate", order.EffectiveDate.HasValue ? (object)order.EffectiveDate.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@createdBy", (object)order.CreatedBy ?? DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteOrder(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "DELETE FROM [dbo].[Orders] WHERE [Id] = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        // CRUD операции для учета рабочего времени
        public static List<WorkTimeRecord> GetWorkTimeRecords(int? employeeId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var records = new List<WorkTimeRecord>();
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM [dbo].[WorkTimeRecords] WHERE 1=1";
                if (employeeId.HasValue)
                    query += " AND [EmployeeId] = @employeeId";
                if (startDate.HasValue)
                    query += " AND [Date] >= @startDate";
                if (endDate.HasValue)
                    query += " AND [Date] <= @endDate";
                query += " ORDER BY [Date] DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    if (employeeId.HasValue)
                        command.Parameters.AddWithValue("@employeeId", employeeId.Value);
                    if (startDate.HasValue)
                        command.Parameters.AddWithValue("@startDate", startDate.Value);
                    if (endDate.HasValue)
                        command.Parameters.AddWithValue("@endDate", endDate.Value);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new WorkTimeRecord
                            {
                                Id = reader.GetInt32(0),
                                EmployeeId = reader.GetInt32(1),
                                Date = reader.GetDateTime(2),
                                AttendanceStatus = reader.IsDBNull(3) ? null : reader.GetString(3),
                                HoursWorked = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                                OvertimeHours = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                                Notes = reader.IsDBNull(6) ? null : reader.GetString(6)
                            });
                        }
                    }
                }
            }
            return records;
        }

        public static void UpsertWorkTimeRecord(WorkTimeRecord record)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = @"
                    MERGE [dbo].[WorkTimeRecords] AS target
                    USING (SELECT @employeeId AS EmployeeId, @date AS Date) AS source
                    ON target.[EmployeeId] = source.[EmployeeId] AND target.[Date] = source.[Date]
                    WHEN MATCHED THEN
                        UPDATE SET [AttendanceStatus] = @attendanceStatus, [HoursWorked] = @hoursWorked, 
                                   [OvertimeHours] = @overtimeHours, [Notes] = @notes
                    WHEN NOT MATCHED THEN
                        INSERT ([EmployeeId], [Date], [AttendanceStatus], [HoursWorked], [OvertimeHours], [Notes])
                        VALUES (@employeeId, @date, @attendanceStatus, @hoursWorked, @overtimeHours, @notes);";

                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@employeeId", record.EmployeeId);
                command.Parameters.AddWithValue("@date", record.Date);
                command.Parameters.AddWithValue("@attendanceStatus", (object)record.AttendanceStatus ?? DBNull.Value);
                command.Parameters.AddWithValue("@hoursWorked", (object)record.HoursWorked ?? DBNull.Value);
                command.Parameters.AddWithValue("@overtimeHours", (object)record.OvertimeHours ?? DBNull.Value);
                command.Parameters.AddWithValue("@notes", (object)record.Notes ?? DBNull.Value);
                command.ExecuteNonQuery();
            }
        }

        public static void DeleteWorkTimeRecord(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "DELETE FROM [dbo].[WorkTimeRecords] WHERE [Id] = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        // CRUD операции для отпусков
        public static List<Vacation> GetVacations(int? employeeId = null, string status = null)
        {
            var vacations = new List<Vacation>();
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM [dbo].[Vacations] WHERE 1=1";
                if (employeeId.HasValue)
                    query += " AND [EmployeeId] = @employeeId";
                if (!string.IsNullOrEmpty(status))
                    query += " AND [Status] = @status";
                query += " ORDER BY [StartDate]";

                using (var command = new SqlCommand(query, connection))
                {
                    if (employeeId.HasValue)
                        command.Parameters.AddWithValue("@employeeId", employeeId.Value);
                    if (!string.IsNullOrEmpty(status))
                        command.Parameters.AddWithValue("@status", status);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            vacations.Add(new Vacation
                            {
                                Id = reader.GetInt32(0),
                                EmployeeId = reader.GetInt32(1),
                                StartDate = reader.GetDateTime(2),
                                EndDate = reader.GetDateTime(3),
                                DaysCount = reader.GetInt32(4),
                                VacationType = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Status = reader.IsDBNull(6) ? "Запланирован" : reader.GetString(6),
                                Notes = reader.IsDBNull(7) ? null : reader.GetString(7)
                            });
                        }
                    }
                }
            }
            return vacations;
        }

        public static int AddVacation(Vacation vacation)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = @"INSERT INTO [dbo].[Vacations] ([EmployeeId], [StartDate], [EndDate], [DaysCount], [VacationType], [Status], [Notes])
                    VALUES (@employeeId, @startDate, @endDate, @daysCount, @vacationType, @status, @notes);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@employeeId", vacation.EmployeeId);
                    command.Parameters.AddWithValue("@startDate", vacation.StartDate);
                    command.Parameters.AddWithValue("@endDate", vacation.EndDate);
                    command.Parameters.AddWithValue("@daysCount", vacation.DaysCount);
                    command.Parameters.AddWithValue("@vacationType", (object)vacation.VacationType ?? DBNull.Value);
                    command.Parameters.AddWithValue("@status", vacation.Status ?? "Запланирован");
                    command.Parameters.AddWithValue("@notes", (object)vacation.Notes ?? DBNull.Value);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public static void UpdateVacation(Vacation vacation)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = @"UPDATE [dbo].[Vacations] SET [StartDate]=@startDate, [EndDate]=@endDate, [DaysCount]=@daysCount,
                    [VacationType]=@vacationType, [Status]=@status, [Notes]=@notes WHERE [Id]=@id";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", vacation.Id);
                    command.Parameters.AddWithValue("@startDate", vacation.StartDate);
                    command.Parameters.AddWithValue("@endDate", vacation.EndDate);
                    command.Parameters.AddWithValue("@daysCount", vacation.DaysCount);
                    command.Parameters.AddWithValue("@vacationType", (object)vacation.VacationType ?? DBNull.Value);
                    command.Parameters.AddWithValue("@status", vacation.Status ?? "Запланирован");
                    command.Parameters.AddWithValue("@notes", (object)vacation.Notes ?? DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteVacation(int id)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "DELETE FROM [dbo].[Vacations] WHERE [Id] = @id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        // Резервное копирование
        public static void BackupDatabase(string backupPath)
        {
            // Проверяем и создаем директорию, если её нет
            var directory = System.IO.Path.GetDirectoryName(backupPath);
            if (!string.IsNullOrEmpty(directory) && !System.IO.Directory.Exists(directory))
            {
                try
                {
                    System.IO.Directory.CreateDirectory(directory);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Не удалось создать директорию для резервной копии: {ex.Message}", ex);
                }
            }

            // Проверяем права на запись
            try
            {
                // Пытаемся создать тестовый файл для проверки прав
                var testFile = System.IO.Path.Combine(directory ?? "", "test_write.tmp");
                System.IO.File.WriteAllText(testFile, "test");
                System.IO.File.Delete(testFile);
            }
            catch (Exception ex)
            {
                throw new Exception($"Нет прав на запись в указанную директорию: {ex.Message}", ex);
            }

            // Удаляем файл, если он существует (для перезаписи)
            if (System.IO.File.Exists(backupPath))
            {
                try
                {
                    System.IO.File.Delete(backupPath);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Не удалось удалить существующий файл резервной копии: {ex.Message}", ex);
                }
            }

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var databaseName = connection.Database;
                
                // Используем правильное экранирование пути для SQL Server
                // Заменяем одинарные кавычки на двойные для SQL
                var escapedPath = backupPath.Replace("'", "''");
                
                // Используем INIT для перезаписи и FORMAT для создания нового набора
                var backupQuery = $"BACKUP DATABASE [{databaseName}] TO DISK = N'{escapedPath}' WITH INIT, FORMAT, COMPRESSION, CHECKSUM";
                
                using (var command = new SqlCommand(backupQuery, connection))
                {
                    command.CommandTimeout = 300; // 5 минут таймаут
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void RestoreDatabase(string backupPath)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var databaseName = connection.Database;
                
                // Отключить всех пользователей
                var setSingleUser = $"ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE";
                using (var cmd = new SqlCommand(setSingleUser, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                // Восстановить базу данных
                var restoreQuery = $"RESTORE DATABASE [{databaseName}] FROM DISK = '{backupPath}' WITH REPLACE";
                using (var command = new SqlCommand(restoreQuery, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Вернуть многопользовательский режим
                var setMultiUser = $"ALTER DATABASE [{databaseName}] SET MULTI_USER";
                using (var cmd = new SqlCommand(setMultiUser, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Вспомогательные методы
        private static void ExecuteNonQuery(SqlConnection connection, string query)
        {
            using (var command = new SqlCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        public static List<string> GetDepartments()
        {
            var departments = new List<string>();
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT DISTINCT [Department] FROM [dbo].[Employees] WHERE [Department] IS NOT NULL AND [Department] != '' ORDER BY [Department]";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            departments.Add(reader.GetString(0));
                        }
                    }
                }
            }
            return departments;
        }

        public static string GetNextOrderNumber()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT MAX(CAST(SUBSTRING([OrderNumber], 4, LEN([OrderNumber])) AS INT)) FROM [dbo].[Orders] WHERE [OrderNumber] LIKE 'ПР-%'";
                using (var command = new SqlCommand(query, connection))
                {
                    var result = command.ExecuteScalar();
                    int nextNum = result == DBNull.Value ? 1 : Convert.ToInt32(result) + 1;
                    return $"ПР-{nextNum:D6}";
                }
            }
        }

        // Метод для добавления тестовых данных
        public static void InsertTestData()
        {
            var random = new Random();
            var departments = new[] { "Отдел кадров", "Бухгалтерия", "Отдел продаж", "IT-отдел", "Производство", "Логистика", "Маркетинг", "Юридический отдел" };
            var positions = new[] { "Менеджер", "Специалист", "Начальник отдела", "Бухгалтер", "Программист", "Инженер", "Аналитик", "Консультант" };
            var orderTypes = new[] { "Прием", "Перевод", "Увольнение", "Отпуск", "Командировка", "Поощрение", "Взыскание" };
            var lastNames = new[] { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Васильев", "Соколов", "Михайлов", 
                "Федоров", "Морозов", "Волков", "Алексеев", "Лебедев", "Семенов", "Егоров", "Павлов", "Козлов", "Морозов", "Романов" };
            var firstNames = new[] { "Александр", "Дмитрий", "Максим", "Сергей", "Андрей", "Алексей", "Артем", "Илья", "Кирилл", "Михаил",
                "Мария", "Анна", "Елена", "Ольга", "Татьяна", "Наталья", "Ирина", "Светлана", "Екатерина", "Юлия" };
            var middleNames = new[] { "Александрович", "Дмитриевич", "Максимович", "Сергеевич", "Андреевич", "Алексеевич", "Артемович", "Ильич", "Кириллович", "Михайлович",
                "Александровна", "Дмитриевна", "Максимовна", "Сергеевна", "Андреевна", "Алексеевна", "Артемовна", "Ильинична", "Кирилловна", "Михайловна" };

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var transaction = connection.BeginTransaction();
                try
                {
                    // Проверяем, что таблицы существуют
                    var tablesCheck = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employees]') AND type in (N'U'))
                        THROW 50000, 'Таблица Employees не существует', 1;
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND type in (N'U'))
                        THROW 50000, 'Таблица Orders не существует', 1;
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[WorkTimeRecords]') AND type in (N'U'))
                        THROW 50000, 'Таблица WorkTimeRecords не существует', 1;
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Vacations]') AND type in (N'U'))
                        THROW 50000, 'Таблица Vacations не существует', 1;";
                    
                    using (var checkCmd = new SqlCommand(tablesCheck, connection, transaction))
                    {
                        checkCmd.ExecuteNonQuery();
                    }

                    // Получаем максимальный номер приказа для уникальности
                    int maxOrderNum = 0;
                    var getMaxOrderQuery = "SELECT ISNULL(MAX(CAST(SUBSTRING([OrderNumber], 4, LEN([OrderNumber])) AS INT)), 0) FROM [dbo].[Orders] WHERE [OrderNumber] LIKE 'ПР-%'";
                    using (var cmd = new SqlCommand(getMaxOrderQuery, connection, transaction))
                    {
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            maxOrderNum = Convert.ToInt32(result);
                        }
                    }

                    // Добавление тестовых сотрудников (20 записей)
                    var employeeIds = new List<int>();
                    int addedEmployees = 0;
                    for (int i = 0; i < 20; i++)
                    {
                        var lastName = lastNames[i];
                        var firstName = firstNames[i];
                        var middleName = middleNames[i];
                        var department = departments[random.Next(departments.Length)];
                        var position = positions[random.Next(positions.Length)];
                        var salary = random.Next(30000, 150000);

                        var insertEmployee = @"INSERT INTO [dbo].[Employees] 
                            ([LastName], [FirstName], [MiddleName], [Position], [Department], [Salary], 
                             [PassportSeries], [PassportNumber], [INN], [SNILS], [Phone], [Email], 
                             [Address], [Education], [MaritalStatus], [BirthDate], [HireDate], [Status])
                            VALUES (@lastName, @firstName, @middleName, @position, @department, @salary,
                             @passportSeries, @passportNumber, @inn, @snils, @phone, @email,
                             @address, @education, @maritalStatus, @birthDate, @hireDate, @status);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (var cmd = new SqlCommand(insertEmployee, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@lastName", lastName);
                            cmd.Parameters.AddWithValue("@firstName", firstName);
                            cmd.Parameters.AddWithValue("@middleName", middleName);
                            cmd.Parameters.AddWithValue("@position", position);
                            cmd.Parameters.AddWithValue("@department", department);
                            cmd.Parameters.AddWithValue("@salary", salary);
                            cmd.Parameters.AddWithValue("@passportSeries", random.Next(1000, 9999).ToString());
                            cmd.Parameters.AddWithValue("@passportNumber", random.Next(100000, 999999).ToString());
                            cmd.Parameters.AddWithValue("@inn", random.Next(100000000, 999999999).ToString());
                            cmd.Parameters.AddWithValue("@snils", $"{random.Next(100, 999)}-{random.Next(100, 999)}-{random.Next(100, 999)} {random.Next(10, 99)}");
                            cmd.Parameters.AddWithValue("@phone", $"+7({random.Next(900, 999)}){random.Next(1000000, 9999999)}");
                            cmd.Parameters.AddWithValue("@email", $"{firstName.ToLower()}.{lastName.ToLower()}@company.ru");
                            cmd.Parameters.AddWithValue("@address", $"г. Москва, ул. Тестовая, д. {random.Next(1, 100)}");
                            cmd.Parameters.AddWithValue("@education", "Высшее");
                            cmd.Parameters.AddWithValue("@maritalStatus", random.Next(2) == 0 ? "Холост/Не замужем" : "Женат/Замужем");
                            cmd.Parameters.AddWithValue("@birthDate", DateTime.Now.AddYears(-random.Next(25, 55)).AddMonths(-random.Next(12)).AddDays(-random.Next(30)));
                            cmd.Parameters.AddWithValue("@hireDate", DateTime.Now.AddMonths(-random.Next(1, 60)));
                            cmd.Parameters.AddWithValue("@status", "Работает");

                            try
                            {
                                var empId = Convert.ToInt32(cmd.ExecuteScalar());
                                employeeIds.Add(empId);
                                addedEmployees++;
                            }
                            catch (SqlException sqlEx)
                            {
                                // Если ошибка уникальности или другая, пропускаем эту запись
                                if (sqlEx.Number != 2627) // 2627 - нарушение UNIQUE constraint
                                {
                                    throw; // Пробрасываем другие ошибки
                                }
                            }
                        }
                    }

                    if (employeeIds.Count == 0)
                    {
                        throw new Exception("Не удалось добавить ни одного сотрудника. Возможно, данные уже существуют или произошла ошибка.");
                    }

                    // Добавление тестовых кадровых приказов (20 записей)
                    int addedOrders = 0;
                    for (int i = 0; i < 20; i++)
                    {
                        var orderType = orderTypes[random.Next(orderTypes.Length)];
                        var orderDate = DateTime.Now.AddDays(-random.Next(1, 365));
                        var orderNumber = $"ПР-{(maxOrderNum + i + 1):D6}";

                        var insertOrder = @"INSERT INTO [dbo].[Orders] 
                            ([OrderNumber], [OrderDate], [OrderType], [EmployeeId], [Content], [EffectiveDate], [CreatedBy])
                            VALUES (@orderNumber, @orderDate, @orderType, @employeeId, @content, @effectiveDate, @createdBy);";

                        try
                        {
                            using (var cmd = new SqlCommand(insertOrder, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@orderNumber", orderNumber);
                                cmd.Parameters.AddWithValue("@orderDate", orderDate);
                                cmd.Parameters.AddWithValue("@orderType", orderType);
                                cmd.Parameters.AddWithValue("@employeeId", employeeIds[random.Next(employeeIds.Count)]);
                                cmd.Parameters.AddWithValue("@content", $"Приказ о {orderType.ToLower()} сотрудника");
                                cmd.Parameters.AddWithValue("@effectiveDate", orderDate.AddDays(random.Next(1, 30)));
                                cmd.Parameters.AddWithValue("@createdBy", "admin");
                                cmd.ExecuteNonQuery();
                                addedOrders++;
                            }
                        }
                        catch (SqlException sqlEx)
                        {
                            // Если ошибка уникальности, пропускаем
                            if (sqlEx.Number != 2627)
                            {
                                throw;
                            }
                        }
                    }

                    // Добавление тестовых записей рабочего времени (20 записей)
                    int addedWorkTime = 0;
                    for (int i = 0; i < 20; i++)
                    {
                        var date = DateTime.Now.AddDays(-random.Next(1, 60));
                        var attendanceStatus = new[] { "Явка", "Неявка", "Больничный", "Отпуск" }[random.Next(4)];

                        var insertWorkTime = @"INSERT INTO [dbo].[WorkTimeRecords] 
                            ([EmployeeId], [Date], [AttendanceStatus], [HoursWorked], [OvertimeHours], [Notes])
                            VALUES (@employeeId, @date, @attendanceStatus, @hoursWorked, @overtimeHours, @notes);";

                        try
                        {
                            using (var cmd = new SqlCommand(insertWorkTime, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@employeeId", employeeIds[random.Next(employeeIds.Count)]);
                                cmd.Parameters.AddWithValue("@date", date);
                                cmd.Parameters.AddWithValue("@attendanceStatus", attendanceStatus);
                                cmd.Parameters.AddWithValue("@hoursWorked", attendanceStatus == "Явка" ? random.Next(6, 9) : (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@overtimeHours", attendanceStatus == "Явка" && random.Next(2) == 0 ? random.Next(1, 4) : (object)DBNull.Value);
                                cmd.Parameters.AddWithValue("@notes", attendanceStatus == "Неявка" ? "Причина: семейные обстоятельства" : (object)DBNull.Value);
                                cmd.ExecuteNonQuery();
                                addedWorkTime++;
                            }
                        }
                        catch (SqlException sqlEx)
                        {
                            // Если ошибка уникальности (уже есть запись для этой даты), пропускаем
                            if (sqlEx.Number != 2627)
                            {
                                throw;
                            }
                        }
                    }

                    // Добавление тестовых отпусков (20 записей)
                    int addedVacations = 0;
                    for (int i = 0; i < 20; i++)
                    {
                        var startDate = DateTime.Now.AddDays(random.Next(1, 180));
                        var daysCount = random.Next(14, 28);
                        var endDate = startDate.AddDays(daysCount - 1);
                        var vacationType = random.Next(2) == 0 ? "Основной" : "Дополнительный";
                        var status = new[] { "Запланирован", "Утвержден", "Использован" }[random.Next(3)];

                        var insertVacation = @"INSERT INTO [dbo].[Vacations] 
                            ([EmployeeId], [StartDate], [EndDate], [DaysCount], [VacationType], [Status], [Notes])
                            VALUES (@employeeId, @startDate, @endDate, @daysCount, @vacationType, @status, @notes);";

                        try
                        {
                            using (var cmd = new SqlCommand(insertVacation, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@employeeId", employeeIds[random.Next(employeeIds.Count)]);
                                cmd.Parameters.AddWithValue("@startDate", startDate);
                                cmd.Parameters.AddWithValue("@endDate", endDate);
                                cmd.Parameters.AddWithValue("@daysCount", daysCount);
                                cmd.Parameters.AddWithValue("@vacationType", vacationType);
                                cmd.Parameters.AddWithValue("@status", status);
                                cmd.Parameters.AddWithValue("@notes", $"Отпуск {vacationType.ToLower()}");
                                cmd.ExecuteNonQuery();
                                addedVacations++;
                            }
                        }
                        catch (SqlException sqlEx)
                        {
                            // Пропускаем ошибки уникальности
                            if (sqlEx.Number != 2627 && sqlEx.Number != 2601)
                            {
                                throw;
                            }
                        }
                    }

                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                        // Игнорируем ошибки отката
                    }
                    throw new Exception($"Ошибка при добавлении тестовых данных: {ex.Message}", ex);
                }
            }
        }
    }
}
