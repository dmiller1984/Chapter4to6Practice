namespace Ch05_13_RandomNumberFileReader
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
            lstNumbers = new ListBox();
            lblTotalCaption = new Label();
            lblTotal = new Label();
            lblCountCaption = new Label();
            lblCount = new Label();
            openFile = new OpenFileDialog();
            btnOpen = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lstNumbers
            // 
            lstNumbers.FormattingEnabled = true;
            lstNumbers.Location = new Point(20, 20);
            lstNumbers.Name = "lstNumbers";
            lstNumbers.Size = new Size(340, 199);
            lstNumbers.TabIndex = 0;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(20, 238);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.TabIndex = 1;
            lblTotalCaption.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.BorderStyle = BorderStyle.FixedSingle;
            lblTotal.Location = new Point(180, 235);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(140, 25);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCountCaption
            // 
            lblCountCaption.AutoSize = true;
            lblCountCaption.Location = new Point(20, 278);
            lblCountCaption.Name = "lblCountCaption";
            lblCountCaption.TabIndex = 3;
            lblCountCaption.Text = "Numbers read:";
            // 
            // lblCount
            // 
            lblCount.BorderStyle = BorderStyle.FixedSingle;
            lblCount.Location = new Point(180, 275);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(140, 25);
            lblCount.TabIndex = 4;
            lblCount.Text = "";
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // openFile
            // 
            openFile.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            // 
            // btnOpen
            // 
            btnOpen.Location = new Point(70, 330);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(100, 30);
            btnOpen.TabIndex = 5;
            btnOpen.Text = "Open File";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(200, 330);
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
            ClientSize = new Size(380, 390);
            Controls.Add(btnExit);
            Controls.Add(btnOpen);
            Controls.Add(lblCount);
            Controls.Add(lblCountCaption);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalCaption);
            Controls.Add(lstNumbers);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Random Number File Reader";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstNumbers;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Label lblCountCaption;
        private Label lblCount;
        private OpenFileDialog openFile;
        private Button btnOpen;
        private Button btnExit;
    }
}
