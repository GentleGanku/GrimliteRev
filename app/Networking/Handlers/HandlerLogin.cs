using Grimoire.Botting;
using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Tools;
using Grimoire.UI;
using Grimoire.Utils;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Grimoire.Networking.Handlers
{
    public class HandlerLogin : IXtMessageHandler
    {
        #region Fields

        private static CancellationTokenSource _cts = new CancellationTokenSource();

        #endregion

        #region Properties

        public string[] HandledCommands
        {
            get;
        } = new string[3]
        {
            "loginResponse",
            "bankToInv",
            "bankFromInv"
        };

        #endregion

        #region Methods

        public async void Handle(XtMessage message)
        {
            try
            {
                if (message.Command == "loginResponse")
                {
                    string serverName = World.ServerName();
                    PingMonitor.SetServer(serverName);
                    LogForm.Instance.AppendDebug($"[{DateTime.Now:hh:mm:ss}] Logged in to {serverName} server.\r\n");
                    await BotManager.Instance.ActiveBotEngine.WaitUntil(() => AutoRelogin.GameLabel, () => !_cts.IsCancellationRequested, 10, 1000);
                    Player.Quests.LoadedQuests.Clear();
                    await BotManager.Instance.ActiveBotEngine.WaitUntil(() => !World.uiLock, () => !_cts.IsCancellationRequested, 120, 500);
                    Root.Instance.ApplyFpsLimiterIfOn();
                    Player.Bank.Load();
                    ChatCommand.ShowHelpHint();
                    InstallSettings();
                    Player.EnableChat();
                    OptionsManager.ApplyOnLogin();
                    BotUtilities.ShouldUseSkill = true;
                    await BotManager.Instance.ActiveBotEngine.WaitUntil(() => Player.Bank.IsBankLoaded, () => !_cts.IsCancellationRequested, 20, 500);
                }
                Player.Bank.SavedItems = Flash.Call<List<InventoryItem>>("GetBankItems", new string[0]);
            }
            catch (Exception ex)
            {
                ErrorReporter.Log("running HandlerLogin.Handle", ex);
            }
        }

        public void InstallSettings()
        {
            Flash.Call("ModifyBtnSend", new string[0]);
            if (Travel.Instance.chkCustomChatTrigger.Checked)
            {
                Flash.Call("LoadTravelTriggers", FastTravelList.Read());
            }
        }

        #endregion
    }
}