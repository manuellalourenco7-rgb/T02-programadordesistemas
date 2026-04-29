using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedTextBox : UserControl
{
    private TextBox textBox1;
    private int _borderRadius = 15; // Raio do canto

    public RoundedTextBox()
    {
        // Configurações básicas
        this.AutoScaleMode = AutoScaleMode.None;
        this.BackColor = Color.White; // Cor de fundo
        this.Padding = new Padding(10); // Padding para o texto
        this.Size = new Size(200, 30);

        // Configuração do TextBox interno
        textBox1 = new TextBox();
        textBox1.BorderStyle = BorderStyle.None;
        textBox1.Location = new Point(10, 5); // Posição ajustada
        textBox1.Size = new Size(180, 20);
        this.Controls.Add(textBox1);
    }

    RoundedTextBox txtArredondado = new RoundedTextBox();
    txtArredondado.Location = new Point(50, 50);
    txtArredondado.Size = new Size(200, 30);
    txtArredondado.BorderRadius = 20; // Ajuste o raio
    txtArredondado.BorderColor = Color.Green; // Ajuste a cor
    this.Controls.Add(txtArredondado);

    // Sobrescreve o método Paint para desenhar o canto
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

        using (GraphicsPath path = new GraphicsPath())
        {
            // Cria o caminho com cantos arredondados
            path.AddArc(rect.X, rect.Y, _borderRadius, _borderRadius, 180, 90);
            path.AddArc(rect.Width - _borderRadius, rect.Y, _borderRadius, _borderRadius, 270, 90);
            path.AddArc(rect.Width - _borderRadius, rect.Height - _borderRadius, _borderRadius, _borderRadius, 0, 90);
            path.AddArc(rect.X, rect.Height - _borderRadius, _borderRadius, _borderRadius, 90, 90);
            path.CloseAllFigures();

            // Define a região e desenha a borda
            this.Region = new Region(path);
            using (Pen pen = new Pen(Color.Green, 2)) // Cor e espessura da borda
            {
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}