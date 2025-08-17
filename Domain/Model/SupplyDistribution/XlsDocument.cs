using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Presentation.Forms;
using Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;

namespace Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution
{
    public class XlsDocument
    {
        private Xls xls = new Xls();
        private IndicationForm form;
        public XlsDocument(IndicationForm indicationForm)
        {
            xls = new Xls();
            form = indicationForm;
            xls.Application.DisplayAlerts = false;
        }
        public void Open()
        {
            xls.SelectWorksheet("Лист1");
            xls.Worksheet.Delete();
            xls.Application.DisplayAlerts = true;
            xls.Visible = true;
        }

        public static int InsertHeader(string header, int col, int row, Xls xls)
        {
            xls[col, row].Font.Name = "Calibri";
            xls[col, row].Font.Size = 11;
            xls[col, row].SetValue(header);
            xls[col, row].Font.Bold = true;
            // xls[col, row].Interior.Color = Color.LightGray;
            xls[col, row].VerticalAlignment = XlVAlign.xlVAlignCenter;
            xls[col, row].HorizontalAlignment = XlHAlign.xlHAlignCenter;
            xls[col, row].WrapText = true;

            return col + 1;
        }

        public int PasteHeadName(Xls xls, int col, int row, int sizeFont, string head)
        {
            xls[1, row].SetValue(head);
            xls[1, row].Font.Bold = true;
            xls[col, row].Font.Size = sizeFont;
            xls[1, row].HorizontalAlignment = XlHAlign.xlHAlignCenter;
            xls[1, row, 4, 1].MergeCells = true;

            return row + 1;
        }

        private int PasteHeader(Xls xls, List<string> headers, int col, int row)
        {
            headers.ForEach(t => col = InsertHeader(t, col, row, xls));
            SetBordersXls(xls, 1, row, headers.Count, 1);
            return row + 1;
        }

        private static void SetBordersXls(Xls xls, int col, int row, int countCol, int countRow)
        {
            xls[col, row, countCol, countRow].SetBorders(XlLineStyle.xlContinuous, XlBorderWeight.xlThin, XlBordersIndex.xlEdgeTop,
                                                                                               XlBordersIndex.xlEdgeBottom,
                                                                                               XlBordersIndex.xlEdgeLeft,
                                                                                               XlBordersIndex.xlEdgeRight, XlBordersIndex.xlInsideVertical);
        }

        private static Dictionary<string, int> HeaderByWidthRow = new Dictionary<string, int>()
        {
            { "Наименование ПКИ", 54 },
            { "Обозначение ПКИ", 20 },
            { "Количество в КД, шт", 7 },
            { "Количество к приобретению, шт", 7},
            { "Срок обеспечения по заказу", 12 },
            { "Дата завершения работ по заказу", 12 },
            { "Инженер", 31 },
            { "Примечание", 25 },
            { "Номенклатурные номера", 10}
        };

        private static Dictionary<string, int> HeaderSpecification = new Dictionary<string, int>()
        {
            { "Наименование ПКИ", 54 },
            { "Обозначение ПКИ", 20 },
            { "Количество в КД, шт", 7 },
            { "Примечание", 25 }
        };

        private static Dictionary<string, int> CoastHeadersByWidthRow = new Dictionary<string, int>()
        {
            { "Наименование сопоставленного объекта", 40 },
            { "Контрагент", 40 },
            { "Счет-фактура", 25 },
            { "Цена", 10 },
            { "Стоимость", 10 }
        };

        public void WriteAllObjects(List<ReportObject> reportObjects, SettingsSupplyDistribution settings, string worksheetName)
        {        
            xls.AddWorksheet(worksheetName, true);
            reportObjects = GetSortedReportObjects(reportObjects, worksheetName);

            var row = 1;
            var headers = new Dictionary<string, int>();
            HeaderByWidthRow.ToList().ForEach(t => headers.Add(t.Key, t.Value));
            row = PasteHeader(xls, headers.Keys.ToList(), 1, 2);

            var filterReportObjects = reportObjects.Where(t => settings.MainSettings.Types.OtherItems && t.Type == TypeObjects.OtherProducts ||
            settings.MainSettings.Types.StandartItems && t.Type == TypeObjects.StdProducts ||
            settings.MainSettings.Types.Detail && t.Type == TypeObjects.Details || t.IsReplaced);

            foreach (var reportObject in filterReportObjects)
            {
                form.WriteToLog("Запись " + reportObject.Name + " " + reportObject.Denotation);
                xls[1, row].SetValue(reportObject.Name);
                xls[2, row].SetValue(reportObject.Denotation);
                xls[3, row].SetValue(reportObject.Count);
                xls[7, row].SetValue(reportObject.SupplyGroup);
                try
                {
                    xls[8, row].SetValue(reportObject.Hierarchy.Count > 0 ? string.Join("\r\n", reportObject.Hierarchy.Where(t => t != null).Select(t => t.Remark).Distinct().Where(t => !string.IsNullOrWhiteSpace(t))) : string.Empty);
                }
                catch
                {

                }
                xls[9, row].SetValue(reportObject.NomenclatureNumber);
                SetBordersXls(xls, 1, row, headers.Count, 1);
                row++;
            }

            for (int i = 1; i <= headers.Values.Count; i++)
            {
                xls.SetColumnWidth(i, headers.Values.ToList()[i - 1]);
            }
            xls[1, 1, headers.Count, row].WrapText = true;
            xls[1, 4, headers.Count, row].VerticalAlignment = XlVAlign.xlVAlignTop;

            AddEngineers(xls, row - 4, worksheetName);
        }

