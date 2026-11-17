using Grimoire.Utils;
using System;
using System.Runtime.InteropServices;

namespace Grimoire.Tools
{
    /// <summary>
    /// Launcher User Agent: the Flash player's requests to the game identify themselves with the same User-Agent as the
    /// official Artix Game Launcher 2.2.0 (Electron 8.5.5, which sends its default). It is always on. The Flash ActiveX
    /// control downloads through urlmon, so the string is set as urlmon's session option, which covers every request
    /// it makes in this process. The app's own HttpClient calls don't go through urlmon; the startup server list
    /// (<see cref="ServerDirectory"/>) sets the same string itself.
    /// </summary>
    public static class LauncherIdentity
    {
        #region Fields

        public const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) ArtixGameLauncher/2.2.0 Chrome/80.0.3987.163 Electron/8.5.5 Safari/537.36";

        private const int URLMON_OPTION_USERAGENT = 0x10000001;

        #endregion

        #region Methods

        /// <summary>
        /// Sets the User-Agent. Call it before the game SWF loads, so its first request already carries it.
        /// </summary>
        public static void Apply()
        {
            int result = UrlMkSetSessionOption(URLMON_OPTION_USERAGENT, UserAgent, UserAgent.Length, 0);
            if (result != 0)
            {
                ErrorReporter.Log("setting the Launcher User Agent", Marshal.GetExceptionForHR(result) ?? new Exception($"HRESULT 0x{result:X8}"));
            }
        }

        [DllImport("urlmon.dll", CharSet = CharSet.Ansi)]
        private static extern int UrlMkSetSessionOption(int dwOption, string pBuffer, int dwBufferLength, int dwReserved);

        #endregion
    }
}
