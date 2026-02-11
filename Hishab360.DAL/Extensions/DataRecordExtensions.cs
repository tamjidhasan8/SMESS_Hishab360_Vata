using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Globalization;

namespace Hishab360.DAL.Extensions
{
    public static class DataRecordExtensions
    {
        public static bool HasColumn(this IDataRecord dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
            return false;
        }
        public static string ConvertToSpacedString(string input)
        {
            // Iterate through the characters of the input string
            // and add a space before each uppercase letter
            string spacedString = string.Empty;
            foreach (char c in input)
            {
                if (char.IsUpper(c))
                {
                    spacedString += " ";
                }
                spacedString += c;
            }

            // Remove the leading space if present
            if (!string.IsNullOrEmpty(spacedString) && spacedString[0] == ' ')
            {
                spacedString = spacedString.Substring(1);
            }
            spacedString = spacedString.Replace("_", " ");
            // Create a TextInfo object with the current culture
            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;

            // Capitalize the first letter of each word
            spacedString = textInfo.ToTitleCase(spacedString);
            return spacedString;
        }
        public static string MapToInputType(string databaseColumnType,string columnName)
        {
            string lastTwoValueOfColumnForKeyCheck = columnName.Substring((columnName).Length - 2);
            string inputType=string.Empty;
            switch (databaseColumnType.ToLower())
            {
                case "varchar":
                case "nvarchar":
                case "char":
                case "text":
                    inputType = "text";
                    break;

                case "int":
                case "smallint":
                case "bigint":
                case "float":
                case "decimal":
                    inputType = "number";
                    break;

                case "date":
                case "datetime":
                    inputType = "date";
                    break;

                // Add more cases for other database column types and their corresponding input types

                default:
                    inputType = "text"; // Default to text input type if no mapping is found
                    break;
            }
            if (columnName.ToLower() == "id")
            {
                inputType = "PrimaryKey";
            }
            else if (lastTwoValueOfColumnForKeyCheck.ToLower() == "id")
            {
                inputType = "ForeignKey";
            }
            return inputType;
        }
        public static string MapToModelType(string databaseColumnType)
        {
            string modelType = string.Empty;
            switch (databaseColumnType.ToLower())
            {
                case "varchar":
                case "nvarchar":
                case "char":
                case "text":
                    modelType = "string";
                    break;

                case "int":
                case "smallint":
                    modelType = "int";
                    break;

                case "bigint":
                    modelType = "long";
                    break;

                case "float":
                case "decimal":
                    modelType = "decimal";
                    break;

                case "date":
                case "datetime":
                    modelType = "date";
                    break;

                default:
                    modelType = "string"; // Default to text input type if no mapping is found
                    break;
            }
            return modelType;
        }
    }
}
