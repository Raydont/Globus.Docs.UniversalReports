using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Globus.Docs.UniversalReports.Data
{
    public static class BomSections
    {
        public const string Documentation = "Документация";
        public const string Assembly = "Сборочные единицы";
        public const string Details = "Детали";
        public const string StdProducts = "Стандартные изделия";
        public const string OtherProducts = "Прочие изделия";
        public const string Materials = "Материалы";
        public const string Komplekts = "Комплекты";
        public const string Complex = "Комплексы";
        public const string Components = "Компоненты";
        public const string ProgramItems = "Программные изделия";

        public static readonly List<string> Names = new List<string>
        {
            Documentation,
            Complex,
            Assembly,
            Details,
            StdProducts,
            OtherProducts,
            Materials,
            Komplekts,
            Components,
            ProgramItems
        };
    }
}
