using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.Model
{
    /// <summary>
    /// Класс для группировки объектов отчета в разделы (Постоянная, переменная и т.п.) 
    /// </summary>
    public class SplitCommonAndVarPartsByMakes
    {
        public Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>> Objects = new Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>>();

        public List<ReportObject> CommonPart = new List<ReportObject>();
        public Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>> VarPart = new Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>>();

        public SplitCommonAndVarPartsByMakes(Dictionary<KeyValuePair<ReportObject, int>, List<ReportObject>> expandList)
        {
            if (isMakes(expandList.Select(t=>t.Key.Key).ToList()))
            {
                foreach (var mainObject in expandList)
                {
                    var varList = new List<ReportObject>();
                    foreach (var reportObject in mainObject.Value)
                    {
                        if (expandList.All(t=> reportObject.IsContains(t.Value)))
                        {
                            if (!reportObject.IsContains(CommonPart))
                            {
                                CommonPart.Add(reportObject);
                            }
                        }
                        else
                        {
                            varList.Add(reportObject);
                        }
                    }
                    VarPart.Add(mainObject.Key, varList);
                }
            }
            else
            {
                CommonPart.AddRange(expandList.First().Value);
            }
        }

        private bool isMakes(List<ReportObject> reportObjetcs)
        {
            var regexNumberMakePart = new Regex(@"(?<=(\d{2,}|ПИ))\s?-\s?\d{2,}");
            var denotationByMakes = new Dictionary<ReportObject, string>();
            var denotationswithOutNumberMakes = new List<string>();

            if (reportObjetcs.Count == 1)
            {
                // Имеем дело с одним основным исполнением
                return false;
            }
            foreach (var reportObject in reportObjetcs)
            {
                try
                {
                    var matchNumberMakePart = regexNumberMakePart.Match(reportObject.Denotation);

                    if (matchNumberMakePart.Success)
                    {
                        var make = matchNumberMakePart.Value.Trim();
                        denotationswithOutNumberMakes.Add(reportObject.Denotation.Remove(reportObject.Denotation.IndexOf(make), make.Length));
                        denotationByMakes.Add(reportObject, make);
                    }
                    else
                    {
                        denotationswithOutNumberMakes.Add(reportObject.Denotation.Trim());
                        denotationByMakes.Add(reportObject, string.Empty);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при добавлении массива исполнений. В списке объектов для отчета добавлены некорректные объекты, которые не являются исполнениями. Обратитесь в отдел 911",
                        "Ошибка1!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            if (denotationswithOutNumberMakes.Distinct().Count() != 1)
            {
                MessageBox.Show("Ошибка при добавлении массива исполнений. В списке объектов для отчета добавлены некорректные объекты, которые не являются исполнениями. Обратитесь в отдел 911",
                        "Ошибка2!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            return true;
        }
    }
}
