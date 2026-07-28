using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BingWallpaperApp
{
    public static class MonitorService
    {
        private static readonly Guid CLSID_DesktopWallpaper = new Guid("C2CF3110-460E-4fc1-B9D0-8A1C0C9CC4BD");

        [ComImport, Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDesktopWallpaper
        {
            void SetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitorID, [MarshalAs(UnmanagedType.LPWStr)] string wallpaper);

            [return: MarshalAs(UnmanagedType.LPWStr)]
            string GetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitorID);

            [return: MarshalAs(UnmanagedType.LPWStr)]
            string GetMonitorDevicePathAt(uint monitorIndex);

            [return: MarshalAs(UnmanagedType.U4)]
            uint GetMonitorDevicePathCount();

            [return: MarshalAs(UnmanagedType.Struct)]
            tagRECT GetMonitorRECT([MarshalAs(UnmanagedType.LPWStr)] string monitorID);

            void SetBackgroundColor([MarshalAs(UnmanagedType.U4)] uint color);

            [return: MarshalAs(UnmanagedType.U4)]
            uint GetBackgroundColor();

            void SetPosition([MarshalAs(UnmanagedType.I4)] int position);

            [return: MarshalAs(UnmanagedType.I4)]
            int GetPosition();

            void SetSlideshow(IntPtr items);

            IntPtr GetSlideshow();

            void SetSlideshowOptions(int options, uint slideshowTick);

            [PreserveSig]
            int GetSlideshowOptions(out int options, out uint slideshowTick);

            void AdvanceSlideshow([MarshalAs(UnmanagedType.LPWStr)] string monitorID, [MarshalAs(UnmanagedType.I4)] int direction);

            [return: MarshalAs(UnmanagedType.I4)]
            int GetStatus();

            [return: MarshalAs(UnmanagedType.Bool)]
            bool Enable([MarshalAs(UnmanagedType.Bool)] bool enable);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct tagRECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public static int GetMonitorCount()
        {
            return Screen.AllScreens.Length;
        }

        public static List<string> GetMonitorDevicePaths()
        {
            var paths = new List<string>();
            try
            {
                var wallpaper = CreateDesktopWallpaper();
                uint count = wallpaper.GetMonitorDevicePathCount();

                for (uint i = 0; i < count; i++)
                {
                    string path = wallpaper.GetMonitorDevicePathAt(i);
                    if (!string.IsNullOrEmpty(path))
                        paths.Add(path);
                }
            }
            catch { }
            return paths;
        }

        public static bool SetWallpaperPerMonitor(List<string> monitorPaths, List<string> filePaths)
        {
            try
            {
                var wallpaper = CreateDesktopWallpaper();
                int count = Math.Min(monitorPaths.Count, filePaths.Count);

                for (int i = 0; i < count; i++)
                {
                    wallpaper.SetWallpaper(monitorPaths[i], filePaths[i]);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static IDesktopWallpaper CreateDesktopWallpaper()
        {
            Type type = Type.GetTypeFromCLSID(CLSID_DesktopWallpaper);
            if (type == null)
                throw new InvalidOperationException("DesktopWallpaper COM class not found.");
            return (IDesktopWallpaper)Activator.CreateInstance(type);
        }
    }
}
