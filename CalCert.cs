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
            /// <summary>
            /// Represents a calibration certificate record used to build SQL insert/update
            /// dictionaries. Consumers call <see cref="CreateNewQueryDict"/> or
            /// <see cref="CreateUpdateQueryDict"/> to get field/value mappings.
            /// </summary>
        private IdbItem CertType;
        private IdbItem Suplier;
        private IdbItem Approver;
        private string RefNo;
        private string CompDate;
        private float Freq;
        private string Renew;
        private string period;



            /// <summary>
            /// Construct a <see cref="CalCert"/> with the required reference number and
            /// optional related items.
            /// </summary>
            /// <param name="_refNo">Certificate reference number (primary identifier).</param>
            /// <param name="_equipment">Optional equipment item implementing <see cref="IdbItem"/>.</param>
            /// <param name="_certType">Optional certificate type item.</param>
            /// <param name="_suplier">Optional supplier item.</param>
            /// <param name="_approver">Optional approver item.</param>
            /// <param name="_compDate">Optional completion date string.</param>
            /// <param name="_freq">Optional frequency value (numeric).</param>
            /// <param name="_renew">Whether the certificate should be renewed.</param>
            /// <param name="_period">Frequency period label (e.g. "Years").</param>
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


                /// <summary>
                /// Return the certificate identifier (reference number).
                /// </summary>
                /// <returns>Reference number string.</returns>
        }




                /// <summary>
                /// Return the underlying certificate type identifier via the wrapped <see cref="IdbItem"/>.
                /// </summary>
                /// <returns>Type string from the `CertType` item.</returns>


        public string GetID()
        {
            return RefNo;
                /// <summary>
                /// Set the certificate type on the wrapped `CertType` item.
                /// </summary>
                /// <param name="type">Type value to set.</param>
        }

        public string Get_Type()
        {
            return CertType.Get_Type();
                /// <summary>
                /// Mark this certificate as renewed.
                /// </summary>
                /// <returns>Always returns true after setting the flag.</returns>
        }

        public void SetType(string type)
        {
            this.CertType.SetType(type);
        }
                /// <summary>
                /// Build and return an UPDATE SQL string for this certificate using <see cref="CreateUpdateQueryDict"/>.
                /// </summary>
                /// <returns>SQL UPDATE string.</returns>

        public bool RenewCert()
        {
            this.Renew = true.ToString().ToLower();

            return true;
                /// <summary>
                /// Placeholder for loading equipment details; currently unimplemented.
                /// </summary>
        }



                /// <summary>
                /// Create a dictionary of column->value pairs for an UPDATE operation.
                /// </summary>
                /// <returns>Dictionary of field names and values, or null on error.</returns>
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
                /// <summary>
                /// Format a completion <see cref="DateTime"/> to the database date string format (yyyy-MM-dd).
                /// </summary>
                /// <param name="compdate">Completion date to format.</param>
                /// <returns>Formatted date string, or null on error.</returns>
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
                /// <summary>
                /// Create a dictionary for inserting a new certificate row.
                /// This includes result fields via `Result.SetResultsFromDict`.
                /// </summary>
                /// <returns>Dictionary mapping column names to values or null on error.</returns>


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
