using System;
using System.Drawing;
using System.Windows.Forms;

namespace pryBazanCconexionDBB
{
    public class frmLogin : Form
    {
        private Label lblTitulo;
        private Label lblMail;
        private Label lblContrasena;
        private Label lblMensaje;
        private TextBox txtMail;
        private TextBox txtContrasena;
        private Button btnIngresar;
        private Timer tmrBloqueo;

        private int intentosFallidos = 0;
        private System.ComponentModel.IContainer components;
        private int segundosRestantes = 15;

        public frmLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblMail = new System.Windows.Forms.Label();
            this.lblContrasena = new System.Windows.Forms.Label();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.txtMail = new System.Windows.Forms.TextBox();
            this.txtContrasena = new System.Windows.Forms.TextBox();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.tmrBloqueo = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Century Gothic", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(122, 29);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(168, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Inicio de sesion";
            // 
            // lblMail
            // 
            this.lblMail.AutoSize = true;
            this.lblMail.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.lblMail.Location = new System.Drawing.Point(49, 92);
            this.lblMail.Name = "lblMail";
            this.lblMail.Size = new System.Drawing.Size(42, 19);
            this.lblMail.TabIndex = 1;
            this.lblMail.Text = "Usuario o mail:";
            // 
            // lblContrasena
            // 
            this.lblContrasena.AutoSize = true;
            this.lblContrasena.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.lblContrasena.Location = new System.Drawing.Point(49, 144);
            this.lblContrasena.Name = "lblContrasena";
            this.lblContrasena.Size = new System.Drawing.Size(94, 19);
            this.lblContrasena.TabIndex = 2;
            this.lblContrasena.Text = "Contrasena:";
            // 
            // lblMensaje
            // 
            this.lblMensaje.ForeColor = System.Drawing.Color.Red;
            this.lblMensaje.Location = new System.Drawing.Point(49, 234);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(310, 43);
            this.lblMensaje.TabIndex = 3;
            // 
            // txtMail
            // 
            this.txtMail.Location = new System.Drawing.Point(171, 92);
            this.txtMail.Name = "txtMail";
            this.txtMail.Size = new System.Drawing.Size(188, 20);
            this.txtMail.TabIndex = 4;
            // 
            // txtContrasena
            // 
            this.txtContrasena.Location = new System.Drawing.Point(171, 144);
            this.txtContrasena.Name = "txtContrasena";
            this.txtContrasena.PasswordChar = '*';
            this.txtContrasena.Size = new System.Drawing.Size(188, 20);
            this.txtContrasena.TabIndex = 5;
            // 
            // btnIngresar
            // 
            this.btnIngresar.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngresar.Location = new System.Drawing.Point(145, 193);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(105, 28);
            this.btnIngresar.TabIndex = 6;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = true;
            this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
            // 
            // tmrBloqueo
            // 
            this.tmrBloqueo.Interval = 1000;
            this.tmrBloqueo.Tick += new System.EventHandler(this.tmrBloqueo_Tick);
            // 
            // frmLogin
            // 
            this.AcceptButton = this.btnIngresar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(411, 286);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.txtContrasena);
            this.Controls.Add(this.txtMail);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.lblContrasena);
            this.Controls.Add(this.lblMail);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            if (txtMail.Text.Trim() == string.Empty && txtContrasena.Text.Trim() == string.Empty)
            {
                lblMensaje.Text = "Faltan ingresar el usuario o mail y la contrasena.";
                return;
            }

            if (txtMail.Text.Trim() == string.Empty)
            {
                lblMensaje.Text = "Falta ingresar el usuario o mail.";
                return;
            }

            if (txtContrasena.Text.Trim() == string.Empty)
            {
                lblMensaje.Text = "Falta ingresar la contraseña.";
                return;
            }

            ClassConexionDB conexion = new ClassConexionDB();
            bool usuarioValido;

            try
            {
                usuarioValido = conexion.ValidarUsuario(txtMail.Text.Trim(), txtContrasena.Text.Trim());
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "No se pudo validar el usuario.";
                MessageBox.Show("Error: " + ex.Message);
                return;
            }

            if (usuarioValido)
            {
                frmPrincipal ventanaPrincipal = new frmPrincipal();
                ventanaPrincipal.FormClosed += CerrarAplicacion;
                Hide();
                ventanaPrincipal.Show();
                return;
            }

            intentosFallidos++;

            if (intentosFallidos >= 3)
            {
                IniciarBloqueoTemporal();
                return;
            }

            lblMensaje.Text = "Usuario, mail o contrasena incorrectos. Intento " + intentosFallidos + " de 3.";
        }

        private void IniciarBloqueoTemporal()
        {
            segundosRestantes = 15;
            txtMail.Enabled = false;
            txtContrasena.Enabled = false;
            btnIngresar.Enabled = false;
            lblMensaje.Text = "Login bloqueado por 15 segundos.";
            tmrBloqueo.Start();
        }

        private void tmrBloqueo_Tick(object sender, EventArgs e)
        {
            segundosRestantes--;

            if (segundosRestantes > 0)
            {
                lblMensaje.Text = "Login bloqueado. Espere " + segundosRestantes + " segundos.";
                return;
            }

            tmrBloqueo.Stop();
            intentosFallidos = 0;
            txtMail.Enabled = true;
            txtContrasena.Enabled = true;
            btnIngresar.Enabled = true;
            txtMail.Clear();
            txtContrasena.Clear();
            lblMensaje.Text = "Puede intentar nuevamente.";
        }

        private void CerrarAplicacion(object sender, FormClosedEventArgs e)
        {
            Close();
        }
    }
}
