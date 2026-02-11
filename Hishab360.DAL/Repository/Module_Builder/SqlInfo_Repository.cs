using Hishab360.DAL.Interface.Module_Builder;
using Hishab360.DAL.Extensions;
using Hishab360.DTO.Entity.Module_Builder;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace Hishab360.DAL.Repository.Module_Builder
{
    public class SqlInfo_Repository: ISqlInfo_Repository
    {
        private readonly string _connectionString;
        //private readonly ApplicationDbContext _context;
        public SqlInfo_Repository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public List<string> GetTableNames()
        {
            List<string> tableNames = new List<string>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                DataTable schema = connection.GetSchema("Tables");

                foreach (DataRow row in schema.Rows)
                {
                    string tableName = row["TABLE_NAME"].ToString();
                    tableNames.Add(tableName);
                }
            }

            return tableNames;
        }
        public List<TableDesign_Entity> GetTableDesign(string tableName)
        {
            List<TableDesign_Entity> tableDesign = new List<TableDesign_Entity>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                DataTable schema = connection.GetSchema("Columns", new[] { null, null, tableName });

                foreach (DataRow row in schema.Rows)
                {
                    string columnName = row["COLUMN_NAME"].ToString();
                    string dataType = row["DATA_TYPE"].ToString();

                    tableDesign.Add(new TableDesign_Entity
                    {
                        ColumnName = columnName,
                        DataType = dataType,
                        Caption = DataRecordExtensions.ConvertToSpacedString(columnName),
                        InputType = DataRecordExtensions.MapToInputType(dataType, columnName),
                        ModelType= DataRecordExtensions.MapToModelType(dataType),
                    });
                }
            }

            return tableDesign;
        }
        
    }
}
