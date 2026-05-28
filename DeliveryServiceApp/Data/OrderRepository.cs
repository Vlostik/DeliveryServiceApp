using Microsoft.Data.Sqlite;
using DeliveryServiceApp.Models;
using System;
using System.Collections.Generic;

namespace DeliveryServiceApp.Data
{
    public class OrderRepository
    {
        public List<Order> GetAll(string search = "")
        {
            var orders = new List<Order>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            string sql = @"
                SELECT o.Id, o.ClientId, c.FullName, o.CourierId, cou.FullName, o.StatusId, s.Name, o.DeliveryAddress, o.TotalAmount, o.CreatedAt, o.DeliveredAt
                FROM Orders o
                JOIN Clients c ON c.Id = o.ClientId
                JOIN Couriers cou ON cou.Id = o.CourierId
                JOIN OrderStatuses s ON s.Id = o.StatusId";
            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += " WHERE c.FullName LIKE '%' || $search || '%' OR o.DeliveryAddress LIKE '%' || $search || '%'";
                command.Parameters.AddWithValue("$search", search);
            }
            sql += " ORDER BY o.CreatedAt DESC";
            command.CommandText = sql;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    ClientId = reader.GetInt32(1),
                    ClientName = reader.GetString(2),
                    CourierId = reader.GetInt32(3),
                    CourierName = reader.GetString(4),
                    StatusId = reader.GetInt32(5),
                    StatusName = reader.GetString(6),
                    DeliveryAddress = reader.GetString(7),
                    TotalAmount = (decimal)reader.GetDouble(8),
                    CreatedAt = DateTime.Parse(reader.GetString(9)),
                    DeliveredAt = reader.IsDBNull(10) ? null : DateTime.Parse(reader.GetString(10))
                });
            }
            return orders;
        }

        public Order? GetById(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT o.Id, o.ClientId, o.CourierId, o.StatusId, o.DeliveryAddress, o.TotalAmount, o.CreatedAt, o.DeliveredAt
                FROM Orders o WHERE o.Id = $id";
            command.Parameters.AddWithValue("$id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Order
                {
                    Id = reader.GetInt32(0),
                    ClientId = reader.GetInt32(1),
                    CourierId = reader.GetInt32(2),
                    StatusId = reader.GetInt32(3),
                    DeliveryAddress = reader.GetString(4),
                    TotalAmount = (decimal)reader.GetDouble(5),
                    CreatedAt = DateTime.Parse(reader.GetString(6)),
                    DeliveredAt = reader.IsDBNull(7) ? null : DateTime.Parse(reader.GetString(7))
                };
            }
            return null;
        }

        public void Add(Order order)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Orders (ClientId, CourierId, StatusId, DeliveryAddress, TotalAmount, CreatedAt, DeliveredAt)
                VALUES ($clientId, $courierId, $statusId, $deliveryAddress, $totalAmount, $createdAt, $deliveredAt)";
            command.Parameters.AddWithValue("$clientId", order.ClientId);
            command.Parameters.AddWithValue("$courierId", order.CourierId);
            command.Parameters.AddWithValue("$statusId", order.StatusId);
            command.Parameters.AddWithValue("$deliveryAddress", order.DeliveryAddress);
            command.Parameters.AddWithValue("$totalAmount", (double)order.TotalAmount);
            command.Parameters.AddWithValue("$createdAt", order.CreatedAt.ToString("s"));
            command.Parameters.AddWithValue("$deliveredAt", order.DeliveredAt?.ToString("s") ?? (object)DBNull.Value);
            command.ExecuteNonQuery();
        }

        public void Update(Order order)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Orders SET ClientId = $clientId, CourierId = $courierId, StatusId = $statusId,
                DeliveryAddress = $deliveryAddress, TotalAmount = $totalAmount, DeliveredAt = $deliveredAt
                WHERE Id = $id";
            command.Parameters.AddWithValue("$clientId", order.ClientId);
            command.Parameters.AddWithValue("$courierId", order.CourierId);
            command.Parameters.AddWithValue("$statusId", order.StatusId);
            command.Parameters.AddWithValue("$deliveryAddress", order.DeliveryAddress);
            command.Parameters.AddWithValue("$totalAmount", (double)order.TotalAmount);
            command.Parameters.AddWithValue("$deliveredAt", order.DeliveredAt?.ToString("s") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("$id", order.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Orders WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
    }
}