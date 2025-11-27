namespace Proyecto
{
    partial class FormLogin
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnRegisterLo = new Proyecto.btnPer();
            this.btnLogin = new Proyecto.btnPer();
            this.label1 = new System.Windows.Forms.Label();
            this.lblConfContra = new System.Windows.Forms.Label();
            this.lblContraseña = new System.Windows.Forms.Label();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.txtPaswdLo = new System.Windows.Forms.TextBox();
            this.txtEmailLo = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.btnRegisterLo);
            this.groupBox1.Controls.Add(this.btnLogin);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.lblConfContra);
            this.groupBox1.Controls.Add(this.lblContraseña);
            this.groupBox1.Controls.Add(this.lblCorreo);
            this.groupBox1.Controls.Add(this.txtPaswdLo);
            this.groupBox1.Controls.Add(this.txtEmailLo);
            this.groupBox1.Location = new System.Drawing.Point(140, 20);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(332, 402);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            // 
            // btnRegisterLo
            // 
            this.btnRegisterLo.BackColor = System.Drawing.Color.Goldenrod;
            this.btnRegisterLo.BorderColor = System.Drawing.Color.Gold;
            this.btnRegisterLo.BorderRadius = 20;
            this.btnRegisterLo.BorderSize = 0;
            this.btnRegisterLo.FlatAppearance.BorderSize = 0;
            this.btnRegisterLo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterLo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisterLo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRegisterLo.HoverColor = System.Drawing.Color.Khaki;
            this.btnRegisterLo.Location = new System.Drawing.Point(89, 327);
            this.btnRegisterLo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnRegisterLo.Name = "btnRegisterLo";
            this.btnRegisterLo.Size = new System.Drawing.Size(144, 43);
            this.btnRegisterLo.TabIndex = 12;
            this.btnRegisterLo.Text = "Registrarse";
            this.btnRegisterLo.UseVisualStyleBackColor = false;
            this.btnRegisterLo.Click += new System.EventHandler(this.btnRegisterLo_Click);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.Goldenrod;
            this.btnLogin.BorderColor = System.Drawing.Color.Gold;
            this.btnLogin.BorderRadius = 20;
            this.btnLogin.BorderSize = 0;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLogin.HoverColor = System.Drawing.Color.Khaki;
            this.btnLogin.Location = new System.Drawing.Point(89, 277);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(144, 43);
            this.btnLogin.TabIndex = 12;
            this.btnLogin.Text = "Entrar";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Corbel", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(28, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 41);
            this.label1.TabIndex = 11;
            this.label1.Text = "Iniciar sesion";
            // 
            // lblConfContra
            // 
            this.lblConfContra.AutoSize = true;
            this.lblConfContra.Font = new System.Drawing.Font("Corbel", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfContra.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblConfContra.Location = new System.Drawing.Point(32, 230);
            this.lblConfContra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfContra.Name = "lblConfContra";
            this.lblConfContra.Size = new System.Drawing.Size(167, 17);
            this.lblConfContra.TabIndex = 1;
            this.lblConfContra.Text = "¿Aún sin cuenta?, crea una";
            // 
            // lblContraseña
            // 
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("Corbel", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContraseña.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblContraseña.Location = new System.Drawing.Point(32, 156);
            this.lblContraseña.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(97, 17);
            this.lblContraseña.TabIndex = 1;
            this.lblContraseña.Text = "CONTRASEÑA";
            // 
            // lblCorreo
            // 
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.Font = new System.Drawing.Font("Corbel", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorreo.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblCorreo.Location = new System.Drawing.Point(32, 98);
            this.lblCorreo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(62, 17);
            this.lblCorreo.TabIndex = 1;
            this.lblCorreo.Text = "CORREO";
            // 
            // txtPaswdLo
            // 
            this.txtPaswdLo.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtPaswdLo.Font = new System.Drawing.Font("Dubai", 8.25F);
            this.txtPaswdLo.Location = new System.Drawing.Point(36, 178);
            this.txtPaswdLo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPaswdLo.Name = "txtPaswdLo";
            this.txtPaswdLo.Size = new System.Drawing.Size(248, 31);
            this.txtPaswdLo.TabIndex = 3;
            // 
            // txtEmailLo
            // 
            this.txtEmailLo.BackColor = System.Drawing.Color.LemonChiffon;
            this.txtEmailLo.Font = new System.Drawing.Font("Dubai", 8.25F);
            this.txtEmailLo.Location = new System.Drawing.Point(36, 121);
            this.txtEmailLo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmailLo.Name = "txtEmailLo";
            this.txtEmailLo.Size = new System.Drawing.Size(248, 31);
            this.txtEmailLo.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Proyecto.Properties.Resources.Fondo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(619, 444);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(619, 444);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormLogin";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private btnPer btnRegisterLo;
        private btnPer btnLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblConfContra;
        private System.Windows.Forms.Label lblContraseña;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtPaswdLo;
        private System.Windows.Forms.TextBox txtEmailLo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}

