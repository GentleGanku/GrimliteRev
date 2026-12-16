using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when the two variables don't hold the same text, ignoring case.</summary>
    public class CmdVarNotEqualVar : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdVarNotEqualVar()
        {
            Tag = "Misc";
            Text = "Var is not equal to Var";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (CmdVarEqualVar.AreEqual(instance, Value1, Value2))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"{Value1} is not equal to: {Value2}";
        }

        #endregion
    }
}
