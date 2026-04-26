using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Client
{
    public class TimeClient
    {
        public TimeClient(string host, int port)
        {
            Socket socket = null;

            string request = "What day time is now?";
            byte[] bytesSend = Encoding.ASCII.GetBytes(request);
            byte[] bytesReceived = new byte[1024];

            try
            {
                // 6 пъти ще се свържем, ще питаме и ще получим отговор
                for (int i = 0; i < 6; i++)
                {
                    // Намираме IP адреса по hostname
                    IPAddress ipAddress = Dns.GetHostEntry(host).AddressList[0];

                    // Създаваме TCP socket
                    socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

                    // Свързваме се към сървъра
                    socket.Connect(new IPEndPoint(ipAddress, port));
                    Console.WriteLine("\nClient connected to server: {0}", socket.RemoteEndPoint);

                    // Изпращаме заявката
                    socket.Send(bytesSend, 0, bytesSend.Length, SocketFlags.None);
                    Console.WriteLine("Request: {0}", request);

                    // Четем отговора
                    int bytes = socket.Receive(bytesReceived);
                    string response = Encoding.ASCII.GetString(bytesReceived, 0, bytes);
                    Console.WriteLine("Response: {0}", response);

                    // Затваряме връзката
                    socket.Close();

                    // Малка пауза (2.5 сек), за да виждаме ясно отделните заявки
                    Thread.Sleep(2500);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Console.ReadKey();
                socket = null;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Локална машина + порт от примера
            new TimeClient("127.0.0.1", 7066);

            // Или с параметри от командния ред:
            // new TimeClient(args[0], int.Parse(args[1]));
        }
    }
}
