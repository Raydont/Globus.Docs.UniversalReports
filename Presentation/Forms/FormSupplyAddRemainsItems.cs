using Globus.Docs.UniversalReports.Domain.Model;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Presentation.Forms
{
    public partial class FormSupplyAddRemainsItems : Form
    {
        public List<ReportObject> ReportData = new List<ReportObject>();
        public Dictionary<string, List<ReportObject>> ReportDataByGroup = new Dictionary<string, List<ReportObject>>();
        public FormSupplyAddRemainsItems()
        {
            InitializeComponent();
        }

        private void buttonMoving_Click(object sender, EventArgs e)
        {
            buttonMoving.Enabled = false;
            var reportObject = (ReportObject)listViewNotFoundObjects.FocusedItem.Tag;

            if (reportObject == null)
            {
                return;
            }

            if (ReportDataByGroup.ContainsKey(comboBoxSections.Text))
            {
                ReportDataByGroup[comboBoxSections.Text].Add(reportObject);
            }
            else
            {
                ReportDataByGroup.Add(comboBoxSections.Text, new List<ReportObject> { reportObject });
            }

            foreach(ListViewItem obj in listViewNotFoundObjects.SelectedItems)
            {
                listViewNotFoundObjects.Items.Remove(obj);
            }
            CalcIndex();
        }

        private void buttonAddObjects_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void listViewNotFoundObjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonMoving.Enabled = true;
        }
        private void CalcIndex()
        {
            int i = 0;
            foreach (ListViewItem item in listViewNotFoundObjects.Items)
            {
                i++;
                item.SubItems[0].Text = i.ToString();
            }
        }
    }
}
