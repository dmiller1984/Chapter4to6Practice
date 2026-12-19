namespace Ch06_02_FallingDistance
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
            lblTimePrompt = new Label();
            txtTime = new TextBox();
            lblDistanceCaption = new Label();
            lblDistance = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTimePrompt
            // 
            lblTimePrompt.AutoSize = true;
            lblTimePrompt.Location = new Point(20, 23);
            lblTimePrompt.Name = "lblTimePrompt";
            lblTimePrompt.TabIndex = 0;
            lblTimePrompt.Text = "Falling time (seconds):";
            // 
            // txtTime
            // 
            txtTime.Location = new Point(240, 20);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(120, 23);
            txtTime.TabIndex = 1;
            // 
            // lblDistanceCaption
            // 
            lblDistanceCaption.AutoSize = true;
            lblDistanceCaption.Location = new Point(20, 63);
            lblDistanceCaption.Name = "lblDistanceCaption";
            lblDistanceCaption.TabIndex = 2;
            lblDistanceCaption.Text = "Distance (metres):";
            // 
            // lblDistance
            // 
            lblDistance.BorderStyle = BorderStyle.FixedSingle;
            lblDistance.Location = new Point(240, 60);
            lblDistance.Name = "lblDistance";
            lblDistance.Size = new Size(140, 25);
            lblDistance.TabIndex = 3;
            lblDistance.Text = "";
            lblDistance.TextAlign = ContentAlignment.MiddleLeft;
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
            Controls.Add(lblDistance);
            Controls.Add(lblDistanceCaption);
            Controls.Add(txtTime);
            Controls.Add(lblTimePrompt);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Falling Distance";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTimePrompt;
        private TextBox txtTime;
        private Label lblDistanceCaption;
        private Label lblDistance;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
    }
}
