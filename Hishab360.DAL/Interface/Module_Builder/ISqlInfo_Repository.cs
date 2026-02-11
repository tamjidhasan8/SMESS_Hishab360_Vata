using System;
using Hishab360.DTO.Entity;
using System.Collections.Generic;
using System.Text;
using Hishab360.DTO.Entity.Module_Builder;

namespace Hishab360.DAL.Interface.Module_Builder
{
    public interface ISqlInfo_Repository
    {
        List<string> GetTableNames();
        List<TableDesign_Entity> GetTableDesign(string tableName);
    }
}
