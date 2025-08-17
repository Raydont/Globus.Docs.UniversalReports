using System.Collections.Generic;
using TFlex.DOCs.Model.References;

namespace Globus.Docs.UniversalReports.Domain.Model
{
    /// <summary>
    /// Класс для задания настроек отчета
    /// </summary>
    public class ReportSettings
    {
        public bool ExpansionNodes;                                                           // Вывод объектов с разузловкой и безразузловки 
        public bool WithOutKooperationDSE;                                                    // Вывод без устройств справочника ДСЕ
        public bool OutputTechProcesses = false;                                              // Вывыод технологических процессоы
        public bool OutputMain5Col;                                                           // Вывести 5 основных колонок
        public List<int> DeleteObjectsId;                                                     // Список удаляемых объектов из состава объектов отчета
        public Dictionary<object, int> ObjectstIdWithCount = new Dictionary<object, int>();   // Список объектов для отчета с количеством
        public Reference ReferenceByObject;                                                   // Справочник объектов отчета
        public bool IsAddMake = false;                                                        // Добавлять исполнения
        public bool SumDublicate = false;                                                     // Суммировать дубликаты
        public bool SumDublicateKomplekts = false;                                            // Суммировать дубликаты на изделие и дуликаты в комплектах отдельно
        public bool IsCalculateCountSelObjectByRemark = true;                                 // Вычислять количество подборочных элементов по примечанию
        public bool IsParentParameters = false;                                               // Считать параметры родительского объекта

        public Параметры Parameters = new Параметры();
        public Типы Types = new Типы();

        public class Параметры
        {
            public bool Position;             // Позиция
            public bool Zone;                 // Зона   
            public bool Format;               // Формат   
            public bool Denotation;           // Обозначение
            public bool Name;                 // Наименование
            public bool Count;                // количество
            public bool Remark;               // Примечание
            public bool Id;                   // id элемента
            public bool Letter;               // Литера 
            public bool Code;                 // Шифр
            public bool FirstUse;             // Первичная применяемость
            public bool NomenclatureNumber;   // Номенклатурный номер (только для справочника Номенклатура и изделия)
            public bool MeasureUnit;          // Единица измерения
            public bool CivilProduct;         // Гражданская продукция
            public bool BomSection;           // Раздел спецификации
            public bool CodeRcp;              // Код ОКП
            public bool All;                  // Выбраны все параметры

            public void SetAll()
            {
                All = true;
                Position = true;
                Zone = true;
                Format = true;
                Denotation = true;
                Name = true;
                Count = true;
                Remark = true;
                Id = true;
                Letter = true;
                Code = true;
                FirstUse = true;
                NomenclatureNumber = true;
                MeasureUnit = true;
                CivilProduct = true;
                BomSection = true;
            }
        }

        public class Типы
        {
            public bool Documentation;       // Документация
            public bool Complex;             // Комплексы
            public bool Detail;              // Детали
            public bool Assembly;            // Сборочные единицы
            public bool StandartItems;       // Стандартные изделия
            public bool OtherItems;          // Прочие изделия
            public bool Material;           // Материалы
            public bool Complement;          // Комплекты
            public bool ComplexProgram;      // Комплексы (программы)
            public bool ComponentProgram;    // Компоненты (программы)
            public bool Main;                // Выбраны все основные типы
            public bool Tech;                // Выбраны все технологические типы

            public void SetMain()
            {
                Main = true;
                Documentation = true;
                Complex = true;
                Detail = true;
                Assembly = true;
                StandartItems = true;
                OtherItems = true;
                Material = true;
                Complement = true;
                ComplexProgram = true;
                ComponentProgram = true;
            }

            // типы объектов для Вывода отчета о наличии техпроцессов
            public bool DetailTP = false;
            public bool ComplementTP = false;
            public bool AssemblyTP = false;
            public bool ComplexTP = false;
            public bool StandartItemsTP = false;

            public void SetTech()
            {
                Tech = true;
                DetailTP = true;
                ComplementTP = true;
                AssemblyTP = true;
                ComplexTP = true;
                StandartItemsTP = true;
            }
        }
    }
}
