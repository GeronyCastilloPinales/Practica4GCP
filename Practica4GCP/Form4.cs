using Practica3GCP.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica3GCP
{
    public partial class Form4 : Form
    {
        private PracticaGCPEntities _context;
        public Form4()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cargarDatos()
        {
            var listaClientes = _context.Clientes
                  .Select(p => new {
                      ClientesID = p.ClientesID,
                      NombreCompleto = p.NombreCompleto,
                      CorreoElectronico = p.CorreoElectronico,
                      Telefono = p.Telefono,
                      Direccion = p.Direccion,
                  }).ToList();

            dgClientes.DataSource = listaClientes;
        }

        private void Clientes_Load(object sender, EventArgs e)
        {
            _context = new PracticaGCPEntities();
            this.cargarDatos();
        }

        private void Agregar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtClienteID.Text))
            {
                MessageBox.Show("El ID está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(txtNombreCompleto.Text))
            {
                MessageBox.Show("El nombre está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(txtCorreoElectronico.Text))
            {
                MessageBox.Show("El Correo está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(txtTelefono.Text))
            {
                MessageBox.Show("El Telefono está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(txtDireccion.Text))
            {
                MessageBox.Show("La Direccion está incorrecto o vacio.");
                return;
            }

            Clientes clientes = new Clientes()
            {
                ClientesID = Convert.ToInt32(txtClienteID.Text),
                NombreCompleto = txtNombreCompleto.Text,
                CorreoElectronico = txtCorreoElectronico.Text,
                Telefono = txtTelefono.Text,
                Direccion = txtDireccion.Text,
            };

            _context.Clientes.Add(clientes);

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha insertado el Cliente en la base de datos.");
            }

            this.cargarDatos();
        }
        

        private void Eliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Debe introducir un ID válido.");
                return;
            }

            int clientesID = Convert.ToInt32(txtID.Text);

            Clientes clientes = _context.Clientes.FirstOrDefault(q => q.ClientesID.Equals(clientesID));
            if (clientes == null)
            {
                MessageBox.Show("Producto no existe.");
                return;
            }

            _context.Clientes.Remove(clientes);
            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha eliminado el cliente en la base de datos.");
            }

            this.cargarDatos();
        }

        private void Actualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ActualizarClienteID.Text))
            {
                MessageBox.Show("El ID está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(ActualizarNombreCompleto.Text))
            {
                MessageBox.Show("El nombre está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(ActualizarCorreoElectronico.Text))
            {
                MessageBox.Show("El Correo está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(ActualizarTelefono.Text))
            {
                MessageBox.Show("El Telefono está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(ActualizarDireccion.Text))
            {
                MessageBox.Show("La Direccion está incorrecto o vacio.");
                return;
            }

            int clientesID = Convert.ToInt32(ActualizarClienteID.Text);

            Clientes clientes = _context.Clientes.FirstOrDefault(q => q.ClientesID.Equals(clientesID));
            if (clientes == null)
            {
                MessageBox.Show("Cliente no existe.");
                return;
            }


            clientes.NombreCompleto = ActualizarNombreCompleto.Text;
            clientes.CorreoElectronico = ActualizarCorreoElectronico.Text;
            clientes.Telefono = ActualizarTelefono.Text;
            clientes.Direccion = ActualizarDireccion.Text;
            clientes.ClientesID = Convert.ToInt32(ActualizarClienteID.Text);

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha actualizado el cliente en la base de datos.");
            }

            this.cargarDatos();
        }

        private void Cargar_Click(object sender, EventArgs e)
        {
            this.cargarDatos();
        }
    }
}
