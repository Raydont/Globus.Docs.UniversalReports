using System;
using System.Threading;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Globus.Docs.UniversalReports.Domain.Model;
using System.Linq;
using System.Collections.Generic;

namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    public class SortOtherItemsBySpec_2_113
    {
        public ReportObject RepObject;
        public int Measure;
        public double Nominal;
        public string FirstPartName;
        public string LetterSecondPartNameKond;
        public double SecondPartName;
        public string SecondNameMcx;
        public int ThirdPartName;
        public int? Position;

        public SortOtherItemsBySpec_2_113(ReportObject reportObject)
        {
            RepObject = reportObject;
            if (reportObject.Type != "Прочее изделие")
                return;

            string name = reportObject.Name;

            if (name == null || name == string.Empty)
                name = reportObject.Name;

            string measurePattern = @"(мкФ|пФ|Ом|кОм|МОм)";
            string nominalPattern = @"(?<=(-|-\())((\d+)[.,]?\d*)(?=\s?(пФ|мкФ|Ом|кОм|МОм|/))";
            string firstPartNamePattern = @".*(?=-\d+[.,/]?\d*\s?(пФ|мкФ|Ом|кОм|МОм))";
            string kondensatorSecondPattern = @"(((?<=[A-ZА-Я]{1})\d{1,})|(\d{1,3}(,\d{1,})?))(?=(\s?[A-ZА-Яa-zа-я]{1,2})?(-|-\()((\d+)[.,]?\d*\s?(мкФ|пФ)))";
            string kondensatorFirstPartPattern = @"(?<=(Конденсатор)\s)([A-ZА-Я]{1}\d{1,3}([A-ZА-Я]{1})?-\d{1,3}([a-zа-я]{1}|\s?\W[A-ZА-Я]\W|-)|(КТ4-25В)|(КТ4-25в))";
            string kondensatorSecondPartLetterPattern = @"(([A-ZА-Яa-zа-я]{1,2})|())(?=(\d{1,})?(-|-\()((\d+)[.,]?\d*\s?(мкФ|пФ)))";

            //Регулярные выражения для микросхем, транзисторов и диодов
            string mcxSerialPattern = @"(?<=(Микросхема\s)|(Диод\s2Д)|(Транзистор\s2Т))\d{1,}";
            string mcxNumberPattern = @"(?<=Микросхема\s\d{3,4}[А-Я]{1,})\d{1,}";
            string mcxSecondNamePattern = @"(?<=(Микросхема\s\d{3,4})|(Диод\s2Д\d{3,4})|(Транзистор\s2Т\d{3,4}))[А-Я]{1,}";

            string nameOtherItemsPattern = @"\A\w{1,}";

            Regex regexMeasure = new Regex(measurePattern);
            Regex regexNominal = new Regex(nominalPattern);
            Regex regexFirstPartName = new Regex(firstPartNamePattern);
            Regex regexSecondPartNameKond = new Regex(kondensatorSecondPattern);
            Regex regexFirstPartNameKond = new Regex(kondensatorFirstPartPattern);
            Regex regexLetterSecondPartNameKond = new Regex(kondensatorSecondPartLetterPattern);
            Regex regexMCXSerialPattern = new Regex(mcxSerialPattern);
            Regex regexMCXNumberPattern = new Regex(mcxNumberPattern);
            Regex regexMCXSecondNamePattern = new Regex(mcxSecondNamePattern);
            Regex regexNameOtherItemsPattern = new Regex(nameOtherItemsPattern);

            if (name.ToLower().Contains("конденсатор"))
            {
                if (regexSecondPartNameKond.Match(name).Success)
                {
                    SecondPartName = Convert.ToDouble(regexSecondPartNameKond.Match(name).Value);
                    LetterSecondPartNameKond = regexLetterSecondPartNameKond.Match(name).Value.ToLower().Trim();
                }
                else
                {
                    SecondPartName = 0;
                }

                if (!regexFirstPartNameKond.Match(name).Success)
                {
                    MessageBox.Show(name + " в файле структуры отсортирован некорректно. Обратитесь в отдел 911 для корректировки регулярного выражения.", "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    FirstPartName = regexFirstPartNameKond.Match(name).Value;
                }
            }
            else
            {
                if (regexMCXSerialPattern.Match(name).Success)
                {
                    FirstPartName = regexNameOtherItemsPattern.Match(name).Value;
                    SecondPartName = Convert.ToInt32(regexMCXSerialPattern.Match(name).Value);

                    ThirdPartName = regexMCXNumberPattern.Match(name).Success ? Convert.ToInt32(regexMCXNumberPattern.Match(name).Value) : 0;

                    if (regexMCXSecondNamePattern.Match(name).Success)
                    {
                        SecondNameMcx = regexMCXSecondNamePattern.Match(name).Value;
                    }
                }
                else
                {
                    FirstPartName = regexFirstPartName.Match(name).Success ? regexFirstPartName.Match(name).Value : name;
                }
            }

            if (regexNominal.Match(name).Success)
            {
                try
                {
                    string nom = regexNominal.Match(name).Value;
                    nom = nom.Trim().Replace(" ", "").Replace(",", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                    nom = nom.Replace(".", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                    Nominal = Convert.ToDouble(nom);
                }
                catch
                {
                    Clipboard.SetText("Выделить номинал " + regexNominal.Match(name).Value + " из " + name + " из элемента " + reportObject.Name + " " + reportObject.Denotation + " нельзя!");
                    MessageBox.Show("Выделить номинал " + regexNominal.Match(name).Value + " из " + name + " из элемента " + reportObject.Name + " " + reportObject.Denotation + " нельзя!", "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                Nominal = 0;
            }

            Measure = regexMeasure.Match(name).Value switch
            {
                "пФ" => 1,
                "мкФ" => 2,
                "Ом" => 3,
                "кОм" => 4,
                "МОм" => 5,
                _ => 0
            };

            Position = RepObject.Hierarchy.Min(t => t.Position);
        }

        public double? GetPositionsForSort(List<SortOtherItemsBySpec_2_113> itemObjects)
        {
            if (Position == null || Position == 0)
            {
                var itemObjectSort = itemObjects.Where(t => t.Position != null && t.Position != 0).OrderBy(t => t.Position).ToList();
                var index = itemObjectSort.Select(t => t.FirstPartName).ToList().LastIndexOf(FirstPartName);
                if (index == 0 || index < 0)
                {                 
                    if (RepObject.Name.ToLower().Contains("резистор"))
                    {
                        // Если резисторы с таким же наименованием не найдены, то подборочные резистрры записываем перед всеми резисторыми
                        // var positionRezist = itemObjectSort.FirstOrDefault(t => t.RepObject.Name.ToLower().Contains("резистор")).Position;
                        // return positionRezist == null ? 0 : positionRezist - 0.1;

                        // Если резисторы с таким же наименованием не найдены, 
                        // то подборочные резистрры записываем перед резисторам по порядку сортировки FirstPartName

                        var indexRezist = itemObjectSort.Select(t => t.RepObject.Name).ToList().BinarySearch(RepObject.Name);
                        if (indexRezist < 0)
                        {
                            indexRezist = ~indexRezist;
                        }

                        if (indexRezist > 0 && itemObjectSort.Count - 1 >= indexRezist)
                        {
                            return itemObjectSort[indexRezist].Position - 0.1;
                        }
                        else
                        {
                            return 0;
                        }

                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    // Добавляем к позиции с такой же частью FirstPartName 0.1. 
                    // Чтобы подборочные резисторы находились в одной группе с таким же основным резистором  
                    return itemObjectSort[index].Position + 0.1;
                }
            }
            else
            {
                return Position;
            }
        }
    }
}
