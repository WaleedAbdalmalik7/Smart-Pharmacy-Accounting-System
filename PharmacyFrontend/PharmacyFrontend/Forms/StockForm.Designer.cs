namespace PharmacyFrontend.Forms
{
    partial class StockForm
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
            this.topPanel = new System.Windows.Forms.Panel();
            this.kpiPanel = new System.Windows.Forms.Panel();
            this.cardCrit = new System.Windows.Forms.Panel();
            this.lblCritical = new System.Windows.Forms.Label();
            this.lblCritTitle = new System.Windows.Forms.Label();
            this.cardWarn = new System.Windows.Forms.Panel();
            this.lblWarning = new System.Windows.Forms.Label();
            this.lblWarnTitle = new System.Windows.Forms.Label();
            this.cardSafe = new System.Windows.Forms.Panel();
            this.lblSafe = new System.Windows.Forms.Label();
            this.lblSafeTitle = new System.Windows.Forms.Label();
            this.cardNear = new System.Windows.Forms.Panel();
            this.lblNearest = new System.Windows.Forms.Label();
            this.lblNearTitle = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.lblDays = new System.Windows.Forms.Label();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.lblRisk = new System.Windows.Forms.Label();
            this.cmbRiskFilter = new System.Windows.Forms.ComboBox();
            this.btnUpdatePredictions = new System.Windows.Forms.Button();
            this.btnRebuildModels = new System.Windows.Forms.Button();
            this.btnSystemRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.topPanel.SuspendLayout();
            this.kpiPanel.SuspendLayout();
            this.cardCrit.SuspendLayout();
            this.cardWarn.SuspendLayout();
            this.cardSafe.SuspendLayout();
            this.cardNear.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.White;
            this.topPanel.Controls.Add(this.kpiPanel);
            this.topPanel.Controls.Add(this.pnlFilters);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.topPanel.Size = new System.Drawing.Size(1167, 169);
            this.topPanel.TabIndex = 0;
            this.topPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.topPanel_Paint);
            // 
            // kpiPanel
            // 
            this.kpiPanel.Controls.Add(this.cardCrit);
            this.kpiPanel.Controls.Add(this.cardWarn);
            this.kpiPanel.Controls.Add(this.cardSafe);
            this.kpiPanel.Controls.Add(this.cardNear);
            this.kpiPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiPanel.Location = new System.Drawing.Point(20, 70);
            this.kpiPanel.Name = "kpiPanel";
            this.kpiPanel.Size = new System.Drawing.Size(1127, 89);
            this.kpiPanel.TabIndex = 1;
            // 
            // cardCrit
            // 
            this.cardCrit.BackColor = System.Drawing.Color.White;
            this.cardCrit.Controls.Add(this.lblCritical);
            this.cardCrit.Controls.Add(this.lblCritTitle);
            this.cardCrit.Location = new System.Drawing.Point(10, 0);
            this.cardCrit.Name = "cardCrit";
            this.cardCrit.Size = new System.Drawing.Size(180, 80);
            this.cardCrit.TabIndex = 0;
            // 
            // lblCritical
            // 
            this.lblCritical.AutoSize = true;
            this.lblCritical.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCritical.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.lblCritical.Location = new System.Drawing.Point(50, 35);
            this.lblCritical.Name = "lblCritical";
            this.lblCritical.Size = new System.Drawing.Size(43, 50);
            this.lblCritical.TabIndex = 1;
            this.lblCritical.Text = "0";
            // 
            // lblCritTitle
            // 
            this.lblCritTitle.AutoSize = true;
            this.lblCritTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblCritTitle.Location = new System.Drawing.Point(50, 10);
            this.lblCritTitle.Name = "lblCritTitle";
            this.lblCritTitle.Size = new System.Drawing.Size(131, 20);
            this.lblCritTitle.TabIndex = 0;
            this.lblCritTitle.Text = "🔴 الأصناف الحرجة";
            // 
            // cardWarn
            // 
            this.cardWarn.BackColor = System.Drawing.Color.White;
            this.cardWarn.Controls.Add(this.lblWarning);
            this.cardWarn.Controls.Add(this.lblWarnTitle);
            this.cardWarn.Location = new System.Drawing.Point(200, 0);
            this.cardWarn.Name = "cardWarn";
            this.cardWarn.Size = new System.Drawing.Size(180, 80);
            this.cardWarn.TabIndex = 1;
            // 
            // lblWarning
            // 
            this.lblWarning.AutoSize = true;
            this.lblWarning.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblWarning.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.lblWarning.Location = new System.Drawing.Point(50, 35);
            this.lblWarning.Name = "lblWarning";
            this.lblWarning.Size = new System.Drawing.Size(43, 50);
            this.lblWarning.TabIndex = 1;
            this.lblWarning.Text = "0";
            // 
            // lblWarnTitle
            // 
            this.lblWarnTitle.AutoSize = true;
            this.lblWarnTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblWarnTitle.Location = new System.Drawing.Point(50, 10);
            this.lblWarnTitle.Name = "lblWarnTitle";
            this.lblWarnTitle.Size = new System.Drawing.Size(114, 20);
            this.lblWarnTitle.TabIndex = 0;
            this.lblWarnTitle.Text = "🟡 تحت المراقبة";
            // 
            // cardSafe
            // 
            this.cardSafe.BackColor = System.Drawing.Color.White;
            this.cardSafe.Controls.Add(this.lblSafe);
            this.cardSafe.Controls.Add(this.lblSafeTitle);
            this.cardSafe.Location = new System.Drawing.Point(390, 0);
            this.cardSafe.Name = "cardSafe";
            this.cardSafe.Size = new System.Drawing.Size(180, 80);
            this.cardSafe.TabIndex = 2;
            // 
            // lblSafe
            // 
            this.lblSafe.AutoSize = true;
            this.lblSafe.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblSafe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.lblSafe.Location = new System.Drawing.Point(50, 35);
            this.lblSafe.Name = "lblSafe";
            this.lblSafe.Size = new System.Drawing.Size(43, 50);
            this.lblSafe.TabIndex = 1;
            this.lblSafe.Text = "0";
            // 
            // lblSafeTitle
            // 
            this.lblSafeTitle.AutoSize = true;
            this.lblSafeTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSafeTitle.Location = new System.Drawing.Point(50, 10);
            this.lblSafeTitle.Name = "lblSafeTitle";
            this.lblSafeTitle.Size = new System.Drawing.Size(125, 20);
            this.lblSafeTitle.TabIndex = 0;
            this.lblSafeTitle.Text = "🟢 الأصناف الآمنة";
            // 
            // cardNear
            // 
            this.cardNear.BackColor = System.Drawing.Color.White;
            this.cardNear.Controls.Add(this.lblNearest);
            this.cardNear.Controls.Add(this.lblNearTitle);
            this.cardNear.Location = new System.Drawing.Point(580, 0);
            this.cardNear.Name = "cardNear";
            this.cardNear.Size = new System.Drawing.Size(180, 80);
            this.cardNear.TabIndex = 3;
            // 
            // lblNearest
            // 
            this.lblNearest.AutoSize = true;
            this.lblNearest.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblNearest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(243)))));
            this.lblNearest.Location = new System.Drawing.Point(50, 35);
            this.lblNearest.Name = "lblNearest";
            this.lblNearest.Size = new System.Drawing.Size(43, 50);
            this.lblNearest.TabIndex = 1;
            this.lblNearest.Text = "0";
            // 
            // lblNearTitle
            // 
            this.lblNearTitle.AutoSize = true;
            this.lblNearTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblNearTitle.Location = new System.Drawing.Point(50, 10);
            this.lblNearTitle.Name = "lblNearTitle";
            this.lblNearTitle.Size = new System.Drawing.Size(94, 20);
            this.lblNearTitle.TabIndex = 0;
            this.lblNearTitle.Text = "⏱️ أقرب نفاد";
            // 
            // pnlFilters
            // 
            this.pnlFilters.Controls.Add(this.lblDays);
            this.pnlFilters.Controls.Add(this.numDays);
            this.pnlFilters.Controls.Add(this.lblRisk);
            this.pnlFilters.Controls.Add(this.cmbRiskFilter);
            this.pnlFilters.Controls.Add(this.btnRebuildModels);
            this.pnlFilters.Controls.Add(this.btnUpdatePredictions);
            this.pnlFilters.Controls.Add(this.btnSystemRefresh);
            this.pnlFilters.Controls.Add(this.btnExport);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(20, 10);
            this.pnlFilters.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(10);
            this.pnlFilters.Size = new System.Drawing.Size(1127, 60);
            this.pnlFilters.TabIndex = 0;
            // 
            // lblDays
            // 
            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDays.Location = new System.Drawing.Point(100, 18);
            this.lblDays.Name = "lblDays";
            this.lblDays.Size = new System.Drawing.Size(128, 23);
            this.lblDays.TabIndex = 0;
            this.lblDays.Text = "فترة التنبؤ (أيام):";
            // 
            // numDays
            // 
            this.numDays.BackColor = System.Drawing.Color.White;
            this.numDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numDays.Location = new System.Drawing.Point(13, 18);
            this.numDays.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDays.Name = "numDays";
            this.numDays.Size = new System.Drawing.Size(70, 27);
            this.numDays.TabIndex = 1;
            this.numDays.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblRisk
            // 
            this.lblRisk.AutoSize = true;
            this.lblRisk.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRisk.Location = new System.Drawing.Point(349, 20);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(98, 23);
            this.lblRisk.TabIndex = 2;
            this.lblRisk.Text = "حالة العرض:";
            // 
            // cmbRiskFilter
            // 
            this.cmbRiskFilter.BackColor = System.Drawing.Color.White;
            this.cmbRiskFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRiskFilter.FormattingEnabled = true;
            this.cmbRiskFilter.Items.AddRange(new object[] {
            "الكل",
            "حرج",
            "تحذير",
            "آمن"});
            this.cmbRiskFilter.Location = new System.Drawing.Point(236, 17);
            this.cmbRiskFilter.Name = "cmbRiskFilter";
            this.cmbRiskFilter.Size = new System.Drawing.Size(100, 28);
            this.cmbRiskFilter.TabIndex = 3;
            // 
            // btnUpdatePredictions
            // 
            this.btnUpdatePredictions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnUpdatePredictions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePredictions.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdatePredictions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnUpdatePredictions.Location = new System.Drawing.Point(755, 15);
            this.btnUpdatePredictions.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnUpdatePredictions.Name = "btnUpdatePredictions";
            this.btnUpdatePredictions.Size = new System.Drawing.Size(160, 30);
            this.btnUpdatePredictions.TabIndex = 4;
            this.btnUpdatePredictions.Text = "🔄 تحديث التنبؤات";
            this.btnUpdatePredictions.UseVisualStyleBackColor = false;
            this.btnUpdatePredictions.Click += new System.EventHandler(this.btnUpdatePredictions_Click);
            // 
            // btnRebuildModels
            // 
            this.btnRebuildModels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnRebuildModels.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRebuildModels.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRebuildModels.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnRebuildModels.Location = new System.Drawing.Point(934, 15);
            this.btnRebuildModels.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnRebuildModels.Name = "btnRebuildModels";
            this.btnRebuildModels.Size = new System.Drawing.Size(160, 30);
            this.btnRebuildModels.TabIndex = 5;
            this.btnRebuildModels.Text = "🧠 إعادة بناء";
            this.btnRebuildModels.UseVisualStyleBackColor = false;
            this.btnRebuildModels.Click += new System.EventHandler(this.btnRebuildModels_Click);
            // 
            // btnSystemRefresh
            // 
            this.btnSystemRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnSystemRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSystemRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSystemRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnSystemRefresh.Location = new System.Drawing.Point(467, 14);
            this.btnSystemRefresh.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnSystemRefresh.Name = "btnSystemRefresh";
            this.btnSystemRefresh.Size = new System.Drawing.Size(150, 30);
            this.btnSystemRefresh.TabIndex = 6;
            this.btnSystemRefresh.Text = "🔃 تحديث النظام";
            this.btnSystemRefresh.UseVisualStyleBackColor = false;
            this.btnSystemRefresh.Click += new System.EventHandler(this.btnSystemRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(253)))), ((int)(((byte)(253)))));
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.btnExport.Location = new System.Drawing.Point(630, 14);
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 30);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "🖨️ PDF";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // webView
            // 
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.Location = new System.Drawing.Point(0, 169);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(1167, 431);
            this.webView.TabIndex = 2;
            this.webView.ZoomFactor = 1D;
            // 
            // StockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1167, 600);
            this.Controls.Add(this.webView);
            this.Controls.Add(this.topPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "StockForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام التنبؤ الذكي للمخزون";
            this.Load += new System.EventHandler(this.StockForm_Load);
            this.topPanel.ResumeLayout(false);
            this.kpiPanel.ResumeLayout(false);
            this.cardCrit.ResumeLayout(false);
            this.cardCrit.PerformLayout();
            this.cardWarn.ResumeLayout(false);
            this.cardWarn.PerformLayout();
            this.cardSafe.ResumeLayout(false);
            this.cardSafe.PerformLayout();
            this.cardNear.ResumeLayout(false);
            this.cardNear.PerformLayout();
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.ComboBox cmbRiskFilter;
        private System.Windows.Forms.Button btnUpdatePredictions;
        private System.Windows.Forms.Button btnRebuildModels;
        private System.Windows.Forms.Button btnSystemRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel kpiPanel;
        private System.Windows.Forms.Panel cardCrit;
        private System.Windows.Forms.Label lblCritical;
        private System.Windows.Forms.Label lblCritTitle;
        private System.Windows.Forms.Panel cardWarn;
        private System.Windows.Forms.Label lblWarning;
        private System.Windows.Forms.Label lblWarnTitle;
        private System.Windows.Forms.Panel cardSafe;
        private System.Windows.Forms.Label lblSafe;
        private System.Windows.Forms.Label lblSafeTitle;
        private System.Windows.Forms.Panel cardNear;
        private System.Windows.Forms.Label lblNearest;
        private System.Windows.Forms.Label lblNearTitle;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}