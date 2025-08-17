using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.BuyProducts;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.UseCase.BuyProductsReport
{
    /// <summary>
    /// Строка таблицы ведомости покупных изделий ГОСТ 2.106-96
    /// </summary>
    public class RowFormBuyProductsReport
    {
        public RowFormBuyProductsReport(CellCad наименование, CellCad кодОкп, CellCad обозначениеНаПоставку,
            CellCad кудаВходит, CellCad колвоНаИзделие, CellCad колвоВКомплекты, CellCad колвоВсего)
        {
            Наименование = наименование;
            КодОкп = кодОкп;
            ОбозначениеНаПоставку = обозначениеНаПоставку;
            КудаВходит = кудаВходит;
            КолвоНаИзделие = колвоНаИзделие;
            КолвоВКомплекты = колвоВКомплекты;
            КолвоВсего = колвоВсего;
        }

        public RowFormBuyProductsReport(CellCad ОбщееКолво)
             : this(CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, ОбщееКолво)
        {        
        }
        public RowFormBuyProductsReport()
           : this(CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty)
        {
        }

        public override string ToString()
        {
            return $"|{Наименование}|{КодОкп}|{ОбозначениеНаПоставку}|{КудаВходит}|{КолвоНаИзделие}|{КолвоВКомплекты}|{КолвоВсего}|";
        }

        public RowFormBuyProductsReport[] CreateRecord(BuyProductsDocument document)
        {
            var textFormatter = new TextFormatter(GetSpecTableFont());
            List<RowFormBuyProductsReport> rows = new List<RowFormBuyProductsReport>();
            var nameLines = textFormatter.Wrap(document.Наименование).ToList();
            var entrances = document.Source.Hierarchy.Where(t => t.Parent != null).OrderBy(t => t.Parent.Denotation).ToList();
            List<int> countLines = new List<int>
                {
                    entrances != null ? entrances.Where(t=> t.Parent != null && !string.IsNullOrWhiteSpace(t.Parent.Denotation)).OrderBy(t => t.Parent.Denotation).Count() : 0,
                    nameLines != null ? nameLines.Where(t=>!string.IsNullOrWhiteSpace(t)).Count() : 0
                };
            var sumCountEntrances = 0.0;
            for (int i = 0; i < countLines.Max(); i++)
            {
                var nameCell = rows.Count < nameLines.Count ? new CellCad(nameLines[rows.Count]) : CellCad.Empty;
                var codeOkpCell = i == 0 ? new CellCad(document.Source.CodeRcp) : CellCad.Empty;
                var denotationCell = i == 0 ? new CellCad(document.ОбозначениеНаПоставку) : CellCad.Empty;
                var currentEntrance = rows.Count < entrances.Count ? entrances[rows.Count] : null;
                var entrancesCell = CellCad.Empty;
                var entrancesCountOnDeviceCell = CellCad.Empty;
                var entrancesCountOnKomplektCell = CellCad.Empty;
                var summaryCount = 0.0;
                if (currentEntrance != null)
                {
                    if (currentEntrance.Parent != null)
                    {
                        entrancesCell = new CellCad(currentEntrance.Parent.Denotation);
                        entrancesCountOnDeviceCell = currentEntrance.Parent.CountOnDevice != 0 ? new CellCad((currentEntrance.Parent.CountOnDevice * currentEntrance.Count).ToString(), CellCad.AlignFormat.Center) : CellCad.Empty;
                        entrancesCountOnKomplektCell = currentEntrance.Parent.CountOnKomplekt != 0 ? new CellCad((currentEntrance.Parent.CountOnKomplekt * currentEntrance.Count).ToString(), CellCad.AlignFormat.Center) : CellCad.Empty;
                        summaryCount = currentEntrance.Count * (currentEntrance.Parent.CountOnDevice + currentEntrance.Parent.CountOnKomplekt);
                    }
                    else
                    {
                        entrancesCell = new CellCad(currentEntrance.RootDenotation);
                        entrancesCountOnDeviceCell = new CellCad(currentEntrance.Count.ToString(), CellCad.AlignFormat.Center);
                        summaryCount = currentEntrance.Count;
                    }
                }

                var entrancesSummaryCountCell = summaryCount != 0 ? i == entrances.Count - 1 && entrances.Count > 1 ? new CellCad($" {summaryCount.ToString()} ", CellCad.UnderliningFormat.Underlined, CellCad.AlignFormat.Center) :
                   new CellCad(summaryCount.ToString(), CellCad.AlignFormat.Center) : CellCad.Empty;

                // Создание строки таблицы
                var row = new RowFormBuyProductsReport(nameCell, codeOkpCell, denotationCell, entrancesCell, entrancesCountOnDeviceCell, entrancesCountOnKomplektCell, entrancesSummaryCountCell);
                sumCountEntrances += summaryCount;
                rows.Add(row);
            }

            if (entrances.Count > 1)
            {
                var row = new RowFormBuyProductsReport(new CellCad(sumCountEntrances.ToString(), CellCad.AlignFormat.Center));
                rows.Add(row);
            }
            return rows.ToArray();
        }

        Font GetSpecTableFont()
        {
            return new Font("T-FLEX Type B", 2.5f, GraphicsUnit.Millimeter);
        }

        public CellCad Наименование { get; }
        public CellCad КодОкп { get; }
        public CellCad ОбозначениеНаПоставку { get; set; }
        public CellCad КудаВходит { get; }
        public CellCad КолвоНаИзделие { get; }
        public CellCad КолвоВКомплекты { get; }
        public CellCad КолвоВсего { get; }
    }
}
