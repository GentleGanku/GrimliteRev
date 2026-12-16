using Grimoire.Game;
using Grimoire.Networking.Handlers;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when the damage taken or dealt, or the healing, in the last seconds is greater than the amount.</summary>
    public class CmdDamageGreaterThan : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdDamageGreaterThan()
        {
            Tag = "This player";
            Text = "Damage in the last seconds is greater than";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (Amount(instance, Value1, Value2) <= int.Parse(instance.Value(Value3)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return Label(Value1, Value2) + " is greater than: " + Value3;
        }

        /// <summary>Returns the damage taken or dealt, or the healing, in the last seconds (1 to 60).</summary>
        internal static int Amount(IBotEngine instance, string kind, string seconds)
        {
            return HandlerDamage.Total(kind, int.Parse(instance.Value(seconds)), Player.UserID);
        }

        internal static string Label(string kind, string seconds)
        {
            switch ((kind ?? string.Empty).ToLowerInvariant())
            {
                case "dealt":
                    return $"Damage dealt in the last {seconds} s";
                case "healed":
                    return $"Healing in the last {seconds} s";
                default:
                    return $"Damage taken in the last {seconds} s";
            }
        }

        #endregion
    }
}
