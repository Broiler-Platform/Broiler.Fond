namespace Broiler.Fond.Host.Desktop.Windowing.Windows;

using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Broiler.Native.Windows;

/// <summary>
/// Intercepts WM_CLOSE before Direct2DWindow's message loop destroys the window,
/// allowing proper graceful shutdown or minimize-to-tray handling (matching WriterWindowCloseGuard).
/// </summary>
[SupportedOSPlatform("windows7.0")]
internal sealed class FondWindowCloseGuard : IDisposable
{
    private readonly Action _requestClose;
    private readonly WindowNative.SubclassProc _callback;
    private IntPtr _window;

    public FondWindowCloseGuard(IntPtr window, Action requestClose)
    {
        _window = window;
        _requestClose = requestClose;
        _callback = HandleMessage;
        if (!WindowNative.SetWindowSubclass(window, _callback, 1, 0))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }
    }

    public void Dispose()
    {
        if (_window == IntPtr.Zero)
        {
            return;
        }
        WindowNative.RemoveWindowSubclass(_window, _callback, 1);
        _window = IntPtr.Zero;
    }

    private IntPtr HandleMessage(IntPtr window, uint message, IntPtr wParam, IntPtr lParam,
        nuint subclassId, nuint referenceData)
    {
        if (message == 0x0010) // WM_CLOSE
        {
            _requestClose();
            return IntPtr.Zero;
        }
        if (message == 0x0082) // WM_NCDESTROY
        {
            Dispose();
        }
        return WindowNative.DefSubclassProc(window, message, wParam, lParam);
    }
}
