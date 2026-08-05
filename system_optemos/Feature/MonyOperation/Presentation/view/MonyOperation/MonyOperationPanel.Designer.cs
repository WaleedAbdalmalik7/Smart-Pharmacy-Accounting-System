namespace system_optemos.Feature.MonyOperation.Presentation.view.MonyOperation
{
    partial class MonyOperationPanel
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MonyOperationPanel));
            this.ControlBoxPanel = new CustomControls.Container3d();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_payment_voucher = new CustomControls.Button3d();
            this.btn_recpit = new CustomControls.Button3d();
            this.ControlBoxPanel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ControlBoxPanel
            // 
            this.ControlBoxPanel.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ControlBoxPanel, "ControlBoxPanel");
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
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Controls.Add(this.btn_payment_voucher);
            this.flowLayoutPanel1.Controls.Add(this.btn_recpit);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.flowLayoutPanel1_Paint);
            // 
            // btn_payment_voucher
            // 
            this.btn_payment_voucher.BackColor = System.Drawing.Color.Transparent;
            this.btn_payment_voucher.BorderColor = System.Drawing.Color.Gray;
            this.btn_payment_voucher.BorderRadius = 10;
            this.btn_payment_voucher.BorderWidth = 1;
            this.btn_payment_voucher.ContainerColor = System.Drawing.Color.White;
            this.btn_payment_voucher.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btn_payment_voucher, "btn_payment_voucher");
            this.btn_payment_voucher.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_payment_voucher.Image = global::system_optemos.Properties.Resources.financial_contract;
            this.btn_payment_voucher.ImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.btn_payment_voucher.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_payment_voucher.ImageSize = new System.Drawing.Size(80, 70);
            this.btn_payment_voucher.LineSpacing = 0.59F;
            this.btn_payment_voucher.Name = "btn_payment_voucher";
            this.btn_payment_voucher.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_payment_voucher.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_payment_voucher.ShadowOffset = 4;
            this.btn_payment_voucher.Tag = "payment_voucher";
            this.btn_payment_voucher.TextAlignment = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_payment_voucher.TextPadding = new System.Windows.Forms.Padding(5);
            // 
            // btn_recpit
            // 
            this.btn_recpit.BackColor = System.Drawing.Color.Transparent;
            this.btn_recpit.BorderColor = System.Drawing.Color.Gray;
            this.btn_recpit.BorderRadius = 10;
            this.btn_recpit.BorderWidth = 1;
            this.btn_recpit.ContainerColor = System.Drawing.Color.White;
            this.btn_recpit.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btn_recpit, "btn_recpit");
            this.btn_recpit.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.btn_recpit.Image = global::system_optemos.Properties.Resources.payment_ReceiptVoucher;
            this.btn_recpit.ImageAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.btn_recpit.ImagePadding = new System.Windows.Forms.Padding(5);
            this.btn_recpit.ImageSize = new System.Drawing.Size(80, 70);
            this.btn_recpit.LineSpacing = 0.59F;
            this.btn_recpit.Name = "btn_recpit";
            this.btn_recpit.PressedColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btn_recpit.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_recpit.ShadowOffset = 4;
            this.btn_recpit.Tag = "payment_Reciot_voucher";
            this.btn_recpit.TextAlignment = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_recpit.TextPadding = new System.Windows.Forms.Padding(5);
            // 
            // MonyOperationPanel
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.ControlBoxPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MonyOperationPanel";
            this.ControlBoxPanel.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.Container3d ControlBoxPanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private CustomControls.Button3d btn_payment_voucher;
        private CustomControls.Button3d btn_recpit;
    }
}