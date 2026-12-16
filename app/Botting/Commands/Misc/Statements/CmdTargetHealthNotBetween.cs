using Grimoire.Game;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True while the target's health is outside the two percentages, or there's no target.</summary>
    public class CmdTargetHealthNotBetween : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdTargetHealthNotBetween()
        {
            Tag = "This player";
            Text = "Target's health is not between";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (CmdTargetHealthBetween.IsBetween(instance.Value(Value1), instance.Value(Value2)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"Target's health is not between: {Value1}% and {Value2}%";
        }

        #endregion
    }
}
