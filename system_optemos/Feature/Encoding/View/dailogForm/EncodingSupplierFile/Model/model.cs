using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Encoding.View.dailogForm.Medicine_package.Model
{
    public class model
    {
        public class SuplierControls
        {
            public RJTextBox Code { get; set; }
            public RJTextBox Name { get; set; }
            public RJTextBox Address { get; set; }
            public RJTextBox phone { get; set; }
            public RJTextBox mobile { get; set; }
            public RJTextBox email { get; set; }
            public RJTextBox webSite { get; set; }
            public ComboBox GroupName { get; set; }
            public ComboBox AcountTree { get; set; }

            public CheckBox IsAvtive { get; set; }
            public CheckBox AllowEdit { get; set; }
        }
        public class comboBoxGroup
        {
            public ComboBox GroupName { get; set; }
        }
    }
}
