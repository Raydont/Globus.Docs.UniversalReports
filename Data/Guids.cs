using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Globus.Docs.UniversalReports.Data
{
    class Guids
    {
        public class DSEKooperation
        {
            public static readonly Guid ReferenceId = new Guid("4cd39f28-27cb-4c65-b445-2711509ba163");                // справочник ДСЕ по кооперации
            public static readonly Guid GuidParameter = new Guid("265b02c1-6b9c-453a-b251-9e6005644159");              // параметр Уникальный идентификатор
            public static readonly Guid Name = new Guid("410d732c-1a99-4c36-a89b-4094610a4627");                       // параметр Наименование
        }

        public class NomencaltureNumber
        {
            public static readonly Guid ReferenceID = new Guid("c1b7c5cb-fe73-49c9-8b97-d17a0334a609");                //Справочник Номенклатурные номера
            public static readonly Guid LinkToNomenclatureObject = new Guid("3ea22b4d-3e4c-430a-91c2-ebe827a589de");   //Связь с объектом Номенклатуры
            public static readonly Guid Number = new Guid("813f7d45-0e31-4d71-a6ca-7d5eda65fe76");                     //Номенклатурный номер
        }

        public static class ФизическаяСтруктураИзделий
        {
            public static readonly Guid RefId = new Guid("fb3d1a16-cbd4-44f4-8e86-68e6deafcbd9");

            public static class Типы
            {
                public static Guid ElementStructureType = new Guid("15b6ffcf-e72f-4839-84cb-d8783752fbe4");         //Тип Элемент структуры справочника физическая структура изделия
                public static Guid Деталь = new Guid("e5079097-f6e5-4548-b042-2d1bb46e03cf");
                public static Guid СборочнаяЕдиница = new Guid("09d85e98-c618-4be6-bebf-46a3ede00df0");
                public static Guid Комплект = new Guid("e999958f-8803-4e2c-abe3-9b021e335f2b");
                public static Guid Комплекс = new Guid("103ace8a-393c-4fc9-8ec0-24abd5b7396e");
                public static Guid СтандартноеИзделие = new Guid("d3bca469-29cb-4e61-8bc6-a3596c59ae45");
                public static Guid ПрочееИзделие = new Guid("c5987c9d-1773-4981-ab04-b1ed9e96c420");
                public static Guid Материал = new Guid("fdfe8606-867a-459b-ac57-c544ed975e2e");
                public static Guid Документ = new Guid("6bbefdf4-b5b8-43e9-9f7a-417da39850a7");
            }

            public static class Поля
            {
                public static Guid Обозначение = new Guid("50772992-2000-42fd-8f30-b32c8dcd61a5");             //параметр Обозначение справочника Физическая структура изделий
                public static Guid Наименование = new Guid("b888074b-48af-4ca9-a6cd-a0d1751bfc20");            //параметр Наименование справочника физическая структура изделий
                public static Guid ГражданскаяПродукция = new Guid("fed40e9e-9a3a-49c7-afbe-dda83eded22d");    //параметр Гражданская продукция
                public static Guid ЕдиницаИзмерения = new Guid("5b740f8c-30e0-4bd4-a4b0-a73908a59770");        //параметр Единица измерения
                public static Guid Зона = new Guid("3d392f82-1f07-4b30-8f2d-bfc8bd0a116e");                    //параметр Зона
                public static Guid КодДокумента = new Guid("356cb034-01b9-43f6-bf24-334406cfe03c");            //параметр код документа
                public static Guid Количество = new Guid("c3d305ea-9230-448d-9692-ae30701b9a0f");              //параметр Количество
                public static Guid НазваниеВарианта = new Guid("0d5bad73-e74e-44f5-b004-9245463ea9a5");        //параметр Название варианта
                public static Guid ПервичнаяПрименяемость = new Guid("88a56e56-75f5-4643-b917-5e6e28733479");  //параметр первичная применяемость
                public static Guid Позиция = new Guid("8a75eb6b-aaa8-4287-85cc-2b455215297f");                 //параметр Позиция
                public static Guid Комментарий = new Guid("23857522-cafe-4245-8cde-5ed9b5b6bf9c");              //параметр Примечания
                public static Guid РазделСпецификации = new Guid("ed77eceb-0e83-4333-8e29-e7da7a6cff88");      //параметр РазделСпецификацмм
                public static Guid Формат = new Guid("c84319b0-108c-47f4-8ace-f97fb38d5249");                  //параметр Формат
                public static Guid ЭскизноеОбозначение = new Guid("2d3d8655-285d-428f-86ff-d73e08516104");     //параметр эскизно обозначение
            }

            public static class Связи
            {
                public static readonly Guid СвязьСФайлами = new Guid("59033c18-6c7c-4beb-a104-94eccad4eb81");
            }
        }

        public static class Номенклатура
        {
            public static readonly Guid RefId = new Guid("853d0f07-9632-42dd-bc7a-d91eae4b8e83");
            public static class Типы
            {
                public static readonly Guid ОбъектНоменклатуры = new Guid("7688d7fc-5524-4b5f-9bea-f02ad1e8e0a7");

                public static readonly Guid МатериальныйОбъект = new Guid("0ba28451-fb4d-47d0-b8f6-af0967468959");

                public static readonly Guid Документ = new Guid("7494c74f-bcb4-4ff9-9d39-21dd10058114");
                public static readonly Guid Деталь = new Guid("08309a17-4bee-47a5-b3c7-57a1850d55ea");
                public static readonly Guid СборочнаяЕдиница = new Guid("1cee5551-3a68-45de-9f33-2b4afdbf4a5c");
                public static readonly Guid Комплект = new Guid("3ac93dc0-8551-43a9-8f20-202d0967a340");
                public static readonly Guid Комплекс = new Guid("62fe5c3f-aa31-4624-9820-7e58b8a21b74");
                public static readonly Guid Изделие = new Guid("7fa98498-c39c-44fc-bcaa-699b387f7f46");
                public static readonly Guid СтандартноеИзделие = new Guid("87078af0-d5a1-433a-afba-0aaeab7271b5");
                public static readonly Guid ПрочееИзделие = new Guid("f50df957-b532-480f-8777-f5cb00d541b5");
                public static readonly Guid МатериалГлобус = new Guid("b91daab4-88e0-4f3e-a332-cec9d5972987");

                internal static readonly Guid КомплексПрограммы = new Guid("b7f7df88-eefa-4d73-a4dc-c08c46d584d1");
                internal static readonly Guid КомпонентПрограммы = new Guid("a1862b2c-032c-48af-9c9f-ab7ace0d5b2f");

                public static readonly Guid Материал = new Guid("f7f45e16-ceba-4d26-a9af-f099a2e2fca6");
            }

            public static class Связи
            {
                public static readonly Guid ТехнологическиеПроцессы = new Guid("e1e8fa07-6598-444d-8f57-3cfd1a3f4360");
                public static readonly Guid СвязьДокументовСФайлами = new Guid("9eda1479-c00d-4d28-bd8e-0d592c873303");
            }


            public static class Поля
            {
                public static readonly Guid Наименование = new Guid("45e0d244-55f3-4091-869c-fcf0bb643765");
                public static readonly Guid Обозначение = new Guid("ae35e329-15b4-4281-ad2b-0e8659ad2bfb");
                public static readonly Guid Литера = new Guid("8d297c19-5d8f-4dc0-9113-c758e43fc5ee"); // расширенная
                public static readonly Guid Формат = new Guid("42a5dd37-e537-46ab-88d2-97060ca46c1c");
                public static readonly Guid Масса = new Guid("ee3cbb2b-3c92-4fef-85e9-d5bc3c9ce206");
                public static readonly Guid ЕдиницаИзмерения = new Guid("0cab062d-baab-4b0e-9bc2-74cc1f22ae9a");
                public static readonly Guid Шифр = new Guid("e49f42c1-3e91-42b7-8764-28bde4dca7b6");
                public static readonly Guid КодОкп = new Guid("79598f4d-22e4-4cff-b062-0ca77242d8e0");
                public static readonly Guid ПервичнаяПрименяемость = new Guid("06cb710f-e74a-43ce-944c-39e2b78f53d1");
                public static readonly Guid НеСоответствуетКлассификатору = new Guid("929af8a0-ef9b-44a4-927c-436e3fcd70d8");
                public static readonly Guid ГражданскаяПродукция = new Guid("0d5aa79f-d34c-4e8f-b908-9157fd051625");
            }

            public static class ПараметрыИерархии
            {
                public static readonly Guid РазделСпецификации = new Guid("7e2425f7-15ea-4921-be03-b60db93fbe28");
                public static readonly Guid Позиция = new Guid("ab34ef56-6c68-4e23-a532-dead399b2f2e");
                public static readonly Guid Количество = new Guid("3f5fc6c8-d1bf-4c3d-b7ff-f3e636603818");
                public static readonly Guid Склад = new Guid("d174b609-029d-405b-834c-868076bc2147");
                public static readonly Guid ЕдиницаИзмерения = new Guid("530922fa-8490-49c8-b93a-5e604edc1d7d");
                public static readonly Guid Примечание = new Guid("a3d509de-a28f-4719-936b-fb2da0ca72ce");
                public static readonly Guid Зона = new Guid("1367dda9-7850-4c15-b123-636ab692034c");

                public static readonly Guid EdinicaIzmereniyaDlyaNormirovaniya = new Guid("cc88922f-082a-43f0-9e3c-219abb429151");
                public static readonly Guid IshodnayaNormaRashoda = new Guid("1ce31b4d-77ee-48ba-9946-4842b38a2a8f");
                public static readonly Guid RaschetnayaNormaRashoda = new Guid("792038c6-e106-4786-8359-67f01e2a8140");
                public static readonly Guid AddMaterialToTP = new Guid("4665746f-3ec8-4a79-b445-f18128e60027");
                public static readonly Guid MaterialProfileAndSizeToProduce = new Guid("4d5add0e-bc64-4d17-93f0-ceeca471d3f5");
            }
        }

        public static class ГруппыИПользователи
        {
            internal static readonly Guid RefId = new Guid("8ee861f3-a434-4c24-b969-0896730b93ea");
            public static readonly Guid РольИнженерОмтс = new Guid("617289f3-916e-47d8-a6eb-4e6b8cb89f90");
            public static class Типы
            {
                public static readonly Guid ПроизводственнаяОрганизация = new Guid("dd7c723e-3e7f-4198-861b-97cbe727f678");

                public static readonly Guid ПроизводственноеПодразделение = new Guid("c2fb14b6-58a5-43e2-953e-a41166bff848");

                public static readonly Guid Бюро = new Guid("c71cc322-7cc0-4822-a625-d72f9428a40d");
                public static readonly Guid Участок = new Guid("6f16140a-6baa-4a11-b612-597df1098094");
                public static readonly Guid Цех = new Guid("05aca34a-0e80-4e38-8367-7d7bcbf66e69");
                public static readonly Guid Лаборатория = new Guid("2c1edef0-8f15-4ffe-952d-98adeb74a4aa");
                public static readonly Guid Отдел = new Guid("1dad31c3-e89e-403f-9454-ee70fc1347c7");
                public static readonly Guid Бригада = new Guid("e6819f01-cf5f-4a91-8e3a-f56f612bcece");
                public static readonly Guid Подразделение = new Guid("9ed09a3b-8a54-403a-81a8-e9a182231da2");
                public static readonly Guid Пользователь = new Guid("e280763e-ce5a-4754-9a18-dd17554b0ffd");
                public static readonly Guid ОтключенныйПользователь = new Guid("43bcafc5-9f4f-48ef-acb2-2c0177ad1a7c");
                public static readonly Guid Сотрудник = new Guid("41ca5dde-4b17-4144-b12f-447eacefd7e8");
                public static readonly Guid Должность = new Guid("ea7c8581-c329-48bc-9e54-9becdccc5ae7");
            }

            public static class Поля
            {
                public static readonly Guid Наименование = new Guid("beb2d7d1-07ef-40aa-b45b-23ef3d72e5aa");
                public static readonly Guid СокращенноеНаименование = new Guid("d834e736-141a-42fa-b2d8-c14f58505686");
                public static readonly Guid Номер = new Guid("1ff481a8-2d7f-4f41-a441-76e83728e420");
                public static readonly Guid Логин = new Guid("42c81c2b-7354-46aa-9547-0f1a93e9d4e1");

                public static readonly Guid UserName = new Guid("0f3b4b68-72d6-4376-8258-f41a512cac73");
                public static readonly Guid UserSurename = new Guid("76a97c36-f2d6-49ad-abb0-f5fdc91c071b");
                public static readonly Guid UserPatronymic = new Guid("6d5a1ce6-59fc-4d1c-9b1f-67980695edc0");

                public static readonly Guid КороткоеИмя = new Guid("00e19b83-9889-40b1-bef9-f4098dd9d783");
            }

            public static class Связи
            {
                public static readonly Guid Руководитель = new Guid("fdb41549-2adb-40b0-8bb5-d8be4a6a8cd2");
            }

            public static class Должности
            {
                public static readonly Guid ГлавныйКонструктор = new Guid("60934222-B8CD-475E-83C9-E8CF9E5C2894");
            }
        }

        public static class ИерархияНоменклатуры
        {
            public static class Поля
            {
                public static readonly Guid Позиция = new Guid("ab34ef56-6c68-4e23-a532-dead399b2f2e");
                public static readonly Guid Количество = new Guid("3f5fc6c8-d1bf-4c3d-b7ff-f3e636603818");
                public static readonly Guid Комментарий = new Guid("a3d509de-a28f-4719-936b-fb2da0ca72ce");
                public static readonly Guid РазделСпецификации = new Guid("7e2425f7-15ea-4921-be03-b60db93fbe28");
                public static readonly Guid Зона = new Guid("1367dda9-7850-4c15-b123-636ab692034c");
                public static readonly Guid ЕдиницаИзмерения = new Guid("530922fa-8490-49c8-b93a-5e604edc1d7d");
            }
        }

        public static class ГруппыПрочихИСтандартныхИзделий
        {
            public static readonly Guid Id = new Guid("914f2ef7-c8eb-4476-a385-efa037a9c203");
            public static readonly Guid ПапкаПки = new Guid("6d40876e-e1c0-452f-9c39-b93403f1b977");
            public static class Параметры
            {
                public static readonly Guid Наименование = new Guid("59aced04-fb3c-4516-9662-5a49a3b87ba9");
                public static readonly Guid СборочнаяЕдиница = new Guid("db0a3575-6282-4c70-b2fb-9fada8f58289");
                public static readonly Guid Инженер = new Guid("125ea42c-181e-42a9-8c73-d88440933009");
            }
            public static class Типы
            {
                public static readonly Guid Изделие = new Guid("0a7209da-929e-4c85-b6a4-d74f734cc585");
                public static readonly Guid Папка = new Guid("b585a7d3-4545-461d-9479-18d8146d7958");
            }
        }

        public static class СчетаФактуры
        {
            public static readonly Guid Id = new Guid("42c08cfb-101f-44eb-95af-69c8fc915022");
            public static class Типы
            {
                public static readonly Guid СчетФактура = new Guid("ace37d05-43f7-4882-85a9-d34662ff066b");
            }
            public static class ПолставленныеИзделия
            {
                public static readonly Guid Id = new Guid("0002262d-8462-4355-a198-d89265d50624");
                public static class Параметры
                {
                    public static readonly Guid Наименование = new Guid("65b23e9f-709a-4d44-8019-66fd7ea4ee53");
                    public static readonly Guid Количество = new Guid("8081d2e8-c352-4e66-bed5-e4a8f995f2eb");
                    public static readonly Guid Цена = new Guid("f9264d6b-e5e6-4555-8332-fe6634954bbf");
                }
                public static class Типы
                {
                    public static readonly Guid ПоставленныеИзделия = new Guid("b2844fe6-2dd9-4a39-ad2f-1e1a8f22b370");
                }
                public static class Связи
                {
                    public static readonly Guid НоменклатураСкладов = new Guid("3539d7ec-5c46-4b67-893c-c9af891a341e");
                }
            }
        }

        public static class НоменклатурныеНомера
        {
            public static readonly Guid Id = new Guid("c1b7c5cb-fe73-49c9-8b97-d17a0334a609");
            public static class Параметры
            {
                public static readonly Guid Номер = new Guid("813f7d45-0e31-4d71-a6ca-7d5eda65fe76");
            }
            public static class Связи
            {
                public static readonly Guid Номенклатура = new Guid("3ea22b4d-3e4c-430a-91c2-ebe827a589de");
            }
        }
    }
}
