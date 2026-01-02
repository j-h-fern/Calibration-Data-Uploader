using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    static internal class FreqCalc
    {
        /// <summary>
        /// Convert a period value to years. Accepts "years" or "months" for the scale.
        /// </summary>
        /// <param name="Period">Numeric period (e.g. 1, 12).</param>
        /// <param name="scale">Time scale: "years" (default) or "months".</param>
        /// <returns>Period expressed in years.</returns>
        /// <exception cref="Exception">Thrown when scale is not recognised.</exception>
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
