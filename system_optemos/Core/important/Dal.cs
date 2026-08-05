using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Core.important
{
    public class Dal
    {
        public void SaveAppSettings(string key,string value)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
            config.AppSettings.Settings.Remove(key);
            config.AppSettings.Settings.Add(key,value);

            #region Encryption
            SectionInformation info = config.GetSection("appSettings").SectionInformation;

            if (!info.IsProtected)
            {
                info.ProtectSection("RsaProtectedConfigurationProvider");
                info.ForceSave = true;
            }
            #endregion
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
    }
}
