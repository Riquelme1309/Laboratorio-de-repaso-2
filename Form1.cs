using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio_de_repaso__2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<Cliente> listaClientes = new List<Cliente>();
        List<Vehiculo> listaVehiculos = new List<Vehiculo>();
        List<Alquiler> listaAlquileres = new List<Alquiler>();

        private void LeerCliente()
        {
            string fileName = @"Cliente.txt";

            FileStream stream = new FileStream(@"Cliente.txt", FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);

            while (reader.Peek() > -1)
            {
                Cliente cliente = new Cliente();
                cliente.Nit = Convert.ToInt16 (reader.ReadLine());
                cliente.Nombre = reader.ReadLine();
                cliente.Direccion = reader.ReadLine();

                listaClientes.Add(cliente);
            }
            reader.Close();
        }
        private void GuardarCliente()
        {
            FileStream stream = new FileStream(@"Cliente.txt", FileMode.Create, FileAccess.Write);
            StreamWriter writer = new StreamWriter(stream);

            foreach (var cliente in listaClientes)
            {
                writer.WriteLine(cliente.Nit);
                writer.WriteLine(cliente.Nombre);
                writer.WriteLine(cliente.Direccion);   
            }
            writer.Close();

        }

        private void MostrarCliente()
        {
            dataGridViewCliente.DataSource = null;
            dataGridViewCliente.DataSource = listaClientes;
        }


        private void LeerVehiculo()
        {
            string fileName = @"Vehiculo.txt";

            FileStream stream = new FileStream(@"Vehiculo.txt", FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);

            while (reader.Peek() > -1)
            {
                Vehiculo vehiculo = new Vehiculo();
                vehiculo.Placa = reader.ReadLine();
                vehiculo.Marca = reader.ReadLine();
                vehiculo.Modelo = Convert.ToInt16(reader.ReadLine());
                vehiculo.Color = reader.ReadLine();
                vehiculo.KilometrajePrecio1 = Convert.ToInt16(reader.ReadLine());

                listaVehiculos.Add(vehiculo);
            }
            reader.Close();
        }

        private void GuardarVehiculo()
        {
            FileStream stream = new FileStream(@"Vehiculo.txt", FileMode.Create, FileAccess.Write);
            StreamWriter writer = new StreamWriter(stream);

            foreach (var vehiculo in listaVehiculos)
            {
               writer.WriteLine(vehiculo.Placa);
               writer.WriteLine(vehiculo.Marca);
               writer.WriteLine(vehiculo.Modelo);
               writer.WriteLine(vehiculo.Color);
               writer.WriteLine(vehiculo.KilometrajePrecio1);
            }
            writer.Close();

        }

        private void MostrarVehiculo()
        {
            dataGridViewVehiculos.DataSource = null;
            dataGridViewVehiculos.DataSource = listaVehiculos;
        }

        private void GuardarReporte()
        {

        }

        private void buttonCliente_Click(object sender, EventArgs e)
        {

            Cliente cliente = new Cliente();
            cliente.Nit = Convert.ToInt16(textBoxNit.Text);
            cliente.Nombre = textBoxNombre.Text;
            cliente.Direccion = textBoxDireccion.Text;

            listaClientes.Add(cliente);

            MostrarCliente();
            GuardarCliente();
        }


        private void buttonGuardarVehiculo_Click(object sender, EventArgs e)
        {
            Vehiculo vehiculo = new Vehiculo();
            vehiculo.Placa = textBoxPlaca.Text;
            vehiculo.Marca = textBoxMarca.Text;
            vehiculo.Modelo = Convert.ToInt16 (textBoxModelo.Text);
            vehiculo.Color = textBoxColor.Text;
            vehiculo.KilometrajePrecio1 = Convert.ToInt16 (numericUpDownPrecioKilometro.Text);

            listaVehiculos.Add(vehiculo);

            MostrarVehiculo();
            GuardarVehiculo();
        }

        private void buttonRegistrarAlquiler_Click(object sender, EventArgs e)
        {
            Alquiler alquiler = new Alquiler();
            alquiler.NitClientee = Convert.ToInt16 (textBoxNitAlquiler.Text);
            alquiler.PlacaVehiculo = textBoxPlacaAlquiler.Text;
            alquiler.FechaAlquiler = Convert.ToDateTime (dateTimePickerFechaAlquiler.Text);
            alquiler.FechaDevolucion = Convert.ToDateTime(dateTimePickerFechaDevolucion.Text);
            alquiler.KilometrajeRecorridoo = Convert.ToInt16 (numericUpDownKmRecorrido.Text);

            listaAlquileres.Add(alquiler);

            MessageBox.Show ("Alquiler registrado correctamente");
        }

        private void buttonReporte_Click(object sender, EventArgs e)
        {
            List<Reporte> listaReporte = new List<Reporte>();

            foreach (var alquiler in listaAlquileres)
            {
                Cliente cliente = listaClientes.Find(c => c.Nit == alquiler.NitClientee);

                Vehiculo vehiculo = listaVehiculos.Find(v => v.Placa == alquiler.PlacaVehiculo);

                if (cliente != null && vehiculo != null)
                {
                    Reporte r = new Reporte();

                    r.NitCliente = cliente.Nit;
                    r.NombreCliente = cliente.Nombre;
                    r.Placa = vehiculo.Placa;
                    r.Marca = vehiculo.Marca;
                    r.FechaAlquiler = alquiler.FechaAlquiler;
                    r.FechaDevolucion = alquiler.FechaDevolucion;
                    r.KmRecorrido = alquiler.KilometrajeRecorridoo;

                    r.TotalPagar = alquiler.KilometrajeRecorridoo * vehiculo.KilometrajePrecio1;

                    listaReporte.Add(r);
                }
            }

            dataGridViewReporte.DataSource = null;
            dataGridViewReporte.DataSource = listaReporte;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists("Vehiculo.txt"))
            {
                LeerVehiculo();
            }

            if (File.Exists("Cliente.txt"))
            {
                LeerCliente();
            }
            else
            {
                LeerVehiculo();
            }
            
            MostrarCliente();
            MostrarVehiculo();
            
            
        }
    }
}
