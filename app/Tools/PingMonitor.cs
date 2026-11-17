using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.UI;
using Grimoire.Utils;
using System;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace Grimoire.Tools
{
    /// <summary>
    /// The Ping Monitor beside the main menu. Every 5 seconds it measures the latency to the server you're on from
    /// outside the game (a timed connection to its address and game port, <see cref="ServerDirectory.Ping"/>), while
    /// it's switched on, you're logged in and the PC has a network connection. Otherwise it shows nothing.
    /// </summary>
    public static class PingMonitor
    {
        #region Fields

        private const int Interval = 5000;

        private static readonly Timer _timer = new Timer { Interval = Interval };
        private static bool _measuring;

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
        /// Shows a latency in the band colours: green up to 100 ms, orange up to 200 ms, red above.
        /// </summary>
        public static void Show(int latency)
        {
            RichTextBox box = Root.Instance.rtbPing;
            if (!box.Visible)
            {
                return;
            }
            box.ForeColor = latency <= 100 ? Color.LimeGreen : (latency <= 200 ? Color.Orange : Color.Red);
            box.Clear();
            box.AppendText($"⬤  {latency} ms");
        }

        public static void Clear()
        {
            if (Root.Instance.rtbPing.Text != "")
            {
                Root.Instance.rtbPing.Clear();
            }
        }

        // A check still waiting for its answer makes the next tick skip, so slow networks never pile up connections.
        private static async void OnTick(object sender, EventArgs e)
        {
            if (_measuring || !Root.Instance.rtbPing.Visible)
            {
                return;
            }
            if (!Player.IsLoggedIn || !NetworkInterface.GetIsNetworkAvailable())
            {
                Clear();
                return;
            }
            _measuring = true;
            try
            {
                string name = World.ServerName();
                Server server = Server.List?.FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
                int latency = server == null ? -1 : await ServerDirectory.Ping(server.Ip, server.Port);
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

        #endregion
    }
}
