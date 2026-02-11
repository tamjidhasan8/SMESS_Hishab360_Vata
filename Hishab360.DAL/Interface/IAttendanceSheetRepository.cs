using Hishab360.DTO.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Hishab360.DAL.Interface
{
    public interface IAttendanceSheetRepository
    {
        bool GenarateAttendanceSheetbyMonthandYear(string month, string year);
    }
}
