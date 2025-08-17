using Globus.Docs.UniversalReports.Data;
using Globus.Docs.UniversalReports.Domain.Model.Specification_2_113;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using TFlex.DOCs.Model;
using TFlex.DOCs.Model.References;
using TFlex.DOCs.Model.References.Users;
using TFlex.DOCs.Model.Search;
using TFlex.DOCs.Model.Structure;

namespace Globus.Docs.UniversalReports.Presentation.Forms
{
    public partial class FormSpecification_2_113 : Form
    {
        public FormSpecification_2_113(ReferenceObject selectedObject, UserReferenceObject currentUser)
        {
            InitializeComponent();
            SelectedObject = selectedObject;
            CurrentUser = currentUser;
        }

        public ReferenceObject SelectedObject = null;
        public UserReferenceObject CurrentUser = null;

        public SettingsSpecification_2_113 GetSettingsByForm(ReferenceObject refObject)
        {
            var settingsSpecification = new SettingsSpecification_2_113();

            settingsSpecification.SetNameAndDenotation(refObject);
            settingsSpecification.SetVises(textBoxDesignedBy.Text.Trim(), comboBoxControlledBy.Text.Trim(), comboBoxApprovedBy.Text.Trim(), textBoxNControlBy.Text.Trim(),
                textBoxSideBarSignHeader1.Text.Trim(), textBoxSideBarSignName2.Text.Trim(), textBoxSideBarSignHeader2.Text.Trim(),  comboBoxSideBarSignName1.Text.Trim(),
                textBoxSideBarSignHeader3.Text.Trim(), comboBoxSideBarSignName3.Text.Trim());
            settingsSpecification.SetOtherSettings(checkBoxFullNames.Checked, textBoxFullName.Text.Trim(), checkBoxAddChangelogPage.Checked, checkBoxZeroToDash.Checked,
                checkBoxAddMake.Checked, checkBoxProgramDocToLower.Checked, chechBoxSortByAlphabet.Checked, checkBoxSectionProgramSoft.Checked, checkBoxSpecForPI.Checked,
                Convert.ToInt32(nudCountBefore.Value), Convert.ToInt32(nudCountAfter.Value), Convert.ToInt32(nudFirstPageNumber.Value));
            settingsSpecification.SetSettingsTitulList(checkBoxAddTitul.Checked, comboBoxMainDesigners.Text.Trim(), checkBoxChiefMillitary.Checked, textBoxMilitaryChief.Text.Trim(),
                comboBoxTech.Text.Trim(), textBox45.Text.Trim(), checkBoxVPMO.Checked, textBoxVPMO.Text.Trim(), comboBoxChiefTeams.Text.Trim(), comboBoxYearMake.Text.Trim());
            settingsSpecification.SetSettingsModifyDate(checkBoxAddModify.Checked, textBoxNumberModify.Text.Trim(), textBoxNumberDoc.Text.Trim(), dateTimePickerModify.Value,
                textBoxList.Text.Trim(), textBoxListPages.Text.Trim(), textBoxList2.Text.Trim(), textBoxListPages2.Text.Trim());
            settingsSpecification.MainSettings.ObjectstIdWithCount.Add(SelectedObject, 1);
            settingsSpecification.MainSettings.Parameters.SetAll();
            settingsSpecification.MainSettings.Types.SetMain();
            settingsSpecification.MainSettings.IsAddMake = settingsSpecification.IsAddMake;
            settingsSpecification.MainSettings.SumDublicate = false;

            return settingsSpecification;
        }

        public List<(UserReferenceObject, int)> GetChiefObjects(UserReferenceObject currentUser, int level = 0)
        {
            var currentLevel = level++;
            List<(UserReferenceObject, int)> chiefObject = new List<(UserReferenceObject, int)>();

            foreach (UserReferenceObject parent in currentUser.Parents)
            {
                var chiefPostObject = parent.Children.Where(t => t.ToString().Trim().ToLower() == "начальник").FirstOrDefault();

                if (chiefPostObject != null)
                {
                    foreach (UserReferenceObject child in chiefPostObject.Children)
                    {
                        if (!chiefObject.Any(t => t.Item1.SystemFields.Id == child.SystemFields.Id))
                        {
                            chiefObject.Add((child, currentLevel));
                        }
                    }
                }
                else
                {
                    chiefObject.AddRange(GetChiefObjects(parent, currentLevel));
                }
            }

            return chiefObject; 
        }

