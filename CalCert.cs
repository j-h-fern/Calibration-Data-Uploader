using Cal_db_app;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sen_load
{
    
    internal class CalCert : IdbItem
    {
        private IdbItem Equipment;
        private IdbItem CertType;
        private IdbItem Suplier;
        private IdbItem Approver;
        private string RefNo;
        private string CompDate;
        private float Freq;
        private string Renew;
        private string period;



        // Requiers a Refernece number to be instantiated other fields are optional 
        public CalCert(string _refNo,  IdbItem _equipment = null, IdbItem _certType = null, IdbItem _suplier = null, IdbItem _approver= null,  string _compDate = null, float _freq= 0.0F, bool _renew = false , string _period = "Years")
        {

            this.Equipment = _equipment;
            this.CertType = _certType;
            this.Suplier = _suplier;
            this.Approver = _approver;
            this.RefNo = _refNo;
            this.CompDate = _compDate;
            this.Freq = _freq;
            this.Renew = _renew.ToString().ToLower();
            this.period = _period;


        }






        public string GetID()
        {
            return RefNo;
        }

        public string Get_Type()
        {
            return CertType.Get_Type();
        }

        public void SetType(string type)
        {
            this.CertType.SetType(type);
        }

        public bool RenewCert()
        {
            this.Renew = true.ToString().ToLower();

            return true;
        }



        public string updateCert()
        {
            
            string query = QueryBuilder.Update("cal_cert","id",RefNo , CreateUpdateQueryDict());
            return query;
        }



        public void LoadEquiment()
        {

        }

        private Dictionary<string, string> CreateUpdateQueryDict()
        {
            Dictionary<string, string> query = new Dictionary<string, string>();
            try
            {
                if (Equipment != null)
                {
                    query.Add(Equipment.Get_Type(), Equipment.GetID());
                }
                if (CertType != null)
                {
                    query.Add("Cert_type", CertType.GetID().ToString());
                }
                if (Suplier != null)
                {
                    query.Add("suplier", Suplier.GetID());
                }
                if (Approver != null)
                {
                    query.Add("Approved", Approver.GetID());
                }
                if (CompDate != null)
                {
                    query.Add("completion_date", CompDate);
                }
                if(Freq != 0.0)
                {
                    query.Add("frequncey", FreqCalc.FreqCalculator(Freq, period).ToString());
                }
                if(Renew != null)
                {
                    query.Add("renew",Renew);
                }
                return query;

            }
            catch (Exception ex)
            {

                MessageBox.Show($"Error in Parseing DbItems to Query \r\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");
                return null;

            }


        }

        private string GetCompletionDate(DateTime compdate)
        {
            try
            {
                
                string fromatatedcompdate = compdate.ToString("yyyy-MM-dd");
                return (fromatatedcompdate);
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Error in  Date time Conversion \r\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");
                return null;

            }



        }

        public Dictionary<string, string> CreateNewQueryDict()
        {
            Dictionary<string, string> query = new Dictionary<string, string>();
            try
            {


                query.Add(Equipment.Get_Type(), Equipment.GetID());
                query.Add("Cert_type", CertType.GetID());
                query.Add("ID", RefNo);
                query.Add("reference_no", RefNo);
                query.Add("suplier", Suplier.GetID());
                query.Add("Approved", Approver.GetID());
                query.Add("frequncey", Freq.ToString());
                query.Add("completion_date", CompDate);

                Result result = new Result();
                
                query = result.SetResultsFromDict(query);


                return query;
            }

            catch (Exception ex)
            {

                MessageBox.Show($"Error in Parseing DbItems to Query \r\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");
                return null;

            }
        }
    }
}
