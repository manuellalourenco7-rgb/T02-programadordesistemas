using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedTextBox : TextBox
{
    // Define o raio do arredondamento
    public int CornerRadius { get; set; } = 15;

    public RoundedTextBox()
    {
        // Define o estilo para suportar customização
        this.BorderStyle = BorderStyle.None;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        // Desenha a borda arredondada
        using (GraphicsPath path = new GraphicsPath())
        {
            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            int r = CornerRadius;

            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Width - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Width - r, rect.Height - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Height - r, r, r, 90, 90);
            path.CloseAllFigures();

            this.Region = new Region(path);

            // Desenha a cor da borda
            using (Pen pen = new Pen(Color.LightGray, 2))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // Garante que o componente seja redesenhado ao mudar de tamanho
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        this.Invalidate();
    }

}