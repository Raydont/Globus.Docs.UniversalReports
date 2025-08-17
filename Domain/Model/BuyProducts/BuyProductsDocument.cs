using Globus.Docs.UniversalReports.Presentation.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Globus.Docs.UniversalReports.Domain.Model.BuyProducts
{
    public class BuyProductsDocument
    {
        private const string docCodeRegEx = @"\s(?<code>\w+\.([0-9]+\.)+\s?[-|\w|/]*)$";
        private const string docCodeRegTUEnd = @"(\S+)?\s?(МТУ|ТУ|ПС)+((\/)?[0-9]{0,3})?(\s|$)?(?:\)[$\n])?";
        private const string docCodeRegTUStart = @"\s(ТУ-У|ТУ|ГОСТ)\s?[\w+\.-]+";
        private ReportObject reportObject;
        private string наименование;
        private string обозначениеНаПоставку;
        private string кодПродукции;
        public BuyProductsDocument(ReportObject repObj)
        {
            string naimenovanie = repObj.Name;
            string denotation = repObj.Denotation;
            string productCode = repObj.CodeRcp;
            обозначениеНаПоставку = string.Empty;
            наименование = naimenovanie;
            reportObject = repObj;

            var matchОбозначениеНаПоставку = Regex.Match(naimenovanie, docCodeRegTUStart);
            if (matchОбозначениеНаПоставку.Success)
            {
                обозначениеНаПоставку = matchОбозначениеНаПоставку.Value;
                наименование = naimenovanie.Replace(matchОбозначениеНаПоставку.Value, string.Empty).Trim();
            }

            var matchНаименования = Regex.Match(наименование, docCodeRegEx);
            if (matchНаименования.Success)
            {
                обозначениеНаПоставку = обозначениеНаПоставку + matchНаименования.Groups["code"].Value;
                наименование = наименование.Replace(matchНаименования.Value, string.Empty).Trim();
            }
            var matchОбозначениеНаПоставку2 = Regex.Match(наименование, docCodeRegTUEnd);
            if (matchОбозначениеНаПоставку2.Success)
            {
                обозначениеНаПоставку = обозначениеНаПоставку + matchОбозначениеНаПоставку2.Value;
                наименование = наименование.Replace(matchОбозначениеНаПоставку2.Value, string.Empty).Trim();
            }

            наименование = string.IsNullOrEmpty(denotation) ? наименование : наименование + ' ' + denotation;
            обозначениеНаПоставку = обозначениеНаПоставку.Trim();
            кодПродукции = productCode;
        }

        public string НаименованиеГруппы
        {
            get { return Regex.Match(наименование, @"^(\S{2,}(\s+(?:[А-Я]{1})?[а-яё]{2,}(?=\s|$))*)").Value; }
        }

        public string Наименование
        {
            get { return наименование; }
        }
        public string ОбозначениеНаПоставку
        {
            get { return обозначениеНаПоставку; }
        }
        public string КодПродукции
        {
            get { return кодПродукции; }
        }

        public ReportObject Source
        {
            get { return reportObject; }
        }
    }
}
