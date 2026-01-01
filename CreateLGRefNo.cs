using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    static internal class CreateLGRefNo
    {


        
        public static string  GetRefNo(string Type,string SerialNo,string year )
        {
            string RefNo = ($"{Type}-{SerialNo}-{year}");

            return RefNo;

        }

    }
}
