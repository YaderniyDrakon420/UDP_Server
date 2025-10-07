using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace UDP_Server
{
    internal class UDPServer
    {
        private const int _PORT = 3000;
        private UdpClient _udpServer;

        private async Task HandleClient(UdpReceiveResult result)
        {
            string message = Encoding.UTF8.GetString(result.Buffer);
            Console.WriteLine($"Получено сообщение от {result.RemoteEndPoint}: {message}");

            string responseMessage = $"Сообщение получено: {message}";
            byte[] bytes = Encoding.UTF8.GetBytes(responseMessage);

            await _udpServer.SendAsync(bytes, bytes.Length, result.RemoteEndPoint);
        }

        public async Task RunServer()
        {
            _udpServer = new UdpClient(_PORT);
            Console.WriteLine($"Сервер запущен на порту {_PORT}");

            while (true)
            {
                try
                {
                    UdpReceiveResult result = await _udpServer.ReceiveAsync();
                    _ = HandleClient(result);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        static async Task Main(string[] args)
        {
            UDPServer server = new UDPServer();
            await server.RunServer();
        }
    }
}
