using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace _3NLIDTS_SaulGonzalez_04cc
{
    public partial class Form1 : Form
    {
        Timer fadeIn; // Animación Fade-In

        public Form1()
        {
            InitializeComponent();

            tbnombre.TextChanged += ValidarNombre;
            tbapellidos.TextChanged += ValidarApellidos;
            tbedad.TextChanged += ValidarEdad;
            tbestatura.TextChanged += ValidarEstatura;
            tbtelefono.Leave += ValidarTelefono;

            // Animación Fade-In
            this.Opacity = 0;
            fadeIn = new Timer();
            fadeIn.Interval = 30;
            fadeIn.Tick += (s, e) =>
            {
                if (this.Opacity < 1) this.Opacity += 0.05;
                else fadeIn.Stop();
            };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fadeIn.Start();

            // Aplicar diseño moderno a los controles
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btn.ForeColor = Color.White;
                    btn.BackColor = Color.FromArgb(30, 144, 255);
                    btn.Region = System.Drawing.Region.FromHrgn(
                        CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 20, 20));

                    // Efecto hover
                    btn.MouseEnter += (s, ev) => { btn.BackColor = Color.FromArgb(0, 120, 215); };
                    btn.MouseLeave += (s, ev) => { btn.BackColor = Color.FromArgb(30, 144, 255); };
                }

                if (ctrl is TextBox tb)
                {
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    tb.BackColor = Color.FromArgb(240, 240, 240); // Gris claro
                    tb.ForeColor = Color.Black;
                    tb.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }

                if (ctrl is RadioButton rb)
                {
                    rb.BackColor = Color.Transparent; // Fondo transparente
                    rb.ForeColor = Color.White;
                    rb.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }

                if (ctrl is Label lbl)
                {
                    lbl.BackColor = Color.Transparent; // Fondo transparente
                    lbl.ForeColor = Color.White;       // Texto blanco visible
                    lbl.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                }
            }
        }

        // 🎨 Fondo degradado
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                       Color.FromArgb(40, 40, 40), Color.FromArgb(30, 144, 255), 120F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        // DLL para bordes redondeados
        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);

        // ====== VALIDACIONES (igual que antes) ======
        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese un nombre válido (solo letras y espacios).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }

        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Por favor ingrese apellidos válidos (solo letras y espacios).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            if (!int.TryParse(tbedad.Text, out int edad) || edad <= 0 || edad > 120)
            {
                MessageBox.Show("Ingrese una edad válida (número entre 1 y 120).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbedad.Clear();
            }
        }

        private void ValidarEstatura(object sender, EventArgs e)
        {
            if (!double.TryParse(tbestatura.Text, out double estatura) || estatura <= 0 || estatura > 2.5)
            {
                MessageBox.Show("Ingrese una estatura válida en metros (ejemplo: 1.75).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbestatura.Clear();
            }
        }

        private void ValidarTelefono(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(tbtelefono.Text, @"^[0-9]{10}$"))
            {
                MessageBox.Show("Ingrese un número de teléfono válido (10 dígitos).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbtelefono.Clear();
            }
        }

        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        private void btngenerar_Click(object sender, EventArgs e)
        {
            string genero = rdbhombre.Checked ? "Masculino" : (rdbmujer.Checked ? "Femenino" : "");
            string datos = $"Nombre: {tbnombre.Text}\r\n" +
                           $"Apellidos: {tbapellidos.Text}\r\n" +
                           $"Edad: {tbedad.Text}\r\n" +
                           $"Estatura: {tbestatura.Text}\r\n" +
                           $"Teléfono: {tbtelefono.Text}\r\n" +
                           $"Género: {genero}";

            MessageBox.Show(datos, "Valores registrados",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            btngenerar_Click(sender, e);
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            tbnombre.Clear();
            tbapellidos.Clear();
            tbedad.Clear();
            tbestatura.Clear();
            tbtelefono.Clear();
            rdbhombre.Checked = false;
            rdbmujer.Checked = false;
        }
    }
}