        private static List<ReportObject> GetSortedReportObjects(List<ReportObject> reportObjects, string worksheetName)
        {
            var sortReportObjects = new SortSupplyItems();
            if (worksheetName.Contains("2"))
            {
                reportObjects = sortReportObjects.GetSortedGroup1(reportObjects);
            }
            else
            {
                if (worksheetName.Contains("3"))
                {
                    reportObjects = sortReportObjects.GetSortedGroup2(reportObjects);
                }
                else
                {
                    if (worksheetName.Contains("4"))
                    {
                        reportObjects = sortReportObjects.GetSortedGroup3(reportObjects);
                    }
                    else
                    {
                        reportObjects = reportObjects.OrderBy(t => t.Type).ThenBy(t => t.Denotation).ThenBy(t => t.Name).ToList();
                    }
                }
            }

            return reportObjects;
        }

        public void WriteSpecifications(List<ReportObject> reportObjects, SettingsSupplyDistribution settings, string worksheetName)
       {
            xls.AddWorksheet(worksheetName, true);
            var row = 1;
            row = PasteHeadName(xls, 2, row, 13, string.Format("Заказ № {0} наряд-заказ № {1}", settings.НомерЗаказа, settings.НомерНарядЗаказа));
            var headers = new Dictionary<string, int>();
            HeaderSpecification.ToList().ForEach(t => headers.Add(t.Key, t.Value));;

            // Список всех родительских объектов
            var parentObjects = new List<ReportObject>();
            foreach (var reportObject in reportObjects.OrderBy(t => t.Denotation))
            {
                foreach (var hierarchy in reportObject.Hierarchy)
                {
                    if (parentObjects.FirstOrDefault(t => t.Id == hierarchy.ReportObjectHierachy.Id) == null)
                    {
                        parentObjects.Add(hierarchy.ReportObjectHierachy);
                    }
                }
            }

            foreach (var parentObject in parentObjects.OrderBy(t => t.Denotation))
            {
                var children = reportObjects
                    .Where(t => t.Hierarchy.Any(h => h.ReportObjectHierachy.Id == parentObject.Id))
                    .Where(t => t.Type != TypeObjects.Details); 
                   // settings.MainSettings.Types.StandartItems && t.Type == TypeObjects.StdProducts ||
                   // settings.MainSettings.Types.Detail && t.Type == TypeObjects.Details);

                if (children.Count() > 0)
                {
                    row++;
                    xls[1, row].SetValue(parentObject.Name);
                    xls[1, row].Font.Bold = true;
                    xls[2, row].SetValue(parentObject.Denotation);
                    xls[2, row].Font.Bold = true;
                    var parentWithCount = reportObjects.FirstOrDefault(t => t.Id == parentObject.Id);
                    if (parentWithCount != null)
                    {
                        xls[3, row].SetValue(parentWithCount.Count);
                    }
                    else
                    {
                        var settingsParentObject = settings.MainSettings.ObjectstIdWithCount.Where(t => ((ReferenceObject)t.Key).SystemFields.Id == parentObject.Id);
                        xls[3, row].SetValue(settingsParentObject.Count() != 0 ? settingsParentObject.First().Value : 0);
                    }
                    xls[3, row].Font.Bold = true;
                    var deviceRow = row;
                    row++;
                    row = PasteHeader(xls, headers.Keys.ToList(), 1, row);
                    foreach (var child in children.OrderBy(t => t.Type).ThenBy(t => t.Denotation).ThenBy(t => t.Name))
                    {
                        form.WriteToLog("Запись " + child.Name + " " + child.Denotation);
                        xls[1, row].SetValue(child.Name);
                        xls[2, row].SetValue(child.Denotation);
                        xls[3, row].SetFormula("=ПРОИЗВЕД(" + xls[3, deviceRow].Address + ";" + child.Hierarchy.First(t => t.ReportObjectHierachy.Id == parentObject.Id).Count + ")");
                        try
                        {
                            xls[4, row].SetValue(child.Hierarchy.Count > 0 ? string.Join("\r\n", child.Hierarchy.Where(t => t != null).Select(t => t.Remark).Where(t => !string.IsNullOrWhiteSpace(t))) : string.Empty);
                        }
                        catch
                        {

                        }
                        SetBordersXls(xls, 1, row, headers.Count, 1);
                        row++;
                    }
                }
            }
            for (int i = 1; i <= headers.Values.Count; i++)
            {
                xls.SetColumnWidth(i, headers.Values.ToList()[i - 1]);
            }
            xls[1, 1, headers.Count, row].WrapText = true;
            xls[1, 1, headers.Count, row].VerticalAlignment = XlVAlign.xlVAlignTop;
        }
        private void AddEngineers(Xls xls, int countRows, string sheetName)
        {
            var usersReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.ГруппыИПользователи.RefId);
            var usersReference = usersReferenceInfo.CreateReference();
            var engineers = usersReference.Find(Guids.ГруппыИПользователи.РольИнженерОмтс).Children;

            xls.AddWorksheet("Инженеры", true);
            for (int i = 0; i < engineers.Count(); i++)
            {
                xls[1, i + 1].Value = engineers[i].ToString();
            }
            xls.SelectWorksheet(sheetName);;
            if (countRows > 0)
            {
                xls[7, 2, 1, countRows].Validation.Delete();
                xls[7, 2, 1, countRows].Validation.Add(XlDVType.xlValidateList, XlDVAlertStyle.xlValidAlertStop, XlFormatConditionOperator.xlBetween, "=Инженеры!$A$1:$A$" + engineers.Count());
                xls[7, 2, 1, countRows].Validation.InCellDropdown = true;
            }
        }
    }
}
