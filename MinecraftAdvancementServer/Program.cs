using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;



namespace MinecraftAdvancementServer
{

    class Program
    {
        static async Task Main()
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var serverSettings = new ServerSettings();
            config.Bind(serverSettings);

            int port = serverSettings.Server.Port;

            using TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            LogInfo($"Server listening on port {port}");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                _ =  HandleClient(client, serverSettings);
            }
        }


        static async Task HandleClient(TcpClient client, ServerSettings settings)
        {
            string AdvancementURL = settings.Paths.AdvancementURL;
            string PlayersURL = settings.Paths.PlayersURL;

            var endpoint = client.Client.RemoteEndPoint;
            string clientIp = endpoint is IPEndPoint ipEndpoint ? ipEndpoint.Address.ToString() : "Unknown";

            LogInfo($"Client {clientIp} connected");

            try
            {
                using NetworkStream stream = client.GetStream();
                string request = await ReadLineAsync(stream);

                if (string.IsNullOrWhiteSpace(request))
                {
                    await WriteLineAsync(stream, "Empty request");
                    return;
                }

                var parts = request.Split("|", StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToUpperInvariant();
                LogInfo($"Received command: {command} from {clientIp}");
                

                if (parts.Length == 0)
                {
                    await WriteLineAsync(stream, "No command received");
                    return;
                }

                switch (command)
                {
                    case "GET_ADVANCEMENTS":
                        if (parts.Length < 2)
                        {
                            await WriteLineAsync(stream, "Player name needed");
                            return;
                        }
                        string playerName = parts[1];
                        if (!System.Text.RegularExpressions.Regex.IsMatch(playerName, @"^[\w\-]+$"))
                        {
                            await WriteLineAsync(stream, "Invalid player name");
                            return;
                        }
                        await ParseJsonAsync(stream, $"{AdvancementURL}{parts[1]}.json", clientIp);
                        return;

                    case "GET_PLAYERS":
                        await ParseJsonAsync(stream, PlayersURL, clientIp);
                        return;

                    default:
                        await WriteLineAsync(stream, "Unknown command");
                        return;

                }
            }
            catch (Exception ex)
            {
                LogError($"Client {clientIp}: {ex.Message}");
            }
            finally
            {
                client.Close();
                LogInfo($"Client {clientIp} disconnected");
            }
        }

        static async Task ParseJsonAsync(NetworkStream stream, string jsonPath, string clientIp)
        {
            string jsonText = "{}";
            try
            {
                jsonText = System.IO.File.ReadAllText(jsonPath);
                await SendJsonAsync(stream, jsonText, clientIp);
            }

            catch (Exception ex)
            {
                LogError($"Reading JSON file: {ex.Message}");
                string errorJson = JsonSerializer.Serialize(new { status = "error", message = ex.Message });
                await SendJsonAsync(stream, errorJson, clientIp);
            }
        }
        static async Task SendJsonAsync(NetworkStream stream, string jsonText, string clientIp)
        {
            byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonText);
            byte[] lengthPrefix = BitConverter.GetBytes(jsonBytes.Length);

            try
            {
                await stream.WriteAsync(lengthPrefix, 0, lengthPrefix.Length);
                await stream.WriteAsync(jsonBytes, 0, jsonBytes.Length);
                LogInfo($"Sent {jsonBytes.Length} bytes to client {clientIp}");
            }
            catch (IOException)
            {
                LogError($"Client {clientIp} disconnected before JSON could be sent");
                return;
            }

            
        }

        static async Task<string> ReadLineAsync(NetworkStream stream)
        {
            StringBuilder sb = new StringBuilder();
            byte[] buffer = new byte[1024];

            while (true)
            {
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                if (bytesRead == 0)
                    break;

                string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                sb.Append(chunk);

                if (chunk.Contains("\n"))
                    break;
            }

            return sb.ToString().Trim();
        }

        static async Task WriteLineAsync(NetworkStream stream, string message)
        {
            string data = message + "\n";
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            stream.Write(bytes, 0, bytes.Length);
            Console.WriteLine(data);
        }

        static void LogInfo(string message)
        {
            Console.WriteLine($"[INFO:] {DateTime.Now:HH:mm:ss} {message}");
        }
        static void LogWarn(string message)
        {
            Console.WriteLine($"[WARN:] {DateTime.Now:HH:mm:ss} {message}");
        }
        static void LogError(string message)
        {
            Console.WriteLine($"[ERROR:] {DateTime.Now:HH:mm:ss} {message}");
        }
    }
}