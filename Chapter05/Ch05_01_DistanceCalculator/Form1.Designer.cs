namespace Ch05_01_DistanceCalculator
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
            lblSpeedPrompt = new Label();
            txtSpeed = new TextBox();
            lblHoursPrompt = new Label();
            txtHours = new TextBox();
            lstDistance = new ListBox();
            btnCalculate = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblSpeedPrompt
            // 
            lblSpeedPrompt.AutoSize = true;
            lblSpeedPrompt.Location = new Point(20, 23);
            lblSpeedPrompt.Name = "lblSpeedPrompt";
            lblSpeedPrompt.TabIndex = 0;
            lblSpeedPrompt.Text = "Vehicle speed in MPH:";
            // 
            // txtSpeed
            // 
            txtSpeed.Location = new Point(200, 20);
            txtSpeed.Name = "txtSpeed";
            txtSpeed.Size = new Size(120, 23);
            txtSpeed.TabIndex = 1;
            // 
            // lblHoursPrompt
            // 
            lblHoursPrompt.AutoSize = true;
            lblHoursPrompt.Location = new Point(20, 63);
            lblHoursPrompt.Name = "lblHoursPrompt";
            lblHoursPrompt.TabIndex = 2;
            lblHoursPrompt.Text = "Hours traveled:";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(200, 60);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(120, 23);
            txtHours.TabIndex = 3;
            // 
            // lstDistance
            // 
            lstDistance.FormattingEnabled = true;
            lstDistance.Location = new Point(20, 100);
            lstDistance.Name = "lstDistance";
            lstDistance.Size = new Size(320, 154);
            lstDistance.TabIndex = 4;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(70, 275);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(190, 275);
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
            ClientSize = new Size(360, 330);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(lstDistance);
            Controls.Add(txtHours);
            Controls.Add(lblHoursPrompt);
            Controls.Add(txtSpeed);
            Controls.Add(lblSpeedPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Distance Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSpeedPrompt;
        private TextBox txtSpeed;
        private Label lblHoursPrompt;
        private TextBox txtHours;
        private ListBox lstDistance;
        private Button btnCalculate;
        private Button btnExit;
    }
}
