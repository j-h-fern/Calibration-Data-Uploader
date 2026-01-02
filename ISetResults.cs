using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    internal interface ISetResults
    {
        /// <summary>
        /// Map header keys to a row of values and store them for later SQL building.
        /// </summary>
        /// <param name="key">List of column names.</param>
        /// <param name="results">List of corresponding values for a single row.</param>
        void SetResults(List<string> key, List<string> results);
        
    }
}
