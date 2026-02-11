using Hishab360.DTO.Entity;
using Hishab360.DAL.Interface;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace Hishab360.DAL.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;
        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        //private List<User> users = new List<User> {
        //new User{ Id=1,Name="istiak",Password="123456",Role="Admin"},
        // new User{ Id=2,Name="istiak",Password="123456",Role="Manager"}
        //};
        public User GetByUsernameAndPassword(string username, string password)
        {
            using (SqlConnection sql = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("usp_GetAuthenticatedUser", sql))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@username", username));
                    cmd.Parameters.Add(new SqlParameter("@password", password));

                    sql.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapToValue(reader); // Return user if found
                        }
                    }

                    return null; // Return null if no user found
                }
            }
        }


        private User MapToValue(SqlDataReader reader)
        {
            return new User()
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString(),
                UserName = reader["UserName"].ToString(),
                Email = reader["Email"].ToString(),
                Organization = reader["Organization"].ToString(),
                OfficeCode = reader["OfficeCode"].ToString(),
                OfficeName = reader["OfficeName"].ToString(),
                PbsName = reader["PbsName"].ToString(),
                Role = reader["Role"].ToString(),
            };
        }
        public async Task<int> InsertUserLogHistory(string userName, DateTime logDate, DateTime loginTime)
        {
            using (SqlConnection sql = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO [UserLogHistory](UserName,LogDate,LoginTime)
                                 VALUES(@username,@logdate,@logintime)
                                 SELECT SCOPE_IDENTITY()
                               ";
                using (SqlCommand cmd = new SqlCommand(query, sql))
                {
                    //cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@username", userName));
                    cmd.Parameters.Add(new SqlParameter("@logdate", logDate));
                    cmd.Parameters.Add(new SqlParameter("@logintime", loginTime));


                    await sql.OpenAsync();
                    var logId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    await sql.CloseAsync();
                    return logId;
                }
            }
        }
        public async Task UpdateUserLogHistory(int logid, DateTime logOutTime)
        {
            using (SqlConnection sql = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE [UserLogHistory] SET LogoutTime=@logouttime WHERE LogId=@logid";
                using (SqlCommand cmd = new SqlCommand(query, sql))
                {
                    //cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@logid", logid));
                    cmd.Parameters.Add(new SqlParameter("@logouttime", logOutTime));


                    await sql.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                    await sql.CloseAsync();

                }
            }
        }

             

        //public async Task<List<UserLoginHistory>> GetUserLoginHistory()
        //{
        //    using (SqlConnection sql = new SqlConnection(_connectionString))
        //    {
        //        var query = @"SELECT LogId,UserName,LogDate,LoginTime,LogoutTime FROM [dbo].[UserLogHistory] ORDER BY LogDate DESC";
        //        using (SqlCommand cmd = new SqlCommand(query, sql))
        //        {
        //            //cmd.CommandType = System.Data.CommandType.StoredProcedure;

        //            List<UserLoginHistory> userLoginHistoryData = new List<UserLoginHistory>();
        //            await sql.OpenAsync();

        //            try
        //            {
        //                using (var reader = await cmd.ExecuteReaderAsync())
        //                {
        //                    while (await reader.ReadAsync())
        //                    {
        //                        userLoginHistoryData.Add(UserLoginHistoryMapToValue(reader));
        //                    }
        //                }

        //            }
        //            catch (Exception ex)
        //            {

        //                throw;
        //            }

        //            return userLoginHistoryData;
        //        }
        //    }
        //}
        //private UserLoginHistory UserLoginHistoryMapToValue(SqlDataReader reader)
        //{
        //    return new UserLoginHistory
        //    {
        //        LogId = Convert.ToInt32(reader["LogId"]),
        //        UserName = reader["UserName"].ToString(),
        //        LogDate = Convert.ToDateTime(reader["LogDate"]),
        //        LoginTime = reader["LoginTime"].ToString(),
        //        LogoutTime = reader["LogoutTime"].ToString(),
        //    };

        //}
    }
}
