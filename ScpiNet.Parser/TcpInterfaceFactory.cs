using System.Runtime.InteropServices;
using NetCoreServer;
using SCPI.Net;

namespace ScpiNet.Parser
{
    /// <summary>
    /// Factory for creating SCPI interfaces that send responses back to TCP clients
    /// </summary>
    public class TcpInterfaceFactory : IScpiInterfaceFactory
    {
        private readonly TcpSession _session;

        /// <summary>
        /// Creates a new TCP interface factory for a specific session
        /// </summary>
        /// <param name="session">The TCP session to send responses to</param>
        public TcpInterfaceFactory(TcpSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
        }

        /// <summary>
        /// Creates a SCPI interface that sends responses back to the TCP client
        /// </summary>
        public ScpiStructures.ScpiInterface Create()
        {
            return new ScpiStructures.ScpiInterface
            {
                error = (ref ScpiStructures.ScpiContext ctx, short errorCode) =>
                {
                    Console.WriteLine($"[Session {_session.Id}] Error ({errorCode}) {ScpiParser.ErrorTranslate(errorCode)}");
                    return 0;
                },
                write = (ref ScpiStructures.ScpiContext ctx, IntPtr data, UIntPtr len) =>
                {
                    if (data != IntPtr.Zero && len.ToUInt64() > 0)
                    {
                        string output = Marshal.PtrToStringAnsi(data, (int)len.ToUInt32()) ?? string.Empty;
                        
                        // Send response back to this client session
                        byte[] responseBytes = System.Text.Encoding.ASCII.GetBytes(output);
                        _session.SendAsync(responseBytes);
                        
                        Console.Write($"[Session {_session.Id}] [SCPI Output] {output}");
                    }
                    return len;
                },
                control = (ref ScpiStructures.ScpiContext ctx, int ctrl, ushort val) =>
                {
                    Console.WriteLine($"[Session {_session.Id}] [SCPI Control] Control: {ctrl}, Value: {val}");
                    return ScpiNative.ScpiResult.Ok;
                },
                flush = (ref ScpiStructures.ScpiContext ctx) =>
                {
                    Console.WriteLine($"[Session {_session.Id}] [SCPI Flush]");
                    return ScpiNative.ScpiResult.Ok;
                },
                reset = (ref ScpiStructures.ScpiContext ctx) =>
                {
                    Console.WriteLine($"[Session {_session.Id}] [SCPI Reset]");
                    return ScpiNative.ScpiResult.Ok;
                }
            };
        }
    }
}
