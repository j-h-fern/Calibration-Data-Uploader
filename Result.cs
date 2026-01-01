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

        public List<Dictionary<string,string>> Results { get; private set; } = new List<Dictionary<string, string>>();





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
