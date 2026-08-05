namespace system_optemos.AI.Forms
{
    partial class MarketAnalysisForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) { components.Dispose(); }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblCat = new System.Windows.Forms.Label();
            this.cmbCategories = new System.Windows.Forms.ComboBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.numForecastDays = new System.Windows.Forms.NumericUpDown();
            this.btnForecastCat = new System.Windows.Forms.Button();
            this.btnGlobal = new System.Windows.Forms.Button();
            this.btnSavePdf = new System.Windows.Forms.Button();
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numForecastDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.btnExport);
            this.panelHeader.Controls.Add(this.lblCat);
            this.panelHeader.Controls.Add(this.cmbCategories);
            this.panelHeader.Controls.Add(this.lblDays);
            this.panelHeader.Controls.Add(this.numForecastDays);
            this.panelHeader.Controls.Add(this.btnForecastCat);
            this.panelHeader.Controls.Add(this.btnGlobal);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.panelHeader.Size = new System.Drawing.Size(1083, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(877, 25);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(127, 28);
            this.btnExport.TabIndex = 6;
            this.btnExport.Text = "حفظ ملف pdf";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lblCat
            // 
            this.lblCat.AutoSize = true;
            this.lblCat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCat.ForeColor = System.Drawing.Color.White;
            this.lblCat.Location = new System.Drawing.Point(10, 25);
            this.lblCat.Name = "lblCat";
            this.lblCat.Size = new System.Drawing.Size(94, 28);
            this.lblCat.TabIndex = 0;
            this.lblCat.Text = "اختر الفئة:";
            // 
            // cmbCategories
            // 
            this.cmbCategories.BackColor = System.Drawing.Color.White;
            this.cmbCategories.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategories.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategories.ForeColor = System.Drawing.Color.Black;
            this.cmbCategories.FormattingEnabled = true;
            this.cmbCategories.Location = new System.Drawing.Point(110, 22);
            this.cmbCategories.Name = "cmbCategories";
            this.cmbCategories.Size = new System.Drawing.Size(250, 31);
            this.cmbCategories.TabIndex = 1;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDays.ForeColor = System.Drawing.Color.White;
            this.lblDays.Location = new System.Drawing.Point(370, 25);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(80, 23);
            this.lblDays.TabIndex = 2;
            this.lblDays.Text = "أيام التنبؤ:";
            // 
            // numForecastDays
            // 
            this.numForecastDays.BackColor = System.Drawing.Color.White;
            this.numForecastDays.Location = new System.Drawing.Point(460, 23);
            this.numForecastDays.Maximum = new decimal(new int[] {
            180,
            0,
            0,
            0});
            this.numForecastDays.Minimum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numForecastDays.Name = "numForecastDays";
            this.numForecastDays.Size = new System.Drawing.Size(60, 27);
            this.numForecastDays.TabIndex = 3;
            this.numForecastDays.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // btnForecastCat
            // 
            this.btnForecastCat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnForecastCat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnForecastCat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnForecastCat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnForecastCat.Location = new System.Drawing.Point(530, 20);
            this.btnForecastCat.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnForecastCat.Name = "btnForecastCat";
            this.btnForecastCat.Size = new System.Drawing.Size(120, 30);
            this.btnForecastCat.TabIndex = 4;
            this.btnForecastCat.Text = "تنبؤ بالفئة";
            this.btnForecastCat.UseVisualStyleBackColor = false;
            this.btnForecastCat.Click += new System.EventHandler(this.btnForecastCat_Click);
            // 
            // btnGlobal
            // 
            this.btnGlobal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnGlobal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGlobal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGlobal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnGlobal.Location = new System.Drawing.Point(660, 20);
            this.btnGlobal.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnGlobal.Name = "btnGlobal";
            this.btnGlobal.Size = new System.Drawing.Size(120, 30);
            this.btnGlobal.TabIndex = 5;
            this.btnGlobal.Text = "الأعلى طلباً";
            this.btnGlobal.UseVisualStyleBackColor = false;
            this.btnGlobal.Click += new System.EventHandler(this.btnGlobal_Click);
            // 
            // btnSavePdf
            // 
            this.btnSavePdf.Location = new System.Drawing.Point(0, 0);
            this.btnSavePdf.Name = "btnSavePdf";
            this.btnSavePdf.Size = new System.Drawing.Size(75, 23);
            this.btnSavePdf.TabIndex = 0;
            // 
            // webView
            // 
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.Location = new System.Drawing.Point(0, 70);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(1083, 530);
            this.webView.TabIndex = 1;
            this.webView.ZoomFactor = 1D;
            this.webView.Click += new System.EventHandler(this.webView_Click);
            // 
            // MarketAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1083, 600);
            this.Controls.Add(this.webView);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MarketAnalysisForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تحليل السوق والفئات";
            this.Load += new System.EventHandler(this.MarketAnalysisForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numForecastDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblCat;
        private System.Windows.Forms.ComboBox cmbCategories;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numForecastDays;
        private System.Windows.Forms.Button btnForecastCat;
        private System.Windows.Forms.Button btnGlobal;
        private System.Windows.Forms.Button btnSavePdf;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private System.Windows.Forms.Button btnExport;
    }
}