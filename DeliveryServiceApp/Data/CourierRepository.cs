using Microsoft.Data.Sqlite;
using DeliveryServiceApp.Models;
using System.Collections.Generic;

namespace DeliveryServiceApp.Data
{
    public class CourierRepository
    {
        public List<Courier> GetAll(string search = "")
        {
            var couriers = new List<Courier>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            if (string.IsNullOrWhiteSpace(search))
                command.CommandText = "SELECT Id, FullName, Phone, Vehicle, IsAvailable FROM Couriers ORDER BY FullName";
            else
            {
                command.CommandText = @"
                    SELECT Id, FullName, Phone, Vehicle, IsAvailable FROM Couriers
                    WHERE FullName LIKE '%' || $search || '%' OR Phone LIKE '%' || $search || '%'
                    ORDER BY FullName";
                command.Parameters.AddWithValue("$search", search);
            }
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                couriers.Add(new Courier
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Vehicle = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    IsAvailable = reader.GetInt32(4) == 1
                });
            }
            return couriers;
        }

        public Courier? GetById(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, FullName, Phone, Vehicle, IsAvailable FROM Couriers WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Courier
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Vehicle = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    IsAvailable = reader.GetInt32(4) == 1
                };
            }
            return null;
        }

        public void Add(Courier courier)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Couriers (FullName, Phone, Vehicle, IsAvailable)
                VALUES ($fullName, $phone, $vehicle, $isAvailable)";
            command.Parameters.AddWithValue("$fullName", courier.FullName);
            command.Parameters.AddWithValue("$phone", courier.Phone);
            command.Parameters.AddWithValue("$vehicle", courier.Vehicle ?? "");
            command.Parameters.AddWithValue("$isAvailable", courier.IsAvailable ? 1 : 0);
            command.ExecuteNonQuery();
        }

        public void Update(Courier courier)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Couriers SET FullName = $fullName, Phone = $phone, Vehicle = $vehicle, IsAvailable = $isAvailable
                WHERE Id = $id";
            command.Parameters.AddWithValue("$fullName", courier.FullName);
            command.Parameters.AddWithValue("$phone", courier.Phone);
            command.Parameters.AddWithValue("$vehicle", courier.Vehicle ?? "");
            command.Parameters.AddWithValue("$isAvailable", courier.IsAvailable ? 1 : 0);
            command.Parameters.AddWithValue("$id", courier.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Couriers WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
    }
}