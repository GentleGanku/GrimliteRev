namespace Grimoire.Botting
{
    /// <summary>
    /// One set of client options: the main menu's Settings > Game Options, or a bot's options in Bot Manager.
    /// <see cref="OptionsManager.Refresh"/> combines the two into what the client uses.
    /// </summary>
    public class GameOptions
    {
        #region Properties

        public bool InfiniteRange
        {
            get;
            set;
        }

        public bool ProvokeMonsters
        {
            get;
            set;
        }

        public bool EnemyMagnet
        {
            get;
            set;
        }

        public bool LagKiller
        {
            get;
            set;
        }

        public bool SkipCutscenes
        {
            get;
            set;
        }

        public int WalkSpeed
        {
            get;
            set;
        } = 8;

        public bool AntiAfk
        {
            get;
            set;
        }

        public bool HideDeathAds
        {
            get;
            set;
        }

        public bool AnonymousMode
        {
            get;
            set;
        }

        #endregion
    }
}
