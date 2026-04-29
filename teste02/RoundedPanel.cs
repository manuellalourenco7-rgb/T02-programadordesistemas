using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedPanel : Panel
{
    private int _cornerRadius = 20; // Raio do arredondamento
    public int CornerRadius
    {
        get { return _cornerRadius; }
        set { _cornerRadius = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        using (GraphicsPath path = new GraphicsPath())
        {
            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            int r = _cornerRadius;

            // Cria o caminho arredondado
            path.AddArc(rect.X, rect.Y, r, r, 180, 80);
            path.AddArc(rect.Width - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Width - r, rect.Height - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Height - r, r, r, 90, 90);
            path.CloseAllFigures();

            // Pinta o fundo e a borda
            this.Region = new Region(path);
            using (Pen pen = new Pen(this.BackColor, 2)) // Cor da borda
            {
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}