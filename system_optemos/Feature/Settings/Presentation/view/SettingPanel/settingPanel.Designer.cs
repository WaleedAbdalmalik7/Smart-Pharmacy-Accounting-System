namespace system_optemos.Feature.Settings.Presentation.view.SettingPanel
{
    partial class settingPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(settingPanel));
            this.ControlBoxPanel = new CustomControls.Container3d();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.ThemeCombo = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.LanguageCombo = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.container3d1 = new CustomControls.Container3d();
            this.btnSave = new CustomControls.Button3d();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.ControlBoxPanel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.container3d1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // ControlBoxPanel
            // 
            resources.ApplyResources(this.ControlBoxPanel, "ControlBoxPanel");
            this.ControlBoxPanel.BackColor = System.Drawing.Color.Transparent;
            this.ControlBoxPanel.Controls.Add(this.tableLayoutPanel1);
            this.ControlBoxPanel.Name = "ControlBoxPanel";
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // ThemeCombo
            // 
            resources.ApplyResources(this.ThemeCombo, "ThemeCombo");
            this.ThemeCombo.FormattingEnabled = true;
            this.ThemeCombo.Items.AddRange(new object[] {
            resources.GetString("ThemeCombo.Items"),
            resources.GetString("ThemeCombo.Items1")});
            this.ThemeCombo.Name = "ThemeCombo";
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.LanguageCombo, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.label11, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.ThemeCombo, 1, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // LanguageCombo
            // 
            resources.ApplyResources(this.LanguageCombo, "LanguageCombo");
            this.LanguageCombo.FormattingEnabled = true;
            this.LanguageCombo.Items.AddRange(new object[] {
            resources.GetString("LanguageCombo.Items"),
            resources.GetString("LanguageCombo.Items1")});
            this.LanguageCombo.Name = "LanguageCombo";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // container3d1
            // 
            resources.ApplyResources(this.container3d1, "container3d1");
            this.container3d1.BackColor = System.Drawing.Color.Transparent;
            this.container3d1.Controls.Add(this.tableLayoutPanel2);
            this.container3d1.Name = "container3d1";
            // 
            // btnSave
            // 
            resources.ApplyResources(this.btnSave, "btnSave");
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BorderColor = System.Drawing.Color.Gray;
            this.btnSave.BorderRadius = 5;
            this.btnSave.BorderWidth = 1;
            this.btnSave.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnSave.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btnSave.Image = null;
            this.btnSave.ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btnSave.ImageSize = new System.Drawing.Size(24, 24);
            this.btnSave.LineSpacing = 1F;
            this.btnSave.Name = "btnSave";
            this.btnSave.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnSave.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSave.ShadowOffset = 4;
            this.btnSave.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.TextPadding = new System.Windows.Forms.Padding(5);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(this.tableLayoutPanel3, "tableLayoutPanel3");
            this.tableLayoutPanel3.Controls.Add(this.btnSave, 0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            // 
            // settingPanel
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.container3d1);
            this.Controls.Add(this.ControlBoxPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "settingPanel";
            this.ControlBoxPanel.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.container3d1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.Container3d ControlBoxPanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ThemeCombo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private CustomControls.Container3d container3d1;
        private System.Windows.Forms.ComboBox LanguageCombo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label11;
        private CustomControls.Button3d btnSave;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
    }
}