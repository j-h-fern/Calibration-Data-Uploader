using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    static internal class FreqCalc
    {
        static public float FreqCalculator(float Period, string scale = "years")
        {
            if (scale != null)
            {
                if (scale.ToLower() == "years")
                {
                    return Period;
                }
                if (scale.ToLower() == "months")
                {
                    return Period / 12;
                }
                else { throw new Exception("not A valid time period please enter months or years as a string"); }
            }
            else { throw new Exception("not A valid time period please enter months or years as a string"); }

        }
    }


}
