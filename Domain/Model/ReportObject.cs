using Globus.Docs.UniversalReports.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TFlex.DOCs.Model.References.Nomenclature;
using TFlex.DOCs.References.PhysicalStructure;

namespace Globus.Docs.UniversalReports.Domain.Model
{
    public class ReportObject
    {
        public int Id { get; private set; }
        public string Name = string.Empty;
        public string Denotation = string.Empty;
        public string Format { get; private set; }
        public double Count { get; set; }
        public double CountOnKomplekt { get; set; }
        public double CountOnDevice { get; set; }
        public string RemarkSymbol { get; private set; }
        public string Letter { get; private set; }
        public string Code { get; private set; }
        public string CodeRcp { get; private set; }
        public string FirstUse { get; private set; }
        public string NomenclatureNumber { get; private set; }
        public string Type { get; private set; }
        public bool IsCivilProd { get; private set; }
        public string SupplyGroup;
        public bool IsReplaced = false;

        public List<HierarchyReportObject> Hierarchy = new List<HierarchyReportObject>();

        public ReportObject(ReportObject reportObject)
        {
            Id = reportObject.Id;
            Name = reportObject.Name;
            Denotation = reportObject.Name;
            Format = reportObject.Format;
            Count = reportObject.Count;
            CountOnKomplekt = reportObject.CountOnKomplekt;
            CountOnDevice = reportObject.CountOnDevice;
            RemarkSymbol = reportObject.RemarkSymbol;
            Letter = reportObject.Letter;
            Code = reportObject.Code;
            CodeRcp = reportObject.CodeRcp;
            FirstUse = reportObject.FirstUse;
            NomenclatureNumber = reportObject.NomenclatureNumber;
            Type = reportObject.Type;
            IsCivilProd = reportObject.IsCivilProd;
            SupplyGroup = reportObject.SupplyGroup;
        }

        public ReportObject(NomenclatureHierarchyLink hierarchyLink, ReportSettings settings, NomenclatureHierarchyLink parentHierarchyLink = null)
        {
            if (settings.Types.Main)
            {
                CreateReportObjects(hierarchyLink.ChildObject, settings);
            }
            else
            {
                var classChildObject = hierarchyLink.ChildObject.Class;
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.Detail, Guids.Номенклатура.Типы.Деталь, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.Complex, Guids.Номенклатура.Типы.Комплекс, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.Assembly, Guids.Номенклатура.Типы.СборочнаяЕдиница, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.Material, Guids.Номенклатура.Типы.Материал, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.OtherItems, Guids.Номенклатура.Типы.ПрочееИзделие, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.Complement, Guids.Номенклатура.Типы.Комплект, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.Documentation, Guids.Номенклатура.Типы.Документ, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.StandartItems, Guids.Номенклатура.Типы.СтандартноеИзделие, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.ComplexProgram, Guids.Номенклатура.Типы.КомплексПрограммы, settings);
                CreateReportObjectsByType(hierarchyLink, classChildObject, settings.Types.ComponentProgram, Guids.Номенклатура.Типы.КомпонентПрограммы, settings);
            }
            if (hierarchyLink.ParentObject != null)
            {
                Hierarchy.Add(new HierarchyReportObject(hierarchyLink, parentHierarchyLink, settings));
            }
        }

        private void CreateReportObjectsByType(NomenclatureHierarchyLink hierarchyLink, NomenclatureType classChildObject, bool isSelectedType, Guid guidType, ReportSettings settings)
        {
            if (isSelectedType && classChildObject.IsInherit(guidType))
            {
                CreateReportObjects(hierarchyLink.ChildObject, settings);
            }
        }

        public ReportObject(NomenclatureReferenceObject nomObject, ReportSettings settings)
        {
            CreateReportObjects(nomObject, settings);
        }

        //private static List<Guid> типыНоменклатурыБезОбозначения = new List<Guid>
        //{
        //    Guids.Номенклатура.Типы.Материал,
        //    Guids.Номенклатура.Типы.ПрочееИзделие,
        //    Guids.Номенклатура.Типы.СтандартноеИзделие
        //};
        //private static List<Guid> типыЭскизнойДокументацииБезОбозначения = new List<Guid>
        //{
        //    Guids.ФизическаяСтруктураИзделий.Типы.Материал,
        //    Guids.ФизическаяСтруктураИзделий.Типы.ПрочееИзделие,
        //    Guids.ФизическаяСтруктураИзделий.Типы.СтандартноеИзделие
        //};

