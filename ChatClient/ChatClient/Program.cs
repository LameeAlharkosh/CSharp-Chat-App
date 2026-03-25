using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ChatClient
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                TcpClient client = new TcpClient("127.0.0.1", 5000);
                Console.WriteLine(">>> Connected to Server! Start typing...");

                NetworkStream stream = client.GetStream();

                // خيط (Thread) لاستقبال رسائل السيرفر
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
                                Console.WriteLine("\nServer says: " + msg);
                            }
                        }
                        catch { break; }
                    }
                });
                receiveThread.Start();

                // الجزء الرئيسي للكتابة
                while (true)
                {
                    string myMsg = Console.ReadLine();
                    byte[] data = Encoding.UTF8.GetBytes(myMsg);
                    stream.Write(data, 0, data.Length);
                }
            }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }
}