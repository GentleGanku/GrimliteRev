namespace Grimoire.Botting.Commands.Misc.Statements
{
    /// <summary>
    /// Base of every statement. Up to three values; a value with <c>Choices</c> is picked from a drop-down in Bot
    /// Manager. The choices come from the statement list resource and aren't saved in .gbot files.
    /// </summary>
    public class StatementCommand
    {
        #region Properties

        public string Tag
        {
            get;
            set;
        }

        public string Text
        {
            get;
            set;
        }

        public string Value1
        {
            get;
            set;
        }

        public string Value2
        {
            get;
            set;
        }

        public string Value3
        {
            get;
            set;
        }

        public string Description1
        {
            get;
            set;
        }

        public string Description2
        {
            get;
            set;
        }

        public string Description3
        {
            get;
            set;
        }

        public string[] Choices1
        {
            get;
            set;
        }

        public string[] Choices2
        {
            get;
            set;
        }

        public string[] Choices3
        {
            get;
            set;
        }

        #endregion

        #region Methods

        public bool ShouldSerializeValue3() => Value3 != null;

        public bool ShouldSerializeDescription3() => Description3 != null;

        public bool ShouldSerializeChoices1() => false;

        public bool ShouldSerializeChoices2() => false;

        public bool ShouldSerializeChoices3() => false;

        #endregion
    }
}
