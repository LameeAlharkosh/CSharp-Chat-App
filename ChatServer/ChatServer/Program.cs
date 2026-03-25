using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatServer
{
    class Program
    {
        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();
            Console.WriteLine(">>> Server is Running... Waiting for Client...");

            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine(">>> Client Connected! You can start chatting.");

            NetworkStream stream = client.GetStream();

            // خيط (Thread) مخصص فقط لاستقبال الرسائل بشكل مستمر
            Thread receiveThread = new Thread(() =>
            {
                byte[] buffer = new byte[1024];
                while (true)
                {
                    try
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            string msg = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            Console.WriteLine("\nClient says: " + msg);
                        }
                    }
                    catch { break; }
                }
            });
            receiveThread.Start();

            // الجزء الرئيسي للكتابة والإرسال
            while (true)
            {
                string myMsg = Console.ReadLine();
                byte[] data = Encoding.UTF8.GetBytes(myMsg);
                stream.Write(data, 0, data.Length);
            }
        }
    }
}