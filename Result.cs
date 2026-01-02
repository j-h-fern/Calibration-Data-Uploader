using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Sen_load
{
    internal class Result : ISetResults
    {

        /// <summary>
        /// Collected rows prepared for SQL insertion. Each dictionary maps column -> value (values should be quoted).
        /// </summary>
        public List<Dictionary<string,string>> Results { get; private set; } = new List<Dictionary<string, string>>();





        /// <summary>
        /// Map a list of header keys to a list of cell values and store the mapping
        /// as a single result dictionary in <see cref="Results"/>. Values are passed
        /// through <see cref="AddQuotes"/> to ensure SQL-ready quoting.
        /// </summary>
        /// <param name="keys">List of column names.</param>
        /// <param name="results">List of corresponding cell values.</param>
        public void SetResults(List<string> keys, List<string> results)
        {
            Results.Clear();
            Dictionary<string, string> result  = new Dictionary<string, string>();
            int i = 0;
            foreach (var key in keys)
            {
                results[i] = AddQuotes(results[i]);
                result.Add(key, results[i]);
                i++;
            }
            Results.Add(result);
        }

        /// <summary>
        /// Take an existing dictionary of column->value, ensure values are quoted
        /// and return a new dictionary. Also appends the original dictionary to
        /// <see cref="Results"/> (legacy behaviour preserved).
        /// </summary>
        /// <param name="result">Input dictionary to quote.</param>
        /// <returns>New dictionary with quoted values.</returns>
        public Dictionary<string,string> SetResultsFromDict(Dictionary<string,string> result)
        {
            Dictionary<string,string> newDict = new Dictionary<string,string>();
            foreach (var key in result.Keys)
            {
                newDict.Add(key, AddQuotes(result[key]));
            }
            Results.Add(result);
            return newDict;
        }


  
        /// <summary>
        /// Ensure a value is quoted for SQL. The current implementation attempts
        /// to detect a numeric pattern and only add quotes when the value is non-numeric.
        /// </summary>
        /// <param name="result">Input cell value.</param>
        /// <returns>Possibly quoted string ready for SQL insertion.</returns>
        public string  AddQuotes(string result)
        { 
            var pattern = @"(D\{1})";
            var RegEx = new Regex(pattern, RegexOptions.IgnoreCase);
            if (RegEx.IsMatch(result) == false)
            {
                result = $"'{result}'";
            }
            return result;
        }

     
    }
}
