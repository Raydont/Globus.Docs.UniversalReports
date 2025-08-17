using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Presentation.Forms
{
    public partial class IndicationForm : Form
    {
        public IndicationForm()
        {
            InitializeComponent();
            Show();
            Visible = true;
        }

        private void buttonCansel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void WriteToLog(string line)
        {
            DateTime now = DateTime.Now;
            string s = String.Format("[{0:yyyy-MM-dd_HH:mm:ss}] {1}\r\n", now, line);
            LogTextBox.AppendText(s);
            Application.DoEvents();
        }



        public void SetProgressBar(int countObjects)
        {
            WriteToLog(string.Format("Загружено {0} объектов", countObjects));
            progressBar.Minimum = 0;
            progressBar.Maximum = countObjects;
            progressBar.Step = 1;
        }

        public void SetPersent(string nameObject)
        {
            WriteToLog("Добавлен " + nameObject);
            progressBar.PerformStep();
            var persent = ((double)progressBar.Value / (double)progressBar.Maximum) * 100;
            progressBar.Text = "Добавлено " + progressBar.Value.ToString() + " из " + progressBar.Maximum.ToString() + " (" + Math.Round(persent, 2).ToString() + "%)";
        }
    }
}
