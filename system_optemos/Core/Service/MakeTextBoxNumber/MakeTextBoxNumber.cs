using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Core.Service.MakeTextBoxNumber
{
    public static class MakeTextBoxNumber
    {
        public static void SetNumbersOnly(params RJTextBox[] textBox)
        {
            foreach(RJTextBox textBox2 in textBox)
            {
                textBox2.KeyPress += TextBox_KeyPress_NumbersOnly;
            }
        }
        private static void TextBox_KeyPress_NumbersOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }
    }
}
