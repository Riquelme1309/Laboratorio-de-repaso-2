using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio_de_repaso__2
{
    internal class Reporte
    {
        int nitCliente;
        String nombreCliente;
        String placa;
        String marca;
        DateTime fechaAlquiler;
        DateTime fechaDevolucion;
        int kmRecorrido;
        Decimal totalPagar;

        public int NitCliente { get => nitCliente; set => nitCliente = value; }
        public string NombreCliente { get => nombreCliente; set => nombreCliente = value; }
        public string Placa { get => placa; set => placa = value; }
        public string Marca { get => marca; set => marca = value; }
        public DateTime FechaAlquiler { get => fechaAlquiler; set => fechaAlquiler = value; }
        public DateTime FechaDevolucion { get => fechaDevolucion; set => fechaDevolucion = value; }
        public int KmRecorrido { get => kmRecorrido; set => kmRecorrido = value; }
        public decimal TotalPagar { get => totalPagar; set => totalPagar = value; }
    }
}
