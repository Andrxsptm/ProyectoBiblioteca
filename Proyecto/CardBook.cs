using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public class CardBook : UserControl
    {
        public event EventHandler EditClick;
        public event EventHandler DeleteClick;
        public event EventHandler AggFavoriteClick;

        private readonly Book book;
        private PictureBox picPortada;
        private btnPer btnFavorites;
        private Label lblGenero;
        private Label lblAutor;
        private btnPer btnEditar;
        private btnPer btnEliminar;
        private Label lblTitulo;
        private readonly string modo;

        public CardBook(Book book, string modo = "principal")
        {
            InitializeComponent();
            this.book = book;
            this.modo = modo;
            MostrarDatos();
        }

        private void MostrarDatos()
        {
            lblTitulo.Text = book.Titulo ?? "(Sin título)";
            lblAutor.Text = book.Autor ?? "(Autor desconocido)";
            lblGenero.Text = book.Genero ?? "(Sin género)";

            // Configurar visibilidad de botones según modo
            switch (modo)
            {
                case "principal":
                    btnEditar.Visible = book.Id < 100000;
                    btnEliminar.Visible = book.Id < 100000;
                    btnFavorites.Visible = true;
                    break;
                case "favoritos":
                        // En el PanelTienda queremos mostrar Editar y Eliminar
                    btnEditar.Visible = book.Id < 100000;
                    btnEliminar.Visible = true;
                    btnFavorites.Visible = false;
                    break;
                case "api":
                    btnEditar.Visible = false;
                    btnEliminar.Visible = false;
                    btnFavorites.Visible = true;
                    break;
                case "crud_user":
                    // Cuando la tarjeta se muestra en el FlowLayoutPanel del Crud_User
                    // solo mostrar el botón de agregar favorito
                    btnEditar.Visible = false;
                    btnEliminar.Visible = false;
                    btnFavorites.Visible = true;
                    break;
                default:
                    btnEditar.Visible = false;
                    btnEliminar.Visible = false;
                    btnFavorites.Visible = true;
                    break;
            }

            // Cargar imagen
            try
            {
                if (book.Imagen != null)
                    picPortada.Image = new Bitmap(book.Imagen);
                else if (!string.IsNullOrEmpty(book.Portada) && File.Exists(book.Portada))
                    using (var temp = Image.FromFile(book.Portada))
                        picPortada.Image = new Bitmap(temp);
                else if (!string.IsNullOrEmpty(book.Portada) && book.Portada.StartsWith("http"))
                {
                    using (WebClient wc = new WebClient())
                    {
                        byte[] data = wc.DownloadData(book.Portada);
                        using (var ms = new MemoryStream(data))
                            picPortada.Image = new Bitmap(ms);
                    }
                }
                else
                {
                    string rutaDefault = Path.Combine(Application.StartupPath, "leer.jpg");
                    if (File.Exists(rutaDefault))
                        using (var temp = Image.FromFile(rutaDefault))
                            picPortada.Image = new Bitmap(temp);
                }
            }
            catch
            {
                picPortada.Image = new Bitmap(100, 150);
                using (Graphics g = Graphics.FromImage(picPortada.Image))
                {
                    g.Clear(Color.LightGray);
                    g.DrawString("Error al cargar",
                        new Font("Segoe UI", 8, FontStyle.Italic),
                        Brushes.Red, new PointF(10, 65));
                }
            }
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CardBook));
            this.picPortada = new System.Windows.Forms.PictureBox();
            this.lblGenero = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.btnEliminar = new Proyecto.btnPer();
            this.btnEditar = new Proyecto.btnPer();
            this.btnFavorites = new Proyecto.btnPer();
            ((System.ComponentModel.ISupportInitialize)(this.picPortada)).BeginInit();
            this.SuspendLayout();
            // 
            // picPortada
            // 
            this.picPortada.BackColor = System.Drawing.Color.Transparent;
            this.picPortada.Location = new System.Drawing.Point(4, 28);
            this.picPortada.Margin = new System.Windows.Forms.Padding(4);
            this.picPortada.Name = "picPortada";
            this.picPortada.Size = new System.Drawing.Size(257, 303);
            this.picPortada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPortada.TabIndex = 7;
            this.picPortada.TabStop = false;
            // 
            // lblGenero
            // 
            this.lblGenero.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblGenero.Font = new System.Drawing.Font("Corbel", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenero.Location = new System.Drawing.Point(73, 335);
            this.lblGenero.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(94, 23);
            this.lblGenero.TabIndex = 20;
            this.lblGenero.Text = "label2";
            this.lblGenero.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAutor
            // 
            this.lblAutor.BackColor = System.Drawing.Color.Transparent;
            this.lblAutor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAutor.Location = new System.Drawing.Point(50, 360);
            this.lblAutor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(152, 45);
            this.lblAutor.TabIndex = 21;
            this.lblAutor.Text = "label2";
            this.lblAutor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.BackColor = System.Drawing.Color.Transparent;
            this.lblTitulo.Font = new System.Drawing.Font("Corbel", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(95, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(61, 24);
            this.lblTitulo.TabIndex = 23;
            this.lblTitulo.Text = "label1";
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Goldenrod;
            this.btnEliminar.BorderColor = System.Drawing.Color.Gold;
            this.btnEliminar.BorderRadius = 20;
            this.btnEliminar.BorderSize = 0;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.HoverColor = System.Drawing.Color.Khaki;
            this.btnEliminar.Location = new System.Drawing.Point(157, 408);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(91, 51);
            this.btnEliminar.TabIndex = 22;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.Goldenrod;
            this.btnEditar.BorderColor = System.Drawing.Color.Gold;
            this.btnEditar.BorderRadius = 20;
            this.btnEditar.BorderSize = 0;
            this.btnEditar.FlatAppearance.BorderSize = 0;
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.HoverColor = System.Drawing.Color.Khaki;
            this.btnEditar.Location = new System.Drawing.Point(15, 408);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(93, 51);
            this.btnEditar.TabIndex = 22;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnFavorites
            // 
            this.btnFavorites.BackColor = System.Drawing.Color.Goldenrod;
            this.btnFavorites.BorderColor = System.Drawing.Color.Khaki;
            this.btnFavorites.BorderRadius = 20;
            this.btnFavorites.BorderSize = 0;
            this.btnFavorites.FlatAppearance.BorderSize = 0;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavorites.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnFavorites.HoverColor = System.Drawing.Color.Khaki;
            this.btnFavorites.Location = new System.Drawing.Point(64, 408);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(112, 51);
            this.btnFavorites.TabIndex = 17;
            this.btnFavorites.Text = "Agregar a la tienda";
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            // 
            // CardBook
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.btnFavorites);
            this.Controls.Add(this.picPortada);
            this.Name = "CardBook";
            this.Size = new System.Drawing.Size(266, 466);
            ((System.ComponentModel.ISupportInitialize)(this.picPortada)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            AggFavoriteClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditClick?.Invoke(this, EventArgs.Empty);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            DeleteClick?.Invoke(this, EventArgs.Empty);
        }
    }
}
