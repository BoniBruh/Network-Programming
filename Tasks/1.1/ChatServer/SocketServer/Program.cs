using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Socket Chat - SERVER";

            try
            {

                string hostName = Dns.GetHostName();
                Console.WriteLine($"Host name: {hostName}");

                IPHostEntry hostEntry = Dns.GetHostEntry(hostName);


                IPAddress ipAddress = hostEntry.AddressList
                    .First(a => a.AddressFamily == AddressFamily.InterNetwork);

                Console.WriteLine($"IP Address: {ipAddress}");


                IPEndPoint localEndPoint = new IPEndPoint(ipAddress, 11000);
                Console.WriteLine($"Listening on: {localEndPoint}");


                Socket listener = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);


                listener.Bind(localEndPoint);
                listener.Listen(10); 

                Console.WriteLine("Waiting for a connection...");


                Socket handler = listener.Accept();
                Console.WriteLine($"Client connected from: {handler.RemoteEndPoint}");


                byte[] buffer = new byte[1024];

                while (true) 
                {
                    string data = string.Empty;


                    while (true)
                    {
                        int bytesReceived = handler.Receive(buffer);
                        data += Encoding.ASCII.GetString(buffer, 0, bytesReceived);


                        if (data.Contains("<EOF>"))
                        {
                            break;
                        }
                    }


                    string message = data.Replace("<EOF>", string.Empty);

                    if (message == "exit")
                    {
                        Console.WriteLine("Received 'exit'. Clearing messages and shutting down...");
                        Console.Clear();
                        Console.WriteLine("Goodbye");


                        handler.Shutdown(SocketShutdown.Both);
                        handler.Close();
                        listener.Close();

                        break;
                    }


                    Console.WriteLine($"Client says: {message}");
                }

                Console.WriteLine("Press any key to exit server...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Server error: " + ex.Message);
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}
