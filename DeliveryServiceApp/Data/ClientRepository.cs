using Microsoft.Data.Sqlite;
using DeliveryServiceApp.Models;
using System.Collections.Generic;

namespace DeliveryServiceApp.Data
{
    public class ClientRepository
    {
        public List<Client> GetAll(string search = "")
        {
            var clients = new List<Client>();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            if (string.IsNullOrWhiteSpace(search))
                command.CommandText = "SELECT Id, FullName, Phone, Email, Address FROM Clients ORDER BY FullName";
            else
            {
                command.CommandText = @"
                    SELECT Id, FullName, Phone, Email, Address FROM Clients
                    WHERE FullName LIKE '%' || $search || '%' OR Phone LIKE '%' || $search || '%'
                    ORDER BY FullName";
                command.Parameters.AddWithValue("$search", search);
            }
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                clients.Add(new Client
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Address = reader.GetString(4)
                });
            }
            return clients;
        }

        public Client? GetById(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, FullName, Phone, Email, Address FROM Clients WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Client
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Email = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Address = reader.GetString(4)
                };
            }
            return null;
        }

        public void Add(Client client)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Clients (FullName, Phone, Email, Address)
                VALUES ($fullName, $phone, $email, $address)";
            command.Parameters.AddWithValue("$fullName", client.FullName);
            command.Parameters.AddWithValue("$phone", client.Phone);
            command.Parameters.AddWithValue("$email", client.Email ?? "");
            command.Parameters.AddWithValue("$address", client.Address);
            command.ExecuteNonQuery();
        }

        public void Update(Client client)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Clients SET FullName = $fullName, Phone = $phone, Email = $email, Address = $address
                WHERE Id = $id";
            command.Parameters.AddWithValue("$fullName", client.FullName);
            command.Parameters.AddWithValue("$phone", client.Phone);
            command.Parameters.AddWithValue("$email", client.Email ?? "");
            command.Parameters.AddWithValue("$address", client.Address);
            command.Parameters.AddWithValue("$id", client.Id);
            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Clients WHERE Id = $id";
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }
    }
}