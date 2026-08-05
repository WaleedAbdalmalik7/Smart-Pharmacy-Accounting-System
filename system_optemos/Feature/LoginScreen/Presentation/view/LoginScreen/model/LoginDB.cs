using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave;
using system_optemos.Feature.LoginScreen.Presentation.view.splashView;

namespace system_optemos.Feature.LoginScreen.Presentation.view.LoginScreen.model
{
    public static class LoginDB
    {
      public  static String _userName;
       public static void Login(string username, string password,Panel _panel,Form _fomr)
        {
            var db = new DAL.dbDataContext();
            var _user = db.UserTables
                         .FirstOrDefault(u =>
                             u.Name == username &&
                             u.Password == password
                         );
            if(_user == null)
            {
                falseMessage _falseMessage = new falseMessage();
                _falseMessage.ShowDialog();
                return;
            }
            bool isInactive = _user.InactiveToUse ?? false;

            if (isInactive)
            {
                GrantingPermissions _GrantingPermissions = new GrantingPermissions();
                _GrantingPermissions.ShowDialog();
                return;
            }
          
                _userName = _user.Name;
                SplashView _SplashView = new SplashView(_fomr) { TopLevel = false, TopMost = true };
                _SplashView.Dock = DockStyle.Fill;
                _panel.Controls.Clear();
                _panel.Controls.Add(_SplashView);
                _SplashView.Show();
            
        }
        public static void SelectedDataForUserNAme(ComboBox userName)
        {
            var db = new DAL.dbDataContext();
            var DataUserName = db.UserTables
               .Select(c => new { c.ID, c.Name })
               .ToList();
            userName.DataSource = DataUserName;
            userName.DisplayMember = "Name";
            userName.ValueMember = "ID";

        }
   
    }
}
