using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    static class GetAlpha
    {

        public static char Alpha(int i)
        /// <summary>
        /// Convert a 1-based column index to an uppercase Excel column letter (A..Z).
        /// Note: only supports single-letter columns in current implementation.
        /// </summary>
        /// <param name="i">One-based column index.</param>
        /// <returns>Single uppercase character representing the column.</returns>
        {
            char c = (char)((int)'A' + i - 1);

            return c;

        }

        
    }
}
