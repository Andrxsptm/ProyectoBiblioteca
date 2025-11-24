using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Proyecto
{
    public partial class FormLogin : Form
    {
        List<User> users = new User().ReadUsersJson() ?? new List<User>();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void SaveSessionUser(User user)
        {
            // Aquí se implementar la lógica para guardar la sesión del usuario
            string sessionFilePath = "session.json";
            List<User> sessionUsers = new List<User> { user };
            if (File.Exists(sessionFilePath))
            {
                string existingData = File.ReadAllText(sessionFilePath);
                sessionUsers = JsonConvert.DeserializeObject<List<User>>(existingData) ?? new List<User>();
            }
            sessionUsers.Add(user);
            string jsonData = JsonConvert.SerializeObject(sessionUsers, Formatting.Indented);
            File.WriteAllText(sessionFilePath, jsonData);


        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmailLo.Text?.Trim() ?? string.Empty;
            string password = txtPaswdLo.Text ?? string.Empty;

            var userFound = users.Find(u =>
                string.Equals(u?.Email, email, StringComparison.OrdinalIgnoreCase)
                && (u?.Password == password)
            );

            if (userFound != null)
            {
                SaveSessionUser(userFound);
                MessageBox.Show($"Bienvenido {userFound.Name}", "Inicio de sesión éxitoso", MessageBoxButtons.OK);

            }
            else
            {
                errorProvider1.SetError(txtEmailLo, "Credencial incorrenta o el usuario no existe");
                errorProvider1.SetError(txtPaswdLo, "Credencial incorrenta o el usuario no existe");

            }
        }

        private void btnRegisterLo_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormRegister formRegister = new FormRegister();
            formRegister.Show();
        }
    }
}
