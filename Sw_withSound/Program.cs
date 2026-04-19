using NAudio.Wave;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Sw_withSound
{
    public class Program
    {
        // Səs mesajlarını yaddaşda saxlamaq üçün növbə (Queue)
        static Queue<byte[]> voiceMessages = new Queue<byte[]>();
        static WaveOutEvent waveOut;
        static RawSourceWaveStream audioStream;

        static async Task Main(string[] args)
        {
            Console.Title = "Server App - WhatsApp Style";
            var ipAddress = IPAddress.Parse("192.168.2.112"); // Bütün şəbəkələrdən qəbul edir
            var port = 51007;

            Dictionary<string, string> clients = new Dictionary<string, string>();

            // Klaviaturanı dinləyən arxa plan prosesi (S və Esc üçün)
            _ = Task.Run(() => HandleKeyboard());

            using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {
                var ep = new IPEndPoint(ipAddress, port);
                socket.Bind(ep);
                socket.Listen(10);

                Console.WriteLine($"Server dinləyir : {socket.LocalEndPoint}");
                Console.WriteLine("-------------------------------------------------");

                while (true)
                {
                    var client = await socket.AcceptAsync();
                    var bytes = new byte[1024];
                    var length = await client.ReceiveAsync(bytes);
                    var name = Encoding.UTF8.GetString(bytes, 0, length);

                    Console.WriteLine($"{name} qoşuldu!");
                    clients.Add(client.RemoteEndPoint.ToString(), name);

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            while (true)
                            {
                                // 1. Əvvəlcə gələn səs faylının HƏCMİNİ (ölçüsünü) oxuyuruq (4 bayt int)
                                byte[] lengthBuffer = new byte[4];
                                int received = await ReceiveExact(client, lengthBuffer, 4);
                                if (received == 0) break; // Bağlantı kəsildi

                                int audioLength = BitConverter.ToInt32(lengthBuffer, 0);

                                // 2. İndi isə o həcmdə SƏS DATASINI oxuyuruq
                                byte[] audioBuffer = new byte[audioLength];
                                await ReceiveExact(client, audioBuffer, audioLength);

                                // Səsi növbəyə əlavə edirik
                                voiceMessages.Enqueue(audioBuffer);

                                Console.WriteLine($"\n[YENİ MESAJ] {name} sizə səs mesajı göndərdi!");
                                Console.WriteLine("-> Oxutmaq üçün 'S', Dayandırmaq üçün 'Esc' basın.");
                            }
                        }
                        catch
                        {
                            Console.WriteLine($"{name} ayrıldı.");
                        }
                    });
                }
            }
        }

        // Serverdə S və Esc düymələrini idarə edən funksiya
        static void HandleKeyboard()
        {
            while (true)
            {
                var key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.S)
                {
                    if (voiceMessages.Count > 0)
                    {
                        var msg = voiceMessages.Dequeue(); // Növbədəki ilk mesajı götür
                        PlayAudio(msg);
                    }
                    else
                    {
                        Console.WriteLine("Oxunmamış yeni səs mesajı yoxdur.");
                    }
                }
                else if (key == ConsoleKey.Escape)
                {
                    StopAudio();
                }
            }
        }

        static void PlayAudio(byte[] audioBytes)
        {
            StopAudio(); // Əvvəlki səs çalınırsa, onu dayandır

            waveOut = new WaveOutEvent();
            var waveFormat = new WaveFormat(16000, 16, 1);
            audioStream = new RawSourceWaveStream(new MemoryStream(audioBytes), waveFormat);

            waveOut.Init(audioStream);
            waveOut.Play();
            Console.WriteLine("[OXUNUR...] Səs çalınır. (Kəsmək üçün 'Esc' basın)");
        }

        static void StopAudio()
        {
            if (waveOut != null && waveOut.PlaybackState == PlaybackState.Playing)
            {
                waveOut.Stop();
                waveOut.Dispose();
                audioStream?.Dispose();
                Console.WriteLine("[DAYANDIRILDI] Səs kəsildi.");
            }
        }

        // TCP üzərindən böyük paketlərin qırılmadan tam gəlməsini təmin edən funksiya
        static async Task<int> ReceiveExact(Socket socket, byte[] buffer, int size)
        {
            int totalRead = 0;
            while (totalRead < size)
            {
                int read = await socket.ReceiveAsync(new ArraySegment<byte>(buffer, totalRead, size - totalRead), SocketFlags.None);
                if (read == 0) return 0;
                totalRead += read;
            }
            return totalRead;
        }
    }
}