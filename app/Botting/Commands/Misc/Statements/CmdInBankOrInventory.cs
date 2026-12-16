using Grimoire.Game;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when the bank or the inventory holds the quantity on its own (3 in the bank and 2 in the inventory is not 5).</summary>
    public class CmdInBankOrInventory : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdInBankOrInventory()
        {
            Tag = "Item";
            Text = "Is in bank or inventory";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!IsInEither(instance.Value(Value1), instance.Value(Value2)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"Is in bank or inventory: {Value1}, {Value2}";
        }

        internal static bool IsInEither(string item, string quantity)
        {
            return Player.Bank.ContainsItem(item, quantity) || Player.Inventory.ContainsItem(item, quantity);
        }

        #endregion
    }
}
