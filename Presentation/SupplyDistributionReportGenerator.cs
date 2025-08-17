using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain;
using Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution;
using Globus.Docs.UniversalReports.Domain.UseCase;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;
using TFlex.DOCs.Model.Search;
using TFlex.DOCs.Model.Structure;
using TFlex.Reporting;
using Globus.Docs.UniversalReports.Domain.Model;

namespace Globus.Docs.UniversalReports.Presentation
{
    public class SupplyDistributionReportGenerator : IReportGenerator
    {
        public void Generate(IReportGenerationContext context)
        {
            // Получение объекта
            var refObject = GetReferenceObject(context);
            // Класс настроек отчета
            SettingsSupplyDistribution settings = null;
            // Создание основной формы с настройками отчета
            using (new WaitCursorHelper(false))
            {
                var selectionForm = new FormSupplyDistribution(refObject);

                if (selectionForm.ShowDialog() == DialogResult.OK)
                {
                    settings = selectionForm.GetSettingsByForm();
                }
            }

            // Форма индиквции процесса формирования отчета
            var indicationForm = new IndicationForm();
            if (settings != null)
            {
                var reportObjects = new GetReportObjects(settings.MainSettings, indicationForm).Objects;
                indicationForm.WriteToLog("Суммирование всех объектов");

                var reportObjectsWithSumDublicate = GetReportObjectsWithSumDublicate(reportObjects);
                var replacementRules = new ReplacementRules(settings.MainSettings, reportObjectsWithSumDublicate);
                var reportObjectWithReplacement = new List<ReportObject>();
                foreach (var reportObject in reportObjectsWithSumDublicate.Where(t => !string.IsNullOrEmpty(t.Name + t.Denotation)))
                {
                    var replacementObject = replacementRules.ReplaceReportObject(reportObject);
                    if (replacementObject != null)
                    {
                        reportObjectWithReplacement.Add(replacementObject);
                    }
                    reportObjectWithReplacement.Add(reportObject);
                }
                MakeReport(settings, indicationForm, reportObjectWithReplacement);
            }
            indicationForm.WriteToLog("Завершение формирование отчета");
            indicationForm.Close();
        }

        private void MakeReport(SettingsSupplyDistribution settings, IndicationForm indicationForm, List<ReportObject> reportObjectWithReplacement)
        {
            var xlsDocument = new XlsDocument(indicationForm);
            indicationForm.WriteToLog("Получение отчета Общая сумма");
            xlsDocument.WriteAllObjects(reportObjectWithReplacement, settings, "Общая сумма");
            indicationForm.WriteToLog("Получение отчета Спецификации");
            xlsDocument.WriteSpecifications(reportObjectWithReplacement, settings, "Специфкации");
            if (settings.НесколькоФайлов)
            {
                xlsDocument.Open();
            }
            var groupsReportObjects = GetReportObjectByGroups(reportObjectWithReplacement);
            var notFoundItems = new Dictionary<string, List<ReportObject>>();
            using (new WaitCursorHelper(false))
            {
                notFoundItems = GetNotFoundItems(indicationForm);
            }
            foreach (var group in notFoundItems)
            {
                if (groupsReportObjects.ContainsKey(group.Key))
                {
                    groupsReportObjects[group.Key].AddRange(group.Value.ToList());
                }
                else
                {
                    groupsReportObjects.Add(group.Key, group.Value);
                }
            }
            foreach (var group in groupsReportObjects.OrderBy(t => t.Key))
            {
                if (settings.НесколькоФайлов)
                {
                    xlsDocument = new XlsDocument(indicationForm);
                }
                indicationForm.WriteToLog("Получение отчета " + group.Key);
                xlsDocument.WriteAllObjects(group.Value, settings, group.Key);
                if (settings.НесколькоФайлов)
                {
                    xlsDocument.Open();
                }
            }
            if (!settings.НесколькоФайлов)
            {
                xlsDocument.Open();
            }
        }

        private List<ReportObject> notFoundObjects = new List<ReportObject>();

        private Dictionary<string, List<ReportObject>> GetNotFoundItems(IndicationForm form)
        {
            if (notFoundObjects.Count > 0)
            {
                form.Visible = false;
                var notFoundObjectsForm = new FormSupplyAddRemainsItems();
                notFoundObjectsForm.ReportData.AddRange(notFoundObjects);
                int i = 0;
                foreach (var reportObject in notFoundObjects.OrderBy(t => t.Name.ToString()))
                {
                    i++;

                    var itmx = new ListViewItem[1];
                    itmx[0] = new ListViewItem(i.ToString());
                    itmx[0].SubItems.Add(reportObject.Name);
                    itmx[0].SubItems.Add(reportObject.Denotation);
                    itmx[0].SubItems.Add(string.Join(", ", reportObject.Hierarchy.Select(t => t.ReportObjectHierachy.Denotation)));
                    itmx[0].Tag = reportObject;
                    notFoundObjectsForm.listViewNotFoundObjects.Items.AddRange(itmx);
                }
                var textNorm = new TextNormalizer();
                var supplyGroups = GetSupplyGroups(textNorm);
                foreach (var group in supplyGroups)
                {
                    notFoundObjectsForm.comboBoxSections.Items.Add(group.Наименование);
                }
                notFoundObjectsForm.comboBoxSections.Text = notFoundObjectsForm.comboBoxSections.Items[0].ToString();
                if (notFoundObjectsForm.ShowDialog() == DialogResult.OK)
                {
                    form.Visible = true;
                    return notFoundObjectsForm.ReportDataByGroup;
                }
            }
            form.Visible = true;
            return null;
        }

