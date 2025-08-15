using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using BUSUH_Server.Models;

namespace BUSUH_Server.Forms
{

    public partial class frmSocketServer : Form
    {
        private TcpListener servidor;
        private Thread hiloServidor;
        private List<Viaje> viajes = new List<Viaje>();

        public frmSocketServer()
        {
            InitializeComponent();

            // Cargar viajes iniciales
            viajes.Add(new Viaje
            {
                Codigo = "V001",
                Descripcion = "San José - El Coco",
                Salida = "San José",
                Llegada = "El Coco",
                Capacidad = 67,
                Costo = 5000,
                CapacidadDisponible = 67,
                Asientos = new bool[67]
            });

            viajes.Add(new Viaje
            {
                Codigo = "V002",
                Descripcion = "El Coco - San José",
                Salida = "El Coco",
                Llegada = "San José",
                Capacidad = 67,
                Costo = 5000,
                CapacidadDisponible = 67,
                Asientos = new bool[67]
            });
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            hiloServidor = new Thread(IniciarServidor);
            hiloServidor.IsBackground = true;
            hiloServidor.Start();
            lstMensajes.Items.Add("Servidor iniciado...");
        }

        private void IniciarServidor()
        {
            try
            {
                servidor = new TcpListener(IPAddress.Any, 5000);
                servidor.Start();

                while (true)
                {
                    var cliente = servidor.AcceptTcpClient();
                    var stream = cliente.GetStream();

                    // Leer todo el mensaje (por si el JSON es grande)
                    var sb = new StringBuilder();
                    byte[] buffer = new byte[8192];
                    int bytesLeidos;
                    do
                    {
                        bytesLeidos = stream.Read(buffer, 0, buffer.Length);
                        sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesLeidos));
                    }
                    while (stream.DataAvailable);

                    string mensaje = sb.ToString();

                    if (mensaje == "GET_VIAJES")
                    {
                        string json = JsonConvert.SerializeObject(viajes);
                        byte[] respuesta = Encoding.UTF8.GetBytes(json);
                        stream.Write(respuesta, 0, respuesta.Length);
                    }
                    else if (mensaje.StartsWith("UPDATE_VIAJE"))
                    {
                        // Extraer JSON y deserializar
                        string jsonViaje = mensaje.Substring("UPDATE_VIAJE".Length);
                        var viajeModificado = JsonConvert.DeserializeObject<Viaje>(jsonViaje);

                        if (viajeModificado != null)
                        {
                            // Buscar viaje original y actualizar asientos
                            var original = viajes.FirstOrDefault(v => v.Codigo == viajeModificado.Codigo);
                            if (original != null)
                            {
                                original.Asientos = viajeModificado.Asientos;
                                original.CapacidadDisponible = viajeModificado.Asientos.Count(a => !a);
                            }
                        }

                        byte[] respuesta = Encoding.UTF8.GetBytes("VIAJE_ACTUALIZADO");
                        stream.Write(respuesta, 0, respuesta.Length);
                    }
                    else
                    {
                        byte[] respuesta = Encoding.UTF8.GetBytes("Comando no reconocido");
                        stream.Write(respuesta, 0, respuesta.Length);
                    }

                    cliente.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en servidor: " + ex.Message);
            }
        }
    }
}
