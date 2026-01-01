using Cal_db_app;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sen_load
{
    public partial class Main : Form
    {
        /// <summary>
        /// Main MDI window for the application. Hosts child forms such as
        /// `SensorLoadForm` and `CalCertForm` and forwards database connection.
        /// </summary>
        private DbConn _dbConn;
        private CalCertForm _calCertForm;
        private SensorLoadForm _sensorLoadForm;
        /// <summary>
        /// Create the main window with an existing database connection wrapper.
        /// </summary>
        /// <param name="db">Shared <see cref="DbConn"/> instance used by child forms.</param>
        public Main(DbConn db)
        {
            InitializeComponent();
            _dbConn = db;

           
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _sensorLoadForm = new SensorLoadForm(_dbConn) { MdiParent = this };
            _sensorLoadForm.Dock = DockStyle.Right;
            _sensorLoadForm.Show();
        }

        private void windowToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void OpenNewCalCertFrm(object sender, EventArgs e)
        {
            _calCertForm = new CalCertForm(_dbConn) { MdiParent = this };
            _calCertForm.Dock = DockStyle.Right;
            _calCertForm.Show();



        }

        private void OpenAddResultsAndCorrections(object sender, EventArgs e)
        {



            _sensorLoadForm = new SensorLoadForm(_dbConn) { MdiParent = this };
            _sensorLoadForm.Dock = DockStyle.Right;
            _sensorLoadForm.Show();



        }


    }
}
