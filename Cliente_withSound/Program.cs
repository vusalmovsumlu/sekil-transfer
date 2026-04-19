using Pv;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Cliente_withSound
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "Client App";
            var ipAddress = IPAddress.Parse("172.22.160.1");
            var port = 51007;
            PvRecorder recorder = PvRecorder.Create(frameLength: 512);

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

                        Console.WriteLine("Press S to start audio recording...");
                        Console.WriteLine("Press E to stop audio recording...");

                        while (true)
                        {
                            var key = Console.ReadKey(true).Key;

                            if (key == ConsoleKey.S && !recorder.IsRecording)
                            {
                                recorder.Start();
                                Console.WriteLine("\nRecording...");

                                _ = Task.Run(async () =>
                                {
                                    while (recorder.IsRecording)
                                    {
                                        short[] audioFrame = recorder.Read();
                                        var audioBytes = new byte[audioFrame.Length * 2];
                                        Buffer.BlockCopy(audioFrame, 0, audioBytes, 0, audioBytes.Length);
                                        await socket.SendAsync(audioBytes);
                                    }
                                });
                            }
                            else if (key == ConsoleKey.E && recorder.IsRecording)
                            {
                                recorder.Stop();
                                Console.WriteLine("\nStopped.");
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