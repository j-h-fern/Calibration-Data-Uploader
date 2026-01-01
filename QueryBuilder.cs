using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cal_db_app
{
     static class  QueryBuilder
    {
       
        





        public static string InsertInto(string tableName, Dictionary<string,string> values)
        {
            if( values == null || values.Count == 0 )
            { return null; }
            StringBuilder insertString = new StringBuilder();

            insertString.Append($"INSERT INTO {tableName}(");
            foreach (var key in values.Keys)
            {
                insertString.Append(key.ToString());
                insertString.Append(",");
            }
            //remove the trailing comma
            insertString.Length--;
            insertString.Append(")VALUES(");
            foreach (var value in values.Values)
            {
                insertString.Append(value.ToString());
                insertString.Append(",");
            }
            //remove the trailing comma
            
            insertString.Length--;
            insertString.Append(")");


            return insertString.ToString();


          
                

        }

        public static string Update(string tableName, string col, string value, Dictionary<string, string> values )
        {
            if (values == null || values.Count == 0)
            { return null; }
            StringBuilder UpdateString = new StringBuilder();

            UpdateString.Append($"UPDATE {tableName} SET ");
            foreach (var key in values.Keys)
            {
                UpdateString.Append(key.ToString());
                UpdateString.Append(" = ");
                if (values[key] == "true" || values[key] == "false")
                {
                    UpdateString.Append($"{values[key]},");
                }
                else
                {
                    UpdateString.Append($"\'{values[key]}\',");
                }
            }
            //remove the trailing comma
            UpdateString.Length--;
            UpdateString.Append($" WHERE {col}=\'{value}\'");
 



            return UpdateString.ToString();





        }
















    }

      
}
