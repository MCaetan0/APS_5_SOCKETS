using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Mensageiro.Core;

public sealed class ChatServer
{
    private static readonly object Sync = new();
    private static ChatServer? _instance;

    private readonly ConcurrentDictionary<string, StreamWriter> _writers = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, byte> _users = new(StringComparer.OrdinalIgnoreCase);
    private CancellationTokenSource? _cts;
    private TcpListener? _chatListener;
    private TcpListener? _reportListener;
    private Task? _chatLoop;
    private Task? _reportLoop;

    public bool IsRunning { get; private set; }

    public static bool TryStart(out ChatServer? server, out string? error)
    {
        lock (Sync)
        {
            if (_instance is { IsRunning: true })
            {
                server = _instance;
                error = null;
                return true;
            }

            if (!NetworkPorts.IsPortFree(NetworkPorts.Chat) || !NetworkPorts.IsPortFree(NetworkPorts.Reports))
            {
                server = null;
                error = null;
                return false;
            }

            var created = new ChatServer();
            created.Start();
            _instance = created;
            server = created;
            error = null;
            return true;
        }
    }

    private void Start()
    {
        _cts = new CancellationTokenSource();
        _chatListener = new TcpListener(IPAddress.Loopback, NetworkPorts.Chat);
        _reportListener = new TcpListener(IPAddress.Loopback, NetworkPorts.Reports);
        _chatListener.Start();
        _reportListener.Start();
        IsRunning = true;

        _chatLoop = Task.Run(() => AcceptChatAsync(_cts.Token));
        _reportLoop = Task.Run(() => AcceptReportsAsync(_cts.Token));
    }

    private async Task AcceptChatAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var client = await _chatListener!.AcceptTcpClientAsync(ct);
                _ = Task.Run(() => HandleChatClientAsync(client, ct), ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                // Keep accepting other clients.
            }
        }
    }

    private async Task AcceptReportsAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var client = await _reportListener!.AcceptTcpClientAsync(ct);
                _ = Task.Run(() => HandleReportClientAsync(client, ct), ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                // Keep accepting other clients.
            }
        }
    }

    private async Task HandleChatClientAsync(TcpClient client, CancellationToken ct)
    {
        using var _ = client;
        await using var stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        await using var writer = new StreamWriter(stream, Encoding.UTF8, leaveOpen: true) { AutoFlush = true };

        string? userName = null;

        try
        {
            var attempts = 0;
            while (!ct.IsCancellationRequested)
            {
                await writer.WriteLineAsync(attempts == 0 ? "Nome Requerido" : "Nome Existente");
                var name = await reader.ReadLineAsync(ct);
                if (name is null)
                {
                    return;
                }

                name = name.Trim();
                if (name.Length == 0)
                {
                    attempts++;
                    continue;
                }

                if (_users.TryAdd(name, 0))
                {
                    userName = name;
                    _writers[name] = writer;
                    await writer.WriteLineAsync("Nome Aceito" + name);
                    break;
                }

                attempts++;
            }

            if (userName is null)
            {
                return;
            }

            while (!ct.IsCancellationRequested)
            {
                var msg = await reader.ReadLineAsync(ct);
                if (msg is null)
                {
                    break;
                }

                if (msg.StartsWith("#removeruser#", StringComparison.Ordinal))
                {
                    var removed = msg["#removeruser#".Length..];
                    RemoveUser(removed);
                }
                else if (msg.Contains("#atualizar_clientes#", StringComparison.Ordinal))
                {
                    var list = string.Join(", ", _users.Keys.OrderBy(x => x, StringComparer.OrdinalIgnoreCase));
                    await writer.WriteLineAsync("#atualizar_clientes#[" + list + "]");
                }
                else
                {
                    Broadcast(userName + ": " + msg);
                }
            }
        }
        catch
        {
            // Client disconnected.
        }
        finally
        {
            if (userName is not null)
            {
                RemoveUser(userName);
            }
        }
    }

    private async Task HandleReportClientAsync(TcpClient client, CancellationToken ct)
    {
        using var _ = client;
        await using var stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);

        try
        {
            var line = await reader.ReadLineAsync(ct);
            if (string.IsNullOrWhiteSpace(line))
            {
                return;
            }

            var report = Report.FromJsonLine(line);
            if (report is null || string.IsNullOrWhiteSpace(report.Nome))
            {
                return;
            }

            AppPaths.EnsureRelatoriosFolder();
            var safeName = string.Join("_", report.Nome.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
            var path = Path.Combine(AppPaths.RelatoriosFolder, safeName + ".txt");
            await File.WriteAllTextAsync(path, report.ToText(), Encoding.UTF8, ct);
            ReportSaved?.Invoke(path);
        }
        catch
        {
            // Ignore malformed report payloads.
        }
    }

    private void Broadcast(string message)
    {
        foreach (var pair in _writers.ToArray())
        {
            try
            {
                lock (pair.Value)
                {
                    pair.Value.WriteLine(message);
                }
            }
            catch
            {
                RemoveUser(pair.Key);
            }
        }
    }

    private void RemoveUser(string userName)
    {
        _users.TryRemove(userName, out _);
        _writers.TryRemove(userName, out _);
    }

    public event Action<string>? ReportSaved;
}
