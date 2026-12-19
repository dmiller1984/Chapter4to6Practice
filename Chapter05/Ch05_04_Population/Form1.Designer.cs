namespace Ch05_04_Population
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
            lblStartPrompt = new Label();
            txtStart = new TextBox();
            lblIncreasePrompt = new Label();
            txtIncrease = new TextBox();
            lblDaysPrompt = new Label();
            txtDays = new TextBox();
            lstPopulation = new ListBox();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblStartPrompt
            // 
            lblStartPrompt.AutoSize = true;
            lblStartPrompt.Location = new Point(20, 23);
            lblStartPrompt.Name = "lblStartPrompt";
            lblStartPrompt.TabIndex = 0;
            lblStartPrompt.Text = "Starting number of organisms:";
            // 
            // txtStart
            // 
            txtStart.Location = new Point(250, 20);
            txtStart.Name = "txtStart";
            txtStart.Size = new Size(120, 23);
            txtStart.TabIndex = 1;
            // 
            // lblIncreasePrompt
            // 
            lblIncreasePrompt.AutoSize = true;
            lblIncreasePrompt.Location = new Point(20, 63);
            lblIncreasePrompt.Name = "lblIncreasePrompt";
            lblIncreasePrompt.TabIndex = 2;
            lblIncreasePrompt.Text = "Average daily increase (%):";
            // 
            // txtIncrease
            // 
            txtIncrease.Location = new Point(250, 60);
            txtIncrease.Name = "txtIncrease";
            txtIncrease.Size = new Size(120, 23);
            txtIncrease.TabIndex = 3;
            // 
            // lblDaysPrompt
            // 
            lblDaysPrompt.AutoSize = true;
            lblDaysPrompt.Location = new Point(20, 103);
            lblDaysPrompt.Name = "lblDaysPrompt";
            lblDaysPrompt.TabIndex = 4;
            lblDaysPrompt.Text = "Number of days to multiply:";
            // 
            // txtDays
            // 
            txtDays.Location = new Point(250, 100);
            txtDays.Name = "txtDays";
            txtDays.Size = new Size(120, 23);
            txtDays.TabIndex = 5;
            // 
            // lstPopulation
            // 
            lstPopulation.FormattingEnabled = true;
            lstPopulation.Location = new Point(20, 140);
            lstPopulation.Name = "lstPopulation";
            lstPopulation.Size = new Size(360, 184);
            lstPopulation.TabIndex = 6;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(40, 335);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 7;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(155, 335);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(270, 335);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 390);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lstPopulation);
            Controls.Add(txtDays);
            Controls.Add(lblDaysPrompt);
            Controls.Add(txtIncrease);
            Controls.Add(lblIncreasePrompt);
            Controls.Add(txtStart);
            Controls.Add(lblStartPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Population";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStartPrompt;
        private TextBox txtStart;
        private Label lblIncreasePrompt;
        private TextBox txtIncrease;
        private Label lblDaysPrompt;
        private TextBox txtDays;
        private ListBox lstPopulation;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
