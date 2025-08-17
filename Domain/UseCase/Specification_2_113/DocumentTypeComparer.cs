using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.UseCase.Specification_2_113
{
    public class DocumentTypeComparer : IComparer<ReportObject>
    {
        public DocumentTypeComparer(bool sortByAlphabet)
        {
            SortByAlphabet = sortByAlphabet;
        }
        private bool SortByAlphabet = false;
        public int Compare(ReportObject reportObject1, ReportObject reportObject2)
        {
            int cmp = CompareStringsByRegexList(reportObject1.Denotation, reportObject2.Denotation, DocumentSortingOrder.CodeAssemblyDrawing);

            return cmp != 0 ? cmp : SortByAlphabet ?
                CompareStringsByRegexList(reportObject1.Denotation, reportObject2.Denotation, DocumentSortingOrder.CodeByAlphabet) :
                CompareStringsByRegexList(reportObject1.Denotation, reportObject2.Denotation, DocumentSortingOrder.CodeByGOST_2_102);
        }

        public List<string> NotCorrectDenotation = new List<string>();

        protected int CompareStringsByRegexList(string s1, string s2, string[] documentSortingOrder)
        {
            if (s1 == s2)
                return 0;

            int i1 = -1;
            int i2 = -1;
            int cmp = 0;
            bool success1 = false;
            bool success2 = false;

            // Цикл по рег. выражениям
            for (int i = 0; i < documentSortingOrder.Length; ++i)
            {
                string regex = documentSortingOrder[i];

                Match m1 = Regex.Match(s1, regex);
                Match m2 = Regex.Match(s2, regex);

                if (m1.Success)
                {
                    success1 = true;
                }

                if (m2.Success)
                {
                    success2 = true;
                }

                if (m1.Success && m2.Success)
                {
                    if (m1.Groups["prefix"] != null && m1.Groups["prefix"].Success
                        && m2.Groups["prefix"] != null && m2.Groups["prefix"].Success)
                    {
                        cmp = CompareByStringElements(s1, s2);
                        if (cmp != 0)
                            break;
                    }
                    // Одно и то же рег. выражение кода документа подошло для обоих документов.
                    // Возможно, они различаются номером (группа num). Попытка сравнения
                    // по этим номерам
                    if (m1.Groups["num"] != null && m1.Groups["num"].Success && !string.IsNullOrEmpty(m1.Groups["num"].Value)
                        && m2.Groups["num"] != null && m2.Groups["num"].Success && !string.IsNullOrEmpty(m2.Groups["num"].Value))
                    {
                        // Группа num имеется в обоих документах
                        var n1 = Convert.ToInt32(m1.Groups["num"].Value);
                        var n2 = Convert.ToInt32(m2.Groups["num"].Value);

                        if (n1 < n2)
                        {
                            cmp = -1;
                        }
                        else
                        {
                            if (n1 > n2)
                            {
                                cmp = 1;
                            }
                        }
                        if (cmp != 0)
                        {
                            break;
                        }
                    }
                }
                if (m1.Success && i1 < 0)
                {
                    i1 = i;
                }
                if (m2.Success && i2 < 0)
                {
                    i2 = i;
                }
                if (i1 >= 0 && i2 >= 0)
                {
                    // найдены рег. выражения, подходящие под оба документа
                    if (i1 < i2)
                    {
                        cmp = -1;
                    }
                    else
                    {
                        if (i1 > i2)
                        {
                            cmp = 1;
                        }
                    }
                    break;
                }
            }

            if (!success1 && !NotCorrectDenotation.Contains(s1))
            {
                NotCorrectDenotation.Add(s1);
            }

            if (!success2 && !NotCorrectDenotation.Contains(s2))
            {
                NotCorrectDenotation.Add(s2);
            }
            return cmp;
        }

        protected int CompareByStringElements(string s1, string s2)
        {
            return CompareByStringElements(s1, s2, false);
        }

        protected int CompareByStringElements(string s1, string s2, bool withUnits)
        {
            if (s1 == s2)
                return 0;

            object[] elements1 = Slice(s1);
            object[] elements2 = Slice(s2);

            IEnumerator e1 = elements1.GetEnumerator();
            bool next1 = e1.MoveNext();
            IEnumerator e2 = elements2.GetEnumerator();
            bool next2 = e2.MoveNext();
            while (true)
            {
                if (!next1 && next2)
                    // s1 имеет меньше элементов, чем s2
                    return -1;
                else if (next1 && !next2)
                    // s1 имеет больше элементов, чем s2
                    return 1;
                else if (!next1 && !next2)
                    // s1 и s2 имеют равное количество элементов
                    return 0;
                else
                {
                    // сравнение очередной пары элементов
                    object element1 = e1.Current;
                    object element2 = e2.Current;
                    if (element1 is string && element2 is string)
                    {
                        // Сравнение двух строк
                        int c = String.Compare((string)element1, (string)element2);
                        if (c != 0)
                            return c;
                    }
                    else if (element1 is double && element2 is string)
                    {
                        return 1;
                    }
                    else if (element1 is string && element2 is double)
                    {
                        return -1;
                    }
                    else if (element1 is double && element2 is double)
                    {
                        // Сравнение двух чисел
                        double num1 = (double)element1;
                        double num2 = (double)element2;

                        // Сравнение без учета возможных единиц измерения
                        if (num1 < num2)
                            return -1;
                        else if (num1 > num2)
                            return 1;
                    }
                    else
                    {
                        Debug.Assert(false);
                    }
                }
                next1 = e1.MoveNext();
                next2 = e2.MoveNext();
            }
        }

        // Получение массива элементов строки.
        protected object[] Slice(string s)
        {
            if (s == null)
                return new object[] { };

            ArrayList elements = new ArrayList();
            MatchCollection mc = DocumentSortingOrder.ElementRegex.Matches(s);

            foreach (Match m in mc)
            {
                Group alphaGroup = m.Groups["alpha"];
                if (alphaGroup.Success)
                {
                    elements.Add(alphaGroup.Value);
                    continue;
                }
                Group numberGroup = m.Groups["number"];
                if (numberGroup.Success)
                {
                    var nom = m.Value.Trim().Replace(" ", "").Replace(",", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);
                    nom = nom.Replace(".", Thread.CurrentThread.CurrentCulture.NumberFormat.NumberDecimalSeparator);

                    double element = Convert.ToDouble(nom);
                    elements.Add(element);
                    continue;
                }
            }
            return elements.ToArray();
        }
    }
}
