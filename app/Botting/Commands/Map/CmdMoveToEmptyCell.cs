using Grimoire.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Map
{
    /// <summary>
    /// Jumps to a cell with no monsters, for resting or turning in safely. Cutscene, private and non-playable cells are
    /// left out the way Skua's JumpWait does; the first cell left is joined on its Left pad.
    /// </summary>
    public class CmdMoveToEmptyCell : IBotCommand
    {
        #region Fields

        private static readonly Regex SkippedCells = new Regex(
            @"(^cut\w*$)|(^\w*cut$)|(^r\d+$)|^(bs\d+|ar\d+|ms\d+|apo\d+|guild)$|^(wait|blank|out|innitroom|video|leave|moveframe|quest|game|fall|move|movie)$|^frame\d+$|^e\d+$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        #endregion

        #region Methods

        public async Task Execute(IBotEngine instance)
        {
            HashSet<string> busy = new HashSet<string>(World.Monsters.Select(m => m.Cell).Where(c => c != null), StringComparer.OrdinalIgnoreCase);
            string current = Player.Cell;
            if (!busy.Contains(current))
            {
                BotUtilities.LogBot($"Move to an empty cell: {current} has no monsters already.");
                return;
            }
            string cell = (World.Cells ?? new string[0]).FirstOrDefault(c => !string.IsNullOrEmpty(c) && !busy.Contains(c) && !SkippedCells.IsMatch(c));
            if (cell == null)
            {
                BotUtilities.LogBot("Move to an empty cell: every cell in this map has monsters.");
                return;
            }
            Player.MoveToCell(cell, "Left");
            await instance.WaitUntil(() => string.Equals(Player.Cell, cell, StringComparison.OrdinalIgnoreCase), null, 10, 500);
        }

        public override string ToString()
        {
            return "Move to an empty cell";
        }

        #endregion
    }
}
