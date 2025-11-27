using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Windows.Forms;

namespace Proyecto
{
    public class LibroApi
    {
        private readonly string consulta;

        public LibroApi(string consulta)
        {
            this.consulta = consulta;
        }
        public List<Book> ObtenerLibros()
        {
            List<Book> lista = new List<Book>();

            try
            {
                // Build URL using the provided query and encode it
                string q = string.IsNullOrWhiteSpace(consulta) ? "novela" : consulta;
                string url = $"https://www.googleapis.com/books/v1/volumes?q={Uri.EscapeDataString(q)}&langRestrict=es";

                using (WebClient wc = new WebClient())
                {
                    string contenido = wc.DownloadString(url);
                    dynamic json = JsonConvert.DeserializeObject(contenido);

                    if (json.items == null)
                        return lista;

                    int idTemp = 100000;

                    foreach (var item in json.items)
                    {
                        var info = item.volumeInfo;

                        string titulo = info.title != null ? (string)info.title : "(Sin título)";
                        string autor = (info.authors != null && info.authors.Count > 0) ? (string)info.authors[0] : "(Desconocido)";
                        string genero = (info.categories != null && info.categories.Count > 0) ? (string)info.categories[0] : "(Sin categoría)";
                        string portada = null;

                        if (info.imageLinks != null && info.imageLinks.thumbnail != null)
                            portada = (string)info.imageLinks.thumbnail;

                        lista.Add(new Book
                        {
                            Id = idTemp++,
                            Titulo = titulo,
                            Autor = autor,
                            Genero = genero,
                            Portada = portada
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar libros API: " + ex.Message);
            }

            return lista;
        }
    }
}
