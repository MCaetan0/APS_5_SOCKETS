namespace Mensageiro.App;

public sealed class ReportViewerForm : Form
{
    public ReportViewerForm(string texto)
    {
        Text = "Relatório";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(640, 340);
        BackColor = Color.LightGray;

        var box = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Location = new Point(16, 16),
            Size = new Size(608, 260),
            Text = texto
        };

        var back = new Button
        {
            Text = "Voltar",
            Location = new Point(499, 290),
            Size = new Size(125, 32)
        };
        back.Click += (_, _) => Close();

        Controls.Add(box);
        Controls.Add(back);
    }
}
