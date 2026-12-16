package grimoire
{
    import flash.external.ExternalInterface;
    import grimoire.backgrounds.Background;
    import grimoire.game.Bank;
    import grimoire.game.DropStack;
    import grimoire.game.Inventory;
    import grimoire.game.Player;
    import grimoire.game.Quest;
    import grimoire.game.Shop;
    import grimoire.game.Skill;
    import grimoire.game.World;
    import grimoire.modifiers.Anonymous;
    import grimoire.modifiers.AntiAfk;
    import grimoire.modifiers.Chat;
    import grimoire.modifiers.Options;
    import grimoire.modifiers.PingIndicator;
    import grimoire.network.Network;
    import grimoire.network.Packets;

    // The table of ExternalInterface callbacks C# calls by name. The names are a contract with C# and plugins, so
    // they never change; each points to the function that implements it.
    public class Externalizer
    {
        // #region Methods

        // This function registers every callback once the game has loaded.
        public function init(root:Root):void
        {
            registerCore();
            registerNetwork();
            registerOptions();
            registerWorld();
            registerPlayer();
            registerQuests();
            registerShops();
            registerDrops();
            registerSkills();
            registerClient();
            registerBank();
            registerInventory();
            registerTest();
        }

        // This function adds one callback to ExternalInterface.
        public function addCallback(name:String, func:Function):void
        {
            ExternalInterface.addCallback(name, func);
        }

        // This function registers the callbacks for the game-object paths, packet injection, notices and login details.
        private function registerCore():void
        {
            this.addCallback("selectArrayObjects", Packets.selectArrayObjects);
            this.addCallback("callGameFunction", Packets.callGameFunction);
            this.addCallback("callGameFunction0", Packets.callGameFunction);
            this.addCallback("sendClientPacket", Packets.sendClientPacket);
            this.addCallback("setGameObject", Packets.setGameObject);
            this.addCallback("getGameObject", Packets.getGameObject);
            this.addCallback("getGameObjectS", Packets.getGameObjectS);
            this.addCallback("GameMessage", Root.gameMessage);
            this.addCallback("GamePopup", Root.gamePopup);
            this.addCallback("setTitle", Root.setTitle);
            this.addCallback("Username", Network.Username);
            this.addCallback("Password", Network.Password);
            this.addCallback("SetFPS", Root.setFPS);
            this.addCallback("isNull", Packets.isNull);
        }

        // This function registers the callbacks for login, servers and the connection.
        private function registerNetwork():void
        {
            this.addCallback("IsTemporarilyKicked", Network.isTemporarilyKicked);
            this.addCallback("AreServersLoaded", Network.areServersLoaded);
            this.addCallback("OnLoginExecute", Network.onLoginExecute);
            this.addCallback("ResetServers", Network.resetServers);
            this.addCallback("GetServerName", Network.serverName);
            this.addCallback("GetServerTime", Network.serverTime);
            this.addCallback("ShowServers", Network.showServers);
            this.addCallback("RealAddress", Network.realAddress);
            this.addCallback("RealPort", Network.realPort);
            this.addCallback("ServerIP", Network.serverIP);
            this.addCallback("Connect", Network.connect);
            this.addCallback("Logout", Network.logout);
            this.addCallback("Login", Network.login);
        }

        // This function registers the callbacks for the client options (Options).
        private function registerOptions():void
        {
            this.addCallback("SetInfiniteRange", Options.toggleInfiniteRange);
            this.addCallback("advancedOpt", Options.toggleAdvancedOpt);
            this.addCallback("DisableDeathAd", Options.disableDeathAd);
            this.addCallback("SetSkipCutscenes", Options.skipCutscenes);
            this.addCallback("SetEnemyMagnet", Options.setEnemyMagnet);
            this.addCallback("SetLagKiller", Options.toggleLagKiller);
            this.addCallback("dropUIOpt", Options.toggleDropUIOpt);
            this.addCallback("IsDropMenuOpen", Options.isDropMenuOpen);
            this.addCallback("DestroyPlayers", Options.hidePlayers);
            this.addCallback("SetWalkSpeed", Options.setWalkSpeed);
            this.addCallback("EnableChat", Options.enableChat);
        }

        // This function registers the callbacks for the map, its cells, monsters and players.
        private function registerWorld():void
        {
            this.addCallback("GetVisibleMonstersInCell", World.getVisibleMonstersInCell);
            this.addCallback("IsMonsterAvailable", World.isMonsterAvailable);
            this.addCallback("CheckPlayerInCombat", World.isPlayerInCombat);
            this.addCallback("GetMonstersInCell", World.getMonstersInCell);
            this.addCallback("IsActionAvailable", World.isActionAvailable);
            this.addCallback("CheckPlayerClass", World.isPlayerWithClass);
            this.addCallback("reloadCurrentMap", World.reloadCurrentMap);
            this.addCallback("MapLoadComplete", World.mapLoadComplete);
            this.addCallback("ChangeAreaName", World.changeAreaName);
            this.addCallback("MonsterHealth", World.monsterHealth);
            this.addCallback("SetSpawnPoint", World.setSpawnPoint);
            this.addCallback("MonstersInMap", World.monstersInMap);
            this.addCallback("GetSkillName", World.getSkillName);
            this.addCallback("PlayersInMap", World.playersInMap);
            this.addCallback("AvatarsInMap", World.avatarsInMap);
            this.addCallback("GetItemTree", World.getItemTree);
            this.addCallback("GetMapCells", World.getMapCells);
            this.addCallback("GetMapItems", World.getMapItems);
            this.addCallback("GetCellInfo", World.getCellInfo);
            this.addCallback("RoomNumber", World.roomNumber);
            this.addCallback("GetAllPads", World.scanMap);
            this.addCallback("GetCells", World.getCells);
            this.addCallback("GetPads", World.getPads);
            this.addCallback("LoadMap", World.loadMap);
            this.addCallback("Players", World.players);
            this.addCallback("RoomId", World.roomID);
            this.addCallback("IsBusy", World.isBusy);
        }

        // This function registers the callbacks for the player's state, gear and actions.
        private function registerPlayer():void
        {
            this.addCallback("ChangeAccessLevel", Player.changeAccessLevel);
            this.addCallback("CancelAutoAttack", Player.cancelAutoAttack);
            this.addCallback("UnequipPotion", Player.unequipUseableItem);
            this.addCallback("HasLoadedAvatar", Player.isAvatarLoaded);
            this.addCallback("HasActiveBoost", Player.hasActiveBoost);
            this.addCallback("EquipPotion", Player.equipUseableItem);
            this.addCallback("AttackMonster", Player.attackMonster);
            this.addCallback("HasTargetByID", Player.hasTargetByID);
            this.addCallback("ChangeClassName", Player.changeClass);
            this.addCallback("CancelTarget", Player.cancelTarget);
            this.addCallback("WalkToPoint", Player.walkToPoint);
            this.addCallback("ChangeGuild", Player.changeGuild);
            this.addCallback("afkPostpone", Player.afkPostpone);
            this.addCallback("MuteToggle", Player.muteToggle);
            this.addCallback("GetMapItem", Player.getMapItem);
            this.addCallback("PlayerData", Player.playerData);
            this.addCallback("IsLoggedIn", Player.isLoggedIn);
            this.addCallback("ChangeName", Player.changeName);
            this.addCallback("GetFactions", Player.factions);
            this.addCallback("HealthMax", Player.maxHealth);
            this.addCallback("HasTarget", Player.hasTarget);
            this.addCallback("cancelAfk", Player.cancelAfk);
            this.addCallback("Unequip", Player.unequipItem);
            this.addCallback("IsMember", Player.isMember);
            this.addCallback("GetEquip", Player.getEquip);
            this.addCallback("Position", Player.position);
            this.addCallback("SetEquip", Player.setEquip);
            this.addCallback("UseBoost", Player.useBoost);
            this.addCallback("ManaMax", Player.maxMana);
            this.addCallback("Class", Player.className);
            this.addCallback("Equip", Player.equipItem);
            this.addCallback("Health", Player.health);
            this.addCallback("UserID", Player.userID);
            this.addCallback("Gender", Player.gender);
            this.addCallback("CharID", Player.charID);
            this.addCallback("IsAfk", Player.isAFK);
            this.addCallback("State", Player.state);
            this.addCallback("Level", Player.level);
            this.addCallback("Gold", Player.gold);
            this.addCallback("GoTo", Player.goTo);
            this.addCallback("Rest", Player.rest);
            this.addCallback("Mana", Player.mana);
            this.addCallback("Jump", Player.jump);
            this.addCallback("Join", Player.join);
            this.addCallback("Cell", Player.cell);
            this.addCallback("Map", Player.map);
            this.addCallback("Pad", Player.pad);
        }

        // This function registers the callbacks for quests.
        private function registerQuests():void
        {
            this.addCallback("LoadQuests", Quest.loadMultipleQuests);
            this.addCallback("IsInProgress", Quest.isInProgress);
            this.addCallback("GetQuestTree", Quest.getQuestTree);
            this.addCallback("IsAvailable", Quest.isAvailable);
            this.addCallback("CanComplete", Quest.canComplete);
            this.addCallback("Complete", Quest.completeQuest);
            this.addCallback("GetQuests", Quest.getQuests);
            this.addCallback("LoadQuest", Quest.loadQuest);
            this.addCallback("Accept", Quest.acceptQuest);
        }

        // This function registers the callbacks for shops.
        private function registerShops():void
        {
            this.addCallback("LoadArmorCustomizer", Shop.loadArmorCustomizer);
            this.addCallback("ResetShopInfo", Shop.resetShopInfo);
            this.addCallback("IsShopLoaded", Shop.isShopLoaded);
            this.addCallback("LoadHairShop", Shop.loadHairShop);
            this.addCallback("BuyItemById", Shop.buyItemByID);
            this.addCallback("SellItem", Shop.sellItem);
            this.addCallback("GetShops", Shop.getShops);
            this.addCallback("BuyItem", Shop.buyItem);
            this.addCallback("CanBuyItem", Shop.canBuyItem);
            this.addCallback("CanBuyItemById", Shop.canBuyItemByID);
            this.addCallback("LoadShop", Shop.load);
            this.addCallback("BuyItemQuantity", Shop.buyItemQuantity);
        }

        // This function registers the callbacks for drops.
        private function registerDrops():void
        {
            this.addCallback("AcceptDrop", DropStack.acceptDrop);
            this.addCallback("CanAcceptDrop", DropStack.canAcceptDrop);
            this.addCallback("RejectDrop", DropStack.rejectDrop);
            this.addCallback("RejectDropByName", DropStack.rejectDropByName);
            this.addCallback("HasDrop", DropStack.hasDrop);
        }

        // This function registers the callbacks for skills and auras.
        private function registerSkills():void
        {
            this.addCallback("CheckSkillAvailability", Skill.isSkillAvailable);
            this.addCallback("AllSkillsAvailable", Skill.allSkillsAvailable);
            this.addCallback("SkillAvailable", Skill.isSkillReady);
            this.addCallback("UseSkill", Skill.skillAction);
            this.addCallback("getRange", Skill.getRange);
            this.addCallback("isAuraWithStrValActive", Skill.isAuraWithStrValActive);
            this.addCallback("auraComparison", Skill.auraComparison);
            this.addCallback("isAuraActive", Skill.isAuraActive);
        }

        // This function registers the callbacks for the screen checks, Custom Travel, backgrounds and the modifiers C# switches.
        private function registerClient():void
        {
            this.addCallback("LoadTravelTriggers", Chat.loadTravelTriggers);
            this.addCallback("StartLatencyTimer", Network.startLatencyTimer);
            this.addCallback("IsClientLoading", Network.isClientLoading);
            this.addCallback("DisplayCharPage", World.displayCharPage);
            this.addCallback("InConnStage", Network.inConnStage);
            this.addCallback("ServerLabel", Network.serverLabel);
            this.addCallback("LoginLabel", Network.loginLabel);
            this.addCallback("GameLabel", Network.gameLabel);
            this.addCallback("InGame", Network.inGame);
            this.addCallback("shiftBackgrounds", Background.shiftBackgrounds);
            this.addCallback("setBackgroundIndex", Background.setBackgroundIndex);
            this.addCallback("setAnonymousMode", Anonymous.setMode);
            this.addCallback("setAntiAfk", AntiAfk.setEnabled);
            this.addCallback("refreshServerPings", PingIndicator.refresh);
            this.addCallback("hideChatLines", Chat.hide);
            this.addCallback("stopHidingChatLines", Chat.stop);
        }

        // This function registers the callbacks for the bank.
        private function registerBank():void
        {
            this.addCallback("UsedBankSlots", Bank.usedBankSlots);
            this.addCallback("LoadBankItems", Bank.loadBankItems);
            this.addCallback("IsBankLoaded", Bank.isBankLoaded);
            this.addCallback("HasBankOpen", Bank.isBankOpen);
            this.addCallback("GetBankItems", Bank.bankItems);
            this.addCallback("BankSlots", Bank.bankSlots);
            this.addCallback("ShowBank", Bank.toggleBank);
            this.addCallback("BankSwap", Bank.bankSwap);
            this.addCallback("LoadBank", Bank.loadBank);
            this.addCallback("Transfer", Bank.transfer);
            this.addCallback("CanTransfer", Bank.canTransfer);
            this.addCallback("CanBankSwap", Bank.canBankSwap);
        }

        // This function registers the callbacks for the inventory, temporary inventory and house items.
        private function registerInventory():void
        {
            this.addCallback("UsedInventorySlots", Inventory.usedInventorySlots);
            this.addCallback("GetInventoryItems", Inventory.inventoryItems);
            this.addCallback("InventorySlots", Inventory.inventorySlots);
            this.addCallback("UsedMiscSlots", Inventory.usedMiscSlots);
            this.addCallback("ItemIsInTemp", Inventory.isItemInTemp);
            this.addCallback("GetTempItems", Inventory.tempItems);
            this.addCallback("GetHouseItems", Inventory.houseItems);
            this.addCallback("HouseSlots", Inventory.houseSlots);
            this.addCallback("IsFavourite", Inventory.isFavourite);
        }

        // This function registers the callbacks for test callbacks.
        private function registerTest():void
        {
            this.addCallback("GetCellPlayers", World.GetCellPlayers);
        }

        // #endregion
    }
}
