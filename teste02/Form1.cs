using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace teste02
{ 

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Define o arredondamento para o GroupBox desejado
            SetRoundedGroupBox(groupBox1, 20); // 20 é o raio do arredondamento
        }

        private void SetRoundedGroupBox(GroupBox gb, int radius)
        {
            Rectangle rect = new Rectangle(0, 0, gb.Width, gb.Height);
            GraphicsPath path = new GraphicsPath();

            // Desenha os arcos e linhas para criar o retângulo arredondado
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            gb.Region = new Region(path);
        }

        private void AplicarBordaArredondada(Control ctrl)
        {
            // Define o raio do arredondamento (quanto maior, mais redondo)
            int raio = 10;

            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(0, 0, raio, raio, 180, 90);
            gp.AddArc(ctrl.Width - raio, 0, raio, raio, 270, 90);
            gp.AddArc(ctrl.Width - raio, ctrl.Height - raio, raio, raio, 0, 90);
            gp.AddArc(0, ctrl.Height - raio, raio, raio, 90, 90);

            // Aplica o formato ao controle
            ctrl.Region = new Region(gp);
        }

        public void ArredondarBotao(Button btn, int raio)
        {
            GraphicsPath gp = new GraphicsPath();
            gp.AddArc(0, 0, raio, raio, 180, 90);
            gp.AddArc(btn.Width - raio, 0, raio, raio, 270, 90);
            gp.AddArc(btn.Width - raio, btn.Height - raio, raio, raio, 0, 90);
            gp.AddArc(0, btn.Height - raio, raio, raio, 90, 90);
            btn.Region = new Region(gp);
        }


        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
        
            GroupBox box = (GroupBox)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Define a cor e espessura da borda
            using (Pen pen = new Pen(Color.Gray, 2))
            {
                int radius = 20;
                Rectangle rect = new Rectangle(1, 1, box.Width - 3, box.Height - 3);
                GraphicsPath path = new GraphicsPath();

                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
                path.CloseAllFigures();

                box.Region = new Region(path);
                e.Graphics.DrawPath(pen, path); // Desenha a borda
            }

            // Itera por todos os controles dentro do GroupBox
            foreach (Control ctrl in groupBox1.Controls)
            {
                // Verifica se o controle é um TextBox
                if (ctrl is TextBox txt)
                {
                    if (double.TryParse(txt.Text, out double valor))
                    {
                        // Arredonda para 2 casas decimais usando Math.Round
                        txt.Text = Math.Round(valor, 2).ToString();
                    }
                }
            }

            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is TextBox)
                {
                    // Chama sua função customizada de borda arredondada
                    AplicarBordaArredondada(ctrl);
                }
            }

        }


    }
}

