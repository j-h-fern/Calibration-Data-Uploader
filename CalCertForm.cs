using Cal_db_app;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sen_load
{
    public partial class CalCertForm : Form
    {
        private DbConn db;
        private Dictionary<string, IdbItem> EquipmentToLoad = new Dictionary<string, IdbItem> { };
        private Dictionary<string, IdbItem> CertTypeToLoad = new Dictionary<string, IdbItem> { };
        private Dictionary<string, IdbItem> suplierToLoad = new Dictionary<string, IdbItem> { };
        private Dictionary<string, IdbItem> AproverToLoad = new Dictionary<string, IdbItem>{};
        private  Dictionary<string, IdbItem> RefNos = new Dictionary<string, IdbItem> { };
        public CalCertForm(DbConn _db)
        {
            InitializeComponent();
            db = _db;


            LoadRefNos();
            GetEquipment();
            GetDbItemForComboBox("SELECT id, cert_type FROM cert_type;", CertTypeToLoad, CertTypeListBox);
            GetDbItemForComboBox("SELECT id, s_name FROM suplier where Calibration_suplier = true ;", suplierToLoad, SuplierListBox);
            GetDbItemForComboBox("SELECT id, f_name FROM Aprover;", AproverToLoad, AproverListBox);
           


        }

        private void WriteToDebug(string msg)
        {
            DeBugTextBox.Text = msg;
        }

        private async void DeBugClick(object sender, EventArgs e)
        {



            string snToUpdate = await GetPreviousCertSN();
            WriteToDebug(RenewPreviousCertificate(snToUpdate));
            

            
        }

        private  async void UploadCert(object sender, EventArgs e)
        {
            try
            {
                if (UpdatePreviousCheckBox.Checked)
                {
                    string snToUpdate = await GetPreviousCertSN();
                    WriteToDebug(RenewPreviousCertificate(snToUpdate));
                }
                CalCert cert = CreateNewCert();
                
                db.input = QueryBuilder.InsertInto("cal_cert", cert.CreateNewQueryDict());
                await db.InsertQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");
                

            }

        }

        //This Function Get the SN for the current calibration Certificate 
        private  async Task <string> GetPreviousCertSN()
        {
            try
            {
                string query;
                //Due to the formating of ID need to check if it requieres string or int format for the query 
                if (EquipmentToLoad[EquipListBox.Text].Get_Type() == "provers" || EquipmentToLoad[EquipListBox.Text].Get_Type() == "reference_meters")
                {
                     query = $"SELECT c.id FROM cal_cert as c INNER JOIN {EquipmentToLoad[EquipListBox.Text].Get_Type()} as t ON c.{EquipmentToLoad[EquipListBox.Text].Get_Type()} = t.id " +
                        $"WHERE t.id = \'{EquipmentToLoad[EquipListBox.Text].GetID()}\' AND c.renew = false";
                }
                else
                {
                    query = $"SELECT c.id FROM cal_cert as c INNER JOIN {EquipmentToLoad[EquipListBox.Text].Get_Type()} as t ON c.{EquipmentToLoad[EquipListBox.Text].Get_Type()} = t.id " +
                    $"WHERE t.id = {EquipmentToLoad[EquipListBox.Text].GetID()} AND c.renew = false";
                }

                ItemLoader loader = new ItemLoader(db);

                List<string[]> PreviousCert = await loader.LoadDbItem(query);
                if (PreviousCert.Count() == 1)
                {
                    string result = PreviousCert[0][0];
                    return result;
                }
                else
                {
                    throw new Exception($"Multiple Non Renewed Certificates Found");
                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");
                return null;

            }
        }

        private string RenewPreviousCertificate(string refNo)
        {
            try
            {
                CalCert cert = new CalCert(refNo);
                cert.RenewCert();
                db.input = cert.updateCert();
                db.InsertQuery();

                return cert.updateCert();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");
                return null;

            }
        }

        
            

        public async void GetEquipment()
        {
            ItemLoader loader = new ItemLoader(db);
            
           
               try
               {

                    await loader.LoadProvers(EquipmentToLoad);
                    await loader.LoadTestEquips(EquipmentToLoad);
                    await loader.LoadSensorRefs(EquipmentToLoad);
                    await loader.LoadRefMeters(EquipmentToLoad);

                LoadComboBox(EquipListBox, EquipmentToLoad);


                }




               catch (Exception ex)
               {
                   MessageBox.Show($"\nError message: {ex.Message}\r\n" +
                   $"Details:\n\n{ex.StackTrace}");
                   

               }

          
            
        }



        public async void GetDbItemForComboBox(string query, Dictionary<string,IdbItem> dict, ComboBox comboBox)
        {
            ItemLoader loader = new ItemLoader(db);
            try
            {
                await loader.GetDBItem(dict, query);

                LoadComboBox(comboBox, dict);


            }
            catch (Exception ex)
            {
                MessageBox.Show($"\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");


            }



        }




        

        private CalCert CreateNewCert()
        {
           
            try
            {
                if (RefNos.ContainsKey(RefNoBox.Text)) throw new Exception($" NON UNIQUE reference number{RefNoBox.Text}");

                CalCert cert = new CalCert(this.RefNoBox.Text, this.EquipmentToLoad[EquipListBox.Text], CertTypeToLoad[CertTypeListBox.Text], suplierToLoad[SuplierListBox.Text],
                    AproverToLoad[AproverListBox.Text], GetCompletionDate(), FreqCalc.FreqCalculator(float.Parse(FreqBox.Text), CheckPeriod()));




                return cert;
            }

            catch (Exception ex)
            {

                MessageBox.Show($"Error in Parseing DbItems to Query \r\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");
                return null;

            }





        }

        private string GetCompletionDate()
        {
            
                DateTime compdate = CompletionDateSelector.Value;
                string fromatatedcompdate = compdate.ToString("yyyy-MM-dd");

            return (fromatatedcompdate);

        }

        private string CheckPeriod()
        {
            if (YearsRadioButton.Checked)
            {
                return ("years");
            }
            if (MonthsRadioButton.Checked)
            {
                return ("months");
            }

            else
            {
                MessageBox.Show("Select time scale for calibration frequency ");
                return null;
            }
        }

        private async void LoadRefNos()
        {
            ItemLoader loader = new ItemLoader(db);
            try
            {
                loader.SetRefNo(await loader.LoadDbItem("SELECT ID FROM cal_cert ;"));
                foreach (var item in loader.GetEquipment())
                {

                    RefNos.Add(item.Key, item.Value);

                }




            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in Loading Reference Number List \r\nError message: {ex.Message}\r\n" +
                $"Details:\n\n{ex.StackTrace}");


            }
        }




            private void LoadComboBox(ComboBox comboBox, Dictionary<string, IdbItem> value)
                {
                    try
                    {
                        comboBox.Items.Clear();
                        comboBox.DataSource = new BindingSource(value, null);
                        comboBox.DisplayMember = "Key";
                        comboBox.ValueMember = "Key";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"\nError message: {ex.Message}\r\n" +
                        $"Details:\r\n{ex.StackTrace}");


                    }


                }




        private void AproverListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CertTypeListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
