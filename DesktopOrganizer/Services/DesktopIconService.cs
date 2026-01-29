using System;
using System.Runtime.InteropServices;

namespace DesktopOrganizer.Services
{
    /// <summary>
    /// Service to hide/show the real Windows desktop icons
    /// </summary>
    public class DesktopIconService
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string? lpszWindow);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        private IntPtr _desktopIconsHandle = IntPtr.Zero;

        public DesktopIconService()
        {
            // Find the desktop icons window (SysListView32 inside SHELLDLL_DefView)
            _desktopIconsHandle = GetDesktopIconsHandle();
        }

        private IntPtr GetDesktopIconsHandle()
        {
            // The desktop icons are in a SysListView32 control
            // Path: Progman -> SHELLDLL_DefView -> SysListView32
            // OR: WorkerW -> SHELLDLL_DefView -> SysListView32 (when wallpaper slideshow is active)
            
            IntPtr progman = FindWindow("Progman", null);
            IntPtr shellDefView = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
            
            if (shellDefView == IntPtr.Zero)
            {
                // Try WorkerW (used when wallpaper slideshow is enabled)
                IntPtr workerW = IntPtr.Zero;
                IntPtr desktopHwnd = FindWindow("Progman", null);
                
                // Enumerate WorkerW windows
                workerW = IntPtr.Zero;
                do
                {
                    workerW = FindWindowEx(IntPtr.Zero, workerW, "WorkerW", null);
                    if (workerW != IntPtr.Zero)
                    {
                        shellDefView = FindWindowEx(workerW, IntPtr.Zero, "SHELLDLL_DefView", null);
                        if (shellDefView != IntPtr.Zero)
                            break;
                    }
                } while (workerW != IntPtr.Zero);
            }
            
            if (shellDefView != IntPtr.Zero)
            {
                return FindWindowEx(shellDefView, IntPtr.Zero, "SysListView32", null);
            }
            
            return IntPtr.Zero;
        }

        public void HideDesktopIcons()
        {
            if (_desktopIconsHandle == IntPtr.Zero)
                _desktopIconsHandle = GetDesktopIconsHandle();
                
            if (_desktopIconsHandle != IntPtr.Zero)
            {
                ShowWindow(_desktopIconsHandle, SW_HIDE);
            }
        }

        public void ShowDesktopIcons()
        {
            if (_desktopIconsHandle == IntPtr.Zero)
                _desktopIconsHandle = GetDesktopIconsHandle();
                
            if (_desktopIconsHandle != IntPtr.Zero)
            {
                ShowWindow(_desktopIconsHandle, SW_SHOW);
            }
        }

        public bool AreDesktopIconsVisible()
        {
            if (_desktopIconsHandle == IntPtr.Zero)
                _desktopIconsHandle = GetDesktopIconsHandle();
                
            if (_desktopIconsHandle != IntPtr.Zero)
            {
                return IsWindowVisible(_desktopIconsHandle);
            }
            return true;
        }

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);
    }
}
