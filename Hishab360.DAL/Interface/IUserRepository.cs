using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Hishab360.DAL.Interface
{
    public interface IUserRepository
    {
        User GetByUsernameAndPassword(string username, string password);
        //Task<int> InsertUserLogHistory(string userName, DateTime logDate, DateTime loginTime);
        //Task UpdateUserLogHistory(int logid, DateTime logOutTime);
        //Task<List<UserLoginHistory>> GetUserLoginHistory();
    }
}
