using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.Model.BuyProducts
{
    public class SettingsBuyProducts
    {
        public bool IsAddModify;
        public string NumberModify;
        public string NumberDocument;
        public DateTime DateModify;
        public string ListNovName;
        public string ListZamName;
        public List<int> PagesZam = new List<int>();
        public List<int> PagesNew = new List<int>();
        public ReportSettings MainSettings = new ReportSettings();

        //Установка настроек для "Добавить изменения"
        public void SetSettingsModifyDate(
        bool isAddModify,
        string numberModify,
        string numberDocument,
        DateTime dateModify,
        string listZamName,
        string listZam,
        string listNovName,
        string listNov)
        {
            if (isAddModify)
            {
                IsAddModify = isAddModify;
                NumberModify = numberModify != string.Empty ? numberModify : string.Empty;
                NumberDocument = numberDocument != string.Empty ? numberDocument : string.Empty;
                DateModify = (dateModify != null && dateModify != DateTime.MinValue) ? dateModify : DateTime.MinValue;

                if (listZam != string.Empty)
                {
                    ListZamName = listZamName;
                    try
                    {
                        PagesZam.AddRange(GetPages(listZam));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Некорректная запись для листов замены! Информация о заменяемых листах не будет добавлена\r\n" + ex,
                            "Вниманий!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                if (listNov != string.Empty)
                {
                    ListNovName = listNovName;
                    try
                    {
                        PagesNew.AddRange(GetPages(listNov));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Некорректная запись для новых листов! Информация о новых листах не будет добавлена\r\n" + ex,
                            "Вниманий!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private List<int> GetPages(string pagesString)
        {
            var pages = new List<int>();

            Regex regexDigitalOne = new Regex(@"\d{1,}");
            Regex regexDigital = new Regex(@"(?<=)\d{1,}");
            Regex regexDigitalTwo = new Regex(@"\d{1,}(-|\.{3})\d{1,}");

            foreach (Match match in regexDigitalTwo.Matches(pagesString))
            {
                var matchDigit = regexDigital.Matches(match.Value.ToString())[0].Value + " " + regexDigital.Matches(match.Value.ToString())[1].Value;
                var beginPages = Convert.ToInt32(regexDigital.Matches(match.Value.ToString())[0].Value);
                var endPages = Convert.ToInt32(regexDigital.Matches(match.Value.ToString())[1].Value);

                for (int i = beginPages; i <= endPages; i++)
                {
                    pages.Add(i);
                }
                pagesString = pagesString.Replace(match.Value.ToString(), "");
            }

            foreach (Match match in regexDigitalOne.Matches(pagesString))
            {
                pages.Add(Convert.ToInt32(match.Value.ToString()));
            }

            return pages;
        }
    }
}
