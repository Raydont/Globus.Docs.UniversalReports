using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

namespace Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution
{
    public class SortSupplyItems
    {
        public List<ReportObject> GetSortedGroup1(List<ReportObject> reportObjects)
        {
            var sortReportObjects = new List<ReportObject>();
            //Регулярное выражение для выявления номиналов 
            string namePattern = @"(?<=(\w{1,})\s{1,})\S{1,}\s{1,}\S{1,}";
            var regexName = new Regex(namePattern);

            var reportObjectsMx = reportObjects.Where(t => t.Name.ToLower().Contains("микросхема")).OrderBy(t => t.Name).ToList();
            sortReportObjects.AddRange(reportObjectsMx);
            var remainingReportObjects = reportObjects.Where(t => !reportObjectsMx.Any(r => r.Id == t.Id))
                .OrderBy(t => regexName.Match(t.Name).Value.ToString()).
                 ThenBy(t => t.Name).ToList();
            sortReportObjects.AddRange(remainingReportObjects);

            return sortReportObjects;
        }

        public List<ReportObject> GetSortedGroup2(List<ReportObject> reportObjects)
        {
            var sortReportObjects = new List<ReportObject>();
            //Регулярное выражение для выявления номиналов 
            string nomianalPattern = @"(?<=-)((\d+)[.,]?\d*)(?=\s?(пФ|мкФ|Ом|кОм|МОм|/))";
            var regexNominal = new Regex(nomianalPattern);

            //Регулярное выражение для выявление типов
            string typePattern = @"(?<=(Конденсатор|Резистор)\s).*(?=-\d+[.,/]?\d*\s?(пФ|мкФ|Ом|кОм|МОм))";
            var regexType = new Regex(typePattern);

            //Регулярное выражение для выделения размерности
            string sizePattern = @"(мкФ|пФ|Ом|кОм|МОм)";
            var regexSize = new Regex(sizePattern);

            //Записываем объекты без типа в наименовании
            var reportObjectsWithOutNameType = reportObjects.Where(t => !regexType.Match(t.Name).Success).OrderBy(t => t.Name).ToList();
            sortReportObjects.AddRange(reportObjectsWithOutNameType);
            var remainingReportObjects = reportObjects.Where(t => !reportObjectsWithOutNameType.Any(r => r.Id == t.Id))
                .OrderBy(t => regexType.Match(t.Name).Value.ToString()).
                ThenBy(t => GetOrderSize(regexSize.Match(t.Name).Value.ToString())).
                ThenBy(t => Convert.ToDouble(regexNominal.Match(t.Name).Value.ToString().
                Replace(",", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator).
                Replace(".", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator))).ToList();
            sortReportObjects.AddRange(remainingReportObjects);

            return sortReportObjects;
        }

        public List<ReportObject> GetSortedGroup3(List<ReportObject> reportObjects)
        {
            var sortReportObjects = new List<ReportObject>();
            //Регулярное выражение для выявления номиналов 
            string nomianalPattern = @"(?<=-)((\d+)[.,]?\d*)(?=\s?(пФ|мкФ|Ом|кОм|МОм|/))";
            var regexNominal = new Regex(nomianalPattern);

            //Регулярное выражение для выявление типов
            string typePattern = @"(?<=(Резистор|Блок|Набор резисторов|Терморезистор|Поглотитель|Варистор)\s).*(?=-\d+[.,/]?\d*\s?(пФ|мкФ|Ом|кОм|МОм))";
            var regexType = new Regex(typePattern);

            //Регулярное выражение для выделения размерности
            string sizePattern = @"(мкФ|пФ|Ом|кОм|МОм)";
            var regexSize = new Regex(sizePattern);

            //Регулярное выражение для выделения буквы А,Б,В,С
            string letterPattern = @"(?<=(-1,0-|-1.0-))(А|A|Б|В|B|C|С)\s";
            var regexLetter = new Regex(letterPattern);

            //Записываем объекты без типа в наименовании
            var reportObjectsWithOutNameType = reportObjects.Where(t => !regexType.Match(t.Name).Success).OrderBy(t => t.Name).ToList();
            sortReportObjects.AddRange(reportObjectsWithOutNameType);
            var remainingReportObjects = reportObjects.Where(t => !reportObjectsWithOutNameType.Any(r => r.Id == t.Id))
                .OrderBy(t => regexType.Match(t.Name).Value.ToString()).
                ThenBy(t => GetOrderLetter(regexLetter.Match(t.Name).Value.ToString().Trim())).
                ThenBy(t => GetOrderSize(regexSize.Match(t.Name).Value.ToString())).
                ThenBy(t => Convert.ToDouble(regexNominal.Match(t.Name).Value.ToString().
                Replace(",", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator).
                Replace(".", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator))).ToList();
            sortReportObjects.AddRange(remainingReportObjects);

            return sortReportObjects;
        }

        private int GetOrderSize(string size)
        {
            return size.ToLower().Trim() switch
            {
                "oм" => 0,
                "ом" => 0,
                "om" => 0,
                "оm" => 0,
                "ком" => 1,
                "мом" => 2,
                "пф" => 1,
                "мкф" => 2,
                _ => 0
            };
        }

        public int GetOrderLetter(string letter)
        {
            return letter switch
            {
                "c" => 1,
                "с" => 1,
                _ => 0
            };
        }
    }
}