        private void CreateReportObjects(NomenclatureReferenceObject nomObject, ReportSettings settings)
        {
            Id = nomObject.SystemFields.Id;
            Name = nomObject[Guids.Номенклатура.Поля.Наименование].GetString().Trim();
            Denotation = nomObject[Guids.Номенклатура.Поля.Обозначение].GetString().Trim();
            //if (типыНоменклатурыБезОбозначения.Contains(nomObject.Class.Guid))
            //{
            //    Name = (name + " " + denotation).Trim();
            //    Denotation = string.Empty;
            //}
            //else
            //{
            //    Name = name;
            //    Denotation = denotation;
            //}
            Format = settings.Parameters.Format ? nomObject[Guids.Номенклатура.Поля.Формат].GetString().Trim() : string.Empty;
            Letter = settings.Parameters.Letter ? nomObject[Guids.Номенклатура.Поля.Литера].GetString().Trim() : string.Empty;
            Type = nomObject.Class.ToString().Trim();

            if ((settings.Types.Assembly && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.СборочнаяЕдиница)) ||
                (settings.Types.Detail && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.Деталь)) ||
                (settings.Types.Complex && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.Комплекс)) ||
                (settings.Types.ComplexProgram && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.КомплексПрограммы)) ||
                (settings.Types.Complement && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.Комплект)) ||
                (settings.Types.ComponentProgram && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.КомпонентПрограммы)) ||
                (settings.Types.OtherItems && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.ПрочееИзделие)) ||
                (settings.Types.StandartItems && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.СтандартноеИзделие)))
            {
                Code = settings.Parameters.Code ? nomObject[Guids.Номенклатура.Поля.Шифр].GetString().Trim() : string.Empty;
            }

            if (settings.Types.OtherItems && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.ПрочееИзделие))
            {
                CodeRcp = settings.Parameters.CodeRcp ? nomObject[Guids.Номенклатура.Поля.КодОкп].GetString().Trim() : string.Empty;
            }

            if ((settings.Types.Assembly && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.СборочнаяЕдиница)) ||
               (settings.Types.Detail && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.Деталь)) ||
               (settings.Types.Complement && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.Комплект)))
            {
                IsCivilProd = settings.Parameters.CivilProduct ? nomObject[Guids.Номенклатура.Поля.ГражданскаяПродукция].GetBoolean() : false;
                FirstUse = settings.Parameters.FirstUse ? nomObject[Guids.Номенклатура.Поля.ПервичнаяПрименяемость].GetString().Trim() : string.Empty;
            }

            if (settings.Parameters.NomenclatureNumber && nomObject.Class.IsInherit(Guids.Номенклатура.Типы.ПрочееИзделие))
            {
                var номенклатурныйНомер = nomObject.GetObject(Guids.НоменклатурныеНомера.Связи.Номенклатура);
                if (номенклатурныйНомер != null)
                {
                    NomenclatureNumber = номенклатурныйНомер[Guids.НоменклатурныеНомера.Параметры.Номер].GetString();
                }
            }
        }

        public ReportObject(StructureElementObject sketchObject, ReportSettings settings, StructureElementObject sketchParentObject = null)
        {
            Id = sketchObject.SystemFields.Id;
            Name = sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.Наименование].GetString();
            Denotation = sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.Обозначение].GetString();

            //if (типыЭскизнойДокументацииБезОбозначения.Contains(sketchObject.Class.Guid))
            //{
            //    Name = (name + " " + denotation).Trim();
            //    Denotation = string.Empty;
            //}
            //else
            //{
            //    Name = name;
            //    Denotation = denotation;
            //}

            Format = settings.Parameters.Format ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.Формат].GetString() : string.Empty;
            Type = sketchObject.Class.ToString();

            if ((settings.Types.Assembly && sketchObject.Class.IsInherit(Guids.ФизическаяСтруктураИзделий.Типы.СборочнаяЕдиница)) ||
               (settings.Types.Detail && sketchObject.Class.IsInherit(Guids.ФизическаяСтруктураИзделий.Типы.Деталь)) ||
               (settings.Types.Complement && sketchObject.Class.IsInherit(Guids.ФизическаяСтруктураИзделий.Типы.Комплект)))
            {
                IsCivilProd = settings.Parameters.CivilProduct ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.ГражданскаяПродукция].GetBoolean() : false;
                FirstUse = settings.Parameters.FirstUse ? sketchObject[Guids.ФизическаяСтруктураИзделий.Поля.ПервичнаяПрименяемость].GetString() : string.Empty;
            }

            Hierarchy.Add(new HierarchyReportObject(sketchObject, sketchParentObject, settings));
        }

        public ReportObject(IEnumerable<ReportObject> dublicatesObjects)
        {
            Id = dublicatesObjects.First().Id;
            Name = dublicatesObjects.First().Name;
            Denotation = dublicatesObjects.First().Denotation;
            Format = dublicatesObjects.First().Format;
            Letter = dublicatesObjects.First().Letter;
            Code = dublicatesObjects.First().Code;
            IsCivilProd = dublicatesObjects.First().IsCivilProd;
            FirstUse = dublicatesObjects.First().FirstUse;
            Type = dublicatesObjects.First().Type;
            CodeRcp = dublicatesObjects.First().CodeRcp;

            foreach (var dublicate in dublicatesObjects)
            {
                Hierarchy.AddRange(dublicate.Hierarchy);
            }
        }

        public override string ToString()
        {
            var value = Name;

            if (Denotation != string.Empty)
            {
                value += " " + Denotation;
            }

            return value;
        }

        public double GetSummaryCount(IEnumerable<ReportObject> allReportObject)
        {
            var count = 0.0;

            foreach (var hierarchy in Hierarchy)
            {
                var parentCount = 0.0;
                foreach (var parent in allReportObject)
                {
                    if (hierarchy.Parent != null)
                    {
                        if (hierarchy.Parent.Id == parent.Id || (hierarchy.Parent.Name == parent.Name && hierarchy.Parent.Denotation == parent.Denotation))
                        {
                            parentCount = hierarchy.Count * parent.GetSummaryCount(allReportObject);
                            continue;
                        }
                    }
                    else
                    {
                        parentCount = hierarchy.Count;
                        continue;
                    }
                }
                count += parentCount;
            }
            return count;
        }

        public bool IsKomplekt(IEnumerable<ReportObject> allReportObject, int idRootObject, ReportObject currentParent = null )
        {
            var hierarchyParents = currentParent != null ? Hierarchy.Where(t => t.Parent != null && t.Parent.Id == currentParent.Id) : Hierarchy;
            var isKomplekt = false;
            foreach (var hierarchy in hierarchyParents)
            {
                foreach (var parent in allReportObject)
                {
                    if (hierarchy.Parent != null)
                    {
                        if (hierarchy.Parent.Id == parent.Id)
                        {
                            if ((hierarchy.Parent.Type == TypeObjects.Komplekt && hierarchy.Parent.Id != idRootObject) || (Type == TypeObjects.Komplekt && Id != idRootObject))
                            {
                                return true;
                            }
                            else
                            {
                                isKomplekt = parent.IsKomplekt(allReportObject, idRootObject);
                            }
                        }
                    }
                    else
                    {
                        if (Type == TypeObjects.Komplekt)
                        {
                            return true;
                        }
                        continue;
                    }
                }
            }
            return isKomplekt;
        }

        public  double GetSummaryCountOnKomplekt(IEnumerable<ReportObject> allReportObject, int idRootObject, List<ReportObject> branches)
        {
            var count = 0.0;

            foreach (var hierarchy in Hierarchy)
            {
                var parentCount = 0.0;
                foreach (var parent in allReportObject)
                {       
                    if (hierarchy.Parent != null)
                    {
                        if(hierarchy.Parent.Id == parent.Id || (hierarchy.Parent.Name == parent.Name && hierarchy.Parent.Denotation == parent.Denotation))
                        {     
                            if (branches.Any(t => t.IsKomplekt(allReportObject, idRootObject, parent)))
                            {
                                branches.Add(parent);
                                parentCount = hierarchy.Count * parent.GetSummaryCountOnKomplekt(allReportObject, idRootObject, branches);
                                continue;
                            }
                        }
                    }
                    else
                    {
                        parentCount = hierarchy.Count;
                        continue;
                    }
                }  
                count += parentCount;
            }
            return count;
        }

        public bool IsContains(List<ReportObject> reportObjects)
        {
            var commonObject = reportObjects.Where(t =>
            t.Name == Name &&
            t.Denotation == Denotation &&
            t.Code == Code &&
            t.Count == Count &&
            t.FirstUse == FirstUse &&
            t.Format == Format &&
            t.Type == Type &&
            t.Hierarchy.First().BomSection == Hierarchy.First().BomSection &&
            t.Hierarchy.First().Count == Hierarchy.First().Count &&
            t.Hierarchy.First().Position == Hierarchy.First().Position &&
            t.Hierarchy.First().Remark == Hierarchy.First().Remark &&
            t.Hierarchy.First().MeasureUnit == Hierarchy.First().MeasureUnit &&
            t.Hierarchy.First().Zone == Hierarchy.First().Zone).FirstOrDefault();

            return commonObject != null ? true : false;
        }
    }
}
