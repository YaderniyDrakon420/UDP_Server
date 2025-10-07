using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace UPD_Client
{
    internal class MyUdpClient
    {
        private const string _HOST = "127.0.0.1";
        private const int _PORT = 3000;

        public async Task SendMessage(string mes)
        {
            using (var udpClient = new UdpClient(_HOST, _PORT))
            {
                byte [] buffer = System.Text.Encoding.UTF8.GetBytes(mes);
                await udpClient.SendAsync(buffer, buffer.Length);
                Console.WriteLine($"Сообщение отправлено {mes}");
                UdpReceiveResult result = await udpClient.ReceiveAsync();
                string response = Encoding.UTF8.GetString(result.Buffer);
                Console.WriteLine($"Ответ от сервера: {response}");
            }
        }

        static async Task Main(string[] args)
        {
            var client = new MyUdpClient();
            Console.WriteLine("Введите сообщение для отправки:");
            string mes = Console.ReadLine();
            await client.SendMessage(mes);

        }
    }
}
