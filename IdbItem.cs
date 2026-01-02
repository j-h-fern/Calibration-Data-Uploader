using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    public interface IdbItem
    {
        /// <summary>
        /// Return the unique identifier for this database-backed item.
        /// </summary>
        string GetID();

        /// <summary>
        /// Return the item type used for table names or joins (e.g. "provers").
        /// </summary>
        string Get_Type();

        /// <summary>
        /// Set the type string for this item (used by callers to distinguish equipment types).
        /// </summary>
        /// <param name="type">Type string to assign.</param>
        void SetType(string type);
       
    }
}
