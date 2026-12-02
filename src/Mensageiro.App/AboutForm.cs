namespace Mensageiro.App;

public sealed class AboutForm : Form
{
    public AboutForm()
    {
        Text = "Sobre";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(640, 340);
        BackColor = Color.LightGray;

        var text = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            Location = new Point(16, 16),
            Size = new Size(608, 260),
            Font = new Font("Segoe UI", 11f),
            Text =
                "Devido aos níveis de poluição crescente do Rio Tietê desde sua nascente em Salesópolis (SP) " +
                "até a sua passagem pela região da grande São Paulo, a Secretaria de Estado do Meio Ambiente deseja saber quais " +
                "atividades industriais estão gerando tal poluição.\r\n\r\n" +
                "Esta aplicação foi desenvolvida para trocar informações das equipes de inspetores treinados e capacitados " +
                "que se revezarão dentro de cada indústria para obtenção de informações, controlando os processos e passando " +
                "informações online para a Secretaria, possibilitando a análise para verificar quais empresas estão seguindo práticas irregulares."
        };

        var close = new Button
        {
            Text = "Fechar",
            Location = new Point(499, 290),
            Size = new Size(125, 32)
        };
        close.Click += (_, _) => Close();

        Controls.Add(text);
        Controls.Add(close);
    }
}
