using System;
using System.Runtime.InteropServices;
using ScpiNet.Parser;

namespace SCPI.Net
{
    /// <summary>
    /// Default implementation of IScpiInterfaceFactory that writes output to the console
    /// </summary>
    public class DefaultInterfaceFactory : IScpiInterfaceFactory
    {
        /// <summary>
        /// Creates a default SCPI interface that writes output to the console
        /// </summary>
        /// <returns>A ScpiInterface with console output for the write callback</returns>
        public ScpiStructures.ScpiInterface Create()
        {
            return new ScpiStructures.ScpiInterface
            {
                error = (ref ScpiStructures.ScpiContext ctx, short errorCode) =>
                {
                    Console.WriteLine($"[SCPI Error] Code: {errorCode}");
                    return 0;
                },
                write = (ref ScpiStructures.ScpiContext ctx, IntPtr data, UIntPtr len) =>
                {
                    if (data != IntPtr.Zero && len.ToUInt64() > 0)
                    {
                        string output = Marshal.PtrToStringAnsi(data, (int)len.ToUInt32()) ?? string.Empty;
                        Console.Write(output);
                    }
                    return len;
                },
                control = (ref ScpiStructures.ScpiContext ctx, int ctrl, ushort val) =>
                {
                    Console.WriteLine($"[SCPI Control] Control: {ctrl}, Value: {val}");
                    return ScpiNative.ScpiResult.Ok;
                },
                flush = (ref ScpiStructures.ScpiContext ctx) =>
                {
                    Console.WriteLine("[SCPI Flush]");
                    Console.Out.Flush();
                    return ScpiNative.ScpiResult.Ok;
                },
                reset = (ref ScpiStructures.ScpiContext ctx) =>
                {
                    Console.WriteLine("[SCPI Reset]");
                    return ScpiNative.ScpiResult.Ok;
                }
            };
        }
    }
}
