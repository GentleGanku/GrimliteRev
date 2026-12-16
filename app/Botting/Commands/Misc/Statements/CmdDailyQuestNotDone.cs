using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when a daily, weekly or monthly quest can still be done this period.</summary>
    public class CmdDailyQuestNotDone : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdDailyQuestNotDone()
        {
            Tag = "Quest";
            Text = "Daily quest is not done";
        }

        #endregion

        #region Methods

        public async Task Execute(IBotEngine instance)
        {
            if (await CmdDailyQuestDone.IsDone(instance, instance.Value(Value1)))
            {
                instance.Index++;
            }
        }

        public override string ToString()
        {
            return "Daily quest is not done: " + Value1;
        }

        #endregion
    }
}
