using System.Net;
using System.Net.Sockets;
using System.Text;

namespace LookupFoundation.UI.Avalonia.Tests.Markdown;

/// <summary>
///     Represents a local server that returns one picture and records the requested paths.
/// </summary>
internal sealed class PictureServer : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, port: 0);
    private readonly byte[] _picture;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PictureServer" /> class.
    /// </summary>
    /// <param name="picture">The content of the picture.</param>
    public PictureServer(byte[] picture)
    {
        _picture = picture;
        _listener.Start();
        Address = $"http://{_listener.LocalEndpoint}";
        _ = Task.Run(AcceptAsync);
    }

    /// <summary>
    ///     Gets the address of the server. Each path that ends in <c>.png</c> returns the picture.
    /// </summary>
    public string Address { get; }

    /// <summary>
    ///     Stops the server. Each later connection fails.
    /// </summary>
    public void Stop()
    {
        _listener.Stop();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _listener.Dispose();
    }

    private async Task AcceptAsync()
    {
        try
        {
            while (true)
            {
                // The client can open a connection and send no request
                _ = RespondAsync(await _listener.AcceptTcpClientAsync());
            }
        }
        catch (Exception exception) when (exception is InvalidOperationException or SocketException)
        {
        }
    }

    private async Task RespondAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                await using var stream = client.GetStream();
                using var reader = new StreamReader(stream, Encoding.ASCII);
                var requestLine = await reader.ReadLineAsync();
                while (await reader.ReadLineAsync() is { Length: > 0 })
                {
                }

                if (requestLine?.EndsWith(".png HTTP/1.1", StringComparison.Ordinal) is not true)
                {
                    await stream.WriteAsync("HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\nConnection: close\r\n\r\n"u8.ToArray());

                    return;
                }

                await stream.WriteAsync(Encoding.ASCII.GetBytes($"HTTP/1.1 200 OK\r\nContent-Type: image/png\r\nContent-Length: {_picture.Length}\r\nConnection: close\r\n\r\n"));
                await stream.WriteAsync(_picture);
            }
            catch (IOException)
            {
                // The view cancels a request when it renders the text again
            }
        }
    }
}
