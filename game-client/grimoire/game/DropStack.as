package grimoire.game
{
    import flash.events.MouseEvent;
    import grimoire.Root;

    // Item drops, in the classic drop popups and in the Custom Drops UI.
    public class DropStack
    {
        // #region Fields

        private static var game:* = Root.Game;

        // #endregion

        // #region Methods

        // This function returns whether a drop with the given name is waiting.
        public static function hasDrop(itemName:String):String
        {
            var source:*;
            var i:int;
            var child:*;
            var children:int;
            var dItemName:String;
            var bool:String = Root.falseString;
            var key:String = Root.nameKey(itemName);
            if (game.litePreference.data.bCustomDrops)
            {
                source = customDropList();
                i = 0;
                while (i < source.numChildren)
                {
                    child = source.getChildAt(i);
                    if (child.itemObj)
                    {
                        dItemName = Root.nameKey(child.itemObj.sName);
                        if (dItemName == key)
                        {
                            bool = Root.trueString;
                            break;
                        }
                    }
                    i++;
                }
            }
            else
            {
                children = game.ui.dropStack.numChildren;
                while (i < children)
                {
                    child = game.ui.dropStack.getChildAt(i);
                    if (Root.nameKey(child.cnt.strName.text) == key)
                    {
                        bool = Root.trueString;
                        break;
                    }
                    i++;
                }
            }
            return bool;
        }

        // This function accepts the drop with the given item ID.
        public static function acceptDrop(itemID:int):void
        {
            game.sfc.sendXtMessage("zm", "getDrop", [itemID], "str", game.world.curRoom)
        }

        // This function returns whether the game allows accepting the drop with the given item ID.
        public static function canAcceptDrop(itemID:int):String
        {
            var invCat:* = Root.gameDomain.getDefinition("InvCat");
            var avatar:* = game.world.myAvatar;
            var item:Object = game.world.invTree[itemID];
            var allowed:Boolean;
            if (item == null)
            {
                return Root.trueString;
            }
            if (game.isHouseItem(item))
            {
                allowed = (avatar.houseitems.length < avatar.objData.iHouseSlots);
            }
            else
            {
                allowed = !invCat.isFullFor(avatar.items, item, avatar.objData.iBagSlots);
            }
            return allowed ? Root.trueString : Root.falseString;
        }

        // This function rejects every drop not named in the comma-separated whitelist (empty rejects all). Custom
        // Drops UI names must match exactly; popup names only have to contain one, since their text holds more.
        public static function rejectDrop(list:String):void
        {
            var keep:Array = [];
            var name:String;
            for each (name in Root.nameKey(list).split(","))
            {
                if (name != "")
                {
                    keep.push(name);
                }
            }
            rejectWhere(function(itemName:String, exact:Boolean):Boolean
            {
                var kept:String;
                for each (kept in keep)
                {
                    if (exact ? (itemName == kept) : (itemName.indexOf(kept) > -1))
                    {
                        return false;
                    }
                }
                return true;
            });
        }

        // This function rejects the drops with the given name, matched as in rejectDrop.
        public static function rejectDropByName(itemName:String):void
        {
            var wanted:String = Root.nameKey(itemName);
            rejectWhere(function(name:String, exact:Boolean):Boolean
            {
                return exact ? (name == wanted) : (name.indexOf(wanted) > -1);
            });
        }

        // This function returns the list holding the Custom Drops UI's items: the draggable window's menu, or the UI.
        private static function customDropList():*
        {
            return (game.cDropsUI.mcDraggable) ? game.cDropsUI.mcDraggable.menu : game.cDropsUI;
        }

        // This function clicks No on every drop reject(name, exact) picks. The buttons are collected first, since a
        // click removes its drop from the list being walked.
        private static function rejectWhere(reject:Function):void
        {
            var source:*;
            var child:*;
            var button:*;
            var i:int;
            var buttons:Array = [];
            if (game.litePreference.data.bCustomDrops)
            {
                source = customDropList();
                for (i = 0; i < source.numChildren; i++)
                {
                    child = source.getChildAt(i);
                    if (child.itemObj && reject(Root.nameKey(child.itemObj.sName), true))
                    {
                        buttons.push(child.btNo);
                    }
                }
            }
            else
            {
                source = game.ui.dropStack;
                for (i = 0; i < source.numChildren; i++)
                {
                    child = source.getChildAt(i);
                    if (reject(Root.nameKey(child.cnt.strName.text), false))
                    {
                        buttons.push(child.cnt.nbtn);
                    }
                }
            }
            for each (button in buttons)
            {
                button.dispatchEvent(new MouseEvent(MouseEvent.CLICK));
            }
        }

        // #endregion
    }
}
