using Mensageiro.Core;

namespace Mensageiro.App;

public sealed class MainForm : Form
{
    private readonly Label _serverStatus = new();

    public MainForm()
    {
        AppPaths.EnsureRelatoriosFolder();

        Text = "Secretaria de Estado do Meio Ambiente";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(840, 300);
        BackColor = Color.LightGray;
        FormClosing += OnFormClosing;

        var title = new Label
        {
            Text = "Secretaria de Estado do Meio Ambiente",
            Font = new Font("Segoe UI", 16f),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(12, 12),
            Size = new Size(680, 32)
        };

        var subtitle = new Label
        {
            Text = "Sistema para troca de informações e relatórios sobre atividades industriais poluentes que afetam o Rio Tietê",
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(12, 48),
            Size = new Size(680, 28)
        };

        var serverLabel = new Label
        {
            Text = "Servidor chat:",
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(710, 12),
            Size = new Size(110, 28),
            BackColor = Color.WhiteSmoke
        };

        _serverStatus.TextAlign = ContentAlignment.MiddleCenter;
        _serverStatus.Location = new Point(710, 48);
        _serverStatus.Size = new Size(110, 28);
        RefreshServerStatus();

        var btnChat = new Button
        {
            Text = "Abrir Chat",
            Location = new Point(12, 100),
            Size = new Size(130, 36)
        };
        btnChat.Click += (_, _) => OpenChat();

        var btnReports = new Button
        {
            Text = "Relatórios",
            Location = new Point(12, 148),
            Size = new Size(130, 36)
        };
        btnReports.Click += (_, _) => OpenExistingReport();

        var btnAbout = new Button
        {
            Text = "Sobre",
            Location = new Point(12, 196),
            Size = new Size(130, 36)
        };
        btnAbout.Click += (_, _) =>
        {
            using var about = new AboutForm();
            about.ShowDialog(this);
        };

        var btnExit = new Button
        {
            Text = "Sair",
            Location = new Point(695, 250),
            Size = new Size(125, 32)
        };
        btnExit.Click += (_, _) => Application.Exit();

        Controls.Add(title);
        Controls.Add(subtitle);
        Controls.Add(serverLabel);
        Controls.Add(_serverStatus);
        Controls.Add(btnChat);
        Controls.Add(btnReports);
        Controls.Add(btnAbout);
        Controls.Add(btnExit);
        Controls.Add(HelpLabel(150, 100, "Entrar no chat para conversar com as equipes de inspetores conectadas e elaborar relatórios"));
        Controls.Add(HelpLabel(150, 148, "Acesso aos relatórios já elaborados"));
        Controls.Add(HelpLabel(150, 196, "Informações sobre a aplicação e seu objetivo"));
    }

    private static Label HelpLabel(int x, int y, string text) => new()
    {
        Text = " " + text,
        BackColor = Color.Gray,
        ForeColor = Color.White,
        Location = new Point(x, y),
        Size = new Size(660, 36),
        TextAlign = ContentAlignment.MiddleLeft
    };

    private void RefreshServerStatus()
    {
        var online = !NetworkPorts.IsPortFree(NetworkPorts.Chat);
        _serverStatus.Text = online ? "ON" : "OFF";
        _serverStatus.BackColor = online ? Color.LimeGreen : Color.IndianRed;
        _serverStatus.ForeColor = Color.Black;
    }

    private void OpenChat()
    {
        ChatServer.TryStart(out var server, out _);
        if (server is not null)
        {
            server.ReportSaved -= OnReportSaved;
            server.ReportSaved += OnReportSaved;
        }

        Hide();
        var chat = new ChatForm();
        chat.FormClosed += (_, _) =>
        {
            Show();
            RefreshServerStatus();
        };
        chat.Show();
        chat.StartChatAsync();
    }

    private void OnReportSaved(string path)
    {
        BeginInvoke(() =>
            MessageBox.Show(this, "Arquivo gerado com sucesso:\n" + path, "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Information));
    }

    private void OpenExistingReport()
    {
        using var dialog = new OpenFileDialog
        {
            InitialDirectory = AppPaths.RelatoriosFolder,
            Filter = "Arquivo de texto (*.txt)|*.txt",
            Title = "Selecione o arquivo .txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            MessageBox.Show(this, "Cancelado! Selecione a opção novamente.", "Relatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var text = TextFileReader.ReadAll(dialog.FileName);
        MessageBox.Show(this, "Arquivo carregado com sucesso", "Relatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
        using var viewer = new ReportViewerForm(text);
        viewer.ShowDialog(this);
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (e.CloseReason != CloseReason.UserClosing)
        {
            return;
        }

        var result = MessageBox.Show(this, "Deseja encerrar?", "Sair", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            e.Cancel = true;
        }
    }
}
