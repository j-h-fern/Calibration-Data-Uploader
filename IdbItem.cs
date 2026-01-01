using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    public interface IdbItem
    {
        string GetID();
        string Get_Type();
        void SetType(string type);
       
    }
}
