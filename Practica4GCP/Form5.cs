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
    public partial class Form5 : Form
    {
        private PracticaGCPEntities _context;
        public Form5()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cargarDatos()
        {
            var listaProveedores = _context.Proveedores
                  .Select(p => new {
                      ProveedorID = p.ProveedorID,
                      NombreProveedor = p.NombreProveedor,
                      Telefono = p.Telefono,
                      CorreoElectronico = p.CorreoElectronico,
                  }).ToList();

            dgProveedores.DataSource = listaProveedores;
        }

        private void Proveedores_Load(object sender, EventArgs e)
        {
            _context = new PracticaGCPEntities();
            this.cargarDatos();
        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProveedorID.Text))
            {
                MessageBox.Show("El ID está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(txtNombreProveedor.Text))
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

            Proveedores proveedores = new Proveedores()
            {
                ProveedorID = Convert.ToInt32(txtProveedorID.Text),
                NombreProveedor = txtNombreProveedor.Text,
                Telefono = txtTelefono.Text,
                CorreoElectronico = txtCorreoElectronico.Text,
            };

            _context.Proveedores.Add(proveedores);

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha insertado el Proveedor en la base de datos.");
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

            int proveedorID = Convert.ToInt32(txtID.Text);

            Proveedores proveedores = _context.Proveedores.FirstOrDefault(q => q.ProveedorID.Equals(proveedorID));
            if (proveedores == null)
            {
                MessageBox.Show("Proveedor no existe.");
                return;
            }

            _context.Proveedores.Remove(proveedores);
            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha eliminado el proveedor en la base de datos.");
            }

            this.cargarDatos();
        }

        private void Actualizar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(ActualizarProveedorID.Text))
            {
                MessageBox.Show("El ID está incorrecto o vacio.");
                return;
            }


            if (string.IsNullOrEmpty(ActualizarNombreProveedor.Text))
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

            int proveedorID = Convert.ToInt32(ActualizarProveedorID.Text);

            Proveedores proveedores = _context.Proveedores.FirstOrDefault(q => q.ProveedorID.Equals(proveedorID));
            if (proveedores == null)
            {
                MessageBox.Show("Proveedor no existe.");
                return;
            }


            proveedores.NombreProveedor = ActualizarNombreProveedor.Text;
            proveedores.Telefono = ActualizarTelefono.Text;
            proveedores.CorreoElectronico = ActualizarCorreoElectronico.Text;
            proveedores.ProveedorID = Convert.ToInt32(ActualizarProveedorID.Text);

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha actualizado el proveedor en la base de datos.");
            }

            this.cargarDatos();

        }

        private void Cargar_Click(object sender, EventArgs e)
        {
            this.cargarDatos();
        }
    }
}
