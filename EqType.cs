using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    internal static  class EqType
    {
        /// <summary>
        /// Shared enumeration of equipment categories used across the app.
        /// Values typically match table names or type strings in the DB.
        /// </summary>
        public enum Type
        {
            provers,
            test_equipment,
            sensor_ref,
            reference_meter

        }
    }
}
