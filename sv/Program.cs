using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

namespace sv
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            //server
            Console.Title = "Server App";
            var ipAddress = IPAddress.Parse("172.22.160.1");
            var port = 51007 ;

            Dictionary<string, string> clients = new Dictionary<string, string>();

            using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                var ep = new IPEndPoint(ipAddress, port);
                socket.Bind(ep);
                socket.Listen(10);

                Console.WriteLine($"Listen over : {socket.LocalEndPoint}");

                while (true)
                {
                    var length = 0;
                    var client = await socket.AcceptAsync();

                    var bytes = new byte[10000000];
                    length = await client.ReceiveAsync(bytes);
                    var name = Encoding.UTF8.GetString(bytes, 0, length);

                    Console.WriteLine($"{name} connected");

                    clients.Add(client.RemoteEndPoint.ToString(), name);

                    _ = Task.Run(async () =>
                    {

                        do
                        {
                            length = await client.ReceiveAsync(bytes);
                            if (length == 0)
                            {
                                break;
                            }
                            var clientName = clients.GetValueOrDefault(client.RemoteEndPoint.ToString());
                            string saveto = @"C:\Users\vusal\Desktop\Server\";
                            string savePath = $@"{saveto}{clientName}_{Guid.NewGuid()}.jpg";

                            
                            using (var fs = new FileStream(savePath, FileMode.Create))
                            {
                                await fs.WriteAsync(bytes, 0, length);
                            }

                            Console.WriteLine($"{clientName} :send photo");

                            //if (message == "exit")
                            //{
                            //    client.Shutdown(SocketShutdown.Both);
                            //    client.Dispose();
                            //    break;
                            //}
                        } while (true);
                    });
                }
            }

        }
    }

}
