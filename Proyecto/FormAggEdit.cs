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

namespace Proyecto
{
    public partial class FormAggEdit : Form
    {
        private Book libroEdicion;
        private string rutaImagenSeleccionada;

        public FormAggEdit()
        {
            InitializeComponent();
        }

        public FormAggEdit(Book libro) : this()
        {
            libroEdicion = libro;
            CargarEnFormulario();
        }

        private void CargarEnFormulario()
        {
            if (libroEdicion == null) return;

            txtName.Text = libroEdicion.Titulo;
            txtAutor.Text = libroEdicion.Autor;
            generoComboBox.SelectedItem = libroEdicion.Genero ?? "Seleccione";

            if (!string.IsNullOrEmpty(libroEdicion.Portada) && File.Exists(libroEdicion.Portada))
            {
                using (var img = Image.FromFile(libroEdicion.Portada))
                {
                    pictureBoxPortada.Image = new Bitmap(img);
                }
                rutaImagenSeleccionada = libroEdicion.Portada;
            }
        }

        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    rutaImagenSeleccionada = ofd.FileName;
                    using (var img = Image.FromFile(ofd.FileName))
                    {
                        pictureBoxPortada.Image = new Bitmap(img);
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            var lista = Book.LoadBooks();

            if (libroEdicion == null)
            {
                var nuevo = new Book
                {
                    Id = GenerarIdUnico(lista),
                    Titulo = txtName.Text.Trim(),
                    Autor = txtAutor.Text.Trim(),
                    Genero = generoComboBox.SelectedItem.ToString()
                };

                if (pictureBoxPortada.Image != null)
                {
                    nuevo.Imagen = new Bitmap(pictureBoxPortada.Image);
                    nuevo.Portada = rutaImagenSeleccionada;
                    nuevo.SaveImagen();
                }

                lista.Add(nuevo);
            }
            else
            {
                // Editar Libro
                var existente = lista.FirstOrDefault(l => l.Id == libroEdicion.Id);
                if (existente != null)
                {
                    existente.Titulo = txtName.Text.Trim();
                    existente.Autor = txtAutor.Text.Trim();
                    existente.Genero = generoComboBox.SelectedItem.ToString();

                    if (pictureBoxPortada.Image != null)
                    {
                        existente.Imagen = new Bitmap(pictureBoxPortada.Image);
                        existente.Portada = rutaImagenSeleccionada;
                        existente.SaveImagen();
                    }
                }
            }

            Book.SaveBooks(lista);
            DialogResult = DialogResult.OK;
            Close();
        }

        private int GenerarIdUnico(List<Book> lista)
        {
            return (lista == null || lista.Count == 0) ? 1 : lista.Max(l => l.Id) + 1;
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Ingrese título", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("Ingrese autor", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (generoComboBox.SelectedItem == null || generoComboBox.SelectedItem.ToString() == "Seleccione")
            {
                MessageBox.Show("Seleccione género", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
