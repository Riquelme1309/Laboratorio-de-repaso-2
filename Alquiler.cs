using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio_de_repaso__2
{
    internal class Alquiler
    {
        int nitClientee;
        String placaVehiculoo;
        DateTime fechaAlquiler;
        DateTime fechaDevolucion;
        int KilometrajeRecorrido;

        public int NitClientee { get => nitClientee; set => nitClientee = value; }
        public string PlacaVehiculo { get => placaVehiculoo; set => placaVehiculoo = value; }
        public DateTime FechaAlquiler { get => fechaAlquiler; set => fechaAlquiler = value; }
        public DateTime FechaDevolucion { get => fechaDevolucion; set => fechaDevolucion = value; }
        public int KilometrajeRecorridoo { get => KilometrajeRecorrido; set => KilometrajeRecorrido = value; }
    }
}
