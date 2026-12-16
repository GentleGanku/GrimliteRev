using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Tools;
using Grimoire.Utils;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when the item is starred as a favourite (kept per character on this PC).</summary>
    public class CmdIsFavourite : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdIsFavourite()
        {
            Tag = "Item";
            Text = "Is a favourite";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!IsFavourite(instance.Value(Value1)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Is a favourite: " + Value1;
        }

        /// <summary>Returns whether the item, found in the inventory or the bank, is starred as a favourite.</summary>
        internal static bool IsFavourite(string name)
        {
            string wanted = (name ?? string.Empty).UnifyQuotes();
            InventoryItem item = Player.Inventory.Items?.FirstOrDefault(i => i.Name.UnifyQuotes().Equals(wanted, StringComparison.OrdinalIgnoreCase))
                ?? Player.Bank.Items?.FirstOrDefault(i => i.Name.UnifyQuotes().Equals(wanted, StringComparison.OrdinalIgnoreCase));
            return item != null && Flash.Call<bool>("IsFavourite", new string[1] { item.Id.ToString() });
        }

        #endregion
    }
}
