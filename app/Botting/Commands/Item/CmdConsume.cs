using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Tools;
using Grimoire.Utils;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Item
{
    /// <summary>
    /// Uses an item-slot item (potions, scrolls and other consumables): puts it in the slot first when needed, waits for
    /// the game's potion lock and the slot's cooldown, then uses skill 5. Works while the bot's attacking is off.
    /// </summary>
    public class CmdConsume : IBotCommand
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

        /// <summary>
        /// After a potion is equipped the game refuses the slot ("The potion is not quite ready yet.") until the server
        /// confirms it or 5 s pass (world.lockdownPots), so that flag is waited out before using it.
        /// </summary>
        public async Task Execute(IBotEngine instance)
        {
            string name = instance.Value(ItemName);
            InventoryItem item = Player.Inventory.Items?.FirstOrDefault(i => i.Name.UnifyQuotes().Equals(name, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                BotUtilities.LogBot($"Consume: {name} isn't in the inventory.");
                return;
            }
            if (item.Category != "Item")
            {
                BotUtilities.LogBot($"Consume: {name} doesn't go in the item slot.");
                return;
            }
            if (!item.IsEquipped)
            {
                await item.Equip();
                if (Player.Inventory.Items?.Any(i => i.Id == item.Id && i.IsEquipped) != true)
                {
                    BotUtilities.LogBot($"Consume: {name} didn't go into the item slot.");
                    return;
                }
                await instance.WaitUntil(() => !GameObject.Get<bool>("world.lockdownPots"), null, 12, 500);
            }
            await Task.Delay(Math.Max(0, Player.SkillAvailable("5")));
            Flash.Call("UseSkill", "5");
        }

        public override string ToString()
        {
            return "Consume: " + ItemName;
        }

        #endregion
    }
}
