using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.UI;
using Grimoire.Utils;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grimoire.Tools
{
    /// <summary>
    /// The Ping Monitor beside the main menu. Every 5 seconds it measures the round trip to the server you're on from
    /// outside the game (<see cref="ServerDirectory.Ping"/>), while it's switched on and you're logged in. Otherwise it
    /// shows nothing. The UI thread only starts the check and shows the result; the measurement runs on the thread pool,
    /// so the game never waits for it.
    /// </summary>
    public static class PingMonitor
    {
        #region Fields

        private const int Interval = 5000;

        private static readonly Timer _timer = new Timer { Interval = Interval };
        private static bool _measuring;
        private static string _serverName;
        private static Server _server;
        private static string _shown = "";

        #endregion

        #region Methods

        /// <summary>
        /// Starts the 5-second checks. Called once from the main window, on the UI thread.
        /// </summary>
        public static void Start()
        {
            _timer.Tick += OnTick;
            _timer.Start();
        }

        /// <summary>
        /// Sets the server the checks measure, by the name the game logged in to. Called from the login handler, which
        /// already asks the game for it, so the checks themselves never call into the game.
        /// </summary>
        public static void SetServer(string name)
        {
            _serverName = name;
            _server = null;
        }

        /// <summary>
        /// Shows a latency in the band colours: green up to 100 ms, orange up to 200 ms, red above. The box is only
        /// rewritten when the text changes.
        /// </summary>
        public static void Show(int latency)
        {
            RichTextBox box = Root.Instance.rtbPing;
            string text = $"⬤  {latency} ms";
            if (!box.Visible || text == _shown)
            {
                return;
            }
            _shown = text;
            box.ForeColor = latency <= 100 ? Color.LimeGreen : (latency <= 200 ? Color.Orange : Color.Red);
            box.Clear();
            box.AppendText(text);
        }

        public static void Clear()
        {
            _shown = "";
            if (Root.Instance.rtbPing.Text != "")
            {
                Root.Instance.rtbPing.Clear();
            }
        }

        // A check still waiting for its answer makes the next tick skip, so slow networks never pile up connections. A
        // network that's down simply fails the connection, which clears the monitor.
        private static async void OnTick(object sender, EventArgs e)
        {
            if (_measuring || !Root.Instance.rtbPing.Visible)
            {
                return;
            }
            Server server = Player.IsLoggedIn ? CurrentServer() : null;
            if (server == null)
            {
                Clear();
                return;
            }
            _measuring = true;
            try
            {
                int latency = await Task.Run(() => ServerDirectory.Ping(server.Ip, server.Port));
                if (latency < 0 || !Player.IsLoggedIn)
                {
                    Clear();
                }
                else
                {
                    Show(latency);
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Log("measuring the Ping Monitor's latency", ex);
            }
            finally
            {
                _measuring = false;
            }
        }

        private static Server CurrentServer()
        {
            if (_server == null && _serverName != null)
            {
                _server = Server.List?.FirstOrDefault(s => string.Equals(s.Name, _serverName, StringComparison.OrdinalIgnoreCase));
            }
            return _server;
        }

        #endregion
    }
}
