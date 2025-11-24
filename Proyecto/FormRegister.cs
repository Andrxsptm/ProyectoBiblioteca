
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class FormRegister : Form
    {
        private User user = new User();
        private List<User> users;

        private bool isEditMode = false;
        int count = 0; // Variable para contar errores
        private Label lblError; // etiqueta reutilizable

        public FormRegister()
        {
            InitializeComponent();
            users = user.ReadUsersJson();

            // Crear la etiqueta de error una sola vez y añadirla al groupBox
            lblError = new Label();
            lblError.AutoSize = true;
            lblError.Visible = false;
            groupBox1.Controls.Add(lblError);
        }
        public FormRegister(User existingUser) : this()
        {
            isEditMode = true;
            txtName.Text = existingUser.Name;
            txtEmail.Text = existingUser.Email;
            txtPassword.Text = existingUser.Password;
        }

        private void LabelError()
        {
            if (lblError == null) return;

            // si no hay errores mostramos mensaje de éxito (cuando corresponda)
            if (count == 0)
            {
                lblError.ForeColor = Color.Green;
                lblError.Text = "Registro exitoso";
                lblError.Visible = true;
            }
            else if (count == 1)
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "Hay un error en uno de los campos";
                lblError.Visible = true;
            }
            else // >1
            {
                lblError.ForeColor = Color.Red;
                lblError.Text = "Hay errores en varios campos";
                lblError.Visible = true;
            }

            // centrar la etiqueta encima del botón dentro del groupBox
            lblError.AutoSize = true;
            int x = btnRegister.Left + (btnRegister.Width - lblError.PreferredSize.Width) / 2;
            int y = btnRegister.Top - lblError.PreferredSize.Height - 6;
            x = Math.Max(0, x);
            y = Math.Max(0, y);
            lblError.Location = new Point(x, y);
        }

        private bool ValidateForm()
        {
            var isValid = true;
            int countError = 0;

            // limpiar errores previos
            errorProvider1.Clear();

            // validar campos vacíos primero
            foreach (Control control in groupBox1.Controls)
            {
                if (control is TextBox txt)
                {
                    if (string.IsNullOrWhiteSpace(txt.Text))
                    {
                        isValid = false;
                        txt.BackColor = Color.LightCoral;
                        errorProvider1.SetError(txt, "Este campo es obligatorio");
                        countError++;
                    }
                    else
                    {
                        // restaurar aspecto si está correcto
                        txt.BackColor = Color.LemonChiffon;
                        errorProvider1.SetError(txt, string.Empty);
                    }
                }
            }

            // validaciones específicas (se hacen una vez)
            // contraseña mínima
            if (!string.IsNullOrEmpty(txtPassword.Text) && txtPassword.Text.Length < 6)
            {
                isValid = false;
                txtPassword.BackColor = Color.LightCoral;
                errorProvider1.SetError(txtPassword, "La contraseña debe tener al menos 6 caracteres");
                countError++;
            }

            // confirmar contraseña
            if (!string.IsNullOrEmpty(txtPassword.Text) || !string.IsNullOrEmpty(txtConfPaswd.Text))
            {
                if (txtConfPaswd.Text != txtPassword.Text)
                {
                    isValid = false;
                    txtConfPaswd.BackColor = Color.LightCoral;
                    errorProvider1.SetError(txtConfPaswd, "Las contraseñas no coinciden");
                    countError++;
                }
                else
                {
                    // si coinciden, asegurar color normal
                    if (!string.IsNullOrWhiteSpace(txtConfPaswd.Text))
                        txtConfPaswd.BackColor = Color.LemonChiffon;
                }
            }

            // formato de correo
            if (!ValidateEmailFormat())
            {
                isValid = false;
                txtEmail.BackColor = Color.LightCoral;
                errorProvider1.SetError(txtEmail, "Formato de correo inválido");
                countError++;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                    txtEmail.BackColor = Color.LemonChiffon;
            }

            // asignar el contador de errores a la variable de clase y actualizar la etiqueta una sola vez
            count = countError;
            LabelError();

            return isValid;
        }

        public bool ValidateEmailFormat()
        {
            var email = txtEmail.Text;
            if (string.IsNullOrWhiteSpace(email)) return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void Createuser()
        {
            var isValid = ValidateForm();
            if (isValid)
            {
                User user = new User();
                user.Name = txtName.Text;
                user.Email = txtEmail.Text;
                user.Password = txtPassword.Text;
                users.Add(user);
                user.SaveUsersJson(users);

                // contar 0 errores y mostrar etiqueta de éxito
                count = 0;
                LabelError();

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void UpdateUser()
        {
            User existingUser = users.FirstOrDefault(u => u.Email == txtEmail.Text);
            if (existingUser != null)
            {
                existingUser.Name = txtName.Text;
                existingUser.Password = txtPassword.Text;
                user.SaveUsersJson(users);

                count = 0;
                LabelError();

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Usuario no encontrado para actualizar.");
            }
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                UpdateUser();
                
            }
            else
            {
                Createuser();
            }
            DialogResult = DialogResult.OK;
            Close();
            MessageBox.Show("Usuario Registrado correctamente");
            // timer para que el login se abra a los 2 segundos
            Timer t = new Timer();
            t.Interval = 3000;
            t.Start();
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }
    }
}