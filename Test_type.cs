using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    internal class Test_type : IdbItem
    {
        private string id;
        private string type;

        public string GetID()
            {return id;}
        public string Get_Type()
            {return type;}
        public  void SetType(string type)
            {this.type = type;}
    

    }
}
