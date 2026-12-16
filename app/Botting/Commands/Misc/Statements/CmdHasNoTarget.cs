using Grimoire.Game;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True while you have no living target.</summary>
    public class CmdHasNoTarget : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdHasNoTarget()
        {
            Tag = "This player";
            Text = "Has no target";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (Player.HasTarget)
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Has no target";
        }

        #endregion
    }
}
