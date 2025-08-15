using BUSUH_Client.Models;
using Newtonsoft.Json;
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

namespace BUSUH_Client.Forms
{
    public partial class frmAsientosCliente : Form
    {
        private Viaje viaje;

        public frmAsientosCliente()
        {
            InitializeComponent();
            this.Load += frmAsientosCliente_Load;
        }

        public frmAsientosCliente(Viaje v) : this()
        {
            viaje = v;
        }

        private void frmAsientosCliente_Load(object sender, EventArgs e)
        {
            // 🔹 1. Intentar cargar la versión más reciente del viaje desde el servidor
            try
            {
                using (TcpClient cliente = new TcpClient("127.0.0.1", 5000))
                {
                    var stream = cliente.GetStream();

                    // Enviar comando para obtener un viaje específico
                    byte[] datos = Encoding.UTF8.GetBytes("GET_VIAJE" + viaje.Codigo);
                    stream.Write(datos, 0, datos.Length);

                    // Recibir respuesta
                    byte[] buffer = new byte[8192];
                    int bytesLeidos = stream.Read(buffer, 0, buffer.Length);
                    string json = Encoding.UTF8.GetString(buffer, 0, bytesLeidos);

                    if (!json.StartsWith("VIAJE_NO_ENCONTRADO"))
                    {
                        var actualizado = JsonConvert.DeserializeObject<Viaje>(json);
                        if (actualizado != null)
                            viaje = actualizado; // Reemplazar por la versión más reciente
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo actualizar el viaje: " + ex.Message);
            }

            // 🔹 2. Dibujar los asientos con la información actualizada
            int total = 67;
            int ancho = 40;
            int alto = 40;
            int margen = 5;
            int columnas = 7;

            for (int i = 0; i < total; i++)
            {
                int fila = i / columnas;
                int col = i % columnas;

                Button btnAsiento = new Button();
                btnAsiento.Width = ancho;
                btnAsiento.Height = alto;
                btnAsiento.Left = col * (ancho + margen);
                btnAsiento.Top = fila * (alto + margen);
                btnAsiento.Text = (i + 1).ToString();
                btnAsiento.Tag = i;

                // Color según estado
                btnAsiento.BackColor = viaje.Asientos[i] ? Color.Red : Color.LightGreen;

                btnAsiento.Click += BtnAsiento_Click;

                pnlAsientos.Controls.Add(btnAsiento); // Usar un panel en el formulario
            }
        }

        private void BtnAsiento_Click(object sender, EventArgs e)
        {
            if (viaje == null || viaje.Asientos == null) return;

            var btn = (Button)sender;
            int idx = (int)btn.Tag;

            bool ocupado = viaje.Asientos[idx];
            string pregunta = ocupado ? "¿Liberar este asiento?" : "¿Reservar este asiento?";

            if (MessageBox.Show(pregunta, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                viaje.Asientos[idx] = !ocupado;
                btn.BackColor = viaje.Asientos[idx] ? Color.Red : Color.LightGreen;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                using (TcpClient cliente = new TcpClient("127.0.0.1", 5000))
                {
                    var stream = cliente.GetStream();

                    // Serializar el viaje actualizado
                    string json = JsonConvert.SerializeObject(viaje);

                    // Enviar comando + JSON
                    byte[] datos = Encoding.UTF8.GetBytes("UPDATE_VIAJE" + json);
                    stream.Write(datos, 0, datos.Length);

                    // Recibir confirmación
                    byte[] buffer = new byte[1024];
                    int bytesLeidos = stream.Read(buffer, 0, buffer.Length);
                    string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesLeidos);

                    MessageBox.Show("Servidor: " + respuesta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cambios: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
