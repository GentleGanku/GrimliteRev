package grimoire.game
{
    import grimoire.Root;

    // The player's inventory, temporary inventory and house items.
    public class Inventory
    {
        // #region Fields

        private static var game:* = Root.Game;

        // #endregion

        // #region Methods

        // This function returns every inventory item as JSON.
        public static function inventoryItems():String
        {
            return JSON.stringify(game.world.myAvatar.items);
        }

        // This function returns the inventory item with the given name, or null.
        public static function getItem(itemName:String):Object
        {
            var key:String = Root.nameKey(itemName);
            var item:Object;
            for each (item in game.world.myAvatar.items)
            {
                if (Root.nameKey(item.sName) == key)
                {
                    return item;
                }
            }
            return null;
        }

        // This function returns the inventory item with the given item ID, or null.
        public static function getItemByID(itemID:int):Object
        {
            var item:Object;
            for each (item in game.world.myAvatar.items)
            {
                if (item.ItemID == itemID)
                {
                    return item;
                }
            }
            return null;
        }

        // This function returns whether the item ID is starred as a favourite, false when the game has no favourites.
        // Favourites are kept per character on this PC (FavStore).
        public static function isFavourite(itemID:int):String
        {
            try
            {
                return Root.gameDomain.getDefinition("liteAssets.draw.FavStore").has(itemID) ? Root.trueString : Root.falseString;
            }
            catch (e:Error)
            {
            }
            return Root.falseString;
        }

        // This function returns the number of inventory slots.
        public static function inventorySlots():int
        {
            return game.world.myAvatar.objData.iBagSlots;
        }

        // This function returns the number of used inventory slots, counting bag items only.
        public static function usedInventorySlots():int
        {
            return Root.gameDomain.getDefinition("InvCat").countBag(game.world.myAvatar.items);
        }

        // This function returns the number of used misc slots.
        public static function usedMiscSlots():int
        {
            return Root.gameDomain.getDefinition("InvCat").countMisc(game.world.myAvatar.items);
        }

        // This function returns every temporary item as JSON.
        public static function tempItems():String
        {
            return JSON.stringify(game.world.myAvatar.tempitems);
        }

        // This function returns the temporary item with the given name, or null.
        public static function getTempItem(itemName:String):Object
        {
            var key:String = Root.nameKey(itemName);
            var item:Object;
            for each (item in game.world.myAvatar.tempitems)
            {
                if (Root.nameKey(item.sName) == key)
                {
                    return item;
                }
            }
            return null;
        }

        // This function returns whether the temporary inventory holds the item, in at least itemQty ("*" for any).
        public static function isItemInTemp(itemName:String, itemQty:String):String
        {
            var item:Object = getTempItem(itemName);
            if (item == null)
            {
                return Root.falseString;
            }
            return (itemQty == "*") ? Root.trueString : ((item.iQty >= parseInt(itemQty)) ? Root.trueString : Root.falseString);
        }

        // This function returns every house item as JSON.
        public static function houseItems():String
        {
            return JSON.stringify(game.world.myAvatar.houseitems);
        }

        // This function returns the number of house slots.
        public static function houseSlots():int
        {
            return game.world.myAvatar.objData.iHouseSlots;
        }

        // #endregion
    }
}
