using CustomControls.RJControls;
using System;
using System.Linq;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;

namespace system_optemos.Feature.SystemManagement.view.dailogForm.UserManagement.Model
{
    public class UserDB
    {
        DAL.UserTable _user;
        public void Save(
            RJTextBox Name,
            RJTextBox Phone,
            RJTextBox Address,
            RJTextBox Password,
            RJTextBox Code,
            ComboBox _UserType,
            ComboBox _UserQualification,
            CheckBox checkBox
            )
        {
            //هاذا يعمل على تعريف الانستانت يعني اتصال جديد
            var db=new DAL.dbDataContext();
            if(_user.ID == 0)
            db.UserTables.InsertOnSubmit(_user);
            else
                db.UserTables.Attach(_user);

            _user.Name = Name.Texts;
            _user.Phone = Phone.Texts;
            _user.Address = Address.Texts;
            _user.Password = Password.Texts;
            _user.Code = Convert.ToInt32(Code.Texts);
            _user.UserType = _UserType.Text;
            _user.UserQualification = _UserQualification.Text;
            _user.InactiveToUse=checkBox.Checked;

            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }

        public void New(
            RJTextBox Name,
            RJTextBox Phone,
            RJTextBox Address,
            RJTextBox Password2,
            RJTextBox Password,
            RJTextBox Code,
            ComboBox _UserType,
            ComboBox _UserQualification,
               CheckBox checkBox
            )
        {
           
                _user = new DAL.UserTable();
            Name.Texts = _user.Name;
            Phone.Texts = _user.Phone;
            Address.Texts = _user.Address;
            Password.Texts = _user.Password;
            Password2.Texts = _user.Password;
            Code.Texts = _user.Code.ToString();
            _UserType.Text = _user.UserType;
            _UserQualification.Text = _user.UserQualification;
            checkBox.Checked = Convert.ToBoolean(_user.InactiveToUse);
        }

        public void SelectedData(DataGridView gridView, ComboBox _UserType, ComboBox _UserQualification)
        {
            var db = new DAL.dbDataContext();
            gridView.AutoGenerateColumns = false;
            gridView.DataSource = db.UserTables;

            var DataUserType = db.UserTables
               .Select(c => new{c.ID, c.UserType})
               .ToList();
            _UserType.DataSource = DataUserType;
            _UserType.DisplayMember = "UserType";
            _UserType.ValueMember = "ID";

            var DataUserQualification = db.UserTables
               .Select(c => new{c.ID, c.UserQualification})
               .ToList();
            _UserQualification.DataSource = DataUserQualification;
            _UserQualification.DisplayMember = "UserQualification";
            _UserQualification.ValueMember = "ID";

        }
        public void SlectedFromDataGridView(
            int id,
            RJTextBox Name,
            RJTextBox Phone,
            RJTextBox Address,
            RJTextBox Password2,
            RJTextBox Password,
            RJTextBox Code,
            ComboBox _UserType,
            ComboBox _UserQualification,
             CheckBox checkBox
            )
        {
            var db = new DAL.dbDataContext();
            _user = db.UserTables .Where(s => s.ID==id).First();

            Name.Texts = _user.Name;
            Phone.Texts = _user.Phone;
            Address.Texts = _user.Address;
            Password.Texts = _user.Password;
            Password2.Texts = _user.Password;
            Code.Texts = _user.Code.ToString();
            _UserType.Text = _user.UserType;
            _UserQualification.Text = _user.UserQualification;
            checkBox.Checked = Convert.ToBoolean(_user.InactiveToUse);
        }
      public  void SearchData(DataGridView gridView,string keyword)
        {
            var db = new DAL.dbDataContext();
            var data = db.UserTables.Where(p =>
                                p.Name.Contains(keyword) 
                         )
                         .Select(p => new
                         {
                             p.Name,
                             p.Code,
                             p.Address,
                             p.Phone,
                             p.Password,
                             p.UserQualification,
                             p.UserType
                         })
                         .ToList();

            gridView.AutoGenerateColumns = false;
            gridView.DataSource = data;
        }
        public void DeleteData()
        {
            bool result;
            using (DeleteForm _DeleteForm = new DeleteForm())
            {
                result = _DeleteForm.ShowDialog() == DialogResult.OK;
            }
            if (result)
            {
                var db = new DAL.dbDataContext();
                db.UserTables.Attach(_user);
                db.UserTables.DeleteOnSubmit(_user);
                db.SubmitChanges();
                successfulDeleted _successfulDeleted = new successfulDeleted();
                _successfulDeleted.ShowDialog();
            }
            else
            {

            }
            
        }
        //هاذاه تستخدم لاسم الصيدلية فقط لا غير
        /*
        public static void InsertUpDateData(RJTextBox Name, RJTextBox Phone, RJTextBox Address, RJTextBox Password)
        {
            DAL.dbDataContext db = new DAL.dbDataContext();
            DAL.UserTable _user = db.UserTables.FirstOrDefault();
            if(_user == null)
            {
                _user= new DAL.UserTable();
                db.UserTables.InsertOnSubmit(_user);
            }
            _user.Name = Name.Texts;
            _user.Phone = Phone.Texts;
            _user.Address = Address.Texts;
            _user.Password = Password.Texts;
            db.SubmitChanges();
            OkSave _OkSave = new OkSave();
            _OkSave.ShowDialog();
        }
        public static void SelectData(RJTextBox Name, RJTextBox Phone, RJTextBox Address, RJTextBox Password)
        {
            DAL.dbDataContext db =new DAL.dbDataContext();
            DAL.UserTable _user= db.UserTables.FirstOrDefault();
            if (_user == null)
                return;
              Name.Texts= _user.Name;
              Phone.Texts= _user.Phone;
              Address.Texts= _user.Address;
              Password.Texts= _user.Password;
        }
        */

    }
}
