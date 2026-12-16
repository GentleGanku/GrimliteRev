using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Utils;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Item
{
    /// <summary>
    /// Takes off a worn item. Item-slot items go through UnequipPotion (the game clears the slot on its side only), the
    /// rest wait for the game's own unequip lock. Waits up to 5 s for the item to show as not worn.
    /// </summary>
    public class CmdUnequip : IBotCommand
    {
        #region Fields

        private string _itemName;

        #endregion

        #region Properties

        public string ItemName
        {
            get
            {
                return _itemName;
            }
            set
            {
                _itemName = value.UnifyQuotes();
            }
        }

        #endregion

        #region Methods

        public async Task Execute(IBotEngine instance)
        {
            string name = instance.Value(ItemName);
            InventoryItem item = Player.Inventory.Items?.FirstOrDefault(i => i.Name.UnifyQuotes().Equals(name, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                BotUtilities.LogBot($"Unequip: {name} isn't in the inventory.");
                return;
            }
            if (!item.IsEquipped)
            {
                BotUtilities.LogBot($"Unequip: {name} isn't worn.");
                return;
            }
            BotData.BotState = BotData.State.Transaction;
            if (item.Category == "Item")
            {
                Player.UnequipPotion(item.Name);
            }
            else
            {
                await instance.WaitUntil(() => World.IsActionAvailable(LockActions.UnequipItem), null, 10, 500);
                Player.Unequip(item.Id.ToString());
            }
            await instance.WaitUntil(() => Player.Inventory.Items?.Any(i => i.Id == item.Id && i.IsEquipped) != true, null, 10, 500);
        }

        public override string ToString()
        {
            return "Unequip: " + ItemName;
        }

        #endregion
    }
}
