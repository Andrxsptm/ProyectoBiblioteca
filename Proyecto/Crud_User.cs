using System;
using System.Collections;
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
    public partial class Crud_User : Form
    {
        private List<Book> books;
        public Crud_User()
        {
            InitializeComponent();
            label1.Text = DateTime.Now.ToString("dddd, dd MMM");
            label2.Text = DateTime.Now.ToString("hh:mm t");
            CargarLibros();
        }
        
        private void CargarLibros()
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;

            // Libros locales
            books = Book.LoadBooks();
            books = books.OrderBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase).ToList();
            // Mostrar las tarjetas en modo "crud_user" para que únicamente se muestre el botón de agregar favorito
            ViewBooks(books, "crud_user");
        }

        private void ViewBooks(List<Book> listBooks, string modo = "principal")
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.AutoScroll = true;
            if (listBooks == null || listBooks.Count == 0)
            {
                flowLayoutPanel1.Controls.Add(new Label
                {
                    Text = "No se encontraron resultados.",
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 10, FontStyle.Italic)
                });
                return;
            }

            foreach (var book in listBooks)
            {
                var card = new CardBook(book, modo: modo);

                card.EditClick += (s, e) => BookEdit(book);
                card.DeleteClick += (s, e) => BookDelete(book);

                // Evento de agregar a favoritos usando Título + Autor como clave
                card.AggFavoriteClick += (s, e) =>
                {
                    var favoritos = Book.LoadFavorites();

                    bool yaExiste = favoritos.Any(f =>
                        (f.Titulo?.Trim().ToLower() == book.Titulo?.Trim().ToLower()) &&
                        (f.Autor?.Trim().ToLower() == book.Autor?.Trim().ToLower())
                    );

                    if (!yaExiste)
                    {
                        favoritos.Add(book);
                        Book.FavoritesSave(favoritos);
                        MessageBox.Show("¡Agregado a favoritos!");
                    }
                    else
                    {
                        MessageBox.Show("Este libro ya está en favoritos.");
                    }
                };

                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void BookDelete(Book book)
        {
            if (MessageBox.Show($"¿Eliminar '{book.Titulo}'?", "Confirmar",
                 MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (book.Id < 100000) // solo libros locales
                {
                    books = books.Where(l => l.Id != book.Id).ToList();

                    if (!string.IsNullOrEmpty(book.Portada) && File.Exists(book.Portada))
                    {
                        try { File.Delete(book.Portada); } catch { }
                    }

                    Book.SaveBooks(books);
                    CargarLibros();
                }
            }
        }

        private void BookEdit(Book book)
        {
            using (FormAggEdit form = new FormAggEdit(book))
            {
                label1.Text = "";
                label1.Text = "Editar libro";
                if (form.ShowDialog() == DialogResult.OK)
                    CargarLibros();
            }
        }

        private void btnBuscarAPI_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscarAPI.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                CargarLibros();
                return;
            }

            try
            {
                var api = new LibroApi(filtro);
                var librosApi = api.ObtenerLibros();

                // Mostrar resultados de la API en modo "api"
                ViewBooks(librosApi, "api");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar API: " + ex.Message);
            }
        }

        private void bntNuevo_Click(object sender, EventArgs e)
        {
            using (var form = new FormAggEdit())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    CargarLibros();
            }
        }

        private void btnTienda_Click(object sender, EventArgs e)
        {
            using (var panelFavoritos = new PanelTienda())
            {
                panelFavoritos.ShowDialog();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            using (var panelFavoritos = new PanelTienda())
            {
                panelFavoritos.ShowDialog();
            }
        }
    }
}
