using Globus.Docs.UniversalReports.Data;
using System.Collections.Generic;
using TFlex.DOCs.Model.References;

namespace Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution
{
    public class SupplyGroup
    {
        public string Наименование = string.Empty;
        public List<SupplyItem> Items = new List<SupplyItem>();

        public SupplyGroup(ReferenceObject groupReferenceObject, TextNormalizer textNorm)
        {
            Наименование = groupReferenceObject[Guids.ГруппыПрочихИСтандартныхИзделий.Параметры.Наименование].GetString();
            foreach (var child in groupReferenceObject.Children)
            {
                Items.Add(new SupplyItem(child, textNorm));
            }
        }
    }
}
