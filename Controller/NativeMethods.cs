using System.Runtime.InteropServices;

internal static class NativeMethods
{
    internal const uint SetText = 0x000C;
    internal const uint Close = 0x0010;
    internal const uint NotifyTarget = 0x8031;
    internal const uint GetTargetTextBox = 0x8032;
    internal const uint GetTargetButton = 0x8033;
    internal const uint SetPasswordCharacter = 0x00CC;
    internal const uint SetButtonStyle = 0x00F4;
    internal const uint Information = 0x40;

    [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern int MessageBox(nint window, string text, string caption, uint type);

    [DllImport("user32.dll", EntryPoint = "FindWindowW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern nint FindWindow(string? className, string windowTitle);

    [DllImport("user32.dll", EntryPoint = "SendMessageW", ExactSpelling = true)]
    internal static extern nint SendMessage(nint window, uint message, nint wParam, nint lParam);

    [DllImport("user32.dll", EntryPoint = "SendMessageW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern nint SendMessage(nint window, uint message, nint wParam, string lParam);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool Beep(uint frequency, uint duration);

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool MessageBeep(uint type);

    [DllImport("user32.dll", ExactSpelling = true)]
    internal static extern uint GetWindowThreadProcessId(nint window, out uint processId);
}
