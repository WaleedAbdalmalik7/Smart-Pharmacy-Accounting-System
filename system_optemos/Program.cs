using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForSearch;
using system_optemos.Feature.Home.Presentation.view;
using system_optemos.Feature.LoginScreen.Presentation.view;
using system_optemos.Feature.LoginScreen.Presentation.view.LoginScreen;
using system_optemos.Feature.LoginScreen.Presentation.view.splashView;

namespace system_optemos
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (ConfigurationManager.AppSettings["language"] !=null)
            {
                var lang = ConfigurationManager.AppSettings["language"];
                Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(lang);
                Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo(lang);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new HomeScreen());
            // Application.Run(new SplashView());
            //Application.Run(new LoginScreen());
           // Application.Run(new Form1());

           // Application.Run(new Fmr_Search());
          
        }
    }
}
