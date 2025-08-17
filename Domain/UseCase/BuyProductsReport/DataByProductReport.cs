using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.BuyProducts;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System.Collections.Generic;
using System.Linq;

namespace Globus.Docs.UniversalReports.Domain.UseCase.BuyProductsReport
{
    public class DataBuyProductReport
    {
        // Строки таблицы
        public List<RowFormBuyProductsReport> Rows = new List<RowFormBuyProductsReport>();

        readonly int firstPageRows = 23;
        readonly int otherPageRows = 28;

        public DataBuyProductReport(List<BuyProductsDocument> buyProductReport, IndicationForm indicationForm)
        {
            var buyProductReportByGroups = buyProductReport//SumDublicates(buyProductReport)
                .Where(t => t.Source.Type == TypeObjects.OtherProducts)
                .GroupBy(t => t.НаименованиеГруппы).ToDictionary(t => t.Key, t => t.ToList());

            var buyProductReportByGroupsWithDifSection = new Dictionary<string, List<BuyProductsDocument>>();
            var diffSection = new List<BuyProductsDocument>();

            foreach (var buyProductsGroup in buyProductReportByGroups)
            {
                if (buyProductsGroup.Value.Count == 1)
                {
                    diffSection.AddRange(buyProductsGroup.Value);
                }
                else
                {
                    buyProductReportByGroupsWithDifSection.Add(buyProductsGroup.Key, buyProductsGroup.Value);
                }
            }
            buyProductReportByGroupsWithDifSection.Add("Элементы разные", diffSection);

            var contentByRow = new Dictionary<string, int>();

            foreach (var buyProductGroup in buyProductReportByGroupsWithDifSection.OrderBy(t => t.Key))
            {
                AddHeader(buyProductGroup.Key, true);
                contentByRow.Add(buyProductGroup.Key, Rows.Count - 1);
            }

            foreach (var buyProductGroup in buyProductReportByGroupsWithDifSection.OrderBy(t => t.Key))
            {
                CreateHeaderWithEmptyRows(buyProductGroup.Key);
                var beginNumberPage = GetNumberPage();
                foreach (var buyProductDocument in buyProductGroup.Value.OrderBy(t => t.Наименование))
                {
                    indicationForm.WriteToLog("Добавление " + buyProductDocument.Наименование);
                    CreateDataRows(buyProductDocument);
                }
                SetNumberPages(contentByRow, buyProductGroup.Key, beginNumberPage, GetNumberPage());
            }
        }
        private void CreateDataRows(BuyProductsDocument document)
        {
            //Создаем строки с данными
            var rowForSpec = new RowFormBuyProductsReport();
            var dataRows = rowForSpec.CreateRecord(document);

            // Не допускаем разнесение одной записи на несколько страниц
            var residual = CurrentPageAvialableRows - (dataRows.Count() % otherPageRows);

            if (residual > -2 && residual <= 0 || dataRows.Count(t => !string.IsNullOrEmpty(t.Наименование.Text)) <= 0)
            {
                NewPage();
            }
            Rows.AddRange(dataRows);
        }

        private void SetNumberPages(Dictionary<string, int> contentByPage, string content, int beginPage, int endPage)
        {
            Rows[contentByPage[content]].ОбозначениеНаПоставку = beginPage == endPage ? new CellCad($"Лист {beginPage}") : new CellCad($"Листы {beginPage}-{endPage}");
        }

        public void Add(RowFormBuyProductsReport row)
        {
            Rows.Add(row);
        }
        public void AddEmptyRow()
        {
            Add(new RowFormBuyProductsReport());
        }

        private void NewPage()
        {
            while (!AtTopOfPage())
            {
                AddEmptyRow();
            }
        }

        private int GetNumberPage()
        {
            return (Rows.Count < firstPageRows) ? 2 : ((Rows.Count - firstPageRows) / otherPageRows + 3);
        }

        public bool AtTopOfPage()
        {
            return (Rows.Count < firstPageRows) ? (Rows.Count == 0) : ((Rows.Count - firstPageRows) % otherPageRows == otherPageRows - 1);
        }

        public int CurrentPageAvialableRows
        {
            get
            {
                return (Rows.Count < firstPageRows) ? (firstPageRows - Rows.Count) : (otherPageRows - (Rows.Count - firstPageRows) % otherPageRows);
            }
        }

        public void CreateHeaderWithEmptyRows(string section)
        {
            NewPage();
            AddEmptyRow();
            AddHeader(section);
            AddEmptyRow();
        }

        private void AddHeader(string sectionName, bool content = false)
        {
            var cellUnderline = content ? CellCad.UnderliningFormat.NotUnderlined : CellCad.UnderliningFormat.Underlined;
            var textCell = content ? new CellCad(sectionName, cellUnderline, CellCad.AlignFormat.Left) : new CellCad(sectionName, cellUnderline, CellCad.AlignFormat.Center);
            var textHeader = new RowFormBuyProductsReport(textCell, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty, CellCad.Empty);
            Add(textHeader);
        }
    }
}
