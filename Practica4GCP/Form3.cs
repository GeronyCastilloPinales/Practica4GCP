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
    public partial class Form3 : Form
    {
        private PracticaGCPEntities _context;
        public Form3()
        {
            InitializeComponent();
        }


        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void cargarDatos()
        {
            var listaProductos = _context.Productos
                  .Select(p => new {
                      ProcductoID = p.ProcductoID,
                      NombreProducto = p.NombreProducto,
                      Descripcion = p.Descripcion,
                      Precio = p.Precio,
                      Stock = p.Stock,
                      CategoriaID = p.Categorias.NombreCategoria
                  }).ToList();

            dgProducto.DataSource = listaProductos;
        }
        

        private void cargarCmbCategorias()
        {
            var categorias = _context.Categorias.Select(c => new {
                ID = c.CategoriaID,
                Nombre = c.NombreCategoria
            }).ToList();

            cmbCategoria.DataSource = categorias;
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "ID";

            cmbCategoriaActualizado.DataSource = categorias;
            cmbCategoriaActualizado.DisplayMember = "Nombre";
            cmbCategoriaActualizado.ValueMember = "ID";
        }
        private void Agregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductoID.Text))
            {
                MessageBox.Show("La ID del producto está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(txtNombreProducto.Text))
            {
                MessageBox.Show("El nombre está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(txtDescripcion.Text))
            {
                MessageBox.Show("La descripción está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(txtPrecio.Text))
            {
                MessageBox.Show("El precio está incorrecta o vacia.");
                return;
            }

            if (string.IsNullOrEmpty(txtStock.Text))
            {
                MessageBox.Show("El stock está incorrecta o vacia.");
                return;
            }

            if (string.IsNullOrEmpty(cmbCategoria.SelectedValue.ToString()))
            {
                MessageBox.Show("La categoria está incorrecto o vacio.");
                return;
            }

            Productos productos = new Productos()
            {
                ProcductoID = Convert.ToInt32(txtProductoID.Text),
                NombreProducto = txtNombreProducto.Text,
                Descripcion = txtDescripcion.Text,
                Precio = Convert.ToDecimal(txtPrecio.Text),
                Stock = Convert.ToInt32(txtStock.Text),
                CategoriaID = Convert.ToInt32(cmbCategoria.SelectedValue),
                
            };

            _context.Productos.Add(productos);

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha insertado el producto en la base de datos.");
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

            int productoID = Convert.ToInt32(txtID.Text);

            Productos productos = _context.Productos.FirstOrDefault(q => q.ProcductoID.Equals(productoID));
            if (productos == null)
            {
                MessageBox.Show("Producto no existe.");
                return;
            }

            _context.Productos.Remove(productos);
            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha eliminado el producto en la base de datos.");
            }

            this.cargarDatos();
        }

        private void Actualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ActualizarProductoID.Text))
            {
                MessageBox.Show("La ID del producto está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(ActualizarNombreProducto.Text))
            {
                MessageBox.Show("El nombre está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(ActualizarDescripcion.Text))
            {
                MessageBox.Show("La descripción está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(ActualizarPrecio.Text))
            {
                MessageBox.Show("El precio está incorrecta o vacia.");
                return;
            }

            if (string.IsNullOrEmpty(ActualizarStock.Text))
            {
                MessageBox.Show("El stock está incorrecta o vacia.");
                return;
            }

            if (string.IsNullOrEmpty(cmbCategoriaActualizado.SelectedValue.ToString()))
            {
                MessageBox.Show("La categoria está incorrecto o vacio.");
                return;
            }

            int productoID = Convert.ToInt32(ActualizarProductoID.Text);

            Productos productos = _context.Productos.FirstOrDefault(q => q.ProcductoID.Equals(productoID));
            if (productos == null)
            {
                MessageBox.Show("Producto no existe.");
                return;
            }

            productos.NombreProducto = ActualizarNombreProducto.Text;
            productos.Descripcion = ActualizarDescripcion.Text;
            productos.Stock = Convert.ToInt32(ActualizarStock.Text);
            productos.CategoriaID = Convert.ToInt32(cmbCategoriaActualizado.SelectedValue);
            productos.Precio = Convert.ToDecimal(ActualizarPrecio.Text);
            productos.ProcductoID = Convert.ToInt32(ActualizarProductoID.Text);

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha actualizado el producto en la base de datos.");
            }

            this.cargarDatos();
        }

        private void Cargar_Click(object sender, EventArgs e)
        {
            this.cargarDatos();
        }
        private void Productos_Load(object sender, EventArgs e)
        {
            _context = new PracticaGCPEntities();

            this.cargarCmbCategorias();
            this.cargarDatos();
        }
        
    }


    
}
