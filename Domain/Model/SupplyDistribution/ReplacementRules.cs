using Globus.Docs.UniversalReports.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;
using TFlex.DOCs.Model.References.Nomenclature;

namespace Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution
{
    public class ReplacementRules
    {
        public ReplacementRules(ReportSettings settings, List<ReportObject> reportObjects)
        {
            var nomenclatureReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(Guids.Номенклатура.RefId);
            nomenclatureReference = nomenclatureReferenceInfo.CreateReference();
            reportSettings = settings;
            allReportObjects.AddRange(reportObjects);
        }
        private Reference nomenclatureReference;
        private ReportSettings reportSettings;
        private List<ReportObject> allReportObjects = new List<ReportObject>();
        public ReportObject ReplaceReportObject(ReportObject reportObject)
        {
            //Замена АИСТ на розетку
            if (reportObject.Denotation.Contains("АИСТ.469533.001") || reportObject.Denotation.Contains("АИСТ.469532.001"))
            {
                if (!allReportObjects.Any(t => t.Name.ToLower().Contains("розетка снп260")))
                {
                    var socket = GetSocketId(reportObject.Denotation);
                    if (socket != 0)
                    {
                         return GetNewReportObject(reportObject, socket, 0, "Добавлено, поскольку отсутствуют розетки");
                    }
                }
            }
            //Добавление магнита если устройство 1Е036
            if (reportObject.Denotation.Trim().Contains("ГН7.770.008"))
            {
                return GetNewReportObject(reportObject, GetMagnetId(), 2);
            }

            var denotationsForReplaceTbns = new List<string>()
            {
                "БФМИ.758491.006",
                "БФМИ.758491.054",
                "БФМИ.758491.077",
                "БФМИ.758491.076",
                "БФМИ.758491.078",
                "БФМИ.758491.079"
            };
            //Добавление ТБНС, если находим шайбу БФМИ.758491
            if (denotationsForReplaceTbns.Any(t => reportObject.Denotation.Contains(t)) && reportObject.Name.Contains("Шайба"))
            {
                 return GetNewReportObject(reportObject, GetPreparationIdByWasher(reportObject.Denotation));
            }

            //Добавление светофильтра
            if (reportObject.Denotation.Contains("203561") && reportObject.Name.Contains("Светофильтр"))
            {
                return GetNewReportObject(reportObject, GetOpticalFilterId());
            }
            //Добавление вилки
            if (reportObject.Denotation.Contains("ГН6.605.035-02") || reportObject.Denotation.Contains("5В55.7205.0-5"))
            {
                return GetNewReportObject(reportObject, GetForkId(), 8);
            }
            return null;
        }

        private ReportObject GetNewReportObject(ReportObject reportObject, int id, int count = 1, string remark = "")
        {
            var newReportObject = new ReportObject((NomenclatureObject)nomenclatureReference.Find(id), reportSettings);
            newReportObject.Hierarchy.AddRange(reportObject.Hierarchy.Select(t => new HierarchyReportObject(t)));
            newReportObject.Hierarchy.First().Remark = remark + "Вместо " + reportObject.Name + " " + reportObject.Denotation + "\r\n" + newReportObject.Hierarchy.First().Remark;
            newReportObject.Count = reportObject.Count * count;
            newReportObject.Hierarchy.ForEach(t => t.Count = t.Count * count);
            newReportObject.IsReplaced = true;
            reportObject.Hierarchy.First().Remark = "Не учитывать. Замена на " + newReportObject.Name + " " + newReportObject.Denotation + "\r\n" + reportObject.Hierarchy.First().Remark;
            return newReportObject;
        }

        private int GetSocketId(string denotation)
        {
            var regexMakeCell = new Regex(@"(?<=(АИСТ\.469532\.001-|АИСТ\.469533\.001-))\d{1,}");
            var make = regexMakeCell.Match(denotation).Value.ToString();

            return  make switch
            {
                //Розетка Р.СНП34-135/132=1                
                "001" => 860,
                "05" => 860,
                "10" => 860,
                "15" => 860,
                "20" => 860,
                "25" => 860,
                "30" => 860,
                "35" => 860,
                //Розетка Р.СНП34-113/132=1
                "01" => 13043,
                "06" => 13043,
                "11" => 13043,
                "16" => 13043,
                "021" => 13043,
                "26" => 13043,
                "31" => 13043,
                "36" => 13043,
                //Розетка Р.СНП34-90/132=1
                "02" => 427,
                "07" => 427,
                "12" => 427,
                "17" => 427,
                "22" => 427,
                "27" => 427,
                "32" => 427,
                "37" => 427,
                //Розетка Р.СНП34-69/132=1
                "03" => 243781,
                "08" => 243781,
                "13" => 243781,
                "18" => 243781,
                "23" => 243781,
                "28" => 243781,
                "33" => 243781,
                "38" => 243781,
                //Розетка Р.СНП34-46/132=1
                "04" => 1020,
                "09" => 1020,
                "14" => 1020,
                "19" => 1020,
                "24" => 1020,
                "29" => 1020,
                "34" => 1020,
                "39" => 1020,
                _ => 0
            };
        }

        private int GetPreparationIdByWasher(string denotation)
        {
            Regex regexMakeCell = new Regex(@"(?<=(БФМИ\.758491\.|БФМИ\.758491\.|БФМИ\.758491\.|БФМИ\.758491\.|БФМИ\.758491\.))\d{3}(-\d{1,})?");
            string make = regexMakeCell.Match(denotation).Value.ToString();

            //5573	    Заготовка -2.ТБНС, ЫРО.737.001ТУ
            //5796	    Заготовка -8.ТБНС, ЫРО.737.001ТУ
            //222554	Заготовка 3, ТБНС, ЫР0.737.001 ТУ
            //222555	Заготовка 1, ТБНС, ЫР0.737.001 ТУ
            //415083	Заготовка ТБНС11
            //415098	Заготовка ТБНС5
            //416537	Заготовка ТБНС-3
            //416538	Заготовка ТБНС-1
            //416539	Заготовка ТБНС-16
            //421156	Заготовка ТБНС-9
            //421157	Заготовка ТБНС-13 

            return make switch
            {
                "006"    => 415098,
                "006-01" => 415083,
                "006-02" => 421156,
                "006-03" => 415083,
                "006-04" => 5796,
                "006-05" => 415083,
                "006-06" => 415083,
                "006-07" => 415083,
                "006-08" => 415098,
                "006-09" => 415098,
                "054"    => 415083,
                "054-01" => 415083,
                "054-02" => 415083,
                "054-03" => 421157,
                "054-04" => 415083,
                "077"    => 416537,
                "077-01" => 5573,
                "076"    => 416539,
                "076-01" => 415083,
                "078"    => 415083,
                _        => 0
            };
        }

        private int GetMagnetId()
        {
            return 4538;
        }

        private int GetOpticalFilterId()
        {
            return 46836;
        }

        private int GetForkId()
        {
            return 9077;
        }
    }
}
