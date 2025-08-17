using Globus.Docs.UniversalReports.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;

namespace Globus.Docs.UniversalReports.Domain.Model.Specification_2_113
{
    public class SettingsSpecification_2_113
    {
        public string Name;
        public string Denotation;
        public string FirstUse;
        public string Litera;
        
        public string DesignedBy;
        public string ControlledBy;
        public string ApprovedBy;
        public string NControlBy;

        public string SidebarSignHeader1;
        public string SidebarSignName1;
        public string SidebarSignHeader2;
        public string SidebarSignName2;
        public string SidebarSignHeader3;
        public string SidebarSignName3;

        public bool IsAddTitulList;
        public string ChiefDesigner;
        public bool IsMilitaryChief;
        public string MilitaryChief;
        public string Technologist;
        public string Department45;
        public bool IsVPMO;
        public string VPMO;
        public string ChiefTeam;
        public string YearMake;

        public bool IsFullName;
        public string FullNames;
        public bool IsZeroToDash;
        public bool IsAddMake;
        public bool IsProgramDocToLower;
        public bool IsSortByAlphabet;
        public bool IsAddSectionProgramSoft;
        public bool IsSpecificationForPI;

        public int CountEmptyLinesBefore;
        public int CountEmptyLinesAfter;
        public int FirstPageNumber;
        public bool IsAddChangeLogPage;

        public bool IsAddModify;
        public string NumberModify;
        public string NumberDocument;
        public DateTime DateModify;
        public string ListNovName;
        public string ListZamName;
        public List<int> PagesZam = new List<int>();
        public List<int> PagesNew = new List<int>();

        public ReportSettings MainSettings = new ReportSettings();

        //Уставнока настроек подписей визирующих лиц
        public void SetVises(
            string designedBy, 
            string controlledBy,
            string approvedBy,
            string nControlBy,
          
            string sidebarSignHeader1,
            string sidebarSignName1,
            string sidebarSignHeader2,
            string sidebarSignName2,
            string sidebarSignHeader3,
            string sidebarSignName3)
        {
            DesignedBy = designedBy != string.Empty ? designedBy : string.Empty;
            ControlledBy = controlledBy != string.Empty ? controlledBy : string.Empty;
            ApprovedBy = approvedBy != string.Empty ? approvedBy : string.Empty;
            NControlBy = nControlBy != string.Empty ? nControlBy : string.Empty;

            SidebarSignHeader1 = sidebarSignHeader1 != string.Empty ? sidebarSignHeader1 : string.Empty;
            SidebarSignHeader2 = sidebarSignHeader2 != string.Empty ? sidebarSignHeader2 : string.Empty;
            SidebarSignHeader3 = sidebarSignHeader3 != string.Empty ? sidebarSignHeader3 : string.Empty;

            SidebarSignName1 = sidebarSignName1 != string.Empty ? sidebarSignName1 : string.Empty;
            SidebarSignName2 = sidebarSignName2 != string.Empty ? sidebarSignName2 : string.Empty;
            SidebarSignName3 = sidebarSignName3 != string.Empty ? sidebarSignName3 : string.Empty;
        }

        //Установка настроек для титульного листа
        public void SetSettingsTitulList(
            bool isAddTitulList,
            string chiefDesigner,
            bool isMilitaryChief,
            string militaryChief,
            string technologist,
            string department45,
            bool isVPMO,
            string vpmo,
            string chiefTeam, 
            string yearMake)
        {
            if (isAddTitulList)
            {
                IsAddTitulList = isAddTitulList;
                ChiefDesigner = chiefDesigner != string.Empty ? chiefDesigner : string.Empty;
                IsMilitaryChief = isMilitaryChief;
                MilitaryChief = (isMilitaryChief && militaryChief != string.Empty) ? militaryChief : string.Empty;
                Technologist = technologist != string.Empty ? technologist : string.Empty;
                Department45 = department45 != string.Empty ? department45 : string.Empty;
                VPMO = (isVPMO && vpmo != string.Empty) ? vpmo : string.Empty;
                IsVPMO = isVPMO;
                ChiefTeam = chiefTeam != string.Empty ? chiefTeam : string.Empty;
                YearMake = yearMake != string.Empty ? yearMake : string.Empty;
            }
        }

        //Установка настроек для вкладки "Добавить изменения"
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
            if(isAddModify)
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
                    catch(Exception ex)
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

        public void SetNameAndDenotation(ReferenceObject refObject)
        {
            var nomenclatureReference = ServerGateway.Connection.ReferenceCatalog.Find(Guids.Номенклатура.RefId);
            if (refObject.Reference.Id == nomenclatureReference.Id)
            {
                Name = refObject[Guids.Номенклатура.Поля.Наименование].GetString();
                Denotation = refObject[Guids.Номенклатура.Поля.Обозначение].GetString();
                FirstUse = refObject.Class.IsInherit(Guids.Номенклатура.Типы.СборочнаяЕдиница) ||
                    refObject.Class.IsInherit(Guids.Номенклатура.Типы.Комплект) ||
                    refObject.Class.IsInherit(Guids.Номенклатура.Типы.Деталь) ?
                    refObject[Guids.Номенклатура.Поля.ПервичнаяПрименяемость].GetString() : string.Empty;
                Litera = refObject[Guids.Номенклатура.Поля.Литера].GetString();
            }
            else
            {
                var phisicalStructure = ServerGateway.Connection.ReferenceCatalog.Find(Guids.ФизическаяСтруктураИзделий.RefId);
                if (refObject.Reference.Id == phisicalStructure.Id)
                {
                    Name = refObject[Guids.ФизическаяСтруктураИзделий.Поля.Наименование].GetString();
                    Denotation = refObject[Guids.ФизическаяСтруктураИзделий.Поля.Обозначение].GetString();
                    FirstUse = refObject[Guids.ФизическаяСтруктураИзделий.Поля.ПервичнаяПрименяемость].GetString();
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
              
                for (int i = beginPages; i < endPages; i++ )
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

        public void SetOtherSettings(
            bool isFullName,
            string fullNames,
            bool isAddChangeLogPage,
            bool isZeroToDash,
            bool isAddMake,
            bool isProgramDocToLower,
            bool isSortByAlphabet,
            bool isAddSectionProgramSoft,
            bool isSpecificationForPI,
            int countEmptyLinesBefore,
            int countEmptyLinesAfter,
            int firstPageNumber
            )
        {
            FullNames = (isFullName && fullNames != string.Empty) ? fullNames : string.Empty;
            IsFullName = isFullName;
            IsAddChangeLogPage = isAddChangeLogPage;
            IsZeroToDash = isZeroToDash;
            IsAddMake = isAddMake;
            IsProgramDocToLower = isProgramDocToLower;
            IsZeroToDash = isZeroToDash;
            IsSortByAlphabet = isSortByAlphabet;
            IsAddSectionProgramSoft = isAddSectionProgramSoft;
            IsSpecificationForPI = isSpecificationForPI;

            CountEmptyLinesBefore = countEmptyLinesBefore;
            CountEmptyLinesAfter = countEmptyLinesAfter;
            FirstPageNumber = firstPageNumber;
        }
    }
}
