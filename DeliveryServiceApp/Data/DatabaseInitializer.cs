using Microsoft.Data.Sqlite;
using System;
using DeliveryServiceApp.Services;

namespace DeliveryServiceApp.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();

           
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Roles (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                )");

            
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Login TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    PasswordSalt TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    RoleId INTEGER NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    CreatedAt TEXT NOT NULL,
                    FOREIGN KEY (RoleId) REFERENCES Roles(Id)
                )");

           
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS LoginAttempts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserLogin TEXT NOT NULL,
                    IsSuccess INTEGER NOT NULL,
                    Message TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                )");

          
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Clients (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Email TEXT,
                    Address TEXT NOT NULL
                )");

           
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Couriers (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    Phone TEXT NOT NULL,
                    Vehicle TEXT,
                    IsAvailable INTEGER NOT NULL DEFAULT 1
                )");

            
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS OrderStatuses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE
                )");

          
            Execute(connection, @"
                CREATE TABLE IF NOT EXISTS Orders (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ClientId INTEGER NOT NULL,
                    CourierId INTEGER NOT NULL,
                    StatusId INTEGER NOT NULL,
                    DeliveryAddress TEXT NOT NULL,
                    TotalAmount REAL NOT NULL,
                    CreatedAt TEXT NOT NULL,
                    DeliveredAt TEXT,
                    FOREIGN KEY (ClientId) REFERENCES Clients(Id),
                    FOREIGN KEY (CourierId) REFERENCES Couriers(Id),
                    FOREIGN KEY (StatusId) REFERENCES OrderStatuses(Id)
                )");

           

           
            Execute(connection, @"
                INSERT OR IGNORE INTO Roles (Id, Name) VALUES
                (1, 'admin'),
                (2, 'operator'),
                (3, 'user')");

           
            string adminPassword = "admin";
            string salt = PasswordHasher.GenerateSalt();
            string hash = PasswordHasher.HashPassword(adminPassword, salt);

            Execute(connection, $@"
                INSERT OR IGNORE INTO Users (Login, PasswordHash, PasswordSalt, FullName, RoleId, IsActive, CreatedAt)
                VALUES ('admin', '{hash}', '{salt}', 'Администратор', 1, 1, '{DateTime.Now.ToString("s")}')");

            
            Execute(connection, @"
                INSERT OR IGNORE INTO OrderStatuses (Id, Name) VALUES
                (1, 'Новый'),
                (2, 'В обработке'),
                (3, 'Передан курьеру'),
                (4, 'Доставлен'),
                (5, 'Отменен')");

           
            Execute(connection, @"
                INSERT OR IGNORE INTO Clients (Id, FullName, Phone, Email, Address) VALUES
                (1, 'Юзер Юзеров Юзерович', '+7999999999', 'User@mail.ru', 'Синергия  на Нагатинской'),
                (2, 'Девушка Девушковна Девушка', '+788888888', 'Devushka@yandex.ru', 'Синергия на Соколе')");

           
            Execute(connection, @"
                INSERT OR IGNORE INTO Couriers (Id, FullName, Phone, Vehicle, IsAvailable) VALUES
                (1, 'Курьешшка', '+7231235123', 'Велосипед', 1),
                (2, 'Курьешкиич', '+777777777', 'Автомобиль', 1)");

            
            Execute(connection, $@"
                INSERT OR IGNORE INTO Orders (Id, ClientId, CourierId, StatusId, DeliveryAddress, TotalAmount, CreatedAt, DeliveredAt) VALUES
                (1, 1, 1, 1, 'Синергия', 228, '{DateTime.Now.AddDays(-2):s}', NULL),
                (2, 2, 2, 3, 'Синергия', 228, '{DateTime.Now.AddDays(-1):s}', NULL)");
        }

        private static void Execute(SqliteConnection connection, string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }
}