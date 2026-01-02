using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
     public class Equipment : IdbItem
    {
        /// <summary>
        /// Represents a physical equipment item that maps to DB rows (provers, test equipment, etc.).
        /// Implements `IdbItem` for use by loaders and forms.
        /// </summary>
        public string id { get; set;}
        public string name { get;  set;}
        public string serialNo { get;  set;}
        public string type { get; set;}
        public enum Type
        {
            provers,
            test_equipment,
            sensor_ref,
            reference_meters

        }

        public Equipment(string _id,  string _serialNo, string _name)
        {
            id = _id;
            name = _name;
            serialNo = _serialNo;
           


        }

        /// <summary>Return identifier.</summary>
        public string GetID()
        { return id; }
        /// <summary>Return display name.</summary>
        public string GetName()
        { return name; }
        /// <summary>Return serial number.</summary>
        public string GetSerialNo()
        { return serialNo; }
        /// <summary>Return the configured type string.</summary>
        public string Get_Type()
        { return type.ToString(); }

        /// <summary>Assign the type string for this equipment instance.</summary>
        public void SetType(string type)
        {
            this.type = type;
        }
        
         






    }

    public  class Prover : Equipment
    {
        
        public  Prover(string _id, string _name, string _serialNo)
            :base(_id, _name, _serialNo) 
        { 
            type = Equipment.Type.provers.ToString();
           


        }


    }
    internal class TestEquipment : Equipment
    {
       

        public TestEquipment(string _id, string _name, string _serialNo)
            : base(_id, _name, _serialNo)
        {
            type = Equipment.Type.test_equipment.ToString();




        }
    }
    internal class ReferenceMeter : Equipment
    {
        
        public ReferenceMeter(string _id, string _name, string _serialNo)
            : base(_id, _name, _serialNo)
        {
            type = Equipment.Type.reference_meters.ToString();




        }
    }
    internal class SensorReference : Equipment
    {
       
        public SensorReference(string _id, string _name, string _serialNo)
            : base(_id, _name, _serialNo)
        {
            type = Equipment.Type.sensor_ref.ToString();




        }
    }



}
