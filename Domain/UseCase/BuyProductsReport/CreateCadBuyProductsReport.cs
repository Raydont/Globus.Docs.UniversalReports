using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.BuyProducts;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System;
using System.Linq;
using System.Windows.Forms;
using TFlex;
using TFlex.DOCs.Model.References;
using TFlex.Model;
using TFlex.Model.Model2D;
using TFlex.Reporting;
using Application = TFlex.Application;

namespace Globus.Docs.UniversalReports.Domain.UseCase.BuyProductsReport
{
    public class CreateCadBuyProductsReport
    {
        public CreateCadBuyProductsReport(IReportGenerationContext context, DataBuyProductReport data, SettingsBuyProducts settings, IndicationForm indicationForm)
        {
            try
            {
                indicationForm.WriteToLog("Запись данных в CAD-документ");
                var cadDocument = GetCadDocument(context);
                if (cadDocument == null)
                {
                    return;
                }
                FillCadDocument(data, cadDocument, settings, indicationForm);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString(), "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void FillCadDocument(DataBuyProductReport data, Document cadDocument, SettingsBuyProducts settings, IndicationForm indicationForm)
        {
            cadDocument.BeginChanges("Формирование отчета");
            var textTable = GetSpecificationTextTable(cadDocument);

            // Начало редактирования чертежа
            textTable.BeginEdit();

            // Заполнение таблицы
            Table table = textTable.GetTableByIndex(0);
            int i = 0;
            foreach (var row in data.Rows)
            {
                i++;
                if (row.Наименование.Text != string.Empty)
                {
                    indicationForm.WriteToLog("Запись " + row.Наименование);
                }
                InsertRow(textTable, table, row, i);
            }
            textTable.EndEdit();

            AddPageForms(cadDocument, settings);

            cadDocument.EndChanges();
            cadDocument.Save();
            cadDocument.Close();
        }

        void InsertRow(ParagraphText parText, Table table, RowFormBuyProductsReport row, int numberRow)
        {
            if (numberRow != 1)
            {
                table.InsertRows(1, (uint)(table.CellCount - 1), Table.InsertProperties.After);
            }
            uint newCellsCount = (uint)table.CellCount;
            uint columnsCount = (uint)table.ColumnCount;

            InsertTableText(table, newCellsCount - columnsCount, parText, row.Наименование);
            InsertTableText(table, newCellsCount - columnsCount + 1, parText, row.КодОкп);
            InsertTableText(table, newCellsCount - columnsCount + 2, parText, row.ОбозначениеНаПоставку);
            InsertTableText(table, newCellsCount - columnsCount + 4, parText, row.КудаВходит);
            InsertTableText(table, newCellsCount - columnsCount + 5, parText, row.КолвоНаИзделие);
            InsertTableText(table, newCellsCount - columnsCount + 6, parText, row.КолвоВКомплекты);
            InsertTableText(table, newCellsCount - columnsCount + 8, parText, row.КолвоВсего);

            var noteCharFormat = parText.CharacterFormat;
            noteCharFormat.FontName = "T-FLEX Type B"; 
        }

        void InsertTableText(Table table, uint cell, ParagraphText parText, CellCad text)
        {
            CharFormat ch = parText.CharacterFormat;
            ch.FontSize = 2.5;
            if (text.Underlining == CellCad.UnderliningFormat.Underlined)
                ch.isUnderline = true;

            table.SetSelection(cell, cell);

            ParaFormat pf = parText.ParagraphFormat;
            if (text.Align == CellCad.AlignFormat.Left)
            {
                pf.HorJustification = ParaFormat.Just.Left;
            }
            if (text.Align == CellCad.AlignFormat.Center)
            {
                pf.HorJustification = ParaFormat.Just.Center;
            }
            else if (text.Align == CellCad.AlignFormat.Right)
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

                if (text.Name == "$data_table")
                    textTable = text as ParagraphText;

                if (textTable != null)
                    break;
            }

            if (textTable == null)
                throw new ApplicationException(
                    "На чертеже не найден объект $data_table");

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
        private void AddPageForms(Document cadDocument, SettingsBuyProducts settings)
        {
            int pageNumber = 1;

            foreach (Fragment fragment in cadDocument.GetPages().First().Document.GetFragments())
            {
                ++pageNumber;
                foreach (FragmentVariableValue variable in fragment.GetVariables())
                {
                    var textValues = variable.Name switch
                    {
                        "$oboznach" => variable.TextValue = ((ReferenceObject)settings.MainSettings.ObjectstIdWithCount.Keys.ToList().First())[Guids.Номенклатура.Поля.Обозначение].ToString(),
                        "$naimen1" => variable.TextValue = ((ReferenceObject)settings.MainSettings.ObjectstIdWithCount.Keys.ToList().First())[Guids.Номенклатура.Поля.Наименование].ToString(),
                        "$izm2" => (settings.IsAddModify && (settings.PagesNew.Contains(pageNumber) || settings.PagesZam.Contains(pageNumber))) ? settings.NumberModify : string.Empty,
                        "$ido2" => (settings.IsAddModify && (settings.PagesNew.Contains(pageNumber) || settings.PagesZam.Contains(pageNumber))) ? settings.NumberDocument : string.Empty,
                        "$il2" => (settings.IsAddModify && settings.PagesNew.Contains(pageNumber)) ? settings.ListNovName : (settings.IsAddModify && settings.PagesZam.Contains(pageNumber)) ? settings.ListZamName : string.Empty,
                        "$idata2" => (settings.IsAddModify && (settings.PagesNew.Contains(pageNumber) || settings.PagesZam.Contains(pageNumber))) ? settings.DateModify.ToShortDateString() : string.Empty,
                        _ => ""
                    };
                    if (textValues.Trim() != string.Empty)
                    {
                        variable.TextValue = textValues;
                    }
                }
            }
            return;
        }
    }
}
