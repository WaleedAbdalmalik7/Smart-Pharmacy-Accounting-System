using CustomControls.RJControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.SystemManagement.view.dailogForm.System_Initialization.Model
{
    public static class System_Initialization_DB
    {
        
       public static void InsertUpDateData(
           RJTextBox Name,
           RJTextBox ForignName,
           RJTextBox Phone,
           RJTextBox mobile,
           RJTextBox Address,
           PictureBox image
           )
       {
           DAL.dbDataContext db = new DAL.dbDataContext();

           DAL.Pharma_Info _user = db.Pharma_Infos.FirstOrDefault();

           if(_user == null)
           {
               _user= new DAL.Pharma_Info();
               db.Pharma_Infos.InsertOnSubmit(_user);
           }
           _user.PharmaName = Name.Texts;
           _user.FroeignName = ForignName.Texts;
           _user.Phone = Phone.Texts;
           _user.Mobile = mobile.Texts;
           _user.Address = Address.Texts;
           _user.image = ImageToByteArray(image.Image);
            db.SubmitChanges();
           OkSave _OkSave = new OkSave();
           _OkSave.ShowDialog();
       }
       public static void SelectData(
           RJTextBox Name,
           RJTextBox ForignName,
           RJTextBox Phone,
           RJTextBox mobile,
           RJTextBox Address,
           PictureBox image
           )
       {
           DAL.dbDataContext db =new DAL.dbDataContext();
           DAL.Pharma_Info pharma = db.Pharma_Infos.FirstOrDefault();
           if (pharma == null)
               return;
             Name.Texts= pharma.PharmaName;
            ForignName.Texts= pharma.PharmaName;
             Phone.Texts= pharma.Phone;
            mobile.Texts= pharma.Mobile;
             Address.Texts= pharma.Address;

            if (pharma.image != null)
            {
                image.Image = ByteArrayToImage(pharma.image.ToArray());
            }
            else
            {
                image.Image = null; // أو صورة افتراضية
            }
        }
        public static void SelectedData(DataGridView gridView)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.Pharma_Infos;

          

        }

        public static byte[] ImageToByteArray(Image image)
        {
            if (image == null) return null;

            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);
                return ms.ToArray();
            }
        }
        public static Image ByteArrayToImage(byte[] data)
        {
            if (data == null || data.Length == 0)
                return null;

            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }
        }

    }
}
