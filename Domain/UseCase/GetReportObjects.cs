using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;
using TFlex.DOCs.Model.References.Nomenclature;
using TFlex.DOCs.Model.Search;
using TFlex.DOCs.References.PhysicalStructure;

namespace Globus.Docs.UniversalReports.Domain.UseCase
{

    public class GetReportObjects
    {
        public Dictionary <KeyValuePair<ReportObject, int>,IEnumerable<ReportObject>> Objects = new Dictionary<KeyValuePair<ReportObject, int>, IEnumerable<ReportObject>>();
        public GetReportObjects(ReportSettings settings, IndicationForm indicationForm)
        {
            indicationForm.WriteToLog("Загрузка объектов...");
            var refCatalog = ServerGateway.Connection.ReferenceCatalog;
            // В зависимости от справочника refObject получаем данные
            foreach (var obj in settings.ObjectstIdWithCount)
            {
                var settingsObject = ((object)obj.Key);

                if (settingsObject is ReferenceObject)
                {
                    var refObject = (ReferenceObject)settingsObject;

                    if (refObject.Reference.Id == refCatalog.Find(Guids.Номенклатура.RefId).Id)
                    {
                        var reportObjectWithCount = new KeyValuePair<ReportObject, int>(new ReportObject((NomenclatureReferenceObject)refObject, settings),obj.Value);

                        Objects.Add(reportObjectWithCount, GetObjectsByNomenclature((NomenclatureObject)refObject, settings, indicationForm));

                        if (settings.IsAddMake)
                        {
                            foreach (var make in ((NomenclatureObject)refObject).GetVersions().Where(t => t.SystemFields.Id != refObject.SystemFields.Id))
                            {
                                var makeObject = new KeyValuePair<object, int>(make, obj.Value);
                                var makeReportObjectWithCount = new KeyValuePair<ReportObject, int>(new ReportObject(make, settings), obj.Value);

                                Objects.Add(makeReportObjectWithCount, GetObjectsByNomenclature(make, settings, indicationForm));
                            }
                        }
                    }
                    else if (refObject.Reference.Id == refCatalog.Find(Guids.ФизическаяСтруктураИзделий.RefId).Id)
                    {
                        var reportObjectWithCount = new KeyValuePair<ReportObject, int>(new ReportObject((StructureElementObject)refObject, settings), obj.Value);
                        Objects.Add(reportObjectWithCount, GetObjectsByPhysicalStructure((StructureElementObject)refObject, settings, indicationForm));
                        if (settings.IsAddMake)
                        {
                            GetMakes((StructureElementObject)refObject, settings, obj.Value, indicationForm);
                        }
                    }
                }
            }
        }

        private Dictionary<KeyValuePair<object, int>, IEnumerable<ReportObject>> GetMakes(StructureElementObject structureElementObject, ReportSettings settings, int countRootObject, IndicationForm indicationForm)
        {
            if (settings.IsAddMake)
            {
                var objects = new Dictionary<KeyValuePair<object, int>, IEnumerable<ReportObject>>();
                var structureElementReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.ФизическаяСтруктураИзделий.RefId);
                //Возможные обозначения
                List<string> makes = GetSupposedMakes(structureElementObject);
                //Получаем все исполнения объекта из справочника физическая структура изделий
                var filter = new Filter(structureElementReferenceInfo);
                filter.Terms.AddTerm("[" + Guids.ФизическаяСтруктураИзделий.Поля.Обозначение + "]", ComparisonOperator.IsOneOf, makes);
                var makesStructureElementObject = structureElementObject.Reference.Find(filter);

                if (makesStructureElementObject.Count > 0)
                {
                    foreach (StructureElementObject make in makesStructureElementObject)
                    {
                        var makeObject = new KeyValuePair<ReportObject, int>(new ReportObject(make, settings), countRootObject);
                        Objects.Add(makeObject, GetObjectsByPhysicalStructure(make, settings, indicationForm));
                    }
                }

                return objects;
            }
            return null;
        }

        private static List<string> GetSupposedMakes(StructureElementObject structureElementObject)
        {
            var makes = new List<string>();
            var denotation = structureElementObject[Guids.ФизическаяСтруктураИзделий.Поля.Обозначение].GetString().Trim();

            for (int i = 1; i < 100; i++)
            {
                if (i < 10)
                {
                    makes.Add(denotation + "-0" + i);
                }
                else
                {
                    makes.Add(denotation + "-" + i);
                }
            }
            for (int i = 1; i < 1000; i++)
            {
                if (i < 10)
                {
                    makes.Add(denotation + "-00" + i);
                }
                else
                {
                    if (i < 100)
                    {
                        makes.Add(denotation + "-0" + i);
                    }
                    else
                    {
                        makes.Add(denotation + "-" + i);
                    }
                }
            }

            return makes;
        }

