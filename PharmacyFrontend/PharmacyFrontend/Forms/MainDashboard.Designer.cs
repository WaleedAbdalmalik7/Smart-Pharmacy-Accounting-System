namespace PharmacyFrontend.Forms
{
    partial class MainDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnCredit = new System.Windows.Forms.Button();
            this.btnMarket = new System.Windows.Forms.Button();
            this.btnEDA = new System.Windows.Forms.Button();
            this.btnExpiry = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnForecast = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.welcomeCard = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.panelSidebar.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.Lavender;
            this.panelSidebar.Controls.Add(this.btnCredit);
            this.panelSidebar.Controls.Add(this.btnMarket);
            this.panelSidebar.Controls.Add(this.btnEDA);
            this.panelSidebar.Controls.Add(this.btnExpiry);
            this.panelSidebar.Controls.Add(this.btnStock);
            this.panelSidebar.Controls.Add(this.btnForecast);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panelSidebar.Size = new System.Drawing.Size(280, 600);
            this.panelSidebar.TabIndex = 0;
            this.panelSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSidebar_Paint);
            // 
            // btnCredit
            // 
            this.btnCredit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnCredit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCredit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCredit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnCredit.Location = new System.Drawing.Point(0, 451);
            this.btnCredit.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.btnCredit.Name = "btnCredit";
            this.btnCredit.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnCredit.Size = new System.Drawing.Size(280, 60);
            this.btnCredit.TabIndex = 5;
            this.btnCredit.Text = "💳 التنبؤ بمخاطر العملاء";
            this.btnCredit.UseVisualStyleBackColor = false;
            this.btnCredit.Click += new System.EventHandler(this.btnCredit_Click);
            // 
            // btnMarket
            // 
            this.btnMarket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnMarket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarket.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMarket.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnMarket.Location = new System.Drawing.Point(0, 376);
            this.btnMarket.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.btnMarket.Name = "btnMarket";
            this.btnMarket.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnMarket.Size = new System.Drawing.Size(280, 60);
            this.btnMarket.TabIndex = 4;
            this.btnMarket.Text = "📈 التنبؤ بحركة السوق";
            this.btnMarket.UseVisualStyleBackColor = false;
            this.btnMarket.Click += new System.EventHandler(this.btnMarket_Click);
            // 
            // btnEDA
            // 
            this.btnEDA.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnEDA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEDA.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEDA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnEDA.Location = new System.Drawing.Point(0, 301);
            this.btnEDA.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.btnEDA.Name = "btnEDA";
            this.btnEDA.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnEDA.Size = new System.Drawing.Size(280, 60);
            this.btnEDA.TabIndex = 3;
            this.btnEDA.Text = "📊 التحليل الاسبوعي";
            this.btnEDA.UseVisualStyleBackColor = false;
            this.btnEDA.Click += new System.EventHandler(this.btnEDA_Click);
            // 
            // btnExpiry
            // 
            this.btnExpiry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnExpiry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpiry.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnExpiry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnExpiry.Location = new System.Drawing.Point(0, 226);
            this.btnExpiry.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.btnExpiry.Name = "btnExpiry";
            this.btnExpiry.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnExpiry.Size = new System.Drawing.Size(280, 60);
            this.btnExpiry.TabIndex = 2;
            this.btnExpiry.Text = "⏰ الصلاحيات والخسارة المالية";
            this.btnExpiry.UseVisualStyleBackColor = false;
            this.btnExpiry.Click += new System.EventHandler(this.btnExpiry_Click);
            // 
            // btnStock
            // 
            this.btnStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnStock.Location = new System.Drawing.Point(0, 147);
            this.btnStock.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.btnStock.Name = "btnStock";
            this.btnStock.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnStock.Size = new System.Drawing.Size(280, 60);
            this.btnStock.TabIndex = 1;
            this.btnStock.Text = "📦 التنبؤ بحركة المخزون";
            this.btnStock.UseVisualStyleBackColor = false;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnForecast
            // 
            this.btnForecast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnForecast.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForecast.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnForecast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnForecast.Location = new System.Drawing.Point(0, 72);
            this.btnForecast.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);
            this.btnForecast.Name = "btnForecast";
            this.btnForecast.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnForecast.Size = new System.Drawing.Size(280, 60);
            this.btnForecast.TabIndex = 0;
            this.btnForecast.Text = "📈 التنبؤ بمبيعات الادوية";
            this.btnForecast.UseVisualStyleBackColor = false;
            this.btnForecast.Click += new System.EventHandler(this.btnForecast_Click);
            // 
            // panelContent
            // 
            this.panelContent.Controls.Add(this.welcomeCard);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(280, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.panelContent.Size = new System.Drawing.Size(920, 600);
            this.panelContent.TabIndex = 1;
            this.panelContent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContent_Paint);
            // 
            // welcomeCard
            // 
            this.welcomeCard.BackColor = System.Drawing.Color.White;
            this.welcomeCard.Location = new System.Drawing.Point(100, 100);
            this.welcomeCard.Name = "welcomeCard";
            this.welcomeCard.Size = new System.Drawing.Size(600, 400);
            this.welcomeCard.TabIndex = 0;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.lblWelcome.Location = new System.Drawing.Point(200, 150);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(300, 55);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "أهلاً بك في الصيدلية";
            // 
            // MainDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 600);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MainDashboard";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الصيدلي الذكي AI";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainDashboard_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel welcomeCard;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnForecast;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnExpiry;
        private System.Windows.Forms.Button btnEDA;
        private System.Windows.Forms.Button btnMarket;
        private System.Windows.Forms.Button btnCredit;
       
    }
}