using BUSUH_Server.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BUSUH_Server
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnTerminales_Click(object sender, EventArgs e)
        {
            frmMantenimientoTerminales terminalesForm = new frmMantenimientoTerminales();
            terminalesForm.ShowDialog();
        }

        private void btnViajes_Click(object sender, EventArgs e)
        {
            frmMantenimientoViajes viajesForm = new frmMantenimientoViajes();
            viajesForm.ShowDialog();
        }

        private void btnSocket_Click(object sender, EventArgs e)
        {
            frmSocketServer socketForm = new frmSocketServer();
            socketForm.ShowDialog();
        }
    }
}
