using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.Specification_2_113;
using Globus.Docs.UniversalReports.Presentation.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    public class DataFormSpecification_2_113
    {
        TextFormatterSpecification_2_113 _textFormatter;

        // Строки таблицы
        public List<RowFormSpecification_2_113> Rows = new List<RowFormSpecification_2_113>();

        readonly int firstPageRows = 25; // Всего 26 строк, но одна пустая в форматке уже имеется
        readonly int otherPageRows = 32;

        public DataFormSpecification_2_113( 
            List<ReportObject> commonPart, 
            Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>> varPart, 
            SettingsSpecification_2_113 settings, 
            IndicationForm indicationForm)
        {
            if (varPart.Values.Sum(t=>t.Count) == 0)
            {
                // Если объект без исполнения
                CreatePartRows(commonPart, settings, indicationForm, null);

                if (varPart.Count > 1)
                {
                    AddDifferenceByAssemblyDrawingHeader();
                }
            }
            else
            {
                //Формирование постоянной части
                CreatePartRows(commonPart, settings, indicationForm, null);

                //Формирование переменной части
                bool firstVarPart = true;
                Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>> writedvarPart = new Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>>();

                AddVariablePartHeader();
                bool isVariablePart = true;

                foreach (var variableMake in varPart.OrderBy(t=>t.Key.Key.Denotation))
                {
                  //  MessageBox.Show("1 " + variableMake.Key.Key.ToString());
                    if (!firstVarPart)
                    {
                        NewPage();
                    }

                    AddMakeHeader(variableMake.Key.Key);

                    if (variableMake.Value.Count == 0)
                    {
                        // Текущее исполнение не имеет переменной части.
                        AddHeaderAndFinishPage("Отсутствуют");
                    }
                    else
                    {
                        var denotationWritedMake = string.Empty;
                        // Поиск идентичных записаннных переменных частей 
                      //  MessageBox.Show("2 " +  string.Join("\r\n\r\n", writedvarPart.Select(t=>t.Key.Key.ToString() + ":\r\n" + string.Join("\r\n", t.Value.Select(t=>t.ToString())))));
                        foreach (var reportObjects in writedvarPart)
                        {
                            if (variableMake.Value.All(v => v.IsContains(reportObjects.Value)) && reportObjects.Value.Count == variableMake.Value.Count)
                            {
                                denotationWritedMake = reportObjects.Key.Key.Denotation;
                                //MessageBox.Show(variableMake.Key.Key.Denotation + "\r\n" + string.Join("\r\n", variableMake.Value.Select(t => t.ToString())) + "\r\n\r\n\r\n" + reportObjects.Key.Key.Denotation + "\r\n" + string.Join("\r\n", reportObjects.Value.Select(t => t.ToString())));
                                break;
                            }
                        }

                        if (denotationWritedMake != string.Empty)
                        {
                            // Обнаружено выведенное ранее исполнение с идентичной переменной частью.
                            AddHeaderAndFinishPage("Также как для " + denotationWritedMake);
                        }
                        else
                        {
                            // Переменные данные исполнения
                            CreatePartRows(variableMake.Value, settings, indicationForm, variableMake.Key.Key, isVariablePart);
                        }
                    }
                   // MessageBox.Show("3 " + variableMake.Key.Key.ToString());
                    writedvarPart.Add(variableMake.Key , variableMake.Value);
                    firstVarPart = false;
                }
            }
        }

        private void CreatePartRows(List<ReportObject> reportObjectsPart, SettingsSpecification_2_113 settings, IndicationForm indicationForm, ReportObject parentObject,  bool isVariablePart = false)
        {
            var partReportObjectsWithME = reportObjectsPart.Where(t => t.Hierarchy.Any(z => z.Zone.Contains("МЭ")));
            var partReportObjectsWithOutME = reportObjectsPart.Where(t => !partReportObjectsWithME.Contains(t));

            if (partReportObjectsWithME.Count() == 0)
            {
                // Создание спецификации без раздела "Устанавливают по БФМИ... МЭ"
                CreateRows(reportObjectsPart, settings, indicationForm, parentObject, isVariablePart);
            }
            else
            {
                CreateRows(partReportObjectsWithOutME.ToList(), settings, indicationForm, parentObject, isVariablePart);

                NewPage();
                AddEmptyRow();

                AddHeader("Устанавливают по");
                AddHeader(settings.Denotation + " МЭ");
                AddEmptyRow();

                CreateRows(partReportObjectsWithME.ToList(), settings, indicationForm, parentObject, true);
            }
        }

        private void CreateRows(List<ReportObject> reportObjects, SettingsSpecification_2_113 settings, IndicationForm indicationForm, ReportObject parentObject,  bool isVariablePart = false)
        {
            var prewBomSection = string.Empty;
            var firstSection = true;
            foreach (var reportObject in reportObjects)
            {
                indicationForm.WriteToLog("Добавление " + reportObject.Name + " " + reportObject.Denotation);

                var sectionName = reportObject.Hierarchy.First().BomSection;

                if (prewBomSection != sectionName)
                {
                    CreateHeaderWithEmptyRows(sectionName, settings, isVariablePart && firstSection);
                    prewBomSection = sectionName;
                }

                CreateDataRowsWithEmptyRows(settings, reportObject, parentObject);
                firstSection = false;
            }
        }

        //Метод, включающий в постоянную часть объекты со словом "(Заготовка)", если такие объекты с похожим БФМИ уже присутствуют в переменной части
      /*  public void DeletePreparation(List<SpecDocument> specDocumentsList, SpecDocumentCollection varDocs)
        {

            // Регулярное выражение для обозначений заготовок и соответствующих им элементам в переменной части
            string denotationPrep = @"^(?<o>[А-Я]{4})\.(?<g2>[0-9]{6}).";
            Regex regexDenotation = new Regex(denotationPrep);
            Match matchDoc;
            Match matchMakeDoc;

            int countNamePrep = 0;


            foreach (SpecDocument doc in specDocumentsList)
            {
                if (doc.Name.Contains("(Заготовка)"))
                {
                    countNamePrep = doc.Name.IndexOf(" ");
                    matchDoc = regexDenotation.Match(doc.Designation);

                    for (int j = 0; j < varDocs.Count - 1; j++)
                    {

                        matchMakeDoc = regexDenotation.Match(varDocs[j].Designation);
                        if (countNamePrep > 0)
                            // Если совпадают первые части обозначений
                            if ((matchDoc.Value == matchMakeDoc.Value) &&
                            // И к этому объекту не было уже приписана заготовка из постоянной части
                            (varDocs[j].AddDocMake == false) &&
                            // И наименование до пробела постоянной части (без слова заготовка) совпадает с наименованием из переменной части 
                            (doc.Name.Substring(0, countNamePrep) == varDocs[j].Name.Substring(0, countNamePrep)))
                            {
                                // То добавляем объект из постоянной части в переменную
                                varDocs[j].AddDocMake = true;

                                SpecDocument spDoc = varDocs[j];
                                varDocs[j] = doc;

                                for (int i = j + 1; i < varDocs.Count; i++)
                                {
                                    SpecDocument spDoc2 = varDocs[i];
                                    varDocs[i] = spDoc;
                                    spDoc = spDoc2;
                                }
                                varDocs.Add(spDoc);


                                break;
                            }
                    }


                }
            }


        }*/

        private void CreateDataRowsWithEmptyRows(SettingsSpecification_2_113 settings, ReportObject reportObject, ReportObject parentObject)
        {
            AddEmptyRowsOrFinishCurrentPage(settings.CountEmptyLinesBefore);

            //Создаем строки с данными
            var rowForSpec = new RowFormSpecification_2_113();
            // Первую строку страницы оставляем без записи
            if (CurrentPageRows == 0)
            {
                AddEmptyRow();
            }
            // Последнюю строку страницы оставляем без записи
            if (CurrentPageAvialableRows == 1)
            {
                AddEmptyRows(2);
            }

            var dataRows = rowForSpec.CreateRecord(reportObject, settings, parentObject);

            // Не допускаем разнесение одной записи на несколько страниц
            if (CurrentPageAvialableRows - dataRows.Count() <= 0)
            {
                AddEmptyRowsOrFinishCurrentPage(dataRows.Count());
                AddEmptyRow();
            }
            Rows.AddRange(dataRows);

            AddEmptyRowsOrFinishCurrentPage(settings.CountEmptyLinesAfter);
        }


        Font GetSpecTableFont()
        {
            return new Font("T-FLEX Type B", 3.5f, GraphicsUnit.Millimeter);
        }

        public void Add(RowFormSpecification_2_113 row)
        {
            Rows.Add(row);
        }

        public void Add(RowFormSpecification_2_113[] rows)
        {
            foreach (RowFormSpecification_2_113 row in rows)
            {
                Add(row);
            }
        }

        public void AddEmptyRow()
        {
            Add(new RowFormSpecification_2_113());
        }

        public void AddEmptyRows(int count)
        {
            for (int i = 0; i < count; ++i)
            {
                AddEmptyRow();
            }
        }

        public void AddEmptyRowsOrFinishCurrentPage(int count)
        {
            for (int i = 0; i < count; ++i)
            {
                if (AtTopOfPage())
                {
                    break;
                }
                AddEmptyRow();
            }
        }


        public void NewPage()
        {
            while (!AtTopOfPage())
            {
                AddEmptyRow();
            }
        }


        public RowFormSpecification_2_113[] GetRows()
        {
            return Rows.ToArray();
        }

        int GetPageTopRowIndex(int page)
        {
            return (page == 0) ? 0 : firstPageRows + otherPageRows * (page - 1);    
        }

        int GetPageRowCapacity(int page)
        {
            return page == 0 ? firstPageRows : otherPageRows;
        }

        public RowFormSpecification_2_113[] GetRows(int page)
        {
            int topRowIndex = GetPageTopRowIndex(page);
            int capacity = GetPageRowCapacity(page);
            int count = (topRowIndex + capacity > Rows.Count) ? Rows.Count - topRowIndex : capacity;

            return Rows.GetRange(topRowIndex, count).ToArray();
        }

        public bool AtTopOfPage()
        {
            return (Rows.Count < firstPageRows) ? (Rows.Count == 0) : ((Rows.Count - firstPageRows) % otherPageRows == 0);
        }
        public int TotalPageNumber
        {
            get
            {
                return Rows.Count <= firstPageRows ? 1 : (Rows.Count - firstPageRows) / otherPageRows + 1;
            }
        }

        public int CurrentPageAvialableRows
        {
            get
            {
                return (Rows.Count < firstPageRows) ? (firstPageRows - Rows.Count) : (otherPageRows - (Rows.Count - firstPageRows) % otherPageRows);
            }
        }

        public int CurrentPageRows
        {
            get
            {
                return (Rows.Count < firstPageRows) ? Rows.Count : ((Rows.Count - firstPageRows) % otherPageRows);
            }
        }

        public void CreateHeaderWithEmptyRows(string section, SettingsSpecification_2_113 settings, bool isVariablePart = false)
        {
            if (!isVariablePart)
            {
                NewPage();
            }

            // переход на новую страницу выполняется, если на странице
            // осталось менее 10 пустых строк
            if (CurrentPageAvialableRows < 10)
            {
                NewPage();
            }

            if (Rows.Count >= firstPageRows && !isVariablePart)
            {
                AddEmptyRow();
            }

            AddHeader(section);
            AddEmptyRow();

            if (section == BomSections.Komplekts && settings.IsAddSectionProgramSoft)
            {
                AddHeader("Программные изделия");
                AddEmptyRow();
            }
        }

        private void AddHeader(string sectionName, bool underline = true)
        {
            var cellUnderline = underline ? CellFromSpecification_2_113.UnderliningFormat.Underlined : CellFromSpecification_2_113.UnderliningFormat.NotUnderlined;
            var textCell = new CellFromSpecification_2_113(sectionName, cellUnderline,
                                                     CellFromSpecification_2_113.AlignFormat.Center);
            var textHeader = new RowFormSpecification_2_113(CellFromSpecification_2_113.Empty, textCell);
            Add(textHeader);
        }

        private void AddVariablePartHeader()
        {
            if (!AtTopOfPage())
                NewPage();

            AddEmptyRow();
            var varHeader = new RowFormSpecification_2_113(
                CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty,
                new CellFromSpecification_2_113("Переменные данные", CellFromSpecification_2_113.UnderliningFormat.Underlined,
                    CellFromSpecification_2_113.AlignFormat.Right),
                new CellFromSpecification_2_113("для исполнений", CellFromSpecification_2_113.UnderliningFormat.Underlined,
                    CellFromSpecification_2_113.AlignFormat.Left),
                CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty);
            Add(varHeader);
            AddEmptyRow();
        }

        private void AddOtherLookMakeSpecHeader()
        {
            Add(new RowFormSpecification_2_113(
                new CellFromSpecification_2_113("Остальное - см. ", CellFromSpecification_2_113.UnderliningFormat.Underlined,
                    CellFromSpecification_2_113.AlignFormat.Right),
                new CellFromSpecification_2_113("спецификацию исполнения", CellFromSpecification_2_113.UnderliningFormat.Underlined,
                    CellFromSpecification_2_113.AlignFormat.Left)
                ));
        }

        private void AddDifferenceByAssemblyDrawingHeader()
        {
            Add(new RowFormSpecification_2_113(
                CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty,
                new CellFromSpecification_2_113("Различие исполнений",
                    CellFromSpecification_2_113.UnderliningFormat.NotUnderlined, CellFromSpecification_2_113.AlignFormat.Right),
                new CellFromSpecification_2_113("по сборочному чертежу"),
                CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty));
            AddEmptyRow();
        }

        private void AddHeaderAndFinishPage(string value)
        {
            Add(new RowFormSpecification_2_113(
                CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty,
                new CellFromSpecification_2_113(value),
                CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty));
            AddEmptyRowsOrFinishCurrentPage(3);
        }

        protected virtual void AddMakeHeader(ReportObject reportObject)
        {
            // Пустая строка
            AddEmptyRow();

            var denotation = reportObject.Denotation.Contains("ПИ") ? reportObject.Denotation.Remove(reportObject.Denotation.IndexOf("ПИ"), 2) : reportObject.Denotation;

            AddHeader(denotation);

            var litera = string.Format("Лит. \"{0}\"", reportObject.Letter);
            AddHeader(litera, false);
            AddEmptyRow();
        }

        public TextFormatterSpecification_2_113 TextFormatter { get; }
        public string Denotation { get; }
        public string Name { get; }
        public string FirstUsedProductDesignation { get; }
        public SettingsSpecification_2_113 Settings { get; }
        public string DocumentGuid { get; }
        public string[] Litera { get; }
    }
}
