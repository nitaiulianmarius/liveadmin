using System;
using System.Net;

namespace Server
{
    internal static class ConnectionSettings
    {
        private const int DefaultPort = 27015;

        public static IPAddress BindAddress
        {
            get
            {
                string value = Environment.GetEnvironmentVariable("LIVEADMIN_BIND_HOST");
                return IPAddress.TryParse(value, out IPAddress address) ? address : IPAddress.Loopback;
            }
        }

        public static int Port
        {
            get
            {
                string value = Environment.GetEnvironmentVariable("LIVEADMIN_PORT");
                return int.TryParse(value, out int port) ? port : DefaultPort;
            }
        }
    }
}
