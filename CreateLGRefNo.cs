using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    static internal class CreateLGRefNo
    {


        
        /// <summary>
        /// Build a human-readable reference number from a type, serial and year.
        /// </summary>
        /// <param name="Type">Equipment type string.</param>
        /// <param name="SerialNo">Serial number.</param>
        /// <param name="year">Year string.</param>
        /// <returns>Concatenated reference number, e.g. "Type-Serial-Year".</returns>
        public static string  GetRefNo(string Type,string SerialNo,string year )
        {
            string RefNo = ($"{Type}-{SerialNo}-{year}");

            return RefNo;

        }

    }
}
