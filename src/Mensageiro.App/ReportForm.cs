using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using Mensageiro.Core;

namespace Mensageiro.App;

public sealed class ReportForm : Form
{
    private readonly string _createdBy;
    private bool _forceClose;
    private readonly TextBox _name = new();
    private readonly TextBox _company = new();
    private readonly TextBox _cnpj = new();
    private readonly TextBox _description = new();
    private readonly TextBox _info = new();
    private readonly Label _errors = new();
    private readonly ComboBox _day = new();
    private readonly ComboBox _month = new();
    private readonly ComboBox _year = new();

    public ReportForm(string createdBy)
    {
        _createdBy = createdBy;

        Text = "Relatório iniciado por: " + createdBy;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(640, 640);
        BackColor = Color.DimGray;
        FormClosing += OnFormClosing;

        AddLabeled(_name, "Nome do relatório:", 12);
        AddLabeled(_company, "Nome da empresa:", 56);
        AddLabeled(_cnpj, "CNPJ:", 100);
        _cnpj.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        };
        _cnpj.TextChanged += (_, _) =>
        {
            var digits = Regex.Replace(_cnpj.Text, @"\D", string.Empty);
            if (digits != _cnpj.Text)
            {
                _cnpj.Text = digits;
                _cnpj.SelectionStart = _cnpj.Text.Length;
            }
        };

        var dataLabel = new Label
        {
            Text = "Data:",
            ForeColor = Color.White,
            Location = new Point(12, 144),
            Size = new Size(120, 32)
        };
        Controls.Add(dataLabel);

        for (var d = 1; d <= 31; d++)
        {
            _day.Items.Add(d.ToString());
        }

        for (var m = 1; m <= 12; m++)
        {
            _month.Items.Add(m.ToString());
        }

        var currentYear = DateTime.Now.Year;
        for (var y = 2022; y <= currentYear + 1; y++)
        {
            _year.Items.Add(y.ToString());
        }

        _day.SelectedIndex = Math.Min(DateTime.Now.Day - 1, _day.Items.Count - 1);
        _month.SelectedIndex = DateTime.Now.Month - 1;
        _year.SelectedItem = currentYear.ToString();

        _day.Location = new Point(140, 144);
        _day.Size = new Size(150, 32);
        _month.Location = new Point(300, 144);
        _month.Size = new Size(150, 32);
        _year.Location = new Point(460, 144);
        _year.Size = new Size(150, 32);
        Controls.Add(_day);
        Controls.Add(_month);
        Controls.Add(_year);

        var descLabel = new Label
        {
            Text = "Descrição:",
            ForeColor = Color.White,
            Location = new Point(12, 188),
            Size = new Size(120, 32)
        };
        _description.Multiline = true;
        _description.Location = new Point(140, 188);
        _description.Size = new Size(470, 52);
        Controls.Add(descLabel);
        Controls.Add(_description);

        var infoLabel = new Label
        {
            Text = "Informações:",
            ForeColor = Color.White,
            Location = new Point(12, 252),
            Size = new Size(120, 32)
        };
        _info.Multiline = true;
        _info.ScrollBars = ScrollBars.Vertical;
        _info.Location = new Point(140, 252);
        _info.Size = new Size(470, 280);
        Controls.Add(infoLabel);
        Controls.Add(_info);

        _errors.ForeColor = Color.OrangeRed;
        _errors.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        _errors.Location = new Point(12, 544);
        _errors.Size = new Size(600, 32);
        Controls.Add(_errors);

        var cancel = new Button
        {
            Text = "Cancelar",
            Location = new Point(12, 588),
            Size = new Size(160, 32)
        };
        cancel.Click += (_, _) =>
        {
            _forceClose = true;
            Close();
        };

        var save = new Button
        {
            Text = "Salvar Relatório",
            Location = new Point(450, 588),
            Size = new Size(160, 32)
        };
        save.Click += async (_, _) => await SaveAsync();

        Controls.Add(cancel);
        Controls.Add(save);
    }

    private void AddLabeled(TextBox box, string label, int y)
    {
        Controls.Add(new Label
        {
            Text = label,
            ForeColor = Color.White,
            Location = new Point(12, y),
            Size = new Size(120, 32)
        });
        box.Location = new Point(140, y);
        box.Size = new Size(470, 32);
        Controls.Add(box);
    }

    private async Task SaveAsync()
    {
        _errors.Text = string.Empty;
        var issues = new List<string>();

        if (string.IsNullOrWhiteSpace(_name.Text))
        {
            issues.Add("'Nome do relatório inválido'");
        }

        if (string.IsNullOrWhiteSpace(_company.Text))
        {
            issues.Add("'Nome da empresa inválido'");
        }

        if (string.IsNullOrWhiteSpace(_cnpj.Text) || _cnpj.Text.Length != 14)
        {
            issues.Add("'CNPJ inválido'");
        }

        if (string.IsNullOrWhiteSpace(_description.Text))
        {
            issues.Add("'Descrição inválida'");
        }

        if (string.IsNullOrWhiteSpace(_info.Text))
        {
            issues.Add("'Informações inválidas'");
        }

        if (issues.Count > 0)
        {
            MessageBox.Show(this, "Preencha todos os campos da forma correta!", "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _errors.Text = string.Join(" ", issues);
            return;
        }

        var report = new Report
        {
            Nome = _name.Text.Trim(),
            Descricao = _description.Text.Trim(),
            Data = $"{_day.SelectedItem}/{_month.SelectedItem}/{_year.SelectedItem}",
            NomeEmpresa = _company.Text.Trim(),
            Cnpj = _cnpj.Text.Trim(),
            Informacoes = _info.Text.Trim(),
            CriadoPor = _createdBy
        };

        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(NetworkPorts.Host, NetworkPorts.Reports);
            await using var stream = client.GetStream();
            await using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
            await writer.WriteLineAsync(report.ToJsonLine());
            MessageBox.Show(this, "Relatório enviado com sucesso.", "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _forceClose = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Erro ao enviar relatório:\n" + ex.Message, "Relatório", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnFormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_forceClose || e.CloseReason != CloseReason.UserClosing)
        {
            return;
        }

        var result = MessageBox.Show(this, "Deseja cancelar a criação do relatório?", "Relatório", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (result != DialogResult.Yes)
        {
            e.Cancel = true;
        }
    }
}
