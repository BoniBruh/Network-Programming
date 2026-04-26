using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class TimeServer
    {
        public TimeServer(int port)
        {
            Socket server = null;

            try
            {
                // Вземаме IP адреса на машината
                IPAddress ipAddress = Dns.GetHostEntry(Dns.GetHostName()).AddressList[0];

                // Създаваме TCP socket
                server = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

                // Bind към IP + порт
                server.Bind(new IPEndPoint(ipAddress, port));

                // Слушаме максимум 10 connection queue
                server.Listen(10);

                while (true)
                {
                    // Приемаме клиент
                    Socket client = server.Accept();
                    Console.WriteLine("\nServer connected from client: {0}", client.RemoteEndPoint);

                    // Четем заявката
                    byte[] bytesReceived = new byte[1024];
                    int bytes = client.Receive(bytesReceived);
                    string request = Encoding.ASCII.GetString(bytesReceived, 0, bytes);
                    Console.WriteLine("Request: {0}", request);

                    // Подготвяме отговора – текущи дата и час
                    string response = DateTime.Now.ToString();
                    byte[] bytesSend = new byte[1024];
                    bytesSend = Encoding.ASCII.GetBytes(response);

                    // Изпращаме отговора
                    client.Send(bytesSend, 0, bytesSend.Length, SocketFlags.None);
                    Console.WriteLine("Response: {0}", response);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                if (server != null)
                {
                    server.Close();
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Портът от примера
            new TimeServer(7066);

            // Или с параметри от командния ред:
            // new TimeServer(int.Parse(args[0]));
        }
    }
}
