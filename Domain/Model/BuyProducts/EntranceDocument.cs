using Globus.Docs.UniversalReports.Data;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.Model.BuyProducts
{
    public class EntranceDocument
    {
        public string Denotation { get; }
        public double CountOnDevice { get; }
        public double CountOnKomplekt { get; }
        public double SummaryCount { get;  }
        public EntranceDocument(ReportObject sourceReportObject, ReportObject reportObject, List<ReportObject> allReportObject, int idRootObject)
        {
         //   Denotation = reportObject.Denotation;
         ////   var count = GetCount(sourceReportObject, allReportObject, idRootObject);

         //   if (reportObject.Denotation == "БФМИ.685521.007-01")
         //   {
         //       MessageBox.Show("2121212 " + count.колвоНаКомплект);
         //   }

         //   CountOnKomplekt = count.колвоНаКомплект;
         //   CountOnDevice = count.колвоНаИзделие;
         //   SummaryCount = CountOnKomplekt + CountOnDevice;

            //if (IsKomplekt(sourceReportObject, allReportObject, idRootObject))
            //{
            //    CountOnKomplekt = GetCount(sourceReportObject, allReportObject, idRootObject, true);
            //    CountOnDevice = count - CountOnKomplekt;
            //    SummaryCount = CountOnDevice + CountOnKomplekt;
            //}
            //else
            //{
            //    CountOnDevice = count;
            //    SummaryCount = count;
            //    CountOnKomplekt = 0;
            //}
        }

        //private (double колвоНаИзделие, double колвоНаКомплект) GetCount(ReportObject sourceReportObject, List<ReportObject> allReportObject, int idRootObject)
        //{
        //    var колвоНаИзделие = 0.0;
        //    var колвоНаКомплект = 0.0;
        //    foreach (var hierarchy in sourceReportObject.Hierarchy)
        //    {
        //        var parentКолвоНаИзделие = 0.0;
        //        var parentКолвоНаКомплект = 0.0;

        //        foreach (var parent in allReportObject)
        //        {
        //            if (hierarchy.Parent != null)
        //            {
        //                if (hierarchy.Parent.Id == parent.Id)
        //                {
        //                    var count = GetCount(parent, allReportObject, idRootObject);
        //                    if (hierarchy.Parent.Type == TypeObjects.Komplekt && hierarchy.Parent.Id != idRootObject)
        //                    {
        //                        parentКолвоНаКомплект = hierarchy.Count * (count.колвоНаИзделие + count.колвоНаКомплект);
        //                        if (sourceReportObject.Name == "Гнездо Г 4,0 Ч ГОСТ 24733-81"
        //                            || sourceReportObject.Denotation == "БФМИ.685521.007-01"
        //                            || hierarchy.Parent.Denotation == "БФМИ.685521.007-01")
        //                        {
        //                            MessageBox.Show($"parent {hierarchy.Parent.Name} {hierarchy.Parent.Denotation}  repObj {sourceReportObject.Name} {sourceReportObject.Denotation}" +
        //                                $"\r\nна изделие {count.колвоНаИзделие}  на комплект {count.колвоНаКомплект} count {hierarchy.Count}\r\n" +
        //                                $"{parentКолвоНаКомплект}");
        //                        }
                                
        //                    }
        //                    else
        //                    {
        //                        parentКолвоНаИзделие = hierarchy.Count * count.колвоНаИзделие;
        //                    }
        //                    continue;
        //                }
        //            }
        //            else
        //            {
        //                parentКолвоНаИзделие = hierarchy.Count; 
        //                continue;
        //            }
        //        }
        //        колвоНаИзделие += parentКолвоНаИзделие;
        //        колвоНаКомплект += parentКолвоНаКомплект;
        //    }
        //    return (колвоНаИзделие, колвоНаКомплект);
        //}
        

        //private double GetCount(ReportObject reportObject, List<ReportObject> allReportObject, int idRootObject, bool komplekt = false)
        //{
        //    var count = 0.0;
        //    foreach (var hierarchy in reportObject.Hierarchy)
        //    {
        //        var parentCount = 1.0;
        //        foreach (var parent in allReportObject)
        //        {
        //            if (hierarchy.Parent != null)
        //            {
        //                if (hierarchy.Parent.Id == parent.Id)
        //                {
        //                   // if (hierarchy.Parent.Type != TypeObjects.Komplekt || hierarchy.Parent.Id == idRootObject)

        //                    if (komplekt)
        //                    {
        //                        if ((hierarchy.Parent.Type == TypeObjects.Komplekt || reportObject.Type == TypeObjects.Komplekt) && hierarchy.Parent.Id != idRootObject)
        //                        {
        //                            parentCount = hierarchy.Count * GetCount(parent, allReportObject, idRootObject, komplekt);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        parentCount = hierarchy.Count * GetCount(parent, allReportObject, idRootObject);
        //                    }
        //                    continue;
        //                }
        //            }
        //            else
        //            {
        //                parentCount = hierarchy.Count;
        //                continue;
        //            }
        //        }
        //        count += parentCount;
        //    }
        //    return count;
        //}

        private bool IsKomplekt(ReportObject reportObject, List<ReportObject> allReportObject, int idRootObject)
        {
            foreach (var hierarchy in reportObject.Hierarchy)
            {
                foreach (var parent in allReportObject)
                {
                    if (hierarchy.Parent != null)
                    {
                        if (hierarchy.Parent.Id == parent.Id)
                        {
                            if (hierarchy.Parent.Type == TypeObjects.Komplekt && hierarchy.Parent.Id != idRootObject)
                            {
                                return true;
                            }
                            else
                            {
                                return IsKomplekt(parent, allReportObject, idRootObject);
                            }
                        }
                    }
                    else
                    {
                        continue;
                    }
                }
            }
            return false;
        }
    }
}
