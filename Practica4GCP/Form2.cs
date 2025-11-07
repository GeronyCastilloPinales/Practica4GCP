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
    public partial class Form2 : Form
    {
        private PracticaGCPEntities _context;

        private void Categorias_Load(object sender, EventArgs e)
        {
            _context = new PracticaGCPEntities();
            this.cargarDatos();
        }
        public Form2()
        {
            InitializeComponent();

        }
        private void cargarDatos()
        {
            var listaCategorias = _context.Categorias
                   .Select(p => new {
                       CategoriaID = p.CategoriaID,
                       NombreCategoria = p.NombreCategoria
                   }) .ToList();

            dgCategoria.DataSource = listaCategorias;
        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategoriaID.Text))
            {
                MessageBox.Show("El nombre está incorrecto o vacio.");
                return;
            }

            if (string.IsNullOrEmpty(txtNombreCategoria.Text))
            {
                MessageBox.Show("El apellido está incorrecto o vacio.");
                return;
            }

            Categorias categorias = new Categorias()
            {
                CategoriaID = Convert.ToInt32(txtCategoriaID.Text),
                NombreCategoria = txtNombreCategoria.Text,
            };

            _context.Categorias.Add(categorias);

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha insertado la Categoria en la base de datos.");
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

            int categoriaID = Convert.ToInt32(txtID.Text);

            Categorias categorias = _context.Categorias.FirstOrDefault(q => q.CategoriaID.Equals(categoriaID));
            if (categorias == null)
            {
                MessageBox.Show("Producto no existe.");
                return;
            }

            _context.Categorias.Remove(categorias);
            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha eliminado la categoria en la base de datos.");
            }

            this.cargarDatos();
        }
        
        


        private void Cargar_Click(object sender, EventArgs e)
        {
            this.cargarDatos();

        }

        private void Actualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ActualizarCategoriaID.Text))
            {
                MessageBox.Show("Debe introducir un ID válido.");
                return;
            }

            if (string.IsNullOrEmpty(ActualizarNombreCategoria.Text))
            {
                MessageBox.Show("El nombre de Categoria está incorrecto o vacio.");
                return;
            }

            int categoriaID = Convert.ToInt32(ActualizarCategoriaID.Text);

            Categorias categorias = _context.Categorias.FirstOrDefault(q => q.CategoriaID.Equals(categoriaID));
            if (categorias == null)
            {
                MessageBox.Show("categoria no existe.");
                return;
            }

            categorias.CategoriaID = Convert.ToInt32(ActualizarCategoriaID.Text);
            categorias.NombreCategoria = ActualizarNombreCategoria.Text;

            int rowsAffected = _context.SaveChanges();
            if (rowsAffected > 0)
            {
                MessageBox.Show("Se ha actualizado una categoria en la base de datos.");
            }

            this.cargarDatos();
        }
        
    }
}
