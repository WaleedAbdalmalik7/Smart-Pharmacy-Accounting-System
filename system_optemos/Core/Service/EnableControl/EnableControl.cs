using CustomControls;
using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Core.Service.EnableControl
{
    public static class EnableControl
    {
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
        public static void enabControl(bool isbool, params Object[] obj)
        {
            foreach (object o in obj)
            {
                if (o is Control btn)
                {
                    btn.Enabled = isbool;
                }
            }
        }

    }
}