        public List<UserReferenceObject> GetDesigner(UserReferenceObject currentUser)
        {
            List<UserReferenceObject> designers = new List<UserReferenceObject>();

            foreach (UserReferenceObject parent in currentUser.Parents)
            {
                var chiefPostObject = parent.Children.Where(t => t.ToString().Trim().ToLower() == "конструктор").FirstOrDefault();

                if (chiefPostObject != null)
                {
                    designers.AddRange(chiefPostObject.Children.Select(t=>(UserReferenceObject)t));
                }
                else
                {
                    designers.AddRange(GetDesigner(parent));
                }
            }

            return designers;
        }

        public string[] GetTechnologists()
        {
            var referenceInfo = CurrentUser.Reference.Connection.ReferenceCatalog.Find(CurrentUser.Reference.Id);
            var postClassObject = referenceInfo.Classes.Find(Guids.ГруппыИПользователи.Типы.Должность);

            Filter filter = new Filter(referenceInfo);
            filter.Terms.AddTerm("[" + Guids.ГруппыИПользователи.Поля.Наименование + "]", ComparisonOperator.Equal, "Технолог");
            filter.Terms.AddTerm(CurrentUser.Reference.ParameterGroup[SystemParameterType.Class], ComparisonOperator.Equal, postClassObject);

            //Получаем список объектов, в качестве условия поиска – сформированный фильтр            
            return CurrentUser.Reference.Find(filter).First().Children.Select(t=>t[Guids.ГруппыИПользователи.Поля.UserSurename].GetString()).OrderBy(t=>t).ToArray();
        }

        public string[] GetLastYears()
        {
            var countYears = 10;
            var years = new List<string>();
            for (int i = 0; i < countYears; i++)
            {
                years.Add((DateTime.Now.Year - i).ToString());
            }
            return years.ToArray();
        }

        public string[] GetMainDesigners()
        {
            var mainDesigners = new List<string>();
            // Получение должности пользователя
            var postMainDesigner = CurrentUser.Reference.Find(Guids.ГруппыИПользователи.Должности.ГлавныйКонструктор);
            
            foreach (var mainDesigner in postMainDesigner.Children)
            {
                var nameMainDesigner = mainDesigner[Guids.ГруппыИПользователи.Поля.КороткоеИмя].GetString();
                mainDesigners.Add(nameMainDesigner.Substring(nameMainDesigner.Length - 4, 4) + " " + nameMainDesigner.Substring(0, nameMainDesigner.Length - 4));
            }

            return mainDesigners.ToArray();
        }

