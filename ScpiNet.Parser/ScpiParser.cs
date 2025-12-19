using System.Runtime.InteropServices;
using SCPI.Net;

namespace ScpiNet.Parser
{
    /// <summary>
    /// Managed wrapper for the SCPI parser library
    /// </summary>
    public class ScpiParser : IDisposable
    {
        private ScpiStructures.ScpiContext _context;
        private IntPtr _inputBuffer;
        private IntPtr _errorQueue;
        private IntPtr _interfacePtr;
        private IntPtr _commandListPtr;
        private ScpiStructures.ScpiInterface _interface;
        private List<ScpiStructures.ScpiCommandCallback> _commandCallbacks = new List<ScpiStructures.ScpiCommandCallback>();
        private IntPtr[] _idnPointers = new IntPtr[4]; // Keep IDN strings alive
        private bool _disposed = false;
        private bool _initialized = false;
        private const int DefaultBufferSize = 1024;
        private const int DefaultErrorQueueSize = 10;

        /// <summary>
        /// Gets whether the parser context is initialized
        /// </summary>
        public bool IsInitialized => _initialized;
        
        /// <summary>
        /// Gets the size of the ScpiContext structure for debugging
        /// </summary>
        public static int GetContextSize() => Marshal.SizeOf<ScpiStructures.ScpiContext>();
        
        /// <summary>
        /// Creates a default SCPI interface that writes to the console
        /// </summary>
        /// <returns>A ScpiInterface with console output for the write callback</returns>
        public static ScpiStructures.ScpiInterface CreateDefaultInterface()
        {
            return new DefaultInterfaceFactory().Create();
        }

        /// <summary>
        /// Initializes a new instance of the SCPI parser
        /// </summary>
        /// <param name="idn1">Manufacturer</param>
        /// <param name="idn2">Model</param>
        /// <param name="idn3">Serial number</param>
        /// <param name="idn4">Firmware version</param>
        /// <param name="scpiInterface">SCPI interface with callbacks (required)</param>
        /// <param name="bufferSize">Input buffer size (default 1024)</param>
        /// <param name="errorQueueSize">Error queue size (default 10)</param>
        /// <param name="commands">Optional array of SCPI commands with callbacks</param>
        public ScpiParser(string idn1, string idn2, string idn3, string idn4,
                         ScpiStructures.ScpiInterface scpiInterface,
                         int bufferSize = DefaultBufferSize, 
                         int errorQueueSize = DefaultErrorQueueSize,
                         params (string pattern, ScpiStructures.ScpiCommandCallback callback, int tag)[]? commands)
        {
            if (scpiInterface.write == null)
                throw new ArgumentException("ScpiInterface must have a write delegate", nameof(scpiInterface));
            
            _interface = scpiInterface;
            
            if (commands != null && commands.Length > 0)
            {
                SetupCommands(commands);
            }
            Initialize(idn1, idn2, idn3, idn4, bufferSize, errorQueueSize);
        }

        private void Initialize(string idn1, string idn2, string idn3, string idn4, 
                               int bufferSize, int errorQueueSize)
        {
            // Initialize the context structure to default values
            _context = new ScpiStructures.ScpiContext
            {
                registers = new ushort[10],
                idn = new IntPtr[4]
            };

            // Allocate input buffer
            _inputBuffer = Marshal.AllocHGlobal(bufferSize);

            // Allocate error queue (each error is 2 bytes for error code)
            _errorQueue = Marshal.AllocHGlobal(errorQueueSize * Marshal.SizeOf<ScpiStructures.ScpiError>());

            // Allocate and marshal the interface structure to unmanaged memory
            _interfacePtr = Marshal.AllocHGlobal(Marshal.SizeOf<ScpiStructures.ScpiInterface>());
            Marshal.StructureToPtr(_interface, _interfacePtr, false);

            // Marshal IDN strings to unmanaged memory and keep them alive
            // These must persist for the lifetime of the parser
            _idnPointers[0] = Marshal.StringToHGlobalAnsi(idn1);
            _idnPointers[1] = Marshal.StringToHGlobalAnsi(idn2);
            _idnPointers[2] = Marshal.StringToHGlobalAnsi(idn3);
            _idnPointers[3] = Marshal.StringToHGlobalAnsi(idn4);

            // Initialize the SCPI parser
            ScpiNative.SCPI_Init(
                ref _context,
                _commandListPtr, // commands
                _interfacePtr, // interface with write callback
                IntPtr.Zero, // units - use default
                _idnPointers[0], _idnPointers[1], _idnPointers[2], _idnPointers[3],
                _inputBuffer,
                (UIntPtr)bufferSize,
                _errorQueue,
                (short)errorQueueSize);

            _initialized = true;
        }

