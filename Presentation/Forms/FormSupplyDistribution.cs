using Globus.Docs.UniversalReports.Domain.Model;
using Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TFlex.DOCs.Model.References;

namespace Globus.Docs.UniversalReports.Presentation.Forms
{
    public partial class FormSupplyDistribution : Form
    {
        public FormSupplyDistribution(ReferenceObject selectedObject)
        {
            InitializeComponent();
            SelectedObject = selectedObject;
        }

        public ReferenceObject SelectedObject = null;
        private SettingsSupplyDistribution settingsSupplyDistribution = new SettingsSupplyDistribution();

        public SettingsSupplyDistribution GetSettingsByForm()
        {
            settingsSupplyDistribution.SetFormsSettings(
                textBoxOrderNumber.Text.Trim(),
                textBoxSpecificationOrder.Text.Trim(),
                checkBoxIsResultManyFiles.Checked,
                false);

            if (radioButtonSelectedObject.Checked)
            {
                settingsSupplyDistribution.MainSettings.ObjectstIdWithCount = new Dictionary<object, int>();
                settingsSupplyDistribution.MainSettings.ObjectstIdWithCount.Add(SelectedObject, 1);
            }

            settingsSupplyDistribution.MainSettings.Parameters.Name = true;
            settingsSupplyDistribution.MainSettings.Parameters.Denotation = true;
            settingsSupplyDistribution.MainSettings.Parameters.Count = true;
            settingsSupplyDistribution.MainSettings.Parameters.Remark = true;
            settingsSupplyDistribution.MainSettings.Types.OtherItems = checkBoxOtherItems.Checked;
            settingsSupplyDistribution.MainSettings.Types.StandartItems = checkBoxStandartItems.Checked;
            settingsSupplyDistribution.MainSettings.Types.Detail = checkBoxDetails.Checked;
            settingsSupplyDistribution.MainSettings.Types.Assembly = true;
            settingsSupplyDistribution.MainSettings.Types.Complement = true;
            settingsSupplyDistribution.MainSettings.Types.Complex = true;
            settingsSupplyDistribution.MainSettings.Types.Material = true;
            settingsSupplyDistribution.MainSettings.IsAddMake = false;
            settingsSupplyDistribution.MainSettings.SumDublicate = false;
            settingsSupplyDistribution.MainSettings.ExpansionNodes = !checkBoxIsFirstLevelHierarchy.Checked;
            settingsSupplyDistribution.MainSettings.IsCalculateCountSelObjectByRemark = true;
            settingsSupplyDistribution.MainSettings.IsParentParameters = true;
            settingsSupplyDistribution.MainSettings.SumDublicate = true;
            settingsSupplyDistribution.MainSettings.IsCalculateCountSelObjectByRemark = true;

            return settingsSupplyDistribution;
        }

        private void buttonLoadFile_Click(object sender, EventArgs e)
        {
            settingsSupplyDistribution.MainSettings.ObjectstIdWithCount = new Dictionary<object, int>();

            openFileDialog1.Filter = "(Excel-файлы)|*.xls;*.xlsx";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBoxFileName.Text = openFileDialog1.FileName;
                if (!textBoxFileName.Text.ToLower().Contains(".xls"))
                    return;

                var getObjectByExcel = new GetObjectByExcel(2, 4, 3, 5, openFileDialog1.FileName);

                foreach (var nomObject in getObjectByExcel.NomObjects)
                {
                    settingsSupplyDistribution.MainSettings.ObjectstIdWithCount.Add(nomObject.Key, nomObject.Value);
                }
            }
            else
            {
                return;
            }           
        }

        private void setEnabledFileSettings()
        {
            textBoxFileName.Enabled = radioButtonObjectsByFile.Checked;
            buttonLoadFile.Enabled = radioButtonObjectsByFile.Checked;
        }

        private void radioButtonObjectsByFile_CheckedChanged(object sender, EventArgs e)
        {
            setEnabledFileSettings();
        }

        private void radioButtonSelectedObject_CheckedChanged(object sender, EventArgs e)
        {
            setEnabledFileSettings();
        }

        private void FormSupplyDistribution_Load(object sender, EventArgs e)
        {
            radioButtonSelectedObject.Text = "Выбранный объект " + SelectedObject.ToString();
        }

        private void buttonMakeReport_Click(object sender, EventArgs e)
        {
            if (radioButtonObjectsByFile.Checked && settingsSupplyDistribution.MainSettings.ObjectstIdWithCount.Count == 0)
            {
                MessageBox.Show("Не найдены объекты для отчета!", "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}
