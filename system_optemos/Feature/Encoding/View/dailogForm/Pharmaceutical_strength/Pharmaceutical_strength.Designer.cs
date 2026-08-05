namespace system_optemos.NewFolder2
{
    partial class Pharmaceutical_strength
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pharmaceutical_strength));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PanelButton1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_Delete = new CustomControls.Button3d();
            this.btn_Edite = new CustomControls.Button3d();
            this.btn_save = new CustomControls.Button3d();
            this.btn_Add = new CustomControls.Button3d();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.smoothGroupBox1 = new SmoothGroupBox();
            this.container3d1 = new CustomControls.Container3d();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.txt_ENname = new CustomControls.RJControls.RJTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.checkbox_Inactive = new System.Windows.Forms.CheckBox();
            this.text_Code = new CustomControls.RJControls.RJTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_ARname = new CustomControls.RJControls.RJTextBox();
            this.container3d2 = new CustomControls.Container3d();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label10 = new System.Windows.Forms.Label();
            this.text_search = new CustomControls.RJControls.RJTextBox();
            this.ControlBoxPanel = new Bunifu.UI.WinForms.BunifuPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.bunifuFormControlBox1 = new Bunifu.UI.WinForms.BunifuFormControlBox();
            this.bunifuFormDock1 = new Bunifu.UI.WinForms.BunifuFormDock();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.PanelButton1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.smoothGroupBox1.SuspendLayout();
            this.container3d1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.container3d2.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.ControlBoxPanel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            resources.ApplyResources(this.dataGridView1, "dataGridView1");
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column4,
            this.ID});
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 24;
            this.toolTip1.SetToolTip(this.dataGridView1, resources.GetString("dataGridView1.ToolTip"));
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.DataPropertyName = "Code";
            resources.ApplyResources(this.Column1, "Column1");
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column2.DataPropertyName = "ARname";
            resources.ApplyResources(this.Column2, "Column2");
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column4.DataPropertyName = "ENname";
            resources.ApplyResources(this.Column4, "Column4");
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            resources.ApplyResources(this.ID, "ID");
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            // 
            // PanelButton1
            // 
            resources.ApplyResources(this.PanelButton1, "PanelButton1");
            this.PanelButton1.Controls.Add(this.btn_Delete, 0, 3);
            this.PanelButton1.Controls.Add(this.btn_Edite, 0, 2);
            this.PanelButton1.Controls.Add(this.btn_save, 0, 1);
            this.PanelButton1.Controls.Add(this.btn_Add, 0, 0);
            this.PanelButton1.Name = "PanelButton1";
            this.toolTip1.SetToolTip(this.PanelButton1, resources.GetString("PanelButton1.ToolTip"));
            // 
            // btn_Delete
            // 
            resources.ApplyResources(this.btn_Delete, "btn_Delete");
            this.btn_Delete.BackColor = System.Drawing.Color.Transparent;
            this.btn_Delete.BorderColor = System.Drawing.Color.Gray;
            this.btn_Delete.BorderRadius = 3;
            this.btn_Delete.BorderWidth = 1;
            this.btn_Delete.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_Delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Delete.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_Delete.Image = global::system_optemos.Properties.Resources.delete;
            this.btn_Delete.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_Delete.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_Delete.ImageSize = new System.Drawing.Size(50, 50);
            this.btn_Delete.LineSpacing = 1F;
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_Delete.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Delete.ShadowOffset = 4;
            this.btn_Delete.TextAlignment = System.Drawing.ContentAlignment.BottomRight;
            this.btn_Delete.TextPadding = new System.Windows.Forms.Padding(5);
            this.toolTip1.SetToolTip(this.btn_Delete, resources.GetString("btn_Delete.ToolTip"));
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Edite
            // 
            resources.ApplyResources(this.btn_Edite, "btn_Edite");
            this.btn_Edite.BackColor = System.Drawing.Color.Transparent;
            this.btn_Edite.BorderColor = System.Drawing.Color.Gray;
            this.btn_Edite.BorderRadius = 3;
            this.btn_Edite.BorderWidth = 1;
            this.btn_Edite.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_Edite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Edite.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_Edite.Image = global::system_optemos.Properties.Resources.edit;
            this.btn_Edite.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_Edite.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_Edite.ImageSize = new System.Drawing.Size(50, 50);
            this.btn_Edite.LineSpacing = 1F;
            this.btn_Edite.Name = "btn_Edite";
            this.btn_Edite.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_Edite.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Edite.ShadowOffset = 4;
            this.btn_Edite.TextAlignment = System.Drawing.ContentAlignment.BottomRight;
            this.btn_Edite.TextPadding = new System.Windows.Forms.Padding(5);
            this.toolTip1.SetToolTip(this.btn_Edite, resources.GetString("btn_Edite.ToolTip"));
            this.btn_Edite.Click += new System.EventHandler(this.btn_Edite_Click);
            // 
            // btn_save
            // 
            resources.ApplyResources(this.btn_save, "btn_save");
            this.btn_save.BackColor = System.Drawing.Color.Transparent;
            this.btn_save.BorderColor = System.Drawing.Color.Gray;
            this.btn_save.BorderRadius = 3;
            this.btn_save.BorderWidth = 1;
            this.btn_save.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_save.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_save.Image = global::system_optemos.Properties.Resources._3d_save3;
            this.btn_save.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_save.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_save.ImageSize = new System.Drawing.Size(60, 60);
            this.btn_save.LineSpacing = 1F;
            this.btn_save.Name = "btn_save";
            this.btn_save.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_save.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_save.ShadowOffset = 4;
            this.btn_save.TextAlignment = System.Drawing.ContentAlignment.BottomRight;
            this.btn_save.TextPadding = new System.Windows.Forms.Padding(5);
            this.toolTip1.SetToolTip(this.btn_save, resources.GetString("btn_save.ToolTip"));
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_Add
            // 
            resources.ApplyResources(this.btn_Add, "btn_Add");
            this.btn_Add.BackColor = System.Drawing.Color.Transparent;
            this.btn_Add.BorderColor = System.Drawing.Color.Gray;
            this.btn_Add.BorderRadius = 3;
            this.btn_Add.BorderWidth = 1;
            this.btn_Add.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_Add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Add.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_Add.Image = global::system_optemos.Properties.Resources._3d_add2;
            this.btn_Add.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_Add.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_Add.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_Add.LineSpacing = 1F;
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_Add.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_Add.ShadowOffset = 4;
            this.btn_Add.TextAlignment = System.Drawing.ContentAlignment.BottomRight;
            this.btn_Add.TextPadding = new System.Windows.Forms.Padding(5);
            this.toolTip1.SetToolTip(this.btn_Add, resources.GetString("btn_Add.ToolTip"));
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.smoothGroupBox1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.container3d2, 0, 1);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.toolTip1.SetToolTip(this.tableLayoutPanel2, resources.GetString("tableLayoutPanel2.ToolTip"));
            // 
            // smoothGroupBox1
            // 
            resources.ApplyResources(this.smoothGroupBox1, "smoothGroupBox1");
            this.smoothGroupBox1.BackColor = System.Drawing.Color.White;
            this.smoothGroupBox1.BorderColor = System.Drawing.Color.Gray;
            this.smoothGroupBox1.BorderRadius = 12;
            this.smoothGroupBox1.BorderThickness = 1;
            this.smoothGroupBox1.Controls.Add(this.container3d1);
            this.smoothGroupBox1.ForeColor = System.Drawing.Color.Black;
            this.smoothGroupBox1.HeaderBackColor = System.Drawing.Color.White;
            this.smoothGroupBox1.Name = "smoothGroupBox1";
            this.toolTip1.SetToolTip(this.smoothGroupBox1, resources.GetString("smoothGroupBox1.ToolTip"));
            // 
            // container3d1
            // 
            resources.ApplyResources(this.container3d1, "container3d1");
            this.container3d1.BackColor = System.Drawing.Color.Transparent;
            this.container3d1.Controls.Add(this.tableLayoutPanel3);
            this.container3d1.Name = "container3d1";
            this.toolTip1.SetToolTip(this.container3d1, resources.GetString("container3d1.ToolTip"));
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(this.tableLayoutPanel3, "tableLayoutPanel3");
            this.tableLayoutPanel3.Controls.Add(this.txt_ENname, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.checkbox_Inactive, 3, 1);
            this.tableLayoutPanel3.Controls.Add(this.text_Code, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.label11, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label1, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.txt_ARname, 3, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.toolTip1.SetToolTip(this.tableLayoutPanel3, resources.GetString("tableLayoutPanel3.ToolTip"));
            // 
            // txt_ENname
            // 
            resources.ApplyResources(this.txt_ENname, "txt_ENname");
            this.txt_ENname.BackColor = System.Drawing.Color.White;
            this.txt_ENname.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ENname.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ENname.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_ENname.BorderRadius = 2;
            this.txt_ENname.BorderSize = 1;
            this.txt_ENname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_ENname.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_ENname.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ENname.LeadingIcon = null;
            this.txt_ENname.Multiline = false;
            this.txt_ENname.Name = "txt_ENname";
            this.txt_ENname.PasswordChar = false;
            this.txt_ENname.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_ENname.ReadOnly = true;
            this.txt_ENname.ShowGlow = false;
            this.txt_ENname.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.toolTip1.SetToolTip(this.txt_ENname, resources.GetString("txt_ENname.ToolTip"));
            this.txt_ENname.TrailingIcon = null;
            this.txt_ENname.UnderlinedStyle = false;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            this.toolTip1.SetToolTip(this.label2, resources.GetString("label2.ToolTip"));
            // 
            // checkbox_Inactive
            // 
            resources.ApplyResources(this.checkbox_Inactive, "checkbox_Inactive");
            this.checkbox_Inactive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(0)))), ((int)(((byte)(139)))));
            this.checkbox_Inactive.Name = "checkbox_Inactive";
            this.toolTip1.SetToolTip(this.checkbox_Inactive, resources.GetString("checkbox_Inactive.ToolTip"));
            this.checkbox_Inactive.UseVisualStyleBackColor = true;
            // 
            // text_Code
            // 
            resources.ApplyResources(this.text_Code, "text_Code");
            this.text_Code.BackColor = System.Drawing.Color.White;
            this.text_Code.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.text_Code.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.text_Code.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.text_Code.BorderRadius = 2;
            this.text_Code.BorderSize = 1;
            this.text_Code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.text_Code.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.text_Code.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.text_Code.LeadingIcon = null;
            this.text_Code.Multiline = false;
            this.text_Code.Name = "text_Code";
            this.text_Code.PasswordChar = false;
            this.text_Code.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.text_Code.ReadOnly = true;
            this.text_Code.ShowGlow = false;
            this.text_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.toolTip1.SetToolTip(this.text_Code, resources.GetString("text_Code.ToolTip"));
            this.text_Code.TrailingIcon = null;
            this.text_Code.UnderlinedStyle = false;
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            this.toolTip1.SetToolTip(this.label11, resources.GetString("label11.ToolTip"));
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            this.toolTip1.SetToolTip(this.label1, resources.GetString("label1.ToolTip"));
            // 
            // txt_ARname
            // 
            resources.ApplyResources(this.txt_ARname, "txt_ARname");
            this.txt_ARname.BackColor = System.Drawing.Color.White;
            this.txt_ARname.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ARname.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ARname.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_ARname.BorderRadius = 2;
            this.txt_ARname.BorderSize = 1;
            this.txt_ARname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_ARname.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_ARname.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ARname.LeadingIcon = null;
            this.txt_ARname.Multiline = false;
            this.txt_ARname.Name = "txt_ARname";
            this.txt_ARname.PasswordChar = false;
            this.txt_ARname.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_ARname.ReadOnly = true;
            this.txt_ARname.ShowGlow = false;
            this.txt_ARname.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.toolTip1.SetToolTip(this.txt_ARname, resources.GetString("txt_ARname.ToolTip"));
            this.txt_ARname.TrailingIcon = null;
            this.txt_ARname.UnderlinedStyle = false;
            // 
            // container3d2
            // 
            resources.ApplyResources(this.container3d2, "container3d2");
            this.container3d2.BackColor = System.Drawing.Color.Transparent;
            this.container3d2.Controls.Add(this.tableLayoutPanel6);
            this.container3d2.Name = "container3d2";
            this.toolTip1.SetToolTip(this.container3d2, resources.GetString("container3d2.ToolTip"));
            // 
            // tableLayoutPanel6
            // 
            resources.ApplyResources(this.tableLayoutPanel6, "tableLayoutPanel6");
            this.tableLayoutPanel6.Controls.Add(this.label10, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.text_search, 1, 0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.toolTip1.SetToolTip(this.tableLayoutPanel6, resources.GetString("tableLayoutPanel6.ToolTip"));
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            this.toolTip1.SetToolTip(this.label10, resources.GetString("label10.ToolTip"));
            // 
            // text_search
            // 
            resources.ApplyResources(this.text_search, "text_search");
            this.text_search.BackColor = System.Drawing.Color.White;
            this.text_search.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.text_search.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.text_search.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.text_search.BorderRadius = 2;
            this.text_search.BorderSize = 1;
            this.text_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.text_search.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.text_search.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.text_search.LeadingIcon = global::system_optemos.Properties.Resources._3d_search;
            this.text_search.Multiline = false;
            this.text_search.Name = "text_search";
            this.text_search.PasswordChar = false;
            this.text_search.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.text_search.ReadOnly = false;
            this.text_search.ShowGlow = false;
            this.text_search.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.toolTip1.SetToolTip(this.text_search, resources.GetString("text_search.ToolTip"));
            this.text_search.TrailingIcon = null;
            this.text_search.UnderlinedStyle = false;
            this.text_search._TextChanged += new System.EventHandler(this.text_search__TextChanged);
            // 
            // ControlBoxPanel
            // 
            resources.ApplyResources(this.ControlBoxPanel, "ControlBoxPanel");
            this.ControlBoxPanel.BackgroundColor = System.Drawing.Color.Transparent;
            this.ControlBoxPanel.BorderColor = System.Drawing.Color.Transparent;
            this.ControlBoxPanel.BorderRadius = 3;
            this.ControlBoxPanel.BorderThickness = 1;
            this.ControlBoxPanel.Controls.Add(this.tableLayoutPanel1);
            this.ControlBoxPanel.Controls.Add(this.bunifuFormControlBox1);
            this.ControlBoxPanel.Name = "ControlBoxPanel";
            this.ControlBoxPanel.ShowBorders = true;
            this.toolTip1.SetToolTip(this.ControlBoxPanel, resources.GetString("ControlBoxPanel.ToolTip"));
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.toolTip1.SetToolTip(this.tableLayoutPanel1, resources.GetString("tableLayoutPanel1.ToolTip"));
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Name = "label8";
            this.toolTip1.SetToolTip(this.label8, resources.GetString("label8.ToolTip"));
            // 
            // bunifuFormControlBox1
            // 
            resources.ApplyResources(this.bunifuFormControlBox1, "bunifuFormControlBox1");
            this.bunifuFormControlBox1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuFormControlBox1.BunifuFormDrag = null;
            this.bunifuFormControlBox1.CloseBoxOptions.BackColor = System.Drawing.Color.Transparent;
            this.bunifuFormControlBox1.CloseBoxOptions.BorderRadius = 0;
            this.bunifuFormControlBox1.CloseBoxOptions.Enabled = true;
            this.bunifuFormControlBox1.CloseBoxOptions.EnableDefaultAction = true;
            this.bunifuFormControlBox1.CloseBoxOptions.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.bunifuFormControlBox1.CloseBoxOptions.Icon = ((System.Drawing.Image)(resources.GetObject("bunifuFormControlBox1.CloseBoxOptions.Icon")));
            this.bunifuFormControlBox1.CloseBoxOptions.IconAlt = null;
            this.bunifuFormControlBox1.CloseBoxOptions.IconColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.CloseBoxOptions.IconHoverColor = System.Drawing.Color.White;
            this.bunifuFormControlBox1.CloseBoxOptions.IconPressedColor = System.Drawing.Color.White;
            this.bunifuFormControlBox1.CloseBoxOptions.IconSize = new System.Drawing.Size(18, 18);
            this.bunifuFormControlBox1.CloseBoxOptions.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(17)))), ((int)(((byte)(35)))));
            this.bunifuFormControlBox1.HelpBox = false;
            this.bunifuFormControlBox1.HelpBoxOptions.BackColor = System.Drawing.Color.Transparent;
            this.bunifuFormControlBox1.HelpBoxOptions.BorderRadius = 0;
            this.bunifuFormControlBox1.HelpBoxOptions.Enabled = true;
            this.bunifuFormControlBox1.HelpBoxOptions.EnableDefaultAction = true;
            this.bunifuFormControlBox1.HelpBoxOptions.HoverColor = System.Drawing.Color.LightGray;
            this.bunifuFormControlBox1.HelpBoxOptions.Icon = ((System.Drawing.Image)(resources.GetObject("bunifuFormControlBox1.HelpBoxOptions.Icon")));
            this.bunifuFormControlBox1.HelpBoxOptions.IconAlt = null;
            this.bunifuFormControlBox1.HelpBoxOptions.IconColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.HelpBoxOptions.IconHoverColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.HelpBoxOptions.IconPressedColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.HelpBoxOptions.IconSize = new System.Drawing.Size(22, 22);
            this.bunifuFormControlBox1.HelpBoxOptions.PressedColor = System.Drawing.Color.Silver;
            this.bunifuFormControlBox1.MaximizeBox = false;
            this.bunifuFormControlBox1.MaximizeBoxOptions.BackColor = System.Drawing.Color.Transparent;
            this.bunifuFormControlBox1.MaximizeBoxOptions.BorderRadius = 0;
            this.bunifuFormControlBox1.MaximizeBoxOptions.Enabled = true;
            this.bunifuFormControlBox1.MaximizeBoxOptions.EnableDefaultAction = true;
            this.bunifuFormControlBox1.MaximizeBoxOptions.HoverColor = System.Drawing.Color.LightGray;
            this.bunifuFormControlBox1.MaximizeBoxOptions.Icon = ((System.Drawing.Image)(resources.GetObject("bunifuFormControlBox1.MaximizeBoxOptions.Icon")));
            this.bunifuFormControlBox1.MaximizeBoxOptions.IconAlt = ((System.Drawing.Image)(resources.GetObject("bunifuFormControlBox1.MaximizeBoxOptions.IconAlt")));
            this.bunifuFormControlBox1.MaximizeBoxOptions.IconColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.MaximizeBoxOptions.IconHoverColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.MaximizeBoxOptions.IconPressedColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.MaximizeBoxOptions.IconSize = new System.Drawing.Size(16, 16);
            this.bunifuFormControlBox1.MaximizeBoxOptions.PressedColor = System.Drawing.Color.Silver;
            this.bunifuFormControlBox1.MinimizeBox = false;
            this.bunifuFormControlBox1.MinimizeBoxOptions.BackColor = System.Drawing.Color.Transparent;
            this.bunifuFormControlBox1.MinimizeBoxOptions.BorderRadius = 0;
            this.bunifuFormControlBox1.MinimizeBoxOptions.Enabled = true;
            this.bunifuFormControlBox1.MinimizeBoxOptions.EnableDefaultAction = true;
            this.bunifuFormControlBox1.MinimizeBoxOptions.HoverColor = System.Drawing.Color.LightGray;
            this.bunifuFormControlBox1.MinimizeBoxOptions.Icon = ((System.Drawing.Image)(resources.GetObject("bunifuFormControlBox1.MinimizeBoxOptions.Icon")));
            this.bunifuFormControlBox1.MinimizeBoxOptions.IconAlt = null;
            this.bunifuFormControlBox1.MinimizeBoxOptions.IconColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.MinimizeBoxOptions.IconHoverColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.MinimizeBoxOptions.IconPressedColor = System.Drawing.Color.Black;
            this.bunifuFormControlBox1.MinimizeBoxOptions.IconSize = new System.Drawing.Size(14, 14);
            this.bunifuFormControlBox1.MinimizeBoxOptions.PressedColor = System.Drawing.Color.Silver;
            this.bunifuFormControlBox1.Name = "bunifuFormControlBox1";
            this.bunifuFormControlBox1.ShowDesignBorders = false;
            this.toolTip1.SetToolTip(this.bunifuFormControlBox1, resources.GetString("bunifuFormControlBox1.ToolTip"));
            // 
            // bunifuFormDock1
            // 
            this.bunifuFormDock1.AllowFormDragging = false;
            this.bunifuFormDock1.AllowFormDropShadow = true;
            this.bunifuFormDock1.AllowFormResizing = false;
            this.bunifuFormDock1.AllowHidingBottomRegion = true;
            this.bunifuFormDock1.AllowOpacityChangesWhileDragging = false;
            this.bunifuFormDock1.BorderOptions.BottomBorder.BorderColor = System.Drawing.Color.Silver;
            this.bunifuFormDock1.BorderOptions.BottomBorder.BorderThickness = 1;
            this.bunifuFormDock1.BorderOptions.BottomBorder.ShowBorder = true;
            this.bunifuFormDock1.BorderOptions.LeftBorder.BorderColor = System.Drawing.Color.Silver;
            this.bunifuFormDock1.BorderOptions.LeftBorder.BorderThickness = 1;
            this.bunifuFormDock1.BorderOptions.LeftBorder.ShowBorder = true;
            this.bunifuFormDock1.BorderOptions.RightBorder.BorderColor = System.Drawing.Color.Silver;
            this.bunifuFormDock1.BorderOptions.RightBorder.BorderThickness = 1;
            this.bunifuFormDock1.BorderOptions.RightBorder.ShowBorder = true;
            this.bunifuFormDock1.BorderOptions.TopBorder.BorderColor = System.Drawing.Color.Silver;
            this.bunifuFormDock1.BorderOptions.TopBorder.BorderThickness = 1;
            this.bunifuFormDock1.BorderOptions.TopBorder.ShowBorder = true;
            this.bunifuFormDock1.ContainerControl = this;
            this.bunifuFormDock1.DockingIndicatorsColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(215)))), ((int)(((byte)(233)))));
            this.bunifuFormDock1.DockingIndicatorsOpacity = 0.5D;
            this.bunifuFormDock1.DockingOptions.DockAll = false;
            this.bunifuFormDock1.DockingOptions.DockBottomLeft = false;
            this.bunifuFormDock1.DockingOptions.DockBottomRight = false;
            this.bunifuFormDock1.DockingOptions.DockFullScreen = false;
            this.bunifuFormDock1.DockingOptions.DockLeft = false;
            this.bunifuFormDock1.DockingOptions.DockRight = false;
            this.bunifuFormDock1.DockingOptions.DockTopLeft = false;
            this.bunifuFormDock1.DockingOptions.DockTopRight = false;
            this.bunifuFormDock1.FormDraggingOpacity = 0.9D;
            this.bunifuFormDock1.ParentForm = this;
            this.bunifuFormDock1.ShowCursorChanges = true;
            this.bunifuFormDock1.ShowDockingIndicators = false;
            this.bunifuFormDock1.TitleBarOptions.AllowFormDragging = false;
            this.bunifuFormDock1.TitleBarOptions.BunifuFormDock = this.bunifuFormDock1;
            this.bunifuFormDock1.TitleBarOptions.DoubleClickToExpandWindow = false;
            this.bunifuFormDock1.TitleBarOptions.TitleBarControl = this.ControlBoxPanel;
            this.bunifuFormDock1.TitleBarOptions.UseBackColorOnDockingIndicators = false;
            // 
            // Pharmaceutical_strength
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.PanelButton1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ControlBoxPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Pharmaceutical_strength";
            this.toolTip1.SetToolTip(this, resources.GetString("$this.ToolTip"));
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.PanelButton1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.smoothGroupBox1.ResumeLayout(false);
            this.container3d1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.container3d2.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.ControlBoxPanel.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Bunifu.UI.WinForms.BunifuPanel ControlBoxPanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label8;
        private Bunifu.UI.WinForms.BunifuFormControlBox bunifuFormControlBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TableLayoutPanel PanelButton1;
        private CustomControls.Button3d btn_Delete;
        private CustomControls.Button3d btn_Edite;
        private CustomControls.Button3d btn_save;
        private CustomControls.Button3d btn_Add;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private SmoothGroupBox smoothGroupBox1;
        private CustomControls.Container3d container3d1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private CustomControls.RJControls.RJTextBox txt_ENname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox checkbox_Inactive;
        private CustomControls.RJControls.RJTextBox text_Code;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private CustomControls.RJControls.RJTextBox txt_ARname;
        private CustomControls.Container3d container3d2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label label10;
        private CustomControls.RJControls.RJTextBox text_search;
        private System.Windows.Forms.ToolTip toolTip1;
        private Bunifu.UI.WinForms.BunifuFormDock bunifuFormDock1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
    }
}