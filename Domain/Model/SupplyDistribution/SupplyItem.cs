using Globus.Docs.UniversalReports.Data;
using TFlex.DOCs.Model.References;

namespace Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution
{
    public class SupplyItem
    {
        public string Наименование = string.Empty;
        public string НормализованноеНаименование = string.Empty;
        public string ГруппаОмтс = string.Empty;
        
        public SupplyItem(ReferenceObject refObject, TextNormalizer textNorm)
        {
            Наименование = refObject[Guids.ГруппыПрочихИСтандартныхИзделий.Параметры.Наименование].GetString();
            НормализованноеНаименование = textNorm.GetNormalForm(Наименование);
            ГруппаОмтс = refObject[Guids.ГруппыПрочихИСтандартныхИзделий.Параметры.Инженер].GetString();
        }
    }
}
