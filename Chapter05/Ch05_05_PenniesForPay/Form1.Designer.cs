namespace Ch05_05_PenniesForPay
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDaysPrompt = new Label();
            txtDays = new TextBox();
            lstDailyPay = new ListBox();
            lblTotalCaption = new Label();
            lblTotalPay = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblDaysPrompt
            // 
            lblDaysPrompt.AutoSize = true;
            lblDaysPrompt.Location = new Point(20, 23);
            lblDaysPrompt.Name = "lblDaysPrompt";
            lblDaysPrompt.TabIndex = 0;
            lblDaysPrompt.Text = "Number of days worked:";
            // 
            // txtDays
            // 
            txtDays.Location = new Point(220, 20);
            txtDays.Name = "txtDays";
            txtDays.Size = new Size(80, 23);
            txtDays.TabIndex = 1;
            // 
            // lstDailyPay
            // 
            lstDailyPay.FormattingEnabled = true;
            lstDailyPay.Location = new Point(20, 60);
            lstDailyPay.Name = "lstDailyPay";
            lstDailyPay.Size = new Size(360, 154);
            lstDailyPay.TabIndex = 2;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(20, 238);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.TabIndex = 3;
            lblTotalCaption.Text = "Total pay:";
            // 
            // lblTotalPay
            // 
            lblTotalPay.BorderStyle = BorderStyle.FixedSingle;
            lblTotalPay.Location = new Point(220, 235);
            lblTotalPay.Name = "lblTotalPay";
            lblTotalPay.Size = new Size(140, 25);
            lblTotalPay.TabIndex = 4;
            lblTotalPay.Text = "";
            lblTotalPay.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(40, 290);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(155, 290);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(270, 290);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 350);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblTotalPay);
            Controls.Add(lblTotalCaption);
            Controls.Add(lstDailyPay);
            Controls.Add(txtDays);
            Controls.Add(lblDaysPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pennies for Pay";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDaysPrompt;
        private TextBox txtDays;
        private ListBox lstDailyPay;
        private Label lblTotalCaption;
        private Label lblTotalPay;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
