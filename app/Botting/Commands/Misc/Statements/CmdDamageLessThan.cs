using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when the damage taken or dealt, or the healing, in the last seconds is less than the amount.</summary>
    public class CmdDamageLessThan : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdDamageLessThan()
        {
            Tag = "This player";
            Text = "Damage in the last seconds is less than";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (CmdDamageGreaterThan.Amount(instance, Value1, Value2) >= int.Parse(instance.Value(Value3)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return CmdDamageGreaterThan.Label(Value1, Value2) + " is less than: " + Value3;
        }

        #endregion
    }
}
