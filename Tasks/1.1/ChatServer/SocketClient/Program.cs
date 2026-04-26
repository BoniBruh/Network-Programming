using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Socket Chat - CLIENT";

            try
            {

                string hostName = Dns.GetHostName();
                Console.WriteLine($"Host name: {hostName}");

                IPHostEntry hostEntry = Dns.GetHostEntry(hostName);


                IPAddress ipAddress = hostEntry.AddressList
                    .First(a => a.AddressFamily == AddressFamily.InterNetwork);

                Console.WriteLine($"Server IP Address: {ipAddress}");


                IPEndPoint remoteEndPoint = new IPEndPoint(ipAddress, 11000);
                Console.WriteLine($"Will connect to: {remoteEndPoint}");


                Socket sender = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);


                sender.Connect(remoteEndPoint);
                Console.WriteLine($"Connected to server at: {sender.RemoteEndPoint}");
                Console.WriteLine("Type messages and press Enter to send. Type 'exit' to quit.");
                Console.WriteLine();

                while (true)
                {
                    Console.Write("You: ");
                    string input = Console.ReadLine() ?? string.Empty;


                    string messageToSend = input + "<EOF>";
                    byte[] msg = Encoding.ASCII.GetBytes(messageToSend);


                    sender.Send(msg);

                    if (input == "exit")
                    {

                        break;
                    }
                }


                sender.Shutdown(SocketShutdown.Both);
                sender.Close();

                Console.WriteLine("Client finished. Press any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Client error: " + ex.Message);
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }
    }
}
