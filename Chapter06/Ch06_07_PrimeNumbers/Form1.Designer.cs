namespace Ch06_07_PrimeNumbers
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
            lblResultCaption = new Label();
            lblResult = new Label();
            btnCheck = new Button();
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
            lblNumberPrompt.Text = "Enter a number:";
            // 
            // txtNumber
            // 
            txtNumber.Location = new Point(240, 20);
            txtNumber.Name = "txtNumber";
            txtNumber.Size = new Size(120, 23);
            txtNumber.TabIndex = 1;
            // 
            // lblResultCaption
            // 
            lblResultCaption.AutoSize = true;
            lblResultCaption.Location = new Point(20, 63);
            lblResultCaption.Name = "lblResultCaption";
            lblResultCaption.TabIndex = 2;
            lblResultCaption.Text = "Result:";
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(240, 60);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(160, 25);
            lblResult.TabIndex = 3;
            lblResult.Text = "";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(20, 115);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(100, 30);
            btnCheck.TabIndex = 4;
            btnCheck.Text = "Check";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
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
            Controls.Add(btnCheck);
            Controls.Add(lblResult);
            Controls.Add(lblResultCaption);
            Controls.Add(txtNumber);
            Controls.Add(lblNumberPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prime Numbers";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumberPrompt;
        private TextBox txtNumber;
        private Label lblResultCaption;
        private Label lblResult;
        private Button btnCheck;
        private Button btnClear;
        private Button btnExit;
    }
}
