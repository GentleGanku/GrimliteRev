using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Tools;
using Grimoire.Utils;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Item
{
    /// <summary>
    /// Buys a quantity of a shop item in one purchase (<c>max</c> for as many as the game allows). The bridge caps it at
    /// world.maximumShopBuys (gold or AC, tokens, the stack limit, 1 for armor, 100,000) and runs the game's bag check.
    /// </summary>
    public class CmdMultiBuy : IBotCommand
    {
        #region Fields

        private string _itemName;

        #endregion

        #region Properties

        public string ShopId
        {
            get;
            set;
        }

        /// <summary>The item's name, or its IDs as "ItemID,ShopItemID".</summary>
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

        /// <summary>A number, or "max".</summary>
        public string Quantity
        {
            get;
            set;
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            return Run(instance, ShopId, ItemName, Quantity, "Multi-buy");
        }

        public override string ToString()
        {
            return $"Multi-buy: {ItemName} x{CountText(Quantity)} (shop {ShopId})";
        }

        /// <summary>
        /// Loads the shop as Buy does, then asks the bridge to buy the quantity and says in the Bot log when it was
        /// lowered or nothing was bought. Waits up to 3 s for the inventory to show the purchase.
        /// </summary>
        internal static async Task Run(IBotEngine instance, string shopIdValue, string itemValue, string quantityValue, string label)
        {
            string item = instance.Value(itemValue);
            string quantityText = instance.Value(quantityValue).Trim();
            int shopId = int.Parse(instance.Value(shopIdValue));
            bool max = quantityText.Equals("max", StringComparison.OrdinalIgnoreCase);
            int wanted = max ? -1 : int.Parse(quantityText, CultureInfo.InvariantCulture);
            if (!max && wanted < 1)
            {
                BotUtilities.LogBot($"{label}: the quantity for {item} is {wanted}, so nothing was bought.");
                return;
            }
            BotData.BotState = BotData.State.Transaction;
            await Shop.Load(shopId);
            await instance.WaitUntil(() => World.IsActionAvailable(LockActions.BuyItem), null, 10, 500);
            await BotUtilities.MoveOutOfCombat();
            int before = OwnedQuantity(item);
            BuyResult result = Flash.Call<BuyResult>("BuyItemQuantity", shopId.ToString(), item, wanted.ToString(CultureInfo.InvariantCulture));
            if (result == null || !result.Found)
            {
                BotUtilities.LogBot($"{label}: {item} isn't in shop {shopId}, so nothing was bought.");
                return;
            }
            if (result.Locked)
            {
                BotUtilities.LogBot($"{label}: {item} is locked by a quest requirement, so nothing was bought.");
                return;
            }
            if (result.Full)
            {
                BotUtilities.LogBot($"{label}: the inventory is full for {item}, so nothing was bought.");
                return;
            }
            if (result.Sent < 1)
            {
                BotUtilities.LogBot($"{label}: the game allows 0 of {item} (not enough gold, AC, tokens or materials, or the stack is full), so nothing was bought.");
                return;
            }
            if (!max && result.Sent < wanted)
            {
                BotUtilities.LogBot($"{label}: lowered {item} from {wanted} to {result.Sent}, the most the game allows.");
            }
            await instance.WaitUntil(() => OwnedQuantity(item) > before, null, 6, 500);
        }

        /// <summary>Returns a quantity for the list text: the number, or " max".</summary>
        internal static string CountText(string quantity)
        {
            return string.Equals(quantity?.Trim(), "max", StringComparison.OrdinalIgnoreCase) ? " max" : quantity;
        }

        private static int OwnedQuantity(string item)
        {
            string[] ids = item.Split(',');
            bool byId = ids.Length == 2 && int.TryParse(ids[0], out _) && int.TryParse(ids[1], out _);
            InventoryItem owned = Player.Inventory.Items?.FirstOrDefault(i => byId ? i.Id == int.Parse(ids[0]) : i.Name.UnifyQuotes().Equals(item, StringComparison.OrdinalIgnoreCase));
            return owned?.Quantity ?? 0;
        }

        #endregion

        #region Nested types

        /// <summary>The bridge's BuyItemQuantity answer.</summary>
        private sealed class BuyResult
        {
            public bool Found
            {
                get;
                set;
            }

            public bool Locked
            {
                get;
                set;
            }

            public int Max
            {
                get;
                set;
            }

            public int Sent
            {
                get;
                set;
            }

            public bool Full
            {
                get;
                set;
            }
        }

        #endregion
    }
}
