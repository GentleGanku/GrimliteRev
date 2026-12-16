using Grimoire.Networking.Handlers;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when no event packet with the text arrived in the last seconds.</summary>
    public class CmdMapEventNotHappened : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdMapEventNotHappened()
        {
            Tag = "Map";
            Text = "Map event did not happen";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (HandlerMapEvents.Happened(instance.Value(Value1), int.Parse(instance.Value(Value2))))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"Map event did not happen in the last {Value2} s: {Value1}";
        }

        #endregion
    }
}
