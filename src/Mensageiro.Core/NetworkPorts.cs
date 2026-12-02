using System.Net;
using System.Net.Sockets;

namespace Mensageiro.Core;

public static class NetworkPorts
{
    public const int Chat = 54320;
    public const int Reports = 54321;
    public const string Host = "127.0.0.1";

    public static bool IsPortFree(int port)
    {
        TcpListener? listener = null;
        try
        {
            listener = new TcpListener(IPAddress.Loopback, port);
            listener.Start();
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
        finally
        {
            listener?.Stop();
        }
    }
}
