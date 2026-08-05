using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace system_optemos.Core.dailogShow.ForAllSave.ForAllTextBox
{
    public static class txtBoxCheck
    {
        public static bool CheckIsEmpty(RJTextBox txtBox)
        {
            if (string.IsNullOrWhiteSpace(txtBox.Texts))
            {
                string fieldName = txtBox.PlaceholderText;
                ForEmtyFeild _ForEmtyFeild = new ForEmtyFeild(fieldName);
                _ForEmtyFeild.ShowDialog();
                txtBox.Focus();
                return false;
            }
            return true;
        }
    }
}
