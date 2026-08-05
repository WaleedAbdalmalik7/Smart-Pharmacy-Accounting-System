using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.SystemManagement.view.dailogForm.System_Initialization.Model
{
    public static class AllFunaction
    {
        public static void ChoseImage(PictureBox image,Label message)
        {
            if (image.Image != null)
            {
                ForEmtyFeild _ForEmtyFeild = new ForEmtyFeild(message.Text);
                _ForEmtyFeild.ShowDialog();
                return;
            }
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر صورة";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string imagePath = ofd.FileName;
                    image.Image = Image.FromFile(imagePath);
                }
            }
        }
        public static void clearImage(PictureBox image)
        {
            if (image.Image != null)
            {
                image.Image.Dispose();
                image.Image = null;
            }
        }
    }
}
