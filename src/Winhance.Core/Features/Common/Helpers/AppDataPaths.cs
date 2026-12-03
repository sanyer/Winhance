namespace Winhance.Core.Features.Common.Helpers;

// The portable installer drops portable.marker in the install folder, beside the launcher Winhance.exe. A portable copy
// then keeps everything it writes for itself in a Data folder there, so the folder can move between PCs. Files Windows
// or a scheduled task must find later (removal scripts, OpenWebSearch, answer-file staging, apps Winhance installs)
// stay on the PC either way.
public static class AppDataPaths
{
    public const string PortableMarkerFileName = "portable.marker";

    // The launcher's folder: the one a user opens, installs to and moves. The app itself runs from its app\ subfolder.
    public static string InstallDirectory { get; } = InstallDirectoryFor(AppContext.BaseDirectory, File.Exists);

    private static readonly string? PortableRoot = PortableRootFor(InstallDirectory, File.Exists);

    public static bool IsPortable => PortableRoot is not null;

    public static string MachineRoot => PortableRoot ?? InstalledMachineRoot;

    // The folder a scheduled task or an answer file reaches, whatever mode Winhance itself runs in.
    public static string InstalledMachineRoot =>
        Root(null, Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));

    // Where an installed Winhance keeps this user's settings and backups, whatever mode this copy runs in.
    public static string InstalledUserRoot(string localAppData) => Root(null, localAppData);

    // The caller picks whose LocalAppData: the interactive user's under OTS elevation, or the process user's.
    public static string UserRoot(string localAppData) => Root(PortableRoot, localAppData);

    // The parent only when this is the app\ folder under the launcher (src\Winhance.Launcher starts app\Winhance.exe).
    // An install from before the launcher, a dev build or a copy unzipped into a folder that happens to be named
    // "app" runs from its own folder.
    internal static string InstallDirectoryFor(string appDirectory, Func<string, bool> fileExists)
    {
        string trimmed = Path.TrimEndingDirectorySeparator(appDirectory);
        string? parent = Path.GetDirectoryName(trimmed);
        bool underLauncher = string.Equals(Path.GetFileName(trimmed), "app", StringComparison.OrdinalIgnoreCase)
            && parent is not null
            && fileExists(Path.Combine(parent, "Winhance.exe"));
        return underLauncher ? parent! : trimmed;
    }

    internal static string? PortableRootFor(string appDirectory, Func<string, bool> fileExists) =>
        fileExists(Path.Combine(appDirectory, PortableMarkerFileName)) ? Path.Combine(appDirectory, "Data") : null;

    internal static string Root(string? portableRoot, string installedBase) =>
        portableRoot ?? Path.Combine(installedBase, "Winhance");
}