        /// <summary>
        /// Parses a SCPI command string
        /// </summary>
        /// <param name="command">The SCPI command to parse</param>
        /// <returns>True if parsing succeeded, false otherwise</returns>
        public bool Input(string command)
        {
            ThrowIfDisposed();
            if (string.IsNullOrEmpty(command))
                return false;

            return ScpiNative.SCPI_Input(ref _context, command, command.Length);
        }

        /// <summary>
        /// Reads an integer parameter from the current command
        /// </summary>
        /// <param name="value">The parsed integer value</param>
        /// <param name="mandatory">Whether the parameter is mandatory</param>
        /// <returns>True if the parameter was successfully read</returns>
        public bool ParamInt32(out int value, bool mandatory = true)
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_ParamInt32(ref _context, out value, mandatory);
        }

        /// <summary>
        /// Reads an unsigned integer parameter from the current command
        /// </summary>
        public bool ParamUInt32(out uint value, bool mandatory = true)
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_ParamUInt32(ref _context, out value, mandatory);
        }

        /// <summary>
        /// Reads a 64-bit integer parameter from the current command
        /// </summary>
        public bool ParamInt64(out long value, bool mandatory = true)
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_ParamInt64(ref _context, out value, mandatory);
        }

        /// <summary>
        /// Reads a 64-bit unsigned integer parameter from the current command
        /// </summary>
        public bool ParamUInt64(out ulong value, bool mandatory = true)
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_ParamUInt64(ref _context, out value, mandatory);
        }

        /// <summary>
        /// Reads a float parameter from the current command
        /// </summary>
        public bool ParamFloat(out float value, bool mandatory = true)
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_ParamFloat(ref _context, out value, mandatory);
        }

        /// <summary>
        /// Reads a double parameter from the current command
        /// </summary>
        public bool ParamDouble(out double value, bool mandatory = true)
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_ParamDouble(ref _context, out value, mandatory);
        }

        /// <summary>
        /// Reads a boolean parameter from the current command
        /// </summary>
        public bool ParamBool(out bool value, bool mandatory = true)
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_ParamBool(ref _context, out value, mandatory);
        }

        /// <summary>
        /// Sends an integer result
        /// </summary>
        public void ResultInt32(int value)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ResultInt32(ref _context, value);
        }

        /// <summary>
        /// Sends an unsigned integer result
        /// </summary>
        public void ResultUInt32(uint value)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ResultUInt32Base(ref _context, value, 10);
        }

        /// <summary>
        /// Sends a 64-bit integer result
        /// </summary>
        public void ResultInt64(long value)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ResultInt64(ref _context, value);
        }

        /// <summary>
        /// Sends a 64-bit unsigned integer result
        /// </summary>
        public void ResultUInt64(ulong value)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ResultUInt64Base(ref _context, value, 10);
        }

        /// <summary>
        /// Sends a float result
        /// </summary>
        public void ResultFloat(float value)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ResultFloat(ref _context, value);
        }

        /// <summary>
        /// Sends a double result
        /// </summary>
        public void ResultDouble(double value)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ResultDouble(ref _context, value);
        }

        /// <summary>
        /// Sends a boolean result
        /// </summary>
        public void ResultBool(bool value)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ResultBool(ref _context, value);
        }

        /// <summary>
        /// Sends a text result
        /// </summary>
        public void ResultText(string text)
        {
            ThrowIfDisposed();
            if (text != null)
                ScpiNative.SCPI_ResultText(ref _context, text);
        }

        /// <summary>
        /// Pushes an error onto the error queue
        /// </summary>
        /// <param name="errorCode">The SCPI error code</param>
        public void ErrorPush(short errorCode)
        {
            ThrowIfDisposed();
            ScpiNative.SCPI_ErrorPush(ref _context, errorCode);
        }

        /// <summary>
        /// Gets the number of errors in the error queue
        /// </summary>
        public int ErrorCount
        {
            get
            {
                ThrowIfDisposed();
                return ScpiNative.SCPI_ErrorCount(ref _context);
            }
        }

        /// <summary>
        /// Gets the error message for a given error code
        /// </summary>
        public static string ErrorTranslate(short errorCode)
        {
            IntPtr ptr = ScpiNative.SCPI_ErrorTranslate(errorCode);
            return ptr != IntPtr.Zero ? Marshal.PtrToStringAnsi(ptr) ?? string.Empty : string.Empty;
        }

        /// <summary>
        /// Executes the *CLS (Clear Status) command
        /// </summary>
        public bool CoreCls()
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_CoreCls(ref _context) == ScpiNative.ScpiResult.Ok;
        }

        /// <summary>
        /// Executes the *RST (Reset) command
        /// </summary>
        public bool CoreRst()
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_CoreRst(ref _context) == ScpiNative.ScpiResult.Ok;
        }

        /// <summary>
        /// Executes the *IDN? (Identification) query
        /// </summary>
        public bool CoreIdnQ()
        {
            ThrowIfDisposed();
            return ScpiNative.SCPI_CoreIdnQ(ref _context) == ScpiNative.ScpiResult.Ok;
        }

        /// <summary>
        /// Matches a pattern against a value
        /// </summary>
        public static bool Match(string pattern, string value)
        {
            if (string.IsNullOrEmpty(pattern) || string.IsNullOrEmpty(value))
                return false;

            return ScpiNative.SCPI_Match(pattern, value, (UIntPtr)value.Length);
        }

        /// <summary>
        /// Sets up SCPI commands before initialization
        /// </summary>
        private void SetupCommands((string pattern, ScpiStructures.ScpiCommandCallback callback, int tag)[] commands)
        {
            // Create command array with terminator
            var commandArray = new ScpiStructures.ScpiCommand[commands.Length + 1];
            
            for (int i = 0; i < commands.Length; i++)
            {
                _commandCallbacks.Add(commands[i].callback); // Keep delegate alive
                commandArray[i] = new ScpiStructures.ScpiCommand
                {
                    pattern = commands[i].pattern,
                    callback = commands[i].callback,
                    tag = commands[i].tag
                };
            }
            
            // Add terminator (NULL, NULL, 0)
            commandArray[commands.Length] = new ScpiStructures.ScpiCommand
            {
                pattern = null!,
                callback = null!,
                tag = 0
            };

            // Marshal to unmanaged memory
            int structSize = Marshal.SizeOf<ScpiStructures.ScpiCommand>();
            _commandListPtr = Marshal.AllocHGlobal(structSize * commandArray.Length);
            
            IntPtr currentPtr = _commandListPtr;
            foreach (var cmd in commandArray)
            {
                Marshal.StructureToPtr(cmd, currentPtr, false);
                currentPtr = IntPtr.Add(currentPtr, structSize);
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ScpiParser));
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (_commandListPtr != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(_commandListPtr);
                    _commandListPtr = IntPtr.Zero;
                }

                if (_interfacePtr != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(_interfacePtr);
                    _interfacePtr = IntPtr.Zero;
                }

                if (_inputBuffer != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(_inputBuffer);
                    _inputBuffer = IntPtr.Zero;
                }

                if (_errorQueue != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal(_errorQueue);
                    _errorQueue = IntPtr.Zero;
                }

                // Free IDN strings
                for (int i = 0; i < _idnPointers.Length; i++)
                {
                    if (_idnPointers[i] != IntPtr.Zero)
                    {
                        Marshal.FreeHGlobal(_idnPointers[i]);
                        _idnPointers[i] = IntPtr.Zero;
                    }
                }

                _commandCallbacks.Clear();

                _disposed = true;
            }
        }

        ~ScpiParser()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
