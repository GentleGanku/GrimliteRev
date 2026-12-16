using Grimoire.Game;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True while you have a living target.</summary>
    public class CmdHasTarget : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdHasTarget()
        {
            Tag = "This player";
            Text = "Has a target";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!Player.HasTarget)
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Has a target";
        }

        #endregion
    }
}
