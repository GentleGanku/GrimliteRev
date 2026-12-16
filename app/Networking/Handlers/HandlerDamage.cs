using Grimoire.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Grimoire.Networking.Handlers
{
    /// <summary>
    /// Keeps the last minute of combat results from <c>ct</c> packets (caster, target, hp) for the Damage in the last
    /// seconds statements. They're counted when read, by the game's Battle Analyzer rules (World.handleSAR/SARS).
    /// </summary>
    public class HandlerDamage : IJsonMessageHandler
    {
        #region Fields

        private const int KeepSeconds = 60;
        private static readonly object _lock = new object();
        private static readonly Queue<Result> _results = new Queue<Result>();

        #endregion

        #region Properties

        public string[] HandledCommands
        {
            get;
        } = new string[1]
        {
            "ct"
        };

        #endregion

        #region Methods

        /// <summary>
        /// Returns the damage taken or dealt, or the healing (kind "Taken", "Dealt" or "Healed"), in the last seconds.
        /// As in the Battle Analyzer, a player's action counts only when it is yours, and a monster's only when it hits you.
        /// </summary>
        public static int Total(string kind, int seconds, int userId)
        {
            string me = userId.ToString(CultureInfo.InvariantCulture);
            DateTime since = DateTime.UtcNow.AddSeconds(-Math.Max(1, Math.Min(KeepSeconds, seconds)));
            int taken = 0;
            int dealt = 0;
            int healed = 0;
            lock (_lock)
            {
                foreach (Result result in _results)
                {
                    if (result.Time < since)
                    {
                        continue;
                    }
                    string[] caster = result.Caster.Split(':');
                    string[] target = result.Target.Split(':');
                    if (caster[0] == "p")
                    {
                        if (caster.Length > 1 && caster[1] == me)
                        {
                            if (result.Hp >= 0)
                            {
                                dealt += result.Hp;
                            }
                            else
                            {
                                healed -= result.Hp;
                            }
                        }
                    }
                    else if (target[0] == "p" && target.Length > 1 && target[1] == me)
                    {
                        if (result.Hp >= 0)
                        {
                            taken += result.Hp;
                        }
                        else
                        {
                            healed -= result.Hp;
                        }
                    }
                }
            }
            switch ((kind ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "dealt":
                    return dealt;
                case "healed":
                    return healed;
                default:
                    return taken;
            }
        }

        /// <summary>Stores each successful result (<c>iRes</c> 1) of the packet's <c>sara</c> and <c>sarsa</c> lists.</summary>
        public void Handle(JsonMessage message)
        {
            try
            {
                JToken data = message.DataObject;
                if (data == null)
                {
                    return;
                }
                DateTime now = DateTime.UtcNow;
                List<Result> found = new List<Result>();
                if (data["sara"] is JArray sara)
                {
                    foreach (JToken action in sara)
                    {
                        JToken result = action["actionResult"];
                        if (Number(action["iRes"]) == 1 && result != null && result["hp"] != null)
                        {
                            found.Add(new Result(now, (string)result["cInf"], (string)result["tInf"], Number(result["hp"])));
                        }
                    }
                }
                if (data["sarsa"] is JArray sarsa)
                {
                    foreach (JToken action in sarsa)
                    {
                        if (Number(action["iRes"]) == 1 && action["a"] is JArray hits)
                        {
                            foreach (JToken hit in hits)
                            {
                                if (hit["hp"] != null)
                                {
                                    found.Add(new Result(now, (string)action["cInf"], (string)hit["tInf"], Number(hit["hp"])));
                                }
                            }
                        }
                    }
                }
                lock (_lock)
                {
                    foreach (Result result in found)
                    {
                        _results.Enqueue(result);
                    }
                    while (_results.Count > 0 && _results.Peek().Time < now.AddSeconds(-KeepSeconds))
                    {
                        _results.Dequeue();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorReporter.Log("running HandlerDamage.Handle", ex);
            }
        }

        private static int Number(JToken token)
        {
            return token != null && double.TryParse(token.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? (int)Math.Round(value) : 0;
        }

        #endregion

        #region Nested types

        private struct Result
        {
            public Result(DateTime time, string caster, string target, int hp)
            {
                Time = time;
                Caster = caster ?? string.Empty;
                Target = target ?? string.Empty;
                Hp = hp;
            }

            public DateTime Time
            {
                get;
            }

            public string Caster
            {
                get;
            }

            public string Target
            {
                get;
            }

            public int Hp
            {
                get;
            }
        }

        #endregion
    }
}
