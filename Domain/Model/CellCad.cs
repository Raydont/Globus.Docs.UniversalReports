namespace Globus.Docs.UniversalReports.Domain.Model
{
    /**
      *  Ячейка формы спецификации
      */
    public class CellCad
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

        public CellCad(string text, UnderliningFormat underlining, AlignFormat align)
        {
            Text = text;
            Underlining = underlining;
            Align = align;
        }

        public CellCad(string text, AlignFormat align)
            : this(text, UnderliningFormat.NotUnderlined, align)
        {
        }

        public CellCad(string text)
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

        public static CellCad Empty
        {
            get
            {
                return new CellCad ("");
            }
        }
    }
}
