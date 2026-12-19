namespace Ch04_09_TimeCalculator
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
            lblSecondsPrompt = new Label();
            txtSeconds = new TextBox();
            lblMinutesCaption = new Label();
            lblMinutes = new Label();
            lblHoursCaption = new Label();
            lblHours = new Label();
            lblDaysCaption = new Label();
            lblDays = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblSecondsPrompt
            // 
            lblSecondsPrompt.AutoSize = true;
            lblSecondsPrompt.Location = new Point(20, 23);
            lblSecondsPrompt.Name = "lblSecondsPrompt";
            lblSecondsPrompt.TabIndex = 0;
            lblSecondsPrompt.Text = "Number of seconds:";
            // 
            // txtSeconds
            // 
            txtSeconds.Location = new Point(240, 20);
            txtSeconds.Name = "txtSeconds";
            txtSeconds.Size = new Size(120, 23);
            txtSeconds.TabIndex = 1;
            // 
            // lblMinutesCaption
            // 
            lblMinutesCaption.AutoSize = true;
            lblMinutesCaption.Location = new Point(20, 63);
            lblMinutesCaption.Name = "lblMinutesCaption";
            lblMinutesCaption.TabIndex = 2;
            lblMinutesCaption.Text = "Minutes:";
            // 
            // lblMinutes
            // 
            lblMinutes.BorderStyle = BorderStyle.FixedSingle;
            lblMinutes.Location = new Point(240, 60);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.Size = new Size(140, 25);
            lblMinutes.TabIndex = 3;
            lblMinutes.Text = "";
            lblMinutes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHoursCaption
            // 
            lblHoursCaption.AutoSize = true;
            lblHoursCaption.Location = new Point(20, 103);
            lblHoursCaption.Name = "lblHoursCaption";
            lblHoursCaption.TabIndex = 4;
            lblHoursCaption.Text = "Hours:";
            // 
            // lblHours
            // 
            lblHours.BorderStyle = BorderStyle.FixedSingle;
            lblHours.Location = new Point(240, 100);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(140, 25);
            lblHours.TabIndex = 5;
            lblHours.Text = "";
            lblHours.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDaysCaption
            // 
            lblDaysCaption.AutoSize = true;
            lblDaysCaption.Location = new Point(20, 143);
            lblDaysCaption.Name = "lblDaysCaption";
            lblDaysCaption.TabIndex = 6;
            lblDaysCaption.Text = "Days:";
            // 
            // lblDays
            // 
            lblDays.BorderStyle = BorderStyle.FixedSingle;
            lblDays.Location = new Point(240, 140);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(140, 25);
            lblDays.TabIndex = 7;
            lblDays.Text = "";
            lblDays.TextAlign = ContentAlignment.MiddleLeft;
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
            Controls.Add(lblDays);
            Controls.Add(lblDaysCaption);
            Controls.Add(lblHours);
            Controls.Add(lblHoursCaption);
            Controls.Add(lblMinutes);
            Controls.Add(lblMinutesCaption);
            Controls.Add(txtSeconds);
            Controls.Add(lblSecondsPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Time Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSecondsPrompt;
        private TextBox txtSeconds;
        private Label lblMinutesCaption;
        private Label lblMinutes;
        private Label lblHoursCaption;
        private Label lblHours;
        private Label lblDaysCaption;
        private Label lblDays;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
