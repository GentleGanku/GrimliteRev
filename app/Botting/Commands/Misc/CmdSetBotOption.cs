using Grimoire.UI;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc
{
    /// <summary>
    /// Switches one Bot Manager option for the rest of the run, as if its box were ticked. Saved by the option's name,
    /// so a new option later doesn't shift old bots. Provoke uses the saved provoke packet.
    /// </summary>
    public class CmdSetBotOption : IBotCommand
    {
        #region Properties

        public string Option
        {
            get;
            set;
        }

        /// <summary>0 Off, 1 On, 2 Toggle, as Toggle Provoke's states.</summary>
        public int State
        {
            get;
            set;
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!BotManager.Instance.SetBotOption(instance.Value(Option ?? string.Empty), State, instance.Configuration))
            {
                BotUtilities.LogBot($"Set bot option: \"{Option}\" isn't an option this version knows.");
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"Set bot option: {Option}, {(State == 0 ? "Off" : State == 1 ? "On" : "Toggle")}";
        }

        #endregion
    }
}
