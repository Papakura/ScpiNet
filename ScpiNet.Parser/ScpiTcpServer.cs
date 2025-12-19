using System.Net;
using System.Net.Sockets;
using NetCoreServer;
using SCPI.Net;

namespace ScpiNet.Parser
{
    /// <summary>
    /// TCP server for hosting SCPI parser that accepts multiple client connections
    /// </summary>
    public class ScpiTcpServer : TcpServer
    {
        private readonly string _idn1;
        private readonly string _idn2;
        private readonly string _idn3;
        private readonly string _idn4;
        private readonly (string pattern, ScpiStructures.ScpiCommandCallback callback, int tag)[]? _commands;
        private readonly IScpiInterfaceFactory? _interfaceFactory;

        /// <summary>
        /// Creates a new SCPI TCP server with default TCP interface factory
        /// </summary>
        /// <param name="address">IP address to bind to</param>
        /// <param name="port">Port number to listen on</param>
        /// <param name="idn1">Manufacturer</param>
        /// <param name="idn2">Model</param>
        /// <param name="idn3">Serial number</param>
        /// <param name="idn4">Firmware version</param>
        /// <param name="commands">Optional SCPI commands with callbacks</param>
        public ScpiTcpServer(IPAddress address, int port, 
                            string idn1, string idn2, string idn3, string idn4,
                            params (string pattern, ScpiStructures.ScpiCommandCallback callback, int tag)[]? commands)
            : base(address, port)
        {
            _idn1 = idn1;
            _idn2 = idn2;
            _idn3 = idn3;
            _idn4 = idn4;
            _commands = commands;
            _interfaceFactory = null; // Use default TcpInterfaceFactory in sessions
        }

        /// <summary>
        /// Creates a new SCPI TCP server with a custom interface factory
        /// </summary>
        /// <param name="address">IP address to bind to</param>
        /// <param name="port">Port number to listen on</param>
        /// <param name="interfaceFactory">Factory for creating SCPI interfaces (null for default)</param>
        /// <param name="idn1">Manufacturer</param>
        /// <param name="idn2">Model</param>
        /// <param name="idn3">Serial number</param>
        /// <param name="idn4">Firmware version</param>
        /// <param name="commands">Optional SCPI commands with callbacks</param>
        public ScpiTcpServer(IPAddress address, int port, 
                            IScpiInterfaceFactory? interfaceFactory,
                            string idn1, string idn2, string idn3, string idn4,
                            params (string pattern, ScpiStructures.ScpiCommandCallback callback, int tag)[]? commands)
            : base(address, port)
        {
            _idn1 = idn1;
            _idn2 = idn2;
            _idn3 = idn3;
            _idn4 = idn4;
            _commands = commands;
            _interfaceFactory = interfaceFactory;
        }

        protected override TcpSession CreateSession()
        {
            if (_interfaceFactory != null)
            {
                return new ScpiTcpSession(this, _interfaceFactory, _idn1, _idn2, _idn3, _idn4, _commands);
            }
            else
            {
                return new ScpiTcpSession(this, _idn1, _idn2, _idn3, _idn4, _commands);
            }
        }

        protected override void OnStarted()
        {
            Console.WriteLine($"SCPI TCP server started on {Address}:{Port}");
        }

        protected override void OnStopped()
        {
            Console.WriteLine("SCPI TCP server stopped");
        }

        protected override void OnError(SocketError error)
        {
            Console.WriteLine($"SCPI TCP server caught an error with code {error}");
        }

    }
}
