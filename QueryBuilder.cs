using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cal_db_app
{
     static class  QueryBuilder
    {
        /// <summary>
        /// Simple SQL string builder used across the application to construct
        /// INSERT and UPDATE statements from dictionaries of column/value pairs.
        /// This class produces raw SQL strings (no parameterization) — callers
        /// are responsible for safe quoting of values when needed.
        /// </summary>
       
        





        /// <summary>
        /// Build an INSERT SQL statement for the given table and values.
        /// </summary>
        /// <param name="tableName">Target table name.</param>
        /// <param name="values">Dictionary of column -> value (already quoted if necessary).</param>
        /// <returns>INSERT SQL string, or null when <paramref name="values"/> is null/empty.</returns>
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

        /// <summary>
        /// Build an UPDATE SQL statement for the given table. Values are added
        /// from the supplied dictionary; the final WHERE clause matches <paramref name="col"/>=<paramref name="value"/>.
        /// </summary>
        /// <param name="tableName">Target table name.</param>
        /// <param name="col">Column used in the WHERE clause.</param>
        /// <param name="value">Value for the WHERE clause (not quoted here; method adds quotes for non-boolean values).</param>
        /// <param name="values">Dictionary of column -> value strings to set.</param>
        /// <returns>UPDATE SQL string, or null when <paramref name="values"/> is null/empty.</returns>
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
