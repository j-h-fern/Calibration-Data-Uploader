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
        

        public DbItem(string _id, string type) 
        { 
            this.Id = _id;
            this.Type = type;
        }

        public string GetID()
        { 
            return Id;
        }
        public string Get_Type()
        {
            return Type;
        }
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
