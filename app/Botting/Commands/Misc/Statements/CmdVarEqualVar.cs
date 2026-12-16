using System;
using System.Threading.Tasks;

namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>True when the two variables hold the same text, ignoring case.</summary>
    public class CmdVarEqualVar : StatementCommand, IBotCommand
    {
        #region Constructors

        public CmdVarEqualVar()
        {
            Tag = "Misc";
            Text = "Var is equal to Var";
        }

        #endregion

        #region Methods

        public Task Execute(IBotEngine instance)
        {
            if (!AreEqual(instance, Value1, Value2))
            {
                instance.Index++;
            }
            return Task.FromResult<object>(null);
        }

        public override string ToString()
        {
            return $"{Value1} is equal to: {Value2}";
        }

        /// <summary>Returns whether the two values are the same text, ignoring case; a variable that isn't set reads as empty.</summary>
        internal static bool AreEqual(IBotEngine instance, string first, string second)
        {
            return string.Equals(Read(instance, first), Read(instance, second), StringComparison.OrdinalIgnoreCase);
        }

        private static string Read(IBotEngine instance, string value)
        {
            if (value == null || !instance.IsVar(value))
            {
                return value ?? string.Empty;
            }
            return Configuration.Tempvariable.TryGetValue(instance.GetVar(value), out string text) ? text ?? string.Empty : string.Empty;
        }

        #endregion
    }
}
