using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingItems.Model
{
    public static class AllFunactionForitem
    {
        public static void getTextForLeble(ComboBox com, Label txtLAbel, string txtSaved)
        {
            if (com.SelectedItem != null)
            {
                string comboText = com.GetItemText(com.SelectedItem);

                if (!string.IsNullOrEmpty(comboText) && !comboText.Contains("UnitName"))
                {
                    txtLAbel.Text = $"{txtSaved}{comboText} =";
                    return;
                }

            }
            else
            {
                txtLAbel.Text = txtSaved;
            }

        }  
        public static void getTextForLeble2(ComboBox com, Label txtLAbel)
        {
            if (com.SelectedItem != null)
            {
                string comboText = com.GetItemText(com.SelectedItem);

                if (!string.IsNullOrEmpty(comboText) && !comboText.Contains("UnitName"))
                {
                    txtLAbel.Text = $"{comboText}";
                    return;
                }

            }
            else
            {
                txtLAbel.Text = "";
            }

        }
        public static void saleprciadd(RJTextBox percent, RJTextBox secoundValue)
        {
            if (decimal.TryParse(percent.Texts, out decimal _percent) &&
                decimal.TryParse(secoundValue.Texts, out decimal _value))
            {
                decimal result = _value + (_value * (_percent / 100));
                secoundValue.Texts = result.ToString("0.00");
            }
        }
    }
}
