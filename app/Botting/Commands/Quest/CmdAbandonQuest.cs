using Grimoire.Game;
using Grimoire.Tools;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Quest
{
    /// <summary>
    /// Drops an accepted quest. The game does this on its own side only (world.abandonQuest clears the quest's status)
    /// and sends no packet, so the server never hears of it.
    /// </summary>
    public class CmdAbandonQuest : IBotCommand
    {
        #region Properties

        public string QuestID
        {
            get;
            set;
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            int id = int.Parse(instance.Value(QuestID));
            if (!Player.Quests.IsInProgress(id))
            {
                BotUtilities.LogBot($"Abandon quest: quest {id} isn't in progress.");
            }
            else
            {
                Flash.CallGameFunction("world.abandonQuest", id);
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Abandon quest: " + QuestID;
        }

        #endregion
    }
}
