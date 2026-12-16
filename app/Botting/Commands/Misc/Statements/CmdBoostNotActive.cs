using Grimoire.Game;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True while the boost (XP, Gold, Rep or Class) is not active.</summary>
    public class CmdBoostNotActive : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdBoostNotActive()
        {
            Tag = "This player";
            Text = "Boost is not active";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (Player.HasActiveBoost(instance.Value(Value1)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Boost is not active: " + Value1;
        }

        #endregion
    }
}
