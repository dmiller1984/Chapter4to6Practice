namespace Ch06_05_HospitalCharges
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
            lblMedicationPrompt = new Label();
            txtMedication = new TextBox();
            lblSurgicalPrompt = new Label();
            txtSurgical = new TextBox();
            lblLabPrompt = new Label();
            txtLab = new TextBox();
            lblRehabPrompt = new Label();
            txtRehab = new TextBox();
            lblTotalCaption = new Label();
            lblTotal = new Label();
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
            lblDaysPrompt.Text = "Days in hospital:";
            // 
            // txtDays
            // 
            txtDays.Location = new Point(240, 20);
            txtDays.Name = "txtDays";
            txtDays.Size = new Size(120, 23);
            txtDays.TabIndex = 1;
            // 
            // lblMedicationPrompt
            // 
            lblMedicationPrompt.AutoSize = true;
            lblMedicationPrompt.Location = new Point(20, 63);
            lblMedicationPrompt.Name = "lblMedicationPrompt";
            lblMedicationPrompt.TabIndex = 2;
            lblMedicationPrompt.Text = "Medication charges:";
            // 
            // txtMedication
            // 
            txtMedication.Location = new Point(240, 60);
            txtMedication.Name = "txtMedication";
            txtMedication.Size = new Size(120, 23);
            txtMedication.TabIndex = 3;
            // 
            // lblSurgicalPrompt
            // 
            lblSurgicalPrompt.AutoSize = true;
            lblSurgicalPrompt.Location = new Point(20, 103);
            lblSurgicalPrompt.Name = "lblSurgicalPrompt";
            lblSurgicalPrompt.TabIndex = 4;
            lblSurgicalPrompt.Text = "Surgical charges:";
            // 
            // txtSurgical
            // 
            txtSurgical.Location = new Point(240, 100);
            txtSurgical.Name = "txtSurgical";
            txtSurgical.Size = new Size(120, 23);
            txtSurgical.TabIndex = 5;
            // 
            // lblLabPrompt
            // 
            lblLabPrompt.AutoSize = true;
            lblLabPrompt.Location = new Point(20, 143);
            lblLabPrompt.Name = "lblLabPrompt";
            lblLabPrompt.TabIndex = 6;
            lblLabPrompt.Text = "Lab fees:";
            // 
            // txtLab
            // 
            txtLab.Location = new Point(240, 140);
            txtLab.Name = "txtLab";
            txtLab.Size = new Size(120, 23);
            txtLab.TabIndex = 7;
            // 
            // lblRehabPrompt
            // 
            lblRehabPrompt.AutoSize = true;
            lblRehabPrompt.Location = new Point(20, 183);
            lblRehabPrompt.Name = "lblRehabPrompt";
            lblRehabPrompt.TabIndex = 8;
            lblRehabPrompt.Text = "Physical rehab charges:";
            // 
            // txtRehab
            // 
            txtRehab.Location = new Point(240, 180);
            txtRehab.Name = "txtRehab";
            txtRehab.Size = new Size(120, 23);
            txtRehab.TabIndex = 9;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(20, 223);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.TabIndex = 10;
            lblTotalCaption.Text = "Total cost:";
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Location = new Point(240, 220);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(140, 25);
            lblTotal.TabIndex = 11;
            lblTotal.Text = "";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(20, 275);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 12;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 275);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 275);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 14;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 330);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalCaption);
            Controls.Add(txtRehab);
            Controls.Add(lblRehabPrompt);
            Controls.Add(txtLab);
            Controls.Add(lblLabPrompt);
            Controls.Add(txtSurgical);
            Controls.Add(lblSurgicalPrompt);
            Controls.Add(txtMedication);
            Controls.Add(lblMedicationPrompt);
            Controls.Add(txtDays);
            Controls.Add(lblDaysPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital Charges";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDaysPrompt;
        private TextBox txtDays;
        private Label lblMedicationPrompt;
        private TextBox txtMedication;
        private Label lblSurgicalPrompt;
        private TextBox txtSurgical;
        private Label lblLabPrompt;
        private TextBox txtLab;
        private Label lblRehabPrompt;
        private TextBox txtRehab;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
