using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.Specification_2_113;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using TFlex;
using TFlex.DOCs.Model.References.Files;
using TFlex.Drawing;
using TFlex.Model;
using TFlex.Model.Model2D;
using TFlex.Reporting;

namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    public class CreateCadDocumentBySpec_2_113
    {
        private readonly int CountRowFirstPage = 26;
        private readonly int CountRowSecondPage = 32;
        public CreateCadDocumentBySpec_2_113(IReportGenerationContext context, List<RowFormSpecification_2_113> reportObjects, SettingsSpecification_2_113 settings, IndicationForm indicationForm)
        {
            try
            {
                indicationForm.WriteToLog("Запись данных в CAD-документ");
                var cadDocument = GetCadDocument(context);
                if (cadDocument == null)
                {
                    return;
                }
                FillCadDocument(reportObjects, cadDocument, settings, indicationForm);
                System.Diagnostics.Process.Start(context.ReportFilePath);
            }
            catch (Exception e)
            {
                System.Windows.Forms.MessageBox.Show(e.ToString(), "Ошибка",
                                                     System.Windows.Forms.MessageBoxButtons.OK,
                                                     System.Windows.Forms.MessageBoxIcon.Error);
            }
        }


        void FillCadDocument(List<RowFormSpecification_2_113> reportObjects, Document cadDocument, SettingsSpecification_2_113 settings, IndicationForm indicationForm)
        {
            cadDocument.BeginChanges("Формирование отчета");
            var textTable = GetSpecificationTextTable(cadDocument);

            // Начало редактирования чертежа
            textTable.BeginEdit();

            // Заполнение таблицы
            Table table = textTable.GetTableByIndex(0);
            var prewType = string.Empty;
            int i = 0;
            foreach (var record in reportObjects)
            {
                i++;
                indicationForm.WriteToLog("Запись " + i + " строки");
                InsertRow(textTable, table, record);//, indicationForm, prewType, cadDocument.GetPages().Count, settings);
               // prewType = record.Type;
            }
            // Завершение редактирования чертежа
            textTable.EndEdit();

            // Добавление "форматок"
            AddPageForms(cadDocument, settings);

            cadDocument.EndChanges();

            cadDocument.Save();
            cadDocument.Close();
        }
        void InsertRow(ParagraphText parText, Table table, RowFormSpecification_2_113 row)
        {
            table.InsertRows(1, (uint)(table.CellCount - 1), Table.InsertProperties.After);
            uint newCellsCount = (uint)table.CellCount;
            uint columnsCount = (uint)table.ColumnCount;

            InsertTableText(table, newCellsCount - columnsCount, 0, parText, row.Format);
            InsertTableText(table, newCellsCount - columnsCount + 1, 0, parText, row.Zone);
            InsertTableText(table, newCellsCount - columnsCount + 2, 0, parText, row.Position);
            InsertTableText(table, newCellsCount - columnsCount + 3, 0, parText, row.Denotation);
            string name = row.Name.Text.Replace('*', '\x00d7'); // Замена звездочки на крестик
            CellFromSpecification_2_113 nameCell = new CellFromSpecification_2_113(name, row.Name.Underlining, row.Name.Align);
            InsertTableText(table, newCellsCount - columnsCount + 4, 0, parText, nameCell);
            InsertTableText(table, newCellsCount - columnsCount + 5, 0, parText, row.Count);

            CharFormat noteCharFormat = parText.CharacterFormat;
            //***
            noteCharFormat.FontName = "T-FLEX Type B";
            table.InsertText(newCellsCount - columnsCount + 6, 0, row.Note.Text, noteCharFormat);
            if (row.NoteSuperscriptSymbol != null)
            {
                CharFormat cf = parText.CharacterFormat;
                cf.VertOffset = 1.5;
                cf.FontSize = 2.5;
                table.InsertText(newCellsCount - columnsCount + 7, 0, row.NoteSuperscriptSymbol, cf);
            }
        }

        void InsertTableText(Table table, uint cell, uint pos, ParagraphText parText, CellFromSpecification_2_113 text)
        {
            InsertTableText(table, cell, pos, parText, text, null);
        }

        void InsertTableText(Table table, uint cell, uint pos, ParagraphText parText, CellFromSpecification_2_113 text,
            string superscriptNote)
        {
            CharFormat ch = parText.CharacterFormat;
            ch.FontSize = 3.5;
            if (text.Underlining == CellFromSpecification_2_113.UnderliningFormat.Underlined)
                ch.isUnderline = true;

            table.SetSelection(cell, cell);

            ParaFormat pf = parText.ParagraphFormat;
            if (text.Align == CellFromSpecification_2_113.AlignFormat.Left)
            {
                pf.HorJustification = ParaFormat.Just.Left;
            }
            if (text.Align == CellFromSpecification_2_113.AlignFormat.Center)
            {
                pf.HorJustification = ParaFormat.Just.Center;
            }
            else if (text.Align == CellFromSpecification_2_113.AlignFormat.Right)
            {
                pf.HorJustification = ParaFormat.Just.Right;
            }
            parText.ParagraphFormat = pf;

            table.InsertText(cell, 0, text.Text, ch);
        }

        private ParagraphText GetSpecificationTextTable(Document document)
        {
            ParagraphText textTable = null;

            foreach (Text text in document.Texts)
            {
                if (text == null)
                    continue;

                if (text.Name == "$TextTablePg1")
                    textTable = text as ParagraphText;

                if (textTable != null)
                    break;
            }

            if (textTable == null)
                throw new ApplicationException(
                    "На чертеже не найден объект $TextTablePg1");

            return textTable;
        }

        private Document GetCadDocument(IReportGenerationContext context)
        {
            //Инициализация API CAD
            var applicationSessionSetup =
                new ApplicationSessionSetup
                {
                    Enable3D = true,
                    ReadOnly = false,
                    PromptToSaveModifiedDocuments = false,
                    EnableMacros = true,
                    EnableDOCs = true,
                    DOCsAPIVersion = ApplicationSessionSetup.DOCsVersion.Version12,
                    ProtectionLicense = ApplicationSessionSetup.License.TFlexDOCs
                };


            if (!Application.InitSession(applicationSessionSetup))
            {
                return null;
            }
            Application.FileLinksAutoRefresh = Application.FileLinksRefreshMode.DoNotRefresh;     //Инициализация API CAD 

            context.CopyTemplateFile();  //Создаем копию шаблона   
            return Application.OpenDocument(context.ReportFilePath);
        }

        /// Добавление форм в виде фгарментов. Заполнение переменных фрагментов.
        private void AddPageForms(Document cadDocument, SettingsSpecification_2_113 settings)
        {
            FileReference fileReference = new FileReference();

            FileLink titulFormLink = null;
            FileLink firstPageFormLink = null;
            FileLink otherPageFormLink = null;
            FileLink regListFormLink = null;

            int pageNumber = settings.FirstPageNumber - 1;
            
            var changeLogPageName = settings.IsAddChangeLogPage ? (new Page(cadDocument)).Name : string.Empty;
            var titulPageName = settings.IsAddTitulList ? (new Page(cadDocument)).Name : string.Empty;


            foreach (Page page in cadDocument.GetPages())
            {
                ++pageNumber;
                if (page.PageType != PageType.Normal)
                {
                    continue;
                }
                //Вставка титульного листа
                var link = (page.Name == titulPageName) ? SetFileLink(cadDocument, fileReference, Settings.PathToTemplates + Settings.TitulGost2_105Name, ref titulFormLink) :
                    // вставка формы 1 в виде фрагмента
                    (page.Name == "Страница 1") ? SetFileLink(cadDocument, fileReference, Settings.PathToTemplates + Settings.Form1Gost2_106Name, ref firstPageFormLink) :
                    // вставка листа регистрации изменений
                    (page.Name == changeLogPageName) ? SetFileLink(cadDocument, fileReference, Settings.PathToTemplates + Settings.ChangelogGost2_503Name, ref regListFormLink) :
                    // вставка формы 1а в виде фрагмента
                    (page.Name.StartsWith("Страница")) ? SetFileLink(cadDocument, fileReference, Settings.PathToTemplates + Settings.Form1aGost2_106Name, ref otherPageFormLink) :
                    null;

                page.Rectangle = new Rectangle(0, 0, 210, 297);

                Fragment formFragment = new Fragment(link);
                formFragment.Page = page;

                // задание значений переменных фрагмента
                foreach (FragmentVariableValue variable in formFragment.VariableValues)
                {
                    var textValues = variable.Name switch
                    {
                        "$goev" => settings.ChiefDesigner,
                        "$vpmo" => settings.MilitaryChief,
                        "$vpmochief" => settings.IsMilitaryChief ? "СОГЛАСОВАНО\n\nНачальник 454 ВП МО РФ" : string.Empty,
                        "$vpmochiefDate" => settings.YearMake,
                        "$vpmoVisa" => settings.IsVPMO ? "ВП МО РФ" : string.Empty,
                        "$technolog" => settings.Technologist,
                        "$otd45" => settings.Department45 != string.Empty ? settings.Department45 : ".",
                        "$nachbrig" => settings.ChiefTeam,
                        "$year" => settings.YearMake,
                        "$oboznach" => settings.Denotation,
                        "$naimen1" => settings.Name,
                        "$list" => cadDocument.GetPages().Count == 1 ? "-" : pageNumber.ToString(),
                        "$listov" => settings.IsAddTitulList ? (cadDocument.Pages.Count + settings.FirstPageNumber - 2).ToString() : (cadDocument.Pages.Count + settings.FirstPageNumber - 1).ToString(),
                        "$per_prim" => settings.FirstUse,
                        "$razrab" => settings.DesignedBy,
                        "$prover" => settings.ControlledBy,
                        "$n_contr" => settings.NControlBy,
                        "$utverd" => settings.ApprovedBy,
                        "$sidebar_text" => GetSidebarText(settings),
                        "$created_date" => DateTime.Now.ToString(Settings.DateTimeFormat),
                        "$lit1" => (settings.Litera != null && settings.Litera.Length > 0) ? settings.Litera[0].ToString() : string.Empty,
                        "$lit2" => (settings.Litera != null && settings.Litera.Length > 1) ? settings.Litera[1].ToString() : string.Empty,
                        "$lit3" => (settings.Litera != null && settings.Litera.Length > 2) ? settings.Litera[2].ToString() : string.Empty,
                        "$izm2" => (settings.IsAddModify && (settings.PagesNew.Contains(pageNumber) || settings.PagesZam.Contains(pageNumber))) ? settings.NumberModify : string.Empty,
                        "$ido2" => (settings.IsAddModify && (settings.PagesNew.Contains(pageNumber) || settings.PagesZam.Contains(pageNumber))) ? settings.NumberDocument : string.Empty,
                        "$il2" => (settings.IsAddModify && settings.PagesNew.Contains(pageNumber)) ? settings.ListNovName : (settings.IsAddModify && settings.PagesNew.Contains(pageNumber)) ? settings.ListZamName : string.Empty,
                        "$idata2" => (settings.IsAddModify && (settings.PagesNew.Contains(pageNumber) || settings.PagesZam.Contains(pageNumber))) ? settings.DateModify.ToShortDateString() : string.Empty,
                        _=>""
                    };
                    if (textValues.Trim() != string.Empty)
                    {
                        variable.TextValue = textValues;
                    }
                }
            }
        }     

        string GetSidebarText(SettingsSpecification_2_113 settings)
        {
            string text = String.Format("{0}               {1}     {2}               {3}     {4}               {5}",
                settings.SidebarSignHeader1, settings.SidebarSignName1,
                settings.SidebarSignHeader2, settings.SidebarSignName2,
                settings.SidebarSignHeader3, settings.SidebarSignName3);
            return text.Trim();
        }

        private FileLink SetFileLink(Document cadDocument, FileReference fileReference, string path, ref FileLink fileLink)
        {
            if (fileLink == null)
            {
                var fileObject = fileReference.FindByRelativePath(path);
                fileObject.GetHeadRevision(); //Загружаем последнюю версию в рабочую папку клиента

                fileLink = new FileLink(cadDocument, fileObject.LocalPath, true);
            }
            return fileLink;
        }

        internal sealed class Settings
        {
            public static readonly string PathToTemplates = @"Служебные файлы\Шаблоны отчётов\Спецификация ГОСТ 2.113 (ЕСКД)\";
            public static readonly string TitulGost2_105Name = "Титульный лист ГОСТ 2.105-95.grb";
            public static readonly string Form1Gost2_106Name = "Спецификация форма 1 ГОСТ 2.106-96.grb";
            public static readonly string Form1aGost2_106Name = "Спецификация форма 1а ГОСТ 2.106-96.grb";
            public static readonly string ChangelogGost2_503Name = "Лист регистрации изменений ГОСТ 2.503.grb";
            public static readonly string DateTimeFormat = "d.MM.yyyy H:mm:ss";
            public static readonly string AttributesObjectName = "Спецификация вариант А ГОСТ 2.113";
        }
    }
}
