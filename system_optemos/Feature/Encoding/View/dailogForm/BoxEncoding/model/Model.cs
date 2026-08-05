using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Encoding.View.dailogForm.BoxEncoding.model
{
    internal class Model
    {
      public  class boxControls
        {
            public RJTextBox Code { get; set; }
            public RJTextBox Name { get; set; }


            public ComboBox AccountName { get; set; }
            public ComboBox branch { get; set; }
            public ComboBox Currency_Name { get; set; }

            public CheckBox IsActive { get; set; }
        }
        public class comboBoxControls
        {
            public ComboBox AccountName { get; set; }
            public ComboBox branch { get; set; }
            public ComboBox Currency_Name { get; set; }
        }
    }
}
