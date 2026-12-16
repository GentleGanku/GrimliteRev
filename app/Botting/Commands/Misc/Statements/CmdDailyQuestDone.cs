using Grimoire.Game;
using Grimoire.Game.Data;
using Grimoire.Tools;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when a daily, weekly or monthly quest's period is used up.</summary>
    public class CmdDailyQuestDone : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdDailyQuestDone()
        {
            Tag = "Quest";
            Text = "Daily quest is done";
        }

        #endregion

        #region Methods

        public async Task Execute(IBotEngine instance)
        {
            if (!await IsDone(instance, instance.Value(Value1)))
            {
                instance.Index++;
            }
        }

        public override string ToString()
        {
            return "Daily quest is done: " + Value1;
        }

        /// <summary>
        /// Returns whether a daily, weekly or monthly quest's period is used up, as the quest window decides it
        /// (<c>world.getAchievement(sField, iIndex)</c> isn't 0). Loads the quest first; a quest without a reset period isn't done.
        /// </summary>
        internal static async Task<bool> IsDone(IBotEngine instance, string questId)
        {
            int id = int.Parse(questId);
            if (Player.Quests.LoadedQuests.Find(q => q.Id == id) == null)
            {
                Player.Quests.GetQuest(id);
                await instance.WaitUntil(() => Player.Quests.LoadedQuests.Find(q => q.Id == id) != null, null, 6, 500);
            }
            Game.Data.Quest quest = Player.Quests.LoadedQuests.Find(q => q.Id == id);
            if (quest == null)
            {
                BotUtilities.LogBot($"Quest {id} didn't load, so it counts as not done.");
                return false;
            }
            if (string.IsNullOrEmpty(quest.Field))
            {
                BotUtilities.LogBot($"Quest {id} isn't a daily, weekly or monthly quest, so it counts as not done.");
                return false;
            }
            return Flash.CallGameFunction("world.getAchievement", quest.Field, quest.FieldIndex)?.Trim() != "0";
        }

        #endregion
    }
}
