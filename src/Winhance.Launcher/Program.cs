using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Winhance.Launcher;

// Starts app\Winhance.exe with this process's arguments, then exits. Nothing that starts Winhance waits for it
// (shortcuts, the .winhance file association, answer files, Winhance.ps1), and a launcher left running would hold
// this file open while the installer replaces it during an update.
internal static partial class Program
{
    private const uint MbIconError = 0x10;

    private static int Main(string[] args)
    {
        string appExe = Path.Combine(AppContext.BaseDirectory, "app", "Winhance.exe");
        var start = new ProcessStartInfo(appExe) { UseShellExecute = false };
        foreach (string arg in args)
        {
            start.ArgumentList.Add(arg);
        }

        try
        {
            using var app = Process.Start(start);
            return 0;
        }
        catch (Win32Exception ex)
        {
            MessageBoxW(0, $"Winhance could not start {appExe}.{Environment.NewLine}{ex.Message}{Environment.NewLine}{Environment.NewLine}"
                + "Reinstall Winhance, or extract the portable copy again.", "Winhance", MbIconError);
            return 1;
        }
    }

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int MessageBoxW(nint hWnd, string text, string caption, uint type);
}
