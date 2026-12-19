namespace Ch04_03_MagicDates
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
            lblMonthPrompt = new Label();
            txtMonth = new TextBox();
            lblDayPrompt = new Label();
            txtDay = new TextBox();
            lblYearPrompt = new Label();
            txtYear = new TextBox();
            lblResultCaption = new Label();
            lblResult = new Label();
            btnCheck = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblMonthPrompt
            // 
            lblMonthPrompt.AutoSize = true;
            lblMonthPrompt.Location = new Point(20, 23);
            lblMonthPrompt.Name = "lblMonthPrompt";
            lblMonthPrompt.TabIndex = 0;
            lblMonthPrompt.Text = "Month (1–12):";
            // 
            // txtMonth
            // 
            txtMonth.Location = new Point(240, 20);
            txtMonth.Name = "txtMonth";
            txtMonth.Size = new Size(80, 23);
            txtMonth.TabIndex = 1;
            // 
            // lblDayPrompt
            // 
            lblDayPrompt.AutoSize = true;
            lblDayPrompt.Location = new Point(20, 63);
            lblDayPrompt.Name = "lblDayPrompt";
            lblDayPrompt.TabIndex = 2;
            lblDayPrompt.Text = "Day:";
            // 
            // txtDay
            // 
            txtDay.Location = new Point(240, 60);
            txtDay.Name = "txtDay";
            txtDay.Size = new Size(80, 23);
            txtDay.TabIndex = 3;
            // 
            // lblYearPrompt
            // 
            lblYearPrompt.AutoSize = true;
            lblYearPrompt.Location = new Point(20, 103);
            lblYearPrompt.Name = "lblYearPrompt";
            lblYearPrompt.TabIndex = 4;
            lblYearPrompt.Text = "Two-digit year:";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(240, 100);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(80, 23);
            txtYear.TabIndex = 5;
            // 
            // lblResultCaption
            // 
            lblResultCaption.AutoSize = true;
            lblResultCaption.Location = new Point(20, 143);
            lblResultCaption.Name = "lblResultCaption";
            lblResultCaption.TabIndex = 6;
            lblResultCaption.Text = "Result:";
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(240, 140);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(180, 25);
            lblResult.TabIndex = 7;
            lblResult.Text = "";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(20, 195);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(100, 30);
            btnCheck.TabIndex = 8;
            btnCheck.Text = "Check";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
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
            ClientSize = new Size(440, 250);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCheck);
            Controls.Add(lblResult);
            Controls.Add(lblResultCaption);
            Controls.Add(txtYear);
            Controls.Add(lblYearPrompt);
            Controls.Add(txtDay);
            Controls.Add(lblDayPrompt);
            Controls.Add(txtMonth);
            Controls.Add(lblMonthPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Magic Dates";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMonthPrompt;
        private TextBox txtMonth;
        private Label lblDayPrompt;
        private TextBox txtDay;
        private Label lblYearPrompt;
        private TextBox txtYear;
        private Label lblResultCaption;
        private Label lblResult;
        private Button btnCheck;
        private Button btnClear;
        private Button btnExit;
    }
}
