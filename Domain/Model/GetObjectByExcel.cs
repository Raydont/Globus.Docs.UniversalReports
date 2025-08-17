using Globus.Docs.UniversalReports.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;
using TFlex.DOCs.Model.References.Nomenclature;
using TFlex.DOCs.Model.Search;
using TFlex.DOCs.Model.Structure;

namespace Globus.Docs.UniversalReports.Domain.Model
{
    public class GetObjectByExcel
    {
        public Dictionary<NomenclatureObject, int> NomObjects = new Dictionary<NomenclatureObject, int>();
        public GetObjectByExcel(int beginRow, int denotationColumn, int nameColumn, int counColumn, string filePath)
        {
            var xls = new Xls();
            var errorNumberStr = 0;

            try
            {
                xls.Application.DisplayAlerts = false;
                xls.Open(filePath, false);
                var errorObjects = new List<string>();
                var nomenclatureReferenceInfo = ServerGateway.Connection.ReferenceCatalog.Find(SpecialReference.Nomenclature);
                var nomenclaturereference = nomenclatureReferenceInfo.CreateReference();

                for (int i = beginRow; !string.IsNullOrEmpty(xls[denotationColumn, i].Text.Trim()) || !string.IsNullOrEmpty(xls[nameColumn, i].Text.Trim()); i++)
                {
                    var denotation = xls[denotationColumn, i].Text.Trim();
                    var name = xls[nameColumn, i].Text.Trim();
                    var nomObject = GetNomenclatureObject(name, denotation, nomenclatureReferenceInfo, nomenclaturereference);
                    errorNumberStr = i;

                    int count = Convert.ToInt32(xls[counColumn, i].Text.Trim());
                    if (nomObject == null)
                    {
                        errorObjects.Add(name + " " + denotation + " строка № " + i);
                    }
                    else
                    {
                        if (NomObjects.ContainsKey(nomObject))
                        {
                            NomObjects[nomObject] += count;
                        }
                        else
                        {
                            NomObjects.Add(nomObject, count);
                        }
                    }
                }
                if (errorObjects.Count > 0)
                {
                    var notFoundObjToStr = string.Join("\r\n", errorObjects);
                    Clipboard.SetText(notFoundObjToStr);
                    MessageBox.Show("1. Отчет будет неполным, так как не найдены следущие объекты:\r\n" + string.Join("\r\n", errorObjects), "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("2. Внимание ошибка! Сформированный отчет будет не корректен. Обратитесь в отдел 911. Возникла ошибка при работе с файлом в строке " + errorNumberStr + "\r\n " + filePath + "\r\n" + ex, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                xls.Quit(true);
                xls.Close();
            }
        }

        // Если указано только наименование и/или обозанчение, то имеем дело со Стандартным или Прочим изделием, иначе Сборочная единица, Комплект, Деталь, Комплекс 
        // Поскольку пользователи иногда не указывают наименование для типов Сборочная единица, Комплект, Комплекс
        private NomenclatureObject GetNomenclatureObject(string name, string denotation, ReferenceInfo reerencefInfo, Reference reference)
        {
            var filterNomObject = new Filter(reerencefInfo);         
           
            if (!string.IsNullOrEmpty(name))
            {
                filterNomObject.Terms.AddTerm("[" + Guids.Номенклатура.Поля.Обозначение + "]", ComparisonOperator.Equal, denotation);
                filterNomObject.Terms.AddTerm("[" + Guids.Номенклатура.Поля.Наименование + "]", ComparisonOperator.Equal, name);
            }
            else
            {
                if (!string.IsNullOrEmpty(denotation))
                {
                    filterNomObject.Terms.AddTerm("[" + Guids.Номенклатура.Поля.Обозначение + "]", ComparisonOperator.Equal, denotation);
                }
                else
                {
                    return null;
                }
            }

            return (NomenclatureObject)reference.Find(filterNomObject).FirstOrDefault();
        }
    }
}
