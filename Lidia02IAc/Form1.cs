using System;
using System.Drawing;
using System.Windows.Forms;

namespace Practica02
{
    public class MainForm : Form
    {
        private Label lblNombre;
        private TextBox txtNombre;
        private Button btnAceptar;
        private Button btnCancelar;

        public MainForm()
        {
            // Ventana
            Text = "Práctica 02 C#";
            ClientSize = new Size(520, 480);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.WhiteSmoke;

            // Controles
            lblNombre = new Label
            {
                Text = "Ingrese Nombre:",
                Font = new Font("Arial", 12),
                Location = new Point(120, 100),
                AutoSize = true
            };

            txtNombre = new TextBox
            {
                Font = new Font("Arial", 12),
                Location = new Point(120, 160),
                Width = 200
            };

            btnAceptar = new Button
            {
                Text = "Aceptar",
                Font = new Font("Arial", 11, FontStyle.Bold),
                BackColor = Color.Pink,
                ForeColor = Color.Black,
                Location = new Point(140, 200),
                Size = new Size(80, 30)
            };
            btnAceptar.Click += (s, e) =>
                MessageBox.Show($"Nombre ingresado: {txtNombre.Text}", "Información");

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Font = new Font("Arial", 11, FontStyle.Bold),
                BackColor = Color.Pink,
                ForeColor = Color.Black,
                Location = new Point(240, 200),
                Size = new Size(80, 30)
            };
            btnCancelar.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblNombre, txtNombre, btnAceptar, btnCancelar });
        }

        private TextBox textBox1;

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(199, 112);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Pink;
            this.button1.Location = new System.Drawing.Point(83, 189);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Aceptar";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Pink;
            this.button2.Location = new System.Drawing.Point(280, 189);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "Cancelar";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(102, 118);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nombre";
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(501, 391);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.textBox1);
            this.Name = "MainForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Button button1;
        private Button button2;
        private Label label1;
    }
}
