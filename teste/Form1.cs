using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace teste
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private GraphicsPath ArredondarBorda(Rectangle rect, int raio)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(rect.X, rect.Y, raio, raio, 180, 90);
            path.AddArc(rect.Right - raio, rect.Y, raio, raio, 270, 90);
            path.AddArc(rect.Right - raio, rect.Bottom - raio, raio, raio, 0, 90);
            path.AddArc(rect.X, rect.Bottom - raio, raio, raio, 90, 90);
            path.CloseFigure();

            return path;
        }

        private string caminhoImagem = "";

        private void btnCarregar_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Selecionar imagem";
            dlg.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                caminhoImagem = dlg.FileName;
                pictureBox1.Image = Image.FromFile(caminhoImagem);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

    }
}


