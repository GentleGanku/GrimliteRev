using Grimoire.Game;
using Grimoire.Networking;
using Grimoire.Networking.Handlers;
using Grimoire.Tools;
using Grimoire.UI;
using Grimoire.Utils;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Grimoire.Botting
{
    public class OptionsManager
    {
        #region Fields

        private static readonly string[] empty = new string[0];
        // What applies while Camouflage is on: every option off, at the game's own walk speed.
        private static readonly GameOptions _camouflageOptions = new GameOptions();
        private static bool _isRunning;
        private static bool _botActive;
        private static bool _lagKiller;
        private static bool _infRange;
        private static bool _afk;
        private static int _loopGeneration;
        private static readonly Stopwatch _packetSpamTimer = new Stopwatch();

        #endregion

        #region Constructors

        static OptionsManager()
        {
            WalkSpeed = 8;
        }

        #endregion

        #region Events

        public static event Action<bool> StateChanged;

        #endregion

        #region Properties

        public static bool IsRunning
        {
            get
            {
                return _isRunning;
            }
            private set
            {
                _isRunning = value;
                StateChanged?.Invoke(value);
            }
        }

        /// <summary>
        /// The options set in the main menu's Settings > Game Options. They apply while no bot runs.
        /// </summary>
        public static GameOptions MenuOptions
        {
            get;
        } = new GameOptions();

        /// <summary>
        /// The options set in Bot Manager. They apply only while a bot runs.
        /// </summary>
        public static GameOptions BotOptions
        {
            get;
        } = new GameOptions();

        /// <summary>
        /// Whether Camouflage is on. Then no option applies, the menu's or a bot's; both sets keep their values, so
        /// turning Camouflage off brings them back on the next <see cref="Refresh"/>.
        /// </summary>
        public static bool Camouflaged
        {
            get;
            set;
        }

        public static bool ProvokeMonsters
        {
            get;
            set;
        }

        public static bool PacketSpam
        {
            get;
            set;
        }

        public static string ProvokePacket
        {
            get;
            set;
        }

        public static string SpamPacket
        {
            get;
            set;
        }

        public static bool EnemyMagnet
        {
            get;
            set;
        }

        public static bool LagKiller
        {
            get
            {
                return _lagKiller;
            }
            set
            {
                _lagKiller = value;
                SetLagKiller();
            }
        }

        public static bool SkipCutscenes
        {
            get;
            set;
        }

        public static bool InfiniteRange
        {
            get
            {
                return _infRange;
            }
            set
            {
                _infRange = value;
                SetInfiniteRange(value);
            }
        }

        public static int WalkSpeed
        {
            get;
            set;
        }

        public static int Timer
        {
            get;
            set;
        } = 250;

        public static int PacketDelay
        {
            get;
            set;
        }

        public static bool AFK
        {
            get
            {
                return _afk;
            }
            set
            {
                _afk = value;
                if (value)
                    Proxy.Instance.RegisterHandler(HandlerAFK1);
                else
                    Proxy.Instance.UnregisterHandler(HandlerAFK1);
            }
        }

        public static bool WarningMsgFilter
        {
            get;
            set;
        }

        /// <summary>
        /// Whether Anti-AFK is on: the bridge clears an AFK status the moment the server sets it and sends a keep-alive
        /// every few minutes (game-client AntiAfk.as).
        /// </summary>
        public static bool AntiAfk
        {
            get;
            private set;
        }

        /// <summary>
        /// Whether the game's death ads are hidden. Off sets the game's own preference back to showing them.
        /// </summary>
        public static bool HideDeathAds
        {
            get;
            private set;
        }

        /// <summary>
        /// Whether Anonymous Mode blanks out the player's profile (game-client Anonymous.as).
        /// </summary>
        public static bool AnonymousMode
        {
            get;
            private set;
        }

        /// <summary>
        /// Whether the options loop has something to do. A running bot always keeps it going, because bot commands
        /// such as packet spam switch options on during the run.
        /// </summary>
        private static bool NeedsLoop
        {
            get
            {
                return _botActive || PacketSpam || EnemyMagnet || SkipCutscenes || ProvokeMonsters || WalkSpeed != 8;
            }
        }

        private static IXtMessageHandler HandlerAFK1
        {
            get;
        } = new HandlerAFK();

        #endregion

        #region Methods

        public static void SetInfiniteRange(bool Toggle) => Flash.Call("SetInfiniteRange", Toggle);

        public static void SetEnemyMagnet() => Flash.Call("SetEnemyMagnet", empty);

        public static void SetLagKiller() => Flash.Call("SetLagKiller", !LagKiller);

        public static void SetSkipCutscenes() => Flash.Call("SetSkipCutscenes", (BotData.BotCell == null) ? "Enter" : BotData.BotCell, (BotData.BotPad == null) ? "Spawn" : BotData.BotPad);

        public static void SetWalkSpeed() => Flash.Call("SetWalkSpeed", WalkSpeed);

        /// <summary>
        /// Hides the game's death ads, or shows them again. The game keeps the choice in its saved preferences, so
        /// turning Hide Death Ads off has to set it back.
        /// </summary>
        public static void ApplyDeathAds()
        {
            if (Player.IsLoggedIn)
            {
                Player.HasDeathAd = !HideDeathAds;
            }
        }

        /// <summary>
        /// Applies the bot's options for as long as the bot runs.
        /// </summary>
        public static void Start()
        {
            _botActive = true;
            Refresh();
        }

        /// <summary>
        /// Switches back from the bot's options to the menu's when the bot stops. Packet spam is set by a bot
        /// command, so it ends with the bot. When provoke turns off, the player moves to a cell of their own so the
        /// provoked monsters stop following.
        /// </summary>
        public static void Stop()
        {
            bool provoked = ProvokeMonsters;
            _botActive = false;
            PacketSpam = false;
            Refresh();
            if (provoked && !ProvokeMonsters)
            {
                BotUtilities.MoveToSelfCell();
            }
        }

        /// <summary>
        /// Sets the options the client uses: none while Camouflage is on, otherwise Bot Manager's while a bot runs and
        /// the main menu's Game Options when none does. Starting a bot switches from the menu's set to the bot's, and
        /// stopping it switches back. Only a value that changes is sent to the game, and the options loop starts when
        /// something needs it.
        /// </summary>
        public static void Refresh()
        {
            GameOptions active = Camouflaged ? _camouflageOptions : (_botActive ? BotOptions : MenuOptions);
            if (active.InfiniteRange != InfiniteRange)
            {
                InfiniteRange = active.InfiniteRange;
            }
            if (active.LagKiller != LagKiller)
            {
                LagKiller = active.LagKiller;
            }
            ProvokeMonsters = active.ProvokeMonsters;
            if (active.AntiAfk != AntiAfk)
            {
                AntiAfk = active.AntiAfk;
                Flash.Call("setAntiAfk", AntiAfk);
            }
            if (active.HideDeathAds != HideDeathAds)
            {
                HideDeathAds = active.HideDeathAds;
                ApplyDeathAds();
            }
            if (active.AnonymousMode != AnonymousMode)
            {
                AnonymousMode = active.AnonymousMode;
                Flash.Call("setAnonymousMode", AnonymousMode);
            }
            EnemyMagnet = active.EnemyMagnet;
            SkipCutscenes = active.SkipCutscenes;
            int walkSpeed = active.WalkSpeed;
            if (walkSpeed != WalkSpeed)
            {
                WalkSpeed = walkSpeed;
                if (Player.IsLoggedIn)
                {
                    SetWalkSpeed();
                }
            }
            if (NeedsLoop && !IsRunning && Player.IsLoggedIn)
            {
                ApplySettings().Forget("applying the client options");
            }
        }

        /// <summary>
        /// Sends the options that are on to a freshly loaded world, which starts with all of them off, and starts the
        /// options loop when something needs it. Called after every login.
        /// </summary>
        public static void ApplyOnLogin()
        {
            Flash.Call("setAntiAfk", AntiAfk);
            ApplyDeathAds();
            if (InfiniteRange)
            {
                SetInfiniteRange(true);
            }
            if (LagKiller)
            {
                SetLagKiller();
            }
            if (NeedsLoop && !IsRunning)
            {
                ApplySettings().Forget("applying the client options");
            }
        }

        public static void SetClientLevel()
        {
            _ = Proxy.Instance.SendToClient("{\"t\":\"xt\",\"b\":{\"r\":-1,\"o\":{\"cmd\":\"levelUp\",\"intExpToLevel\":\"0\",\"intLevel\":" + Player.levelCap + "}}}");
        }

        /// <summary>
        /// Sends the packet-spam packet. It is called on every options tick (250 ms) and sends only once PacketDelay
        /// has passed since the last packet.
        /// </summary>
        public static async void SetPacketSpam()
        {
            try
            {
                if (_packetSpamTimer.IsRunning && _packetSpamTimer.ElapsedMilliseconds < PacketDelay)
                {
                    return;
                }
                _packetSpamTimer.Restart();
                await Proxy.Instance.SendToServer($"{SpamPacket}");
            }
            catch (Exception ex)
            {
                ErrorReporter.Log("running OptionsManager.SetPacketSpam", ex);
            }
        }

        /// <summary>
        /// Runs the options loop while something needs it. Each call starts a new loop; an older one sees a newer
        /// generation and exits, so a quick Stop and Start (as auto-relogin does) doesn't leave two loops sending
        /// everything twice. The newest loop clears <see cref="IsRunning"/> when it ends, for example on logout, so
        /// turning an option on afterwards starts a new one.
        /// </summary>
        public static async Task ApplySettings()
        {
            int generation = Interlocked.Increment(ref _loopGeneration);
            IsRunning = true;
            while (IsRunning && generation == _loopGeneration && NeedsLoop && Player.IsLoggedIn)
            {
                bool alive = (PacketSpam || EnemyMagnet) && Player.IsAlive;
                if (PacketSpam && alive)
                    SetPacketSpam();
                if (EnemyMagnet && alive)
                    SetEnemyMagnet();
                if (SkipCutscenes && World.ActiveCutscene > 0)
                    SetSkipCutscenes();
                if (Player.walkSpeed != WalkSpeed)
                    SetWalkSpeed();
                Provoke();
                await Task.Delay(millisecondsDelay: Timer);
            }
            if (generation == _loopGeneration)
            {
                IsRunning = false;
            }
        }

        private static void Provoke()
        {
            if (ProvokeMonsters)
            {
                World.SendPacket(!string.IsNullOrEmpty(ProvokePacket) && !ProvokePacket.Contains("MonMapID") ? $"{ProvokePacket}" : $"%xt%zm%aggroMon%{World.RoomId}%{string.Join("%", World.MonstersInCell(Player.Cell)?.ConvertAll<int>(m => m.MonMapID))}%");
            }
        }

        #endregion
    }
}