using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.Specification_2_113;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    public class SortReportObjectBySpec_2_113
    {
        public Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>> SortReportObjects = new Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>>();
        public SortReportObjectBySpec_2_113(Dictionary<KeyValuePair<ReportObject, int>, IEnumerable<ReportObject>> reportObjects, 
            IndicationForm indicationForm, 
            SettingsSpecification_2_113 settings)
        {
            foreach (var reportObject in reportObjects)
            {
                indicationForm.WriteToLog("Сортировка для иерархии объект " + reportObject.Key.Key.ToString());
                var sortedObject = SortByType(reportObject.Value, settings);
                SortReportObjects.Add(reportObject.Key, sortedObject);
            }
        }
        private List<ReportObject> SortByType(IEnumerable<ReportObject> reportObjects, SettingsSpecification_2_113 settings)
        {
            var sortData = DocumentSort(reportObjects, settings);
            sortData.AddRange(reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.Complex).OrderBy(t => t.Denotation));
            sortData.AddRange(SortByDenotation(reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.Assembly)));
            sortData.AddRange(reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.Details).OrderBy(t => t.Hierarchy.Min(t => t.Position)).ThenBy(t => t.Denotation));
            sortData.AddRange(reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.StdProducts).OrderBy(t => t.Hierarchy.Min(t => t.Position)).ThenBy(t => t.Denotation).ThenBy(t => t.Name));
            var otherItems = reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.OtherProducts).Select(t => new SortOtherItemsBySpec_2_113(t)).ToList();
            sortData.AddRange(otherItems
                .OrderBy(t => t.GetPositionsForSort(otherItems))
                .ThenBy(t => t.FirstPartName)
                .ThenBy(t => t.LetterSecondPartNameKond)
                .ThenBy(t => t.SecondPartName)
                .ThenBy(t => t.SecondNameMcx)
                .ThenBy(t => t.ThirdPartName)
                .ThenBy(t => t.Measure)
                .ThenBy(t => t.Nominal)
                .Select(t => t.RepObject));
            sortData.AddRange(reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.Materials).OrderBy(t => t.Hierarchy.Min(t => t.Position)));
            sortData.AddRange(reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.Komplekts).OrderBy(t => GetIndexType(t.Type)).ThenBy(t => t.Denotation));
            sortData.AddRange(reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.Components).OrderBy(t => t.Denotation));
            var exceptData = reportObjects.Except(sortData);

            if (exceptData != null && exceptData.Count() > 0)
            {
                var exceptDataToString = string.Join("\r\n", exceptData.Select(t => t.ToString() + " " + t.Hierarchy.First().BomSection));
                Clipboard.SetText(exceptDataToString);
                MessageBox.Show("Найдены неизвестные типы объектов, которые не попадут в отчет.\r\n" + exceptDataToString, "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return sortData;
        }

        private int GetIndexType(string type)
        {
            return type switch
            {
                TypeObjects.ComplexProgram => 1,
                TypeObjects.ComplementProgram => 2,
                TypeObjects.Komplekt => 3,
                _ => 4
            };
        }

        private List<ReportObject> SortByDenotation(IEnumerable<ReportObject> reportObjects)
        {
            var regexLetterPart = new Regex(@"[А-Я]{2,}(\d{1,})?");
            var regexDigitalPart = new Regex(@"\d{2,}");

            return reportObjects.OrderBy(t => t.Hierarchy.Min(t => t.Position)).ThenBy(t => regexLetterPart.Match(t.Denotation).Success ? regexLetterPart.Match(t.Denotation).Value.ToString() : t.Denotation)
                .ThenBy(t => regexDigitalPart.Matches(t.Denotation).Count > 0 ? Convert.ToInt32(regexDigitalPart.Match(t.Denotation).Value) : 0)
                .ThenBy(t => regexDigitalPart.Matches(t.Denotation).Count > 1 ? Convert.ToInt32(regexDigitalPart.Matches(t.Denotation)[1].Value) : 0)
                .ThenBy(t => regexDigitalPart.Matches(t.Denotation).Count > 2 ? Convert.ToInt32(regexDigitalPart.Matches(t.Denotation)[2].Value) : 0).ToList();
        }

        private List<ReportObject> DocumentSort(IEnumerable<ReportObject> reportObjects, SettingsSpecification_2_113 settings)
        {
            var resultList = new List<ReportObject>();
            var sortDocuments = reportObjects.Where(t => t.Hierarchy.First().BomSection == BomSections.Documentation).ToArray().GroupBy(t=>new Regex(DocumentSortingOrder.CodeDenotation).Match(t.Denotation).Value).ToList();

            foreach (var groupDenotation in sortDocuments)
            {
                var documentSorting = new DocumentTypeComparer(settings.IsSortByAlphabet);
                ReportObject[] groupReportObject;
                groupReportObject = groupDenotation.ToArray();

                Array.Sort(groupReportObject, documentSorting);

                if (documentSorting.NotCorrectDenotation.Count > 0)
                {
                    MessageBox.Show(string.Join("\r\n", documentSorting.NotCorrectDenotation) +
                         "\r\n - Неизвестное обозначение документа! Сортировка документов будет выполнена не по ГОСТу. Обратитесь в бюро 911 для добавления этого обозначения в список разрешенных.",
                         "Внимание!!!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                resultList.AddRange(groupReportObject.ToList());

            }
            return resultList;
        }
    }
}
