using Hishab360.DTO.Entity;
using Hishab360.DAL.Interface;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using System.Data;

namespace Hishab360.DAL.Repository
{
    public class AttendanceSheetRepository : IAttendanceSheetRepository
    {
        private readonly string _connectionString;
        public AttendanceSheetRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public bool GenarateAttendanceSheetbyMonthandYear(string month, string year)
        {
            using (SqlConnection sql = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_GenarateAttendanceSheetbyMonthandYear", sql))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters for the stored procedure
                    cmd.Parameters.Add(new SqlParameter("@month", month));
                    cmd.Parameters.Add(new SqlParameter("@year", year));

                    sql.Open();

                    // Execute the update and check the rows affected
                    int rowsAffected = cmd.ExecuteNonQuery();

                    // Return true if at least one row was updated, otherwise false
                    return rowsAffected > 0;
                }
            }
        }

    }
}
