using System.Runtime.InteropServices;

namespace WpfApplication
{
    /// <summary>
    /// A native top-level window with an edit control in a child window. Like apps that render into a child window
    /// (e.g. Flutter), it doesn't hand the keyboard focus back to the child window when it receives the focus itself:
    /// its window procedure is DefWindowProc.
    /// </summary>
    public static class NativeEditWindow
    {
        public const string Title = "Native Edit Window";

        private const string ClassName = "FlaUIWebDriverNativeEditWindow";
        private const int EditControlId = 1001;
        private const int ColorWindow = 5;
        private const int WsOverlappedWindow = 0x00CF0000;
        private const int WsVisible = 0x10000000;
        private const int WsChild = 0x40000000;
        private const int WsBorder = 0x00800000;
        private const int EsAutoHScroll = 0x0080;

        private static bool s_classRegistered;

        public static void Open()
        {
            var instance = GetModuleHandle(null);
            if (!s_classRegistered)
            {
                var windowClass = new WindowClassEx
                {
                    Size = Marshal.SizeOf<WindowClassEx>(),
                    WindowProcedure = GetProcAddress(GetModuleHandle("user32.dll"), "DefWindowProcW"),
                    Instance = instance,
                    Background = ColorWindow + 1,
                    ClassName = ClassName,
                };
                RegisterClassEx(ref windowClass);
                s_classRegistered = true;
            }

            var window = CreateWindowEx(0, ClassName, Title, WsOverlappedWindow | WsVisible,
                100, 100, 320, 120, IntPtr.Zero, IntPtr.Zero, instance, IntPtr.Zero);
            CreateWindowEx(0, "EDIT", "", WsChild | WsVisible | WsBorder | EsAutoHScroll,
                10, 10, 280, 24, window, EditControlId, instance, IntPtr.Zero);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct WindowClassEx
        {
            public int Size;
            public int Style;
            public IntPtr WindowProcedure;
            public int ClassExtraBytes;
            public int WindowExtraBytes;
            public IntPtr Instance;
            public IntPtr Icon;
            public IntPtr Cursor;
            public IntPtr Background;
            public string MenuName;
            public string ClassName;
            public IntPtr SmallIcon;
        }

        [DllImport("user32.dll", EntryPoint = "RegisterClassExW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern ushort RegisterClassEx(ref WindowClassEx windowClass);

        [DllImport("user32.dll", EntryPoint = "CreateWindowExW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateWindowEx(int exStyle, string className, string windowName, int style,
            int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

        [DllImport("kernel32.dll", EntryPoint = "GetModuleHandleW", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string moduleName);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr module, string procedureName);
    }
}
