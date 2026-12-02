using System.Net.Sockets;
using System.Text;
using Mensageiro.Core;

namespace Mensageiro.App;

public sealed class ChatForm : Form
{
    private readonly TextBox _conversation = new();
    private readonly TextBox _message = new();
    private readonly TextBox _users = new();
    private readonly Label _userName = new();
    private readonly Button _send = new();

    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private CancellationTokenSource? _cts;
    private string _currentUser = string.Empty;

    public ChatForm()
    {
        Text = "Chat";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(880, 640);
        BackColor = Color.DimGray;
        FormClosing += OnFormClosing;

        var connectedLabel = new Label
        {
            Text = " Conectado como:",
            BackColor = Color.Gray,
            ForeColor = Color.Black,
            Location = new Point(12, 12),
            Size = new Size(120, 32),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _userName.BackColor = Color.LightGray;
        _userName.TextAlign = ContentAlignment.MiddleCenter;
        _userName.Location = new Point(140, 12);
        _userName.Size = new Size(520, 32);
        _userName.Visible = false;

        var viewReports = new Button
        {
            Text = "Ver relatórios",
            Location = new Point(680, 12),
            Size = new Size(180, 32)
        };
        viewReports.Click += (_, _) => OpenExistingReport();

        var createReport = new Button
        {
            Text = "Criar relatório",
            Location = new Point(680, 52),
            Size = new Size(180, 32)
        };
        createReport.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_currentUser))
            {
                MessageBox.Show(this, "Conecte-se ao chat antes de criar um relatório.", "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new ReportForm(_currentUser);
            form.ShowDialog(this);
        };

        var usersLabel = new Label
        {
            Text = " Usuários conectados:",
            BackColor = Color.Gray,
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(680, 96),
            Size = new Size(180, 32)
        };

        _conversation.Multiline = true;
        _conversation.ReadOnly = true;
        _conversation.ScrollBars = ScrollBars.Vertical;
        _conversation.Location = new Point(12, 56);
        _conversation.Size = new Size(650, 500);

        _users.Multiline = true;
        _users.ReadOnly = true;
        _users.ScrollBars = ScrollBars.Vertical;
        _users.BackColor = Color.LightGray;
        _users.Location = new Point(680, 136);
        _users.Size = new Size(180, 420);

        var messageLabel = new Label
        {
            Text = " Mensagem:",
            BackColor = Color.Gray,
            Location = new Point(12, 568),
            Size = new Size(90, 32),
            TextAlign = ContentAlignment.MiddleLeft
        };

        _message.Location = new Point(110, 568);
        _message.Size = new Size(470, 32);
        _message.Enabled = false;
        _message.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SendMessage();
            }
        };

        _send.Text = "Enviar";
        _send.Location = new Point(590, 568);
        _send.Size = new Size(72, 32);
        _send.Click += (_, _) => SendMessage();

        var refreshUsers = new Button
        {
            Text = "Atualizar Usuários",
            Location = new Point(680, 568),
            Size = new Size(180, 32)
        };
        refreshUsers.Click += (_, _) => _writer?.WriteLine("#atualizar_clientes#");

        Controls.Add(connectedLabel);
        Controls.Add(_userName);
        Controls.Add(viewReports);
        Controls.Add(createReport);
        Controls.Add(usersLabel);
        Controls.Add(_conversation);
        Controls.Add(_users);
        Controls.Add(messageLabel);
        Controls.Add(_message);
        Controls.Add(_send);
        Controls.Add(refreshUsers);
    }

    public async void StartChatAsync()
    {
        try
        {
            // Give local server a brief moment if this process just started it.
            await Task.Delay(150);

            _client = new TcpClient();
            await _client.ConnectAsync(NetworkPorts.Host, NetworkPorts.Chat);
            var stream = _client.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8);
            _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
            _cts = new CancellationTokenSource();
            _ = Task.Run(() => ListenLoopAsync(_cts.Token));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Erro ao conectar no chat:\n" + ex.Message, "Chat", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
        }
    }

    private async Task ListenLoopAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested && _reader is not null)
            {
                var msg = await _reader.ReadLineAsync(ct);
                if (msg is null)
                {
                    break;
                }

                await HandleServerMessageAsync(msg);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown.
        }
        catch
        {
            BeginInvoke(() => AppendChat("Conexão encerrada."));
        }
    }

    private Task HandleServerMessageAsync(string msg)
    {
        if (msg == "Nome Requerido")
        {
            BeginInvoke(AskUserName);
            return Task.CompletedTask;
        }

        if (msg == "Nome Existente")
        {
            BeginInvoke(() =>
            {
                var name = PromptName("Informe outro nome válido | nome em uso...");
                if (!string.IsNullOrWhiteSpace(name))
                {
                    _writer?.WriteLine(name);
                }
            });
            return Task.CompletedTask;
        }

        if (msg.StartsWith("Nome Aceito", StringComparison.Ordinal))
        {
            var name = msg["Nome Aceito".Length..];
            BeginInvoke(() =>
            {
                _currentUser = name;
                _userName.Text = name;
                _userName.Visible = true;
                _message.Enabled = true;
                _writer?.WriteLine("#atualizar_clientes#");
            });
            return Task.CompletedTask;
        }

        if (msg.Contains("encerrarchat", StringComparison.Ordinal))
        {
            BeginInvoke(() =>
            {
                AppendChat(msg + "\r\nChat encerrado...");
                _message.Text = "Chat encerrado!";
                _message.Enabled = false;
                _send.Visible = false;
            });
            return Task.CompletedTask;
        }

        if (msg.Contains("#atualizar_clientes#", StringComparison.Ordinal))
        {
            var aux = msg.Replace("#atualizar_clientes#", string.Empty)
                .Replace("[", string.Empty)
                .Replace("]", string.Empty)
                .Replace(" ", string.Empty)
                .Replace(",", "\r\n");
            BeginInvoke(() => _users.Text = aux);
            return Task.CompletedTask;
        }

        BeginInvoke(() => AppendChat(msg.Replace("##", string.Empty)));
        return Task.CompletedTask;
    }

    private void AskUserName()
    {
        string? name = null;
        while (string.IsNullOrWhiteSpace(name))
        {
            name = PromptName("Informe um nome de usuário:");
            if (name is null)
            {
                Close();
                return;
            }
        }

        _writer?.WriteLine(name.Trim());
    }

    private string? PromptName(string prompt)
    {
        return InputDialog.Prompt(this, "Chat", prompt);
    }

    private void SendMessage()
    {
        if (string.IsNullOrWhiteSpace(_message.Text))
        {
            MessageBox.Show(this, "Insira um texto no campo!", "Chat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _writer?.WriteLine(_message.Text);
        _message.Clear();
    }

    private void AppendChat(string text)
    {
        _conversation.AppendText(text + Environment.NewLine);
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

        var result = MessageBox.Show(this, "Deseja encerrar o chat?", "Chat", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            e.Cancel = true;
            return;
        }

        try
        {
            if (!string.IsNullOrWhiteSpace(_currentUser))
            {
                _writer?.WriteLine("#removeruser#" + _currentUser);
            }
        }
        catch
        {
            // Ignore shutdown errors.
        }

        _cts?.Cancel();
        _client?.Close();

        using var about = new AboutForm();
        about.ShowDialog();
    }
}
