namespace Ch05_11_Factorial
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
            lblNumberPrompt = new Label();
            txtNumber = new TextBox();
            lblFactorialCaption = new Label();
            lblFactorial = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblNumberPrompt
            // 
            lblNumberPrompt.AutoSize = true;
            lblNumberPrompt.Location = new Point(20, 23);
            lblNumberPrompt.Name = "lblNumberPrompt";
            lblNumberPrompt.TabIndex = 0;
            lblNumberPrompt.Text = "Enter a number (0 or more):";
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(240, 20);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(80, 23);
            txtNumber.TabIndex = 1;
            // 
            // lblFactorialCaption
            // 
            lblFactorialCaption.AutoSize = true;
            lblFactorialCaption.Location = new Point(20, 63);
            lblFactorialCaption.Name = "lblFactorialCaption";
            lblFactorialCaption.TabIndex = 2;
            lblFactorialCaption.Text = "Factorial:";
            // 
            // lblFactorial
            // 
            lblFactorial.BorderStyle = BorderStyle.FixedSingle;
            lblFactorial.Location = new Point(240, 60);
            lblFactorial.Name = "lblFactorial";
            lblFactorial.Size = new Size(160, 25);
            lblFactorial.TabIndex = 3;
            lblFactorial.Text = "";
            lblFactorial.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(20, 115);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 115);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 115);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 6;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 170);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblFactorial);
            Controls.Add(lblFactorialCaption);
            Controls.Add(txtNumber);
            Controls.Add(lblNumberPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Factorial";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumberPrompt;
        private TextBox txtNumber;
        private Label lblFactorialCaption;
        private Label lblFactorial;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
