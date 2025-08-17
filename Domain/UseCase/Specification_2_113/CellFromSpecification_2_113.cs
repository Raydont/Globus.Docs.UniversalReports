namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    /**
      *  Ячейка формы спецификации
      */
    public class CellFromSpecification_2_113
    {
        /**
         *  Параметр подчеркивания
         */
        public enum UnderliningFormat
        {
            NotUnderlined,
            Underlined
        }

        /**
         *  Параметр выравнивания
         */
        public enum AlignFormat
        {
            Left,
            Center,
            Right
        }

        public CellFromSpecification_2_113(string text, UnderliningFormat underlining, AlignFormat align)
        {
            Text = text;
            Underlining = underlining;
            Align = align;
        }

        public CellFromSpecification_2_113(string text, AlignFormat align)
            : this(text, UnderliningFormat.NotUnderlined, align)
        {
        }

        public CellFromSpecification_2_113(string text)
            : this(text, UnderliningFormat.NotUnderlined, AlignFormat.Left)
        {
        }

        public override string ToString()
        {
            return Text;
        }

        public string Text;

        public UnderliningFormat Underlining;


        public AlignFormat Align;

        public static CellFromSpecification_2_113 Empty
        {
            get
            {
                return new CellFromSpecification_2_113("");
            }
        }
    }
}
