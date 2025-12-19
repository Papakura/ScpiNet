using System.Runtime.InteropServices;

namespace ScpiNet.Parser
{
    /// <summary>
    /// Native SCPI structure definitions for proper memory layout
    /// </summary>
    public static class ScpiStructures
    {
        // Callback delegates matching native function pointer types
        
        // typedef size_t(*scpi_write_t)(scpi_t * context, const char * data, size_t len);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate UIntPtr ScpiWriteDelegate(ref ScpiContext context, IntPtr data, UIntPtr len);

        // typedef scpi_result_t(*scpi_write_control_t)(scpi_t * context, scpi_ctrl_name_t ctrl, scpi_reg_val_t val);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate ScpiNative.ScpiResult ScpiWriteControlDelegate(ref ScpiContext context, int ctrl, ushort val);

        // typedef int (*scpi_error_callback_t)(scpi_t * context, int_fast16_t error);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate int ScpiErrorCallbackDelegate(ref ScpiContext context, short error);

        // Buffer structures
        // struct _scpi_buffer_t {
        //     size_t length;
        //     size_t position;
        //     char * data;
        // };
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiBuffer
        {
            public UIntPtr length;   // size_t
            public UIntPtr position; // size_t
            public IntPtr data;      // char*
        }

        // struct _scpi_const_buffer_t {
        //     size_t length;
        //     size_t position;
        //     const char * data;
        // };
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiConstBuffer
        {
            public UIntPtr length;   // size_t
            public UIntPtr position; // size_t
            public IntPtr data;      // const char*
        }

        // Token structure
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiToken
        {
            public int type;
            public IntPtr ptr;
            public int len;
        }

        // Lexer state
        [StructLayout(LayoutKind.Sequential)]
        public struct LexState
        {
            public IntPtr buffer;
            public IntPtr pos;
            public int len;
        }

        // Parser state
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiParserState
        {
            public ScpiToken programHeader;
            public ScpiToken programData;
            public int numberOfParameters;
            public int termination;
        }

        // Error structure
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiError
        {
            public short error_code;
            // Note: device_dependent_info omitted for simplicity (conditional compilation)
        }

        // FIFO structure
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiFifo
        {
            public short wr;
            public short rd;
            public short count;
            public short size;
            public IntPtr data; // scpi_error_t*
        }

        // Error info heap (if enabled)
        // struct _scpi_error_info_heap_t {
        //     size_t wr;
        //     size_t count;
        //     size_t size;
        //     char * data;
        // };
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiErrorInfoHeap
        {
            public UIntPtr wr;    // size_t
            public UIntPtr count; // size_t
            public UIntPtr size;  // size_t
            public IntPtr data;   // char*
        }

        // Parameter list
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiParamList
        {
            public IntPtr cmd; // const scpi_command_t*
            public LexState lex_state;
            public ScpiConstBuffer cmd_raw;
        }

        // Command callback delegate - matches scpi_command_callback_t
        // typedef scpi_result_t(*scpi_command_callback_t)(scpi_t *);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public delegate ScpiNative.ScpiResult ScpiCommandCallback(ref ScpiContext context);

        // Command structure
        // struct _scpi_command_t {
        //     const char * pattern;
        //     scpi_command_callback_t callback;
        //     #if USE_COMMAND_TAGS
        //         int32_t tag;
        //     #endif
        // };
        // 
        // With USE_COMMAND_TAGS=1 (default in config.h), this structure is:
        //   - pattern:  const char* pointer
        //   - callback: scpi_command_callback_t function pointer  
        //   - tag:      int32_t
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiCommand
        {
            [MarshalAs(UnmanagedType.LPStr)]
            public string pattern;  // const char*
            
            public ScpiCommandCallback callback; // scpi_command_callback_t
            
            public int tag;  // int32_t (present when USE_COMMAND_TAGS=1)
        }

        // Interface structure
        // struct _scpi_interface_t {
        //     scpi_error_callback_t error;
        //     scpi_write_t write;
        //     scpi_write_control_t control;
        //     scpi_command_callback_t flush;
        //     scpi_command_callback_t reset;
        // };
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiInterface
        {
            public ScpiErrorCallbackDelegate error;   // scpi_error_callback_t
            public ScpiWriteDelegate write;           // scpi_write_t
            public ScpiWriteControlDelegate control;  // scpi_write_control_t
            public ScpiCommandCallback flush;         // scpi_command_callback_t
            public ScpiCommandCallback reset;         // scpi_command_callback_t
        }

        // Unit definition
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiUnitDef
        {
            public IntPtr name; // const char*
            public int unit;    // scpi_unit_t
            public double mult;
        }

        // Choice definition
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiChoiceDef
        {
            public IntPtr name; // const char*
            public int tag;
        }

        // Number parameter
        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiNumber
        {
            [MarshalAs(UnmanagedType.I1)]
            public bool special;
            public ScpiNumberContent content;
            public int unit;
            public sbyte @base;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct ScpiNumberContent
        {
            [FieldOffset(0)]
            public double value;
            [FieldOffset(0)]
            public int tag;
        }

        // Main SCPI context structure
        // struct _scpi_t {
        //     const scpi_command_t * cmdlist;
        //     scpi_buffer_t buffer;
        //     scpi_param_list_t param_list;
        //     scpi_interface_t * interface;
        //     int_fast16_t output_count;
        //     int_fast16_t input_count;
        //     scpi_bool_t first_output;
        //     scpi_bool_t cmd_error;
        //     scpi_fifo_t error_queue;
        //     scpi_reg_val_t registers[SCPI_REG_COUNT];
        //     const scpi_unit_def_t * units;
        //     void * user_context;
        //     scpi_parser_state_t parser_state;
        //     const char * idn[4];
        //     size_t arbitrary_remaining;
        // };
        private const int SCPI_REG_COUNT = 10;

        [StructLayout(LayoutKind.Sequential)]
        public struct ScpiContext
        {
            public IntPtr cmdlist;              // const scpi_command_t*
            public ScpiBuffer buffer;
            public ScpiParamList param_list;
            public IntPtr @interface;           // scpi_interface_t* (kept as IntPtr - pointer to unmanaged memory)
            public short output_count;          // int_fast16_t
            public short input_count;           // int_fast16_t
            [MarshalAs(UnmanagedType.I1)]
            public bool first_output;           // scpi_bool_t
            [MarshalAs(UnmanagedType.I1)]
            public bool cmd_error;              // scpi_bool_t
            // Padding to align error_queue (6 bytes needed after 2 bools)
            private ushort _padding1;
            private uint _padding2;
            public ScpiFifo error_queue;
            // error_info_heap omitted (USE_DEVICE_DEPENDENT_ERROR_INFORMATION && !USE_MEMORY_ALLOCATION_FREE = false)
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = SCPI_REG_COUNT)]
            public ushort[] registers;          // scpi_reg_val_t[SCPI_REG_COUNT]
            public IntPtr units;                // const scpi_unit_def_t*
            public IntPtr user_context;         // void*
            public ScpiParserState parser_state;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
            public IntPtr[] idn;                // const char*[4]
            public UIntPtr arbitrary_remaining; // size_t
        }
    }
}
