using Globus.Docs.UniversalReports.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    public class TextFormatterSpecification_2_113
    {
        Font _font;

        int _displayResolutionX;

        public TextFormatterSpecification_2_113(Font font)
        {
            _font = font;
            _displayResolutionX = GetDisplayResolutionX();
        }

        [DllImport("User32.dll")]
        static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("gdi32.dll")]
        static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        public enum DeviceCap
        {
            #region
            /// <summary>
            /// Device driver version
            /// </summary>
            DRIVERVERSION = 0,
            /// <summary>
            /// Device classification
            /// </summary>
            TECHNOLOGY = 2,
            /// <summary>
            /// Horizontal size in millimeters
            /// </summary>
            HORZSIZE = 4,
            /// <summary>
            /// Vertical size in millimeters
            /// </summary>
            VERTSIZE = 6,
            /// <summary>
            /// Horizontal width in pixels
            /// </summary>
            HORZRES = 8,
            /// <summary>
            /// Vertical height in pixels
            /// </summary>
            VERTRES = 10,
            /// <summary>
            /// Number of bits per pixel
            /// </summary>
            BITSPIXEL = 12,
            /// <summary>
            /// Number of planes
            /// </summary>
            PLANES = 14,
            /// <summary>
            /// Number of brushes the device has
            /// </summary>
            NUMBRUSHES = 16,
            /// <summary>
            /// Number of pens the device has
            /// </summary>
            NUMPENS = 18,
            /// <summary>
            /// Number of markers the device has
            /// </summary>
            NUMMARKERS = 20,
            /// <summary>
            /// Number of fonts the device has
            /// </summary>
            NUMFONTS = 22,
            /// <summary>
            /// Number of colors the device supports
            /// </summary>
            NUMCOLORS = 24,
            /// <summary>
            /// Size required for device descriptor
            /// </summary>
            PDEVICESIZE = 26,
            /// <summary>
            /// Curve capabilities
            /// </summary>
            CURVECAPS = 28,
            /// <summary>
            /// Line capabilities
            /// </summary>
            LINECAPS = 30,
            /// <summary>
            /// Polygonal capabilities
            /// </summary>
            POLYGONALCAPS = 32,
            /// <summary>
            /// Text capabilities
            /// </summary>
            TEXTCAPS = 34,
            /// <summary>
            /// Clipping capabilities
            /// </summary>
            CLIPCAPS = 36,
            /// <summary>
            /// Bitblt capabilities
            /// </summary>
            RASTERCAPS = 38,
            /// <summary>
            /// Length of the X leg
            /// </summary>
            ASPECTX = 40,
            /// <summary>
            /// Length of the Y leg
            /// </summary>
            ASPECTY = 42,
            /// <summary>
            /// Length of the hypotenuse
            /// </summary>
            ASPECTXY = 44,
            /// <summary>
            /// Shading and Blending caps
            /// </summary>
            SHADEBLENDCAPS = 45,

            /// <summary>
            /// Logical pixels inch in X
            /// </summary>
            LOGPIXELSX = 88,
            /// <summary>
            /// Logical pixels inch in Y
            /// </summary>
            LOGPIXELSY = 90,

            /// <summary>
            /// Number of entries in physical palette
            /// </summary>
            SIZEPALETTE = 104,
            /// <summary>
            /// Number of reserved entries in palette
            /// </summary>
            NUMRESERVED = 106,
            /// <summary>
            /// Actual color resolution
            /// </summary>
            COLORRES = 108,

            // Printing related DeviceCaps. These replace the appropriate Escapes
            /// <summary>
            /// Physical Width in device units
            /// </summary>
            PHYSICALWIDTH = 110,
            /// <summary>
            /// Physical Height in device units
            /// </summary>
            PHYSICALHEIGHT = 111,
            /// <summary>
            /// Physical Printable Area x margin
            /// </summary>
            PHYSICALOFFSETX = 112,
            /// <summary>
            /// Physical Printable Area y margin
            /// </summary>
            PHYSICALOFFSETY = 113,
            /// <summary>
            /// Scaling factor x
            /// </summary>
            SCALINGFACTORX = 114,
            /// <summary>
            /// Scaling factor y
            /// </summary>
            SCALINGFACTORY = 115,

            /// <summary>
            /// Current vertical refresh rate of the display device (for displays only) in Hz
            /// </summary>
            VREFRESH = 116,
            /// <summary>
            /// Horizontal width of entire desktop in pixels
            /// </summary>
            DESKTOPVERTRES = 117,
            /// <summary>
            /// Vertical height of entire desktop in pixels
            /// </summary>
            DESKTOPHORZRES = 118,
            /// <summary>
            /// Preferred blt alignment
            /// </summary>
            BLTALIGNMENT = 119
            #endregion
        }

        int GetDisplayResolutionX()
        {
            IntPtr p = GetDC(new IntPtr(0));
            int res = GetDeviceCaps(p, (int)DeviceCap.LOGPIXELSX);
            return res;
        }

        /// Коэффициент, учитывающий различие между шириной строки,
        /// определяемой в этой программе и шириной строки, получаемой в CAD
        static readonly float widthFactor = 1.5f;

        public double GetTextWidth(string text, Font font)
        {
            Size size = TextRenderer.MeasureText(text, font);
            double width = 25.4f * widthFactor * (double)size.Width / (double)_displayResolutionX;
            return width;
        }

        public string[] WrapMaterial(string text, string note, double maxWidth)
        {
            List<string> wrappedLines = new List<string>();
            Regex regexGost = new Regex(@"(?:((ГОСТ|ОСТ|ТУ)+[\s,\S]+))$");
            Regex regexNoteSize = new Regex(@"^\(?(\d\d?[,\.]?\d?\s?([мм]?)+\s?(\*|х|x)\s?\d\d?[,\.]?\d?\)?\s?[мм]+[,\.]*)");
            Regex regexWordSize = new Regex (@"(л|Л)ента шириной\s?\d*\s?мм *");

            var matchGost = regexGost.Match(text);
            if (matchGost.Success)
            {
                var gostValue = matchGost.Value.ToString();
                wrappedLines.AddRange(Wrap(text.Replace(gostValue, ""), _font, maxWidth));
                wrappedLines.Add(gostValue);

                var matchSizeLKM = regexNoteSize.Match(note);
                if (text.Contains("ЛКМ"))
                {
                    if (matchSizeLKM.Success)
                    {
                        wrappedLines.Add(matchSizeLKM.Value.ToString());
                    }
                    else
                    {
                        matchSizeLKM = regexWordSize.Match(note);
                        if (matchSizeLKM.Success)
                        {
                            wrappedLines.Add(matchSizeLKM.Value.ToString());
                        }
                    }
                }      
                return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
            }
            else
            {
                return Wrap(text, _font, maxWidth);
            } 
        }

        public string[] Wrap(string text, double maxWidth)
        {
            return Wrap(text, _font, maxWidth).Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
        }

        public string[] WrapFullName(string textDesignation, string[] text, double maxWidth, string docName, string docDenotation)
        {
            List<string> wrappedLines = new List<string>();
            int indx = text[0].IndexOf(docName, StringComparison.InvariantCultureIgnoreCase);
            // на тот случай, если имя уже разделено на несколько строк
            if (indx == -1 && text.Length > 1)
            {
                for (int i = 1; i < text.Length; i++)
                {
                    // "" потому, что есть пробелы в text
                    var firstLine = string.Join("", text.Take(i + 1).ToArray());
                    indx = firstLine.IndexOf(docName, StringComparison.InvariantCultureIgnoreCase);
                    if (indx > -1)
                    {
                        var tmp = text.Skip(i + 1).ToList();
                        tmp.Insert(0, firstLine);
                        text = tmp.ToArray();
                        break;
                    }
                }
            }
            int indxDesignation = textDesignation.IndexOf(docDenotation);

            if (indx == 0)
            {

                // Для полных наименований наименований исполнений берем полное наименование основного исполнения, добавляя к нему номер, все остальное переносим
                if ((text[0].Contains(docName + "-1")) || (text[0].Contains(docName + "-2")) || (text[0].Contains(docName + "-3"))
                    || (text[0].Contains(docName + "-4")) || (text[0].Contains(docName + "-5")) || (text[0].Contains(docName + "-6"))
                    || (text[0].Contains(docName + "-7")) || (text[0].Contains(docName + "-8")) || (text[0].Contains(docName + "-9")))
                {

                    wrappedLines.AddRange(Wrap(text[0].Substring(indx, docName.Length + 2), _font, maxWidth));
                    text[0] = text[0].Remove(indx, docName.Length + 2);
                    foreach (string t in text)
                        wrappedLines.AddRange(Wrap(t, _font, maxWidth));
                    return wrappedLines.ToArray();
                }

                text[0] = text[0].Remove(indx, docName.Length);
                wrappedLines.AddRange(Wrap(docName, _font, maxWidth));
                foreach (string t in text)
                    wrappedLines.AddRange(Wrap(t, _font, maxWidth));
                return wrappedLines.ToArray();

            }
            else
            {
                if (indxDesignation == 0)
                {
                    wrappedLines.AddRange(Wrap(docName, _font, maxWidth));
                    foreach (string t in text)
                        wrappedLines.AddRange(Wrap(t, _font, maxWidth));
                    return wrappedLines.ToArray();
                }
                else
                {
                    wrappedLines.AddRange(Wrap(docName, _font, maxWidth));

                    foreach (string t in text)
                        wrappedLines.AddRange(Wrap(t, _font, maxWidth));
                }
            }
            return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray().ToArray();

        }

        public string[] WrapNotFullName(string[] text, double maxWidth, string docName)
        {

            List<string> wrappedLines = new List<string>();
            //if (text == null || text.Count() == 0)
            //    return wrappedLines.ToArray();
            int indx = text[0].IndexOf(docName, StringComparison.InvariantCultureIgnoreCase);
            // на тот случай, если имя уже разделено на несколько строк
            if (indx == -1 && text.Length > 1)
            {
                for (int i = 1; i < text.Length; i++)
                {
                    // "" потому, что есть пробелы в text
                    var firstLine = string.Join("", text.Take(i + 1).ToArray());
                    indx = firstLine.IndexOf(docName, StringComparison.InvariantCultureIgnoreCase);
                    if (indx > -1)
                    {
                        var tmp = text.Skip(i + 1).ToList();
                        tmp.Insert(0, firstLine);
                        text = tmp.ToArray();
                        break;
                    }
                }
            }

            if (indx == 0)
            {
                text[0] = text[0].Remove(indx, docName.Length);
                foreach (string t in text)
                {
                    wrappedLines.AddRange(Wrap(t, _font, maxWidth));
                }
                return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
            }

            foreach (string t in text)
            {
                wrappedLines.AddRange(Wrap(t, _font, maxWidth));
            }

            return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
        }

        public string[] WrapNotFullNameKomplekt(string[] text, double maxWidth, string docName)
        {
            List<string> wrappedLines = new List<string>();
            int indx = text[0].IndexOf(docName, StringComparison.InvariantCultureIgnoreCase);
            if (indx == 0)
            {
                text[0] = text[0].Remove(indx, docName.Length);
            }

            foreach (string t in text.Where(w => !string.IsNullOrWhiteSpace(w)))
            {
                wrappedLines.AddRange(Wrap(t, _font, maxWidth));
            }

            return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
        }

        public string[] WrapDocument(string text, double maxWidth)
        {
            foreach (var word in DocumentsForWrap.Names)
            {
                if (text.Contains(word))
                {
                    text = text.Replace(word, "#" + word);
                }
            }

            return text.Split(new string[] { "#" }, StringSplitOptions.RemoveEmptyEntries).Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();       
        }

        //Разбиение строки примечания на подстроки
        public string[] WrapNote(string text, double maxWidth)
        {
            Regex regexThreeDots = new Regex(@"(?:\D[0-9]{1,3}[\.]{3}\D[0-9]{1,3}\,?((?=\D[0-9]{1,3}[\.]{3}\D[0-9]{1,3}\,?))?)");
            List<string> wrappedLines = new List<string>();

            var matchThreeDots = regexThreeDots.Matches(text);

            foreach (Match match in matchThreeDots)
            {
                if (match.Success)
                {
                    var beginPart = text.Remove(text.IndexOf(match.Value));

                    if (beginPart.Trim() != string.Empty)
                    {
                        text = text.Remove(0, beginPart.Length).Trim();
                        wrappedLines.AddRange(Wrap(beginPart, maxWidth));
                    }
                    wrappedLines.Add(match.Value);
                    text = text.Remove(0, match.Value.Length).Trim();
                }              
            }

            if (text.Length > 0)
            {
                if (text[0] == ',')
                {
                    text = text.Remove(0, 1);
                }
                wrappedLines.AddRange(Wrap(text, maxWidth));
            }

            if (wrappedLines.Count > 0)
            {
                return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
            }
            else
            {
                return Wrap(text, _font, maxWidth);
            }
        }

        /// Разбивка на строки по символам перевода строки \n
        string[] Wrap(string text, Font font, double maxWidth)
        {
            string[] lines = text.Split(new string[] { @"\n" }, StringSplitOptions.None);

            List<string> wrappedLines = new List<string>();
            foreach (string line in lines)
            {
                string[] wrappedBySpaces = WrapBySyllables(line, font, maxWidth);
                wrappedLines.AddRange(wrappedBySpaces);
            }
            return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
        }

        // Вставка в наименование для типов Детали и Стандартные изделия примечание с наименованием заготовки(если такое примечание есть
        public string[] WrapForWorkPiece(string[] nameLines, string text, string note, double maxWidth)
        {
            List<string> wrappedLines = new List<string>();

            if (note.ToLower().Contains("заготовка"))
            {
                wrappedLines.AddRange(Wrap("(" + note + ")", maxWidth));
                nameLines.Select(t => t.ToLower().Replace("(заготовка)", ""));
                nameLines.ToList().Add("(Заготовка)");
                return nameLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
            }
            else
            {
                return nameLines;
            }
        }

        //***
        //Разбивка наименований Прочих, Стандартных изделий и материалов на подстроки
        public string[] Wrap(string text, double maxWidth, string sectionName)
        {
            List<string> wrappedLines = new List<string>();
            var listNameOtherItems = new List<string>
                    { "Резистор", "Конденсатор", "Транзисторная матрица", "Оптопара транзисторная", "Блок трансформаторов", "Катушка индуктивности"};
            var regexBeginPart = new Regex(@"^(\S{2,}(\s+(?:[А-Я]{1})?[а-яё]{2,}(?=\s|$))*)");

            var regexEndPartOIOrSI = sectionName == BomSections.OtherProducts ? new Regex(@"(?:(\S+(\s)*ТУ)|(ТУ(\s)*\S+)|(\S+ТУ\S+))$") :
                 sectionName == BomSections.StdProducts ? new Regex(@"(?<standard>(ИСО|ГОСТ|ОСТ).+)?$") : new Regex(string.Empty);
            var matchEndPartOIOrSI = regexEndPartOIOrSI.Match(text);
            if (matchEndPartOIOrSI.Success && matchEndPartOIOrSI.Value != string.Empty)
            {
                var endPartOIOrSI = matchEndPartOIOrSI.Value;
                var remainingText = text.Replace(endPartOIOrSI, "").Trim();
                if (GetTextWidth(remainingText, _font) > maxWidth)
                {
                    var matchBeginPart = regexBeginPart.Match(remainingText);

                    if (matchBeginPart.Success)
                    {
                        var beginText = matchBeginPart.Value.Trim();

                        if (GetTextWidth(beginText, _font) > maxWidth)
                        {
                            wrappedLines.AddRange(Wrap(beginText, maxWidth));
                        }
                        else
                        {
                            wrappedLines.Add(beginText);
                        }

                        remainingText = remainingText.Remove(remainingText.IndexOf(beginText), beginText.Length).Trim();
                    }
                    if (GetTextWidth(remainingText, _font) > maxWidth + maxWidth / 4)
                    {
                        wrappedLines.AddRange(Wrap(remainingText, maxWidth));
                    }
                    else
                    {
                        wrappedLines.Add(remainingText);
                    }
                }
                else
                {
                    wrappedLines.Add(remainingText);
                }

                if (wrappedLines.Count >= 2)
                {
                    if (((GetTextWidth((wrappedLines[wrappedLines.Count - 2] + wrappedLines[wrappedLines.Count - 1]), _font)) < maxWidth + maxWidth / 4)
                        && !listNameOtherItems.Contains(wrappedLines[wrappedLines.Count - 2]))
                    {
                        wrappedLines[wrappedLines.Count - 2] = wrappedLines[wrappedLines.Count - 2] + " " + wrappedLines[wrappedLines.Count - 1];
                        wrappedLines.Remove(wrappedLines[wrappedLines.Count - 1]);
                    }
                }
                wrappedLines.Add(endPartOIOrSI);
            }
            else
            {
                var regexBrackets = new Regex(@"(?:(\(по+[\s,\S]+\)))$");
                var matchBrackets = regexBrackets.Match(text);
                if (matchBrackets.Success)
                {
                    wrappedLines.AddRange(Wrap(text.Replace(matchBrackets.Value, ""), maxWidth));
                    wrappedLines.Add(matchBrackets.Value);
                }
                else
                {
                    if (sectionName == BomSections.Assembly &&
                        text.Contains("Катушка индуктивности"))
                    {
                        var matchBeginPart = regexBeginPart.Match(text);

                        if (matchBeginPart.Success)
                        {
                            var remainingPart = text.Replace(matchBeginPart.Value, "").Trim();

                            if (GetTextWidth(matchBeginPart.Value, _font) > maxWidth)
                            {
                                wrappedLines.AddRange(Wrap(matchBeginPart.Value, maxWidth));
                            }
                            else
                            {
                                wrappedLines.Add(matchBeginPart.Value);
                            }

                            if (remainingPart != string.Empty)
                            {
                                wrappedLines.AddRange(Wrap(remainingPart, maxWidth));
                            }
                            return wrappedLines.ToArray();
                        }
                    }
                    else
                    {
                        wrappedLines.AddRange(Wrap(text, maxWidth));
                    }
                }

                if ((wrappedLines.Count >= 2) && (GetTextWidth(wrappedLines[wrappedLines.Count - 1] + wrappedLines[wrappedLines.Count - 2], _font) < maxWidth + maxWidth / 5) &&
                    !listNameOtherItems.Contains(wrappedLines[wrappedLines.Count - 2]))
                {
                    wrappedLines[wrappedLines.Count - 2] = wrappedLines[wrappedLines.Count - 2] + " " + wrappedLines[wrappedLines.Count - 1];
                    wrappedLines.RemoveAt(wrappedLines.Count - 1);
                }
            }

            return wrappedLines.Where(t => !string.IsNullOrWhiteSpace(t)).ToArray();
        }

        /// Выделение слога - последовательности символов с завершающим пробелом
        /// или символом мягкого переноса. Символ мягкого переноса (если присутствует)
        /// выносится в отдельную группу
        static readonly Regex _syllableRegex = new Regex(
            @"(?<syllable>((ГОСТ|ОСТ)[\x20\u00AD]+)?[^\x20\u00AD]+)(?<softHyphen>\u00AD+)?",
            RegexOptions.Compiled);

        /// Разбивка на строки по слогам (разделители - пробелы и знаки мягкого переноса)
        string[] WrapBySyllables(string text, Font font, double maxWidth)
        {
            if (text == "")
                return new string[] { "" };

            List<string> lines = new List<string>();
            MatchCollection mc = _syllableRegex.Matches(text);
            string currentLine = "";
            bool currentLineEndsWithSoftHyphen = false;
            foreach (Match match in mc)
            {
                string syllable = match.Groups["syllable"].Value;
                bool endsBySoftHyphen = match.Groups["softHyphen"].Success;

                string candidateLine;
                if (currentLine.Length > 0)
                {
                    if (currentLineEndsWithSoftHyphen)
                        candidateLine = currentLine + syllable;
                    else
                        candidateLine = currentLine + " " + syllable;
                }
                else
                    candidateLine = syllable;
                double candidateLineWidth = GetTextWidth(candidateLine, font);

                if (candidateLineWidth > maxWidth)
                {
                    // Перенос очередной последовательности символов на новую строку
                    if (currentLine.Length > 0)
                    {
                        if (currentLineEndsWithSoftHyphen)
                            lines.Add(currentLine + "-");
                        else
                            lines.Add(currentLine);
                    }
                    currentLine = "";
                    currentLineEndsWithSoftHyphen = false;

                    candidateLine = syllable;
                    candidateLineWidth = GetTextWidth(candidateLine, font);
                }

                if (candidateLineWidth > maxWidth)
                {
                    // Разбивка строки-кандидата по разделителям-не буквам

                    if (currentLine.Length > 0)
                    {
                        if (currentLineEndsWithSoftHyphen)
                            lines.Add(currentLine + "-");
                        else
                            lines.Add(currentLine);
                    }
                    currentLine = "";
                    currentLineEndsWithSoftHyphen = false;

                    string[] candidateLines = WrapByAlphaAndDelimiter(candidateLine, font, maxWidth);
                    foreach (string s in candidateLines)
                        lines.Add(s);
                }
                else
                {
                    // строка-кандидат не превышает максимально допустимую ширину
                    currentLine = candidateLine;
                    currentLineEndsWithSoftHyphen = endsBySoftHyphen;
                }
            }
            if (currentLine.Length > 0)
                lines.Add(currentLine);
            return lines.ToArray();
        }

        static readonly Regex _alphaAndDelimiterRegex = new Regex(
            @"[\d()*\p{Ll}\p{Lu}]+[^\p{Ll}\p{Lu}]*", RegexOptions.Compiled);

        /// Разбивка на строки по разделителям-не буквам
        string[] WrapByAlphaAndDelimiter(string text, Font font, double maxWidth)
        {
            if (text == "")
                return new string[] { "" };

            List<string> lines = new List<string>();
            MatchCollection mc = _alphaAndDelimiterRegex.Matches(text);
            string currentLine = "";
            foreach (Match match in mc)
            {
                string candidateLine = currentLine + match.Value;
                double candidateLineWidth = GetTextWidth(candidateLine, font);

                if (candidateLineWidth > maxWidth)
                {
                    // Перенос очередной последовательности символов на новую строку

                    if (currentLine.Length > 0)
                        lines.Add(currentLine);
                    currentLine = "";

                    candidateLine = match.Value;
                    candidateLineWidth = GetTextWidth(candidateLine, font);
                }

                if (candidateLineWidth > maxWidth)
                {
                    // Жесткая разбивка новой последовательности символов

                    if (currentLine.Length > 0)
                        lines.Add(currentLine);
                    currentLine = "";

                    string[] candidateLines = WrapByCharacters(candidateLine, font, maxWidth);
                    foreach (string s in candidateLines)
                        lines.Add(s);
                }
                else
                    // строка-кандидат не превышает максимально допустимую ширину
                    currentLine = candidateLine;
            }
            if (currentLine.Length > 0)
                lines.Add(currentLine);
            return lines.ToArray();
        }

        /// Разбивка на строки по символам
        string[] WrapByCharacters(string text, Font font, double maxWidth)
        {
            if (text == "")
                return new string[] { "" };

            List<string> lines = new List<string>();
            string currentLine = "";
            for (int i = 0; i < text.Length; ++i)
            {
                string candidateLine = currentLine + text.Substring(i, 1);
                double candidateLineWidth = GetTextWidth(candidateLine, font);
                if (candidateLineWidth > maxWidth)
                {
                    if (currentLine.Length > 0)
                        lines.Add(currentLine);
                    currentLine = text.Substring(i, 1);
                }
                else
                    currentLine = candidateLine;
            }
            if (currentLine.Length > 0)
                lines.Add(currentLine);
            return lines.ToArray();
        }
    }
}
