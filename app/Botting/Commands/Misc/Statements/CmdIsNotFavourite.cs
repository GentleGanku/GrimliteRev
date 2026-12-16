using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when the item isn't starred, or isn't in the inventory or bank.</summary>
    public class CmdIsNotFavourite : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdIsNotFavourite()
        {
            Tag = "Item";
            Text = "Is not a favourite";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (CmdIsFavourite.IsFavourite(instance.Value(Value1)))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return "Is not a favourite: " + Value1;
        }

        #endregion
    }
}
