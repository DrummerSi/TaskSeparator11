using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Splitter
{
    public class DropShadow
    {
        [StructLayout(LayoutKind.Sequential)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public struct Margins
        {
            public int LeftWidth { get; set; }
            public int RightWidth { get; set; }
            public int TopHeight { get; set; }
            public int BottomHeight { get; set; }
        }

        [DllImport("dwmapi.dll")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        private static extern int DwmExtendFrameIntoClientArea(nint hWnd, ref Margins pMarInset);

        [DllImport("dwmapi.dll")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int attrValue, int attrSize);

        public static bool ApplyShadows(Form form)
        {
            var v = 2;
            int result1 = DwmSetWindowAttribute(form.Handle, 2, ref v, 4);

            Margins margins = new()
            {
                BottomHeight = 1,
                LeftWidth = 0,
                RightWidth = 0,
                TopHeight = 0
            };

            int result2 = DwmExtendFrameIntoClientArea(form.Handle, ref margins);

            return result1 == 0 && result2 == 0;
        }
    }
}