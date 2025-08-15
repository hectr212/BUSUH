using BUSUH_Server.Forms;
using BUSUH_Server.Models;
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
    public partial class frmMantenimientoViajes : Form
    {
        private List<Viaje> viajes = new List<Viaje>();

        public frmMantenimientoViajes()
        {
            InitializeComponent();
        }

        private void frmMantenimientoViajes_Load(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void ActualizarGrid()
        {
            dgvViajes.DataSource = null;

            // Crear una lista anónima para mostrar solo lo necesario
            dgvViajes.DataSource = viajes.Select(v => new
            {
                v.Codigo,
                v.Descripcion,
                v.Salida,
                v.Llegada,
                v.Costo,
                v.CapacidadDisponible
            }).ToList();
        }


        private void btnGrabar_Click(object sender, EventArgs e)
        {
            Viaje nuevo = new Viaje
            {
                Codigo = txtCodigo.Text,
                Descripcion = txtDescripcion.Text,
                Salida = cmbTerminalSalida.SelectedItem?.ToString(),
                Llegada = cmbTerminalLlegada.SelectedItem?.ToString(),
                Capacidad = 67,
                Costo = decimal.Parse(txtCosto.Text)
            };

            viajes.Add(nuevo);
            ActualizarGrid();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvViajes.SelectedRows.Count > 0)
            {
                Viaje seleccionado = (Viaje)dgvViajes.SelectedRows[0].DataBoundItem;
                viajes.Remove(seleccionado);
                ActualizarGrid();
                LimpiarCampos();
                btnEliminar.Enabled = false;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            btnEliminar.Enabled = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtDescripcion.Clear();
            cmbTerminalSalida.SelectedIndex = -1;
            cmbTerminalLlegada.SelectedIndex = -1;
            txtCosto.Clear();
        }

        private void cmbTerminalSalida_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTerminalSalida.SelectedItem != null)
            {
                if (cmbTerminalSalida.SelectedItem.ToString() == "San José")
                {
                    cmbTerminalLlegada.SelectedItem = "El Coco";
                }
                else if (cmbTerminalSalida.SelectedItem.ToString() == "El Coco")
                {
                    cmbTerminalLlegada.SelectedItem = "San José";
                }
            }
        }

        private void dgvViajes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Viaje seleccionado = (Viaje)dgvViajes.Rows[e.RowIndex].DataBoundItem;

                txtCodigo.Text = seleccionado.Codigo;
                txtDescripcion.Text = seleccionado.Descripcion;
                cmbTerminalSalida.SelectedItem = seleccionado.Salida;
                cmbTerminalLlegada.SelectedItem = seleccionado.Llegada;
                txtCosto.Text = seleccionado.Costo.ToString();

                btnEliminar.Enabled = true;
            }
        }

        private void btnVerAsientos_Click(object sender, EventArgs e)
        {
            if (dgvViajes.SelectedRows.Count > 0)
            {
                Viaje seleccionado = (Viaje)dgvViajes.SelectedRows[0].DataBoundItem;
                frmAsientos f = new frmAsientos(seleccionado);
                f.ShowDialog();
                ActualizarGrid(); // Refresca la capacidad disponible
            }
            else
            {
                MessageBox.Show("Seleccione un viaje primero.");
            }
        }
    }
}
