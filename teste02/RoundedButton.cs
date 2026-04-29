using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundButton : Button
{
    protected override void OnPaint(PaintEventArgs e)
    {

        // Define modos de alta qualidade para suavizar
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

        // Cria o caminho gráfico (arredondamento)
        GraphicsPath path = new GraphicsPath();
        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
        path.AddArc(0, this.Height - radius, radius, radius, 90, 90);
        path.CloseAllFigures();

        // Aplica o arredondamento ao botão
        this.Region = new Region(path);

        // Desenha o fundo e a borda
        using (SolidBrush brush = new SolidBrush(this.BackColor))
        {
            e.Graphics.FillPath(brush, path);
        }

        // Desenha a borda (opcional)
        using (Pen pen = new Pen(this.BackColor, 2))
        {
            e.Graphics.DrawPath(pen, path);
        }

        // Desenha o texto do botão
        TextRenderer.DrawText(e.Graphics, this.Text, this.Font,
            new Rectangle(0, 0, this.Width, this.Height), this.ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

