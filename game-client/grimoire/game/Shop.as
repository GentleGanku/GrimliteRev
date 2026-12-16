package grimoire.game
{
    import flash.display.MovieClip;
    import grimoire.Root;

    // Shops: loading them, buying and selling, and the purchase checks the game makes.
    public class Shop
    {
        // #region Fields

        private static var game:* = Root.Game;
        private static var LoadedShops:Array = [];

        // #endregion

        // #region Methods

        // This function keeps a copy of a loaded shop for getShops.
        public static function onShopLoaded(shop:Object):void
        {
            var target:Object = new Object();
            target.Location = shop.Location;
            target.sName = shop.sName;
            target.ShopID = shop.ShopID;
            target.items = [];
            var i:int;
            while (i < shop.items.length)
            {
                target.items.push(shop.items[i]);
                i++;
            }
            LoadedShops.push(target);
        }

        // This function forgets the loaded shop.
        public static function resetShopInfo():void
        {
            game.world.shopinfo = null;
        }

        // This function returns whether a shop with items has loaded.
        public static function isShopLoaded():String
        {
            var shopInfo:* = game.world.shopinfo;
            return (((shopInfo != null) && (shopInfo.items != null)) && (shopInfo.items.length > 0)) ? Root.trueString : Root.falseString;
        }

        // This function buys the item with the given name, through the shop window when byEvent is true.
        public static function buyItem(itemName:String, byEvent:Boolean=false):void
        {
            var item:Object = getShopItem(Root.nameKey(itemName));
            if (item != null)
            {
                if (!byEvent)
                {
                    game.world.sendBuyItemRequest(item);
                }
                else
                {
                    buyByEvent(item);
                }
            }
        }

        // This function buys the item with the given item and shop item IDs, through the shop window when byEvent.
        public static function buyItemByID(itemID:int, shopID:int, shopItemID:int, byEvent:Boolean=false):void
        {
            if (!byEvent)
            {
                game.sfc.sendXtMessage("zm", "buyItem", [itemID, shopID, shopItemID], "str", Root.Game.world.curRoom);
            }
            else
            {
                var item:Object = getShopItemByID(itemID, shopItemID);
                if (item != null)
                {
                    buyByEvent(item);
                }
            }
        }

        // This function returns whether the item with the given name passes the game's purchase checks.
        public static function canBuyItem(itemName:String):String
        {
            return isBuyable(getShopItem(Root.nameKey(itemName)));
        }

        // This function returns whether the item with the given IDs passes the game's purchase checks.
        public static function canBuyItemByID(itemID:int, shopItemID:int):String
        {
            return isBuyable(getShopItemByID(itemID, shopItemID));
        }

        // This function returns the loaded shop's item with the given name, or null.
        public static function getShopItem(itemName:String):Object
        {
            var item:Object;
            var i:int;
            if ((game.world.shopinfo == null) || (game.world.shopinfo.items == null))
            {
                return null;
            }
            while (i < game.world.shopinfo.items.length)
            {
                item = game.world.shopinfo.items[i];
                if (Root.nameKey(item.sName) == itemName)
                {
                    return item;
                }
                i++;
            }
            return null;
        }

        // This function returns the loaded shop's item with the given item and shop item IDs, or null.
        public static function getShopItemByID(itemID:int, shopItemID:int):Object
        {
            var item:Object;
            if (game.world.shopinfo == null)
            {
                return null;
            }
            for each (item in game.world.shopinfo.items)
            {
                if ((item.ItemID == itemID) && (item.ShopItemID == shopItemID))
                {
                    return item;
                }
            }
            return null;
        }

        // This function buys quantity of a shop item (a name, or "ItemID,ShopItemID") in one purchase, -1 for as many
        // as the game allows, after the game's own limit and bag checks. It returns {found, locked, max, sent, full}.
        public static function buyItemQuantity(shopID:int, itemName:String, quantity:int):String
        {
            var result:Object = {found: false, locked: false, max: 0, sent: 0, full: false};
            var shop:* = game.world.shopinfo;
            var invCat:* = Root.gameDomain.getDefinition("InvCat");
            var avatar:* = game.world.myAvatar;
            var ids:Array = itemName.split(",");
            var item:Object;
            if ((shop == null) || (int(shop.ShopID) != shopID))
            {
                return JSON.stringify(result);
            }
            item = ((ids.length == 2) && !isNaN(parseInt(ids[0])) && !isNaN(parseInt(ids[1])))
                ? getShopItemByID(parseInt(ids[0]), parseInt(ids[1]))
                : getShopItem(Root.nameKey(itemName));
            if (item == null)
            {
                return JSON.stringify(result);
            }
            result.found = true;
            if (invCat.isQuestLocked(item, game.world))
            {
                result.locked = true;
                return JSON.stringify(result);
            }
            result.max = game.world.maximumShopBuys(item);
            result.sent = Math.max(0, (quantity < 0) ? result.max : Math.min(quantity, result.max));
            if ((result.sent > 0) && !game.isHouseItem(item)
                && invCat.isFullFor(avatar.items, item, avatar.objData.iBagSlots, invCat.freedBy(avatar.items, item, result.sent)))
            {
                result.full = true;
                result.sent = 0;
            }
            if (result.sent > 0)
            {
                game.world.sendBuyItemRequestWithQuantity({accept: true, iSel: item, iQty: result.sent});
            }
            return JSON.stringify(result);
        }

        // This function returns the shops kept by onShopLoaded as JSON.
        public static function getShops():String
        {
            return JSON.stringify(LoadedShops);
        }

        // This function loads the shop with the given ID.
        public static function load(shopID:String):void
        {
            game.world.sendLoadShopRequest(parseInt(shopID));
        }

        // This function loads the hair shop with the given ID.
        public static function loadHairShop(shopID:String):void
        {
            game.world.sendLoadHairShopRequest(parseInt(shopID));
        }

        // This function opens the armor customizer.
        public static function loadArmorCustomizer():void
        {
            game.openArmorCustomize();
        }

        // This function sells the inventory item with the given name.
        public static function sellItem(itemName:String):void
        {
            var item:Object = Inventory.getItem(itemName);
            game.world.sendSellItemRequest(item);
        }

        // This function opens the loaded shop's window, as a merge shop when it is one.
        public static function openShop():void
        {
            if (game.isMergeShop(game.world.shopinfo))
            {
                game.ui.mcPopup.fOpen("MergeShop");
            }
            else
            {
                game.ui.mcPopup.fOpen("Shop");
            }
        }

        // This function selects the item in the shop window and buys it without the confirmation prompt.
        private static function buyByEvent(item:Object):void
        {
            var layout:MovieClip = (game.ui.mcPopup.getChildByName("mcShop") as MovieClip);
            if (layout != null)
            {
                layout.update({"eventType":"listItemASel", "fData":item});
                game.world.sendBuyItemRequestWithQuantity({"accept":true, "iSel":item, "iQty":1});
            }
        }

        // This function returns whether the item passes the game's quest lock and token checks.
        private static function isBuyable(item:Object):String
        {
            var invCat:* = Root.gameDomain.getDefinition("InvCat");
            if ((item == null) || invCat.isQuestLocked(item, game.world)
                || (invCat.isToken(item) && (invCat.tokenHave(item, game.world) < invCat.tokenNeed(item, ((Number(item.iQty)) || (1))))))
            {
                return Root.falseString;
            }
            return Root.trueString;
        }

        // #endregion
    }
}
