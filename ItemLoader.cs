using Cal_db_app;
using Sen_load;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Sen_load
{
    internal class ItemLoader
    {
        private Dictionary<string, IdbItem> _item = new Dictionary<string, IdbItem> { };

        private Dictionary<string, IdbItem> EquipmentToLoad = new Dictionary<string, IdbItem> { };
        private Dictionary<string, IdbItem> CertTypeToLoad = new Dictionary<string, IdbItem> { };
        private Dictionary<string, IdbItem> suplierToLoad = new Dictionary<string, IdbItem> { };
        private Dictionary<string, IdbItem> AproverToLoad = new Dictionary<string, IdbItem> { };
        private Dictionary<string, IdbItem> RefNos = new Dictionary<string, IdbItem> { };
        private DbConn _conn;

        public ItemLoader(DbConn connection)
        {
            _conn = connection;

        }
        // pass a query and Return the List of items as a String 
        public async Task<List<string[]>> LoadDbItem(string query)
        {
            List<string[]> result = new List<string[]>();
            _conn.input = query;
            //result = await  _conn.Query();
            result =  _conn.Query("T");
            if (String.IsNullOrEmpty(result[0][0]))
            {
                throw new Exception($"No Item Found for query {query}");
            }
            return result;

        }

        public void SetEquipment(List<string[]> equipmentToSet)
        {
            _item.Clear();
            foreach (string[] equipment in equipmentToSet)
            {
                Equipment equipmentToAdd = new Equipment(equipment[0], equipment[1], equipment[2]);
                _item.Add(equipmentToAdd.name, equipmentToAdd);
            }
        }

        public void SetItem(List<string[]> certTypeToSet)
        {
            _item.Clear();
            foreach (string[] value in certTypeToSet)
            {
                DbItem certType = new DbItem(value[0], value[1]);
                _item.Add(certType.Get_Type(), certType);
            }

        }

        public void SetRefNo(List<string[]> refNoToSet)
        {
            _item.Clear();
            foreach (string[] value in refNoToSet)
            {
                DbItem refNo = new DbItem(value[0], value[0]);
                _item.Add(refNo.Get_Type(), refNo);
            }
        }

        public Dictionary<string, IdbItem> GetEquipment()
        {
            return _item;
        }

        // Loads Prover serial ID NAME AND SERIAL NUMBER to a provided Dict
        public async Task<bool> LoadProvers(Dictionary<string, IdbItem> DictToLoadTO)
        {
            SetEquipment(await LoadDbItem("SELECT p.id, p.serial_no, p.prover_name FROM provers AS P;"));

            foreach (var item in _item)
            {
                item.Value.SetType(Equipment.Type.provers.ToString());
                DictToLoadTO.Add(item.Key, item.Value);


            }
            return true;
        }

        // Loads Test Equipment serial ID NAME AND SERIAL NUMBER to a provided Dict
        public async Task<bool> LoadTestEquips(Dictionary<string, IdbItem> DictToLoadTo)
        {
            SetEquipment(await LoadDbItem("SELECT t.id, t.Serial_number, t.Equipment_name FROM test_equipment AS t;"));
            foreach (var item in GetEquipment())
            {
                item.Value.SetType(Equipment.Type.test_equipment.ToString());
                DictToLoadTo.Add(item.Key, item.Value);

            }
            return true;
        }

        // Loads sensor reference serial ID NAME AND SERIAL NUMBER to a provided Dict
        public async Task<bool> LoadSensorRefs(Dictionary<string, IdbItem> DictToLoadTo)
        {
            SetEquipment(await LoadDbItem("SELECT s.id, s.serial_no, s.ref_name FROM sensor_ref AS s;"));
            foreach (var item in GetEquipment())
            {
                item.Value.SetType(Equipment.Type.sensor_ref.ToString());
                DictToLoadTo.Add(item.Key, item.Value);

            }
            return true;
        }
        // Loads Reference meters  serial ID NAME AND SERIAL NUMBER to a provided Dict
        public async Task<bool> LoadRefMeters(Dictionary<string, IdbItem> DictToLoadTo)
        {
            SetEquipment(await LoadDbItem("SELECT r.id, r.serial_no, r.ref_name FROM reference_meters AS r;"));
            foreach (var item in GetEquipment())
            {
                item.Value.SetType(Equipment.Type.reference_meters.ToString());
                DictToLoadTo.Add(item.Key, item.Value);

            }
            return true;
        }

        // Loads Calibartion certificate data can be given A where clause to search from 
        public async Task<bool> GetCalibrationCertificates() 
        {
            LoadDbItem("");
            return false;

        }

        public async Task<bool> GetDBItem(Dictionary<string, IdbItem> ItemsToLoad, string query)
        {


            SetItem(await LoadDbItem(query));
            foreach (var item in GetEquipment())
            {

                ItemsToLoad.Add(item.Key, item.Value);

            }
            return true;
        }



                


            








    }
}
