using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    internal class CorrectionFactor
    {
        private Dictionary<string, string> factor = new Dictionary<string, string>
        {
            {"Sensor",null },
            {"a0",null },
            {"a1",null },
            {"b",null },
            {"cert",null },
            {"U",null },
            {"K",null },
        };

        public void setSensor(string sensor)
        {

        factor[sensor] = sensor; 
        }

        public void  setA0(string a0)
        { 
        factor[a0] = a0;
        }
        public void setA1(string a1)
        {
            factor[a1] = a1;
        }
        public void setB(string b)
        {
            factor[b] = b;
        }
        public void setCert(string cert)
        {
            factor[cert] = cert;
        }
        public void setU(string u)
        {
            factor[u] = u;
        }

        public Dictionary<string, string> getFactor()
        {
            return factor;
        }




    }
}
