using Globus.Docs.UniversalReports.Domain.Model.BuyProducts;
using System;
using System.Windows.Forms;
using TFlex.DOCs.Model.References;

namespace Globus.Docs.UniversalReports.Presentation.Forms
{
    public partial class FormBuyProducts : Form
    {
        public FormBuyProducts(ReferenceObject selectedObject)
        {
            InitializeComponent();
            SelectedObject = selectedObject;
        }

        public ReferenceObject SelectedObject = null;

        public SettingsBuyProducts GetSettingsByForm()
        {
            var settingsBuyProducts = new SettingsBuyProducts();

            settingsBuyProducts.SetSettingsModifyDate(chBoxAddModify.Checked, textBoxNumberModify.Text.Trim(), textBoxNumberDoc.Text.Trim(), dateTimePickerModify.Value,
                textBoxPageZam.Text.Trim(), textBoxListPagesZam.Text.Trim(), textBoxPageNew.Text.Trim(), textBoxListPagesNew.Text.Trim());

            settingsBuyProducts.MainSettings.ObjectstIdWithCount.Add(SelectedObject, 1);
            settingsBuyProducts.MainSettings.Parameters.Name = true;
            settingsBuyProducts.MainSettings.Parameters.Denotation = true;
            settingsBuyProducts.MainSettings.Parameters.CodeRcp = true;
            settingsBuyProducts.MainSettings.Parameters.Count = true;
            settingsBuyProducts.MainSettings.Types.OtherItems = true;
            settingsBuyProducts.MainSettings.Types.Assembly = true;
            settingsBuyProducts.MainSettings.Types.Complement = true;
            settingsBuyProducts.MainSettings.Types.Complex = true;
            settingsBuyProducts.MainSettings.IsAddMake = false;
            settingsBuyProducts.MainSettings.SumDublicate = false;
            settingsBuyProducts.MainSettings.SumDublicateKomplekts = true;
            settingsBuyProducts.MainSettings.ExpansionNodes = true;
            settingsBuyProducts.MainSettings.IsCalculateCountSelObjectByRemark = false;

            return settingsBuyProducts;
        }

        private void makeReportButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void chBoxAddModify_CheckedChanged(object sender, EventArgs e)
        {
            if (chBoxAddModify.Checked)
            {
                grBoxModifySpec.Enabled = true;
            }
            else
            {
                grBoxModifySpec.Enabled = false;
            }
        }
    }
}
