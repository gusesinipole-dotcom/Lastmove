using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace GameWPF.Game
{
    public static class WindowHelper
    {
        const int GCLP_HBRBACKGROUND = -10;

        [DllImport("user32.dll", EntryPoint = "SetClassLongPtr")]
        static extern IntPtr SetClassLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", EntryPoint = "SetClassLong")]
        static extern uint SetClassLongPtr32(IntPtr hWnd, int nIndex, uint dwNewLong);

        [DllImport("gdi32.dll")]
        static extern IntPtr CreateSolidBrush(int crColor);

        // Универсальный метод, который работает и на x86, и на x64
        static IntPtr SetClassLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
        {
            if (IntPtr.Size > 4) // 64-битная система
            {
                return SetClassLongPtr64(hWnd, nIndex, dwNewLong);
            }
            else // 32-битная система
            {
                return new IntPtr(SetClassLongPtr32(hWnd, nIndex, unchecked((uint)dwNewLong.ToInt32())));
            }
        }

        public static void SetBackgroundToDark(Window window)
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            if (hwnd != IntPtr.Zero)
            {
                // Цвет #20232A переведен в формат BGR: 0x2A2320
                IntPtr brush = CreateSolidBrush(0x2A2320);
                SetClassLong(hwnd, GCLP_HBRBACKGROUND, brush);
            }
        }
    }
}