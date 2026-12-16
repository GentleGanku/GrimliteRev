using Grimoire.Game;
using Grimoire.Utils;
using System.Globalization;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True while the target's health is between the two percentages, both included.</summary>
    public class CmdTargetHealthBetween : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdTargetHealthBetween()
        {
            Tag = "This player";
            Text = "Target's health is between";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!IsBetween(instance.Value(Value1), instance.Value(Value2)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"Target's health is between: {Value1}% and {Value2}%";
        }

        /// <summary>Returns whether the target's health is within min and max percent, both ends included; false with no target.</summary>
        internal static bool IsBetween(string min, string max)
        {
            if (!Player.HasTarget)
            {
                return false;
            }
            double health = GameObject.Get<double>("world.myAvatar.target.dataLeaf.intHP");
            double maxHealth = GameObject.Get<double>("world.myAvatar.target.dataLeaf.intHPMax");
            if (maxHealth <= 0)
            {
                return false;
            }
            double percent = health / maxHealth * 100.0;
            return percent >= double.Parse(min, CultureInfo.InvariantCulture) && percent <= double.Parse(max, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