        private void chBoxAddTitul_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAddTitul.CheckState == CheckState.Checked)
            {
                comboBoxMainDesigners.Enabled = true;
                textBoxMilitaryChief.Enabled = true;
                comboBoxTech.Enabled = true;
                textBoxVPMO.Enabled = true;
                textBox45.Enabled = true;
                comboBoxChiefTeams.Enabled = true;
                comboBoxYearMake.Enabled = true;
                checkBoxVPMO.Enabled = true;
                checkBoxChiefMillitary.Enabled = true;
            }
            else
            {
                comboBoxMainDesigners.Enabled = false;
                textBoxMilitaryChief.Enabled = false;
                comboBoxTech.Enabled = false;
                textBoxVPMO.Enabled = false;
                textBox45.Enabled = false;
                comboBoxChiefTeams.Enabled = false;
                comboBoxYearMake.Enabled = false;
                checkBoxVPMO.Enabled = false;
                checkBoxChiefMillitary.Enabled = false;
            }
        }

        private void chBoxChiefMillitary_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxChiefMillitary.CheckState == CheckState.Unchecked)
            {
                textBoxMilitaryChief.Enabled = false;
                textBoxMilitaryChief.Text = string.Empty;
            }
            else
            {
                textBoxMilitaryChief.Enabled = true;
            }
        }

        private void chBoxVPMO_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxVPMO.CheckState == CheckState.Unchecked)
            {
                textBoxVPMO.Enabled = false;
                textBoxVPMO.Text = String.Empty;
            }
            else
            {
                textBoxVPMO.Enabled = true;
            }
        }

        private void cbFullNames_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxFullNames.CheckState == CheckState.Checked)
            {
                textBoxFullName.Enabled = true;
            }
            else
            {
                textBoxFullName.Enabled = false;
            }
        }

        private void chBoxAddModify_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAddModify.CheckState == CheckState.Checked)
            {
                grBoxModifySpec.Enabled = true;
            }
            else
            {
                grBoxModifySpec.Enabled = false;
            }
        }

        private void chBoxAddMake_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAddMake.CheckState == CheckState.Checked)
            {
                checkBoxThroughNumbering.Enabled = true;
            }
            else
            {
                checkBoxThroughNumbering.Enabled = false;
            }
        }

        private void makeReportButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void FormSpecification_2_113_Load(object sender, EventArgs e)
        {
            textBoxDesignedBy.Text = CurrentUser[Guids.ГруппыИПользователи.Поля.UserSurename].GetString();          //Разраб. 
            textBoxSideBarSignName2.Text = CurrentUser[Guids.ГруппыИПользователи.Поля.UserSurename].GetString();    //Разраб.
            textBoxFullName.Text = GetNameRefObject(SelectedObject).ToLower();

            var chiefObjects = GetChiefObjects(CurrentUser).OrderBy(t=>t.Item2).Select(t => t.Item1[Guids.ГруппыИПользователи.Поля.UserSurename].GetString()).GroupBy(t => t).Select(t => t.First()).ToArray();

            comboBoxApprovedBy.Items.AddRange(chiefObjects);      //Утв.

            comboBoxApprovedBy.Text = comboBoxApprovedBy.Items.Count > 0 ? comboBoxApprovedBy.Items[0].ToString() : string.Empty;

            comboBoxChiefTeams.Items.AddRange(chiefObjects);      //Начальник бригады

            comboBoxChiefTeams.Text = comboBoxChiefTeams.Items.Count > 0 ? comboBoxChiefTeams.Items[0].ToString() : string.Empty;
            
            var technologists = GetTechnologists();
            comboBoxTech.Items.AddRange(technologists.GroupBy(t => t).Select(t => t.First()).ToArray());              //Технолог

            comboBoxTech.Text = comboBoxTech.Items.Count > 0 ? comboBoxTech.Items[0].ToString() : string.Empty;
            
            comboBoxSideBarSignName1.Items.AddRange(technologists);  //Т.контр.
            comboBoxSideBarSignName1.Text = comboBoxSideBarSignName1.Items.Count > 0 ? comboBoxSideBarSignName1.Items[0].ToString() : string.Empty;           

            var designers = GetDesigner(CurrentUser).Select(t => t[Guids.ГруппыИПользователи.Поля.UserSurename].GetString()).GroupBy(t => t).Select(t => t.First()).OrderBy(t => t).ToArray();
            comboBoxSideBarSignName3.Items.AddRange(designers);     //Н.Контр.
            comboBoxSideBarSignName3.Text = comboBoxSideBarSignName3.Items.Count > 0 ? comboBoxSideBarSignName3.Items[0].ToString() : string.Empty ;                //Н.Контр.
            comboBoxControlledBy.Items.AddRange(designers);         //Пров.
            comboBoxControlledBy.Text = comboBoxControlledBy.Items.Count > 0 ? comboBoxControlledBy.Items[0].ToString() : string.Empty;

            comboBoxMainDesigners.Items.AddRange(GetMainDesigners());  //Главный конструктор
            comboBoxMainDesigners.Text = comboBoxMainDesigners.Items.Count > 0 ? comboBoxMainDesigners.Items[0].ToString() : string.Empty;
            comboBoxYearMake.Items.AddRange(GetLastYears());           //Год выпуска
            comboBoxYearMake.Text = comboBoxYearMake.Items.Count > 0 ? comboBoxYearMake.Items[0].ToString() : string.Empty;
        }

        private string GetNameRefObject(ReferenceObject refObject)
        {
            var nomenclatureReference = ServerGateway.Connection.ReferenceCatalog.Find(Guids.Номенклатура.RefId);
            if (refObject.Reference.Id == nomenclatureReference.Id)
            {
                return refObject[Guids.Номенклатура.Поля.Наименование].GetString();
            }
            else
            {
                var phisicalStructure = ServerGateway.Connection.ReferenceCatalog.Find(Guids.ФизическаяСтруктураИзделий.RefId);
                if (refObject.Reference.Id == phisicalStructure.Id)
                {
                    return Name = refObject[Guids.ФизическаяСтруктураИзделий.Поля.Наименование].GetString();
                }
            }

            return string.Empty;
        }
    }
}
