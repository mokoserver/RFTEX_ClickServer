using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;

namespace MouseClickNetLib
{
    public class MouseClickNet
    {
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindowRect(IntPtr hWnd, ref RECT rect);

        [Flags]
        private enum MOUSEEVENTF
        {
            MOVE = 0x01,
            LEFTDOWN = 0x02,
            LEFTUP = 0x04,
            RIGHTDOWN = 0x08,
            RIGHTUP = 0x10,
            MIDDLEDOWN = 0x0020,
            MIDDLEUP = 0x0040,
            XDOWN = 0x0080,
            XUP = 0x0100,
            WHEEL = 0x0800,
            HWHEEL = 0x01000,
            MOVE_NOCOALESCE = 0x2000,
            VIRTUALDESK = 0x4000,
            ABSOLUTE = 0x8000
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int m_left;
            public int m_top;
            public int m_right;
            public int m_bottom;
        }

        private static int coordX = 0;
        private static int coordY = 0;


        public static void MouseClickInvoke(int x, int y, int mouseEvent)
        {
            coordX = x;
            coordY = y;

            switch (mouseEvent)
            {
                case 0x01:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.MOVE), x, y, 0, 0);
                    break;
                case 0x02:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.LEFTDOWN), x, y, 0, 0);
                    break;
                case 0x04:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.LEFTUP), x, y, 0, 0);
                    break;
                case 0x08:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.RIGHTDOWN), x, y, 0, 0);
                    break;
                case 0x10:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.RIGHTUP), x, y, 0, 0);
                    break;
                case 0x0020:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.MIDDLEDOWN), x, y, 0, 0);
                    break;
                case 0x0040:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.MIDDLEUP), x, y, 0, 0);
                    break;
                case 0x0080:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.WHEEL), x, y, 0, 0);
                    break;
                case 0x01000:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.HWHEEL), x, y, 0, 0);
                    break;
                case 0x2000:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.MOVE_NOCOALESCE), x, y, 0, 0);
                    break;
                case 0x4000:
                    mouse_event((uint)(MOUSEEVENTF.ABSOLUTE | MOUSEEVENTF.VIRTUALDESK), x, y, 0, 0);
                    break;

            }
        }

        public static string GetPrevMouseCoord()
        {
            return $"{coordX} {coordY}";
        }

        public static string Screenshot(string mode = "set")
        {
            double screenLeft = SystemParameters.VirtualScreenLeft;
            double screenTop = SystemParameters.VirtualScreenTop;
            double screenWidth = SystemParameters.VirtualScreenWidth;
            double screenHeight = SystemParameters.VirtualScreenHeight;
            string path = @"C:/MOKO SE/Plugins/MOKO Clicker/screenshots/";

            using (Bitmap bmp = new Bitmap((int)screenWidth, (int)screenHeight))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.CopyFromScreen((int)screenLeft, (int)screenTop, 0, 0, bmp.Size);
                    if (mode == "set")
                    {
                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);
                        String filename = "Screenshot_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".png";
                        bmp.Save(path + filename, ImageFormat.Png);
                    }
                    else
                    {
                        MemoryStream ms = new MemoryStream();
                        bmp.Save(ms, ImageFormat.Png);
                        byte[] byteImage = ms.ToArray();
                        var SigBase64 = Convert.ToBase64String(byteImage, Base64FormattingOptions.None); // Get Base64

                        //using (StreamWriter sw = new StreamWriter(new FileStream("base64.txt", FileMode.OpenOrCreate)))
                        //{
                        //    sw.Write(SigBase64);
                        //}
                        //File.WriteAllBytes("byteArr.txt", byteImage);
                        //bmp.Save("img.png", ImageFormat.Png);

                        //return SigBase64;
                        return "base64," + SigBase64;
                    }
                    return "";
                }
            }
            //return "";
        }

        public static string GetPngFile(string path)
        {
            using(FileStream fs = new FileStream(path, FileMode.Open))
            {
                using (Bitmap bmp = new Bitmap(fs))
                {
                    MemoryStream ms = new MemoryStream();
                    bmp.Save(ms, ImageFormat.Png);
                    byte[] byteImage = ms.ToArray();
                    var SigBase64 = Convert.ToBase64String(byteImage, Base64FormattingOptions.None);
                    //return SigBase64;
                    return "base64," + SigBase64;
                }
            }
            
        }
    }
}
