using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    internal class DbItem:IdbItem
    {
        private string Id;
        private string Type;
        

        /// <summary>
        /// Simple implementation of <see cref="IdbItem"/> wrapping an id and type string.
        /// Used for lightweight results returned from the DB.
        /// </summary>
        /// <param name="_id">Identifier value.</param>
        /// <param name="type">Type string.</param>
        public DbItem(string _id, string type) 
        { 
            this.Id = _id;
            this.Type = type;
        }

        /// <summary>Return stored id.</summary>
        public string GetID()
        { 
            return Id;
        }
        /// <summary>Return stored type string.</summary>
        public string Get_Type()
        {
            return Type;
        }
        /// <summary>Set the stored type string.</summary>
        public void SetType(string type)
        { 
            Type = type;
        }


    }

    internal class Cert_type : DbItem
    {

        public Cert_type(string _id, string type)
            : base(_id, type)
        {
        }
    }

    internal class Frequency : DbItem
    {

        public Frequency(string _id, string type)
            : base(_id, type)
        {
        }
    }




}
