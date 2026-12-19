namespace Ch05_08_DiceSimulator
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
            picDie1 = new PictureBox();
            picDie2 = new PictureBox();
            btnRoll = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)picDie1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDie2).BeginInit();
            SuspendLayout();
            // 
            // picDie1
            // 
            picDie1.Location = new Point(40, 20);
            picDie1.Name = "picDie1";
            picDie1.BorderStyle = BorderStyle.FixedSingle;
            picDie1.Size = new Size(120, 120);
            picDie1.SizeMode = PictureBoxSizeMode.Zoom;
            picDie1.TabIndex = 0;
            picDie1.TabStop = false;
            // 
            // picDie2
            // 
            picDie2.Location = new Point(200, 20);
            picDie2.Name = "picDie2";
            picDie2.BorderStyle = BorderStyle.FixedSingle;
            picDie2.Size = new Size(120, 120);
            picDie2.SizeMode = PictureBoxSizeMode.Zoom;
            picDie2.TabIndex = 1;
            picDie2.TabStop = false;
            // 
            // btnRoll
            // 
            btnRoll.Location = new Point(65, 170);
            btnRoll.Name = "btnRoll";
            btnRoll.Size = new Size(100, 30);
            btnRoll.TabIndex = 2;
            btnRoll.Text = "Roll";
            btnRoll.UseVisualStyleBackColor = true;
            btnRoll.Click += btnRoll_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(195, 170);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 30);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 230);
            Controls.Add(btnExit);
            Controls.Add(btnRoll);
            Controls.Add(picDie2);
            Controls.Add(picDie1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dice Simulator";
            ((System.ComponentModel.ISupportInitialize)picDie1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDie2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picDie1;
        private PictureBox picDie2;
        private Button btnRoll;
        private Button btnExit;
    }
}
