using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
     public class Equipment : IdbItem
    {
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

        public string GetID()
        { return id; }
        public string GetName() 
        { return name; }
        public string GetSerialNo() 
        { return serialNo; }
        public string Get_Type()
        { return type.ToString(); }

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
