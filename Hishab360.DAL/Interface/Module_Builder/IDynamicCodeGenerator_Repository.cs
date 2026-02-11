using Hishab360.DTO.Entity.Module_Builder;
using System;
using System.Collections.Generic;
using System.Text;

namespace Hishab360.DAL.Interface.Module_Builder
{
    public interface IDynamicCodeGenerator_Repository
    {
        void GenerateAndSaveDynamicModel(string tableName, List<TableDesign_Entity> tableDesign);
        void GenerateAndSaveDynamicController(string tableName,List<TableDesign_Entity> tableDesign);
        void GenerateAndSaveDynamicView(string tableName, List<TableDesign_Entity> tableDesign);
    }
}
