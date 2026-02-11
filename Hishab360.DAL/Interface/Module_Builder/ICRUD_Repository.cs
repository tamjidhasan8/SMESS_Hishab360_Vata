using System;
using System.Collections.Generic;
using System.Text;

namespace Hishab360.DAL.Interface.Module_Builder
{
    public interface ICRUD_Repository
    {
        List<object> GetDataFromTable(string tableName);
    }
}
