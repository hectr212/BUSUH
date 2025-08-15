using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUSUH_Server.Models
{
    public class Viaje
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string Salida { get; set; }
        public string Llegada { get; set; }
        public int Capacidad { get; set; }
        public decimal Costo { get; set; }
        public int CapacidadDisponible { get; set; }
        public bool[] Asientos { get; set; } 

        public Viaje()
        {
            Asientos = new bool[67];
            Capacidad = 67;
            CapacidadDisponible = Capacidad;
        }
    }
}

