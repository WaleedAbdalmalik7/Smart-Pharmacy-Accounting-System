using CustomControls;
using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.SystemManagement.view.dailogForm.UserManagement.Model
{
    public static class ALl_funaction_for_user
    {
        public static void SwitchIcon(RJTextBox textBox)
        {
            if (textBox.PasswordChar == false)
            {
                textBox.PasswordChar = true;
                textBox.TrailingIcon = global::system_optemos.Properties.Resources.hidden_Eye;
            }
            else
            {
                textBox.PasswordChar = false;
                textBox.TrailingIcon = global::system_optemos.Properties.Resources.eye_show;
            }
        }
        public static void enabTextBox(bool isbool, params Object[] obj)
        {
            foreach (object o in obj)
            {
                
                if (o is RJTextBox tex)
                {
                    tex.ReadOnly = isbool;
                }
            }
        } 
        public static void enabButton(bool isbool, params Object[] obj)
        {
            foreach (object o in obj)
            {
                if (o is Button3d btn)
                {
                    btn.Enabled = isbool;
                }
            }
        } 
        public static void enabComboBox(bool isbool, params Object[] obj)
        {
            foreach (object o in obj)
            {
                if (o is ComboBox btn)
                {
                    btn.Enabled = isbool;
                }
            }
        }
  
    }
}
