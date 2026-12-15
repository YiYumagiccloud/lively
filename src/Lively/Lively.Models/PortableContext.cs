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
        public static string AppDataDir { get; } = IsPortable
            ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data")
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Lively Wallpaper");
    }
}
