using Grimoire.Game;
using Grimoire.Tools;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Quest
{
    /// <summary>
    /// Turns a quest in several times with one request, as the quest window's turn-in stepper does. Never more than
    /// world.maximumQuestTurnIns (your items, capped at 250); daily, weekly, monthly and one-time quests are turned in once.
    /// </summary>
    public class CmdCompleteQuestMany : IBotCommand
    {
        #region Properties

        public string QuestID
        {
            get;
            set;
        }

        /// <summary>A number, or "max".</summary>
        public string Count
        {
            get;
            set;
        }

        /// <summary>The reward to pick, for quests that offer a choice; empty otherwise.</summary>
        public string ItemID
        {
            get;
            set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// world.maximumQuestTurnIns returns -1 for a quest with no turn-in items (turned in once) and 0, with the game's
        /// "Cannot turn in equipped item(s)!" notice, when a needed item is worn.
        /// </summary>
        public async Task Execute(IBotEngine instance)
        {
            int id = int.Parse(instance.Value(QuestID));
            if (Player.Quests.LoadedQuests.Find(q => q.Id == id) == null)
            {
                Player.Quests.GetQuest(id);
                await instance.WaitUntil(() => Player.Quests.LoadedQuests.Find(q => q.Id == id) != null, null, 6, 500);
            }
            Game.Data.Quest quest = Player.Quests.LoadedQuests.Find(q => q.Id == id);
            if (quest == null || !Player.Quests.CanComplete(id))
            {
                BotUtilities.LogBot($"Complete quest several times: quest {id} can't be turned in, so nothing was sent.");
                return;
            }
            string countText = instance.Value(Count ?? "1").Trim();
            bool max = countText.Equals("max", StringComparison.OrdinalIgnoreCase);
            int wanted = max ? int.MaxValue : int.Parse(countText, CultureInfo.InvariantCulture);
            int allowed = int.Parse(Flash.CallGameFunction("world.maximumQuestTurnIns", id).Trim(), CultureInfo.InvariantCulture);
            if (allowed == 0)
            {
                BotUtilities.LogBot($"Complete quest several times: your items cover no turn-in of quest {id}, so nothing was sent.");
                return;
            }
            int count = Math.Max(1, Math.Min(wanted, allowed < 0 ? 1 : allowed));
            if (!string.IsNullOrEmpty(quest.Field) || quest.IsNotRepeatable)
            {
                count = 1;
            }
            if (!max && count < wanted)
            {
                BotUtilities.LogBot($"Complete quest several times: quest {id} is turned in {(count == 1 ? "once" : count + " times")}, not {wanted} times, the most it allows.");
            }
            BotData.BotState = BotData.State.Quest;
            await instance.WaitUntil(() => World.IsActionAvailable(LockActions.TryQuestComplete), null, 10, 500);
            if (instance.Configuration.ExitCombatBeforeQuest)
            {
                await BotUtilities.MoveOutOfCombat();
            }
            string itemId = string.IsNullOrEmpty(ItemID) ? null : instance.Value(ItemID);
            int reward = int.TryParse(itemId, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) && parsed > 0 ? parsed : -1;
            Flash.CallGameFunction("world.tryQuestComplete", id, reward, false, count);
            await instance.WaitUntil(() => !Player.Quests.IsInProgress(id), null, 6, 500);
        }

        public override string ToString()
        {
            return $"Complete quest x{Item.CmdMultiBuy.CountText(Count)}: {((!string.IsNullOrEmpty(ItemID) && ItemID != "0") ? $"{QuestID}, {ItemID}" : QuestID)}";
        }

        #endregion
    }
}
