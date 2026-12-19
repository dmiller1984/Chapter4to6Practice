namespace Ch06_06_PresentValue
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
            lblFuturePrompt = new Label();
            txtFutureValue = new TextBox();
            lblRatePrompt = new Label();
            txtRate = new TextBox();
            lblYearsPrompt = new Label();
            txtYears = new TextBox();
            lblPresentCaption = new Label();
            lblPresentValue = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblFuturePrompt
            // 
            lblFuturePrompt.AutoSize = true;
            lblFuturePrompt.Location = new Point(20, 23);
            lblFuturePrompt.Name = "lblFuturePrompt";
            lblFuturePrompt.TabIndex = 0;
            lblFuturePrompt.Text = "Future value wanted:";
            // 
            // txtFutureValue
            // 
            txtFutureValue.Location = new Point(240, 20);
            txtFutureValue.Name = "txtFutureValue";
            txtFutureValue.Size = new Size(120, 23);
            txtFutureValue.TabIndex = 1;
            // 
            // lblRatePrompt
            // 
            lblRatePrompt.AutoSize = true;
            lblRatePrompt.Location = new Point(20, 63);
            lblRatePrompt.Name = "lblRatePrompt";
            lblRatePrompt.TabIndex = 2;
            lblRatePrompt.Text = "Annual interest rate (%):";
            // 
            // txtRate
            // 
            txtRate.Location = new Point(240, 60);
            txtRate.Name = "txtRate";
            txtRate.Size = new Size(120, 23);
            txtRate.TabIndex = 3;
            // 
            // lblYearsPrompt
            // 
            lblYearsPrompt.AutoSize = true;
            lblYearsPrompt.Location = new Point(20, 103);
            lblYearsPrompt.Name = "lblYearsPrompt";
            lblYearsPrompt.TabIndex = 4;
            lblYearsPrompt.Text = "Number of years:";
            // 
            // txtYears
            // 
            txtYears.Location = new Point(240, 100);
            txtYears.Name = "txtYears";
            txtYears.Size = new Size(120, 23);
            txtYears.TabIndex = 5;
            // 
            // lblPresentCaption
            // 
            lblPresentCaption.AutoSize = true;
            lblPresentCaption.Location = new Point(20, 143);
            lblPresentCaption.Name = "lblPresentCaption";
            lblPresentCaption.TabIndex = 6;
            lblPresentCaption.Text = "Deposit today:";
            // 
            // lblPresentValue
            // 
            lblPresentValue.BorderStyle = BorderStyle.FixedSingle;
            lblPresentValue.Location = new Point(240, 140);
            lblPresentValue.Name = "lblPresentValue";
            lblPresentValue.Size = new Size(140, 25);
            lblPresentValue.TabIndex = 7;
            lblPresentValue.Text = "";
            lblPresentValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(20, 195);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 8;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 195);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 195);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 10;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 250);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblPresentValue);
            Controls.Add(lblPresentCaption);
            Controls.Add(txtYears);
            Controls.Add(lblYearsPrompt);
            Controls.Add(txtRate);
            Controls.Add(lblRatePrompt);
            Controls.Add(txtFutureValue);
            Controls.Add(lblFuturePrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Present Value";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFuturePrompt;
        private TextBox txtFutureValue;
        private Label lblRatePrompt;
        private TextBox txtRate;
        private Label lblYearsPrompt;
        private TextBox txtYears;
        private Label lblPresentCaption;
        private Label lblPresentValue;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
