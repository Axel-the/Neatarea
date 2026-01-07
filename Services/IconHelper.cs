using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace LiteFences.Services
{
    public static class IconHelper
    {
        public static ImageSource GetIcon(string path, bool small = false)
        {
            ImageSource icon = null;
            try
            {
                // Method 1: Try to get Jumbo/ExtraLarge icon via System Image List
                icon = GetJumboIcon(path);
            }
            catch { }

            // Method 2: Fallback to standard SHGetFileInfo (32x32 max usually)
            if (icon == null)
            {
                icon = GetIconLegacy(path, small);
            }

            if(icon != null) icon.Freeze();
            return icon;
        }

        private static ImageSource GetJumboIcon(string path)
        {
            NativeMethods.SHFILEINFO shinfo = new NativeMethods.SHFILEINFO();
            uint flags = NativeMethods.SHGFI_SYSICONINDEX;
            
            // Getting index
            IntPtr ret = NativeMethods.SHGetFileInfo(path, 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);
            if (ret == IntPtr.Zero) return null;

            // Get ImageList
            Guid iidImageList = new Guid("46EB5926-582E-4017-9FDF-E8998DAA0950");
            NativeMethods.IImageList iml;
            
            // Try Jumbo (256x256)
            int hres = NativeMethods.SHGetImageList(NativeMethods.SHIL_JUMBO, ref iidImageList, out iml);
            if (hres != 0 || iml == null)
            {
                 // Fallback to Extra Large (48x48)
                hres = NativeMethods.SHGetImageList(NativeMethods.SHIL_EXTRALARGE, ref iidImageList, out iml);
            }

            if (hres == 0 && iml != null)
            {
                IntPtr hIcon = IntPtr.Zero;
                // ILD_TRANSPARENT = 1
                iml.GetIcon(shinfo.iIcon, 1, out hIcon);

                if (hIcon != IntPtr.Zero)
                {
                    try
                    {
                        var bs = Imaging.CreateBitmapSourceFromHIcon(hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                        NativeMethods.DestroyIcon(hIcon);
                        return bs;
                    }
                    catch
                    {
                        NativeMethods.DestroyIcon(hIcon);
                    }
                }
            }
            return null;
        }

        private static ImageSource GetIconLegacy(string path, bool small)
        {
            NativeMethods.SHFILEINFO shinfo = new NativeMethods.SHFILEINFO();
            uint flags = NativeMethods.SHGFI_ICON;
            if (small) flags |= NativeMethods.SHGFI_SMALLICON;
            else flags |= NativeMethods.SHGFI_LARGEICON;

            NativeMethods.SHGetFileInfo(path, 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), flags);

            if (shinfo.hIcon == IntPtr.Zero) return null;

            var icon = Imaging.CreateBitmapSourceFromHIcon(shinfo.hIcon, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            NativeMethods.DestroyIcon(shinfo.hIcon);
            return icon;
        }
    }
}
