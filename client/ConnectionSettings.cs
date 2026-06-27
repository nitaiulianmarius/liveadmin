using System;

namespace Client
{
    internal static class ConnectionSettings
    {
        private const string DefaultServerHost = "127.0.0.1";
        private const int DefaultServerPort = 27015;

        public static string ServerHost =>
            Environment.GetEnvironmentVariable("LIVEADMIN_SERVER_HOST") ?? DefaultServerHost;

        public static int ServerPort
        {
            get
            {
                string value = Environment.GetEnvironmentVariable("LIVEADMIN_SERVER_PORT");
                return int.TryParse(value, out int port) ? port : DefaultServerPort;
            }
        }
    }
}
