using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DTO.Entity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;

namespace Hishab360.DAL.Repository.Module_Builder
{
    public class CRUD_Repository:ICRUD_Repository
    {
        private readonly string _connectionString;

        public CRUD_Repository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public List<object> GetDataFromTable(string tableName)
        {
            List<object> results = new List<object>();

            string query = $"SELECT * FROM {tableName}";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            object[] rowValues = new object[reader.FieldCount];

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                object value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                rowValues[i] = value;
                            }

                            results.Add(rowValues);
                        }
                    }
                }
            }

            return results;
        }

    }
}
