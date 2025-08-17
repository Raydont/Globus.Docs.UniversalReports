using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.Specification_2_113;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    /// <summary>
    /// Строка таблицы спецификации по форме 1, 1а ГОСТ 2.106
    /// </summary>
    public class RowFormSpecification_2_113
    {
        public RowFormSpecification_2_113(CellFromSpecification_2_113 format, CellFromSpecification_2_113 zone, CellFromSpecification_2_113 position,
            CellFromSpecification_2_113 designation, CellFromSpecification_2_113 name, CellFromSpecification_2_113 count, CellFromSpecification_2_113 note)
            : this(format, zone, position, designation, name, count, note, null)
        {
        }

        public RowFormSpecification_2_113(CellFromSpecification_2_113 format, CellFromSpecification_2_113 zone, CellFromSpecification_2_113 position,
            CellFromSpecification_2_113 designation, CellFromSpecification_2_113 name, CellFromSpecification_2_113 count, CellFromSpecification_2_113 note,
            string noteSuperscriptSymbol)
        {
            Format = format;
            Zone = zone;
            Position = position;
            Denotation = designation;
            Name = name;
            Count = count;
            Note = note;
            NoteSuperscriptSymbol = noteSuperscriptSymbol;
        }

        public RowFormSpecification_2_113()
        {
            Format = CellFromSpecification_2_113.Empty;
            Zone = CellFromSpecification_2_113.Empty; 
            Position = CellFromSpecification_2_113.Empty; 
            Denotation = CellFromSpecification_2_113.Empty; 
            Name = CellFromSpecification_2_113.Empty; 
            Count = CellFromSpecification_2_113.Empty; 
            Note = CellFromSpecification_2_113.Empty; 
            NoteSuperscriptSymbol = string.Empty; 
        }

        public RowFormSpecification_2_113(CellFromSpecification_2_113 designation, CellFromSpecification_2_113 name)
            : this(CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty,
            designation, name,
            CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty)
        {
        }

        public override string ToString()
        {
            return String.Format(
                "|{0}|{1}|{2}|{3}|{4}|{5}|{6}|",
                Format.Text, Zone.Text, Position.Text, Denotation.Text,
                Name.Text, Count.Text,
                Note.Text + (NoteSuperscriptSymbol == null ? "" : NoteSuperscriptSymbol));
        }

        /**
         * Форматирование записи спецификации, заключающееся в разбивке значений полей на строки
         */
        public RowFormSpecification_2_113[] CreateRecord(ReportObject reportObject, SettingsSpecification_2_113 settings, ReportObject parentObject)
        {
            var textFormatter = new TextFormatterSpecification_2_113(GetSpecTableFont());
            List<RowFormSpecification_2_113> rows = new List<RowFormSpecification_2_113>();

            var name = reportObject.Name;
            var denotation = reportObject.Denotation;
            var sectionName = reportObject.Hierarchy.First().BomSection;
            var note = reportObject.Hierarchy.First().Remark;
            var zone = reportObject.Hierarchy.First().Zone.Trim().ToLower() != "мэ" ? reportObject.Hierarchy.First().Zone.Trim() : "";
            var count = reportObject.Hierarchy.First().Count.ToString();
            var positionInt = reportObject.Hierarchy.First().Position;
            var position = (positionInt != null  && positionInt != 0) ? positionInt.ToString() :  
                (positionInt != null && positionInt == 0 && settings.IsZeroToDash &&(sectionName == BomSections.OtherProducts || sectionName == BomSections.Details || sectionName == BomSections.StdProducts)) ?
                "-" : sectionName != BomSections.Assembly ? "0" : string.Empty;
            var measureUnit = reportObject.Hierarchy.First().MeasureUnit.Replace("шт", string.Empty).Replace("шт.", string.Empty).Replace("Шт", string.Empty);
            var format = reportObject.Format;
            var noteSuperscriptSymbol = string.Empty;

            // Разбивка некоторых полей на несколько строк
            string[] designationLines = textFormatter.Wrap(denotation, DesignationColumnWidth);
            //string[] nameLines = textFormatter.Wrap(name, SpecRowForm1.NameColumnWidth);
            string[] documentNameLines = null;
            string[] nameLines = null;

            if (sectionName == BomSections.Documentation || sectionName == BomSections.Komplekts)
            {
                documentNameLines = textFormatter.WrapDocument(name, NameColumnWidth);
            }

            if (sectionName == BomSections.OtherProducts || sectionName == BomSections.StdProducts || sectionName == BomSections.Assembly)
            {
                nameLines = textFormatter.Wrap(name, NameColumnWidth, sectionName);
            }
            else
            {
                if ((sectionName == BomSections.Documentation || sectionName == BomSections.Komplekts) && settings.IsFullName)
                {
                    nameLines = textFormatter.WrapFullName(denotation, documentNameLines, NameColumnWidth, settings.FullNames, settings.Denotation);
                }
                else
                {
                    nameLines = sectionName == BomSections.Materials ? textFormatter.WrapMaterial(name, note, NameColumnWidth) : textFormatter.Wrap(name, NameColumnWidth);

                    if ((sectionName == BomSections.Documentation) && !settings.IsFullName)
                    {
                        nameLines = textFormatter.WrapNotFullName(documentNameLines, NameColumnWidth, settings.Name);
                    }
                    if (sectionName == BomSections.Komplekts)
                    {
                        nameLines = textFormatter.WrapNotFullNameKomplekt(documentNameLines, NameColumnWidth, settings.Name);
                    }
                }
            }

            var noteLines = sectionName switch
            {
                BomSections.OtherProducts => textFormatter.WrapNote(note, NoteColumnWidthOI),
                BomSections.Materials => textFormatter.Wrap(note, NoteColumnWidth).Where(t => !nameLines.Contains(t)).ToArray(),
                _ => textFormatter.Wrap(note, NoteColumnWidth)
            };

            if ((sectionName == BomSections.Details) || (sectionName == BomSections.StdProducts))
            {
                nameLines = textFormatter.WrapForWorkPiece(nameLines, name, note, NameColumnWidth);

                if (note.ToLower().Contains("заготовка"))
                {
                    noteLines = new string[0];
                }
            }

            // Положение записи в графе Кол.
            int countLineNumber = (nameLines.Length == 0) ? 0 : (nameLines.Length - 1);
            // Формирование текста примечания на основе единицы измерения,
            // обозначения на схеме и собственно примечания
            if (!string.IsNullOrEmpty(measureUnit))
            {
                string unitAndRefdes = "";
                if (!string.IsNullOrEmpty(measureUnit))
                {
                    unitAndRefdes += measureUnit;
                }
                // Задана единица измерения или обозначение на схеме
                List<string> fullNoteLines = new List<string>();


                // Строки примечания помещаются под строкой, где должны разместиться
                // единица измерения количества и обозначение на схеме
                while (fullNoteLines.Count < countLineNumber)
                {
                    fullNoteLines.Add("");
                }
                fullNoteLines.Add(unitAndRefdes);
                fullNoteLines.AddRange(noteLines);
                noteLines = fullNoteLines.ToArray();
            }
            else
            {
                // Задана единица измерения или обозначение на схеме
                List<string> fullNoteLines = new List<string>();

                //***
                if ((sectionName == BomSections.Documentation) || (sectionName == BomSections.Komplekts))
                {
                    fullNoteLines.AddRange(noteLines);
                    while (fullNoteLines.Count < countLineNumber)
                    {
                        fullNoteLines.Add("");
                    }
                }
                else
                {
                    while (fullNoteLines.Count < countLineNumber)
                    {
                        fullNoteLines.Add("");
                    }
                    fullNoteLines.AddRange(noteLines);
                }
                noteLines = fullNoteLines.ToArray();
            }

            List<int> countLines = new List<int>
            {
                noteLines != null ? noteLines.Where(t=>!string.IsNullOrWhiteSpace(t)).Count() : 0,
                designationLines != null ? designationLines.Where(t=>!string.IsNullOrWhiteSpace(t)).Count() : 0,
                nameLines != null ? nameLines.Where(t=>!string.IsNullOrWhiteSpace(t)).Count() : 0,
                sectionName == BomSections.Assembly || sectionName == BomSections.OtherProducts || sectionName == BomSections.StdProducts || sectionName == BomSections.Materials ? 
                (nameLines.Count() + noteLines.Where(t=>!string.IsNullOrWhiteSpace(t)).Count() - 1) : 0
            };

            for(int i = 0; i < countLines.Max(); i++)
            {
                CellFromSpecification_2_113 formatCell = rows.Count == 0 ? new CellFromSpecification_2_113(format, CellFromSpecification_2_113.AlignFormat.Center) : CellFromSpecification_2_113.Empty;
                CellFromSpecification_2_113 zoneCell = rows.Count == 0 ? new CellFromSpecification_2_113(zone, CellFromSpecification_2_113.AlignFormat.Center) : CellFromSpecification_2_113.Empty;
                CellFromSpecification_2_113 positionCell = rows.Count == 0 ?
                    new CellFromSpecification_2_113(position != null && (sectionName != BomSections.Documentation && sectionName != BomSections.Complex && sectionName != BomSections.Components && sectionName != BomSections.Komplekts) ?
                    position.ToString() : string.Empty, CellFromSpecification_2_113.AlignFormat.Center) :
                    CellFromSpecification_2_113.Empty;
                CellFromSpecification_2_113 designationCell = rows.Count < designationLines.Length ? new CellFromSpecification_2_113(designationLines[rows.Count]) : CellFromSpecification_2_113.Empty;
                CellFromSpecification_2_113 nameCell = rows.Count < nameLines.Length ? new CellFromSpecification_2_113(nameLines[rows.Count]) : CellFromSpecification_2_113.Empty;
                CellFromSpecification_2_113 countCell = (rows.Count == 0 && reportObject.Type == TypeObjects.Komplekt) || (rows.Count == nameLines.Length - 1 && sectionName != BomSections.Documentation && sectionName != BomSections.Complex && sectionName != BomSections.Components && sectionName != BomSections.Komplekts) ?
                    new CellFromSpecification_2_113(count, CellFromSpecification_2_113.AlignFormat.Center) : CellFromSpecification_2_113.Empty;
                CellFromSpecification_2_113 noteCell = rows.Count < noteLines.Length ? new CellFromSpecification_2_113(noteLines[rows.Count]) : CellFromSpecification_2_113.Empty;
                var rowNoteSuperscriptSymbol = string.Empty;

                rowNoteSuperscriptSymbol = SelectFirstUse(reportObject, rows, sectionName, countLineNumber, parentObject == null ? settings.Denotation : parentObject.Denotation);

                // Создание строки таблицы
                RowFormSpecification_2_113 row = new RowFormSpecification_2_113(formatCell, zoneCell, positionCell,
                                                    designationCell, nameCell, countCell, noteCell, rowNoteSuperscriptSymbol);
                rows.Add(row);
            }

            return rows.ToArray();
        }

        private static string SelectFirstUse(ReportObject reportObject, List<RowFormSpecification_2_113> rows, string sectionName, int countLineNumber, string firstUse)
        {
            return sectionName switch
            {
                BomSections.Assembly => rows.Count != countLineNumber ? null : reportObject.FirstUse == firstUse ? "0" : "1",
                BomSections.Details => rows.Count != countLineNumber ? null : reportObject.FirstUse == firstUse ? "0" : "1",
                _ => rows.Count == 0 && reportObject.Type == TypeObjects.Komplekt ? (reportObject.FirstUse == firstUse ? "0" : "1") : null
            };
        }

        static readonly RowFormSpecification_2_113 _empty = new RowFormSpecification_2_113(
            CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty,
            CellFromSpecification_2_113.Empty, CellFromSpecification_2_113.Empty);

        Font GetSpecTableFont()
        {
            return new Font("T-FLEX Type B", 3.5f, GraphicsUnit.Millimeter);
        }

        public static RowFormSpecification_2_113 Empty { get; }
        public CellFromSpecification_2_113 Format { get; }
        public CellFromSpecification_2_113 Zone { get; }
        public CellFromSpecification_2_113 Position { get; }
        public CellFromSpecification_2_113 Denotation { get; }
        public CellFromSpecification_2_113 Name { get; }
        public CellFromSpecification_2_113 Count { get; }
        public CellFromSpecification_2_113 Note { get; }
        public string NoteSuperscriptSymbol { get; }
        public static float FormatColumnWidth 
        {
            get { return 6f; }
        }
        public static float ZoneColumnWidth
        {
            get { return 6f; }
        }
        public static float PositionColumnWidth
        {
            get { return 8f; }
        }
        public static float DesignationColumnWidth
        {
            get { return 70f; }
        }
        public static float NameColumnWidth
        {
            get { return 65f; }
        }
        public static float CountColumnWidth
        {
            get { return 10f; }
        }
        public static float NoteColumnWidth
        {
            get
            {
                // В этой графе используется более узкий шрифт T-FLEX Type A
                return 29f;
            }
        }
        public static float NoteColumnWidthOI
        {
            get
            {
                return 30f;
            }
        }
    }
}
