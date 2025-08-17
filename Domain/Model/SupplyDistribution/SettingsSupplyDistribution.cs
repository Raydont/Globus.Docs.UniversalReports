using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Globus.Docs.UniversalReports.Domain.Model.SupplyDistribution
{
    public class SettingsSupplyDistribution
    {
        public string НомерЗаказа = string.Empty;
        public string НомерНарядЗаказа = string.Empty;
        public bool НесколькоФайлов = false;
        public bool ВычислитьСтоимость = false;

        public void SetFormsSettings(
            string номерЗаказа,
            string номерНарядЗаказа, 
            bool несколькоФайлов,
            bool вычислитьСтоимость)
        {
            НомерЗаказа = номерЗаказа;
            НомерНарядЗаказа = номерНарядЗаказа;
            НесколькоФайлов = несколькоФайлов;
            ВычислитьСтоимость = вычислитьСтоимость;
        }

        public ReportSettings MainSettings = new ReportSettings();  
    }
}
