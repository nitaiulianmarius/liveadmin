using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Runtime.InteropServices;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace Server
{

    class myClient
    {
        public string name;
        public TcpClient client;
    }

    class myServer
    {

        public Int32 port;
        public IPAddress Addr;
        public TcpListener server;
        public myClient[] clientsList = new myClient[256];
        public Int32 maxSlot;
        public Int32 numberOfConnectedClients = 0;
        public Boolean isRun = false;

        public myServer()
        {
            isRun = false;
        }

        public myServer(Int32 p, Int32 slot, IPAddress address)
        {
            port = p;
            maxSlot = slot;

            Addr = address;
            server = new TcpListener(Addr, port);

            server.Start();

            isRun = true;
        }


        public void stop()
        {
            try
            {
                foreach (myClient client in clientsList)
                    client.client.Close();
            }
            catch { ; }

            server.Stop();

            isRun = false;
        }


        public myClient acceptClient()
        {
            if (numberOfConnectedClients < maxSlot)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();
                    String name = receiveName(client);

                    myClient myclient = new myClient();
                    myclient.client = client;
                    myclient.name = name;
                    clientsList[numberOfConnectedClients++] = myclient;

                    return myclient;
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }

        public String receiveName(TcpClient client)
        {
            Byte[] bytes = receiveMessage(client);
            return System.Text.Encoding.ASCII.GetString(bytes);
        }


        public Byte[] receiveMessage(TcpClient client)
        {
            if (isRun)
            {
                try
                {
                    NetworkStream stream = client.GetStream();
                    Byte[] lengthBytes = new Byte[sizeof(Int32)];
                    stream.ReadExactly(lengthBytes);

                    Int32 length = BitConverter.ToInt32(lengthBytes, 0);
                    Byte[] bytes = new Byte[length];
                    stream.ReadExactly(bytes);

                    return bytes;
                }
                catch
                {
                    // The client disconnected.
                    return System.Text.Encoding.ASCII.GetBytes("-1");
                }
            }
            return System.Text.Encoding.ASCII.GetBytes("-1");
        }


        public Int32 sendMessage(TcpClient client, Byte[] bytes)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                Byte[] lengthBytes = BitConverter.GetBytes(bytes.Length);
                stream.Write(lengthBytes, 0, lengthBytes.Length);
                stream.Write(bytes, 0, bytes.Length);
                return 1;
            }
            catch
            {
                return 0;
            }
        }


        public void sendMessageToAll(Byte[] bytes)
        {
            for (int i = 0; i < numberOfConnectedClients; i++)
            {
                sendMessage(clientsList[i].client, bytes);
            }
        }

    } // myServer class
} // namespace Server
