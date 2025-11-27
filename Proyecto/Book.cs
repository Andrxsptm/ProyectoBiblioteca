using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public class Book
    {
        private static string file = "libros.json";
        private static string folderImage = "coversImage";
        private static string favoritesFile = "favoritos.json";

        [JsonIgnore]
        public Image Imagen { get; set; }

        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Genero { get; set; }
        public string Portada { get; set; }
        public static void SaveBooks(List<Book> libros)
        {
            try
            {
                string json = JsonConvert.SerializeObject(libros, Formatting.Indented);
                File.WriteAllText(file, json);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al guardar los libros: " + ex.Message);
            }
        }

        public static List<Book> LoadBooks()
        {
            if (!File.Exists(file))
                return new List<Book>();

            try
            {
                string json = File.ReadAllText(file);
                return JsonConvert.DeserializeObject<List<Book>>(json) ?? new List<Book>();
            }
            catch
            {
                return new List<Book>();
            }
        }

        public static void FavoritesSave(List<Book> favoritos)
        {
            try
            {
                string json = JsonConvert.SerializeObject(favoritos, Formatting.Indented);
                File.WriteAllText(favoritesFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar favoritos: " + ex.Message);
            }
        }

        public static List<Book> LoadFavorites()
        {
            if (!File.Exists(favoritesFile))
                return new List<Book>();

            try
            {
                string json = File.ReadAllText(favoritesFile);
                return JsonConvert.DeserializeObject<List<Book>>(json) ?? new List<Book>();
            }
            catch
            {
                return new List<Book>();
            }
        }

        public void SaveImagen()
        {
            if (Imagen == null) return;

            if (!Directory.Exists(folderImage))
                Directory.CreateDirectory(folderImage);

            string extension = Path.GetExtension(Portada);
            if (string.IsNullOrEmpty(extension))
                extension = ".jpg";

            string ruta = Path.Combine(folderImage, $"{Id}{extension}");

            if (File.Exists(ruta))
            {
                try { File.Delete(ruta); } catch { }
            }

            ImageFormat formato = ObtenerFormato(extension);
            using (Bitmap copia = new Bitmap(Imagen))
            {
                copia.Save(ruta, formato);
            }

            Portada = ruta;
        }

        private ImageFormat ObtenerFormato(string extension)
        {
            switch (extension.ToLower())
            {
                case ".png": return ImageFormat.Png;
                case ".bmp": return ImageFormat.Bmp;
                case ".gif": return ImageFormat.Gif;
                default: return ImageFormat.Jpeg;
            }
        }

        public static List<Book> LoadAPI(string consulta)
        {
            List<Book> resultado = new List<Book>();

            try
            {
                string url = $"https://www.googleapis.com/books/v1/volumes?q={consulta}";

                using (WebClient wc = new WebClient())
                {
                    string contenido = wc.DownloadString(url);

                    dynamic json = JsonConvert.DeserializeObject(contenido);

                    if (json.items == null)
                        return resultado;

                    int idTemp = 100000;

                    foreach (var item in json.items)
                    {
                        var info = item.volumeInfo;

                        string titulo = info.title != null ? (string)info.title : "(Sin título)";
                        string autor = info.authors != null ? (string)info.authors[0] : "(Desconocido)";
                        string categoria = info.categories != null ? (string)info.categories[0] : "(Sin categoría)";

                        string portada = null;
                        if (info.imageLinks != null && info.imageLinks.thumbnail != null)
                            portada = (string)info.imageLinks.thumbnail;

                        resultado.Add(new Book
                        {
                            Id = idTemp++,
                            Titulo = titulo,
                            Autor = autor,
                            Genero = categoria,
                            Portada = portada
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar API: " + ex.Message);
            }

            return resultado;
        }
    }
}
