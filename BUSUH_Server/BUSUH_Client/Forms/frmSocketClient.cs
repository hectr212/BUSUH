using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUSUH_Client.Forms;
using BUSUH_Client.Models;
using Newtonsoft.Json;

namespace BUSUH_Client
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Registrar eventos una sola vez
            this.Load += Form1_Load;
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            try
            {
                using (TcpClient cliente = new TcpClient("127.0.0.1", 5000))
                {
                    var stream = cliente.GetStream();

                    byte[] datos = Encoding.UTF8.GetBytes(txtMensaje.Text);
                    stream.Write(datos, 0, datos.Length);

                    byte[] buffer = new byte[2048];
                    int bytesLeidos = stream.Read(buffer, 0, buffer.Length);
                    string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesLeidos);

                    lstMensajes.Items.Add("Servidor: " + respuesta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en cliente: " + ex.Message);
            }
        }

        private void btnCargarViajes_Click(object sender, EventArgs e)
        {
            CargarViajes();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Registrar el doble clic una sola vez
            dgvViajes.CellDoubleClick -= dgvViajes_CellDoubleClick;
            dgvViajes.CellDoubleClick += dgvViajes_CellDoubleClick;

            // Cargar viajes al abrir
            CargarViajes();
        }

        private void dgvViajes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var viajeSel = dgvViajes.Rows[e.RowIndex].DataBoundItem as Viaje;
            if (viajeSel == null)
            {
                MessageBox.Show("No se pudo obtener el viaje seleccionado.");
                return;
            }

            using (var frm = new frmAsientosCliente(viajeSel))
            {
                frm.ShowDialog();
            }
        }

        private void trmActualizar_Tick(object sender, EventArgs e)
        {
            CargarViajes();
        }

        private void CargarViajes()
        {
            try
            {
                using (TcpClient cliente = new TcpClient("127.0.0.1", 5000))
                {
                    var stream = cliente.GetStream();

                    // Enviar solicitud
                    byte[] datos = Encoding.UTF8.GetBytes("GET_VIAJES");
                    stream.Write(datos, 0, datos.Length);

                    // Leer toda la respuesta por si supera el tamaño del buffer
                    var sb = new StringBuilder();
                    byte[] buffer = new byte[8192];
                    int bytesLeidos;
                    do
                    {
                        bytesLeidos = stream.Read(buffer, 0, buffer.Length);
                        if (bytesLeidos > 0)
                            sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesLeidos));
                    } while (stream.DataAvailable);

                    string json = sb.ToString();

                    // Deserializar JSON
                    List<Viaje> viajes = JsonConvert.DeserializeObject<List<Viaje>>(json) ?? new List<Viaje>();

                    // Mostrar en DataGridView
                    dgvViajes.AutoGenerateColumns = true;
                    dgvViajes.DataSource = null;
                    dgvViajes.DataSource = viajes;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar viajes: " + ex.Message);
            }
        }
    }
}
