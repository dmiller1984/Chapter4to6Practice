namespace Ch05_02_DistanceFile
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
            lblStatusCaption = new Label();
            lblStatus = new Label();
            btnWriteFile = new Button();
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
            // lblStatusCaption
            // 
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Location = new Point(20, 103);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.TabIndex = 4;
            lblStatusCaption.Text = "Status:";
            // 
            // lblStatus
            // 
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(200, 100);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(180, 25);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnWriteFile
            // 
            btnWriteFile.Location = new Point(90, 155);
            btnWriteFile.Name = "btnWriteFile";
            btnWriteFile.Size = new Size(100, 30);
            btnWriteFile.TabIndex = 6;
            btnWriteFile.Text = "Write to File";
            btnWriteFile.UseVisualStyleBackColor = true;
            btnWriteFile.Click += btnWriteFile_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(210, 155);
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
            ClientSize = new Size(400, 210);
            Controls.Add(btnExit);
            Controls.Add(btnWriteFile);
            Controls.Add(lblStatus);
            Controls.Add(lblStatusCaption);
            Controls.Add(txtHours);
            Controls.Add(lblHoursPrompt);
            Controls.Add(txtSpeed);
            Controls.Add(lblSpeedPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Distance File";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSpeedPrompt;
        private TextBox txtSpeed;
        private Label lblHoursPrompt;
        private TextBox txtHours;
        private Label lblStatusCaption;
        private Label lblStatus;
        private Button btnWriteFile;
        private Button btnExit;
    }
}
