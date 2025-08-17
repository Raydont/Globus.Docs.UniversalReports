using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model.BuyProducts;
using Globus.Docs.UniversalReports.Domain.UseCase;
using Globus.Docs.UniversalReports.Domain.UseCase.BuyProductsReport;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System.Linq;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;
using TFlex.DOCs.Model.Search;
using TFlex.DOCs.Model.Structure;
using TFlex.Reporting;

namespace Globus.Docs.UniversalReports.Presentation
{
    public class BuyProductsReportGenerator : IReportGenerator
    {
        public void Generate(IReportGenerationContext context)
        {
            // Получение объекта
            var refObject = GetReferenceObject(context);

            // Создание основной формы с настройками отчета
            var selectionForm = new FormBuyProducts(refObject);

            // Класс настроек отчета
            SettingsBuyProducts settings = null;

            if (selectionForm.ShowDialog() == DialogResult.OK)
            {
                settings = selectionForm.GetSettingsByForm();
            }

            // Форма индиквции процесса формирования отчета
            var indicationForm = new IndicationForm();
            if (settings != null)
            {
                var buyProducts = new GetReportObjects(settings.MainSettings, indicationForm).Objects.First().Value;
                var buyProductsData = buyProducts.Select(t => new BuyProductsDocument(t)).ToList();
                var data = new DataBuyProductReport(buyProductsData, indicationForm);
                var createCadDocument = new CreateCadBuyProductsReport(context, data, settings, indicationForm);
            }
            indicationForm.WriteToLog("Завершение формирование отчета");
            indicationForm.Close();
            System.Diagnostics.Process.Start(context.ReportFilePath);
        }

        public bool EditTemplateProperties(ref byte[] data, IReportGenerationContext context, IWin32Window owner)
        {
            return false;
        }

        public string DefaultReportFileExtension
        {
            get
            {
                return ".grb";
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
