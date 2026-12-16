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
    /// When the marker file is absent (normal installed build) behavior is
    /// exactly the same as before -- no user-visible change at all.
    /// </summary>
    public static class PortableContext
    {
        private static readonly string MarkerPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "portable.txt");

        /// <summary>True when portable.txt exists next to the executable.</summary>
        public static bool IsPortable { get; } = File.Exists(MarkerPath);

        /// <summary>
        /// Root directory for all persistent user data.
        /// </summary>
        public static string AppDataDir { get; } = ResolveAppDataDir();

        private static string ResolveAppDataDir()
        {
            if (!IsPortable)
            {
                // Installed build: keep the original behavior untouched. The
                // installer (or a previous run) creates this folder, as before.
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lively Wallpaper");
            }

            // Portable build has no installer to pre-create the data folder.
            // UserSettingsService writes Settings.json while the DI container
            // is being built -- which happens BEFORE AppInitializer creates the
            // required directories. Create it here, at the earliest possible
            // moment, otherwise the very first write throws DirectoryNotFound
            // and the app exits before showing any UI.
            var dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");
            try
            {
                Directory.CreateDirectory(dir);
            }
            catch (Exception)
            {
                // Let the normal startup path report any real filesystem error.
            }
            return dir;
        }
    }
}
