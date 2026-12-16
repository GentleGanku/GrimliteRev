using Grimoire.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Grimoire.Networking.Handlers
{
    /// <summary>
    /// Keeps the map's <c>event</c> packets with the time they arrived, for the Map event happened statements. A boss
    /// map sends <c>{"cmd":"event","args":{"zoneSet":"A"}}</c> when its zone changes. Cleared on every map join.
    /// </summary>
    public class HandlerMapEvents : IJsonMessageHandler
    {
        #region Fields

        private const int KeepCount = 200;
        private static readonly object _lock = new object();
        private static readonly Queue<KeyValuePair<DateTime, string>> _events = new Queue<KeyValuePair<DateTime, string>>();

        #endregion

        #region Properties

        public string[] HandledCommands
        {
            get;
        } = new string[2]
        {
            "event",
            "moveToArea"
        };

        #endregion

        #region Methods

        /// <summary>Returns whether an event in the last seconds contains the text, matched against the whole packet.</summary>
        public static bool Happened(string text, int seconds)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            DateTime since = DateTime.UtcNow.AddSeconds(-Math.Max(1, seconds));
            lock (_lock)
            {
                return _events.Any(e => e.Key >= since && e.Value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
            }
        }

        public void Handle(JsonMessage message)
        {
            try
            {
                lock (_lock)
                {
                    if (message.Command == "moveToArea")
                    {
                        _events.Clear();
                        return;
                    }
                    _events.Enqueue(new KeyValuePair<DateTime, string>(DateTime.UtcNow, message.RawContent ?? string.Empty));
                    while (_events.Count > KeepCount)
                    {
                        _events.Dequeue();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Log("running HandlerMapEvents.Handle", ex);
            }
        }

        #endregion
    }
}
