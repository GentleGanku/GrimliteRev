using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Combat
{
    /// <summary>
    /// Kills a monster until you have the quantity, like Kill for item, but moves to another cell when the current one
    /// has none of that monster alive. The next cell comes from the map's monster list (cell and whether it's alive). A move
    /// also becomes the bot's cell, since Kill returns to that cell before attacking.
    /// </summary>
    public class CmdHuntFor : IBotCommand
    {
        #region Fields

        private string _monster;
        private string _itemName;

        #endregion

        #region Properties

        public string Monster
        {
            get
            {
                return _monster;
            }
            set
            {
                _monster = value.UnifyQuotes();
            }
        }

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

        public ItemType ItemType
        {
            get;
            set;
        }

        public string Quantity
        {
            get;
            set;
        }

        #endregion

        #region Methods

        public async Task Execute(IBotEngine instance)
        {
            string monster = instance.Value(Monster);
            CmdKill kill = new CmdKill
            {
                Monster = monster
            };
            while (instance.IsRunning && !Has(instance.Value(ItemName), instance.Value(Quantity)))
            {
                List<Game.Data.Monster> matches = World.Monsters.Where(m => Matches(m.Name, monster)).ToList();
                if (matches.Count == 0)
                {
                    BotUtilities.LogBot($"Hunt for item: {monster} isn't in this map.");
                    break;
                }
                string cell = Player.Cell;
                if (matches.Any(m => m.Alive && string.Equals(m.Cell, cell, StringComparison.OrdinalIgnoreCase)))
                {
                    await kill.Execute(instance);
                    continue;
                }
                Game.Data.Monster next = matches.FirstOrDefault(m => m.Alive && !string.Equals(m.Cell, cell, StringComparison.OrdinalIgnoreCase));
                if (next == null)
                {
                    await Task.Delay(1000);
                    continue;
                }
                Player.MoveToCell(next.Cell, "Left");
                BotData.BotCell = next.Cell;
                BotData.BotPad = "Left";
                await instance.WaitUntil(() => string.Equals(Player.Cell, next.Cell, StringComparison.OrdinalIgnoreCase), null, 10, 500);
            }
            Player.CancelTarget();
        }

        public override string ToString()
        {
            return $"Hunt for item: {ItemName} x{Quantity} ({Monster}{(ItemType == ItemType.TempItems ? ", temp" : string.Empty)})";
        }

        private static bool Matches(string name, string wanted)
        {
            return wanted == "*" || string.IsNullOrEmpty(wanted) || (name ?? string.Empty).UnifyQuotes().IndexOf(wanted, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool Has(string item, string quantity)
        {
            return ItemType == ItemType.Items ? Player.Inventory.ContainsItem(item, quantity) : Player.TempInventory.ContainsItem(item, quantity);
        }

        #endregion
    }
}
