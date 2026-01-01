using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cal_db_app;
using Microsoft.Office.Interop.Excel;

namespace Sen_load
{
    public partial class SensorLoadForm : Form
    {
        /// <summary>
        /// Form used to select an Excel workbook and import calibration results,
        /// correction factors and SN factors into the database via <see cref="DbConn"/>.
        /// </summary>
       private WorkBook wbook;
       private DbConn db;
        private Result results;
        /// <summary>
        /// Create the import form with a shared database connection.
        /// </summary>
        /// <param name="db">Shared <see cref="DbConn"/> instance used to execute SQL.</param>
        public SensorLoadForm(DbConn db
            )
        {
            InitializeComponent();
            wbook = new WorkBook();
            this.db = db;
        }
        
        public void OpenFileDialogForm()
        {
            this.openFileDialog1 = new OpenFileDialog()
            {
                FileName = "Select a  file",
                //Filter = "Text files (*.txt)|*.txt",
                Title = "Open Excel file"
            };
        }

        private async void LoadCorrection(string tableName)
        {
            int i = 1;
            if (CorrectionCheckBox.Checked)
            {
                foreach (var result in await wbook.GetResults(1, 2))
                {
                    results.SetResults(await wbook.GetColumns(1, 1), result);

                    foreach (var v in results.Results)
                    {



                        string query = QueryBuilder.InsertInto(tableName, v);

                        db.input = query;

                        deBugTextBox.Text += $"Query No {i}:{query}" + "\r\n";
                        i++;
                        await db.InsertQuery();



                    }


                }
            }


        }

        private async void  loadResult()
        {
            if (ResultCheckBox.Checked)
            {
                int i = 1;
                foreach (var result in await wbook.GetResults(1, 41))
                {
                    results.SetResults(await wbook.GetColumns(1, 40), result);

                    foreach (var v in results.Results)
                    {



                        string query = QueryBuilder.InsertInto("Results", v);

                        db.input = query;

                        deBugTextBox.Text += $"Query No {i}:{query}" + "\r\n";
                        i++;
                        await db.InsertQuery();

                    }


                }
            }

        }

        private async void loadSNFactors()
        {
            if (SnFactorCheckBox.Checked)
            {
                int i = 1;
                foreach (var result in await wbook.GetResults(1, 2))
                {
                    results.SetResults(await wbook.GetColumns(1, 1), result);

                    foreach (var v in results.Results)
                    {



                        string query = QueryBuilder.InsertInto("sn_factor", v);

                        db.input = query;

                        deBugTextBox.Text += $"Query No {i}:{query}" + "\r\n";
                        i++;
                        await db.InsertQuery();

                    }


                }
            }

        }

        private async void selectButton_Click(object sender, EventArgs e)
        {


            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    deBugTextBox.Clear();
                    deBugTextBox.Text = $"File : {openFileDialog1.FileName} \r\n";
                    results = new Result();
                    var filePath = openFileDialog1.FileName;
                   await wbook.OpenDoc(filePath);
                    LoadCorrection("corr_fac");
                    loadResult();
                    loadSNFactors();
                    //Get the corrections Data
                    wbook.CloseWorkBook();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"\nError message: {ex.Message}\n\n" +
                    $"Details:\n\n{ex.StackTrace}");
                    wbook.CloseWorkBook();
                }
            }
        }


    }
}
