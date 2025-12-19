using System.Net.Sockets;
using System.Text;
using NetCoreServer;
using SCPI.Net;

namespace ScpiNet.Parser
{
    /// <summary>
    /// TCP session for handling SCPI commands from a client
    /// </summary>
    public class ScpiTcpSession : TcpSession
    {
        private readonly ScpiParser _parser;
        private readonly StringBuilder _inputBuffer;

        /// <summary>
        /// Creates a new SCPI TCP session with default TCP interface factory
        /// </summary>
        public ScpiTcpSession(TcpServer server, string idn1, string idn2, string idn3, string idn4,
                             (string pattern, ScpiStructures.ScpiCommandCallback callback, int tag)[]? commands = null) 
            : base(server)
        {
            _inputBuffer = new StringBuilder();
            
            // Create a TCP interface factory for this session
            var factory = new TcpInterfaceFactory(this);
            var scpiInterface = factory.Create();
            _parser = new ScpiParser(idn1, idn2, idn3, idn4, scpiInterface, commands: commands);
        }

        /// <summary>
        /// Creates a new SCPI TCP session with a custom interface factory
        /// </summary>
        public ScpiTcpSession(TcpServer server, IScpiInterfaceFactory interfaceFactory,
                             string idn1, string idn2, string idn3, string idn4,
                             (string pattern, ScpiStructures.ScpiCommandCallback callback, int tag)[]? commands = null)
            : base(server)
        {
            if (interfaceFactory == null)
                throw new ArgumentNullException(nameof(interfaceFactory));
                
            _inputBuffer = new StringBuilder();
            
            // Use the factory to create the SCPI interface
            var scpiInterface = interfaceFactory.Create();
            _parser = new ScpiParser(idn1, idn2, idn3, idn4, scpiInterface, commands: commands);
        }

        /// <summary>
        /// Gets the SCPI parser for this session
        /// </summary>
        public ScpiParser Parser => _parser;

        protected override void OnConnected()
        {
            Console.WriteLine($"SCPI TCP session with Id {Id} connected!");
        }

        protected override void OnDisconnected()
        {
            Console.WriteLine($"SCPI TCP session with Id {Id} disconnected!");
        }

        protected override void OnReceived(byte[] buffer, long offset, long size)
        {
            try
            {
                // Convert received bytes to string
                string data = Encoding.ASCII.GetString(buffer, (int)offset, (int)size);
                _inputBuffer.Append(data);

                // Process complete commands (terminated with \n)
                string bufferedData = _inputBuffer.ToString();
                int newlineIndex;
                
                while ((newlineIndex = bufferedData.IndexOf('\n')) >= 0)
                {
                    // Extract command including the newline
                    string command = bufferedData.Substring(0, newlineIndex + 1);
                    
                    // Remove processed command from buffer
                    bufferedData = bufferedData.Substring(newlineIndex + 1);
                    _inputBuffer.Clear();
                    _inputBuffer.Append(bufferedData);

                    // Parse the SCPI command
                    bool result = _parser.Input(command);
                    
                    if (!result)
                    {
                        Console.WriteLine($"[Session {Id}] Failed to parse command: {command.TrimEnd()}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Session {Id}] Error processing data: {ex.Message}");
            }
        }

        protected override void OnError(SocketError error)
        {
            Console.WriteLine($"SCPI TCP session caught an error with code {error}");
        }
    }
}
