using Grimoire.Botting.Commands.Misc.Statements;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc
{
    /// <summary>
    /// Waits for the condition right after it to be true, checking every 500 ms, then goes on to the command it guards.
    /// On timeout both are skipped, as if the condition were false. A condition says "false" by adding 1 to Index.
    /// </summary>
    public class CmdWaitUntil : IBotCommand
    {
        #region Properties

        /// <summary>Seconds to wait; 0 waits with no limit.</summary>
        public string Timeout
        {
            get;
            set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Runs the condition with Index on it and puts Index back after each false check. True leaves Index on the
        /// condition, so the bot's next step lands on the guarded command; a timeout leaves it one past the condition.
        /// </summary>
        public async Task Execute(IBotEngine instance)
        {
            int condition = instance.Index + 1;
            List<IBotCommand> commands = instance.Configuration.Commands;
            if (condition >= commands.Count || !(commands[condition] is StatementCommand) || SetsValue(commands[condition]))
            {
                BotUtilities.LogBot("Wait until: the next command isn't a condition, so there's nothing to wait for.");
                return;
            }
            double limit = double.Parse(instance.Value(Timeout ?? "0"), CultureInfo.InvariantCulture);
            IBotCommand check = commands[condition];
            Stopwatch waited = Stopwatch.StartNew();
            while (instance.IsRunning)
            {
                instance.Index = condition;
                await check.Execute(instance);
                if (instance.Index == condition)
                {
                    return;
                }
                if (limit > 0 && waited.Elapsed.TotalSeconds >= limit)
                {
                    BotUtilities.LogBot($"Wait until: the condition wasn't true within {Timeout} s, so it and the next command are skipped.");
                    return;
                }
                await Task.Delay(500);
            }
        }

        public override string ToString()
        {
            return Timeout == "0" ? "Wait until: no time limit" : $"Wait until: {Timeout} s";
        }

        private static bool SetsValue(IBotCommand command)
        {
            return command is CmdSetVar || command is CmdUpdateVar || command is CmdGetClassWithVar;
        }

        #endregion
    }
}
