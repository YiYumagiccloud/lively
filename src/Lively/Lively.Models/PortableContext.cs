using System;
using System.IO;

namespace Lively.Models
{
    /// <summary>
    /// Portable-mode support.
    ///
    /// Place a file named "portable.txt" in the same folder as Lively.exe to
    /// enable portable mode. In that mode all user data (settings, wallpaper
    /// library, logs, temp files, tokens, ...) is stored in a "data" folder
    /// next to the executable, instead of %LocalAppData%\Lively Wallpaper.
    ///
    /// The marker is searched in the process base directory AND its parent
    /// directories. This is essential: the UI process (Lively.UI.WinUI.exe)
    /// runs from the "plugins/UI" subfolder, so it must detect the SAME portable
    /// mode as the core process. Otherwise the two compute different
    /// single-instance mutex names and the UI reports "core is not running".
    ///
    /// When the marker file is absent (normal installed build) behavior is
    /// exactly the same as before -- no user-visible change at all.
    /// </summary>
    public static class PortableContext
    {
        private static readonly string RootDir = FindRootDir();
        private static readonly string MarkerPath = RootDir is null
            ? null
            : Path.Combine(RootDir, "portable.txt");

        /// <summary>True when portable.txt exists in this folder or any parent folder.</summary>
        public static bool IsPortable { get; } = MarkerPath != null && File.Exists(MarkerPath);

        /// <summary>
        /// Root directory for all persistent user data. In portable mode this is
        /// the folder containing portable.txt (the app root), identical for both
        /// the core process and the UI process.
        /// </summary>
        public static string AppDataDir { get; } = ResolveAppDataDir();

        // Walk up from the process base directory looking for portable.txt.
        // Core runs at <root>; UI runs at <root>\plugins\UI (two levels below).
        private static string FindRootDir()
        {
            try
            {
                var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
                for (int i = 0; i < 4 && dir != null; i++, dir = dir.Parent)
                {
                    if (File.Exists(Path.Combine(dir.FullName, "portable.txt")))
                        return dir.FullName;
                }
            }
            catch { /* fall through to installed behavior */ }
            return null;
        }

        private static string ResolveAppDataDir()
        {
            if (!IsPortable)
            {
                // Installed build: keep the original behavior untouched. The
                // installer (or a previous run) creates this folder, as before.
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lively Wallpaper");
            }

            // Portable build has no installer to pre-create this folder, and
            // UserSettingsService writes Settings.json while the DI container is
            // still being built -- BEFORE AppInitializer creates directories.
            // Create it here so the very first write succeeds.
            var dataDir = Path.Combine(RootDir, "data");
            try
            {
                Directory.CreateDirectory(dataDir);
            }
            catch { /* let the normal startup path report a real filesystem error */ }
            return dataDir;
        }
    }
}
