using System.Runtime.InteropServices;
using SCPI.Net;

namespace ScpiNet.Parser
{
    /// <summary>
    /// Native interop declarations for the SCPI parser DLL
    /// </summary>
    public static class ScpiNative
    {
        private const string DllName = "scpi_parser.dll";

        #region Types and Enums

        public enum ScpiResult
        {
            Ok = 1,
            Error = -1
        }

        public enum ScpiExprResult
        {
            Ok = 0,
            Error,
            NoMore
        }

        #endregion

        #region Core Parser Functions

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SCPI_Init(
            ref ScpiStructures.ScpiContext context,
            IntPtr commands,
            IntPtr interfacePtr,
            IntPtr units,
            IntPtr idn1,
            IntPtr idn2,
            IntPtr idn3,
            IntPtr idn4,
            IntPtr inputBuffer,
            UIntPtr inputBufferLength,
            IntPtr errorQueueData,
            short errorQueueSize);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_Input(ref ScpiStructures.ScpiContext context, [MarshalAs(UnmanagedType.LPStr)] string data, int len);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_Parse(ref ScpiStructures.ScpiContext context, [MarshalAs(UnmanagedType.LPStr)] string data, int len);

        #endregion

        #region Parameter Functions

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamInt32(ref ScpiStructures.ScpiContext context, out int value, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamUInt32(ref ScpiStructures.ScpiContext context, out uint value, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamInt64(ref ScpiStructures.ScpiContext context, out long value, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamUInt64(ref ScpiStructures.ScpiContext context, out ulong value, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamFloat(ref ScpiStructures.ScpiContext context, out float value, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamDouble(ref ScpiStructures.ScpiContext context, out double value, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamBool(ref ScpiStructures.ScpiContext context, [MarshalAs(UnmanagedType.I1)] out bool value, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_ParamCharacters(ref ScpiStructures.ScpiContext context, out IntPtr value, out UIntPtr len, [MarshalAs(UnmanagedType.I1)] bool mandatory);

        #endregion

        #region Result Functions

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultInt32(ref ScpiStructures.ScpiContext context, int val);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultUInt32Base(ref ScpiStructures.ScpiContext context, uint val, sbyte @base);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultInt64(ref ScpiStructures.ScpiContext context, long val);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultUInt64Base(ref ScpiStructures.ScpiContext context, ulong val, sbyte @base);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultFloat(ref ScpiStructures.ScpiContext context, float val);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultDouble(ref ScpiStructures.ScpiContext context, double val);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultBool(ref ScpiStructures.ScpiContext context, [MarshalAs(UnmanagedType.I1)] bool val);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultText(ref ScpiStructures.ScpiContext context, [MarshalAs(UnmanagedType.LPStr)] string data);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern UIntPtr SCPI_ResultCharacters(ref ScpiStructures.ScpiContext context, [MarshalAs(UnmanagedType.LPStr)] string data, UIntPtr len);

        #endregion

        #region Error Functions

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SCPI_ErrorPush(ref ScpiStructures.ScpiContext context, short err);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int SCPI_ErrorCount(ref ScpiStructures.ScpiContext context);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr SCPI_ErrorTranslate(short err);

        #endregion

        #region IEEE 488.2 Functions

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern ScpiResult SCPI_CoreCls(ref ScpiStructures.ScpiContext context);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern ScpiResult SCPI_CoreRst(ref ScpiStructures.ScpiContext context);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern ScpiResult SCPI_CoreIdnQ(ref ScpiStructures.ScpiContext context);

        #endregion

        #region Utility Functions

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool SCPI_Match([MarshalAs(UnmanagedType.LPStr)] string pattern, [MarshalAs(UnmanagedType.LPStr)] string value, UIntPtr len);

        #endregion
        
        #region Debug Functions
        
        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        public static extern int GetScpiContextSize();
        
        #endregion
    }
}
