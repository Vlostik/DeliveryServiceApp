using Microsoft.Data.Sqlite;
using DeliveryServiceApp.Models;
using System.Collections.Generic;

namespace DeliveryServiceApp.Data
{
    public class StatusRepository
    {
        public List<OrderStatus> GetAll()
        {
            var statuses = new List<OrderStatus>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name FROM OrderStatuses ORDER BY Id";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                statuses.Add(new OrderStatus { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            }
            return statuses;
        }
    }
}