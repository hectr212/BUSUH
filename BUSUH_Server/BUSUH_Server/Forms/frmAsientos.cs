using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUSUH_Server.Models;

namespace BUSUH_Server.Forms
{
    public partial class frmAsientos : Form
    {
        private Viaje viaje;

        public frmAsientos(Viaje v)
        {
            InitializeComponent();
            viaje = v;
        }

        private void frmAsientos_Load(object sender, EventArgs e)
        {
            int total = 67;
            int ancho = 40;
            int alto = 40;
            int margen = 5;
            int columnas = 7;

            for (int i = 0; i < total; i++)
            {
                int fila = i / columnas;
                int col = i % columnas;

                Button btnAsiento = new Button
                {
                    Width = ancho,
                    Height = alto,
                    Left = col * (ancho + margen),
                    Top = fila * (alto + margen),
                    Text = (i + 1).ToString(),
                    Tag = i,
                    BackColor = viaje.Asientos[i] ? Color.Red : Color.LightGreen
                };

                btnAsiento.Click += BtnAsiento_Click;

                pnlAsientos.Controls.Add(btnAsiento);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void BtnAsiento_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int idx = (int)btn.Tag;

            if (viaje.Asientos[idx])
            {
                // Asiento ocupado, preguntar si quiere liberarlo
                var result = MessageBox.Show(
                    "Este asiento está ocupado. ¿Desea liberarlo?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No) return;

                viaje.Asientos[idx] = false;
                btn.BackColor = Color.LightGreen;
            }
            if (!viaje.Asientos[idx] && viaje.Asientos.Count(a => a) >= viaje.Capacidad)
            {
                MessageBox.Show("Todos los asientos están ocupados. No se pueden hacer más reservas.");
                return;
            }
            else
            {
                // Asiento libre, preguntar si quiere reservarlo
                var result = MessageBox.Show(
                    "¿Desea reservar este asiento?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No) return;

                viaje.Asientos[idx] = true;
                btn.BackColor = Color.Red;
            }

            // Recalcular capacidad disponible
            viaje.CapacidadDisponible = viaje.Asientos.Count(a => !a);
        }
    }
}
