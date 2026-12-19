namespace Ch06_03_KineticEnergy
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
            lblMassPrompt = new Label();
            txtMass = new TextBox();
            lblVelocityPrompt = new Label();
            txtVelocity = new TextBox();
            lblEnergyCaption = new Label();
            lblEnergy = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblMassPrompt
            // 
            lblMassPrompt.AutoSize = true;
            lblMassPrompt.Location = new Point(20, 23);
            lblMassPrompt.Name = "lblMassPrompt";
            lblMassPrompt.TabIndex = 0;
            lblMassPrompt.Text = "Mass (kilograms):";
            // 
            // txtMass
            // 
            txtMass.Location = new Point(240, 20);
            txtMass.Name = "txtMass";
            txtMass.Size = new Size(120, 23);
            txtMass.TabIndex = 1;
            // 
            // lblVelocityPrompt
            // 
            lblVelocityPrompt.AutoSize = true;
            lblVelocityPrompt.Location = new Point(20, 63);
            lblVelocityPrompt.Name = "lblVelocityPrompt";
            lblVelocityPrompt.TabIndex = 2;
            lblVelocityPrompt.Text = "Velocity (metres/second):";
            // 
            // txtVelocity
            // 
            txtVelocity.Location = new Point(240, 60);
            txtVelocity.Name = "txtVelocity";
            txtVelocity.Size = new Size(120, 23);
            txtVelocity.TabIndex = 3;
            // 
            // lblEnergyCaption
            // 
            lblEnergyCaption.AutoSize = true;
            lblEnergyCaption.Location = new Point(20, 103);
            lblEnergyCaption.Name = "lblEnergyCaption";
            lblEnergyCaption.TabIndex = 4;
            lblEnergyCaption.Text = "Kinetic energy:";
            // 
            // lblEnergy
            // 
            lblEnergy.BorderStyle = BorderStyle.FixedSingle;
            lblEnergy.Location = new Point(240, 100);
            lblEnergy.Name = "lblEnergy";
            lblEnergy.Size = new Size(140, 25);
            lblEnergy.TabIndex = 5;
            lblEnergy.Text = "";
            lblEnergy.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(20, 155);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(100, 30);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 155);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(240, 155);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 210);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblEnergy);
            Controls.Add(lblEnergyCaption);
            Controls.Add(txtVelocity);
            Controls.Add(lblVelocityPrompt);
            Controls.Add(txtMass);
            Controls.Add(lblMassPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kinetic Energy";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMassPrompt;
        private TextBox txtMass;
        private Label lblVelocityPrompt;
        private TextBox txtVelocity;
        private Label lblEnergyCaption;
        private Label lblEnergy;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