        private List<ReportObject> GetObjectsByNomenclature(ReferenceObject nomObject, ReportSettings settings, IndicationForm indicationForm)
        {
            var beginDate = DateTime.Now;
            IEnumerable<ReportObject> objects = null;

            if (settings.ExpansionNodes)
            {
                nomObject.Reference.LoadSettings.AddAllParameters();
                indicationForm.WriteToLog("Получение иерархии для " + nomObject);
                var hierarchyLinks = nomObject.Children.RecursiveLoadHierarchyLinks().Select(t => (NomenclatureHierarchyLink)t);
                indicationForm.WriteToLog("Поиск дублированных объектов");
                objects = hierarchyLinks.Select(t => new ReportObject(t, settings, hierarchyLinks.Where(p => p.ChildObject == t.ParentObject).FirstOrDefault())).Where(t => !string.IsNullOrEmpty(t.Name));
            }
            else
            {
                indicationForm.WriteToLog("Получение первого уровня объектов для " + nomObject);
                // Поскольку t.GetParentLink(nomObject) выдает только первый объект (если в дочерних объектах 2 объекта с одинкаовым id), разделяем children на 2 списка 
                var children = nomObject.Children;
                var childrenOneEntrance = children.Where(t => children.Count(ch => ch.SystemFields.Id == t.SystemFields.Id) == 1);
                var childrenManyEntrances = children.Except(childrenOneEntrance).Distinct();

                objects = childrenOneEntrance.Select(t => new ReportObject((NomenclatureHierarchyLink)t.GetParentLink(nomObject), settings));

                var obj2 = new List<ReportObject>();

                foreach (var child in childrenManyEntrances)
                {
                    foreach (NomenclatureHierarchyLink nhl in child.Parents.GetHierarchyLinks().Where(t=>t.ParentObjectId == nomObject.SystemFields.Id))
                    {
                        obj2.Add(new ReportObject(nhl, settings));
                    }
                }

                objects = objects.Concat(obj2);
            }

            if (settings.SumDublicate)
            {
                indicationForm.WriteToLog("Вычисление количества для считанных объектов");
                var objectsWithSumDublicates = objects.GroupBy(t => t.Id).Select(g => new ReportObject(g.Select(r => r))).ToList();
                objectsWithSumDublicates.ForEach(t => t.Count = t.GetSummaryCount(objectsWithSumDublicates));             
                return objectsWithSumDublicates;
            }
            else
            {
                if (settings.SumDublicateKomplekts)
                {
                    indicationForm.WriteToLog("Вычисление количества для считанных объектов");
                    var objectsWithSumDublicates = objects.GroupBy(t => t.Id).Select(g => new ReportObject(g.Select(r => r))).ToList();
                    foreach (var obj in objectsWithSumDublicates)
                    {
                        //var count = obj.GetSummaryCount(objectsWithSumDublicates, nomObject.SystemFields.Id);
                        foreach (var entrance in obj.Hierarchy)
                        {
                            if (entrance.Parent != null && (entrance.Parent.CountOnDevice == 0 || entrance.Parent.CountOnKomplekt == 0))
                            {
                                var findedEntrance = objectsWithSumDublicates.FirstOrDefault(t => t.Id == entrance.Parent.Id);
                                if (findedEntrance != null)
                                {
                                    if (findedEntrance.CountOnDevice != 0)
                                    {
                                        entrance.Parent.CountOnDevice = findedEntrance.CountOnDevice;
                                    }
                                    else
                                    {
                                        findedEntrance.CountOnDevice = findedEntrance.GetSummaryCount(objectsWithSumDublicates);
                                        entrance.Parent.CountOnDevice = findedEntrance.CountOnDevice;
                                    }

                                    if (findedEntrance.CountOnKomplekt != 0)
                                    {
                                        entrance.Parent.CountOnKomplekt = findedEntrance.CountOnKomplekt;
                                    }
                                    else
                                    {
                                        if (findedEntrance.IsKomplekt(objectsWithSumDublicates, nomObject.SystemFields.Id))
                                        {
                                            var branches = new List<ReportObject> { findedEntrance };
                                            findedEntrance.CountOnKomplekt = findedEntrance.GetSummaryCountOnKomplekt(objectsWithSumDublicates, nomObject.SystemFields.Id, branches);
                                            entrance.Parent.CountOnKomplekt = findedEntrance.CountOnKomplekt;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    foreach (var obj in objectsWithSumDublicates)
                    {
                        foreach (var entrance in obj.Hierarchy)
                        {
                            if (entrance.Parent != null && entrance.Parent.CountOnKomplekt != 0)
                            {
                                entrance.Parent.CountOnDevice -= entrance.Parent.CountOnKomplekt;
                            }
                        }
                    }
                    return objectsWithSumDublicates;
                }
                else
                {
                    return objects.ToList();
                }
            }    
        }

        private List<ReportObject> GetObjectsByPhysicalStructure(StructureElementObject structureElementObject, ReportSettings settings, IndicationForm indicationForm)
        {
            var rootObject = new ReportObject(structureElementObject, settings);
            IEnumerable<ReportObject> objects = null;

            if (settings.ExpansionNodes)
            {
                indicationForm.WriteToLog("Получение иерархии для " + structureElementObject);
                objects = GetAllChildrenPhysicalStructureObject(structureElementObject, settings);
            }
            else
            {
                indicationForm.WriteToLog("Получение первого уровня объектов для " + structureElementObject);
                objects = structureElementObject.Children.Select(t=> new ReportObject((StructureElementObject)t, settings)); 
            }
            if (settings.SumDublicate)
            {
                indicationForm.WriteToLog("Вычисление количества для считанных объектов");
                var objectsWithSumDublicates = objects.GroupBy(t => new { t.Name, t.Denotation }).Select(g => new ReportObject(g.Select(r => r))).ToList();
                objectsWithSumDublicates.ToList().ForEach(t => t.Count = t.GetSummaryCount(objectsWithSumDublicates));
                return objectsWithSumDublicates.ToList();
            }
            else
            {
                return objects.ToList();
            }
        }

        private List<ReportObject> GetAllChildrenPhysicalStructureObject(StructureElementObject psObject, ReportSettings settings)
        {
            List<ReportObject> allChildren = new List<ReportObject>();

            foreach (StructureElementObject child in psObject.Children)
            {
                allChildren.Add(new ReportObject(child, settings, psObject));

                if (child.HasChildren)
                {                   
                    allChildren.AddRange(GetAllChildrenPhysicalStructureObject(child, settings));
                }
            }
            return allChildren;
        }
    }
}
