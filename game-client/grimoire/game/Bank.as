package grimoire.game
{
    import flash.events.Event;
    import grimoire.Root;

    // The bank: its items and slots, moving items between bank and inventory, and the checks the game makes.
    public class Bank
    {
        // #region Fields

        public static var loaded:Boolean = false;
        private static var game:* = Root.Game;

        // #endregion

        // #region Methods

        // This function returns the bank items as JSON, or an empty list before the bank has loaded.
        public static function bankItems():String
        {
            var bankInfo:* = game.world.bankinfo;
            return JSON.stringify(((bankInfo == null) || (bankInfo.items == null)) ? [] : bankInfo.items);
        }

        // This function returns the number of bank slots.
        public static function bankSlots():int
        {
            return game.world.myAvatar.objData.iBankSlots;
        }

        // This function returns the number of used bank slots.
        public static function usedBankSlots():int
        {
            return game.world.myAvatar.iBankCount;
        }

        // This function moves the item with the given name to the bank (target "Bank") or to the inventory.
        public static function transfer(target:String, itemName:String):void
        {
            var item:Object = (target == "Bank") ? Inventory.getItem(itemName) : getItem(itemName);
            if (item != null)
            {
                if (target == "Bank")
                {
                    game.world.sendBankFromInvRequest(item);
                }
                else
                {
                    game.world.sendBankToInvRequest(item);
                }
            }
        }

        // This function returns whether the game allows moving the item to the bank or the inventory.
        public static function canTransfer(target:String, itemName:String):String
        {
            var invCat:* = Root.gameDomain.getDefinition("InvCat");
            var avatar:* = game.world.myAvatar;
            var label:String = game.ui.mcPopup.currentLabel;
            var item:Object = (target == "Bank") ? Inventory.getItem(itemName) : getItem(itemName);
            var allowed:Boolean;
            if (item == null)
            {
                return Root.falseString;
            }
            if (target == "Bank")
            {
                allowed = !(invCat.isClass(item) || item.bEquip || ((item.bCoins == 0) && (avatar.iBankCount >= avatar.objData.iBankSlots)));
            }
            else if (invCat.isHouse(item))
            {
                allowed = (avatar.houseitems.length < avatar.objData.iHouseSlots);
            }
            else
            {
                allowed = !(((label == "Bank") && invCat.isFullFor(avatar.items, item, avatar.objData.iBagSlots)) || ((label == "HouseBank") && (avatar.houseitems.length >= avatar.objData.iHouseSlots)));
            }
            return allowed ? Root.trueString : Root.falseString;
        }

        // This function swaps an inventory item with a bank item.
        public static function bankSwap(itemName:String, bItemName:String):void
        {
            var inventoryItem:Object = Inventory.getItem(itemName);
            var bankItem:Object = getItem(bItemName);
            if ((inventoryItem != null) && (bankItem != null))
            {
                game.world.sendBankSwapInvRequest(bankItem, inventoryItem);
            }
        }

        // This function returns whether the game allows swapping the inventory item with the bank item.
        public static function canBankSwap(itemName:String, bItemName:String):String
        {
            var invCat:* = Root.gameDomain.getDefinition("InvCat");
            var avatar:* = game.world.myAvatar;
            var inventoryItem:Object = Inventory.getItem(itemName);
            var bankItem:Object = getItem(bItemName);
            if ((inventoryItem == null) || (bankItem == null))
            {
                return Root.falseString;
            }
            if (invCat.isClass(inventoryItem) || inventoryItem.bEquip
                || ((inventoryItem.bCoins == 0) && (bankItem.bCoins == 1) && (avatar.iBankCount >= avatar.objData.iBankSlots))
                || (invCat.isMisc(bankItem) && !invCat.isMisc(inventoryItem) && invCat.isFullFor(avatar.items, bankItem, avatar.objData.iBagSlots))
                || (invCat.isBag(bankItem) && !invCat.isBag(inventoryItem) && (invCat.countBag(avatar.items) >= avatar.objData.iBagSlots)))
            {
                return Root.falseString;
            }
            return Root.trueString;
        }

        // This function returns the bank item with the given name, or null.
        public static function getItem(itemName:String):Object
        {
            var key:String = Root.nameKey(itemName);
            var item:Object;
            var bankItems:* = (game.world.bankinfo == null) ? null : game.world.bankinfo.items;
            if ((bankItems != null) && (bankItems.length > 0))
            {
                for each (item in bankItems)
                {
                    if (Root.nameKey(item.sName) == key)
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        // This function opens or closes the bank.
        public static function toggleBank():void
        {
            game.world.toggleBank();
        }

        // This function asks the game for the bank's contents.
        public static function loadBank():void
        {
            game.requestAPI("bank", {"layout":{"cat":"all"}}, onBankComplete, game.onBankError, true);
        }

        // This function hands the bank response to the game and marks the bank as loaded.
        public static function onBankComplete(e:Event):void
        {
            game.onBankComplete(e);
            loaded = true;
        }

        // This function asks the server for the bank's items in every category.
        public static function loadBankItems():void
        {
            game.sfc.sendXtMessage("zm", "loadBank", ["Sword", "Axe", "Dagger", "Gun", "Bow", "Mace", "Polearm", "Staff", "Wand", "Class", "Armor", "Helm", "Cape", "Pet", "Amulet", "Necklace", "Note", "Resource", "Item", "Quest Item", "ServerUse", "House", "Wall Item", "Floor Item", "Enhancement"], "str", game.world.curRoom);
        }

        // This function returns whether the bank window is open.
        public static function isBankOpen():String
        {
            return (game.ui.mcPopup.currentLabel != "Bank") ? Root.falseString : Root.trueString;
        }

        // This function returns whether the bank items have loaded.
        public static function isBankLoaded():String
        {
            return loaded ? Root.trueString : Root.falseString;
        }

        // #endregion
    }
}
