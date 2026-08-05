using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Encoding.View.dailogForm.CustomerEncoding.Model
{
    internal class Model
    {
        public class CustomerEncodingControl
        {
            public RJTextBox Code { get; set; }
            public RJTextBox customerName { get; set; }
            public RJTextBox Debt_ceiling { get; set; }
            public RJTextBox Mobile { get; set; }
            public RJTextBox phone { get; set; }
            public RJTextBox email { get; set; }
            public RJTextBox address { get; set; }
            public ComboBox street { get; set; }
            public ComboBox Area { get; set; }
            public CheckBox IsAvtive { get; set; }
        }
    }
}
