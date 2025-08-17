using Globus.Docs.UniversalReports.Data;
using System;
using System.Text.RegularExpressions;
using TFlex.DOCs.Model.References.Nomenclature;
using TFlex.DOCs.References.PhysicalStructure;

namespace Globus.Docs.UniversalReports.Domain.Model
{
    public class HierarchyReportObject
    {
        public int? Position;
        public string Zone;
        public string Remark;
        public string MeasureUnit;
        public string BomSection;
        public double Count;
        public string RootDenotation;
        public ReportObject ReportObjectHierachy;

        public string PosStr()
        {
            return Position != null ? Position.ToString() : string.Empty;
        }

        public ReportObject Parent;

        public HierarchyReportObject(HierarchyReportObject hReportObject)
        {
            Position = hReportObject.Position;
            Zone = hReportObject.Zone;
            Remark = hReportObject.Remark;
            MeasureUnit = hReportObject.MeasureUnit;
            BomSection = hReportObject.BomSection;
            Count = hReportObject.Count;
            RootDenotation = hReportObject.RootDenotation;
            ReportObjectHierachy = new ReportObject(hReportObject.ReportObjectHierachy);
        }
        public HierarchyReportObject(NomenclatureHierarchyLink hierarchyLink, NomenclatureHierarchyLink parentHierarchyLink, ReportSettings settings)
        {
            Position = settings.Parameters.Position ? hierarchyLink[Guids.ИерархияНоменклатуры.Поля.Позиция]?.GetInt32() : null;
            Remark = settings.Parameters.Remark ? hierarchyLink[Guids.ИерархияНоменклатуры.Поля.Комментарий].GetString() : string.Empty;

            var amount = settings.Parameters.Count ? hierarchyLink[Guids.ИерархияНоменклатуры.Поля.Количество].GetDouble() : 0;

            if (settings.Parameters.Count &&
                amount != Math.Truncate(amount) &&
                hierarchyLink.ChildObject.Class.IsInherit(Guids.Номенклатура.Типы.ПрочееИзделие) &&
                settings.IsCalculateCountSelObjectByRemark)
            { 
                var вычисленноеКоличество = GetCountSelectionRezistor();
                amount = вычисленноеКоличество == 0 ? amount : вычисленноеКоличество;
            }

            Count = amount;

            Zone = settings.Parameters.Zone ? hierarchyLink[Guids.ИерархияНоменклатуры.Поля.Зона].GetString() : string.Empty;
            BomSection = settings.Parameters.BomSection ? hierarchyLink[Guids.ИерархияНоменклатуры.Поля.РазделСпецификации].GetString() : string.Empty;
            MeasureUnit = settings.Parameters.MeasureUnit ? hierarchyLink[Guids.ИерархияНоменклатуры.Поля.ЕдиницаИзмерения].GetString() : string.Empty;

            if (settings.IsParentParameters)
            {
                ReportObjectHierachy = new ReportObject(hierarchyLink.ParentObject, settings); 
            }

            if (parentHierarchyLink != null)
            {
                Parent = new ReportObject(parentHierarchyLink.ChildObject, settings);
            }
            else
            {
                RootDenotation = hierarchyLink.ParentObject[Guids.Номенклатура.Поля.Обозначение].GetString();
            }
        }

        public HierarchyReportObject(StructureElementObject sketchObject, StructureElementObject sketchParentObject, ReportSettings settings)
        {
            Position = settings.Parameters.Position ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.Позиция]?.GetInt32() : null;
            var amount = settings.Parameters.Count ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.Количество].GetDouble() : 0;

            if (settings.Parameters.Count &&
                amount != Math.Truncate(amount) &&
                sketchObject.Class.IsInherit(Guids.ФизическаяСтруктураИзделий.Типы.ПрочееИзделие) &&
                settings.IsCalculateCountSelObjectByRemark)
            {
                var вычисленноеКоличество = GetCountSelectionRezistor();
                amount = вычисленноеКоличество == 0 ? amount : вычисленноеКоличество;
            }

            Count = amount;
            Zone = settings.Parameters.Zone ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.Зона].GetString() : string.Empty;
            BomSection = settings.Parameters.BomSection ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.РазделСпецификации].GetString() : string.Empty;
            MeasureUnit = settings.Parameters.MeasureUnit ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.ЕдиницаИзмерения].GetString() : string.Empty;
            Remark = settings.Parameters.Remark ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.Комментарий].GetString() : string.Empty;

            if (sketchParentObject != null)
                Parent = new ReportObject(sketchParentObject, settings);
        }

        //Вычисление количества подборочного резистора по примечанию
        private int GetCountSelectionRezistor()
        {
            var remarkWithOutLetter = Remark.Replace("*", "");
            Regex regexDigitalOne = new Regex(@"(C|С|R|W)\d{1,}");
            Regex regexDigital = new Regex(@"(?<=(C|С|R|W))\d{1,}");
            Regex regexDigitalTwo = new Regex(@"(C|С|R|W)\d{1,}(-|(\s{1,})?\.{3}(\s{1,})?)(C|С|R|W)\d{1,}");
            int countRezist = 0;

            foreach (Match match in regexDigitalTwo.Matches(remarkWithOutLetter))
            {
                var matchrez = regexDigital.Matches(match.Value.ToString())[0].Value + " " + regexDigital.Matches(match.Value.ToString())[1].Value;
                countRezist += Convert.ToInt32(regexDigital.Matches(match.Value.ToString())[1].Value) - Convert.ToInt32(regexDigital.Matches(match.Value.ToString())[0].Value) + 1;
                remarkWithOutLetter = remarkWithOutLetter.Replace(match.Value.ToString(), "");
            }
            countRezist += regexDigitalOne.Matches(remarkWithOutLetter).Count;

            return countRezist;
        }
    }
}
