using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Item
{
    /// <summary>
    /// No longer does anything. It stays so saved bots that contain it still load and run.
    /// </summary>
    public class CmdEquipSet : IBotCommand
    {
        #region Properties

        public string ItemName
        {
            get;
            set;
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            return Task.CompletedTask;
        }

        public override string ToString()
        {
            return "Equip Set: " + ItemName;
        }

        #endregion
    }
}
