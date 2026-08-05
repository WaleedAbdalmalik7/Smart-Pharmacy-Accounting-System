using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Core.Service.ShowAllDailogWindow
{
    public  static class ShowAllDailogWindow
    {
        public static void OpenFormByName(string name)
        {
            var instant=Assembly.GetExecutingAssembly().GetTypes().FirstOrDefault(x => x.Name ==name);
            if (instant != null)
            {
                
                var _form=Activator.CreateInstance(instant) as Form;
                if (Application.OpenForms[_form.Name] != null)
                {
                    _form=Application.OpenForms[_form.Name];
                }
                else
                {
                    _form.Show();
                }
                _form.BringToFront();
            }
        }
        public static void RegisterFlowItemClick(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                ctrl.Click += FlowItem_Click;

                // ربط الحدث بجميع العناصر الداخلية (بشكل متداخل)
                RegisterFlowItemClick(ctrl);
            }

            //foreach (Control ctrl in flow.Controls)
            //{
            //    ctrl.Click += FlowItem_Click;
            //    foreach (Control child in ctrl.Controls)
            //        child.Click += FlowItem_Click;
            //}
        }
        public static void FlowItem_Click(object sender, EventArgs e)
        {
            Control clicked = sender as Control;
            while (clicked != null && clicked.Tag == null)
            {
                clicked = clicked.Parent;
            }

            if (clicked?.Tag != null)
            {
                var tag = clicked.Tag as string;
                if (tag != String.Empty)
                {
                    ShowAllDailogWindow.OpenFormByName(tag);
                }
            }
        }
    }
}
