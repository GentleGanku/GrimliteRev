using Grimoire.Utils;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Item
{
    /// <summary>
    /// Merges a quantity of a merge-shop item in one purchase (<c>max</c> for as many as your materials cover). The same
    /// bridge call as Multi-buy: the game counts each material and the bag slots the used-up materials free.
    /// </summary>
    public class CmdMultiMerge : IBotCommand
    {
        #region Fields

        private string _itemName;

        #endregion

        #region Properties

        public string ShopId
        {
            get;
            set;
        }

        /// <summary>The item's name, or its IDs as "ItemID,ShopItemID".</summary>
        public string ItemName
        {
            get
            {
                return _itemName;
            }
            set
            {
                _itemName = value.UnifyQuotes();
            }
        }

        /// <summary>A number, or "max".</summary>
        public string Quantity
        {
            get;
            set;
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            return CmdMultiBuy.Run(instance, ShopId, ItemName, Quantity, "Multi-merge");
        }

        public override string ToString()
        {
            return $"Multi-merge: {ItemName} x{CmdMultiBuy.CountText(Quantity)} (shop {ShopId})";
        }

        #endregion
    }
}
