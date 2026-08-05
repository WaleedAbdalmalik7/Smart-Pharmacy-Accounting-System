using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.Home.Presentation.view;

namespace system_optemos.Feature.LoginScreen.Presentation.view.splashView
{
    public partial class SplashView : Form
    {
        private Form _loginForm;
        public SplashView(Form loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;
        }

        private void circularProgressBar1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (circularProgressBar1.Value == 100)
            {
                timer1.Stop();

                HomeScreen p = new HomeScreen();
                p.Show();

                _loginForm.Hide();

            }
            else
            {
                circularProgressBar1.Value += 1;
                label_val.Text = (Convert.ToInt32(label_val.Text) + 1).ToString();
            }
        }

        private void SplashView_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}