        private Dictionary<string, List<ReportObject>> GetReportObjectByGroups(List<ReportObject> reportObjects)
        {
            var textNorm = new TextNormalizer();
            var supplyGroups = GetSupplyGroups(textNorm);
            var reportObjectByGroups = new Dictionary<string, List<ReportObject>>();

            foreach (var reportObject in reportObjects)
            {
                var normalReportObjectName = textNorm.GetNormalForm(reportObject.Name + reportObject.Denotation);
                var findedObject = false;

                foreach (var supplyGroup in supplyGroups)
                {
                    var findedGroup = supplyGroup.Items.FirstOrDefault(t => normalReportObjectName.IndexOf(t.НормализованноеНаименование) == 0);
                    if (findedGroup != null)
                    {
                        reportObject.SupplyGroup = findedGroup.ГруппаОмтс;
                        if (reportObjectByGroups.ContainsKey(supplyGroup.Наименование))
                        {
                            reportObjectByGroups[supplyGroup.Наименование].Add(reportObject);
                        }
                        else
                        {
                            reportObjectByGroups.Add(supplyGroup.Наименование, new List<ReportObject> { reportObject });
                        }
                        findedObject = true;
                        break;
                    }
                }
                if (!findedObject)
                {
                    notFoundObjects.Add(reportObject);
                }
            }
            return reportObjectByGroups;
        }

        private List<ReportObject> GetReportObjectsWithSumDublicate(Dictionary<KeyValuePair<ReportObject, int>, IEnumerable<ReportObject>> reportObjects)
        {
            var reportObjectsWithCount = new List<ReportObject>();
            // Перемножаем на количество родительских объектов
            foreach (var parentObject in reportObjects)
            {
                foreach (var reportObject in parentObject.Value)
                {
                    reportObject.Count *= parentObject.Key.Value;
                    reportObjectsWithCount.Add(reportObject);
                }
            }

            var sumDublicateReportObject = new List<ReportObject>();

            // Суммируем дубликаты и добавляем недоставющие вхождения
            foreach (var reportObject in reportObjectsWithCount)
            {
                var searchedObject = sumDublicateReportObject.FirstOrDefault(t => t.Id == reportObject.Id);

                if (searchedObject == null)
                {
                    sumDublicateReportObject.Add(reportObject);
                }
                else
                {
                   var searchedHierarchy = reportObject.Hierarchy.Where(t => t != null && !searchedObject.Hierarchy.Where(h => h != null).Select(h => h.ReportObjectHierachy.Id).Contains(t.ReportObjectHierachy.Id));
                    if (searchedHierarchy.Count() > 0)
                    {
                        searchedObject.Hierarchy.AddRange(searchedHierarchy); 
                    }
                    searchedObject.Count += reportObject.Count;
                }
            }
            return sumDublicateReportObject;
        }

        private List<SupplyGroup> GetSupplyGroups(TextNormalizer textNorm)
        {
            var referenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.ГруппыПрочихИСтандартныхИзделий.Id);
            var reference = referenceInfo.CreateReference();
            reference.LoadSettings.AddParameters(Guids.ГруппыПрочихИСтандартныхИзделий.Параметры.Наименование);
            reference.LoadSettings.AddParameters(Guids.ГруппыПрочихИСтандартныхИзделий.Параметры.Инженер);

            var classObjectFolder = referenceInfo.Classes.Find(Guids.ГруппыПрочихИСтандартныхИзделий.Типы.Папка);
            var filter = new Filter(referenceInfo);
            filter.Terms.AddTerm(reference.ParameterGroup[SystemParameterType.Class], ComparisonOperator.Equal, classObjectFolder);
            filter.Terms.AddTerm("[Родительский объект].[Guid]", ComparisonOperator.Equal, Guids.ГруппыПрочихИСтандартныхИзделий.ПапкаПки);            
            var папкиГруппСнабженияПки = reference.Find(filter);
            var группыСнабжения = new List<SupplyGroup>();
            папкиГруппСнабженияПки.ForEach(t => группыСнабжения.Add(new SupplyGroup(t, textNorm)));
            return группыСнабжения;
        }

        public bool EditTemplateProperties(ref byte[] data, IReportGenerationContext context, IWin32Window owner)
        {
            return false;
        }

        public string DefaultReportFileExtension
        {
            get
            {
                return ".xls";
            }
        }

        private ReferenceObject GetReferenceObject(IReportGenerationContext context)
        {
            var nomenclatureReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.Номенклатура.RefId);
            var nomenclatureReference = nomenclatureReferenceInfo.CreateReference();
            Filter filter = new Filter(nomenclatureReferenceInfo);
            filter.Terms.AddTerm(nomenclatureReference.ParameterGroup[SystemParameterType.ObjectId], ComparisonOperator.Equal, context.ObjectsInfo.First().ObjectId);
            return nomenclatureReference.Find(filter).First();
        }
    }
}
