using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DesktopOrganizer.Services
{
    public class IconService
    {
        private readonly Dictionary<string, ImageSource> _iconCache = new();

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, 
            ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        private const uint SHGFI_ICON = 0x100;
        private const uint SHGFI_LARGEICON = 0x0;
        private const uint SHGFI_SMALLICON = 0x1;
        private const uint SHGFI_USEFILEATTRIBUTES = 0x10;

        public ImageSource? GetIcon(string filePath, bool largeIcon = true)
        {
            try
            {
                // Cache key
                var cacheKey = $"{filePath}_{largeIcon}";
                if (_iconCache.TryGetValue(cacheKey, out var cached))
                    return cached;

                var shinfo = new SHFILEINFO();
                uint flags = SHGFI_ICON | (largeIcon ? SHGFI_LARGEICON : SHGFI_SMALLICON);
                
                if (!File.Exists(filePath) && !Directory.Exists(filePath))
                    flags |= SHGFI_USEFILEATTRIBUTES;

                SHGetFileInfo(filePath, 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);

                if (shinfo.hIcon == IntPtr.Zero)
                    return null;

                var icon = System.Drawing.Icon.FromHandle(shinfo.hIcon);
                var imageSource = Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());

                imageSource.Freeze(); // Make it cross-thread accessible
                
                // Cache it
                _iconCache[cacheKey] = imageSource;
                
                // Clean up
                DestroyIcon(shinfo.hIcon);
                
                return imageSource;
            }
            catch
            {
                return null;
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        public void ClearCache()
        {
            _iconCache.Clear();
        }
    }
}
