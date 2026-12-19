namespace Ch04_02_MassAndWeight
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
            lblWeightCaption = new Label();
            lblWeight = new Label();
            lblMessageCaption = new Label();
            lblMessage = new Label();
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
            // lblWeightCaption
            // 
            lblWeightCaption.AutoSize = true;
            lblWeightCaption.Location = new Point(20, 63);
            lblWeightCaption.Name = "lblWeightCaption";
            lblWeightCaption.TabIndex = 2;
            lblWeightCaption.Text = "Weight (Newtons):";
            // 
            // lblWeight
            // 
            lblWeight.BorderStyle = BorderStyle.FixedSingle;
            lblWeight.Location = new Point(240, 60);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(160, 25);
            lblWeight.TabIndex = 3;
            lblWeight.Text = "";
            lblWeight.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMessageCaption
            // 
            lblMessageCaption.AutoSize = true;
            lblMessageCaption.Location = new Point(20, 103);
            lblMessageCaption.Name = "lblMessageCaption";
            lblMessageCaption.TabIndex = 4;
            lblMessageCaption.Text = "Message:";
            // 
            // lblMessage
            // 
            lblMessage.BorderStyle = BorderStyle.FixedSingle;
            lblMessage.Location = new Point(240, 100);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(180, 25);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "";
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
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
            ClientSize = new Size(440, 210);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblMessage);
            Controls.Add(lblMessageCaption);
            Controls.Add(lblWeight);
            Controls.Add(lblWeightCaption);
            Controls.Add(txtMass);
            Controls.Add(lblMassPrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mass and Weight";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMassPrompt;
        private TextBox txtMass;
        private Label lblWeightCaption;
        private Label lblWeight;
        private Label lblMessageCaption;
        private Label lblMessage;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
