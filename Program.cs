using Cal_db_app;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sen_load
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //DbConn db = new DbConn("Provider = Microsoft.ACE.OLEDB.16.0; Data Source = Z:\\QA\\Laverton GAS\\LN_CAL_DB\\TESTDB\\CAL_DB.accdb");
            DbConn db = new DbConn("Provider = Microsoft.ACE.OLEDB.16.0; Data Source = Z:\\QA\\Laverton GAS\\LN_CAL_DB\\CAL_DB.accdb");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new CalCertForm(db));
            Application.Run(new Main(db));
            //Application.Run(new SensorLoadForm(db));
        }
    }
}
    