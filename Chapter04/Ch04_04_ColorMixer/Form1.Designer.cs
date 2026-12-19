namespace Ch04_04_ColorMixer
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
            grpFirstColor = new GroupBox();
            radFirstRed = new RadioButton();
            radFirstBlue = new RadioButton();
            radFirstYellow = new RadioButton();
            grpSecondColor = new GroupBox();
            radSecondRed = new RadioButton();
            radSecondBlue = new RadioButton();
            radSecondYellow = new RadioButton();
            btnMix = new Button();
            btnExit = new Button();
            grpFirstColor.SuspendLayout();
            grpSecondColor.SuspendLayout();
            SuspendLayout();
            // 
            // grpFirstColor
            // 
            grpFirstColor.Controls.Add(radFirstRed);
            grpFirstColor.Controls.Add(radFirstBlue);
            grpFirstColor.Controls.Add(radFirstYellow);
            grpFirstColor.Location = new Point(20, 15);
            grpFirstColor.Name = "grpFirstColor";
            grpFirstColor.Size = new Size(165, 125);
            grpFirstColor.TabIndex = 0;
            grpFirstColor.Text = "Select the First Color";
            // 
            // radFirstRed
            // 
            radFirstRed.Checked = true;
            radFirstRed.AutoSize = true;
            radFirstRed.Location = new Point(20, 30);
            radFirstRed.Name = "radFirstRed";
            radFirstRed.TabIndex = 1;
            radFirstRed.Text = "Red";
            radFirstRed.UseVisualStyleBackColor = true;
            // 
            // radFirstBlue
            // 
            radFirstBlue.AutoSize = true;
            radFirstBlue.Location = new Point(20, 60);
            radFirstBlue.Name = "radFirstBlue";
            radFirstBlue.TabIndex = 2;
            radFirstBlue.Text = "Blue";
            radFirstBlue.UseVisualStyleBackColor = true;
            // 
            // radFirstYellow
            // 
            radFirstYellow.AutoSize = true;
            radFirstYellow.Location = new Point(20, 90);
            radFirstYellow.Name = "radFirstYellow";
            radFirstYellow.TabIndex = 3;
            radFirstYellow.Text = "Yellow";
            radFirstYellow.UseVisualStyleBackColor = true;
            // 
            // grpSecondColor
            // 
            grpSecondColor.Controls.Add(radSecondRed);
            grpSecondColor.Controls.Add(radSecondBlue);
            grpSecondColor.Controls.Add(radSecondYellow);
            grpSecondColor.Location = new Point(205, 15);
            grpSecondColor.Name = "grpSecondColor";
            grpSecondColor.Size = new Size(165, 125);
            grpSecondColor.TabIndex = 4;
            grpSecondColor.Text = "Select the Second Color";
            // 
            // radSecondRed
            // 
            radSecondRed.Checked = true;
            radSecondRed.AutoSize = true;
            radSecondRed.Location = new Point(20, 30);
            radSecondRed.Name = "radSecondRed";
            radSecondRed.TabIndex = 5;
            radSecondRed.Text = "Red";
            radSecondRed.UseVisualStyleBackColor = true;
            // 
            // radSecondBlue
            // 
            radSecondBlue.AutoSize = true;
            radSecondBlue.Location = new Point(20, 60);
            radSecondBlue.Name = "radSecondBlue";
            radSecondBlue.TabIndex = 6;
            radSecondBlue.Text = "Blue";
            radSecondBlue.UseVisualStyleBackColor = true;
            // 
            // radSecondYellow
            // 
            radSecondYellow.AutoSize = true;
            radSecondYellow.Location = new Point(20, 90);
            radSecondYellow.Name = "radSecondYellow";
            radSecondYellow.TabIndex = 7;
            radSecondYellow.Text = "Yellow";
            radSecondYellow.UseVisualStyleBackColor = true;
            // 
            // btnMix
            // 
            btnMix.Location = new Point(90, 160);
            btnMix.Name = "btnMix";
            btnMix.Size = new Size(100, 30);
            btnMix.TabIndex = 8;
            btnMix.Text = "Mix";
            btnMix.UseVisualStyleBackColor = true;
            btnMix.Click += btnMix_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(210, 160);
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
            ClientSize = new Size(400, 220);
            Controls.Add(btnExit);
            Controls.Add(btnMix);
            Controls.Add(grpSecondColor);
            Controls.Add(grpFirstColor);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Color Mixer";
            grpFirstColor.ResumeLayout(false);
            grpFirstColor.PerformLayout();
            grpSecondColor.ResumeLayout(false);
            grpSecondColor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpFirstColor;
        private RadioButton radFirstRed;
        private RadioButton radFirstBlue;
        private RadioButton radFirstYellow;
        private GroupBox grpSecondColor;
        private RadioButton radSecondRed;
        private RadioButton radSecondBlue;
        private RadioButton radSecondYellow;
        private Button btnMix;
        private Button btnExit;
    }
}
