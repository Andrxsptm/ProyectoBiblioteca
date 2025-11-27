using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class PanelTienda : Form
    {
        private List<Book> elementos;
        public PanelTienda()
        {
            InitializeComponent();
            CargarFavoritos();
        }

        private void CargarFavoritos()
        {
            elementos = Book.LoadFavorites();
            elementos = elementos.OrderBy(f => f.Titulo, StringComparer.OrdinalIgnoreCase).ToList();
            MostrarFavoritos(elementos);
        }

        private void MostrarFavoritos(List<Book> lista)
        {
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.WrapContents = true;

            if (lista == null || lista.Count == 0)
            {
                flowLayoutPanel1.Controls.Add(new Label
                {
                    Text = "No se encontraron favoritos.",
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Font = new Font("Segoe UI", 10, FontStyle.Italic)
                });
                return;
            }

            foreach (var book in lista)
            {
                var card = new CardBook(book, modo: "favoritos");
                card.DeleteClick += (s, e) => EliminarFavorito(book);
                // Mostrar y manejar edición desde el PanelTienda
                card.EditClick += (s, e) => EditarFavorito(book);
                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void EliminarFavorito(Book libro)
        {
            if (MessageBox.Show($"¿Eliminar '{libro.Titulo}' de favoritos?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                elementos = elementos.Where(f => f.Id != libro.Id).ToList();
                Book.FavoritesSave(elementos);
                MostrarFavoritos(elementos);
            }
        }

        private void EditarFavorito(Book libro)
        {
            using (var form = new FormAggEdit(libro))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Actualizar favorito con los datos modificados en la lista principal (si existen)
                    var todos = Book.LoadBooks();
                    var actualizado = todos.FirstOrDefault(t => t.Id == libro.Id);
                    if (actualizado != null)
                    {
                        var favs = Book.LoadFavorites();
                        var idx = favs.FindIndex(f => f.Id == libro.Id);
                        if (idx >= 0)
                        {
                            favs[idx].Titulo = actualizado.Titulo;
                            favs[idx].Autor = actualizado.Autor;
                            favs[idx].Genero = actualizado.Genero;
                            favs[idx].Portada = actualizado.Portada;
                            favs[idx].Imagen = actualizado.Imagen;
                            Book.FavoritesSave(favs);
                        }
                    }
                    CargarFavoritos();
                }
            }
        }

        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            MostrarFavoritos(elementos);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                MostrarFavoritos(elementos);
                return;
            }

            var filtrados = elementos.Where(f =>
                (f.Titulo ?? "").ToLower().Contains(filtro) ||
                (f.Autor ?? "").ToLower().Contains(filtro) ||
                (f.Genero ?? "").ToLower().Contains(filtro)).ToList();

            MostrarFavoritos(filtrados);
        }
    }
}
