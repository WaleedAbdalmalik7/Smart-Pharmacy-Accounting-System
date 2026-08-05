namespace system_optemos.Feature.MonyOperation.Presentation.view.dailogForm.Payment_reciptVoucher
{
    partial class payment_Reciot_voucher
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(payment_Reciot_voucher));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SupplierNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExchangeRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PanelButton1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_delete = new CustomControls.Button3d();
            this.btn_edit = new CustomControls.Button3d();
            this.btn_save = new CustomControls.Button3d();
            this.btn_add = new CustomControls.Button3d();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.container3d1 = new CustomControls.Container3d();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.combo_PaymentBranch = new System.Windows.Forms.ComboBox();
            this.combo_PaymentCurrency = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_ExchangeRate = new CustomControls.RJControls.RJTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.combo_PaymentType = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.combo_PaymentBox = new System.Windows.Forms.ComboBox();
            this.txt_Code = new CustomControls.RJControls.RJTextBox();
            this.dateTime_PaymentDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.container3d3 = new CustomControls.Container3d();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_SupplierName = new CustomControls.RJControls.RJTextBox();
            this.txt_SupplierNumber = new CustomControls.RJControls.RJTextBox();
            this.txt_PaymentStatement = new CustomControls.RJControls.RJTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_PaymentAmount = new CustomControls.RJControls.RJTextBox();
            this.container3d2 = new CustomControls.Container3d();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.txt_PaymentNote = new CustomControls.RJControls.RJTextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txt_search = new CustomControls.RJControls.RJTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.ControlBoxPanel = new Bunifu.UI.WinForms.BunifuPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.bunifuFormControlBox1 = new Bunifu.UI.WinForms.BunifuFormControlBox();
            this.bunifuFormDock1 = new Bunifu.UI.WinForms.BunifuFormDock();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.PanelButton1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.container3d1.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.container3d3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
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
            this.Code,
            this.SupplierNumber,
            this.PaymentAmount,
            this.ExchangeRate,
            this.ID,
            this.PaymentType,
            this.PaymentNote});
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // Code
            // 
            this.Code.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Code.DataPropertyName = "Code";
            resources.ApplyResources(this.Code, "Code");
            this.Code.Name = "Code";
            this.Code.ReadOnly = true;
            // 
            // SupplierNumber
            // 
            this.SupplierNumber.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SupplierNumber.DataPropertyName = "SupplierNumber";
            resources.ApplyResources(this.SupplierNumber, "SupplierNumber");
            this.SupplierNumber.Name = "SupplierNumber";
            this.SupplierNumber.ReadOnly = true;
            // 
            // PaymentAmount
            // 
            this.PaymentAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PaymentAmount.DataPropertyName = "PaymentAmount";
            resources.ApplyResources(this.PaymentAmount, "PaymentAmount");
            this.PaymentAmount.Name = "PaymentAmount";
            this.PaymentAmount.ReadOnly = true;
            // 
            // ExchangeRate
            // 
            this.ExchangeRate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ExchangeRate.DataPropertyName = "ExchangeRate";
            resources.ApplyResources(this.ExchangeRate, "ExchangeRate");
            this.ExchangeRate.Name = "ExchangeRate";
            this.ExchangeRate.ReadOnly = true;
            // 
            // ID
            // 
            this.ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ID.DataPropertyName = "ID";
            resources.ApplyResources(this.ID, "ID");
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            // 
            // PaymentType
            // 
            this.PaymentType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PaymentType.DataPropertyName = "PaymentType";
            resources.ApplyResources(this.PaymentType, "PaymentType");
            this.PaymentType.Name = "PaymentType";
            this.PaymentType.ReadOnly = true;
            // 
            // PaymentNote
            // 
            this.PaymentNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PaymentNote.DataPropertyName = "PaymentNote";
            resources.ApplyResources(this.PaymentNote, "PaymentNote");
            this.PaymentNote.Name = "PaymentNote";
            this.PaymentNote.ReadOnly = true;
            // 
            // PanelButton1
            // 
            resources.ApplyResources(this.PanelButton1, "PanelButton1");
            this.PanelButton1.Controls.Add(this.btn_delete, 0, 3);
            this.PanelButton1.Controls.Add(this.btn_edit, 0, 2);
            this.PanelButton1.Controls.Add(this.btn_save, 0, 1);
            this.PanelButton1.Controls.Add(this.btn_add, 0, 0);
            this.PanelButton1.Name = "PanelButton1";
            // 
            // btn_delete
            // 
            resources.ApplyResources(this.btn_delete, "btn_delete");
            this.btn_delete.BackColor = System.Drawing.Color.Transparent;
            this.btn_delete.BorderColor = System.Drawing.Color.Gray;
            this.btn_delete.BorderRadius = 3;
            this.btn_delete.BorderWidth = 1;
            this.btn_delete.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_delete.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_delete.Image = global::system_optemos.Properties.Resources.delete;
            this.btn_delete.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_delete.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_delete.ImageSize = new System.Drawing.Size(50, 50);
            this.btn_delete.LineSpacing = 1F;
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_delete.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_delete.ShadowOffset = 4;
            this.btn_delete.TextAlignment = System.Drawing.ContentAlignment.BottomRight;
            this.btn_delete.TextPadding = new System.Windows.Forms.Padding(5);
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_edit
            // 
            resources.ApplyResources(this.btn_edit, "btn_edit");
            this.btn_edit.BackColor = System.Drawing.Color.Transparent;
            this.btn_edit.BorderColor = System.Drawing.Color.Gray;
            this.btn_edit.BorderRadius = 3;
            this.btn_edit.BorderWidth = 1;
            this.btn_edit.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_edit.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_edit.Image = global::system_optemos.Properties.Resources.edit;
            this.btn_edit.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_edit.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_edit.ImageSize = new System.Drawing.Size(50, 50);
            this.btn_edit.LineSpacing = 1F;
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_edit.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_edit.ShadowOffset = 4;
            this.btn_edit.TextAlignment = System.Drawing.ContentAlignment.BottomRight;
            this.btn_edit.TextPadding = new System.Windows.Forms.Padding(5);
            // 
            // btn_save
            // 
            resources.ApplyResources(this.btn_save, "btn_save");
            this.btn_save.BackColor = System.Drawing.Color.Transparent;
            this.btn_save.BorderColor = System.Drawing.Color.Gray;
            this.btn_save.BorderRadius = 3;
            this.btn_save.BorderWidth = 1;
            this.btn_save.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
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
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_add
            // 
            resources.ApplyResources(this.btn_add, "btn_add");
            this.btn_add.BackColor = System.Drawing.Color.Transparent;
            this.btn_add.BorderColor = System.Drawing.Color.Gray;
            this.btn_add.BorderRadius = 3;
            this.btn_add.BorderWidth = 1;
            this.btn_add.ContainerColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btn_add.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_add.Image = global::system_optemos.Properties.Resources._3d_add2;
            this.btn_add.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btn_add.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_add.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_add.LineSpacing = 1F;
            this.btn_add.Name = "btn_add";
            this.btn_add.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_add.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_add.ShadowOffset = 4;
            this.btn_add.TextAlignment = System.Drawing.ContentAlignment.BottomRight;
            this.btn_add.TextPadding = new System.Windows.Forms.Padding(5);
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(this.tableLayoutPanel2, "tableLayoutPanel2");
            this.tableLayoutPanel2.Controls.Add(this.container3d1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.container3d3, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.container3d2, 0, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // container3d1
            // 
            resources.ApplyResources(this.container3d1, "container3d1");
            this.container3d1.BackColor = System.Drawing.Color.Transparent;
            this.container3d1.Controls.Add(this.tableLayoutPanel5);
            this.container3d1.Name = "container3d1";
            // 
            // tableLayoutPanel5
            // 
            resources.ApplyResources(this.tableLayoutPanel5, "tableLayoutPanel5");
            this.tableLayoutPanel5.Controls.Add(this.combo_PaymentBranch, 5, 1);
            this.tableLayoutPanel5.Controls.Add(this.combo_PaymentCurrency, 3, 0);
            this.tableLayoutPanel5.Controls.Add(this.label9, 4, 1);
            this.tableLayoutPanel5.Controls.Add(this.txt_ExchangeRate, 3, 1);
            this.tableLayoutPanel5.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.label12, 2, 1);
            this.tableLayoutPanel5.Controls.Add(this.combo_PaymentType, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.label10, 2, 0);
            this.tableLayoutPanel5.Controls.Add(this.label2, 4, 0);
            this.tableLayoutPanel5.Controls.Add(this.combo_PaymentBox, 5, 0);
            this.tableLayoutPanel5.Controls.Add(this.txt_Code, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.dateTime_PaymentDate, 3, 2);
            this.tableLayoutPanel5.Controls.Add(this.label1, 2, 2);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            // 
            // combo_PaymentBranch
            // 
            resources.ApplyResources(this.combo_PaymentBranch, "combo_PaymentBranch");
            this.combo_PaymentBranch.FormattingEnabled = true;
            this.combo_PaymentBranch.Name = "combo_PaymentBranch";
            // 
            // combo_PaymentCurrency
            // 
            resources.ApplyResources(this.combo_PaymentCurrency, "combo_PaymentCurrency");
            this.combo_PaymentCurrency.FormattingEnabled = true;
            this.combo_PaymentCurrency.Name = "combo_PaymentCurrency";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // txt_ExchangeRate
            // 
            resources.ApplyResources(this.txt_ExchangeRate, "txt_ExchangeRate");
            this.txt_ExchangeRate.BackColor = System.Drawing.Color.White;
            this.txt_ExchangeRate.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ExchangeRate.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ExchangeRate.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_ExchangeRate.BorderRadius = 2;
            this.txt_ExchangeRate.BorderSize = 1;
            this.txt_ExchangeRate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_ExchangeRate.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_ExchangeRate.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_ExchangeRate.LeadingIcon = null;
            this.txt_ExchangeRate.Multiline = false;
            this.txt_ExchangeRate.Name = "txt_ExchangeRate";
            this.txt_ExchangeRate.PasswordChar = false;
            this.txt_ExchangeRate.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_ExchangeRate.ReadOnly = false;
            this.txt_ExchangeRate.ShowGlow = false;
            this.txt_ExchangeRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_ExchangeRate.TrailingIcon = null;
            this.txt_ExchangeRate.UnderlinedStyle = false;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // combo_PaymentType
            // 
            resources.ApplyResources(this.combo_PaymentType, "combo_PaymentType");
            this.combo_PaymentType.FormattingEnabled = true;
            this.combo_PaymentType.Items.AddRange(new object[] {
            resources.GetString("combo_PaymentType.Items")});
            this.combo_PaymentType.Name = "combo_PaymentType";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // combo_PaymentBox
            // 
            resources.ApplyResources(this.combo_PaymentBox, "combo_PaymentBox");
            this.combo_PaymentBox.FormattingEnabled = true;
            this.combo_PaymentBox.Name = "combo_PaymentBox";
            // 
            // txt_Code
            // 
            resources.ApplyResources(this.txt_Code, "txt_Code");
            this.txt_Code.BackColor = System.Drawing.Color.White;
            this.txt_Code.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_Code.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_Code.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_Code.BorderRadius = 2;
            this.txt_Code.BorderSize = 1;
            this.txt_Code.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_Code.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_Code.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_Code.LeadingIcon = null;
            this.txt_Code.Multiline = false;
            this.txt_Code.Name = "txt_Code";
            this.txt_Code.PasswordChar = false;
            this.txt_Code.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_Code.ReadOnly = false;
            this.txt_Code.ShowGlow = false;
            this.txt_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_Code.TrailingIcon = null;
            this.txt_Code.UnderlinedStyle = false;
            // 
            // dateTime_PaymentDate
            // 
            resources.ApplyResources(this.dateTime_PaymentDate, "dateTime_PaymentDate");
            this.dateTime_PaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTime_PaymentDate.Name = "dateTime_PaymentDate";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // container3d3
            // 
            resources.ApplyResources(this.container3d3, "container3d3");
            this.container3d3.BackColor = System.Drawing.Color.Transparent;
            this.container3d3.Controls.Add(this.tableLayoutPanel4);
            this.container3d3.Name = "container3d3";
            // 
            // tableLayoutPanel4
            // 
            resources.ApplyResources(this.tableLayoutPanel4, "tableLayoutPanel4");
            this.tableLayoutPanel4.Controls.Add(this.label4, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.txt_SupplierName, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.txt_SupplierNumber, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.txt_PaymentStatement, 5, 0);
            this.tableLayoutPanel4.Controls.Add(this.label6, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label11, 2, 0);
            this.tableLayoutPanel4.Controls.Add(this.label13, 4, 0);
            this.tableLayoutPanel4.Controls.Add(this.txt_PaymentAmount, 3, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // txt_SupplierName
            // 
            resources.ApplyResources(this.txt_SupplierName, "txt_SupplierName");
            this.txt_SupplierName.BackColor = System.Drawing.Color.White;
            this.txt_SupplierName.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_SupplierName.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_SupplierName.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_SupplierName.BorderRadius = 2;
            this.txt_SupplierName.BorderSize = 1;
            this.txt_SupplierName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_SupplierName.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_SupplierName.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_SupplierName.LeadingIcon = null;
            this.txt_SupplierName.Multiline = false;
            this.txt_SupplierName.Name = "txt_SupplierName";
            this.txt_SupplierName.PasswordChar = false;
            this.txt_SupplierName.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_SupplierName.ReadOnly = false;
            this.txt_SupplierName.ShowGlow = false;
            this.txt_SupplierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_SupplierName.TrailingIcon = null;
            this.txt_SupplierName.UnderlinedStyle = false;
            // 
            // txt_SupplierNumber
            // 
            resources.ApplyResources(this.txt_SupplierNumber, "txt_SupplierNumber");
            this.txt_SupplierNumber.BackColor = System.Drawing.Color.White;
            this.txt_SupplierNumber.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_SupplierNumber.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_SupplierNumber.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_SupplierNumber.BorderRadius = 2;
            this.txt_SupplierNumber.BorderSize = 1;
            this.txt_SupplierNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_SupplierNumber.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_SupplierNumber.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_SupplierNumber.LeadingIcon = null;
            this.txt_SupplierNumber.Multiline = false;
            this.txt_SupplierNumber.Name = "txt_SupplierNumber";
            this.txt_SupplierNumber.PasswordChar = false;
            this.txt_SupplierNumber.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_SupplierNumber.ReadOnly = false;
            this.txt_SupplierNumber.ShowGlow = false;
            this.txt_SupplierNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_SupplierNumber.TrailingIcon = null;
            this.txt_SupplierNumber.UnderlinedStyle = false;
            this.txt_SupplierNumber.Enter += new System.EventHandler(this.txt_SupplierNumber_Enter);
            // 
            // txt_PaymentStatement
            // 
            resources.ApplyResources(this.txt_PaymentStatement, "txt_PaymentStatement");
            this.txt_PaymentStatement.BackColor = System.Drawing.Color.White;
            this.txt_PaymentStatement.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentStatement.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentStatement.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_PaymentStatement.BorderRadius = 2;
            this.txt_PaymentStatement.BorderSize = 1;
            this.txt_PaymentStatement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_PaymentStatement.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_PaymentStatement.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentStatement.LeadingIcon = null;
            this.txt_PaymentStatement.Multiline = false;
            this.txt_PaymentStatement.Name = "txt_PaymentStatement";
            this.txt_PaymentStatement.PasswordChar = false;
            this.txt_PaymentStatement.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_PaymentStatement.ReadOnly = false;
            this.txt_PaymentStatement.ShowGlow = false;
            this.txt_PaymentStatement.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_PaymentStatement.TrailingIcon = null;
            this.txt_PaymentStatement.UnderlinedStyle = false;
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // label11
            // 
            resources.ApplyResources(this.label11, "label11");
            this.label11.Name = "label11";
            // 
            // label13
            // 
            resources.ApplyResources(this.label13, "label13");
            this.label13.Name = "label13";
            // 
            // txt_PaymentAmount
            // 
            resources.ApplyResources(this.txt_PaymentAmount, "txt_PaymentAmount");
            this.txt_PaymentAmount.BackColor = System.Drawing.Color.White;
            this.txt_PaymentAmount.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentAmount.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentAmount.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_PaymentAmount.BorderRadius = 2;
            this.txt_PaymentAmount.BorderSize = 1;
            this.txt_PaymentAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_PaymentAmount.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_PaymentAmount.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentAmount.LeadingIcon = null;
            this.txt_PaymentAmount.Multiline = false;
            this.txt_PaymentAmount.Name = "txt_PaymentAmount";
            this.txt_PaymentAmount.PasswordChar = false;
            this.txt_PaymentAmount.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_PaymentAmount.ReadOnly = false;
            this.txt_PaymentAmount.ShowGlow = false;
            this.txt_PaymentAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_PaymentAmount.TrailingIcon = null;
            this.txt_PaymentAmount.UnderlinedStyle = false;
            // 
            // container3d2
            // 
            resources.ApplyResources(this.container3d2, "container3d2");
            this.container3d2.BackColor = System.Drawing.Color.Transparent;
            this.container3d2.Controls.Add(this.tableLayoutPanel6);
            this.container3d2.Name = "container3d2";
            // 
            // tableLayoutPanel6
            // 
            resources.ApplyResources(this.tableLayoutPanel6, "tableLayoutPanel6");
            this.tableLayoutPanel6.Controls.Add(this.txt_PaymentNote, 3, 0);
            this.tableLayoutPanel6.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.txt_search, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.label14, 2, 0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            // 
            // txt_PaymentNote
            // 
            resources.ApplyResources(this.txt_PaymentNote, "txt_PaymentNote");
            this.txt_PaymentNote.BackColor = System.Drawing.Color.White;
            this.txt_PaymentNote.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentNote.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentNote.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_PaymentNote.BorderRadius = 2;
            this.txt_PaymentNote.BorderSize = 1;
            this.txt_PaymentNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_PaymentNote.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_PaymentNote.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_PaymentNote.LeadingIcon = null;
            this.txt_PaymentNote.Multiline = false;
            this.txt_PaymentNote.Name = "txt_PaymentNote";
            this.txt_PaymentNote.PasswordChar = false;
            this.txt_PaymentNote.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_PaymentNote.ReadOnly = false;
            this.txt_PaymentNote.ShowGlow = false;
            this.txt_PaymentNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_PaymentNote.TrailingIcon = null;
            this.txt_PaymentNote.UnderlinedStyle = false;
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // txt_search
            // 
            resources.ApplyResources(this.txt_search, "txt_search");
            this.txt_search.BackColor = System.Drawing.Color.White;
            this.txt_search.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_search.BorderFocusColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_search.BorderHoverColor = System.Drawing.Color.CornflowerBlue;
            this.txt_search.BorderRadius = 2;
            this.txt_search.BorderSize = 1;
            this.txt_search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txt_search.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(105)))), ((int)(((byte)(180)))));
            this.txt_search.IconColor = System.Drawing.Color.MediumSlateBlue;
            this.txt_search.LeadingIcon = global::system_optemos.Properties.Resources._3d_search;
            this.txt_search.Multiline = false;
            this.txt_search.Name = "txt_search";
            this.txt_search.PasswordChar = false;
            this.txt_search.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txt_search.ReadOnly = false;
            this.txt_search.ShowGlow = false;
            this.txt_search.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txt_search.TrailingIcon = null;
            this.txt_search.UnderlinedStyle = false;
            this.txt_search._TextChanged += new System.EventHandler(this.txt_search__TextChanged);
            // 
            // label14
            // 
            resources.ApplyResources(this.label14, "label14");
            this.label14.Name = "label14";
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
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Name = "label8";
            this.label8.Click += new System.EventHandler(this.label8_Click);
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
            // payment_voucher
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.PanelButton1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ControlBoxPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "payment_voucher";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.PanelButton1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.container3d1.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.container3d3.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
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
        private CustomControls.Button3d btn_delete;
        private CustomControls.Button3d btn_edit;
        private CustomControls.Button3d btn_save;
        private CustomControls.Button3d btn_add;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private CustomControls.Container3d container3d1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.DateTimePicker dateTime_PaymentDate;
        private System.Windows.Forms.ComboBox combo_PaymentBranch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox combo_PaymentCurrency;
        private System.Windows.Forms.Label label9;
        private CustomControls.RJControls.RJTextBox txt_ExchangeRate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox combo_PaymentType;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox combo_PaymentBox;
        private CustomControls.RJControls.RJTextBox txt_Code;
        private CustomControls.Container3d container3d3;
        private CustomControls.RJControls.RJTextBox txt_SupplierName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private CustomControls.RJControls.RJTextBox txt_SupplierNumber;
        private CustomControls.RJControls.RJTextBox txt_PaymentStatement;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label13;
        private CustomControls.RJControls.RJTextBox txt_PaymentAmount;
        private CustomControls.Container3d container3d2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private CustomControls.RJControls.RJTextBox txt_PaymentNote;
        private System.Windows.Forms.Label label15;
        private CustomControls.RJControls.RJTextBox txt_search;
        private System.Windows.Forms.Label label14;
        private Bunifu.UI.WinForms.BunifuFormDock bunifuFormDock1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Code;
        private System.Windows.Forms.DataGridViewTextBoxColumn SupplierNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn PaymentAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExchangeRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PaymentType;
        private System.Windows.Forms.DataGridViewTextBoxColumn PaymentNote;
    }
}