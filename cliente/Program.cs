using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;

namespace cliente
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //cliente
            Console.Title = "Server App";
            var ipAddress = IPAddress.Parse("172.22.160.1");
            var port = 51007;

            using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                var ep = new IPEndPoint(ipAddress, port);

                Console.WriteLine("Enter name : ");
                string name = Console.ReadLine();
                try
                {
                    await socket.ConnectAsync(ep);
                    if (socket.Connected)
                    {
                        Console.WriteLine("Connected Successfully");

                        var bytes = Encoding.UTF8.GetBytes(name);
                        await socket.SendAsync(bytes);

                        while (true)
                        {
                            Console.WriteLine("Enter image name in Client folder: ");
                            var image = Console.ReadLine();
                            var imagepath = $@"C:\Users\vusal\Desktop\Client\{image}";
                            if (File.Exists(imagepath))
                            {
                                byte[] imageBytes = File.ReadAllBytes(imagepath);
                                await socket.SendAsync(imageBytes);
                            }
                            else
                            {
                                Console.WriteLine("File not found. Please enter a valid image name.");

                            }
                        }
                    }


                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

        }
    }

}
