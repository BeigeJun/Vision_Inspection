using System;
using System.Runtime.InteropServices;

namespace DL_ImageInspector_Example.Services
{
    public static class NativeInference
    {
        private const string DLL_NAME = "InferBrige.dll";

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr Create(int nBackendType);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool BLoad(IntPtr pHandle,
            [MarshalAs(UnmanagedType.LPStr)] string pszModelPath,
            [MarshalAs(UnmanagedType.LPStr)] string pszDevice,
            int nHeight, int nWidth);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Infer(IntPtr pHandle,
            float[] pfInput, int nInputSize,
            float[] pfOutput, int nOutputSize);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ReturnInputShape(IntPtr pHandle,
            [Out] ulong[] pOut, out int pSize);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ReturnOutputShape(IntPtr pHandle,
            [Out] ulong[] pOut, out int pSize);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern int NReturnClassNum(IntPtr pHandle);

        [DllImport(DLL_NAME, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Destroy(IntPtr pHandle);
    }
}