namespace system_optemos.AI.Forms
{
    partial class ForecastForm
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
            this.lblDrug = new System.Windows.Forms.Label();
            this.cmbDrugs = new System.Windows.Forms.ComboBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblDrug);
            this.panelHeader.Controls.Add(this.cmbDrugs);
            this.panelHeader.Controls.Add(this.lblDays);
            this.panelHeader.Controls.Add(this.numDays);
            this.panelHeader.Controls.Add(this.btnRun);
            this.panelHeader.Controls.Add(this.btnExport);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.panelHeader.Size = new System.Drawing.Size(800, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblDrug
            // 
            this.lblDrug.AutoSize = true;
            this.lblDrug.ForeColor = System.Drawing.Color.White;
            this.lblDrug.Location = new System.Drawing.Point(10, 25);
            this.lblDrug.Name = "lblDrug";
            this.lblDrug.Size = new System.Drawing.Size(75, 20);
            this.lblDrug.TabIndex = 0;
            this.lblDrug.Text = "اختر الدواء:";
            // 
            // cmbDrugs
            // 
            this.cmbDrugs.BackColor = System.Drawing.Color.White;
            this.cmbDrugs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDrugs.ForeColor = System.Drawing.Color.Black;
            this.cmbDrugs.FormattingEnabled = true;
            this.cmbDrugs.Location = new System.Drawing.Point(90, 22);
            this.cmbDrugs.Name = "cmbDrugs";
            this.cmbDrugs.Size = new System.Drawing.Size(250, 28);
            this.cmbDrugs.TabIndex = 1;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.ForeColor = System.Drawing.Color.White;
            this.lblDays.Location = new System.Drawing.Point(350, 25);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(43, 20);
            this.lblDays.TabIndex = 2;
            this.lblDays.Text = "الأيام:";
            // 
            // numDays
            // 
            this.numDays.BackColor = System.Drawing.Color.White;
            this.numDays.Location = new System.Drawing.Point(400, 22);
            this.numDays.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numDays.Minimum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numDays.Name = "numDays";
            this.numDays.Size = new System.Drawing.Size(80, 27);
            this.numDays.TabIndex = 3;
            this.numDays.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnRun.Location = new System.Drawing.Point(500, 20);
            this.btnRun.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(120, 30);
            this.btnRun.TabIndex = 4;
            this.btnRun.Text = "عرض التنبؤ";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnExport.Location = new System.Drawing.Point(620, 20);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 30);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "📥 PDF";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // webView
            // 
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.Location = new System.Drawing.Point(0, 70);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(800, 530);
            this.webView.TabIndex = 1;
            this.webView.ZoomFactor = 1D;
            // 
            // ForecastForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.webView);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ForecastForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تنبؤ المبيعات - Prophet";
            this.Load += new System.EventHandler(this.ForecastForm_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblDrug;
        private System.Windows.Forms.ComboBox cmbDrugs;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnExport;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}