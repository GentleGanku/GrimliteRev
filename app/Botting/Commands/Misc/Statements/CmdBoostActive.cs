using Grimoire.Game;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True while the boost (XP, Gold, Rep or Class) is active.</summary>
    public class CmdBoostActive : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdBoostActive()
        {
            Tag = "This player";
            Text = "Boost is active";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!Player.HasActiveBoost(instance.Value(Value1)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Boost is active: " + Value1;
        }

        #endregion
    }
}
