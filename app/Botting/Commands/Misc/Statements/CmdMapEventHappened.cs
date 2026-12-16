using Grimoire.Networking.Handlers;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when an event packet with the text arrived in the last seconds (for example "zoneSet":"A").</summary>
    public class CmdMapEventHappened : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdMapEventHappened()
        {
            Tag = "Map";
            Text = "Map event happened";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!HandlerMapEvents.Happened(instance.Value(Value1), int.Parse(instance.Value(Value2))))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"Map event happened in the last {Value2} s: {Value1}";
        }

        #endregion
    }
}
