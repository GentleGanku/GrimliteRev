using Grimoire.Game;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when neither the bank nor the inventory holds the quantity on its own.</summary>
    public class CmdNotInBankOrInventory : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdNotInBankOrInventory()
        {
            Tag = "Item";
            Text = "Is in neither bank nor inventory";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (CmdInBankOrInventory.IsInEither(instance.Value(Value1), instance.Value(Value2)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"Is in neither bank nor inventory: {Value1}, {Value2}";
        }

        #endregion
    }
}
