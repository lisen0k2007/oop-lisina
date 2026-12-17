using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Battleship.App.Network;

public class Connection : IDisposable
{
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private readonly object _lock = new();

    public bool IsConnected => _client?.Connected == true;

    public async Task StartServerAsync(int port)
    {
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        _client = await listener.AcceptTcpClientAsync();
        listener.Stop();
        SetupStreams();
    }

    public async Task ConnectAsync(string host, int port)
    {
        _client = new TcpClient();
        await _client.ConnectAsync(host, port);
        SetupStreams();
    }

    private void SetupStreams()
    {
        var stream = _client!.GetStream();
        _reader = new StreamReader(stream, Encoding.UTF8);
        _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
    }

    public async Task SendAsync(string message)
    {
        if (_writer == null) throw new InvalidOperationException("Нет соединения");
        lock (_lock)
        {
            _writer.WriteLine(message);
        }
        await Task.CompletedTask;
    }

    public async Task<string> ReceiveAsync()
    {
        if (_reader == null) throw new InvalidOperationException("Нет соединения");
        var line = await _reader.ReadLineAsync();
        if (line == null) throw new IOException("Соединение разорвано");
        return line;
    }

    public void Dispose()
    {
        _reader?.Dispose();
        _writer?.Dispose();
        _client?.Close();
    }
}
