using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.Specification_2_113;
using Globus.Docs.UniversalReports.Domain.UseCase;
using Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;
using TFlex.DOCs.Model.References.Users;
using TFlex.DOCs.Model.Search;
using TFlex.DOCs.Model.Structure;
using TFlex.Reporting;

namespace Globus.Docs.UniversalReports.Presentation
{
    public class ESKDReportGenerator : IReportGenerator
    {
        public void Generate(IReportGenerationContext context)
        {
            // Получение объекта в зависимости от справочника 
            var refObject = GetReferenceObjectByContext(context);
            // Получение пользователя
            var currentUser = GetCurrentUserByContext(context);
    
            // Создание основной формы с настройками отчета
            var selectionForm = new FormSpecification_2_113(refObject, currentUser);

            // Класс настроек отчета
            SettingsSpecification_2_113 settings = null; 

            if (selectionForm.ShowDialog() == DialogResult.OK)
            {
                settings = selectionForm.GetSettingsByForm(refObject);
            }

            // Форма индиквции процесса формирования отчета
            var indicationForm = new IndicationForm();

            if (settings != null)
            {
                // Получение объектов отчета в соответствии с выбранными настройками
                var spec = new GetReportObjects(settings.MainSettings, indicationForm);
                // Отсортированные объекты в соотвествии с ГОСТ 2.113
                var sortReportObjectBySpec_2_113 = new SortReportObjectBySpec_2_113(spec.Objects, indicationForm, settings);
                // Разделение объектов отчета на общкю и переменные части
                var commonAndVarParts = new SplitCommonAndVarPartsByMakes(sortReportObjectBySpec_2_113.SortReportObjects);
                // Преобразование данных общей и переменных частей в строки в соотвестствии с ГОСТ 2.113
                var data = new DataFormSpecification_2_113(commonAndVarParts.CommonPart, commonAndVarParts.VarPart, settings, indicationForm);
                // Преобразование строк отчета в данные CAD-докумеента
                var createCadDocument = new CreateCadDocumentBySpec_2_113(context, data.Rows, settings, indicationForm);
            }
            indicationForm.WriteToLog("Завершение формирование отчета");
            indicationForm.Close();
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

        private ReferenceObject GetReferenceObjectByContext(IReportGenerationContext context)
        {
            var nomenclatureReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.Номенклатура.RefId);
            var nomenclatureReference = nomenclatureReferenceInfo.CreateReference();
            
            if (context.ReferenceId == nomenclatureReference.Id)
            {
                Filter filter = new Filter(nomenclatureReferenceInfo);
                filter.Terms.AddTerm(nomenclatureReference.ParameterGroup[SystemParameterType.ObjectId], ComparisonOperator.Equal, context.ObjectsInfo.First().ObjectId);
                           
                return nomenclatureReference.Find(filter).First();
            }
            else
            {
                var physicalStructureObjectsReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.ФизическаяСтруктураИзделий.RefId);
                var physicalStructureObjectaReference = physicalStructureObjectsReferenceInfo.CreateReference();

                if (context.ReferenceId == physicalStructureObjectaReference.Id)
                {
                    Filter filter = new Filter(physicalStructureObjectsReferenceInfo);
                    filter.Terms.AddTerm(physicalStructureObjectaReference.ParameterGroup[SystemParameterType.ObjectId], ComparisonOperator.Equal, context.ObjectsInfo.First().ObjectId);

                    return physicalStructureObjectaReference.Find(filter).First();
                }
            }

            return null;
        }

        private UserReferenceObject GetCurrentUserByContext(IReportGenerationContext context)
        {
            var groupAndUsersReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.ГруппыИПользователи.RefId);
            var groupAndUsersReference = groupAndUsersReferenceInfo.CreateReference();

            Filter filter = new Filter(groupAndUsersReferenceInfo);
            filter.Terms.AddTerm("[" + Guids.ГруппыИПользователи.Поля.Логин + "]", ComparisonOperator.Equal, context.UserName) ;
            return (UserReferenceObject)groupAndUsersReference.Find(filter).First();
        }
    }
}
